using ReceivingService.Api.Constants;
using ReceivingService.Api.DTOs;
using ReceivingService.Api.Models;

namespace ReceivingService.Api.Interfaces
{
    public interface IPurchaseOrderService
    {
        public Task<IEnumerable<PurchaseOrderDTO>> GetPurchaseOrders();
        public Task<ServiceResult<Guid>> CreatePurchaseOrder(CreatePurchaseOrderDTO purchaseOrderDTO);
        public Task<ServiceResultType> ApprovePurchaseOrder(Guid id);
        public Task<ServiceResultType> MarkPurchaseOrderAsReceived(Guid id);
        public Task<ServiceResultType> CancelPurchase(Guid id);
        public Task<ServiceResult<PurchaseOrderDTO>> GetPurchaseOrder(Guid id);
        public Task<ServiceResultType> AddItem(Guid id, PurchaseOrderItemDTO item);
        public Task<ServiceResultType> RemoveItem(Guid id, Guid productId);
    }
}
