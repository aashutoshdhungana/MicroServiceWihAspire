using ReceivingService.Api.Constants;
using ReceivingService.Api.DTOs;

namespace ReceivingService.Api.Interfaces
{
    public interface IPurchaseOrderItemService
    {
        Task<IEnumerable<PurchaseOrderItemDTO>> GetReceivedItems();
        Task<ServiceResultType> AddInspectionDetails(InsepctionDTO inspectionDetails);
        Task<ServiceResultType> AddItemToInventory(Guid id, string storageLocation);
        Task<ServiceResultType> AddedItemToInventory(Guid id);
        Task<ServiceResultType> CancelAddingToInventory(Guid id);
    }
}
