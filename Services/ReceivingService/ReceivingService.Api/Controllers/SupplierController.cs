using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReceivingService.Api.Entities;
using ReceivingService.Api.Infrastructure.Data;

namespace ReceivingService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierController(ReceivingDbContext dbContext) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateSupplier([FromBody] string name)
        {
            var supplier = new Supplier(name);
            dbContext.Suppliers.Add(supplier);
            await dbContext.SaveChangesAsync();
            return Ok(supplier.Id);
        }

        [HttpGet]
        public async Task<IActionResult> GetSuppliers()
        {
            var suppliers = await dbContext.Suppliers.ToListAsync();
            return Ok(suppliers);
        }
    }
}
