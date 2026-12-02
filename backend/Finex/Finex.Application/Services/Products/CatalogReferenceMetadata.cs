using System.Buffers;
using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Finex.Application.DTOs.Catalog;
using Finex.Domain.Enums.Products;

namespace Finex.Application.Services.Products;

public sealed record CompiledAttributeRule(
    AttributeDefinitionDto Definition,
    FrozenDictionary<string, string>? CanonicalAllowedValues);

public sealed record CompiledCategorySchema(
    FrozenDictionary<string, CompiledAttributeRule> RulesByKey,
    ImmutableArray<AttributeDefinitionDto> RequiredAttributes);

public static class FastEnum<TEnum> where TEnum : struct, Enum
{
    private static readonly FrozenSet<TEnum> DefinedValues =
        Enum.GetValues<TEnum>().ToFrozenSet();

    public static bool IsDefined(TEnum value) => DefinedValues.Contains(value);
}

public static class CatalogReferenceMetadata
{
    public static readonly SearchValues<char> AllowedCodeChars =
        SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789._-");

    public static readonly SearchValues<char> AllowedIdempotencyKeyChars = AllowedCodeChars;

    private static readonly ConditionalWeakTable<EffectiveCategorySchemaDto, CompiledCategorySchema> SchemaCache = new();

    public static bool IsValidStatus(ProductStatus value) => FastEnum<ProductStatus>.IsDefined(value);
    public static bool IsValidStorageZone(StorageZoneType value) => FastEnum<StorageZoneType>.IsDefined(value);
    public static bool IsValidTrackingMode(TrackingMode value) => FastEnum<TrackingMode>.IsDefined(value);
    public static bool IsValidPackagingType(PackagingType value) => FastEnum<PackagingType>.IsDefined(value);

    public static CompiledCategorySchema GetOrCompileSchema(EffectiveCategorySchemaDto schema)
        => SchemaCache.GetValue(schema, static s => CompileSchema(s));

    private static CompiledCategorySchema CompileSchema(EffectiveCategorySchemaDto schema)
    {
        var rules = new Dictionary<string, CompiledAttributeRule>(
            schema.Attributes.Count,
            StringComparer.OrdinalIgnoreCase);

        var requiredBuilder = ImmutableArray.CreateBuilder<AttributeDefinitionDto>();

        foreach (var attr in schema.Attributes)
        {
            FrozenDictionary<string, string>? canonicalAllowed = null;

            if (attr.AllowedValues is { Count: > 0 })
            {
                var allowedMap = new Dictionary<string, string>(
                    attr.AllowedValues.Count,
                    StringComparer.OrdinalIgnoreCase);

                foreach (var allowed in attr.AllowedValues)
                {
                    if (!string.IsNullOrWhiteSpace(allowed))
                    {
                        var trimmed = allowed.Trim();
                        allowedMap.TryAdd(trimmed, trimmed);
                    }
                }

                if (allowedMap.Count > 0)
                    canonicalAllowed = allowedMap.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
            }

            rules[attr.Key] = new CompiledAttributeRule(attr, canonicalAllowed);

            if (attr.IsRequired)
                requiredBuilder.Add(attr);
        }

        return new CompiledCategorySchema(
            rules.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase),
            requiredBuilder.ToImmutable());
    }
}