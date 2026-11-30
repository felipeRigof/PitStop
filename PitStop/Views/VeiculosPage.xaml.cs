using Pitstop.ViewModels;

namespace Pitstop.Views;

public partial class VeiculosPage : ContentPage
{
    private readonly VeiculosViewModel _vm;

    public VeiculosPage(VeiculosViewModel vm)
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
