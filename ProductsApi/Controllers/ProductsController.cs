using Microsoft.AspNetCore.Mvc;
using ProductsApi.Models;

namespace ProductsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Description = "Gaming laptop", Price = 1200, Quantity = 5 },
                new Product { Id = 2, Name = "Headphones", Description = "Bluetooth headphones", Price = 150, Quantity = 20 },
                new Product { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 90, Quantity = 15 }
            };

            return Ok(products);
        }
    }
}
