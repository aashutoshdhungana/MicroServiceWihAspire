using MessageContracts.AddInventorySagaMessages;

namespace InventoryService.Api.Messages
{
    public class FailedToAddItemToInventory : IFailedToAddItemtoInventory
    {
        public FailedToAddItemToInventory(Guid poItemId)
        {
            POItemId = poItemId;
        }
        public Guid POItemId { get; set; }
    }
}
