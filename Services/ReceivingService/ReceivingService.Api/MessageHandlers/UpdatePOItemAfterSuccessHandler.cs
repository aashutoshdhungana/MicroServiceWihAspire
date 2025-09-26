using MassTransit;
using ReceivingService.Api.Interfaces;
using ReceivingService.Api.Messages;

namespace ReceivingService.Api.MessageHandlers
{
    public class UpdatePOItemAfterSuccessHandler(IPurchaseOrderItemService purchaseOrderItemService) : IConsumer<UpdatePOItemAfterSuccess>
    {
        public async Task Consume(ConsumeContext<UpdatePOItemAfterSuccess> context)
        {
            await purchaseOrderItemService.AddedItemToInventory(context.Message.POItemId);
        }
    }
}
