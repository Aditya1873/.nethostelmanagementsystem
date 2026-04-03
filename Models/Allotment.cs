namespace HostelManagementSystem.Models
{
    public class Allotment
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int RoomId { get; set; }
        public DateTime AllotmentDate { get; set; }
    }
}