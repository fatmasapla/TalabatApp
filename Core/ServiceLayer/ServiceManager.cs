using AutoMapper;
using ServiceAbstractionLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer
{
    public class ServiceManager(IUintOfWork _uintOfWork,IMapper _mapper):IServiceManager
    {
        private readonly Lazy<IProductService> _LazyproductService =
            new Lazy<IProductService>(() => new ProductService(_unitOfWork,_mapper));
        public IProductService ProductService => _LazyproductService.Value;
    }
}
