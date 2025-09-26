using MassTransit;

namespace ReceivingService.Api.Sagas
{
    public class AddToInventorySagaData : SagaStateMachineInstance
    {
        public Guid CorrelationId { get; set; }
        public string CurrentState { get; set; }
        public Guid POItemId { get; set; }
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
        public string StorageLocation { get; set; }
    }
}
