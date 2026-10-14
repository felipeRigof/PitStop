namespace PitStop;

public partial class AdicionarGasto : ContentPage
{
    private BancoDados bancoDados = new BancoDados();
    private int veiculoId;

    public AdicionarGasto(int veiculoId)
    {
        InitializeComponent();
        this.veiculoId = veiculoId;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var gastos = await bancoDados.ListarGastosPorVeiculo(veiculoId);

        int ultimaKm = gastos.Any()
            ? gastos.Max(g => g.Quilometragem)
            : 0;

        txtQuilometragem.Placeholder = $"Última quilometragem: {ultimaKm} km";
    }

    private async void btnSalvarGasto_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtDescricao.Text))
        {
            await DisplayAlert("Atenção", "Informe a descrição do gasto.", "OK");
            return;
        }

        if (pickerCategoria.SelectedIndex == -1)
        {
            await DisplayAlert("Atenção", "Selecione uma categoria.", "OK");
            return;
        }

        if (!decimal.TryParse(txtValor.Text, out decimal valor) || valor <= 0)
        {
            await DisplayAlert("Atenção", "Informe um valor válido.", "OK");
            return;
        }

        if (!int.TryParse(txtQuilometragem.Text, out int quilometragem) || quilometragem < 0)
        {
            await DisplayAlert("Atenção", "Informe uma quilometragem válida.", "OK");
            return;
        }

        Gasto gasto = new Gasto
        {
            Descricao = txtDescricao.Text,
            Categoria = pickerCategoria.SelectedItem.ToString()!,
            Valor = valor,
            Quilometragem = quilometragem,
            Data = dateGasto.Date ?? DateTime.Today,
            VeiculoId = veiculoId
        };

        await bancoDados.SalvarGasto(gasto);

        await DisplayAlert("Sucesso", "Gasto salvo com sucesso!", "OK");

        await Navigation.PopAsync();
    }
}