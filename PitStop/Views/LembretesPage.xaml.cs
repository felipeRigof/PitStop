using Pitstop.ViewModels;

namespace Pitstop.Views;

public partial class LembretesPage : ContentPage
{
    private readonly LembretesViewModel _vm;

    public LembretesPage(LembretesViewModel vm)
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
