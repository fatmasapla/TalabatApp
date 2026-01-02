using AutoMapper;
using DomainLayer.Models.ProductModels;
using Shared.DataTransferObjects.ProductDtos;
using Microsoft.Extensions.Configuration;

    


namespace ServiceLayer.MappingProfiles
{
    public class PictureUrlResolver(IConfiguration _cofiguration) : IValueResolver<Product, ProductDto, String>
    {
        public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.PictureUrl)) return string.Empty;
            else
            {
                return $"{_configuration.GetSection("Urls")["BaseUrl"]}{source.PictureUrl}";
            }
        }
    }
    
}