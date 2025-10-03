// Program.cs
using System;
using System.Collections.Generic;
using System.Linq;
using FashionStore.Models;

namespace FashionStore
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Create designers
            var designer1 = new FashionDesigner("Designer A");
            var designer2 = new FashionDesigner("Designer B");

            // Add outfits to designers
            designer1.AddOutfit(new Outfit("Outfit 1", 100, 10));
            designer1.AddOutfit(new Outfit("Outfit 2", 150, 5));
            designer2.AddOutfit(new Outfit("Outfit 3", 200, 8));

            // Create customer
            var customer = new Customer("Customer 1");

            // Customer adds outfits to cart
            customer.AddToCart(designer1.Outfits[0]);
            customer.AddToCart(designer2.Outfits[0]);

            // Display inventory
            Console.WriteLine("Inventory:");
            designer1.DisplayOutfits();
            designer2.DisplayOutfits();
            Console.WriteLine("\nInventory with max price of $15:");
            designer1.DisplayOutfits(125);

            // Display customer's cart
            Console.WriteLine("\nCustomer's Cart:");
            customer.DisplayCart();
        }
    }
}