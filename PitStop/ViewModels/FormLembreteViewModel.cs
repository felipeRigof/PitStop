using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Pitstop.Data;
using Pitstop.Mensagens;
using Pitstop.Models;
using Pitstop.Services;

namespace Pitstop.ViewModels;

public partial class FormLembreteViewModel : ObservableObject
{
    private readonly LembreteDao _lembretes;
    private readonly NavegacaoServico _navegacao;
    private readonly MensagemServico _mensagens;
    private Lembrete _lembrete = new();
    private int _veiculoId;

    [ObservableProperty]
    private string titulo = "Novo lembrete";

    [ObservableProperty]
    private string descricao = string.Empty;

    [ObservableProperty]
    private string kmAlvo = string.Empty;

    [ObservableProperty]
    private bool ativo = true;

    [ObservableProperty]
    private bool edicao;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemErro))]
    private string erro = string.Empty;

    public bool TemErro => !string.IsNullOrEmpty(Erro);

    public FormLembreteViewModel(LembreteDao lembretes, NavegacaoServico navegacao, MensagemServico mensagens)
    {
        _lembretes = lembretes;
        _navegacao = navegacao;
        _mensagens = mensagens;
    }

    public void Inicializar(int veiculoId, Lembrete? lembrete)
    {
        _veiculoId = veiculoId;

        if (lembrete is null)
        {
            _lembrete = new Lembrete { VeiculoId = veiculoId };
            return;
        }

        _lembrete = lembrete;
        Edicao = true;
        Titulo = "Editar lembrete";
        Descricao = lembrete.Descricao;
        KmAlvo = lembrete.KmAlvo.ToString();
        Ativo = lembrete.Ativo;
    }

    [RelayCommand]
    private async Task SalvarAsync()
    {
        var descricaoLimpa = Descricao.Trim();

        if (descricaoLimpa.Length < 3)
        {
            Erro = "Descreva o lembrete com pelo menos 3 caracteres.";
            return;
        }

        if (!Conversor.TentarInteiro(KmAlvo, out var kmValor) || kmValor <= 0)
        {
            Erro = "Informe a quilometragem alvo (maior que zero).";
            return;
        }

        _lembrete.VeiculoId = _veiculoId;
        _lembrete.Descricao = descricaoLimpa;
        _lembrete.KmAlvo = kmValor;
        _lembrete.Ativo = Ativo;

        await _lembretes.SalvarAsync(_lembrete);

        WeakReferenceMessenger.Default.Send(new DadosAlteradosMensagem());
        await _navegacao.FecharModalAsync();
        await _mensagens.ToastAsync("Lembrete salvo");
    }

    [RelayCommand]
    private async Task ExcluirAsync()
    {
        var confirmou = await _navegacao.ConfirmarAsync("Excluir lembrete", "Deseja excluir este lembrete?");
        if (!confirmou) return;

        await _lembretes.ExcluirAsync(_lembrete);

        WeakReferenceMessenger.Default.Send(new DadosAlteradosMensagem());
        await _navegacao.FecharModalAsync();
        await _mensagens.SnackbarAsync("Lembrete excluído");
    }

    [RelayCommand]
    private Task CancelarAsync() => _navegacao.FecharModalAsync();
}
