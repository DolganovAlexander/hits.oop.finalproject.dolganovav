using ClothingStore.Models;

namespace ClothingStore.Services;

public class CartService
{
    private readonly List<CartItem> _items = new();

    public event Action? OnChange;

    public IReadOnlyList<CartItem> Items => _items.AsReadOnly();

    public int TotalCount => _items.Sum(i => i.Quantity);

    public decimal TotalAmount => _items.Sum(i => i.TotalPrice);

    public void AddToCart(Product product, int quantity = 1)
    {
        if (quantity <= 0 || product.StockQuantity <= 0) return;

        var existing = _items.FirstOrDefault(i => i.Product.Id == product.Id);
        if (existing != null)
        {
            existing.Quantity = Math.Min(existing.Quantity + quantity, product.StockQuantity);
        }
        else
        {
            _items.Add(new CartItem
            {
                Product = product,
                Quantity = Math.Min(quantity, product.StockQuantity)
            });
        }

        NotifyStateChanged();
    }

    public void UpdateQuantity(int productId, int quantity)
    {
        var existing = _items.FirstOrDefault(i => i.Product.Id == productId);
        if (existing == null) return;

        if (quantity <= 0)
        {
            _items.Remove(existing);
        }
        else
        {
            existing.Quantity = Math.Min(quantity, existing.Product.StockQuantity);
        }

        NotifyStateChanged();
    }

    public void RemoveFromCart(int productId)
    {
        var existing = _items.FirstOrDefault(i => i.Product.Id == productId);
        if (existing != null)
        {
            _items.Remove(existing);
            NotifyStateChanged();
        }
    }

    public void Clear()
    {
        _items.Clear();
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
