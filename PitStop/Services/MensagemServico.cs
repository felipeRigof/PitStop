using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace Pitstop.Services;

public class MensagemServico
{
    public async Task ToastAsync(string texto)
    {
        try
        {
            await Toast.Make(texto, ToastDuration.Short).Show();
        }
        catch (Exception)
        {
            await SnackbarAsync(texto);
        }
    }

    public async Task SnackbarAsync(string texto)
    {
        try
        {
            await Snackbar.Make(texto, null, "OK", TimeSpan.FromSeconds(3)).Show();
        }
        catch (Exception)
        {
            var pagina = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (pagina is not null)
                await pagina.DisplayAlertAsync("Aviso", texto, "OK");
        }
    }
}