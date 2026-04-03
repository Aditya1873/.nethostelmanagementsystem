namespace HostelManagementSystem.Models
{
    public class Complaint
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public DateTime ComplaintDate { get; set; }
    }
}