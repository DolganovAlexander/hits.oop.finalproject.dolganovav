using ClothingStore.Models;

namespace ClothingStore.Services;

public class AccountService
{
    private static readonly List<UserAccount> _users = new()
    {
        new UserAccount
        {
            Id = 1,
            Username = "user",
            Password = "user",
            FullName = "Покупатель (user)",
            ContactInfo = "+7 (999) 123-45-67",
            DefaultAddress = "г. Москва, ул. Тверская, д. 10, кв. 5",
            IsAdmin = false
        },
        new UserAccount
        {
            Id = 2,
            Username = "admin",
            Password = "admin",
            FullName = "Администратор",
            ContactInfo = "admin@clothingstore.local",
            DefaultAddress = "Склад магазина, ул. Складская, д. 1",
            IsAdmin = true
        }
    };

    private static int _nextId = 3;

    public UserAccount? CurrentUser { get; private set; }

    public bool IsAuthenticated => CurrentUser != null;

    public bool IsAdmin => CurrentUser?.IsAdmin == true;

    public event Action? OnChange;

    public bool Login(string username, string password, out string error)
    {
        error = string.Empty;
        var user = _users.FirstOrDefault(u =>
            u.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase) &&
            u.Password == password);

        if (user == null)
        {
            error = "Неверный логин или пароль.";
            return false;
        }

        CurrentUser = user;
        OnChange?.Invoke();
        return true;
    }

    public bool Register(UserAccount newUser, out string error)
    {
        error = string.Empty;
        var cleanLogin = newUser.Username.Trim();

        if (_users.Any(u => u.Username.Equals(cleanLogin, StringComparison.OrdinalIgnoreCase)))
        {
            error = "Пользователь с таким логином уже существует.";
            return false;
        }

        var account = new UserAccount
        {
            Id = _nextId++,
            Username = cleanLogin,
            Password = newUser.Password,
            FullName = newUser.FullName.Trim(),
            ContactInfo = newUser.ContactInfo.Trim(),
            DefaultAddress = newUser.DefaultAddress.Trim(),
            IsAdmin = false
        };

        _users.Add(account);
        CurrentUser = account;
        OnChange?.Invoke();
        return true;
    }

    public void Logout()
    {
        CurrentUser = null;
        OnChange?.Invoke();
    }
}
