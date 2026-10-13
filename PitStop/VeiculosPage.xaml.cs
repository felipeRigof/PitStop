
namespace PitStop;

public partial class VeiculosPage : ContentPage
{
    private BancoDados bancoDados = new BancoDados();

    public VeiculosPage()
    {
        InitializeComponent();
    }

    private async void btnSalvarVeiculo_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtMarca.Text) ||
            string.IsNullOrWhiteSpace(txtModelo.Text) ||
            string.IsNullOrWhiteSpace(txtPlaca.Text) ||
            string.IsNullOrWhiteSpace(txtAno.Text))
        {
            await DisplayAlert("Atenção", "Preencha todos os campos.", "OK");
            return;
        }

        if (!int.TryParse(txtAno.Text, out int ano) ||
            ano < 1900 || ano > DateTime.Now.Year + 1)
        {
            await DisplayAlert("Atenção", "Informe um ano válido.", "OK");
            return;
        }

        Veiculo veiculo = new Veiculo
        {
            Marca = txtMarca.Text.Trim(),
            Modelo = txtModelo.Text.Trim(),
            Placa = txtPlaca.Text.Trim().ToUpper(),
            Ano = ano
        };

        await bancoDados.SalvarVeiculo(veiculo);

        await DisplayAlert("Sucesso", "Veículo cadastrado!", "OK");

        await Navigation.PopAsync();
    }
}