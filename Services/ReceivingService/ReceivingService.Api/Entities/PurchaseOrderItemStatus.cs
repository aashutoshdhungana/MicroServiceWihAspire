namespace ReceivingService.Api.Entities
{
    public enum PurchaseOrderItemStatus
    {
        Pending,
        Received,
        OrderCanceled,
        Inspected,
        Processing,
        AddedToInventory,
        FailedToAddToInventory,
    }
}