using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Pitstop.Data;
using Pitstop.Mensagens;
using Pitstop.Models;
using Pitstop.Services;

namespace Pitstop.ViewModels;

public partial class ManutencoesViewModel : ObservableObject
{
    private readonly VeiculoDao _veiculos;
    private readonly ManutencaoDao _manutencoes;
    private readonly NavegacaoServico _navegacao;
    private List<Manutencao> _todas = new();

    public ObservableCollection<Manutencao> Manutencoes { get; } = new();

    [ObservableProperty]
    private string busca = string.Empty;

    [ObservableProperty]
    private Manutencao? selecionada;

    public ManutencoesViewModel(VeiculoDao veiculos, ManutencaoDao manutencoes, NavegacaoServico navegacao)
    {
        _veiculos = veiculos;
        _manutencoes = manutencoes;
        _navegacao = navegacao;

        WeakReferenceMessenger.Default.Register<ManutencoesViewModel, DadosAlteradosMensagem>(this, static (r, m) => { _ = r.CarregarAsync(); });
    }

    partial void OnBuscaChanged(string value)
    {
        Filtrar();
    }

    partial void OnSelecionadaChanged(Manutencao? value)
    {
        if (value is null) return;
        _ = AbrirAsync(value);
    }

    private async Task AbrirAsync(Manutencao manutencao)
    {
        await _navegacao.AbrirFormManutencaoAsync(manutencao.VeiculoId, manutencao);
        Selecionada = null;
    }

    [RelayCommand]
    public async Task CarregarAsync()
    {
        var veiculos = await _veiculos.ListarAsync();
        _todas = await _manutencoes.ListarAsync();

        foreach (var manutencao in _todas)
            manutencao.NomeVeiculo = veiculos.FirstOrDefault(v => v.Id == manutencao.VeiculoId)?.Nome ?? "—";

        Filtrar();
    }

    private void Filtrar()
    {
        var termo = Busca.Trim();
        var filtradas = string.IsNullOrEmpty(termo)
            ? _todas
            : _todas.Where(m =>
                Contem(m.TipoServico, termo) ||
                Contem(m.Categoria, termo) ||
                Contem(m.NomeVeiculo, termo) ||
                Contem(m.Observacoes, termo)).ToList();

        Manutencoes.Clear();
        foreach (var manutencao in filtradas)
            Manutencoes.Add(manutencao);
    }

    private static bool Contem(string texto, string termo)
    {
        return texto.Contains(termo, StringComparison.OrdinalIgnoreCase);
    }
}
