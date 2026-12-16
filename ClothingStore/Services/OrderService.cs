using ClothingStore.Data;
using ClothingStore.Models;
using Microsoft.EntityFrameworkCore;

namespace ClothingStore.Services;

public class OrderService
{
    private readonly IDbContextFactory<StoreDbContext> _contextFactory;

    public OrderService(IDbContextFactory<StoreDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<Order> CreateOrderAsync(
        string customerName,
        string contactInfo,
        string shippingAddress,
        IEnumerable<CartItem> cartItems)
    {
        var itemsList = cartItems.ToList();
        if (!itemsList.Any())
            throw new InvalidOperationException("Корзина пуста.");

        await using var context = await _contextFactory.CreateDbContextAsync();

        var order = new Order
        {
            CustomerName = customerName,
            ContactInfo = contactInfo,
            ShippingAddress = shippingAddress,
            CreatedAt = DateTime.Now,
            Status = OrderStatus.New,
            TotalAmount = itemsList.Sum(i => i.TotalPrice)
        };

        foreach (var item in itemsList)
        {
            var dbProduct = await context.Products.FindAsync(item.Product.Id);
            if (dbProduct != null)
            {
                dbProduct.StockQuantity = Math.Max(0, dbProduct.StockQuantity - item.Quantity);
            }

            order.Items.Add(new OrderItem
            {
                ProductId = item.Product.Id,
                ProductNameSnapshot = item.Product.Name,
                UnitPrice = item.Product.Price,
                Quantity = item.Quantity
            });
        }

        context.Orders.Add(order);
        await context.SaveChangesAsync();

        return order;
    }

    public async Task<List<Order>> GetOrdersAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Orders
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async Task UpdateOrderStatusAsync(int orderId, OrderStatus newStatus)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var order = await context.Orders.FindAsync(orderId);
        if (order != null)
        {
            order.Status = newStatus;
            await context.SaveChangesAsync();
        }
    }
}
