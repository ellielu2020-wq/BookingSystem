using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserBookingSystem {
    public static class DataStore {
        public static List<UserInfo> Users = new List<UserInfo>();
        public static List<BookingInfo> Bookings = new List<BookingInfo>();

        public static string UsersFile = "UsersInfo.csv";
        public static string BookingsFile = "BookingsInfo.csv";

        public static List<RoomInfo> Rooms = new List<RoomInfo>()
        {
            new RoomInfo("Gorrie Hall (UAB)", "GH-101"),
            new RoomInfo("Gorrie Hall (UAB)", "GH-102"),
            new RoomInfo("Gorrie Hall (UAB)", "GH-201"),

            new RoomInfo("Sterne Library (UAB)", "SL-110"),
            new RoomInfo("Sterne Library (UAB)", "SL-210"),
            new RoomInfo("Sterne Library (UAB)", "SL-310"),

            new RoomInfo("Lister Library (UAB)", "LL-101"),
            new RoomInfo("Lister Library (UAB)", "LL-202"),
            new RoomInfo("Lister Library (UAB)", "LL-303")
        };

        public static void LoadUsersFromCSV() {
            Users.Clear();

            if (File.Exists(UsersFile) == false) {
                File.WriteAllText(
                    UsersFile,
                    "FirstName,LastName,Email,Address,City" + Environment.NewLine +
                    "Jordan,Smith,jordan@uab.edu,1720 2nd Ave S,Birmingham" + Environment.NewLine +
                    "Taylor,Brown,taylor@uab.edu,900 13th St S,Birmingham" + Environment.NewLine
                );
            }

            string[] Lines = File.ReadAllLines(UsersFile);
            UserInfo TempUser = new UserInfo();

            foreach (string Line in Lines) {
                if (string.IsNullOrWhiteSpace(Line)) {
                    continue;
                }

                if (Line.StartsWith("FirstName,")) {
                    continue;
                }

                string[] Chunks = Line.Split(',');

                if (Chunks.Length != 5) {
                    continue;
                }

                UserInfo NewUser = TempUser.ImportFromCSV(Line);

                if (IsEmailUnique(NewUser.GetEmail())) {
                    Users.Add(NewUser);
                }
            }
        }

        public static void SaveUsersToCSV() {
            List<string> Lines = new List<string>();

            Lines.Add("FirstName,LastName,Email,Address,City");

            foreach (UserInfo User in Users) {
                Lines.Add(User.ToCSV());
            }

            File.WriteAllLines(UsersFile, Lines);
        }

        public static void LoadBookingsFromCSV() {
            Bookings.Clear();

            if (File.Exists(BookingsFile) == false) {
                File.WriteAllText(BookingsFile, "Email,Building,RoomName,Day,TimeSlot" + Environment.NewLine);
            }

            string[] Lines = File.ReadAllLines(BookingsFile);
            BookingInfo TempBooking = new BookingInfo();

            foreach (string Line in Lines) {
                if (string.IsNullOrWhiteSpace(Line)) {
                    continue;
                }

                if (Line.StartsWith("Email,")) {
                    continue;
                }

                string[] Chunks = Line.Split(',');

                if (Chunks.Length != 5) {
                    continue;
                }

                Bookings.Add(TempBooking.ImportFromCSV(Line));
            }
        }

        public static void SaveBookingsToCSV() {
            List<string> Lines = new List<string>();

            Lines.Add("Email,Building,RoomName,Day,TimeSlot");

            foreach (BookingInfo Booking in Bookings) {
                Lines.Add(Booking.ToCSV());
            }

            File.WriteAllLines(BookingsFile, Lines);
        }

        public static bool IsEmailUnique(string email) {
            foreach (UserInfo User in Users) {
                if (User.GetEmail().ToLower() == email.Trim().ToLower()) {
                    return false;
                }
            }

            return true;
        }

        public static UserInfo Login(string email) {
            foreach (UserInfo User in Users) {
                if (User.GetEmail().ToLower() == email.Trim().ToLower()) {
                    return User;
                }
            }

            return null;
        }

        public static List<RoomInfo> GetAvailableRooms(string building, DateTime day, string timeSlot) {
            List<RoomInfo> AvailableRooms = new List<RoomInfo>();

            foreach (RoomInfo Room in Rooms) {
                if (Room.Building == building) {
                    bool IsBooked = false;

                    foreach (BookingInfo Booking in Bookings) {
                        if (Booking.Building == building &&
                            Booking.RoomName == Room.RoomName &&
                            Booking.Day.Date == day.Date &&
                            Booking.TimeSlot == timeSlot) {
                            IsBooked = true;
                        }
                    }

                    if (IsBooked == false) {
                        AvailableRooms.Add(Room);
                    }
                }
            }

            return AvailableRooms;
        }

        public static bool AddBooking(UserInfo user, RoomInfo room, DateTime day, string timeSlot) {
            foreach (BookingInfo Booking in Bookings) {
                if (Booking.Building == room.Building &&
                    Booking.RoomName == room.RoomName &&
                    Booking.Day.Date == day.Date &&
                    Booking.TimeSlot == timeSlot) {
                    return false;
                }
            }

            BookingInfo NewBooking = new BookingInfo(
                user.GetEmail(),
                room.Building,
                room.RoomName,
                day,
                timeSlot
            );

            Bookings.Add(NewBooking);
            SaveBookingsToCSV();

            return true;
        }
    }
}