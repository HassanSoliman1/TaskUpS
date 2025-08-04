using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TASK_UPSK.Models;

namespace TASK_UPSK.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly ApiDbContext context;

        public OrdersController(ApiDbContext _context)
        {
            context = _context;
        }

        [HttpGet]
        public IActionResult GetAllOrders()
        {
            var orders = context.Orders.ToList();
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public IActionResult GetOrderById(int id)
        {

            var order = context.Orders.Find(id);
            if (order == null)
                return BadRequest($"not found order by {id}");

           return Ok(order);

        }


        [HttpPost]
        public IActionResult AddOrder([FromBody] Order order)
        {
            if (order == null)
                return BadRequest("Order data is required.");

            context.Orders.Add(order);
            context.SaveChanges();

            return Ok(order);
        }


        [HttpPut("{id}")]

        public IActionResult UpdateOrder(int id, [FromBody] Order order)
        {
            var existOD = context.Orders.Find(id);
            if (existOD == null)
                return BadRequest($"not found order by {id}");

            existOD.CustomerId = order.CustomerId;
            existOD.OrderDate = order.OrderDate;
            existOD.TotalAmount = order.TotalAmount;

            context.SaveChanges();
            return Ok(existOD);
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            var existOD = context.Orders.Find(id);
            if (existOD == null)
                return BadRequest($"not found order by {id}");

            context.Remove(existOD);
            context.SaveChanges();

            return Ok(existOD);
        }
    }
}
