namespace PitStop
{
    public partial class MainPage : ContentPage
    {
        private BancoDados bancoDados = new BancoDados();

        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            int? veiculoId = (pickerVeiculos.SelectedItem as Veiculo)?.Id;

            var veiculos = await bancoDados.ListarVeiculos();

            pickerVeiculos.ItemsSource = veiculos;

            if (veiculoId.HasValue)
            {
                var veiculo = veiculos.FirstOrDefault(v => v.Id == veiculoId.Value);

                if (veiculo != null)
                {
                    pickerVeiculos.SelectedItem = veiculo;
                    await AtualizarGastosMes(veiculo.Id);
                    await AtualizarDistanciaRodada(veiculo.Id);
                    await AtualizarCustoKM(veiculo.Id);
                }
            }
        }

        private async void btAddGasto_Clicked(object sender, EventArgs e)
        {
            if (pickerVeiculos.SelectedItem is not Veiculo veiculo)
            {
                await DisplayAlert("Atenção", "Selecione um veículo primeiro.", "OK");
                return;
            }

            await Navigation.PushAsync(new AdicionarGasto(veiculo.Id));
        }

        private async void btnMeusVeiculos_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new VeiculosPage());
        }

        private async void pickerVeiculos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (pickerVeiculos.SelectedItem is Veiculo veiculo)
            {
                lbVeiculoSelecionado.Text =
                    $"{veiculo.Marca} {veiculo.Modelo} - {veiculo.Ano}";

                await AtualizarGastosMes(veiculo.Id);
                await AtualizarDistanciaRodada(veiculo.Id);
                await AtualizarCustoKM(veiculo.Id);
            }
        }

        private async Task AtualizarGastosMes(int veiculoId)
        {
            var gastos = await bancoDados.ListarGastosPorVeiculo(veiculoId);

            DateTime hoje = DateTime.Today;

            decimal total = gastos
                .Where(g => g.Data.Month == hoje.Month &&
                            g.Data.Year == hoje.Year)
                .Sum(g => g.Valor);

            lbVLGastosMes.Text = total.ToString("C2");
        }

        private async Task AtualizarDistanciaRodada(int veiculoId)
        {
            var gastos = await bancoDados.ListarGastosPorVeiculo(veiculoId);

            if (gastos.Count < 2)
            {
                lbDistanciaRodada.Text = "0 km";
                return;
            }

            int menorKm = gastos.Min(g => g.Quilometragem);
            int maiorKm = gastos.Max(g => g.Quilometragem);

            int distancia = maiorKm - menorKm;

            lbDistanciaRodada.Text = $"{distancia} km";
        }

        private async Task AtualizarCustoKM(int veiculoId)
        {
            var gastos = await bancoDados.ListarGastosPorVeiculo(veiculoId);

            var quilometragens = gastos
                .Select(g => g.Quilometragem)
                .Distinct()
                .OrderBy(km => km)
                .ToList();

            if (quilometragens.Count < 2)
            {
                lbCustoPorKM.Text = "R$ 0,00";
                return;
            }

            int kmInicial = quilometragens.First();
            int kmFinal = quilometragens.Last();

            int kmRodados = kmFinal - kmInicial;

            decimal custoTotal = gastos
                .Where(g => g.Quilometragem > kmInicial &&
                            g.Quilometragem <= kmFinal)
                .Sum(g => g.Valor);

            if (kmRodados <= 0)
            {
                lbCustoPorKM.Text = "R$ 0,00";
                return;
            }

            decimal custoPorKM = custoTotal / kmRodados;

            lbCustoPorKM.Text = custoPorKM.ToString("C2");
        }

        private async void btHistoricoGastos_Clicked(object sender, EventArgs e)
        {
            if (pickerVeiculos.SelectedItem is not Veiculo veiculo)
            {
                await DisplayAlert("Atenção", "Selecione um veículo primeiro.", "OK");
                return;
            }

            await Navigation.PushAsync(new HistoricoGastos(veiculo.Id));
        }
    }
}
