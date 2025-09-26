using Mapster;
using Microsoft.EntityFrameworkCore;
using ReceivingService.Api.Constants;
using ReceivingService.Api.DTOs;
using ReceivingService.Api.Entities;
using ReceivingService.Api.Infrastructure.Data;
using ReceivingService.Api.Interfaces;
using ReceivingService.Api.Models;

namespace ReceivingService.Api.Services
{
    public class PurchaseOrderService : IPurchaseOrderService
    {
        private readonly ReceivingDbContext _dbContext;
        public PurchaseOrderService(ReceivingDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        private async Task<PurchaseOrder?> GetPurchaseOrderById(Guid id)
        {
            return await _dbContext.PurchaseOrders.FindAsync(id);
        }

        public async Task<ServiceResult<PurchaseOrderDTO>> GetPurchaseOrder(Guid id)
        {
            var purchaseOrder = await _dbContext.PurchaseOrders.Include(x => x.PurchaseOrderItems).FirstOrDefaultAsync(x => x.Id == id);
            var dto = purchaseOrder.Adapt<PurchaseOrderDTO>();
            return new ServiceResult<PurchaseOrderDTO>(ServiceResultType.Success, dto);
        }

        public async Task<ServiceResultType> CancelPurchase(Guid id)
        {
            var purchaseOrder = await GetPurchaseOrderById(id);
            if (purchaseOrder == null)
                return ServiceResultType.Failed;
            
            purchaseOrder.Cancel();
            await _dbContext.SaveChangesAsync();
            return ServiceResultType.Success;
        }

        public async Task<ServiceResult<Guid>> CreatePurchaseOrder(CreatePurchaseOrderDTO purchaseOrderDTO)
        {
            var purchaseOrder = new PurchaseOrder(purchaseOrderDTO.OrderNumber, purchaseOrderDTO.SupplierId);
            foreach (var item in purchaseOrderDTO.Items)
            {
                purchaseOrder.AddItem(item.ProductId, item.Quantity, item.UnitPrice);
            }
            _dbContext.PurchaseOrders.Add(purchaseOrder);
            await _dbContext.SaveChangesAsync();
            return new ServiceResult<Guid>(ServiceResultType.Success, purchaseOrder.Id);
        }

        public async Task<ServiceResultType> MarkPurchaseOrderAsReceived(Guid id)
        {
            var purchaseOrder = await _dbContext.PurchaseOrders
                .Include(x => x.PurchaseOrderItems)
                .FirstOrDefaultAsync(x => x.Id == id);
            
            if (purchaseOrder == null)
                return ServiceResultType.Failed;

            purchaseOrder.MarkAsReceived();
            await _dbContext.SaveChangesAsync();
            return ServiceResultType.Success;
        }

        public async Task<ServiceResultType> ApprovePurchaseOrder(Guid id)
        {
            var purchaseOrder = await _dbContext.PurchaseOrders
                .Include(x => x.PurchaseOrderItems)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (purchaseOrder == null)
                return ServiceResultType.Failed;

            purchaseOrder.Approve();
            await _dbContext.SaveChangesAsync();
            return ServiceResultType.Success;
        }

        public async Task<ServiceResultType> AddItem(Guid id, PurchaseOrderItemDTO item)
        {
            var purchaseOrder = await _dbContext.PurchaseOrders
                .Include(x => x.PurchaseOrderItems)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (purchaseOrder == null)
                return ServiceResultType.Failed;

            purchaseOrder.AddItem(item.ProductId, item.Quantity, item.UnitPrice);

            await _dbContext.SaveChangesAsync();
            return ServiceResultType.Success;
        }

        public async Task<ServiceResultType> RemoveItem(Guid id, Guid productId)
        {
            var purchaseOrder = await _dbContext.PurchaseOrders
                .Include(x => x.PurchaseOrderItems)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (purchaseOrder == null)
                return ServiceResultType.Failed;

            var removedItem = purchaseOrder.RemoveItem(productId);
            _dbContext.PurchaseOrderItems.Remove(removedItem);

            await _dbContext.SaveChangesAsync();
            return ServiceResultType.Success;
        }

        public async Task<IEnumerable<PurchaseOrderDTO>> GetPurchaseOrders()
        {
            var purchaseOrders = await _dbContext.PurchaseOrders.ToListAsync();
            return purchaseOrders.Adapt<IEnumerable<PurchaseOrderDTO>>();
        }
    }
}
