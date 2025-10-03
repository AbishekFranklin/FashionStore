using System.Collections.Generic;
using System.Linq;
using FashionStore.Api.Models;
using FashionStore.Api.Interfaces;

namespace FashionStore.Api.Services
{
    public class CartService : ICartService
    {
        private static List<CartItem> Cart = new List<CartItem>();
        private static int cartItemId = 1;

        public IEnumerable<CartItem> GetCartItems() => Cart.ToList();

        public CartItem GetCartItemById(int id)
        {
            // LINQ query syntax
            var item = (from c in Cart where c.Id == id select c).FirstOrDefault();
            return item;
        }

        public CartItem AddToCart(Outfit outfit)
        {
            var cartItem = new CartItem { Id = cartItemId++, Outfit = outfit };
            Cart.Add(cartItem);
            return cartItem;
        }

        public void RemoveFromCart(int cartItemId)
        {
            var item = Cart.FirstOrDefault(c => c.Id == cartItemId);
            if (item != null)
                Cart.Remove(item);
        }
    }
}