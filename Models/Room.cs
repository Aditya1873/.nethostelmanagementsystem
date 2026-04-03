namespace HostelManagementSystem.Models
{
    public class Room
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; }
        public string Block { get; set; }
        public int Capacity { get; set; }
        public int OccupiedBeds { get; set; }
    }
}