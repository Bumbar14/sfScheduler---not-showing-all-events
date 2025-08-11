using sfScheduler___not_showing_all_events.Pages;

namespace sfScheduler___not_showing_all_events
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(WelcomePage), typeof(WelcomePage));

            Routing.RegisterRoute(nameof(CalendarPage), typeof(CalendarPage));
        }
    }
}
