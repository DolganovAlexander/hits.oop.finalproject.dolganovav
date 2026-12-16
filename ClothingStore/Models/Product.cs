using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClothingStore.Models;

public abstract class Product
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [MaxLength(20)]
    public string Size { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Color { get; set; } = string.Empty;

    public int StockQuantity { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public abstract string ProductTypeKey { get; }
    public abstract string ProductTypeLabel { get; }
    public virtual string GetSpecifications() => $"Размер: {Size}, Цвет: {Color}";
}

public class Outerwear : Product
{
    [MaxLength(50)]
    public string Season { get; set; } = "Демисезон";

    public bool IsWaterproof { get; set; }

    public override string ProductTypeKey => "Outerwear";
    public override string ProductTypeLabel => "Верхняя одежда";

    public override string GetSpecifications() =>
        $"{base.GetSpecifications()}, Сезон: {Season}, Влагозащита: {(IsWaterproof ? "Да" : "Нет")}";
}

public class CasualWear : Product
{
    [MaxLength(100)]
    public string Material { get; set; } = "Хлопок 100%";

    public override string ProductTypeKey => "CasualWear";
    public override string ProductTypeLabel => "Повседневная одежда";

    public override string GetSpecifications() =>
        $"{base.GetSpecifications()}, Материал: {Material}";
}

public class Footwear : Product
{
    [MaxLength(50)]
    public string SoleMaterial { get; set; } = "Резина";

    public override string ProductTypeKey => "Footwear";
    public override string ProductTypeLabel => "Обувь";

    public override string GetSpecifications() =>
        $"{base.GetSpecifications()}, Подошва: {SoleMaterial}";
}
