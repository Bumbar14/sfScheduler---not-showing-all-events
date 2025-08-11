using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using sfScheduler___not_showing_all_events.Features;
using sfScheduler___not_showing_all_events.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sfScheduler___not_showing_all_events.PageModels
{

    public partial class WelcomePageModel : BaseViewModel
    {
        private readonly INavigationService _navigationService;
        public WelcomePageModel(INavigationService navigationService) : base(navigationService)
        {
            Text = "Testing the Binding";
        }

        [ObservableProperty]
        string text;

        [RelayCommand]
        public async Task Calendar()
        {
            try
            {
                Text = "Binding Works";
                await _navigationService.NavigateToAsync(nameof(CalendarPage));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Navigation error: {ex}");
                throw; // ali pokaži alert
            }
        }
    }
}
