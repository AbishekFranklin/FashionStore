namespace FashionStore.Models
{
    public class FashionDesigner
    {
        
        public FashionDesigner(string name)
        {
            Name = name;
            Outfits = new List<Outfit>();
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public string? InstagramUrl { get; set; }
        public string? FacebookUrl { get; set; }
        public string? TwitterUrl { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? PinterestUrl { get; set; }
        public string? YoutubeUrl { get; set; }
        public List<Outfit> Outfits { get; set; } = new List<Outfit>();
        
        public void AddOutfit(Outfit outfit)
        {
            Outfits.Add(outfit);
        }

        public void DisplayOutfits()
        {
            Console.WriteLine($"Designer: {Name}");
            foreach (var outfit in Outfits)
            {
                Console.WriteLine($"- {outfit.Name}: ${outfit.Price} (Quantity: {outfit.Quantity})");
            }
        }

        //Add a method to Display outfits that takes in the price and returns the outfit less expensive than the price
        public void DisplayOutfits(int maxPrice)
        {
            Console.WriteLine($"Designer: {Name}");
            foreach (var outfit in Outfits)
            {
                if (outfit.Price < maxPrice)
                {
                    Console.WriteLine($"- {outfit.Name}: ${outfit.Price} (Quantity: {outfit.Quantity})");
                }
            }
        }
    }
}