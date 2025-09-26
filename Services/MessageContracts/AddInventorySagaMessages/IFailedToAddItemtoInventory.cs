namespace MessageContracts.AddInventorySagaMessages
{
    public interface IFailedToAddItemtoInventory
    {
        public Guid POItemId { get; set; }
    }
}
