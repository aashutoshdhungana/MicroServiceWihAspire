using Mapster;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using ReceivingService.Api.Constants;
using ReceivingService.Api.DTOs;
using ReceivingService.Api.Infrastructure.Data;
using ReceivingService.Api.Interfaces;
using ReceivingService.Api.Messages;

namespace ReceivingService.Api.Services
{
    public class PurchaseOrderItemService(ReceivingDbContext dbContext, IPublishEndpoint publishEndpoint) : IPurchaseOrderItemService
    {
        public async Task<ServiceResultType> AddedItemToInventory(Guid id)
        {
            var purchaseOrderItem = await dbContext.PurchaseOrderItems.FindAsync(id);
            if (purchaseOrderItem == null) return ServiceResultType.Failed;
            purchaseOrderItem.SetAddedToInventory();
            await dbContext.SaveChangesAsync();
            await publishEndpoint.Publish(new UpdatedPOItemAfterProcessing(id));
            return ServiceResultType.Success;
        }

        public async Task<ServiceResultType> AddInspectionDetails(InsepctionDTO inspectionDetails)
        {
            var purchaseOrderItem = await dbContext.PurchaseOrderItems.Where(x => x.Id == inspectionDetails.PurchaseOrderItemId)
                .Include(x => x.Inspection)
                .FirstOrDefaultAsync();
            if (purchaseOrderItem == null) return ServiceResultType.Failed;

            if (purchaseOrderItem.Status != Entities.PurchaseOrderItemStatus.Received) return ServiceResultType.Failed;
            purchaseOrderItem.AddInsepctionDetail(inspectionDetails.AcceptedQuantity, inspectionDetails.InspectionResult);
            dbContext.Inspections.Add(purchaseOrderItem.Inspection);
            await dbContext.SaveChangesAsync();
            return ServiceResultType.Success;
        }

        public async Task<ServiceResultType> AddItemToInventory(Guid id, string storageLocation)
        {
            var item = await dbContext.PurchaseOrderItems.Where(x => x.Id == id)
                .Include(x => x.Inspection).FirstOrDefaultAsync();
            
            if (item == null || item.Inspection == null) return ServiceResultType.Failed;
            
            item.SendItemForInventoryProcessing();
            
            await publishEndpoint.Publish(
                new ItemSubmittedForInventory(
                    item.Id, 
                    item.ProductId, 
                    item.Inspection.AcceptedQuantity, 
                    item.UnitPrice, 
                    storageLocation
                ));

            await dbContext.SaveChangesAsync();
            return ServiceResultType.Success;
        }

        public async Task<ServiceResultType> CancelAddingToInventory(Guid id)
        {
            var purchaseOrderItem = await dbContext.PurchaseOrderItems.FindAsync(id);
            if (purchaseOrderItem == null) return ServiceResultType.Failed;
            purchaseOrderItem.CancelInventoryProccess();
            await publishEndpoint.Publish(new UpdatedPOItemAfterProcessing(id));
            await dbContext.SaveChangesAsync();
            return ServiceResultType.Success;
        }

        public async Task<IEnumerable<PurchaseOrderItemDTO>> GetReceivedItems()
        {
            var items = await dbContext.PurchaseOrderItems
                .Where(x => x.Status == Entities.PurchaseOrderItemStatus.Received)
                .ToListAsync();
            return items.Adapt<IEnumerable<PurchaseOrderItemDTO>>();
        }
    }
}
