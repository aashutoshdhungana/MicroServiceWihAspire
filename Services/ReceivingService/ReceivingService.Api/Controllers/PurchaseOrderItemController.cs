using Microsoft.AspNetCore.Mvc;
using ReceivingService.Api.Constants;
using ReceivingService.Api.DTOs;
using ReceivingService.Api.Interfaces;

namespace ReceivingService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseOrderItemController : ControllerBase
    {
        private readonly IPurchaseOrderItemService _purchaseOrderItemService;
        public PurchaseOrderItemController(IPurchaseOrderItemService purchaseOrderItemService)
        {
            _purchaseOrderItemService = purchaseOrderItemService;
        }

        [HttpPatch("inspection")]
        public async Task<IActionResult> AddInspectionDetails(InsepctionDTO inspectionDTO)
        {s
            var result = await _purchaseOrderItemService.AddInspectionDetails(inspectionDTO);
            if (result == ServiceResultType.Failed)
                return BadRequest("Failed to add inspection details.");
            return Ok();
        }

        [HttpPost("addToInventory")]
        public async Task<IActionResult> AddItemToInventory(AddItemToInventoryDTO addItemToInventoryDTO)
        {
            var result = await _purchaseOrderItemService.AddItemToInventory(addItemToInventoryDTO.PurchaseOrderItemId, addItemToInventoryDTO.StorageLocation);
            if (result == ServiceResultType.Failed)
                return BadRequest("Failed to add to inventory.");
            return Ok();
        }

        [HttpGet("received")]
        public async Task<ActionResult<IEnumerable<PurchaseOrderItemDTO>>> GetReceivedItems()
        {
            var result = await _purchaseOrderItemService.GetReceivedItems();
            return Ok(result);
        }
    }
}
