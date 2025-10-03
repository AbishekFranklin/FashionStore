namespace FashionStore.Models
{
    public class Outfit
    {
        public string Name { get; set; }
        public int Price { get; set; }
        public int Quantity { get; set; } = 1; // Default quantity is 1
 
        public Outfit(string name, int price, int quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }
    }
}