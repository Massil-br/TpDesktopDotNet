using mauiBookManager.ViewModels;

namespace mauiBookManager;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new MainViewModel();
    }
}
