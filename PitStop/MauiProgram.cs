using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Pitstop.Data;
using Pitstop.Services;
using Pitstop.ViewModels;
using Pitstop.Views;

namespace Pitstop;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Dados (DAO)
        builder.Services.AddSingleton<BancoDados>();
        builder.Services.AddSingleton<VeiculoDao>();
        builder.Services.AddSingleton<ManutencaoDao>();
        builder.Services.AddSingleton<LembreteDao>();

        // Serviços
        builder.Services.AddSingleton<NavegacaoServico>();
        builder.Services.AddSingleton<MensagemServico>();

        // ViewModels
        builder.Services.AddTransient<InicioViewModel>();
        builder.Services.AddTransient<VeiculosViewModel>();
        builder.Services.AddTransient<DetalheVeiculoViewModel>();
        builder.Services.AddTransient<FormVeiculoViewModel>();
        builder.Services.AddTransient<ManutencoesViewModel>();
        builder.Services.AddTransient<FormManutencaoViewModel>();
        builder.Services.AddTransient<LembretesViewModel>();
        builder.Services.AddTransient<FormLembreteViewModel>();
        builder.Services.AddTransient<RelatorioViewModel>();

        // Views
        builder.Services.AddTransient<InicioPage>();
        builder.Services.AddTransient<VeiculosPage>();
        builder.Services.AddTransient<DetalheVeiculoPage>();
        builder.Services.AddTransient<FormVeiculoPage>();
        builder.Services.AddTransient<ManutencoesPage>();
        builder.Services.AddTransient<FormManutencaoPage>();
        builder.Services.AddTransient<LembretesPage>();
        builder.Services.AddTransient<FormLembretePage>();
        builder.Services.AddTransient<RelatorioPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
