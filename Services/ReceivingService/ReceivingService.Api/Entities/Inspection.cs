using ReceivingService.Api.Entities.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReceivingService.Api.Entities
{
    public class Inspection : Entity
    {
        private Inspection() { }
        [ForeignKey("PurchaseOrderItem")]
        public Guid PurchaseOrderItemId { get; private set; }
        public DateTime InspectionDate { get; private set; }
        public int AcceptedQuantity { get; private set; }
        public PurchaseOrderItem PurchaseOrderItem { get; private set; }
        public InspectionResult InspectionResult { get; private set; }
        public Inspection(Guid purchaseOrderItemId, int acceptedQuantity, InspectionResult result) : base()
        {
            PurchaseOrderItemId = purchaseOrderItemId;
            InspectionDate = DateTime.UtcNow;
            AcceptedQuantity = acceptedQuantity;
            InspectionResult = result;
        }
    }
}
