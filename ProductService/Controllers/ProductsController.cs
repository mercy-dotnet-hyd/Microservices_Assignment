using Microsoft.AspNetCore.Mvc;
using ProductService.Models;

namespace ProductService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        // in-memory store
        private static readonly List<Product> _products = new() {
            new Product { Id = 1, Name = "Pen", Price = 10.5 },
            new Product { Id = 2, Name = "Notebook", Price = 50 }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll() => Ok(_products);

        [HttpGet("{id:int}")]
        public ActionResult<Product?> GetById(int id)
        {
            var p = _products.FirstOrDefault(x => x.Id == id);
            if (p == null) return NotFound();
            return Ok(p);
        }

        [HttpPost]
        public ActionResult<Product> Create(Product product)
        {
            if (_products.Any(x => x.Id == product.Id)) return Conflict("Id exists");
            _products.Add(product);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }
    }
}