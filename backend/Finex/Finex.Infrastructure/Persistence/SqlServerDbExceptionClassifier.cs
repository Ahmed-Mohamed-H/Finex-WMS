using System.Text.RegularExpressions;
using Finex.Application.Interfaces.Persistence;
using Microsoft.Data.SqlClient;

namespace Finex.Infrastructure.Persistence;

public sealed partial class SqlServerDbExceptionClassifier : IDbExceptionClassifier
{
    private const int SqlConstraintViolationErrorNumber = 547;

    public bool IsUniqueConstraintViolation(Exception exception, out UniqueConstraintTarget target)
    {
        target = UniqueConstraintTarget.Unknown;

        var sqlEx = ExtractSqlException(exception);
        if (sqlEx is null)
            return false;

        foreach (SqlError error in sqlEx.Errors)
        {
            if (error.Number is not (2601 or 2627))
                continue;

            var message = error.Message;

            if (message.Contains("UX_Products_Sku", StringComparison.OrdinalIgnoreCase))
                target = UniqueConstraintTarget.Sku;
            else if (message.Contains("UX_Products_UnitBarcode", StringComparison.OrdinalIgnoreCase))
                target = UniqueConstraintTarget.UnitBarcode;
            else if (message.Contains("UX_Products_CartonBarcode", StringComparison.OrdinalIgnoreCase))
                target = UniqueConstraintTarget.CartonBarcode;
            else if (message.Contains("UX_Warehouses_Code", StringComparison.OrdinalIgnoreCase))
                target = UniqueConstraintTarget.WarehouseCode;
            else if (message.Contains("UX_Warehouses_PlantCode", StringComparison.OrdinalIgnoreCase))
                target = UniqueConstraintTarget.WarehousePlantCode;

            return true;
        }

        return false;
    }

    public bool IsForeignKeyViolation(Exception exception, out string? constraintName)
        => TryMatchConstraint(exception, ForeignKeyConstraintRegex(), out constraintName);

    public bool IsReferenceConstraintViolation(Exception exception, out string? constraintName)
        => TryMatchConstraint(exception, ReferenceConstraintRegex(), out constraintName);

    public bool IsCheckConstraintViolation(Exception exception, out string? constraintName)
        => TryMatchConstraint(exception, CheckConstraintRegex(), out constraintName);

    private static bool TryMatchConstraint(Exception exception, Regex pattern, out string? constraintName)
    {
        constraintName = null;

        var sqlEx = ExtractSqlException(exception);
        if (sqlEx is null)
            return false;

        foreach (SqlError error in sqlEx.Errors)
        {
            if (error.Number != SqlConstraintViolationErrorNumber)
                continue;

            var match = pattern.Match(error.Message);
            if (!match.Success)
                continue;

            constraintName = match.Groups[1].Value;
            return true;
        }

        return false;
    }

    private static SqlException? ExtractSqlException(Exception exception)
    {
        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            if (current is SqlException sqlEx)
                return sqlEx;
        }

        return null;
    }

    [GeneratedRegex(@"FOREIGN KEY(?:\s+SAME TABLE)?\s+constraint\s+""([^""]+)""", RegexOptions.IgnoreCase)]
    private static partial Regex ForeignKeyConstraintRegex();

    [GeneratedRegex(@"(?:SAME TABLE\s+)?REFERENCE\s+constraint\s+""([^""]+)""", RegexOptions.IgnoreCase)]
    private static partial Regex ReferenceConstraintRegex();

    [GeneratedRegex(@"CHECK\s+constraint\s+""([^""]+)""", RegexOptions.IgnoreCase)]
    private static partial Regex CheckConstraintRegex();
}