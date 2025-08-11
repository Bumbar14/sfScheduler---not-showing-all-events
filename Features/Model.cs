using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging.Messages;
using SQLite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace sfScheduler___not_showing_all_events.Features
{
    public class Models : ObservableObject
    {
        public class NightComplete
        {
            [PrimaryKey]
            public string NightID { get; set; }
            public string NightName { get; set; }
            public DateTime NightStartDate { get; set; }
            public DateTime NightEndDate { get; set; }
            public int NightNumber { get; set; }
            public string NightImage { get; set; }
            public string NightImage_thumbnail { get; set; }
            public string NightImage_image { get; set; }
            public double NightLatitude { get; set; }
            public double NightLongitute { get; set; }
            public string Address { get; set; }
            public string Comments { get; set; }
            public int TripID { get; set; }
            public string TripName { get; set; }
            public int NightTypeID { get; set; }
            public string NightTypeName { get; set; }
            public double NightRating { get; set; }
            public double NightRatingCalm { get; set; }
            public double NightRatingCalmMorning { get; set; }
            public double NightRatingView { get; set; }
            public double NightRatingNature { get; set; }
            public double NightRatingFeeling { get; set; }
            public double NightRatingHospitality { get; set; }
            public string ConsecutiveTrip { get; set; }
            public int NightVarietyID { get; set; }
            public decimal NightExpenses { get; set; }


        }

        public class Night
        {
            [PrimaryKey]
            public string NightID { get; set; }

            public string NightName { get; set; }

            private DateTime nightStartDate;
            public DateTime NightStartDate
            {
                get
                {
                    return nightStartDate;
                }

                set
                {

                    nightStartDate = DateTime.SpecifyKind(value, DateTimeKind.Unspecified);
                }
            }
            private DateTime nightEndDate;
            public DateTime NightEndDate
            {
                get
                {
                    return nightEndDate;
                }

                set
                {

                    nightEndDate = DateTime.SpecifyKind(value, DateTimeKind.Unspecified);
                }

            }

            public int NightNumber { get; set; }
            public string NightImage { get; set; }
            public string NightImage_thumbnail { get; set; }
            public string NightImage_image { get; set; }
            public double NightLatitude { get; set; }
            public double NightLongitute { get; set; }
            public string Address { get; set; }
            public string Comments { get; set; }
            public int NightTripID { get; set; }
            public string NightCloudKey { get; set; }
            public int NightDeleted { get; set; }
            public int NightTypeID { get; set; }
            public double NightLastTimeModified { get; set; }
            public float NightRating { get; set; }
            public float NightRatingCalm { get; set; }
            public float NightRatingCalmMorning { get; set; }
            public float NightRatingView { get; set; }
            public float NightRatingNature { get; set; }
            public float NightRatingFeeling { get; set; }
            public float NightRatingHospitality { get; set; }
            public int NightVarietyID { get; set; }
            public decimal NightExpenses { get; set; }

        }

        public class Trip
        {
            [PrimaryKey]
            public int TripId { get; set; }
            public string TripName { get; set; }
            public string TripCloudKey { get; set; }
            public DateTime TripStartDate { get; set; }
            public DateTime TripEndDate { get; set; }
            public string TripColor { get; set; }
            public double TripLastTimeModified { get; set; }
            public int IsDeleted { get; set; }
        }

        public class NightAppointment
        {
            public DateTime From { get; set; }
            public DateTime To { get; set; }
            public bool IsAllDay { get; set; }
            public string NightName { get; set; }
            public Brush Background { get; set; }
            public string ID { get; set; }
        }
       
    }
}
