using Microsoft.AspNetCore.Mvc;
using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using System.Linq;

namespace HostelManagementSystem.Controllers
{
    public class WardenController : Controller
    {
        private readonly AppDbContext _context;

        public WardenController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Warden warden)
        {
            _context.Wardens.Add(warden);
            _context.SaveChanges();
            return RedirectToAction("Login");
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Warden warden)
        {
            var wardenData = _context.Wardens
                .FirstOrDefault(w => w.Email == warden.Email && w.Password == warden.Password);

            if (wardenData != null)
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

        public IActionResult StudentList()
        {
            var students = _context.Students.ToList();
            return View(students);
        }

        public IActionResult RoomList()
        {
            var rooms = _context.Rooms.ToList();
            return View(rooms);
        }

        public IActionResult ComplaintList()
        {
            var complaints = _context.Complaints.ToList();
            return View(complaints);
        }
    }
}