using System;

namespace UserBookingSystem {
    public class UserInfo : IImportable<UserInfo>, IExportable {
        private static int Count = 0;

        private string ID;
        private string firstname;
        private string lastname;
        private string email;
        private string address;
        private string city;

        public UserInfo() {
            this.ID = "U" + Count++;
            this.firstname = "";
            this.lastname = "";
            this.email = "";
            this.address = "";
            this.city = "";
        }

        public UserInfo(string PotFirstName, string PotLastName, string PotEmail, string PotAddress, string PotCity) {
            this.ID = "U" + Count++;
            SetFirstName(PotFirstName);
            SetLastName(PotLastName);
            SetEmail(PotEmail);
            SetAddress(PotAddress);
            SetCity(PotCity);
        }

        public string GetID() {
            return this.ID;
        }

        public string GetFirstName() {
            return this.firstname;
        }

        public string GetLastName() {
            return this.lastname;
        }

        public string GetEmail() {
            return this.email;
        }

        public string GetAddress() {
            return this.address;
        }

        public string GetCity() {
            return this.city;
        }

        public void SetFirstName(string PotentialFirstName) {
            if (string.IsNullOrWhiteSpace(PotentialFirstName)) {
                throw new ArgumentException("First name is required.");
            }

            this.firstname = PotentialFirstName.Trim();
        }

        public void SetLastName(string PotentialLastName) {
            if (string.IsNullOrWhiteSpace(PotentialLastName)) {
                throw new ArgumentException("Last name is required.");
            }

            this.lastname = PotentialLastName.Trim();
        }

        public void SetEmail(string PotentialEmail) {
            if (string.IsNullOrWhiteSpace(PotentialEmail)) {
                throw new ArgumentException("Email is required.");
            } else if (PotentialEmail.Contains("@") == false) {
                throw new ArgumentException("Email must contain @.");
            }

            this.email = PotentialEmail.Trim().ToLower();
        }

        public void SetAddress(string PotentialAddress) {
            if (string.IsNullOrWhiteSpace(PotentialAddress)) {
                throw new ArgumentException("Address is required.");
            }

            this.address = PotentialAddress.Trim();
        }

        public void SetCity(string PotentialCity) {
            if (string.IsNullOrWhiteSpace(PotentialCity)) {
                throw new ArgumentException("City is required.");
            }

            this.city = PotentialCity.Trim();
        }

        public UserInfo ImportFromCSV(string CSV) {
            string[] Chunks;

            if (string.IsNullOrWhiteSpace(CSV)) {
                throw new ArgumentException("Invalid CSV content.");
            } else if ((Chunks = CSV.Split(',')).Length != 5) {
                throw new ArgumentException("CSV must have 5 chunks: FirstName,LastName,Email,Address,City.");
            }

            return new UserInfo(
                Chunks[0],
                Chunks[1],
                Chunks[2],
                Chunks[3],
                Chunks[4]
            );
        }

        public UserInfo ImportFromXML(string XML) {
            throw new NotImplementedException();
        }

        public UserInfo ImportFromCoustom(string Coustom) {
            throw new NotImplementedException();
        }

        public UserInfo ImportFromJSON(string JSON) {
            throw new NotImplementedException();
        }

        public override string ToString() {
            return this.firstname + " " + this.lastname + " (" + this.email + ")";
        }

        public string ToCustom() {
            string Output = "";

            Output += "ID: " + this.ID + Environment.NewLine;
            Output += "Firstname: " + this.firstname + Environment.NewLine;
            Output += "Lastname: " + this.lastname + Environment.NewLine;
            Output += "Email: " + this.email + Environment.NewLine;
            Output += "Address: " + this.address + Environment.NewLine;
            Output += "City: " + this.city + Environment.NewLine;

            return Output;
        }

        public string ToCSV() {
            return this.firstname + "," +
                   this.lastname + "," +
                   this.email + "," +
                   this.address + "," +
                   this.city;
        }

        public string ToXML() {
            string Output = "";

            Output += "<UserInfo>" + Environment.NewLine;
            Output += "<firstname>" + this.firstname + "</firstname>" + Environment.NewLine;
            Output += "<lastname>" + this.lastname + "</lastname>" + Environment.NewLine;
            Output += "<email>" + this.email + "</email>" + Environment.NewLine;
            Output += "<address>" + this.address + "</address>" + Environment.NewLine;
            Output += "<city>" + this.city + "</city>" + Environment.NewLine;
            Output += "</UserInfo>";

            return Output;
        }

        public string ToJSON() {
            return "{\"firstname\":\"" + this.firstname +
                   "\",\"lastname\":\"" + this.lastname +
                   "\",\"email\":\"" + this.email +
                   "\",\"address\":\"" + this.address +
                   "\",\"city\":\"" + this.city + "\"}";
        }
    }
}