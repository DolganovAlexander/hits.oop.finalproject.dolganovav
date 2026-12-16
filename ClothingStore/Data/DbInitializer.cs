using ClothingStore.Models;
using Microsoft.EntityFrameworkCore;

namespace ClothingStore.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IDbContextFactory<StoreDbContext> contextFactory)
    {
        await using var context = await contextFactory.CreateDbContextAsync();
        await context.Database.EnsureCreatedAsync();

        try
        {
            await context.Database.ExecuteSqlRawAsync(
                "IF COL_LENGTH('Products', 'ImageUrl') IS NULL ALTER TABLE [Products] ADD [ImageUrl] nvarchar(500) NULL;");
        }
        catch
        {
           
        }

        if (await context.Products.AnyAsync())
            return;

        var products = new List<Product>
        {
            new Outerwear
            {
                Name = "Парка зимняя Arctic Pro",
                Description = "Теплая городская парка с мембраной и капюшоном.",
                Price = 12990m,
                Size = "L",
                Color = "Тёмно-синий",
                StockQuantity = 10,
                Season = "Зима",
                IsWaterproof = true
            },
            new Outerwear
            {
                Name = "Ветровка Urban Wind",
                Description = "Лёгкая ветровка для прохладной погоды.",
                Price = 5490m,
                Size = "M",
                Color = "Чёрный",
                StockQuantity = 15,
                Season = "Весна / Осень",
                IsWaterproof = true
            },
            new CasualWear
            {
                Name = "Худи Oversize Basic",
                Description = "Плотный футер с начёсом, свободный крой.",
                Price = 4290m,
                Size = "XL",
                Color = "Серый меланж",
                StockQuantity = 25,
                Material = "Хлопок 80%, Полиэстер 20%"
            },
            new CasualWear
            {
                Name = "Футболка Classic Heavy",
                Description = "Базовая футболка высокой плотности.",
                Price = 1890m,
                Size = "M",
                Color = "Белый",
                StockQuantity = 40,
                Material = "Хлопок 100%"
            },
            new Footwear
            {
                Name = "Кроссовки Street Runner",
                Description = "Амортизирующая подошва для повседневной ходьбы.",
                Price = 7990m,
                Size = "42",
                Color = "Белый / Чёрный",
                StockQuantity = 12,
                SoleMaterial = "Пеноматериал EVA + резина"
            },
            new Footwear
            {
                Name = "Ботинки Chelsea Leather",
                Description = "Классические ботинки из натуральной кожи.",
                Price = 9490m,
                Size = "43",
                Color = "Коричневый",
                StockQuantity = 8,
                SoleMaterial = "Термоэластопласт"
            }
        };

        context.Products.AddRange(products);
        await context.SaveChangesAsync();
    }
}
