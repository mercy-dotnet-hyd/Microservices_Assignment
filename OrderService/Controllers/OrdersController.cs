using Microsoft.AspNetCore.Mvc;
using OrderService.Models;
using OrderService.Services;
using OrderService.ProductServiceContract;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private static readonly List<Order> _orders = new();
        private readonly ProductApiClient _productApi;

        public OrdersController(ProductApiClient productApi)
        {
            _productApi = productApi;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Order>> GetAll() => Ok(_orders);

        [HttpPost]
        public async Task<ActionResult<Order>> Create(OrderCreateDto dto)
        {
            // 1. fetch product details from ProductService
            var product = await _productApi.GetProductByIdAsync(dto.ProductId);
            if (product == null) return BadRequest("Product not found");

            // 2. calculate total
            var total = dto.Quantity * product.Price;

            var order = new Order
            {
                Id = _orders.Count + 1,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                TotalPrice = total
            };

            _orders.Add(order);
            return CreatedAtAction(nameof(GetAll), new { id = order.Id }, order);
        }
    }
}