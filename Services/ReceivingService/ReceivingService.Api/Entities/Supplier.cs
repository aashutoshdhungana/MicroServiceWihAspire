using ReceivingService.Api.Entities.Shared;

namespace ReceivingService.Api.Entities
{
    public class Supplier : Entity
    {
        private Supplier() { }

        public Supplier(string name) : base()
        {
            Name = name;
        }
        public string Name { get; private set; }
    }
}
