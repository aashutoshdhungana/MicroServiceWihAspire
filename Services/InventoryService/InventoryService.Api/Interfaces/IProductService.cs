using InventoryService.Api.Constants;
using InventoryService.Api.Entities;
using InventoryService.Api.Models;

namespace InventoryService.Api.Interfaces
{
    public interface IProductService
    {
        public Task<ServiceResult<int>> GetProductStock(Guid id);
        public Task<ServiceResult<Guid>> CreateProduct(string name);
        public Task<ServiceResult<IEnumerable<Product>>> GetProducts();
        public Task<ServiceResult<Product>> GetProduct(Guid id);
        public Task<ServiceResultType> UpdateProductStock(Guid id, int quantity);
    }
}
