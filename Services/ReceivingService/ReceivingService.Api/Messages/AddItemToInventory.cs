using MessageContracts.AddInventorySagaMessages;

namespace ReceivingService.Api.Messages
{
    public record AddItemToInventory : IAddItemToInventory
    {
        public AddItemToInventory(Guid poItemId, Guid productId, int quantity, double unitPrice, string storageLocation)
        {
            POItemId = poItemId;
            ProductId = productId;
            Quantity = quantity;
            UnitPrice = unitPrice;
            StorageLocation = storageLocation;
        }

        public Guid POItemId { get; set; }
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
        public string StorageLocation { get; set; }
    }
}
