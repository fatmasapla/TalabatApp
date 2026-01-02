using DomainLayer.Models.ProductModels;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.Specifications
{
    public class ProductWithBrandAndTypeSpecifications:BaseSpecifications<Product, int>
    {
        public ProductWithBrandAndTypeSpecifications(ProductQueryParameter queryParameter)
            :base(p=> (!queryParameter. BrandId.HasValue || p.BrandId==queryParameter. BrandId) &&
                       (!queryParameter. TypeId.HasValue || p.TypeId==queryParameter. TypeId) &&
                       (string.IsNullOrWhiteSpace( queryParameter.SearchValue) || p
                           .Name.ToLower().Contains(queryParameter.SearchValue.ToLower())))
        {
            AddInclud(p => p.ProductBrand);
            AddInclud(p => p.ProductType);

            switch(queryParameter.SortingOption)
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProductSortingOptions.NameDesc:
                    AddOrderByDescending(p => p.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(p => p.Price);
                    break;
                default:
                    break;
            }
            ApplyPagination(queryParameter.PageSize, queryParameter.PageIndex);

        }

        public ProductWithBrandAndTypeSpecifications(int id) : base(p=>p.Id==id)
        {
            AddInclud(p => p.ProductBrand);
            AddInclud(p => p.ProductType);

        }
    }
}
