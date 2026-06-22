using DienMayStore.Services;
using Microsoft.AspNetCore.Mvc;

namespace DienMayStore.ViewComponents
{
    public class CartSummaryViewComponent : ViewComponent
    {
        private readonly CartService _cartService;

        public CartSummaryViewComponent(CartService cartService)
        {
            _cartService = cartService;
        }

        public IViewComponentResult Invoke()
        {
            var cart = _cartService.GetCart();
            int count = cart.Sum(x => x.Quantity);

            return View(count);
        }
    }
}