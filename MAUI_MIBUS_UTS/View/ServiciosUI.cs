namespace MAUI_MIBUS_UTS.Services;

public interface IDialogService
{
    Task AlertarAsync(string titulo, string mensaje, string ok = "OK");
    Task<bool> ConfirmarAsync(string titulo, string mensaje, string aceptar, string cancelar);
    Task<string?> PedirTextoAsync(string titulo, string mensaje, string valorInicial);
}

public interface INavigationService
{
    Task IrAEnVivoAsync(RutaItem ruta);
}

public class DialogService : IDialogService
{
    private static Page? Pagina => (Page?)Shell.Current ?? Application.Current?.Windows.FirstOrDefault()?.Page;

    public async Task AlertarAsync(string titulo, string mensaje, string ok = "OK")
    {
        if (Pagina is { } p) await p.DisplayAlert(titulo, mensaje, ok);
    }

    public async Task<bool> ConfirmarAsync(string titulo, string mensaje, string aceptar, string cancelar)
    {
        return Pagina is { } p && await p.DisplayAlert(titulo, mensaje, aceptar, cancelar);
    }

    public async Task<string?> PedirTextoAsync(string titulo, string mensaje, string valorInicial)
    {
        return Pagina is { } p
            ? await p.DisplayPromptAsync(titulo, mensaje, "OK", "Cancel", null, -1, null, valorInicial)
            : null;
    }
}

public class NavigationService : INavigationService
{
    public Task IrAEnVivoAsync(RutaItem ruta)
    {
        INavigation? nav = Shell.Current?.Navigation
            ?? Application.Current?.Windows.FirstOrDefault()?.Page?.Navigation;
        return nav is null ? Task.CompletedTask : nav.PushAsync(new EnVivoPage(ruta));
    }
}
