namespace MessageContracts.AddInventorySagaMessages
{
    public interface IItemAddedToInventory
    {
        public Guid POItemId { get; set; }
    }
}
