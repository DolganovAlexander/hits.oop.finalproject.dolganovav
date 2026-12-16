using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClothingStore.Models;

public enum OrderStatus
{
    New = 0,
    Processing = 1,
    Shipped = 2,
    Completed = 3,
    Cancelled = 4
}

public class Order
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Укажите имя покупателя")]
    [MaxLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите телефон или email")]
    [MaxLength(100)]
    public string ContactInfo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите адрес доставки")]
    [MaxLength(250)]
    public string ShippingAddress { get; set; } = string.Empty;

    public OrderStatus Status { get; set; } = OrderStatus.New;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    public List<OrderItem> Items { get; set; } = new();
}

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public string ProductNameSnapshot { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    [NotMapped]
    public decimal Subtotal => UnitPrice * Quantity;
}
