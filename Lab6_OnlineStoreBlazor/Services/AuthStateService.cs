using Lab6_OnlineStoreBlazor.Models;

namespace Lab6_OnlineStoreBlazor.Services;

/// <summary>
/// Хранит состояние JWT-авторизации текущего пользователя в рамках сессии Blazor.
/// Передаётся дочерним компонентам через CascadingValue / [CascadingParameter].
/// </summary>
public class AuthStateService
{
    public AuthResponseModel? CurrentUser { get; private set; }
    public bool IsAuthenticated => CurrentUser is not null && !string.IsNullOrWhiteSpace(CurrentUser.Token);
    public bool IsAdmin => string.Equals(CurrentUser?.Role, "Admin", StringComparison.OrdinalIgnoreCase);

    public event Action? OnChange;

    public void SetUser(AuthResponseModel user)
    {
        CurrentUser = user;
        OnChange?.Invoke();
    }

    public void Logout()
    {
        CurrentUser = null;
        OnChange?.Invoke();
    }
}
