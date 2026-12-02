using Finex.Application.DTOs.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.Interfaces.Products
{
    public interface IProductFingerprintService
    {
        string ComputeActorScopeHash(string? actorId);

        string ComputeCanonicalCreateFingerprint(
            CreateProductDto dto,
            string normalizedSku,
            string? normalizedUnitBarcode,
            string? normalizedCartonBarcode,
            IReadOnlyDictionary<string, object?> normalizedSpecs);
    }
}
