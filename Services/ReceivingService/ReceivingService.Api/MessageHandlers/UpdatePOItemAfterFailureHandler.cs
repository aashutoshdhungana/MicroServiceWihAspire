using MassTransit;
using ReceivingService.Api.Interfaces;
using ReceivingService.Api.Messages;

namespace ReceivingService.Api.MessageHandlers
{
    public class UpdatePOItemAfterFailureHandler(IPurchaseOrderItemService purchaseOrderItemService) : IConsumer<UpdatePOItemAfterFailure>
    {
        public async Task Consume(ConsumeContext<UpdatePOItemAfterFailure> context)
        {
            await purchaseOrderItemService.CancelAddingToInventory(context.Message.POItemId);
        }
    }
}
