using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserBookingSystem {
    public class BookingInfo : IImportable<BookingInfo>, IExportable {
        public string Email { get; set; }
        public string Building { get; set; }
        public string RoomName { get; set; }
        public DateTime Day { get; set; }
        public string TimeSlot { get; set; }

        public BookingInfo() {
        }

        public BookingInfo(string email, string building, string roomName, DateTime day, string timeSlot) {
            Email = email;
            Building = building;
            RoomName = roomName;
            Day = day.Date;
            TimeSlot = timeSlot;
        }

        public BookingInfo ImportFromCSV(string CSV) {
            string[] Chunks;

            if (string.IsNullOrWhiteSpace(CSV)) {
                throw new ArgumentException("Invalid booking CSV content.");
            } else if ((Chunks = CSV.Split(',')).Length != 5) {
                throw new ArgumentException("Booking CSV must have 5 chunks.");
            }

            return new BookingInfo(
                Chunks[0],
                Chunks[1],
                Chunks[2],
                DateTime.Parse(Chunks[3]),
                Chunks[4]
            );
        }

        public BookingInfo ImportFromXML(string XML) {
            throw new NotImplementedException();
        }

        public BookingInfo ImportFromCoustom(string Coustom) {
            throw new NotImplementedException();
        }

        public BookingInfo ImportFromJSON(string JSON) {
            throw new NotImplementedException();
        }

        public override string ToString() {
            return Email + " booked " + RoomName + " in " + Building + " on " + Day.ToShortDateString() + " at " + TimeSlot;
        }

        public string ToCustom() {
            return ToString();
        }

        public string ToCSV() {
            return Email + "," +
                   Building + "," +
                   RoomName + "," +
                   Day.ToString("yyyy-MM-dd") + "," +
                   TimeSlot;
        }

        public string ToXML() {
            return "<BookingInfo><email>" + Email + "</email><building>" + Building + "</building><room>" + RoomName +
                   "</room><day>" + Day.ToString("yyyy-MM-dd") + "</day><time>" + TimeSlot + "</time></BookingInfo>";
        }

        public string ToJSON() {
            return "{\"email\":\"" + Email +
                   "\",\"building\":\"" + Building +
                   "\",\"room\":\"" + RoomName +
                   "\",\"day\":\"" + Day.ToString("yyyy-MM-dd") +
                   "\",\"time\":\"" + TimeSlot + "\"}";
        }
    }
}