using InventoryService.Api.Entities.Shared;

namespace InventoryService.Api.Entities
{
    public class InventoryItem : Entity
    {
        private InventoryItem() { }
        public Guid POItemId { get; private set; }
        public Guid ProductId { get; private set; }
        public string StorageLocation { get; private set; }
        public double UnitPrice { get; private set; }
        public int Quantity { get; private set; }
        public virtual Product Product { get; private set; }
        public InventoryItem(Guid pOItemId, Guid productId, string storageLocation, double unitPrice, int quantity)
        {
            POItemId = pOItemId;
            ProductId = productId;
            StorageLocation = storageLocation;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }
    }
}
