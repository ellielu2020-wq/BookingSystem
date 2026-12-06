namespace UserBookingSystem {
    public class RoomInfo {
        public string Building { get; set; }
        public string RoomName { get; set; }

        public RoomInfo(string building, string roomName) {
            Building = building;
            RoomName = roomName;
        }

        public override string ToString() {
            return Building + " - " + RoomName;
        }
    }
}