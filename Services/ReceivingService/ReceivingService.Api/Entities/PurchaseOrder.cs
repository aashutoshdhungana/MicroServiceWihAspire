using ReceivingService.Api.Entities.Shared;

namespace ReceivingService.Api.Entities
{
    public class PurchaseOrder : Entity
    {
        // For EF Core
        private PurchaseOrder() { }
        public string OrderNumber { get; private set; }
        public DateTime OrderDate { get; private set; }
        public Guid SupplierId { get; private set; }
        public PurchaseOrderStatus Status { get; private set; }
        public IReadOnlyCollection<PurchaseOrderItem> PurchaseOrderItems => _items.AsReadOnly();

        private List<PurchaseOrderItem> _items = new();

        public PurchaseOrder(string orderNumber, Guid supplierId) : base()
        {
            OrderNumber = orderNumber;
            SupplierId = supplierId;
            OrderDate = DateTime.UtcNow;
            Status = PurchaseOrderStatus.Pending;
        }

        public void AddItem(Guid productId, int quantity, double unitPrice)
        {
            if (Status != PurchaseOrderStatus.Pending)
                throw new InvalidOperationException("Cannot add items to a non-pending purchase order.");

            var existingItem = _items.FirstOrDefault(x => x.ProductId == productId);
            if (existingItem == null)
            {
                _items.Add(new PurchaseOrderItem(productId, Id, quantity, unitPrice));
            }
            else
            {
                existingItem.IncreaseQuantity(quantity);
            }

            UpdatedAt = DateTime.UtcNow;
        }

        public PurchaseOrderItem RemoveItem(Guid productId)
        {
            if (Status != PurchaseOrderStatus.Pending)
                throw new InvalidOperationException("Cannot remove items from a non-pending purchase order.");

            var existingItem = _items.FirstOrDefault(y => y.ProductId == productId);
            if (existingItem == null) throw new InvalidOperationException("Item not found in the purchase order.");

            _items.Remove(existingItem);
            UpdatedAt = DateTime.UtcNow;
            return existingItem;
        }

        public void Approve()
        {
            if (!PurchaseOrderItems.Any()) throw new InvalidOperationException("Cannot approve an empty purchaseo order.");

            Status = PurchaseOrderStatus.Approved;
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkAsReceived()
        {
            if (Status != PurchaseOrderStatus.Approved)
                throw new InvalidOperationException("Only approved purchase orders can be received.");

            foreach (var item in PurchaseOrderItems)
            {
                item.Receive();
            }
            Status = PurchaseOrderStatus.Received;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Cancel()
        {
            if (Status == PurchaseOrderStatus.Received)
                throw new InvalidOperationException("Cannot cancel received purchase order.");

            Status = PurchaseOrderStatus.Cancelled;
            UpdatedAt = DateTime.UtcNow;
        }

        public double GetTotalAmount => _items.Aggregate(0.00, (total, item) => total + item.TotalPrice);
    }
}
