using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Pitstop.Data;
using Pitstop.Mensagens;
using Pitstop.Models;
using Pitstop.Services;

namespace Pitstop.ViewModels;

public partial class VeiculosViewModel : ObservableObject
{
    private readonly VeiculoDao _veiculos;
    private readonly NavegacaoServico _navegacao;
    private List<Veiculo> _todos = new();

    public ObservableCollection<Veiculo> Veiculos { get; } = new();

    [ObservableProperty]
    private string busca = string.Empty;

    [ObservableProperty]
    private Veiculo? selecionado;

    public VeiculosViewModel(VeiculoDao veiculos, NavegacaoServico navegacao)
    {
        _veiculos = veiculos;
        _navegacao = navegacao;

        WeakReferenceMessenger.Default.Register<VeiculosViewModel, DadosAlteradosMensagem>(this, static (r, m) => { _ = r.CarregarAsync(); });
    }

    partial void OnBuscaChanged(string value)
    {
        Filtrar();
    }

    partial void OnSelecionadoChanged(Veiculo? value)
    {
        if (value is null) return;
        _ = AbrirAsync(value);
    }

    private async Task AbrirAsync(Veiculo veiculo)
    {
        await _navegacao.AbrirDetalheVeiculoAsync(veiculo);
        Selecionado = null;
    }

    [RelayCommand]
    public async Task CarregarAsync()
    {
        _todos = await _veiculos.ListarAsync();
        Filtrar();
    }

    [RelayCommand]
    private Task NovoAsync() => _navegacao.AbrirFormVeiculoAsync(null);

    private void Filtrar()
    {
        var termo = Busca.Trim();
        var filtrados = string.IsNullOrEmpty(termo)
            ? _todos
            : _todos.Where(v => Contem(v.Nome, termo) || Contem(v.Modelo, termo) || Contem(v.Placa, termo)).ToList();

        Veiculos.Clear();
        foreach (var veiculo in filtrados)
            Veiculos.Add(veiculo);
    }

    private static bool Contem(string texto, string termo)
    {
        return texto.Contains(termo, StringComparison.OrdinalIgnoreCase);
    }
}
