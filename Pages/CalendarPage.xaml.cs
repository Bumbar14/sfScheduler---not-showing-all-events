using sfScheduler___not_showing_all_events.PageModels;
using Syncfusion.Maui.Scheduler;
using static sfScheduler___not_showing_all_events.Features.Models;

namespace sfScheduler___not_showing_all_events.Pages;

public partial class CalendarPage : BasePage
{
    CalendarPageModel _viewModel;
    public CalendarPage(CalendarPageModel viewModel) : base(viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    private void OnSchedulerTapped(object sender, SchedulerTappedEventArgs e)
    {
        // Access the appointments, selected date, and scheduler element
        var appointments = e.Appointments;

        var schedulerElement = e.Element;
        NightAppointment selectedNight = new NightAppointment();
        if (appointments != null)
        {

            var selectedAppointment = appointments[0];
            if (selectedAppointment is NightAppointment)
            {
                selectedNight = (NightAppointment)appointments[0];

            }
        }
        CalendarPageModel.Instance.SelectedNightAppointment = selectedNight;
        CalendarPageModel.Instance.LoadNight();
    }
}