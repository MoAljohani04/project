using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrdersService.Data;
using OrdersService.Models;

namespace OrdersService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly OrdersContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public OrdersController(OrdersContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            if (User.IsInRole("Admin"))
            {
                return await _context.Orders.ToListAsync();
            }

            var userId = CurrentUserId();
            return await _context.Orders.Where(o => o.UserId == userId).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            if (!User.IsInRole("Admin") && order.UserId != CurrentUserId())
            {
                return Forbid();
            }

            return order;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrder(int id, Order order)
        {
            if (id != order.Id)
            {
                return BadRequest();
            }

            var dbOrder = await _context.Orders.FindAsync(id);
            if (dbOrder == null)
            {
                return NotFound();
            }

            if (!User.IsInRole("Admin") && dbOrder.UserId != CurrentUserId())
            {
                return Forbid();
            }

            dbOrder.Quantity = order.Quantity;
            dbOrder.Status = order.Status;
            dbOrder.TotalPrice = dbOrder.UnitPrice * order.Quantity;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Order>> PostOrder(Order order)
        {
            if (order.Quantity <= 0)
            {
                return BadRequest("Quantity must be greater than zero");
            }

            order.Id = 0;
            order.UserId = CurrentUserId();
            order.TotalPrice = order.UnitPrice * order.Quantity;
            order.OrderDate = DateTime.Now;
            if (string.IsNullOrEmpty(order.Status))
            {
                order.Status = "Pending";
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetOrder", new { id = order.Id }, order);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            if (!User.IsInRole("Admin") && order.UserId != CurrentUserId())
            {
                return Forbid();
            }

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("buy")]
        public async Task<ActionResult<Order>> Buy(BuyRequest request)
        {
            if (request.Quantity <= 0)
            {
                return BadRequest("Quantity must be greater than zero");
            }

            var client = _httpClientFactory.CreateClient("items");
            client.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(Request.Headers.Authorization.ToString());

            var itemResponse = await client.GetAsync("api/Items/" + request.ItemId);
            if (itemResponse.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound("Item not found");
            }

            var item = await itemResponse.Content.ReadFromJsonAsync<Item>();
            if (item.Stock < request.Quantity)
            {
                return BadRequest("Not enough stock");
            }

            var stockResponse = await client.PutAsync("api/Items/" + item.Id + "/stock/" + request.Quantity, null);
            if (!stockResponse.IsSuccessStatusCode)
            {
                return BadRequest("Not enough stock");
            }

            var order = new Order
            {
                UserId = CurrentUserId(),
                ItemId = item.Id,
                ItemName = item.Name,
                Quantity = request.Quantity,
                UnitPrice = item.Price,
                TotalPrice = item.Price * request.Quantity,
                OrderDate = DateTime.Now,
                Status = "Completed"
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetOrder", new { id = order.Id }, order);
        }

        private int CurrentUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        }
    }
}
