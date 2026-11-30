using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Pitstop.Data;
using Pitstop.Mensagens;
using Pitstop.Models;
using Pitstop.Services;

namespace Pitstop.ViewModels;

public partial class LembretesViewModel : ObservableObject
{
    private readonly VeiculoDao _veiculos;
    private readonly LembreteDao _lembretes;
    private readonly NavegacaoServico _navegacao;
    private List<Lembrete> _todos = new();

    public ObservableCollection<Lembrete> Lembretes { get; } = new();

    [ObservableProperty]
    private string busca = string.Empty;

    [ObservableProperty]
    private Lembrete? selecionado;

    public LembretesViewModel(VeiculoDao veiculos, LembreteDao lembretes, NavegacaoServico navegacao)
    {
        _veiculos = veiculos;
        _lembretes = lembretes;
        _navegacao = navegacao;

        WeakReferenceMessenger.Default.Register<LembretesViewModel, DadosAlteradosMensagem>(this, static (r, m) => { _ = r.CarregarAsync(); });
    }

    partial void OnBuscaChanged(string value)
    {
        Filtrar();
    }

    partial void OnSelecionadoChanged(Lembrete? value)
    {
        if (value is null) return;
        _ = AbrirAsync(value);
    }

    private async Task AbrirAsync(Lembrete lembrete)
    {
        await _navegacao.AbrirFormLembreteAsync(lembrete.VeiculoId, lembrete);
        Selecionado = null;
    }

    [RelayCommand]
    public async Task CarregarAsync()
    {
        var veiculos = await _veiculos.ListarAsync();
        _todos = await _lembretes.ListarAsync();

        foreach (var lembrete in _todos)
        {
            var veiculo = veiculos.FirstOrDefault(v => v.Id == lembrete.VeiculoId);
            lembrete.NomeVeiculo = veiculo?.Nome ?? "—";
            lembrete.Situacao = veiculo is null ? "—" : Calculos.SituacaoLembrete(lembrete, veiculo.KmAtual);
        }

        Filtrar();
    }

    private void Filtrar()
    {
        var termo = Busca.Trim();
        var filtrados = string.IsNullOrEmpty(termo)
            ? _todos
            : _todos.Where(l =>
                Contem(l.Descricao, termo) ||
                Contem(l.NomeVeiculo, termo) ||
                Contem(l.Situacao, termo)).ToList();

        Lembretes.Clear();
        foreach (var lembrete in filtrados)
            Lembretes.Add(lembrete);
    }

    private static bool Contem(string texto, string termo)
    {
        return texto.Contains(termo, StringComparison.OrdinalIgnoreCase);
    }
}
