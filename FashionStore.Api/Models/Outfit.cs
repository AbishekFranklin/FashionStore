namespace FashionStore.Api.Models
{
    public class Outfit
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }

    public class CartItem
    {
        public int Id { get; set; }
        public Outfit Outfit { get; set; }
    }
}