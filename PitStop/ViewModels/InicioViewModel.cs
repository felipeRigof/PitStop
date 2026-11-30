using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Pitstop.Data;
using Pitstop.Mensagens;
using Pitstop.Services;

namespace Pitstop.ViewModels;

public partial class InicioViewModel : ObservableObject
{
    private readonly VeiculoDao _veiculos;
    private readonly ManutencaoDao _manutencoes;
    private readonly LembreteDao _lembretes;
    private readonly NavegacaoServico _navegacao;

    [ObservableProperty]
    private int totalVeiculos;

    [ObservableProperty]
    private int totalManutencoes;

    [ObservableProperty]
    private decimal gastoTotal;

    [ObservableProperty]
    private int alertas;

    public InicioViewModel(VeiculoDao veiculos, ManutencaoDao manutencoes, LembreteDao lembretes, NavegacaoServico navegacao)
    {
        _veiculos = veiculos;
        _manutencoes = manutencoes;
        _lembretes = lembretes;
        _navegacao = navegacao;

        WeakReferenceMessenger.Default.Register<InicioViewModel, DadosAlteradosMensagem>(this, static (r, m) => { _ = r.CarregarAsync(); });
    }

    [RelayCommand]
    public async Task CarregarAsync()
    {
        var veiculos = await _veiculos.ListarAsync();
        var manutencoes = await _manutencoes.ListarAsync();
        var lembretes = await _lembretes.ListarAsync();

        TotalVeiculos = veiculos.Count;
        TotalManutencoes = manutencoes.Count;
        GastoTotal = manutencoes.Sum(m => m.Custo);

        var quantidadeAlertas = 0;
        foreach (var lembrete in lembretes)
        {
            var veiculo = veiculos.FirstOrDefault(v => v.Id == lembrete.VeiculoId);
            if (veiculo is not null && lembrete.Ativo && lembrete.KmAlvo - veiculo.KmAtual <= 500)
                quantidadeAlertas++;
        }
        Alertas = quantidadeAlertas;
    }

    [RelayCommand]
    private Task IrParaVeiculosAsync() => _navegacao.IrParaAsync("//Veiculos");

    [RelayCommand]
    private Task IrParaManutencoesAsync() => _navegacao.IrParaAsync("//Acompanhamento/Manutencoes");

    [RelayCommand]
    private Task IrParaLembretesAsync() => _navegacao.IrParaAsync("//Acompanhamento/Lembretes");

    [RelayCommand]
    private Task IrParaRelatorioAsync() => _navegacao.IrParaAsync("//Acompanhamento/Relatorio");
}
