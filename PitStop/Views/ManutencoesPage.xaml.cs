using Pitstop.ViewModels;

namespace Pitstop.Views;

public partial class ManutencoesPage : ContentPage
{
    private readonly ManutencoesViewModel _vm;

    public ManutencoesPage(ManutencoesViewModel vm)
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
