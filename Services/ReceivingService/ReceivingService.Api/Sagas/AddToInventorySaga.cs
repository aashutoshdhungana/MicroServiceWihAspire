using MassTransit;
using MessageContracts.AddInventorySagaMessages;
using ReceivingService.Api.Messages;

namespace ReceivingService.Api.Sagas
{
    // This is the saga state machine that handles state of the application and orchestrates events based on the current state and received events
    public class AddToInventorySaga : MassTransitStateMachine<AddToInventorySagaData>
    {
        // update the status receiving to processing
        // emit event 
        public State ProcessingInventory { get; private set; } = null!;
        public State UpdatingPOItemAfterSuccess { get; private set; } = null!;
        public State UpdatingPOItemAfterFailure { get; private set; } = null!;

        public Event<ItemSubmittedForInventory> ItemSubmittedForInventory { get; private set; }
        public Event<IItemAddedToInventory> ItemAddedToInventory { get; private set; }
        public Event<IFailedToAddItemtoInventory> FailedToAddItemToInventory { get; private set; }
        public Event<UpdatedPOItemAfterProcessing> UpdatedPOItemAfterProcessing { get; private set; }


        public AddToInventorySaga()
        {
            InstanceState(x => x.CurrentState);

            Event(() => ItemSubmittedForInventory, x => x.CorrelateById(m => m.Message.POItemId));
            Event(() => ItemAddedToInventory, x => x.CorrelateById(m => m.Message.POItemId));
            Event(() => FailedToAddItemToInventory, x => x.CorrelateById(m => m.Message.POItemId));
            Event(() => UpdatedPOItemAfterProcessing, x => x.CorrelateById(m => m.Message.POItemId));

            Initially(
                When(ItemSubmittedForInventory)
                .Then(context =>
                {
                    context.Saga.POItemId = context.Message.POItemId;
                    context.Saga.ProductId = context.Message.ProductId;
                    context.Saga.Quantity = context.Message.Quantity;
                    context.Saga.UnitPrice  = context.Message.UnitPrice;
                    context.Saga.StorageLocation = context.Message.StorageLocation;
                })
                .TransitionTo(ProcessingInventory)
                .ThenAsync(async context =>
                {
                    await context.Publish<IAddItemToInventory>(
                        new AddItemToInventory(
                            context.Saga.POItemId,
                            context.Saga.ProductId,
                            context.Saga.Quantity,
                            context.Saga.UnitPrice,
                            context.Saga.StorageLocation
                        )
                    );
                })
            );

            During(ProcessingInventory,
                When(ItemAddedToInventory)
                .Then(context =>
                {
                    context.Saga.POItemId = context.Message.POItemId;
                })
                .TransitionTo(UpdatingPOItemAfterSuccess)
                .ThenAsync(async (context) =>
                {
                    await context.Publish(
                        new UpdatePOItemAfterSuccess(context.Saga.POItemId)
                    );
                }),
                When(FailedToAddItemToInventory)
                .Then(context =>
                {
                    context.Saga.POItemId = context.Message.POItemId;
                })
                .TransitionTo(UpdatingPOItemAfterFailure)
                .ThenAsync(async (context) =>
                {
                    await context.Publish(
                        new UpdatePOItemAfterFailure(context.Saga.POItemId)
                    );
                })
            );

            During(UpdatingPOItemAfterSuccess, UpdatingPOItemAfterFailure,
                When(UpdatedPOItemAfterProcessing)
                .Finalize());

            SetCompletedWhenFinalized();
        }
    }
}
