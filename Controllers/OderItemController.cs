using Microsoft.AspNetCore.Mvc;
using WebAssignmengt2.Models;
using WebAssignmengt2.Repository;

namespace WebAssignment2.Controllers
{
    [ApiController] //Controller Base Class
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderRepository _repo;

        public OrdersController(IConfiguration config)
        {
            _repo = new OrderRepository(config);
        }

        [HttpPost]
        public IActionResult CreateOrder([FromBody] Order order)
        {
            _repo.AddOrder(order);
            return Ok("Order Created");
        }

        [HttpGet("{id}")]
        public IActionResult GetOrder(int id)
        {
            var order = _repo.GetOrderById(id);
            if (order == null)
                return NotFound();

            return Ok(order);
        }

        [HttpGet]
        public IActionResult GetAllOrders()
        {
            var orders = _repo.GetAllOrders();
            return Ok(orders);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            bool deleted = _repo.DeleteOrder(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}

