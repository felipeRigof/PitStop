using Microsoft.Extensions.DependencyInjection;
using Pitstop.Models;
using Pitstop.ViewModels;
using Pitstop.Views;

namespace Pitstop.Services;

public class NavegacaoServico
{
    private readonly IServiceProvider _provedor;

    public NavegacaoServico(IServiceProvider provedor)
    {
        _provedor = provedor;
    }

    public Task IrParaAsync(string rota)
    {
        return Shell.Current.GoToAsync(rota);
    }

    public async Task AbrirDetalheVeiculoAsync(Veiculo veiculo)
    {
        var pagina = _provedor.GetRequiredService<DetalheVeiculoPage>();
        ((DetalheVeiculoViewModel)pagina.BindingContext).Inicializar(veiculo.Id);
        await Shell.Current.Navigation.PushAsync(pagina);
    }

    public async Task AbrirFormVeiculoAsync(Veiculo? veiculo)
    {
        var pagina = _provedor.GetRequiredService<FormVeiculoPage>();
        ((FormVeiculoViewModel)pagina.BindingContext).Inicializar(veiculo);
        await Shell.Current.Navigation.PushModalAsync(new NavigationPage(pagina));
    }

    public async Task AbrirFormManutencaoAsync(int veiculoId, Manutencao? manutencao)
    {
        var pagina = _provedor.GetRequiredService<FormManutencaoPage>();
        ((FormManutencaoViewModel)pagina.BindingContext).Inicializar(veiculoId, manutencao);
        await Shell.Current.Navigation.PushModalAsync(new NavigationPage(pagina));
    }

    public async Task AbrirFormLembreteAsync(int veiculoId, Lembrete? lembrete)
    {
        var pagina = _provedor.GetRequiredService<FormLembretePage>();
        ((FormLembreteViewModel)pagina.BindingContext).Inicializar(veiculoId, lembrete);
        await Shell.Current.Navigation.PushModalAsync(new NavigationPage(pagina));
    }

    public Task VoltarAsync()
    {
        return Shell.Current.Navigation.PopAsync();
    }

    public Task FecharModalAsync()
    {
        return Shell.Current.Navigation.PopModalAsync();
    }

    public Task<bool> ConfirmarAsync(string titulo, string mensagem)
    {
        return Shell.Current.DisplayAlertAsync(titulo, mensagem, "Sim", "Não");
    }
}
