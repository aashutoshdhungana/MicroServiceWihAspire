namespace MessageContracts.AddInventorySagaMessages
{
    public interface IAddItemToInventory
    {
        public Guid POItemId { get; set; }
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
        public string StorageLocation { get; set; }
    }
}
