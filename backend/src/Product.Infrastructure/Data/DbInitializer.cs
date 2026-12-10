using Microsoft.EntityFrameworkCore;
using Product.Domain.Entities;

namespace Product.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // Applies any pending migrations automatically (optional, convenient for dev)
        await context.Database.MigrateAsync();

        // Exit early if products already exist
        if (await context.Products.AnyAsync())
        {
            return;
        }

        var sampleProducts = new List<ProductItem>
        {
            new() { Name = "Mechanical Keyboard", Price = 89.99m, Stock = 25 },
            new() { Name = "Wireless Gaming Mouse", Price = 49.50m, Stock = 40 },
            new() { Name = "27-Inch 4K Monitor", Price = 329.00m, Stock = 12 },
            new() { Name = "USB-C Docking Station", Price = 119.99m, Stock = 18 },
            new() { Name = "Noise-Cancelling Headphones", Price = 199.00m, Stock = 15 },
            new() { Name = "Ergonomic Office Chair", Price = 249.99m, Stock = 8 },
            new() { Name = "1080p Webcam", Price = 59.99m, Stock = 30 },
            new() { Name = "Laptop Stand Aluminum", Price = 34.95m, Stock = 50 },
            new() { Name = "1TB NVMe External SSD", Price = 109.00m, Stock = 22 },
            new() { Name = "Desk Mat XL", Price = 24.99m, Stock = 60 },
            new() { Name = "Smart LED Desk Lamp", Price = 42.00m, Stock = 19 },
            new() { Name = "Condenser USB Microphone", Price = 79.99m, Stock = 14 }
        };

        await context.Products.AddRangeAsync(sampleProducts);
        await context.SaveChangesAsync();
    }
}
