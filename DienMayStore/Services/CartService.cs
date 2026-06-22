using DienMayStore.Models;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace DienMayStore.Services
{
    public class CartService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string CART_KEY = "CART";

        public CartService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ISession Session => _httpContextAccessor.HttpContext.Session;

        public List<CartItem> GetCart()
        {
            var cart = Session.GetString(CART_KEY);
            return cart == null ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(cart);
        }

        public void SaveCart(List<CartItem> cart)
        {
            Session.SetString(CART_KEY, JsonSerializer.Serialize(cart));
        }

        public void AddToCart(CartItem item)
        {
            var cart = GetCart();

            var existing = cart.FirstOrDefault(x => x.ProductId == item.ProductId);

            if (existing != null)
            {
                existing.Quantity += item.Quantity;
            }
            else
            {
                cart.Add(item);
            }

            SaveCart(cart);
        }

        public void Remove(int productId)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.ProductId == productId);

            if (item != null)
            {
                cart.Remove(item);
            }

            SaveCart(cart);
        }

        public void Clear()
        {
            Session.Remove(CART_KEY);
        }
    }
}