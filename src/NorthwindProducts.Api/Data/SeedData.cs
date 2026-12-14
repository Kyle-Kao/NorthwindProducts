using Microsoft.EntityFrameworkCore;
using NorthwindProducts.Api.Models;

namespace NorthwindProducts.Api.Data;

public static class SeedData
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Beverages", Description = "Soft drinks, coffees, teas, beers, and ales" },
            new Category { CategoryId = 2, CategoryName = "Condiments", Description = "Sweet and savory sauces, relishes, spreads, and seasonings" },
            new Category { CategoryId = 3, CategoryName = "Confections", Description = "Desserts, candies, and sweet breads" },
            new Category { CategoryId = 4, CategoryName = "Dairy Products", Description = "Cheeses" },
            new Category { CategoryId = 5, CategoryName = "Grains/Cereals", Description = "Breads, crackers, pasta, and cereal" },
            new Category { CategoryId = 6, CategoryName = "Meat/Poultry", Description = "Prepared meats" },
            new Category { CategoryId = 7, CategoryName = "Produce", Description = "Dried fruit and bean curd" },
            new Category { CategoryId = 8, CategoryName = "Seafood", Description = "Seaweed and fish" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { ProductId = 1, ProductName = "Chai", CategoryId = 1, QuantityPerUnit = "10 boxes x 20 bags", UnitPrice = 18m, UnitsInStock = 39 },
            new Product { ProductId = 2, ProductName = "Chang", CategoryId = 1, QuantityPerUnit = "24 - 12 oz bottles", UnitPrice = 19m, UnitsInStock = 17 },
            new Product { ProductId = 3, ProductName = "Aniseed Syrup", CategoryId = 2, QuantityPerUnit = "12 - 550 ml bottles", UnitPrice = 10m, UnitsInStock = 13 },
            new Product { ProductId = 4, ProductName = "Chef Anton's Cajun Seasoning", CategoryId = 2, QuantityPerUnit = "48 - 6 oz jars", UnitPrice = 22m, UnitsInStock = 53 },
            new Product { ProductId = 5, ProductName = "Chef Anton's Gumbo Mix", CategoryId = 2, QuantityPerUnit = "36 boxes", UnitPrice = 21.35m, UnitsInStock = 0, Discontinued = true },
            new Product { ProductId = 6, ProductName = "Grandma's Boysenberry Spread", CategoryId = 2, QuantityPerUnit = "12 - 8 oz jars", UnitPrice = 25m, UnitsInStock = 120 },
            new Product { ProductId = 7, ProductName = "Uncle Bob's Organic Dried Pears", CategoryId = 7, QuantityPerUnit = "12 - 1 lb pkgs.", UnitPrice = 30m, UnitsInStock = 15 },
            new Product { ProductId = 8, ProductName = "Northwoods Cranberry Sauce", CategoryId = 2, QuantityPerUnit = "12 - 12 oz jars", UnitPrice = 40m, UnitsInStock = 6 },
            new Product { ProductId = 9, ProductName = "Mishi Kobe Niku", CategoryId = 6, QuantityPerUnit = "18 - 500 g pkgs.", UnitPrice = 97m, UnitsInStock = 29, Discontinued = true },
            new Product { ProductId = 10, ProductName = "Ikura", CategoryId = 8, QuantityPerUnit = "12 - 200 ml jars", UnitPrice = 31m, UnitsInStock = 31 },
            new Product { ProductId = 11, ProductName = "Queso Cabrales", CategoryId = 4, QuantityPerUnit = "1 kg pkg.", UnitPrice = 21m, UnitsInStock = 22 },
            new Product { ProductId = 12, ProductName = "Queso Manchego La Pastora", CategoryId = 4, QuantityPerUnit = "10 - 500 g pkgs.", UnitPrice = 38m, UnitsInStock = 86 }
        );
    }
}