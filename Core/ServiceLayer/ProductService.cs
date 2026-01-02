using AutoMapper;
using DomainLayer.Contracts_Repo_Interface;
using DomainLayer.Models.ProductModels;
using ServiceAbstractionLayer;
using ServiceLayer.Specifications;
using Shared;
using Shared.DataTransferObjects.ProductDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer
{
    public class ProductService (IUnitOfWork _unitOfWork,IMapper _mapper):IProductService
    {
        
        public async Task<PaginatedResult<ProductDto>> GetAllProductsAsync(ProductQueryParameter queryParameter)
        {     
            var repo = _unitOfWork.GetRepository<Product, int>();
            var specs = new ProductWithBrandAndTypeSpecifications(queryParameter);
            var result = await repo.GetAllAsync(specs);
            var responseData= _mapper.Map<IEnumerable<ProductDto>>(result);
            var totalCount = await repo.CountAsync(new ProductCountSpecifications(queryParameter));
            return new PaginatedResult<ProductDto>(queryParameter.PageIndex,responseData.Count(),totalCount , responseData); 
        }
        public async Task <ProductDto> GetProductByIdAsync(int id)
        {
            var repo = _unitOfWork.GetRepository<Product, int>();
            var specs = new ProductWithBrandAndTypeSpecifications(id);
            var product = await repo.GetByIdAsync(specs);
            return _mapper.Map<ProductDto>(Product);
        }

        public async Task<IEnumerable<BrandDto>> GetAllBrandsAsync()
        {
            var repo = _unitOfWork.GetRepository<ProductBrand, int>();
            var result = await repo.GetAllAsync();
            return _mapper.Map<IEnumerable<BrandDto>>(result);

        }

        public async Task<IEnumerable<TypeDto> GetAllTypeAsync()
        {
            var repo = _unitOfWork.GetRepository<ProductType, int>();
            var result = await repo.GetAllIdAsync();
            return _mapper.Map<IEnumerable<TypeDto>>(result);

        }
    }
}
