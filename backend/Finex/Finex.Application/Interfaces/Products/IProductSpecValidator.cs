using Finex.Application.Common.Results;
using Finex.Application.DTOs.Catalog;
using Finex.Application.DTOs.Products;
using Finex.Domain.Enums.Products;
using Finex.Domain.ValueObjects.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.Interfaces.Products
{
    public interface IProductSpecValidator
    {
        Result<Dictionary<string, object?>> ValidateAndNormalizeSpecs(
            IDictionary<string, object?>? rawSpecs,
            EffectiveCategorySchemaDto schema,
            bool enforceRequired);
    }
}
