using MyApp.Domain.Entities;

namespace MyApp.Infrastructure.Data;

public static class SeedData
{
    public static void Seed(AppDbContext context)
    {
        if (context.Products.Any()) return;

        var products = new[]
        {
            Product.Create("Notebook Pro 15",  "High-performance laptop",  4999.99m, 10),
            Product.Create("Wireless Mouse",   "Ergonomic wireless mouse",   149.90m, 50),
            Product.Create("Mechanical Keyboard", "RGB mechanical keyboard", 399.90m, 30),
            Product.Create("4K Monitor 27\"",  "Ultra-wide 4K display",    2799.00m,  8),
            Product.Create("USB-C Hub",        "7-in-1 USB-C hub",           199.90m, 100),
        };

        context.Products.AddRange(products);
        context.SaveChanges();
    }
}
