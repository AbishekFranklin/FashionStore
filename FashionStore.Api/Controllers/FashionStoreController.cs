using Microsoft.AspNetCore.Mvc;
using FashionStore.Api.Models;
using FashionStore.Api.Interfaces;
using System.Collections.Generic;

namespace FashionStore.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FashionStoreController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;
        private readonly ICartService _cartService;

        public FashionStoreController(IInventoryService inventoryService, ICartService cartService)
        {
            _inventoryService = inventoryService;
            _cartService = cartService;
        }

        // Get all outfits (LINQ extension method)
        [HttpGet("outfits/extension")]
        public ActionResult<IEnumerable<Outfit>> GetAllOutfitsExtension() => Ok(_inventoryService.GetAllOutfits());

        // Get all outfits (LINQ query syntax)
        [HttpGet("outfits/query")]
        public ActionResult<IEnumerable<Outfit>> GetAllOutfitsQuery()
        {
            var outfits = _inventoryService.GetAllOutfits();
            return Ok(outfits);
        }

        // Add new outfit
        [HttpPost("outfits")]
        public ActionResult<Outfit> AddOutfit([FromBody] Outfit outfit)
        {
            var added = _inventoryService.AddOutfit(outfit);
            return Ok(added);
        }

        // Get outfit by id
        [HttpGet("outfits/{id}")]
        public ActionResult<Outfit> GetOutfitById(int id)
        {
            var outfit = _inventoryService.GetOutfitById(id);
            if (outfit == null) return NotFound();
            return Ok(outfit);
        }

        // Get outfits under max price (extension method)
        [HttpGet("outfits/underprice/extension/{maxPrice}")]
        public ActionResult<IEnumerable<Outfit>> GetOutfitsUnderPriceExtension(decimal maxPrice)
        {
            return Ok(_inventoryService.GetOutfitsUnderPrice(maxPrice));
        }

        //Get cheapest outfit
        [HttpGet("outfits/cheapest")]
        public ActionResult<Outfit> GetCheapestOutfit()
        {
            var outfit = _inventoryService.GetCheapestOutfit();
            if (outfit == null) return NotFound();
            return Ok(outfit);
        }

        // Get outfits under max price (query syntax)
        [HttpGet("outfits/underprice/query/{maxPrice}")]
        public ActionResult<IEnumerable<Outfit>> GetOutfitsUnderPriceQuery(decimal maxPrice)
        {
            var outfits = _inventoryService.GetOutfitsUnderPrice(maxPrice);
            return Ok(outfits);
        }

        // Add outfit to cart
        [HttpPost("cart/{outfitId}")]
        public ActionResult<CartItem> AddToCart(int outfitId)
        {
            var outfit = _inventoryService.GetOutfitById(outfitId);
            if (outfit == null) return NotFound();
            var cartItem = _cartService.AddToCart(outfit);
            return Ok(cartItem);
        }

        // Get all cart items
        [HttpGet("cart")]
        public ActionResult<IEnumerable<CartItem>> GetCart() => Ok(_cartService.GetCartItems());

        // Get cart item by id
        [HttpGet("cart/{id}")]
        public ActionResult<CartItem> GetCartItemById(int id)
        {
            var item = _cartService.GetCartItemById(id);
            if (item == null) return NotFound();
            return Ok(item);
        }
    }
}
