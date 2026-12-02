using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Finex.Application.DTOs.Products;
using Finex.Application.Interfaces.Products;

namespace Finex.Application.Services.Products;

public sealed class ProductFingerprintService : IProductFingerprintService
{
    private static readonly JsonSerializerOptions CanonicalJsonOptions = new()
    {
        PropertyNamingPolicy = null,
        WriteIndented = false,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.Never
    };

    public string ComputeActorScopeHash(string? actorId)
    {
        if (string.IsNullOrWhiteSpace(actorId))
            return "anonymous";

        var trimmed = actorId.Trim();
        Span<byte> hash = stackalloc byte[32];
        SHA256.HashData(Encoding.UTF8.GetBytes(trimmed), hash);
        return Convert.ToHexString(hash[..16]);
    }

    public string ComputeCanonicalCreateFingerprint(
        CreateProductDto dto,
        string normalizedSku,
        string? normalizedUnitBarcode,
        string? normalizedCartonBarcode,
        IReadOnlyDictionary<string, object?> normalizedSpecs)
    {
        var canonicalSpecs = normalizedSpecs.Count == 0
            ? Array.Empty<KeyValuePair<string, object?>>()
            : normalizedSpecs
                .Where(kvp => kvp.Value is not null)
                .Select(kvp => new KeyValuePair<string, object?>(
                    kvp.Key.ToLowerInvariant(),
                    kvp.Value is decimal dec
                        ? dec.ToString("G29", CultureInfo.InvariantCulture)
                        : kvp.Value))
                .OrderBy(kvp => kvp.Key, StringComparer.Ordinal)
                .ToArray();

        var canonicalPayload = new CanonicalCreateModel(
            Sku: normalizedSku,
            UnitBarcode: normalizedUnitBarcode,
            CartonBarcode: normalizedCartonBarcode,
            Name: dto.Name.Trim(),
            Description: string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            CategoryId: dto.CategoryId,
            GrossWeightGrams: dto.PhysicalProperties.GrossWeightGrams.ToString("G29", CultureInfo.InvariantCulture),
            NetWeightGrams: dto.PhysicalProperties.NetWeightGrams.ToString("G29", CultureInfo.InvariantCulture),
            LengthCm: dto.PhysicalProperties.LengthCm.ToString("G29", CultureInfo.InvariantCulture),
            WidthCm: dto.PhysicalProperties.WidthCm.ToString("G29", CultureInfo.InvariantCulture),
            HeightCm: dto.PhysicalProperties.HeightCm.ToString("G29", CultureInfo.InvariantCulture),
            PackagingType: (int)dto.PhysicalProperties.PackagingType,
            PackCapacity: dto.PhysicalProperties.PackCapacity,
            StorageZone: (int)dto.PhysicalProperties.StorageZone,
            CartonsPerPallet: dto.PhysicalProperties.CartonsPerPallet,
            TechnicalSpecs: canonicalSpecs,
            TrackingMode: (int)dto.TrackingMode,
            ShelfLifeDays: dto.ShelfLifeDays,
            MaxStackLayers: dto.MaxStackLayers,
            MinStockLevel: dto.MinStockLevel,
            ActivateImmediately: dto.ActivateImmediately);

        var bytes = JsonSerializer.SerializeToUtf8Bytes(canonicalPayload, CanonicalJsonOptions);
        Span<byte> hashBytes = stackalloc byte[32];
        SHA256.HashData(bytes, hashBytes);
        return Convert.ToHexString(hashBytes);
    }

    private sealed record CanonicalCreateModel(
        string Sku,
        string? UnitBarcode,
        string? CartonBarcode,
        string Name,
        string? Description,
        int CategoryId,
        string GrossWeightGrams,
        string NetWeightGrams,
        string LengthCm,
        string WidthCm,
        string HeightCm,
        int PackagingType,
        int PackCapacity,
        int StorageZone,
        int? CartonsPerPallet,
        KeyValuePair<string, object?>[] TechnicalSpecs,
        int TrackingMode,
        int? ShelfLifeDays,
        int? MaxStackLayers,
        int? MinStockLevel,
        bool ActivateImmediately);
}