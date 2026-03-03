using MainArch.Domain.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainArch.Application.Common.Specifications.ProductSpecs
{
    public class ProductSpec: BaseSpecifications<Domain.Entities.Product>
    {
             public ProductSpec(ProductSpecParams specParams): base(p =>
                (string.IsNullOrEmpty(specParams.Search) || p.Name.ToLower().Contains(specParams.Search)) &&
             (!specParams.IsActive.HasValue || p.IsActive == specParams.IsActive.Value)&&
             (!specParams.MaxQuantity.HasValue || p.Quantity <= specParams.MaxQuantity.Value) 
            &&(!specParams.MinQuantity.HasValue || p.Quantity >= specParams.MinQuantity.Value)
             )
             { 
                AddPagination(specParams.PageSize * (specParams.PageIndex - 1), specParams.PageSize);
                if (!string.IsNullOrEmpty(specParams.Sort))
                {
                    switch (specParams.Sort)
                    {
                        case "priceAsc":
                            AddOrderBy(p => p.Price);
                            break;
                        case "priceDesc":
                            AddOrderByDesc(p => p.Price);
                            break;
                        default:
                            AddOrderBy(p => p.Name);
                            break;
                    }
                }
             }
            public ProductSpec(Guid id) : base(p => p.Id == id)
            {
                AddThenBy(p => p.Name);
            }
    }
}
