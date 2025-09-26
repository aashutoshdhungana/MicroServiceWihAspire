using InventoryService.Api.Constants;
using InventoryService.Api.Infrastructure.Data;
using InventoryService.Api.Interfaces;
using InventoryService.Api.Messages;
using MassTransit;
using MessageContracts.AddInventorySagaMessages;

namespace InventoryService.Api.MessageHandlers
{
    public class AddItemToInventoryHandler(
        IInventoryItemService inventoryItemService) : IConsumer<IAddItemToInventory>
    {
        public async Task Consume(ConsumeContext<IAddItemToInventory> context)
        {
            try
            {
                var inventoryAddedResult = await inventoryItemService.AddInventoryItemToStock(context.Message.ProductId,
                    context.Message.POItemId,
                    context.Message.Quantity,
                    context.Message.UnitPrice,
                    context.Message.StorageLocation
                );
            }
            catch (Exception)
            {
                // TODO log
                await context.Publish<IFailedToAddItemtoInventory>(new FailedToAddItemToInventory(context.Message.POItemId));
            }
        }
    }
}
