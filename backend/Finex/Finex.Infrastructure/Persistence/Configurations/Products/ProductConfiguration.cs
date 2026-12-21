using Finex.Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;

namespace Finex.Infrastructure.Persistence.Configurations.Products;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    private static readonly JsonSerializerOptions SpecsJsonOptions = new(JsonSerializerDefaults.Web);

    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products", table =>
        {
            table.HasCheckConstraint(
                "CK_Products_ValidWeights",
                "[NetWeightGrams] > 0 AND [GrossWeightGrams] >= [NetWeightGrams]");

            table.HasCheckConstraint(
                "CK_Products_ValidDimensions",
                "[LengthCm] > 0 AND [WidthCm] > 0 AND [HeightCm] > 0");

            table.HasCheckConstraint(
                "CK_Products_ValidPackCapacity",
                "[PackCapacity] >= 1");

            table.HasCheckConstraint(
                "CK_Products_ValidShelfLife",
                "([TrackingMode] <> 'BatchAndExpiry' AND ([ShelfLifeDays] IS NULL OR [ShelfLifeDays] > 0)) OR ([TrackingMode] = 'BatchAndExpiry' AND [ShelfLifeDays] > 0)");

            table.HasCheckConstraint(
                "CK_Products_ValidMaxStackLayers",
                "[MaxStackLayers] IS NULL OR [MaxStackLayers] >= 1");

            table.HasCheckConstraint(
                "CK_Products_ValidMinStockLevel",
                "[MinStockLevel] IS NULL OR [MinStockLevel] >= 0");

            table.HasCheckConstraint(
                "CK_Products_DistinctBarcodes",
                "[UnitBarcode] IS NULL OR [CartonBarcode] IS NULL OR [UnitBarcode] <> [CartonBarcode]");

            table.HasCheckConstraint(
                "CK_Products_ValidCartonsPerPallet",
                "[CartonsPerPallet] IS NULL OR [CartonsPerPallet] >= 1");
        });

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Sku).HasMaxLength(64).IsUnicode(false).IsRequired();
        builder.Property(p => p.UnitBarcode).HasMaxLength(64).IsUnicode(false).IsRequired(false);
        builder.Property(p => p.CartonBarcode).HasMaxLength(64).IsUnicode(false).IsRequired(false);
        builder.Property(p => p.Name).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(1000).IsRequired(false);

        builder.Property(p => p.TrackingMode).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(p => p.ShelfLifeDays).IsRequired(false);
        builder.Property(p => p.MaxStackLayers).IsRequired(false);
        builder.Property(p => p.MinStockLevel).IsRequired(false);
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(30).IsRequired();

        builder.Property(p => p.CreatedAtUtc).IsRequired();
        builder.Property(p => p.UpdatedAtUtc).IsRequired(false);
        builder.Property(p => p.RowVersion).IsRowVersion();

        builder.HasOne(p => p.Category)
            .WithMany()
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.OwnsOne(p => p.PhysicalProperties, phys =>
        {
            phys.Property(x => x.GrossWeightGrams).HasColumnName("GrossWeightGrams").HasPrecision(12, 2).IsRequired();
            phys.Property(x => x.NetWeightGrams).HasColumnName("NetWeightGrams").HasPrecision(12, 2).IsRequired();
            phys.Property(x => x.LengthCm).HasColumnName("LengthCm").HasPrecision(10, 2).IsRequired();
            phys.Property(x => x.WidthCm).HasColumnName("WidthCm").HasPrecision(10, 2).IsRequired();
            phys.Property(x => x.HeightCm).HasColumnName("HeightCm").HasPrecision(10, 2).IsRequired();
            phys.Property(x => x.VolumeCm3)
                .HasColumnName("VolumeCm3")
                .HasPrecision(18, 2)
                .HasComputedColumnSql("ROUND([LengthCm] * [WidthCm] * [HeightCm], 2)", stored: true)
                .ValueGeneratedOnAddOrUpdate();
            phys.Property(x => x.PackagingType).HasColumnName("PackagingType").HasConversion<string>().HasMaxLength(30).IsRequired();
            phys.Property(x => x.PackCapacity).HasColumnName("PackCapacity").IsRequired();
            phys.Property(x => x.CartonsPerPallet).HasColumnName("CartonsPerPallet").IsRequired(false);
            phys.Property(x => x.StorageZone).HasColumnName("StorageZone").HasConversion<string>().HasMaxLength(30).IsRequired();
        });

        builder.Navigation(p => p.PhysicalProperties).IsRequired();

        var specsConverter = new ValueConverter<Dictionary<string, object?>, string>(
            v => JsonSerializer.Serialize(v, SpecsJsonOptions),
            v => DeserializeSpecs(v));

        var specsComparer = new ValueComparer<Dictionary<string, object?>>(
            (a, b) => AreSpecsEqual(a, b),
            v => ComputeSpecsHashCode(v),
            v => SnapshotSpecs(v));

        builder.Property(p => p.TechnicalSpecs)
            .HasColumnType("json")
            .HasConversion(specsConverter, specsComparer)
            .IsRequired();

        builder.HasIndex(p => p.Sku)
            .IsUnique()
            .HasDatabaseName("UX_Products_Sku");

        builder.HasIndex(p => p.UnitBarcode)
            .IsUnique()
            .HasFilter("[UnitBarcode] IS NOT NULL")
            .HasDatabaseName("UX_Products_UnitBarcode");

        builder.HasIndex(p => p.CartonBarcode)
            .IsUnique()
            .HasFilter("[CartonBarcode] IS NOT NULL")
            .HasDatabaseName("UX_Products_CartonBarcode");

        builder.HasIndex(p => new { p.Name, p.Id })
            .IncludeProperties(p => new
            {
                p.CategoryId,
                p.Status,
                p.Sku,
                p.UnitBarcode,
                p.CartonBarcode,
                p.TrackingMode
            })
            .HasDatabaseName("IX_Products_Name_Id");

        builder.HasIndex(p => new { p.Status, p.CategoryId, p.Name, p.Id })
            .IncludeProperties(p => new
            {
                p.Sku,
                p.UnitBarcode,
                p.CartonBarcode,
                p.TrackingMode
            })
            .HasDatabaseName("IX_Products_Status_Category_Name_Id");
    }

    private static bool AreSpecsEqual(Dictionary<string, object?>? a, Dictionary<string, object?>? b)
    {
        if (ReferenceEquals(a, b))
            return true;

        if (a is null || b is null || a.Count != b.Count)
            return false;

        if (a.Count == 0)
            return true;

        if (IsOrdinalIgnoreCase(a) && IsOrdinalIgnoreCase(b))
        {
            foreach (var (key, valA) in a)
            {
                if (!b.TryGetValue(key, out var valB) || !AreSpecValuesEqual(valA, valB))
                    return false;
            }

            return true;
        }

        var normalizedB = new Dictionary<string, object?>(b.Count, StringComparer.OrdinalIgnoreCase);
        foreach (var (key, valB) in b)
        {
            if (!normalizedB.TryAdd(key, valB))
                return AreSpecsEqualExact(a, b);
        }

        var seenKeys = new HashSet<string>(a.Count, StringComparer.OrdinalIgnoreCase);
        foreach (var (key, valA) in a)
        {
            if (!seenKeys.Add(key) ||
                !normalizedB.TryGetValue(key, out var valB) ||
                !AreSpecValuesEqual(valA, valB))
            {
                return false;
            }
        }

        return true;
    }

    private static bool AreSpecsEqualExact(Dictionary<string, object?> a, Dictionary<string, object?> b)
    {
        var exactB = new Dictionary<string, object?>(b, StringComparer.Ordinal);
        foreach (var (key, valA) in a)
        {
            if (!exactB.TryGetValue(key, out var valB) || !AreSpecValuesEqual(valA, valB))
                return false;
        }

        return true;
    }

    private static int ComputeSpecsHashCode(Dictionary<string, object?>? specs)
    {
        if (specs is null || specs.Count == 0)
            return 0;

        var entriesHash = 0;
        foreach (var (key, val) in specs)
        {
            var entryHash = HashCode.Combine(
                StringComparer.OrdinalIgnoreCase.GetHashCode(key),
                NormalizeSpecValue(val));
            entriesHash ^= entryHash;
        }

        return HashCode.Combine(specs.Count, entriesHash);
    }

    private static Dictionary<string, object?> SnapshotSpecs(Dictionary<string, object?>? specs)
    {
        if (specs is null || specs.Count == 0)
            return new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        if (IsOrdinalIgnoreCase(specs))
            return new Dictionary<string, object?>(specs, StringComparer.OrdinalIgnoreCase);

        var copy = new Dictionary<string, object?>(specs.Count, StringComparer.OrdinalIgnoreCase);
        foreach (var (key, value) in specs)
        {
            if (!copy.TryAdd(key, value))
                return new Dictionary<string, object?>(specs, StringComparer.Ordinal);
        }

        return copy;
    }

    private static bool IsOrdinalIgnoreCase(Dictionary<string, object?> dict)
        => dict.Comparer.Equals(StringComparer.OrdinalIgnoreCase);

    private static bool AreSpecValuesEqual(object? a, object? b)
        => Equals(NormalizeSpecValue(a), NormalizeSpecValue(b));

    private static object? NormalizeSpecValue(object? value)
    {
        if (value is JsonElement element)
            value = UnwrapJsonElement(element);

        return value switch
        {
            null => null,
            byte v => (decimal)v,
            sbyte v => (decimal)v,
            short v => (decimal)v,
            ushort v => (decimal)v,
            int v => (decimal)v,
            uint v => (decimal)v,
            long v => (decimal)v,
            ulong v => (decimal)v,
            decimal v => v,
            float v when float.IsFinite(v) && v > (float)decimal.MinValue && v < (float)decimal.MaxValue => (decimal)v,
            double v when double.IsFinite(v) && v > (double)decimal.MinValue && v < (double)decimal.MaxValue => (decimal)v,
            _ => value
        };
    }

    private static Dictionary<string, object?> DeserializeSpecs(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        var raw = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json, SpecsJsonOptions)
                  ?? new Dictionary<string, JsonElement>();

        var result = new Dictionary<string, object?>(raw.Count, StringComparer.OrdinalIgnoreCase);
        foreach (var (key, element) in raw)
            result[key] = UnwrapJsonElement(element);

        return result;
    }

    private static object? UnwrapJsonElement(JsonElement element)
        => element.ValueKind switch
        {
            JsonValueKind.String => element.GetString(),
            JsonValueKind.Number => element.TryGetInt64(out var l)
                ? l
                : element.TryGetDecimal(out var d)
                    ? d
                    : element.GetDouble(),
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Null or JsonValueKind.Undefined => null,
            _ => null
        };
}