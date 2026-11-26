using ConsumoCombustibleApp.ViewModels;

namespace ConsumoCombustibleApp.Views;

public partial class RendimientoView : ContentPage
{
    public RendimientoView()
    {
        InitializeComponent();
        BindingContext = new RendimientoViewModel();
    }
}