using DienMayStore.Data;
using DienMayStore.Helpers;
using DienMayStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DienMayStore.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CheckoutController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            if (User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "Home");
            }

            var cart = HttpContext.Session
                .GetObjectFromJson<List<CartItem>>("Cart")
                ?? new List<CartItem>();

            ViewBag.Cart = cart;
            ViewBag.Total = cart.Sum(x => x.Price * x.Quantity);

            return View(new Order());
        }

        [HttpPost]
        public async Task<IActionResult> Index(Order model)
        {
            var cart = HttpContext.Session
                .GetObjectFromJson<List<CartItem>>("Cart")
                ?? new List<CartItem>();

            if (!cart.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Cart = cart;
                ViewBag.Total = cart.Sum(x => x.Price * x.Quantity);

                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);

            model.UserId = user?.Id ?? "";
            model.OrderDate = DateTime.Now;
            model.TotalAmount = cart.Sum(x => x.Price * x.Quantity);
            model.OrderStatus = "Chờ xác nhận";

            foreach (var item in cart)
            {
                var product = await _context.Products.FindAsync(item.ProductId);

                if (product == null || product.StockQuantity < item.Quantity)
                {
                    ModelState.AddModelError("", $"Sản phẩm {item.ProductName} không đủ số lượng.");

                    ViewBag.Cart = cart;
                    ViewBag.Total = cart.Sum(x => x.Price * x.Quantity);

                    return View(model);
                }

                product.StockQuantity -= item.Quantity;

                model.OrderDetails.Add(new OrderDetail
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Price
                });
            }

            _context.Orders.Add(model);
            await _context.SaveChangesAsync();

            HttpContext.Session.Remove("Cart");

            return RedirectToAction(nameof(Success));
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}