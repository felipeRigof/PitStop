using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Pitstop.Data;
using Pitstop.Mensagens;
using Pitstop.Models;
using Pitstop.Services;

namespace Pitstop.ViewModels;

public partial class RelatorioViewModel : ObservableObject
{
    private readonly VeiculoDao _veiculos;
    private readonly ManutencaoDao _manutencoes;

    public ObservableCollection<LinhaRelatorio> Linhas { get; } = new();

    [ObservableProperty]
    private int quantidadeManutencoes;

    [ObservableProperty]
    private decimal gastoTotal;

    [ObservableProperty]
    private decimal gastoPago;

    [ObservableProperty]
    private decimal gastoPendente;

    [ObservableProperty]
    private int preventivas;

    [ObservableProperty]
    private int corretivas;

    [ObservableProperty]
    private string custoPorKmGeral = "—";

    public RelatorioViewModel(VeiculoDao veiculos, ManutencaoDao manutencoes)
    {
        _veiculos = veiculos;
        _manutencoes = manutencoes;

        WeakReferenceMessenger.Default.Register<RelatorioViewModel, DadosAlteradosMensagem>(this, static (r, m) => { _ = r.CarregarAsync(); });
    }

    [RelayCommand]
    public async Task CarregarAsync()
    {
        var veiculos = await _veiculos.ListarAsync();
        var manutencoes = await _manutencoes.ListarAsync();

        QuantidadeManutencoes = manutencoes.Count;
        GastoTotal = manutencoes.Sum(m => m.Custo);
        GastoPago = manutencoes.Where(m => m.Pago).Sum(m => m.Custo);
        GastoPendente = GastoTotal - GastoPago;
        Preventivas = manutencoes.Count(m => m.Categoria == "Preventiva");
        Corretivas = manutencoes.Count - Preventivas;

        Linhas.Clear();
        decimal totalComKm = 0;
        var kmTotal = 0;

        foreach (var veiculo in veiculos)
        {
            var registros = manutencoes.Where(m => m.VeiculoId == veiculo.Id).ToList();
            var total = registros.Sum(m => m.Custo);
            var rodado = Calculos.KmRodado(registros, veiculo.KmAtual);

            if (rodado > 0)
            {
                totalComKm += total;
                kmTotal += rodado;
            }

            decimal? custoPorKm = rodado > 0 ? total / rodado : null;

            Linhas.Add(new LinhaRelatorio
            {
                Veiculo = veiculo.Nome,
                Registros = registros.Count,
                Total = total,
                KmRodado = rodado,
                CustoPorKm = Calculos.FormatarCustoPorKm(custoPorKm)
            });
        }

        decimal? custoGeral = kmTotal > 0 ? totalComKm / kmTotal : null;
        CustoPorKmGeral = Calculos.FormatarCustoPorKm(custoGeral);
    }
}
