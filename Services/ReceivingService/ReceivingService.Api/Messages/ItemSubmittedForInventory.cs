namespace ReceivingService.Api.Messages
{
    public record ItemSubmittedForInventory
    {
        public ItemSubmittedForInventory(Guid poItemId, Guid productId, int quantity, double unitPrice, string storageLocation)
        {
            POItemId = poItemId;
            ProductId = productId;
            Quantity = quantity;
            UnitPrice = unitPrice;
            StorageLocation = storageLocation;
        }
        public Guid POItemId { get; init; }
        public Guid ProductId { get; init; }
        public int Quantity { get; init; }
        public double UnitPrice { get; init; }
        public string StorageLocation { get; init; }
    }
}
