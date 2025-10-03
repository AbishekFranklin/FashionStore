using System.Collections.Generic;
using FashionStore.Api.Models;

namespace FashionStore.Api.Interfaces
{
    public interface IInventoryService
    {
        IEnumerable<Outfit> GetAllOutfits();
        Outfit GetOutfitById(int id);
        IEnumerable<Outfit> GetOutfitsUnderPrice(decimal maxPrice);
        Outfit AddOutfit(Outfit outfit);

        Outfit GetCheapestOutfit();
    }
}