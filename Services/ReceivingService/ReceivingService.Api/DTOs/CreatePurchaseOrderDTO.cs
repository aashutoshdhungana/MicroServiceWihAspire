namespace ReceivingService.Api.DTOs
{
    public class CreatePurchaseOrderDTO
    {
        public string OrderNumber { get; set; }
        public Guid SupplierId { get; set; }
        public List<CreatePurchaseOrderItemDTO> Items { get; set; }
    }
}
