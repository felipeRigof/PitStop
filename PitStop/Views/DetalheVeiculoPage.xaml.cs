using Pitstop.ViewModels;

namespace Pitstop.Views;

public partial class DetalheVeiculoPage : ContentPage
{
    private readonly DetalheVeiculoViewModel _vm;

    public DetalheVeiculoPage(DetalheVeiculoViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.CarregarAsync();
    }
}
