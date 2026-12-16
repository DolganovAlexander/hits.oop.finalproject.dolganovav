using System.ComponentModel.DataAnnotations;

namespace ClothingStore.Models;

public class UserAccount
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите логин")]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите пароль")]
    [MaxLength(100)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите имя")]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите контакты (телефон или email)")]
    [MaxLength(100)]
    public string ContactInfo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите адрес доставки")]
    [MaxLength(250)]
    public string DefaultAddress { get; set; } = string.Empty;

    public bool IsAdmin { get; set; }
}
