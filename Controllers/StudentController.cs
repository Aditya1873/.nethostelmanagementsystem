using Microsoft.AspNetCore.Mvc;
using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using System.Linq;

namespace HostelManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
            return RedirectToAction("Login");
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Student student)
        {
            var studentData = _context.Students
                .FirstOrDefault(s => s.Email == student.Email && s.Password == student.Password);

            if (studentData != null)
            {
                return RedirectToAction("Dashboard");
            }

            ViewBag.Message = "Invalid Email or Password";
            return View();
        }

        public IActionResult Dashboard()
        {
            return View();
        }

        public IActionResult RoomDetails(int id)
        {
            var allotment = _context.Allotments.FirstOrDefault(a => a.StudentId == id);
            if (allotment == null)
            {
                return View(null);
            }

            var room = _context.Rooms.FirstOrDefault(r => r.Id == allotment.RoomId);
            return View(room);
        }

        public IActionResult SubmitComplaint()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SubmitComplaint(Complaint complaint)
        {
            complaint.Status = "Pending";
            complaint.ComplaintDate = DateTime.Now;

            _context.Complaints.Add(complaint);
            _context.SaveChanges();

            return RedirectToAction("MyComplaints", new { id = complaint.StudentId });
        }

        public IActionResult MyComplaints(int id)
        {
            var complaints = _context.Complaints
                .Where(c => c.StudentId == id)
                .ToList();

            return View(complaints);
        }
    }
}