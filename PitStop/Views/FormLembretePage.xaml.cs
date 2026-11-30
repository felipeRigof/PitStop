using Pitstop.ViewModels;

namespace Pitstop.Views;

public partial class FormLembretePage : ContentPage
{
    public FormLembretePage(FormLembreteViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
