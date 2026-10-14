namespace PitStop;

public partial class HistoricoGastos : ContentPage
{
    private BancoDados bancoDados = new BancoDados();
    private int veiculoId;

    public HistoricoGastos(int veiculoId)
    {
        InitializeComponent();
        this.veiculoId = veiculoId;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var gastos = await bancoDados.ListarGastosPorVeiculo(veiculoId);

        listaGastos.ItemsSource = gastos
            .OrderByDescending(g => g.Data)
            .ToList();
    }

    private void btEditarGasto_Clicked(object sender, EventArgs e)
    {

    }

    private async void btExcluirGasto_Clicked(object sender, EventArgs e)
    {
        if (sender is not Button botao || botao.CommandParameter is not Gasto gasto)
            return;

        await bancoDados.ExcluirGasto(gasto);

        var gastos = await bancoDados.ListarGastosPorVeiculo(veiculoId);

        listaGastos.ItemsSource = gastos
            .OrderByDescending(g => g.Data)
            .ToList();
    }
}
