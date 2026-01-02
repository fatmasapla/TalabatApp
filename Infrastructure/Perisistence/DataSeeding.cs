using DomainLayer.Contracts_Repo_Interface;
using DomainLayer.Models.ProductModels;
using Microsoft.EntityFrameworkCore;
using Perisistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Perisistence
{
    public class DataSeeding : IDataSeeding
    {
        private readonly StoreDbContext _storeDbContext;

        public DataSeeding(StoreDbContext storeDbContext)
        {
            _storeDbContext = storeDbContext;
        }
        public async Task DataSeedAsync()
        {
            try
            {
                if ((await _storeDbContext.Database.GetPendingMigrationsAsync()).Any())
                {
                   await _storeDbContext.Database.MigrateAsync();
                }

                if ( !(await _storeDbContext.productBrands.AnyAsync()))
                {
                    var productBrandData = File.OpenRead(@"..\Infrastructure\Perisistence\DataSeed\brands.json");

                    var productBrandObjs =await JsonSerializer.DeserializeAsync<List<ProductBrand>>(productBrandData);
                    if (productBrandObjs is not null && productBrandObjs.Any())
                    {
                       await _storeDbContext.productBrands.AddRangeAsync(productBrandObjs);


                    }


                }

                if (!(await _storeDbContext.productTypes.AnyAsync()))
                {
                    var productTypeData = File.OpenRead(@"..\Infrastructure\Perisistence\DataSeed\Types.json");

                    var productTypeObjs = await JsonSerializer.DeserializeAsync<List<ProductType>>(productTypeData);
                    if (productTypeObjs is not null && productTypeObjs.Any())
                    {
                        _storeDbContext.productTypes.AddRange(productTypeObjs);


                    }


                }

                if (!(await _storeDbContext.products.AnyAsync()))
                {
                    var productsData = File.OpenRead(Path.Combine(Directory.GetCurrentDirectory(), " Infrastructure", "Perisistence", "DataSeed", "products.json"));

                    var productsObjs =await  JsonSerializer.DeserializeAsync<List<Product>>(productsData);
                    if (productsObjs is not null && productsObjs.Any())
                    {
                       await _storeDbContext.products.AddRangeAsync(productsObjs);


                    }


                }
                await _storeDbContext.SaveChangesAsync();
            }

            catch (Exception)
            {
                //ToDo
            }

            
            
        }
    }
}
