using MassTransit;
using Microsoft.EntityFrameworkCore;
using ReceivingService.Api.Entities;
using ReceivingService.Api.Sagas;

namespace ReceivingService.Api.Infrastructure.Data
{
    public class ReceivingDbContext : DbContext
    {
        public ReceivingDbContext(DbContextOptions<ReceivingDbContext> options) : base(options)
        {
        }

        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
        public DbSet<PurchaseOrderItem> PurchaseOrderItems { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Inspection> Inspections { get; set; }
        public DbSet<AddToInventorySagaData> AddToInventorySagaData { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<PurchaseOrder>(x =>
            {
                x.HasMany(e => e.PurchaseOrderItems)
                .WithOne()
                .HasForeignKey(e => e.PurchaseOrderId)
                .OnDelete(DeleteBehavior.Cascade);

                x.Navigation(x => x.PurchaseOrderItems)
                    .UsePropertyAccessMode(PropertyAccessMode.Field)
                    .HasField("_items");
            });

            modelBuilder.Entity<AddToInventorySagaData>().HasKey(x => x.CorrelationId);
            //Outbox config
            modelBuilder.AddInboxStateEntity();
            modelBuilder.AddOutboxMessageEntity();
            modelBuilder.AddOutboxStateEntity();
        }
    }
}
