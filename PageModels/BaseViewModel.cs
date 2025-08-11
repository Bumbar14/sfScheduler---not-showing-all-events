using CommunityToolkit.Mvvm.ComponentModel;
using sfScheduler___not_showing_all_events.Features;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sfScheduler___not_showing_all_events.PageModels
{
    public partial class BaseViewModel : ObservableObject
    {
        protected readonly INavigationService NavigationService;

        public BaseViewModel(INavigationService navigationService)
        {
            NavigationService = navigationService; ;
        }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotBusy))]
        bool isBusy;

        [ObservableProperty]
        string title;
        public bool IsNotBusy => !IsBusy;

        public virtual async Task OnAppearing()
        {

        }

        public virtual async Task OnDisappearing()
        {

        }

    }
}
