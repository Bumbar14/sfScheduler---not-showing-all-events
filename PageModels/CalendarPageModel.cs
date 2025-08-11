using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using sfScheduler___not_showing_all_events.Features;
using Syncfusion.Maui.Scheduler;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using static sfScheduler___not_showing_all_events.Features.Models;

namespace sfScheduler___not_showing_all_events.PageModels
{
    public partial class CalendarPageModel : BaseViewModel
    {
        // SYNCFUSION SOLUTION - doesn't work, because some events are not shown if they spawn through more tha none week

        #region initialization
        public static CalendarPageModel Instance { get; private set; }
        public ICommand QueryAppointmentsCommand { get; set; }
        public SchedulerView SchedulerView { get; set; }
        private readonly INavigationService _navigationService;
        private readonly DatabaseConnection _databaseConnection = new DatabaseConnection();
        // public override void Init(object initData)
        public CalendarPageModel(INavigationService navigationService) : base(navigationService)
        {
            Instance = this;
            _navigationService = navigationService;
            ShowNights = new ObservableCollection<NightAppointment>();
            AllNightsAsEvents = new ObservableCollection<NightAppointment>();
            SelectedNightAppointment = new NightAppointment();
            allNights = new List<Night>();
            SchedulerView = SchedulerView.Month;
            this.QueryAppointmentsCommand = new Command<object>(LoadMoreNights, CanLoadMoreAppointments);
            IsVisible = false;
            

        }

        public async override Task OnAppearing()
        {
        }
        #endregion

        [ObservableProperty]
        string text;

        #region Tasks and methods
        async Task GetNights()
        {
            if (allNights.Count > 0 && tripList.Count > 0) return;
            allNights =  _databaseConnection.GetAllNightsAsync();

            tripList = await _databaseConnection.GetTrips();
            foreach (var item in allNights)
            {
                var trip = tripList.Where(t => t.TripId == item.NightTripID).FirstOrDefault();


                //AllNightsAsEvents.Add(new NightAppointment()
                //{
                //    NightName = item.NightName,
                //    From = item.NightStartDate,
                //    To = item.NightEndDate.AddDays(-1),
                //    IsAllDay = true,
                //    Background = Color.FromArgb(color),
                //    ID = item.NightID,
                //});

                string color = "";
                if (trip != null)
                {
                    color = trip.TripColor;
                }

                if (string.IsNullOrEmpty(color))
                {
                    color = "#ff7400";
                }

                var brush = new SolidColorBrush(Color.FromArgb(color));

                AllNightsAsEvents.Add(item: new NightAppointment()
                {
                    NightName = item.NightName,
                    From = item.NightStartDate,
                    To = item.NightEndDate.AddDays(-1),
                    IsAllDay = true,
                    Background = brush,
                    ID = item.NightID,
                });


            }
        }
        public void LoadNight()
        {
            if (SelectedNightAppointment is null)
            {
                IsVisible = false;
                return;
            }
            SelectedNight = allNights.Where(n => n.NightID == SelectedNightAppointment.ID).FirstOrDefault();
            if (SelectedNight is null)
            {
                SelectedTrip = new Trip();
                IsVisible = false;
            }
            else
            {
                SelectedTrip = tripList.Where(t => t.TripId == SelectedNight.NightTripID).FirstOrDefault();
                IsVisible = true;
            }
        }

        public void AddNewNight()
        {
            ShowNight = false;

        }
        [RelayCommand]
        public async Task OpenSelectedNight()
        {
            if (SelectedNight is null) return;
            //await _navigationService.NavigateToAsync(nameof(DetailNightPage), new Dictionary<string, object>
            //{
            //    {"Night",  SelectedNight}
            //});
        }
        private async void LoadMoreNights(object obj)
        {
            ShowBusyIndicator = true;

            // 1. Zagotovi, da imamo naložene dogodke
            if (AllNightsAsEvents.Count == 0)
            {
                await GetNights();
            }

            // 2. Pridobi vidni datumski razpon iz Schedulerja
            if (obj is not SchedulerQueryAppointmentsEventArgs args)
            {
                Debug.WriteLine("❌ Scheduler argumenti niso pravilni.");
                ShowBusyIndicator = false;
                return;
            }

            var visibleStartDate = args.VisibleDates.Min().Date;
            var visibleEndDate = args.VisibleDates.Max().Date;

            // 3. Filtriraj dogodke glede na vidni razpon
            var eventCollection = new ObservableCollection<NightAppointment>(
                AllNightsAsEvents.Where(e =>
                    e.From.Date <= visibleEndDate && e.To.Date >= visibleStartDate
                ));


            // 3. Izpiši vse dogodke in ali bi morali biti prikazani
            LogFilteringReasons(eventCollection, visibleStartDate, visibleEndDate);

            // 5. Posodobi prikazane dogodke
            if (SchedulerView != SchedulerView.Agenda)
            {
                ShowNights = eventCollection;
            }
            else
            {
                foreach (var meeting in eventCollection)
                {
                    if (!ShowNights.Contains(meeting))
                        ShowNights?.Add(meeting);
                }
            }

            ShowBusyIndicator = false;
        }

        private void LogFilteringReasons(
            ObservableCollection<NightAppointment> allEvents,
            DateTime visibleStart,
            DateTime visibleEnd)
        {
            foreach (var evt in allEvents)
            {
                if (evt.Background is SolidColorBrush solidBrush)
                {
                    var bgColor = solidBrush.Color;
                    System.Diagnostics.Debug.WriteLine(
                   $"{evt.ID} | {evt.NightName}: {evt.From:yyyy-MM-dd HH:mm:ss} → {evt.To:yyyy-MM-dd HH:mm:ss} | Is it all day? = {evt.IsAllDay} | Background: {bgColor} ");

                }
            }
        }


        private bool CanLoadMoreAppointments(object obj)
        {
            return true;
        }

        #endregion

        List<Night> allNights;
        [ObservableProperty]
        private ObservableCollection<NightAppointment> showNights;

        [ObservableProperty]
        private ObservableCollection<NightAppointment> allNightsAsEvents;

        [ObservableProperty]
        private bool showBusyIndicator;

        [ObservableProperty]
        private NightAppointment selectedNightAppointment;
        [ObservableProperty]
        private Night selectedNight;
        [ObservableProperty]
        private Trip selectedTrip;
        private List<Trip> tripList;
        [ObservableProperty]
        private bool showNight;
        [ObservableProperty]
        private bool isVisible;
    }
}
