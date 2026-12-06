using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UserBookingSystem {
    public partial class BookingForm : Form {
        public BookingForm() {
            InitializeComponent();
        }

        private UserInfo currentUser;

        //Used AI for quick generation of calculating time -Lu 
        private int GetTravelTime(string fromBuilding, string toBuilding) {
            if (fromBuilding == toBuilding) {
                return 0;
            }

            if (fromBuilding == "Gorrie Hall (UAB)" && toBuilding == "Sterne Library (UAB)") {
                return 6;
            } else if (fromBuilding == "Sterne Library (UAB)" && toBuilding == "Gorrie Hall (UAB)") {
                return 6;
            } else if (fromBuilding == "Gorrie Hall (UAB)" && toBuilding == "Lister Library (UAB)") {
                return 9;
            } else if (fromBuilding == "Lister Library (UAB)" && toBuilding == "Gorrie Hall (UAB)") {
                return 9;
            } else if (fromBuilding == "Sterne Library (UAB)" && toBuilding == "Lister Library (UAB)") {
                return 5;
            } else if (fromBuilding == "Lister Library (UAB)" && toBuilding == "Sterne Library (UAB)") {
                return 5;
            }

            return -1;
        }

        public BookingForm(UserInfo user) {
            InitializeComponent();
            currentUser = user;

            cmbBuildingSelection.SelectedIndex = 0;
            cmbTimeSelection.SelectedIndex = 0;

            cmbFromBuilding.SelectedIndex = 0;
            cmbToBuilding.SelectedIndex = 1;
        }

        private void btnSearchRooms_Click(object sender, EventArgs e) {
            lstAvailableRooms.Items.Clear();

            string building = cmbBuildingSelection.SelectedItem.ToString();
            DateTime selectedDay = calBookingDate.SelectionStart;
            string selectedTime = cmbTimeSelection.SelectedItem.ToString();

            var rooms = DataStore.GetAvailableRooms(building, selectedDay, selectedTime);

            foreach (var room in rooms) {
                lstAvailableRooms.Items.Add(room);
            }

            if (lstAvailableRooms.Items.Count == 0) {
                lblBookingMessage.Text = "No rooms available.";
            } else {
                lblBookingMessage.Text = "Select a room.";
            }
        }

        private void btnConfirmBooking_Click(object sender, EventArgs e) {
            if (lstAvailableRooms.SelectedItem == null) {
                lblBookingMessage.Text = "Please select a room.";
                return;
            }

            RoomInfo selectedRoom = (RoomInfo)lstAvailableRooms.SelectedItem;

            bool success = DataStore.AddBooking(
                currentUser,
                selectedRoom,
                calBookingDate.SelectionStart,
                cmbTimeSelection.SelectedItem.ToString()
            );

            if (success) {
                lblBookingMessage.Text = "Booking successful!";
                btnSearchRooms_Click(sender, e);
            } else {
                lblBookingMessage.Text = "Room already booked.";
            }
        }

        private void btnCalculateTravelTime_Click(object sender, EventArgs e) {
            string fromBuilding = cmbFromBuilding.SelectedItem.ToString();
            string toBuilding = cmbToBuilding.SelectedItem.ToString();

            int travelTime = GetTravelTime(fromBuilding, toBuilding);

            if (travelTime == 0) {
                lblTravelTimeResult.Text = "You are already at this building.";
            } else if (travelTime > 0) {
                lblTravelTimeResult.Text = "Estimated travel time: " + travelTime + " minutes.";
            } else {
                lblTravelTimeResult.Text = "Travel time not found.";
            }
        }
    }
}
