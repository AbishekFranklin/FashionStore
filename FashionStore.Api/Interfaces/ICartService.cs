using System.Collections.Generic;
using FashionStore.Api.Models;

namespace FashionStore.Api.Interfaces
{
    public interface ICartService
    {
        IEnumerable<CartItem> GetCartItems();
        CartItem GetCartItemById(int id);
        CartItem AddToCart(Outfit outfit);
        void RemoveFromCart(int cartItemId);
    }
}