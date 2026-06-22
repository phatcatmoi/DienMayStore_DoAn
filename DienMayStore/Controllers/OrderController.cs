using DienMayStore.Data;
using DienMayStore.Models;
using DienMayStore.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace DienMayStore.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDbContext _context;
        private readonly CartService _cartService;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrderController(
            AppDbContext context,
            CartService cartService,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _cartService = cartService;
            _userManager = userManager;
        }

        public IActionResult Checkout()
        {
            var cart = _cartService.GetCart();
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(string fullName, string phone, string address)
        {
            var cart = _cartService.GetCart();

            if (cart == null || !cart.Any())
                return RedirectToAction("Index", "Cart");

            var user = await _userManager.GetUserAsync(User);
            var order = new Order
            {
                CustomerName = fullName,
                PhoneNumber = phone,
                ShippingAddress = address,
                UserId = user?.Id,
                OrderDate = DateTime.Now,
                TotalAmount = cart.Sum(x => x.Price * x.Quantity),
                OrderStatus = "Chờ xác nhận",

                OrderDetails = cart.Select(x => new OrderDetail
                {
                    ProductId = x.ProductId,
                    ProductName = x.ProductName,
                    Quantity = x.Quantity,
                    Price = x.Price
                }).ToList()
            };

            foreach (var item in cart)
            {
                var product = await _context.Products.FindAsync(item.ProductId);

                if (product != null)
                {
                    product.StockQuantity -= item.Quantity;
                }
            }
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            _cartService.Clear();

            return RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            return View();
        }

        [Authorize]
        [Authorize]
        public async Task<IActionResult> History()
        {
            var user = await _userManager.GetUserAsync(User);

            var orders = await _context.Orders
                .Where(o => o.UserId == user.Id)
                .Include(o => o.OrderDetails)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }
    }
}