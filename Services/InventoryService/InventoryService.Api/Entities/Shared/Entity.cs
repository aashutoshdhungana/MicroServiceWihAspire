namespace InventoryService.Api.Entities.Shared
{
    public class Entity
    {
        protected Entity()
        {
            Id = Guid.NewGuid();
            IsDeleted = false;
            CreatedAt = DateTime.UtcNow;
        }

        protected void Delete()
        {
            IsDeleted = true;
        }

        public Guid Id { get; protected set; }
        public bool IsDeleted { get; protected set; }
        public DateTime CreatedAt { get; protected set; }
        public DateTime? UpdatedAt { get; protected set; }
    }
}
