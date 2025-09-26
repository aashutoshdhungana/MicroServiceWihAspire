namespace ReceivingService.Api.DTOs
{
    public class CreatePurchaseOrderItemDTO
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
    }
}
