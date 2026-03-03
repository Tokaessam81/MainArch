using AutoMapper;
using MainArch.Application.Common;
using MainArch.Application.Common.Dtos.ProductDtos;
using MainArch.Application.Common.Specifications.ProductSpecs;
using MainArch.Application.Interfaces;
using MainArch.Application.Services.Contract.PictureService;
using MainArch.Application.Services.Contract.Product;
using MainArch.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainArch.Application.Services.ProductService
{
    public class ProductServices: IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IPictureHandleService _pictureHandleService;
        public ProductServices(IUnitOfWork unitOfWork,IMapper mapper,IPictureHandleService pictureHandleService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _pictureHandleService = pictureHandleService;
        }
        public ServiceResult<Pagination<ProductReadDto>> GetAllProducts(ProductSpecParams productSpecParams)
        {
            var spec =new ProductSpec(productSpecParams);
            int count ;
            var products = _unitOfWork.Repository<Product>().GetAllSpecification(spec,out count);
            var MappedProducts = _mapper.Map<List<ProductReadDto>>(products);
            var pagination = new Pagination<ProductReadDto>(productSpecParams.PageSize,productSpecParams.PageIndex,count, MappedProducts);
            return ServiceResult<Pagination<ProductReadDto>>.Ok(pagination,"Success");
        }

        public async Task<ServiceResult<ProductReadDto>> GetProductByIdAsync(Guid id)
        {
           var Product =await _unitOfWork.Repository<Product>().GetByIdAsync(id);
            if(Product == null)
            {
                return ServiceResult<ProductReadDto>.Fail("Product not found");
            }
            var ProductReadDto = _mapper.Map<ProductReadDto>(Product);
            return ServiceResult<ProductReadDto>.Ok(ProductReadDto,"Success");
        }
    }
}
