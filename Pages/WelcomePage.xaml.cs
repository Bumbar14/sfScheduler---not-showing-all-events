using sfScheduler___not_showing_all_events.PageModels;

namespace sfScheduler___not_showing_all_events.Pages;

public partial class WelcomePage : BasePage
{
    private readonly WelcomePageModel _viewModel;
    public WelcomePage(WelcomePageModel viewModel) : base(viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }
}