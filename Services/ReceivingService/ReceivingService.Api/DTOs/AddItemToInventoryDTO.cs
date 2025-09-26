namespace ReceivingService.Api.DTOs
{
    public class AddItemToInventoryDTO
    {
        public Guid PurchaseOrderItemId { get; set; }
        public string StorageLocation { get; set; }
    }
}
