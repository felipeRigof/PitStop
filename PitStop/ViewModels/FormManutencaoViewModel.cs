using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Pitstop.Data;
using Pitstop.Mensagens;
using Pitstop.Models;
using Pitstop.Services;

namespace Pitstop.ViewModels;

public partial class FormManutencaoViewModel : ObservableObject
{
    private readonly ManutencaoDao _manutencoes;
    private readonly VeiculoDao _veiculos;
    private readonly NavegacaoServico _navegacao;
    private readonly MensagemServico _mensagens;
    private Manutencao _manutencao = new();
    private int _veiculoId;

    public List<string> Tipos { get; } = new()
    {
        "Troca de óleo",
        "Troca de pneus",
        "Freios",
        "Filtros",
        "Bateria",
        "Suspensão",
        "Revisão geral",
        "Outro"
    };

    [ObservableProperty]
    private string titulo = "Nova manutenção";

    [ObservableProperty]
    private string? tipoSelecionado;

    [ObservableProperty]
    private bool preventiva = true;

    [ObservableProperty]
    private bool corretiva;

    [ObservableProperty]
    private DateTime? data = DateTime.Today;

    [ObservableProperty]
    private string km = string.Empty;

    [ObservableProperty]
    private string custo = string.Empty;

    [ObservableProperty]
    private bool pago;

    [ObservableProperty]
    private string observacoes = string.Empty;

    [ObservableProperty]
    private bool edicao;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemErro))]
    private string erro = string.Empty;

    public bool TemErro => !string.IsNullOrEmpty(Erro);

    public FormManutencaoViewModel(
        ManutencaoDao manutencoes,
        VeiculoDao veiculos,
        NavegacaoServico navegacao,
        MensagemServico mensagens)
    {
        _manutencoes = manutencoes;
        _veiculos = veiculos;
        _navegacao = navegacao;
        _mensagens = mensagens;
    }

    public void Inicializar(int veiculoId, Manutencao? manutencao)
    {
        _veiculoId = veiculoId;
        TipoSelecionado = Tipos[0];

        if (manutencao is null)
        {
            _manutencao = new Manutencao { VeiculoId = veiculoId };
            return;
        }

        _manutencao = manutencao;
        Edicao = true;
        Titulo = "Editar manutenção";
        TipoSelecionado = manutencao.TipoServico;
        Preventiva = manutencao.Categoria == "Preventiva";
        Corretiva = !Preventiva;
        Data = manutencao.Data;
        Km = manutencao.Km.ToString();
        Custo = manutencao.Custo.ToString("0.##", CultureInfo.InvariantCulture);
        Pago = manutencao.Pago;
        Observacoes = manutencao.Observacoes;
    }

    [RelayCommand]
    private async Task SalvarAsync()
    {
        if (string.IsNullOrWhiteSpace(TipoSelecionado))
        {
            Erro = "Selecione o tipo de serviço.";
            return;
        }

        var dataEscolhida = Data ?? DateTime.Today;
        if (dataEscolhida.Date > DateTime.Today)
        {
            Erro = "A data não pode ser futura.";
            return;
        }

        if (!Conversor.TentarInteiro(Km, out var kmValor) || kmValor < 0)
        {
            Erro = "Informe uma quilometragem válida.";
            return;
        }

        if (!Conversor.TentarDecimal(Custo, out var custoValor) || custoValor < 0)
        {
            Erro = "Informe um custo válido (ex.: 250,00).";
            return;
        }

        _manutencao.VeiculoId = _veiculoId;
        _manutencao.TipoServico = TipoSelecionado;
        _manutencao.Categoria = Preventiva ? "Preventiva" : "Corretiva";
        _manutencao.Data = dataEscolhida;
        _manutencao.Km = kmValor;
        _manutencao.Custo = custoValor;
        _manutencao.Pago = Pago;
        _manutencao.Observacoes = Observacoes.Trim();

        await _manutencoes.SalvarAsync(_manutencao);

        var veiculo = await _veiculos.BuscarAsync(_veiculoId);
        if (veiculo is not null && kmValor > veiculo.KmAtual)
        {
            veiculo.KmAtual = kmValor;
            await _veiculos.SalvarAsync(veiculo);
        }

        WeakReferenceMessenger.Default.Send(new DadosAlteradosMensagem());
        await _navegacao.FecharModalAsync();
        await _mensagens.ToastAsync("Manutenção salva");
    }

    [RelayCommand]
    private async Task ExcluirAsync()
    {
        var confirmou = await _navegacao.ConfirmarAsync("Excluir manutenção", "Deseja excluir este registro?");
        if (!confirmou) return;

        await _manutencoes.ExcluirAsync(_manutencao);

        WeakReferenceMessenger.Default.Send(new DadosAlteradosMensagem());
        await _navegacao.FecharModalAsync();
        await _mensagens.SnackbarAsync("Manutenção excluída");
    }

    [RelayCommand]
    private Task CancelarAsync() => _navegacao.FecharModalAsync();
}
