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
    public partial class RegisterForm : Form {
        public RegisterForm() {
            InitializeComponent();
        }

        private void btnCreateUser_Click(object sender, EventArgs e) {
            try {
                if (!DataStore.IsEmailUnique(txtUserEmail.Text)) {
                    lblRegisterMessage.Text = "Email already exists.";
                    return;
                }

                UserInfo newUser = new UserInfo(
                    txtFirstName.Text,
                    txtLastName.Text,
                    txtUserEmail.Text,
                    txtUserAddress.Text,
                    txtUserCity.Text
                );

                DataStore.Users.Add(newUser);
                DataStore.SaveUsersToCSV();

                lblRegisterMessage.Text = "User created successfully!";
            } catch (Exception ex) {
                lblRegisterMessage.Text = ex.Message;
            }
        }
    }
}
