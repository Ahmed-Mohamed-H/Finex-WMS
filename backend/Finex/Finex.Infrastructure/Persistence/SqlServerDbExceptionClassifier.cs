using Finex.Application.Interfaces.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Finex.Infrastructure.Persistence;

public sealed class SqlServerDbExceptionClassifier : IDbExceptionClassifier
{
    public bool IsUniqueConstraintViolation(Exception exception, out UniqueConstraintTarget target)
    {
        target = UniqueConstraintTarget.Unknown;

        var sqlEx = exception as SqlException
                    ?? (exception as DbUpdateException)?.InnerException as SqlException;

        if (sqlEx is not { Number: 2601 or 2627 })
            return false;

        var message = sqlEx.Message;

        if (message.Contains("UX_Products_Sku", StringComparison.OrdinalIgnoreCase))
            target = UniqueConstraintTarget.Sku;
        else if (message.Contains("UX_Products_UnitBarcode", StringComparison.OrdinalIgnoreCase))
            target = UniqueConstraintTarget.UnitBarcode;
        else if (message.Contains("UX_Products_CartonBarcode", StringComparison.OrdinalIgnoreCase))
            target = UniqueConstraintTarget.CartonBarcode;

        return true;
    }
}