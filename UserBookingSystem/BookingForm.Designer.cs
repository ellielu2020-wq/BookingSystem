namespace UserBookingSystem {
    partial class BookingForm {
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
            lblBuildingPrompt = new Label();
            cmbBuildingSelection = new ComboBox();
            lblDatePrompt = new Label();
            calBookingDate = new MonthCalendar();
            lblTimePrompt = new Label();
            cmbTimeSelection = new ComboBox();
            btnSearchRooms = new Button();
            lstAvailableRooms = new ListBox();
            btnConfirmBooking = new Button();
            lblBookingMessage = new Label();
            lblFromBuildingPrompt = new Label();
            cmbFromBuilding = new ComboBox();
            label1 = new Label();
            lblToBuildingPrompt = new Label();
            cmbToBuilding = new ComboBox();
            btnCalculateTravelTime = new Button();
            lblTravelTimeResult = new Label();
            SuspendLayout();
            // 
            // lblBuildingPrompt
            // 
            lblBuildingPrompt.AutoSize = true;
            lblBuildingPrompt.Location = new Point(17, 15);
            lblBuildingPrompt.Name = "lblBuildingPrompt";
            lblBuildingPrompt.Size = new Size(67, 20);
            lblBuildingPrompt.TabIndex = 0;
            lblBuildingPrompt.Text = "Building:";
            // 
            // cmbBuildingSelection
            // 
            cmbBuildingSelection.FormattingEnabled = true;
            cmbBuildingSelection.Items.AddRange(new object[] { "Gorrie Hall (UAB)", "Sterne Library (UAB)", "Lister Library (UAB)" });
            cmbBuildingSelection.Location = new Point(146, 12);
            cmbBuildingSelection.Name = "cmbBuildingSelection";
            cmbBuildingSelection.Size = new Size(191, 28);
            cmbBuildingSelection.TabIndex = 1;
            // 
            // lblDatePrompt
            // 
            lblDatePrompt.AutoSize = true;
            lblDatePrompt.Location = new Point(17, 53);
            lblDatePrompt.Name = "lblDatePrompt";
            lblDatePrompt.Size = new Size(88, 20);
            lblDatePrompt.TabIndex = 2;
            lblDatePrompt.Text = "Select Date:";
            // 
            // calBookingDate
            // 
            calBookingDate.Location = new Point(146, 52);
            calBookingDate.Name = "calBookingDate";
            calBookingDate.TabIndex = 3;
            // 
            // lblTimePrompt
            // 
            lblTimePrompt.AutoSize = true;
            lblTimePrompt.Location = new Point(12, 272);
            lblTimePrompt.Name = "lblTimePrompt";
            lblTimePrompt.Size = new Size(45, 20);
            lblTimePrompt.TabIndex = 4;
            lblTimePrompt.Text = "Time:";
            // 
            // cmbTimeSelection
            // 
            cmbTimeSelection.FormattingEnabled = true;
            cmbTimeSelection.Items.AddRange(new object[] { "8:00 AM", "9:00 AM", "10:00 AM", "11:00 AM", "12:00 PM", "1:00 PM", "2:00 PM", "3:00 PM", "4:00 PM" });
            cmbTimeSelection.Location = new Point(90, 272);
            cmbTimeSelection.Name = "cmbTimeSelection";
            cmbTimeSelection.Size = new Size(178, 28);
            cmbTimeSelection.TabIndex = 5;
            // 
            // btnSearchRooms
            // 
            btnSearchRooms.Location = new Point(319, 272);
            btnSearchRooms.Name = "btnSearchRooms";
            btnSearchRooms.Size = new Size(160, 29);
            btnSearchRooms.TabIndex = 6;
            btnSearchRooms.Text = "Search Rooms";
            btnSearchRooms.UseVisualStyleBackColor = true;
            btnSearchRooms.Click += btnSearchRooms_Click;
            // 
            // lstAvailableRooms
            // 
            lstAvailableRooms.FormattingEnabled = true;
            lstAvailableRooms.Location = new Point(90, 307);
            lstAvailableRooms.Name = "lstAvailableRooms";
            lstAvailableRooms.Size = new Size(669, 104);
            lstAvailableRooms.TabIndex = 7;
            // 
            // btnConfirmBooking
            // 
            btnConfirmBooking.Location = new Point(371, 417);
            btnConfirmBooking.Name = "btnConfirmBooking";
            btnConfirmBooking.Size = new Size(94, 29);
            btnConfirmBooking.TabIndex = 8;
            btnConfirmBooking.Text = "Book Room";
            btnConfirmBooking.UseVisualStyleBackColor = true;
            btnConfirmBooking.Click += btnConfirmBooking_Click;
            // 
            // lblBookingMessage
            // 
            lblBookingMessage.AutoSize = true;
            lblBookingMessage.Location = new Point(235, 385);
            lblBookingMessage.Name = "lblBookingMessage";
            lblBookingMessage.Size = new Size(0, 20);
            lblBookingMessage.TabIndex = 9;
            // 
            // lblFromBuildingPrompt
            // 
            lblFromBuildingPrompt.AutoSize = true;
            lblFromBuildingPrompt.Location = new Point(468, 15);
            lblFromBuildingPrompt.Name = "lblFromBuildingPrompt";
            lblFromBuildingPrompt.Size = new Size(102, 20);
            lblFromBuildingPrompt.TabIndex = 10;
            lblFromBuildingPrompt.Text = "From Building";
            // 
            // cmbFromBuilding
            // 
            cmbFromBuilding.FormattingEnabled = true;
            cmbFromBuilding.Items.AddRange(new object[] { "Gorrie Hall (UAB)", "Sterne Library (UAB)", "Lister Library (UAB)" });
            cmbFromBuilding.Location = new Point(598, 12);
            cmbFromBuilding.Name = "cmbFromBuilding";
            cmbFromBuilding.Size = new Size(151, 28);
            cmbFromBuilding.TabIndex = 11;
            // 
            // label1
            // 
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 0;
            // 
            // lblToBuildingPrompt
            // 
            lblToBuildingPrompt.AutoSize = true;
            lblToBuildingPrompt.Location = new Point(468, 52);
            lblToBuildingPrompt.Name = "lblToBuildingPrompt";
            lblToBuildingPrompt.Size = new Size(87, 20);
            lblToBuildingPrompt.TabIndex = 12;
            lblToBuildingPrompt.Text = "To Building:";
            // 
            // cmbToBuilding
            // 
            cmbToBuilding.FormattingEnabled = true;
            cmbToBuilding.Items.AddRange(new object[] { "Gorrie Hall (UAB)", "Sterne Library (UAB)", "Lister Library (UAB)" });
            cmbToBuilding.Location = new Point(598, 53);
            cmbToBuilding.Name = "cmbToBuilding";
            cmbToBuilding.Size = new Size(151, 28);
            cmbToBuilding.TabIndex = 13;
            // 
            // btnCalculateTravelTime
            // 
            btnCalculateTravelTime.Location = new Point(574, 107);
            btnCalculateTravelTime.Name = "btnCalculateTravelTime";
            btnCalculateTravelTime.Size = new Size(94, 29);
            btnCalculateTravelTime.TabIndex = 14;
            btnCalculateTravelTime.Text = "Calculate";
            btnCalculateTravelTime.UseVisualStyleBackColor = true;
            btnCalculateTravelTime.Click += btnCalculateTravelTime_Click;
            // 
            // lblTravelTimeResult
            // 
            lblTravelTimeResult.AutoSize = true;
            lblTravelTimeResult.Location = new Point(574, 167);
            lblTravelTimeResult.Name = "lblTravelTimeResult";
            lblTravelTimeResult.Size = new Size(0, 20);
            lblTravelTimeResult.TabIndex = 15;
            // 
            // BookingForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTravelTimeResult);
            Controls.Add(btnCalculateTravelTime);
            Controls.Add(cmbToBuilding);
            Controls.Add(lblToBuildingPrompt);
            Controls.Add(label1);
            Controls.Add(cmbFromBuilding);
            Controls.Add(lblFromBuildingPrompt);
            Controls.Add(lblBookingMessage);
            Controls.Add(btnConfirmBooking);
            Controls.Add(lstAvailableRooms);
            Controls.Add(btnSearchRooms);
            Controls.Add(cmbTimeSelection);
            Controls.Add(lblTimePrompt);
            Controls.Add(calBookingDate);
            Controls.Add(lblDatePrompt);
            Controls.Add(cmbBuildingSelection);
            Controls.Add(lblBuildingPrompt);
            Name = "BookingForm";
            Text = "Book a Room";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBuildingPrompt;
        private ComboBox cmbBuildingSelection;
        private Label lblDatePrompt;
        private MonthCalendar calBookingDate;
        private Label lblTimePrompt;
        private ComboBox cmbTimeSelection;
        private Button btnSearchRooms;
        private ListBox lstAvailableRooms;
        private Button btnConfirmBooking;
        private Label lblBookingMessage;
        private Label lblFromBuildingPrompt;
        private ComboBox cmbFromBuilding;
        private Label label1;
        private Label lblToBuildingPrompt;
        private ComboBox cmbToBuilding;
        private Button btnCalculateTravelTime;
        private Label lblTravelTimeResult;
    }
}