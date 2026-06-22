using DienMayStore.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DienMayStore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var totalOrders = _context.Orders.Count();

            var totalRevenue = _context.Orders.Sum(x => x.TotalAmount);

            var todayOrders = _context.Orders
                .Count(x => x.OrderDate.Date == DateTime.Today);

            var totalProducts = _context.Products.Count();

            ViewBag.TotalOrders = totalOrders;
            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.TodayOrders = todayOrders;
            ViewBag.TotalProducts = totalProducts;

            return View();
        }
    }
}