using Microsoft.AspNetCore.Mvc;
using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using System.Linq;

namespace HostelManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Admin admin)
        {
            _context.Admins.Add(admin);
            _context.SaveChanges();
            return RedirectToAction("Login");
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Admin admin)
        {
            var adminData = _context.Admins
                .FirstOrDefault(a => a.Email == admin.Email && a.Password == admin.Password);

            if (adminData != null)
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

        public IActionResult AddRoom()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddRoom(Room room)
        {
            _context.Rooms.Add(room);
            _context.SaveChanges();
            return RedirectToAction("Dashboard");
        }

        public IActionResult AllotRoom()
        {
            ViewBag.Students = _context.Students.ToList();
            ViewBag.Rooms = _context.Rooms.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult AllotRoom(Allotment allotment)
        {
            _context.Allotments.Add(allotment);

            var room = _context.Rooms.FirstOrDefault(r => r.Id == allotment.RoomId);
            if (room != null)
            {
                room.OccupiedBeds += 1;
            }

            _context.SaveChanges();
            return RedirectToAction("Dashboard");
        }
    }
}