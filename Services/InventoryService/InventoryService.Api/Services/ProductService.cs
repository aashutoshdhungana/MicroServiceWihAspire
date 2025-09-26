using InventoryService.Api.Constants;
using InventoryService.Api.Entities;
using InventoryService.Api.Infrastructure.Data;
using InventoryService.Api.Interfaces;
using InventoryService.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Api.Services
{
    public class ProductService(InventoryDbContext inventoryDbContext) : IProductService
    {
        public async Task<ServiceResult<Guid>> CreateProduct(string name)
        {
            var product = new Product(name);
            inventoryDbContext.Products.Add(product);
            await inventoryDbContext.SaveChangesAsync();
            return new ServiceResult<Guid>(ServiceResultType.Success, product.Id);
        }

        public async Task<ServiceResult<Product>> GetProduct(Guid id)
        {
            var product = await inventoryDbContext.Products.FindAsync(id);
            if (product == null) return new ServiceResult<Product>(ServiceResultType.Failed);
            return new ServiceResult<Product>(ServiceResultType.Success, product);
        }

        public async Task<ServiceResult<IEnumerable<Product>>> GetProducts()
        {
            var products = await inventoryDbContext.Products.ToListAsync();
            return new ServiceResult<IEnumerable<Product>>(ServiceResultType.Success, products);
        }

        public async Task<ServiceResult<int>> GetProductStock(Guid id)
        {
            var product = await inventoryDbContext.Products.FindAsync(id);
            if (product == null) return new ServiceResult<int>(ServiceResultType.Failed);
            return new ServiceResult<int>(ServiceResultType.Success, product.Stock);
        }

        public async Task<ServiceResultType> UpdateProductStock(Guid id, int quantity)
        {
            var product = await inventoryDbContext.Products.FindAsync(id);
            if (product == null) return ServiceResultType.Failed;
            product.UpdateStock(quantity);
            await inventoryDbContext.SaveChangesAsync();
            return ServiceResultType.Success;
        }
    }
}
