using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Pitstop.Data;
using Pitstop.Mensagens;
using Pitstop.Models;
using Pitstop.Services;

namespace Pitstop.ViewModels;

public partial class FormVeiculoViewModel : ObservableObject
{
    private readonly VeiculoDao _veiculos;
    private readonly NavegacaoServico _navegacao;
    private readonly MensagemServico _mensagens;
    private Veiculo _veiculo = new();

    [ObservableProperty]
    private string titulo = "Novo veículo";

    [ObservableProperty]
    private string nome = string.Empty;

    [ObservableProperty]
    private string modelo = string.Empty;

    [ObservableProperty]
    private string placa = string.Empty;

    [ObservableProperty]
    private string ano = string.Empty;

    [ObservableProperty]
    private string km = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FotoExibicao))]
    private string fotoCaminho = string.Empty;

    [ObservableProperty]
    private bool ativo = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemErro))]
    private string erro = string.Empty;

    public string FotoExibicao => string.IsNullOrWhiteSpace(FotoCaminho) ? "pitstop_logo.png" : FotoCaminho;

    public bool TemErro => !string.IsNullOrEmpty(Erro);

    public FormVeiculoViewModel(VeiculoDao veiculos, NavegacaoServico navegacao, MensagemServico mensagens)
    {
        _veiculos = veiculos;
        _navegacao = navegacao;
        _mensagens = mensagens;
    }

    public void Inicializar(Veiculo? veiculo)
    {
        if (veiculo is null) return;

        _veiculo = veiculo;
        Titulo = "Editar veículo";
        Nome = veiculo.Nome;
        Modelo = veiculo.Modelo;
        Placa = veiculo.Placa;
        Ano = veiculo.Ano.ToString();
        Km = veiculo.KmAtual.ToString();
        FotoCaminho = veiculo.FotoCaminho;
        Ativo = veiculo.Ativo;
    }

    [RelayCommand]
    private async Task EscolherFotoAsync()
    {
        try
        {
            var arquivo = await MediaPicker.Default.PickPhotoAsync();
            if (arquivo is null) return;

            var destino = Path.Combine(FileSystem.AppDataDirectory, $"veiculo_{Guid.NewGuid():N}{Path.GetExtension(arquivo.FileName)}");
            using var origem = await arquivo.OpenReadAsync();
            using var saida = File.Create(destino);
            await origem.CopyToAsync(saida);

            FotoCaminho = destino;
            Erro = string.Empty;
        }
        catch (Exception)
        {
            Erro = "Não foi possível carregar a foto.";
        }
    }

    [RelayCommand]
    private async Task SalvarAsync()
    {
        var nomeLimpo = Nome.Trim();
        var placaLimpa = Placa.Trim().ToUpperInvariant();

        if (nomeLimpo.Length < 2)
        {
            Erro = "Informe um nome com pelo menos 2 caracteres.";
            return;
        }

        if (!Regex.IsMatch(placaLimpa, "^[A-Z0-9]{7}$"))
        {
            Erro = "A placa deve ter 7 letras ou números (ex.: ABC1D23).";
            return;
        }

        if (!Conversor.TentarInteiro(Ano, out var anoValor) || anoValor < 1950 || anoValor > DateTime.Now.Year + 1)
        {
            Erro = "Informe um ano válido.";
            return;
        }

        if (!Conversor.TentarInteiro(Km, out var kmValor) || kmValor < 0)
        {
            Erro = "Informe uma quilometragem válida.";
            return;
        }

        _veiculo.Nome = nomeLimpo;
        _veiculo.Modelo = Modelo.Trim();
        _veiculo.Placa = placaLimpa;
        _veiculo.Ano = anoValor;
        _veiculo.KmAtual = kmValor;
        _veiculo.FotoCaminho = FotoCaminho;
        _veiculo.Ativo = Ativo;

        await _veiculos.SalvarAsync(_veiculo);

        WeakReferenceMessenger.Default.Send(new DadosAlteradosMensagem());
        await _navegacao.FecharModalAsync();
        await _mensagens.ToastAsync("Veículo salvo");
    }

    [RelayCommand]
    private Task CancelarAsync() => _navegacao.FecharModalAsync();
}
