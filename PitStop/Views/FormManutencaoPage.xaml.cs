using Pitstop.ViewModels;

namespace Pitstop.Views;

public partial class FormManutencaoPage : ContentPage
{
    public FormManutencaoPage(FormManutencaoViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
