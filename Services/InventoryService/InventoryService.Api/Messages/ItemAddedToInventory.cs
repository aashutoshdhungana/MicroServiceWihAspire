using MessageContracts.AddInventorySagaMessages;

namespace InventoryService.Api.Messages
{
    public record ItemAddedToInventory : IItemAddedToInventory
    {
        public ItemAddedToInventory(Guid poItemId)
        {
            POItemId = poItemId;
        }
        public Guid POItemId { get; set; }
    }
}
