using ClothingStore.Data;
using ClothingStore.Models;
using Microsoft.EntityFrameworkCore;

namespace ClothingStore.Services;

public record ProductTypeOption(string Key, string Label);

public class CatalogService
{
    private readonly IDbContextFactory<StoreDbContext> _contextFactory;

    public static readonly IReadOnlyList<ProductTypeOption> ProductTypes = new List<ProductTypeOption>
    {
        new("CasualWear", "Повседневная одежда"),
        new("Outerwear", "Верхняя одежда"),
        new("Footwear", "Обувь")
    };

    public CatalogService(IDbContextFactory<StoreDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<Product>> SearchProductsAsync(string? searchTerm, string? productType)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var query = context.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(productType) && productType != "All")
        {
            query = productType switch
            {
                "Outerwear" => query.OfType<Outerwear>(),
                "CasualWear" => query.OfType<CasualWear>(),
                "Footwear" => query.OfType<Footwear>(),
                _ => query
            };
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();
            query = query.Where(p =>
                p.Name.ToLower().Contains(term) ||
                p.Description.ToLower().Contains(term) ||
                p.Color.ToLower().Contains(term));
        }

        return await query.OrderBy(p => p.Name).ToListAsync();
    }

    public async Task AddProductAsync(Product product)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        context.Products.Add(product);
        await context.SaveChangesAsync();
    }
}
