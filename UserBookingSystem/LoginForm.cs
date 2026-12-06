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
    public partial class LoginForm : Form {
        public LoginForm() {
            InitializeComponent();
        }

        private void btnLoginUser_Click(object sender, EventArgs e) {

            UserInfo user = DataStore.Login(txtLoginEmail.Text);

            if (user == null) {
                lblLoginMessage.Text = "User not found.";
            } else {
                BookingForm bookingForm = new BookingForm(user);
                bookingForm.Show();
                this.Hide();
            }
        }

        private void btnOpenRegisterForm_Click(object sender, EventArgs e) {
            RegisterForm registerForm = new RegisterForm();
            registerForm.ShowDialog();

            DataStore.LoadUsersFromCSV();
        }
    }
}
