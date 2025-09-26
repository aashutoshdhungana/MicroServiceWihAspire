using InventoryService.Api.Entities.Shared;

namespace InventoryService.Api.Entities
{
    public class Product : Entity
    {
        public Product(string name)
        {
            Name = name;
            Stock = 0;
        }
        public string Name { get; private set; }
        public int Stock { get; private set; }
        public void UpdateStock(int quantity)
        {
            Stock += quantity;
        }
    }
}
