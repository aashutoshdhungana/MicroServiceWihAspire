using ReceivingService.Api.Entities.Shared;

namespace ReceivingService.Api.Entities
{
    public class PurchaseOrderItem : Entity
    {
        public Guid ProductId { get; private set; }
        public Guid PurchaseOrderId { get; private set; }
        public Guid? InspectionId { get; private set; }
        public int Quantity { get; private set; }
        public double UnitPrice { get; private set; }
        public double TotalPrice => UnitPrice * Quantity;
        public PurchaseOrderItemStatus Status { get; private set; }
        public Inspection? Inspection { get; private set; }
        private PurchaseOrderItem() { }
        public PurchaseOrderItem(Guid productId, Guid purchaseOrderId, int quantity, double unitPrice)
        {
            PurchaseOrderId = purchaseOrderId;
            ProductId = productId;
            Quantity = quantity;
            UnitPrice = unitPrice;
            Status = PurchaseOrderItemStatus.Pending;
        }

        public void IncreaseQuantity(int quantity)
        {
            Quantity += quantity;
            UpdatedAt = DateTime.UtcNow;
        }

        public void DecreaseQuantity(int quantity)
        {
            if (quantity > Quantity) throw new InvalidOperationException("Cannot remove more than existing quantity");
            Quantity -= quantity;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Receive()
        {
            if (Status != PurchaseOrderItemStatus.Pending)
                throw new InvalidOperationException("Cannot receive non pending items.");
            Status = PurchaseOrderItemStatus.Received;
            UpdatedAt = DateTime.UtcNow;
        }

        public void SendItemForInventoryProcessing()
        {
            if (Status != PurchaseOrderItemStatus.Inspected)
                throw new InvalidOperationException("Only inspected items can be sent to inventory.");
            if (Inspection == null || Inspection.AcceptedQuantity <= 0) throw new InvalidOperationException("Inventory is not eligible to add to inventory.");

            Status = PurchaseOrderItemStatus.Processing;
            UpdatedAt = DateTime.UtcNow;
        }

        public void CancelInventoryProccess()
        {
            if (Status != PurchaseOrderItemStatus.Processing)
                throw new InvalidOperationException("Only items in processing can be added to inventory.");
            Status = PurchaseOrderItemStatus.FailedToAddToInventory;
            UpdatedAt = DateTime.UtcNow;
        }

        public void SetAddedToInventory()
        {
            if (Status != PurchaseOrderItemStatus.Processing)
                throw new InvalidOperationException("Only items in processing can be added to inventory.");
            Status = PurchaseOrderItemStatus.AddedToInventory;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Cancel()
        {
            if (Status != PurchaseOrderItemStatus.Pending)
                throw new InvalidOperationException("Cannot receive non pending items.");

            Status = PurchaseOrderItemStatus.OrderCanceled;
            UpdatedAt = DateTime.UtcNow;
        }

        public void AddInsepctionDetail(int acceptedQuantity, InspectionResult result)
        {
            if (Status != PurchaseOrderItemStatus.Received || Inspection != null)
                throw new InvalidOperationException("Only received items can be set as inspected.");

            Inspection = new Inspection(Id, acceptedQuantity, result);
            Status = PurchaseOrderItemStatus.Inspected;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}