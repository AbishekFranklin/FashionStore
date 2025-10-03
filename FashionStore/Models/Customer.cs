namespace FashionStore.Models
{
    public class Customer
    {
        public string Name { get; set; }
        public List<Outfit> Cart { get; set; }

        public Customer(string name)
        {
            Name = name;
            Cart = new List<Outfit>();
        }

        public void AddToCart(Outfit outfit)
        {
            if (outfit.Quantity > 0)
            {
                Cart.Add(outfit);
                outfit.Quantity--;
            }
            else
            {
                Console.WriteLine($"Outfit {outfit.Name} is out of stock.");
            }
        }
        
        public void DisplayCart()
        {
            Console.WriteLine($"Customer: {Name}");
            foreach (var outfit in Cart)
            {
                Console.WriteLine($"- {outfit.Name}: ${outfit.Price}");
            }
        }
    }
}
