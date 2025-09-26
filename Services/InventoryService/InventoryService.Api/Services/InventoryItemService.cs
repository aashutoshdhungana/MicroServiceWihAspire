using InventoryService.Api.Constants;
using InventoryService.Api.Entities;
using InventoryService.Api.Infrastructure.Data;
using InventoryService.Api.Interfaces;
using InventoryService.Api.Messages;
using InventoryService.Api.Models;
using MassTransit;
using MessageContracts.AddInventorySagaMessages;

namespace InventoryService.Api.Services
{
    public class InventoryItemService(InventoryDbContext inventoryDbContext, IPublishEndpoint publishEndpoint) : IInventoryItemService
    {
        public async Task<ServiceResult<Guid>> AddInventoryItemToStock(Guid productId, Guid pOItemId, int quantity, double unitPrice, string storageLocation)
        {
            var product = await inventoryDbContext.Products.FindAsync(productId);
            if (product == null)
            {
                await publishEndpoint.Publish<IFailedToAddItemtoInventory>(new FailedToAddItemToInventory(pOItemId));
                return new ServiceResult<Guid>(ServiceResultType.Failed);
            }

            var isPOItemIdProcessed = inventoryDbContext.InventoryItems.Where(x => x.POItemId == pOItemId).Any();
            if (isPOItemIdProcessed)
            {
                await publishEndpoint.Publish<IFailedToAddItemtoInventory>(new FailedToAddItemToInventory(pOItemId));
                return new ServiceResult<Guid>(ServiceResultType.Failed);
            }
            var inventoryItem = new InventoryItem(pOItemId, productId, storageLocation, unitPrice, quantity);
            inventoryDbContext.Add(inventoryItem);
            product.UpdateStock(quantity);

            await publishEndpoint.Publish<IItemAddedToInventory>(new ItemAddedToInventory(pOItemId));
            await inventoryDbContext.SaveChangesAsync();
            return new ServiceResult<Guid>(ServiceResultType.Success, inventoryItem.Id);
        }
    }
}
