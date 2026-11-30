using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Pitstop.Data;
using Pitstop.Mensagens;
using Pitstop.Models;
using Pitstop.Services;

namespace Pitstop.ViewModels;

public partial class DetalheVeiculoViewModel : ObservableObject
{
    private readonly VeiculoDao _veiculos;
    private readonly ManutencaoDao _manutencoes;
    private readonly LembreteDao _lembretes;
    private readonly NavegacaoServico _navegacao;
    private readonly MensagemServico _mensagens;
    private int _veiculoId;
    private Veiculo? _veiculo;

    public ObservableCollection<Manutencao> Manutencoes { get; } = new();
    public ObservableCollection<Lembrete> Lembretes { get; } = new();

    [ObservableProperty]
    private string nome = string.Empty;

    [ObservableProperty]
    private string resumo = string.Empty;

    [ObservableProperty]
    private string kmTexto = string.Empty;

    [ObservableProperty]
    private string statusTexto = string.Empty;

    [ObservableProperty]
    private string fotoExibicao = "pitstop_logo.png";

    [ObservableProperty]
    private decimal gastoTotal;

    [ObservableProperty]
    private string custoPorKmTexto = "—";

    [ObservableProperty]
    private bool semManutencoes;

    [ObservableProperty]
    private bool semLembretes;

    [ObservableProperty]
    private Manutencao? manutencaoSelecionada;

    public DetalheVeiculoViewModel(
        VeiculoDao veiculos,
        ManutencaoDao manutencoes,
        LembreteDao lembretes,
        NavegacaoServico navegacao,
        MensagemServico mensagens)
    {
        _veiculos = veiculos;
        _manutencoes = manutencoes;
        _lembretes = lembretes;
        _navegacao = navegacao;
        _mensagens = mensagens;

        WeakReferenceMessenger.Default.Register<DetalheVeiculoViewModel, DadosAlteradosMensagem>(this, static (r, m) => { _ = r.CarregarAsync(); });
    }

    public void Inicializar(int veiculoId)
    {
        _veiculoId = veiculoId;
    }

    partial void OnManutencaoSelecionadaChanged(Manutencao? value)
    {
        if (value is null) return;
        _ = EditarManutencaoAsync(value);
    }

    private async Task EditarManutencaoAsync(Manutencao manutencao)
    {
        await _navegacao.AbrirFormManutencaoAsync(manutencao.VeiculoId, manutencao);
        ManutencaoSelecionada = null;
    }

    [RelayCommand]
    public async Task CarregarAsync()
    {
        if (_veiculoId == 0) return;

        _veiculo = await _veiculos.BuscarAsync(_veiculoId);
        if (_veiculo is null) return;

        var registros = await _manutencoes.ListarPorVeiculoAsync(_veiculoId);
        var lembretes = await _lembretes.ListarPorVeiculoAsync(_veiculoId);

        Nome = _veiculo.Nome;
        Resumo = _veiculo.Resumo;
        KmTexto = $"{_veiculo.KmAtual:N0} km rodados";
        StatusTexto = _veiculo.StatusTexto;
        FotoExibicao = _veiculo.FotoExibicao;
        GastoTotal = registros.Sum(r => r.Custo);
        CustoPorKmTexto = Calculos.FormatarCustoPorKm(Calculos.CustoPorKm(registros, _veiculo.KmAtual));

        Manutencoes.Clear();
        foreach (var registro in registros)
            Manutencoes.Add(registro);

        Lembretes.Clear();
        foreach (var lembrete in lembretes)
        {
            lembrete.Situacao = Calculos.SituacaoLembrete(lembrete, _veiculo.KmAtual);
            Lembretes.Add(lembrete);
        }

        SemManutencoes = registros.Count == 0;
        SemLembretes = lembretes.Count == 0;
    }

    [RelayCommand]
    private Task EditarAsync()
    {
        return _veiculo is null ? Task.CompletedTask : _navegacao.AbrirFormVeiculoAsync(_veiculo);
    }

    [RelayCommand]
    private Task NovaManutencaoAsync() => _navegacao.AbrirFormManutencaoAsync(_veiculoId, null);

    [RelayCommand]
    private Task NovoLembreteAsync() => _navegacao.AbrirFormLembreteAsync(_veiculoId, null);

    [RelayCommand]
    private async Task ExcluirAsync()
    {
        if (_veiculo is null) return;

        var confirmou = await _navegacao.ConfirmarAsync(
            "Excluir veículo",
            "Isso também apaga as manutenções e os lembretes deste veículo. Continuar?");
        if (!confirmou) return;

        await _manutencoes.ExcluirPorVeiculoAsync(_veiculoId);
        await _lembretes.ExcluirPorVeiculoAsync(_veiculoId);
        await _veiculos.ExcluirAsync(_veiculo);

        WeakReferenceMessenger.Default.Send(new DadosAlteradosMensagem());
        await _navegacao.VoltarAsync();
        await _mensagens.SnackbarAsync("Veículo excluído");
    }
}
