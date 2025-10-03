using System.Collections.Generic;
using System.Linq;
using FashionStore.Api.Models;
using FashionStore.Api.Interfaces;

namespace FashionStore.Api.Services
{
    public class InventoryService : IInventoryService
    {
        private static List<Outfit> Outfits = new List<Outfit>
        {
            new Outfit { Id = 1, Name = "Outfit 1", Price = 100, Quantity = 10 },
            new Outfit { Id = 2, Name = "Outfit 2", Price = 150, Quantity = 5 },
            new Outfit { Id = 3, Name = "Outfit 3", Price = 200, Quantity = 8 }
        };
        private static int outfitId = 4;

        public IEnumerable<Outfit> GetAllOutfits() => Outfits.ToList();

        public Outfit GetOutfitById(int id) => Outfits.FirstOrDefault(o => o.Id == id);

        public Outfit GetCheapestOutfit()
        {
            var cheapestOutfit = Outfits.OrderBy(o => o.Price).Take(1);

            var cheapestOutfit2 = Outfits.OrderBy(o=> o.Price).FirstOrDefault();

            var cheapestOutfit3 = (from o in Outfits orderby o.Price select new 
                                   { o.Id, o.Name}).FirstOrDefault();

            return cheapestOutfit2;
        }

        public IEnumerable<Outfit> GetOutfitsUnderPrice(decimal maxPrice)
        {

            // LINQ query syntax
            var query = from o in Outfits where o.Price <= maxPrice select o;

            foreach(var q in query)
            {

            }

            // LINQ query syntax
            var outfits = (from o in Outfits where o.Price <= maxPrice select o).ToList();

            //Add 6 new outfits
            Outfits.Add(
            AddOutfit(new Outfit
            {
                Id = 10,
                Name = "Outfit 10",
                Price = 123,
                Quantity = 5
            }));


            Outfits.Add(
            AddOutfit(new Outfit
            {
                Id = 11,
                Name = "Outfit 11",
                Price = 232,
                Quantity = 5
            }));


            Outfits.Add(
            AddOutfit(new Outfit
            {
                Id = 12,
                Name = "Outfit 12",
                Price = 222,
                Quantity = 5
            }));


            Outfits.Add(
            AddOutfit(new Outfit
            {
                Id = 13,
                Name = "Outfit 13",
                Price = 9,
                Quantity = 5
            }));


            Outfits.Add(
            AddOutfit(new Outfit
            {
                Id = 14,
                Name = "Outfit 14",
                Price = 432,
                Quantity = 5
            }));

            return outfits;
        }

        public Outfit AddOutfit(Outfit outfit)
        {
            outfit.Id = outfitId++;
            Outfits.Add(outfit);
            return outfit;
        }
    }
}