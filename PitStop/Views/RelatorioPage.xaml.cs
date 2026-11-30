using Pitstop.ViewModels;

namespace Pitstop.Views;

public partial class RelatorioPage : ContentPage
{
    private readonly RelatorioViewModel _vm;

    public RelatorioPage(RelatorioViewModel vm)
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
