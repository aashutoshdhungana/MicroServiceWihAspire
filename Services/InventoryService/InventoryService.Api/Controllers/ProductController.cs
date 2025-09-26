using InventoryService.Api.Constants;
using InventoryService.Api.Entities;
using InventoryService.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InventoryService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(IProductService productService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var serviceResult = await productService.GetProducts();
            if (serviceResult.ResultType == ServiceResultType.Failed) return BadRequest();
            return Ok(serviceResult.Result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(Guid id)
        {
            var result = await productService.GetProduct(id);
            if (result.ResultType == ServiceResultType.Failed) return BadRequest();
            return Ok(result.Result);
        }

        [HttpGet("{id}/stock")]
        public async Task<IActionResult> GetProductStock(Guid id)
        {
            var serviceResult = await productService.GetProductStock(id);
            if (serviceResult.ResultType == ServiceResultType.Failed) return BadRequest();
            return Ok(serviceResult.Result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(string name)
        {
            var serviceResult = await productService.CreateProduct(name);
            if (serviceResult.ResultType == ServiceResultType.Failed) return BadRequest();
            return CreatedAtAction(nameof(GetProduct), new { id = serviceResult.Result }, null);
        }
        // Update and delete next
    }
}
