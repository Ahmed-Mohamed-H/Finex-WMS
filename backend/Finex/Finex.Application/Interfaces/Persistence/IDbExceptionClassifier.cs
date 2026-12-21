namespace Finex.Application.Interfaces.Persistence;


public enum UniqueConstraintTarget
{
    Unknown = 0,
    Sku = 1,
    UnitBarcode = 2,
    CartonBarcode = 3,
    WarehouseCode = 4,
    WarehousePlantCode = 5
}
public interface IDbExceptionClassifier
{
    bool IsUniqueConstraintViolation(Exception exception, out UniqueConstraintTarget target);
    bool IsForeignKeyViolation(Exception exception, out string? constraintName);
    bool IsReferenceConstraintViolation(Exception exception, out string? constraintName);
    bool IsCheckConstraintViolation(Exception exception, out string? constraintName);
}