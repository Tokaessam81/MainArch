using MainArch.Application.Common;
using MainArch.Application.Common.Dtos.ProductDtos;
using MainArch.Application.Common.Specifications.ProductSpecs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainArch.Application.Services.Contract.Product
{
    public interface IProductService
    {
            Task<ServiceResult<ProductReadDto>> GetProductByIdAsync(Guid id);
            ServiceResult<Pagination<ProductReadDto>> GetAllProducts(ProductSpecParams productSpecParams);
    }
}
