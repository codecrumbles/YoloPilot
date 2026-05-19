namespace YoloPilot.WebApp.Theme;

public sealed class ThemeState
{
    public string CurrentTheme { get; private set; } = "light";

    public event Action? Changed;

    public void SetTheme(string theme)
    {
        CurrentTheme = string.Equals(theme, "dark", StringComparison.OrdinalIgnoreCase) ? "dark" : "light";
        Changed?.Invoke();
    }
}
