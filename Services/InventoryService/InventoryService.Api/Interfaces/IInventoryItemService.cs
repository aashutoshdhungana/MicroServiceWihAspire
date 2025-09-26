using InventoryService.Api.Models;

namespace InventoryService.Api.Interfaces
{
    public interface IInventoryItemService
    {
        public Task<ServiceResult<Guid>> AddInventoryItemToStock(Guid productId, Guid pOItemId, int quantity, double unitPrice, string storageLocation);
    }
}
