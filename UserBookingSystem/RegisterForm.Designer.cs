namespace UserBookingSystem {
    partial class RegisterForm {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            lblFirstNamePrompt = new Label();
            txtFirstName = new TextBox();
            lblLastNamePrompt = new Label();
            txtLastName = new TextBox();
            lblEmailPrompt = new Label();
            txtUserEmail = new TextBox();
            lblAddressPrompt = new Label();
            txtUserAddress = new TextBox();
            lblCityPrompt = new Label();
            txtUserCity = new TextBox();
            btnCreateUser = new Button();
            lblRegisterMessage = new Label();
            SuspendLayout();
            // 
            // lblFirstNamePrompt
            // 
            lblFirstNamePrompt.AutoSize = true;
            lblFirstNamePrompt.Location = new Point(37, 34);
            lblFirstNamePrompt.Name = "lblFirstNamePrompt";
            lblFirstNamePrompt.Size = new Size(76, 20);
            lblFirstNamePrompt.TabIndex = 0;
            lblFirstNamePrompt.Text = "Firstname:";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(188, 27);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(125, 27);
            txtFirstName.TabIndex = 1;
            // 
            // lblLastNamePrompt
            // 
            lblLastNamePrompt.AutoSize = true;
            lblLastNamePrompt.Location = new Point(37, 66);
            lblLastNamePrompt.Name = "lblLastNamePrompt";
            lblLastNamePrompt.Size = new Size(75, 20);
            lblLastNamePrompt.TabIndex = 2;
            lblLastNamePrompt.Text = "Lastname:";
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(189, 62);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(125, 27);
            txtLastName.TabIndex = 3;
            // 
            // lblEmailPrompt
            // 
            lblEmailPrompt.AutoSize = true;
            lblEmailPrompt.Location = new Point(37, 99);
            lblEmailPrompt.Name = "lblEmailPrompt";
            lblEmailPrompt.Size = new Size(49, 20);
            lblEmailPrompt.TabIndex = 4;
            lblEmailPrompt.Text = "Email:";
            // 
            // txtUserEmail
            // 
            txtUserEmail.Location = new Point(187, 96);
            txtUserEmail.Name = "txtUserEmail";
            txtUserEmail.Size = new Size(125, 27);
            txtUserEmail.TabIndex = 5;
            // 
            // lblAddressPrompt
            // 
            lblAddressPrompt.AutoSize = true;
            lblAddressPrompt.Location = new Point(37, 132);
            lblAddressPrompt.Name = "lblAddressPrompt";
            lblAddressPrompt.Size = new Size(65, 20);
            lblAddressPrompt.TabIndex = 6;
            lblAddressPrompt.Text = "Address:";
            // 
            // txtUserAddress
            // 
            txtUserAddress.Location = new Point(187, 132);
            txtUserAddress.Name = "txtUserAddress";
            txtUserAddress.Size = new Size(125, 27);
            txtUserAddress.TabIndex = 7;
            // 
            // lblCityPrompt
            // 
            lblCityPrompt.AutoSize = true;
            lblCityPrompt.Location = new Point(37, 171);
            lblCityPrompt.Name = "lblCityPrompt";
            lblCityPrompt.Size = new Size(37, 20);
            lblCityPrompt.TabIndex = 8;
            lblCityPrompt.Text = "City:";
            // 
            // txtUserCity
            // 
            txtUserCity.Location = new Point(187, 171);
            txtUserCity.Name = "txtUserCity";
            txtUserCity.Size = new Size(125, 27);
            txtUserCity.TabIndex = 9;
            // 
            // btnCreateUser
            // 
            btnCreateUser.Location = new Point(140, 250);
            btnCreateUser.Name = "btnCreateUser";
            btnCreateUser.Size = new Size(94, 29);
            btnCreateUser.TabIndex = 10;
            btnCreateUser.Text = "Create User";
            btnCreateUser.UseVisualStyleBackColor = true;
            btnCreateUser.Click += btnCreateUser_Click;
            // 
            // lblRegisterMessage
            // 
            lblRegisterMessage.AutoSize = true;
            lblRegisterMessage.Location = new Point(48, 293);
            lblRegisterMessage.Name = "lblRegisterMessage";
            lblRegisterMessage.Size = new Size(0, 20);
            lblRegisterMessage.TabIndex = 11;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblRegisterMessage);
            Controls.Add(btnCreateUser);
            Controls.Add(txtUserCity);
            Controls.Add(lblCityPrompt);
            Controls.Add(txtUserAddress);
            Controls.Add(lblAddressPrompt);
            Controls.Add(txtUserEmail);
            Controls.Add(lblEmailPrompt);
            Controls.Add(txtLastName);
            Controls.Add(lblLastNamePrompt);
            Controls.Add(txtFirstName);
            Controls.Add(lblFirstNamePrompt);
            Name = "RegisterForm";
            Text = "Register User";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFirstNamePrompt;
        private TextBox txtFirstName;
        private Label lblLastNamePrompt;
        private TextBox txtLastName;
        private Label lblEmailPrompt;
        private TextBox txtUserEmail;
        private Label lblAddressPrompt;
        private TextBox txtUserAddress;
        private Label lblCityPrompt;
        private TextBox txtUserCity;
        private Button btnCreateUser;
        private Label lblRegisterMessage;
    }
}