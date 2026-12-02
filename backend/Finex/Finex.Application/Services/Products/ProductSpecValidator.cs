using System.Globalization;
using System.Text.Json;
using Finex.Application.Common.Results;
using Finex.Application.DTOs.Catalog;
using Finex.Application.Interfaces.Products;
using Finex.Domain.Enums.Catalog;

namespace Finex.Application.Services.Products;

public sealed class ProductSpecValidator : IProductSpecValidator
{
    private const NumberStyles StrictDecimalStyles =
        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

    public Result<Dictionary<string, object?>> ValidateAndNormalizeSpecs(
        IDictionary<string, object?>? rawSpecs,
        EffectiveCategorySchemaDto schema,
        bool enforceRequired)
    {
        var compiled = CatalogReferenceMetadata.GetOrCompileSchema(schema);
        var normalized = new Dictionary<string, object?>(
            rawSpecs?.Count ?? 0,
            StringComparer.OrdinalIgnoreCase);

        if (rawSpecs is not null)
        {
            foreach (var (rawKey, rawValue) in rawSpecs)
            {
                if (!compiled.RulesByKey.TryGetValue(rawKey, out var rule))
                {
                    return Error.Validation(
                        "Product.UnknownTechnicalSpec",
                        $"Attribute '{rawKey}' is not defined in the category schema.");
                }

                var unwrapResult = TryUnwrapJsonElement(rule.Definition.Key, rawValue);
                if (unwrapResult.IsFailure)
                    return unwrapResult.Error;

                if (unwrapResult.Value is null)
                    continue;

                var coercedResult = CoerceAndValidateValue(rule, unwrapResult.Value);
                if (coercedResult.IsFailure)
                    return coercedResult.Error;

                normalized[rule.Definition.Key] = coercedResult.Value;
            }
        }

        if (enforceRequired)
        {
            foreach (var reqAttr in compiled.RequiredAttributes)
            {
                if (!normalized.TryGetValue(reqAttr.Key, out var val) ||
                    val is null ||
                    (val is string s && string.IsNullOrWhiteSpace(s)))
                {
                    return Error.Validation(
                        "Product.RequiredTechnicalSpecMissing",
                        $"Required technical specification '{reqAttr.Key}' is missing.");
                }
            }
        }

        return normalized;
    }

    private static Result<object?> TryUnwrapJsonElement(string key, object? value)
    {
        if (value is not JsonElement element)
            return Result.Success<object?>(value);

        return element.ValueKind switch
        {
            JsonValueKind.String => Result.Success<object?>(element.GetString()),
            JsonValueKind.Number => Result.Success<object?>(
                element.TryGetInt64(out var l) ? l : element.GetDecimal()),
            JsonValueKind.True => Result.Success<object?>(true),
            JsonValueKind.False => Result.Success<object?>(false),
            JsonValueKind.Null or JsonValueKind.Undefined => Result.Success<object?>(null),
            JsonValueKind.Object or JsonValueKind.Array => Error.Validation(
                "Product.InvalidSpecType",
                $"Specification '{key}' cannot be a JSON object or array."),
            _ => Error.Validation(
                "Product.InvalidSpecType",
                $"Unsupported JSON token for specification '{key}'.")
        };
    }

    private static Result<object> CoerceAndValidateValue(CompiledAttributeRule rule, object value)
    {
        var def = rule.Definition;

        switch (def.DataType)
        {
            case AttributeDataType.String:
                {
                    if (value is not string rawStr)
                        return Error.Validation("Product.InvalidSpecType", $"Specification '{def.Key}' expects a string value.");

                    var str = rawStr.Trim();
                    if (str.Length == 0)
                        return Error.Validation("Product.InvalidSpecValue", $"Specification '{def.Key}' cannot be empty.");

                    if (rule.CanonicalAllowedValues is { Count: > 0 })
                    {
                        if (!rule.CanonicalAllowedValues.TryGetValue(str, out var canonicalAllowed))
                        {
                            return Error.Validation(
                                "Product.InvalidSpecAllowedValue",
                                $"Value for '{def.Key}' is not in the allowed values list.");
                        }

                        return canonicalAllowed;
                    }

                    return str;
                }

            case AttributeDataType.Number:
                {
                    if (value is decimal d)
                        return d;

                    if (value is int i)
                        return (decimal)i;

                    if (value is long l)
                        return (decimal)l;

                    if (value is float f)
                    {
                        var cleanText = f.ToString("G7", CultureInfo.InvariantCulture);
                        if (decimal.TryParse(cleanText, StrictDecimalStyles, CultureInfo.InvariantCulture, out var cleanDec))
                            return cleanDec;
                    }

                    if (value is double dbl)
                    {
                        var cleanText = dbl.ToString("G15", CultureInfo.InvariantCulture);
                        if (decimal.TryParse(cleanText, StrictDecimalStyles, CultureInfo.InvariantCulture, out var cleanDec))
                            return cleanDec;
                    }

                    if (value is string s)
                    {
                        var trimmed = s.Trim();
                        if (decimal.TryParse(trimmed, StrictDecimalStyles, CultureInfo.InvariantCulture, out var parsedDec))
                            return parsedDec;
                    }

                    return Error.Validation("Product.InvalidSpecType", $"Specification '{def.Key}' expects a valid decimal number.");
                }

            case AttributeDataType.Boolean:
                {
                    if (value is bool b)
                        return b;

                    if (value is string s)
                    {
                        var trimmed = s.Trim();
                        if (string.Equals(trimmed, "true", StringComparison.OrdinalIgnoreCase))
                            return true;
                        if (string.Equals(trimmed, "false", StringComparison.OrdinalIgnoreCase))
                            return false;
                    }

                    return Error.Validation(
                        "Product.InvalidSpecType",
                        $"Specification '{def.Key}' expects a boolean value ('true' or 'false').");
                }

            default:
                return Error.Validation("Product.InvalidSpecType", $"Unsupported data type for specification '{def.Key}'.");
        }
    }
}