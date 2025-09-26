using Microsoft.AspNetCore.Mvc;
using ReceivingService.Api.Constants;
using ReceivingService.Api.DTOs;
using ReceivingService.Api.Interfaces;

namespace ReceivingService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseOrderController : ControllerBase
    {
        private readonly IPurchaseOrderService _purchaseOrderService;
        public PurchaseOrderController(IPurchaseOrderService purchaseOrderService)
        {
            _purchaseOrderService = purchaseOrderService;
        }

        [HttpGet]

        public async Task<ActionResult<IEnumerable<PurchaseOrderDTO>>> GetPurchaseOrders()
        {
            var purchaseOrders = await _purchaseOrderService.GetPurchaseOrders();
            return Ok(purchaseOrders);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PurchaseOrderDTO>> GetPurchaseOrder(Guid id)
        {
            return Ok((await _purchaseOrderService.GetPurchaseOrder(id)).Result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePurchaseOrderDTO orderDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _purchaseOrderService.CreatePurchaseOrder(orderDTO);

            if (result == null || result.ResultType == ServiceResultType.Failed)
                return BadRequest("Failed to create the purchase order.");

            return CreatedAtAction(nameof(GetPurchaseOrder), new { id = result.Result }, null);
        }

        [HttpPut("{id}/AddItem")]
        public async Task<IActionResult> AddItemToPurchaseOrder(Guid id, [FromBody] PurchaseOrderItemDTO purchaseOrderItem)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _purchaseOrderService.AddItem(id, purchaseOrderItem);
            if (result == ServiceResultType.Failed)
                return BadRequest("Failed to add item to the purchase order.");
            return Ok();
        }

        [HttpDelete("{id}/RemoveItem")]
        public async Task<IActionResult> RemoveItemFromPurchaseOrder(Guid id, [FromBody] Guid productId)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _purchaseOrderService.RemoveItem(id, productId);
            if (result == ServiceResultType.Failed)
                return BadRequest("Failed to add item to the order.");

            return Ok();
        }

        [HttpPatch("{id}/Approve")]
        public async Task<IActionResult> ApprovePurchaseOrder(Guid id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _purchaseOrderService.ApprovePurchaseOrder(id);
            if (result == ServiceResultType.Failed)
                return BadRequest("Failed to approve the order.");

            return Ok();
        }

        [HttpPatch("{id}/Receive")]
        public async Task<IActionResult> ReceivePurchaseOrder(Guid id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _purchaseOrderService.MarkPurchaseOrderAsReceived(id);
            if (result == ServiceResultType.Failed)
                return BadRequest("Failed to approve the order.");

            return Ok();
        }

        [HttpPatch("{id}/Cancel")]
        public async Task<IActionResult> CancelPurchaseOrder(Guid id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _purchaseOrderService.CancelPurchase(id);
            if (result == ServiceResultType.Failed)
                return BadRequest("Failed to approve the order.");

            return Ok();
        }
    }
}
