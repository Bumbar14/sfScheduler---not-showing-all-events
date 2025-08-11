using sfScheduler___not_showing_all_events.PageModels;

namespace sfScheduler___not_showing_all_events.Pages;

public partial class BasePage : ContentPage
{
    private readonly BaseViewModel _vm;

    public BasePage(BaseViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
    }
    private async void BasePage_Appearing(object sender, EventArgs e)
    {
        await _vm.OnAppearing();
    }

    private async void BasePage_Disappearing(object sender, EventArgs e)
    {
        await _vm.OnDisappearing();
    }
}