using SQLite;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static sfScheduler___not_showing_all_events.Features.Models;

namespace sfScheduler___not_showing_all_events.Features
{
    public class DatabaseConnection
    {
        public const string DBFileName = "iVan.db";


        // Connection to use flags
        public const SQLite.SQLiteOpenFlags Flags =
            // open the database in read/write mode
            SQLite.SQLiteOpenFlags.ReadWrite |
            // create the database if it doesn't exist
            SQLite.SQLiteOpenFlags.Create |
            // enable multi-threaded database access
            SQLite.SQLiteOpenFlags.SharedCache;

        static public string databasePathEmbeddedResources
        {
            get
            {
                string databasePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), DBFileName);
                return databasePath;

            }
        }

        static SQLiteAsyncConnection Database;

        internal static readonly AsyncLazy<DatabaseConnection> Instance = new AsyncLazy<DatabaseConnection>(async () =>
        {
            var instance = new DatabaseConnection();
            CreateTablesResult result = await Database.CreateTablesAsync<Night, Trip>();
            return instance;
        });

        public DatabaseConnection()
        {
            Database = new SQLiteAsyncConnection(databasePathEmbeddedResources, Flags);
            Task.Run(async () => await Database.CreateTablesAsync<Night, Trip>()).Wait();
        }
        // CRUD operations for all tables
        internal async Task<int> SaveNight(Night nightData)
        {
            // Check if night with same ID already exists
            List<Night> currentNights = GetAllNightsAsync();
            bool exist = currentNights.Any(night => night.NightID == nightData.NightID);
            if (exist)
            {
                return 0;
            }
            return await Database.InsertAsync(nightData);
        }
        internal Task<int> UpdateNight(Night nightData)
        {
            return Database.UpdateAsync(nightData);
        }

        internal List<Night> GetAllNightsAsync()
        {
            var nights = new List<Night>
            {
                new Night {
                    NightID = "174341398250123,16",
                    NightName = "Test3",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-03-30T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-03-31T11:39:34.769092"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 1
                },
                new Night {
                    NightID = "174349708332171,6",
                    NightName = "Test10",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-03-31T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-02T00:00:00"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 1
                },
                new Night {
                    NightID = "174367040785710,3",
                    NightName = "Test17",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-02T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-04T00:00:00"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 1
                },
                new Night {
                    NightID = "174383772230140,47",
                    NightName = "Test24",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-04T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-08T00:00:00"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 1
                },
                new Night {
                    NightID = "174418492835721,12",
                    NightName = "Test31",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-08T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-09T09:48:32.8875681"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 1
                },
                new Night {
                    NightID = "174427071514167,47",
                    NightName = "Test38",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-09T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-10T09:37:33.4744916"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 1
                },
                new Night {
                    NightID = "174437806809211",
                    NightName = "Test45",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-10T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-12T00:00:00"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 1
                },
                new Night {
                    NightID = "174456409234833",
                    NightName = "Test52",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-12T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-14T00:00:00"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 3
                },
                new Night {
                    NightID = "174471061414511,03",
                    NightName = "Test59",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-14T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-15T11:49:53.2574957"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 1
                },
                new Night {
                    NightID = "174478700192317,28",
                    NightName = "Test66",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-15T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-16T09:03:06.0484755"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 1
                },
                new Night {
                    NightID = "174487836079649,8",
                    NightName = "Test73",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-16T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-17T10:25:47.6728986"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 3
                },
                new Night {
                    NightID = "174495900474036,1",
                    NightName = "Test80",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-17T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-18T08:49:46.1521661"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 1
                },
                new Night {
                    NightID = "174505249449625,62",
                    NightName = "Test87",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-18T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-19T10:48:01.4497856"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 10
                },
                new Night {
                    NightID = "174516854013757,3",
                    NightName = "Test94",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-19T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-21T00:00:00"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 0
                },
                new Night {
                    NightID = "174530780978250,38",
                    NightName = "Test101",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-21T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-22T09:43:12.7149916"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 1
                },
                new Night {
                    NightID = "174539131938782,97",
                    NightName = "Test108",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-22T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-24T00:00:00"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 0
                },
                new Night {
                    NightID = "174556447856444,7",
                    NightName = "Test115",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-24T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-25T09:00:36.5675814"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 1
                },
                new Night {
                    NightID = "174564706506240,78",
                    NightName = "Test122",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-25T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-26T07:57:13.7790446"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 1
                },
                new Night {
                    NightID = "174574899390628,3",
                    NightName = "Test129",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-26T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-27T12:15:35.3498106"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 3
                },
                new Night {
                    NightID = "174582690176692,44",
                    NightName = "Test136",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-27T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-28T09:54:48.0440777"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 1
                },
                new Night {
                    NightID = "174591408208148,06",
                    NightName = "Test143",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-28T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-29T10:07:48.6002557"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 3
                },
                new Night {
                    NightID = "174600271488693,28",
                    NightName = "Test150",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-04-29T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-05-01T00:00:00"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 3
                },
                new Night {
                    NightID = "174616822369611,1",
                    NightName = "Test157",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-05-01T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-05-02T08:43:02.9861258"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 3
                },
                new Night {
                    NightID = "174625137047423,16",
                    NightName = "Test164",
                    NightStartDate = DateTime.SpecifyKind(DateTime.Parse("2025-05-02T00:00:00"), DateTimeKind.Unspecified),
                    NightEndDate = DateTime.SpecifyKind(DateTime.Parse("2025-05-03T07:49:14.7776878"), DateTimeKind.Unspecified),
                    NightTripID = 44,
                    NightTypeID = 3
                }
            };


            return nights;
        }
        internal Task<int> DeleteNight(Night item)
        {
            return Database.DeleteAsync(item);
        }

        internal async Task<bool> DeleteTableNight()
        {
            await Database.DropTableAsync<Night>();
            await Database.CreateTableAsync<Night>();
            return true;
        }

        internal async Task<List<Trip>> GetTrips()
        {
            List<Trip> allTrips = await Database.Table<Trip>().ToListAsync();
            foreach (var trip in allTrips)
            {
                if (trip.IsDeleted == 1)
                {
                    allTrips.Remove(trip);
                }
            }

            return allTrips;
        }

        internal Task<int> UpdateTrip(Trip trip)
        {
            return Database.UpdateAsync(trip);
        }
        internal Task<int> SaveNewTrip(Trip trip)
        {
            return Database.InsertAsync(trip);
        }
        internal Task<int> DeleteTrip(Trip item)
        {
            return Database.DeleteAsync(item);
        }
        async internal Task<bool> DeleteTripTable()
        {
            await Database.DropTableAsync<Trip>();
            await Database.CreateTableAsync<Trip>();
            await Database.InsertAsync(new Trip
            {
                TripId = 0,
                TripName = "Vse poti"
            });
            return true;
        }

        internal async Task DropAllTables()
        {
            await Database.DropTableAsync<Night>();
            await Database.DropTableAsync<Trip>();

            await Database.CreateTablesAsync<Night, Trip>();
        }


    }
}
