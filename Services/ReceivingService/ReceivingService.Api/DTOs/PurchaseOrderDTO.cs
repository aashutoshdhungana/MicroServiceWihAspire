using ReceivingService.Api.Models;

namespace ReceivingService.Api.DTOs
{
    public class PurchaseOrderDTO
    {
        public string Id { get; set; }
        public string OrderNumber { get; set; }
        public string OrderDate { get; set; }
        public Guid SupplierId { get; set; }
        public string Status { get; set; }
        public string CreatedDate { get; set; }
        public string UpdatedDate { get; set; }
        public List<PurchaseOrderItemDTO> Items { get; set; }
    }
}
