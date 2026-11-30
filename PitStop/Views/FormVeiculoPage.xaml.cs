using Pitstop.ViewModels;

namespace Pitstop.Views;

public partial class FormVeiculoPage : ContentPage
{
    public FormVeiculoPage(FormVeiculoViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
