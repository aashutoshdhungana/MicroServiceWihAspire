using ReceivingService.Api.Entities;

namespace ReceivingService.Api.DTOs
{
    public class PurchaseOrderItemDTO
    {
        public string Id { get; set; }
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
        public string Status { get; set; }
    }
}