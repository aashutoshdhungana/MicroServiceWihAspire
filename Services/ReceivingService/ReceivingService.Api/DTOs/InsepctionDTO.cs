using ReceivingService.Api.Entities;

namespace ReceivingService.Api.DTOs
{
    public class InsepctionDTO
    {
        public Guid PurchaseOrderItemId { get; set; }
        public int AcceptedQuantity { get; set; }
        public InspectionResult InspectionResult { get; set; }
    }
}
