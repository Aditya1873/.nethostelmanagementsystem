using Microsoft.AspNetCore.Mvc;
using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using System.Linq;

namespace HostelManagementSystem.Controllers
{
    public class AllotmentController : Controller
    {
        private readonly AppDbContext _context;

        public AllotmentController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var allotments = _context.Allotments.ToList();
            return View(allotments);
        }

        public IActionResult Create()
        {
            ViewBag.Students = _context.Students.ToList();
            ViewBag.Rooms = _context.Rooms.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Allotment allotment)
        {
            _context.Allotments.Add(allotment);

            var room = _context.Rooms.FirstOrDefault(r => r.Id == allotment.RoomId);
            if (room != null)
            {
                room.OccupiedBeds += 1;
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var allotment = _context.Allotments.Find(id);
            return View(allotment);
        }
    }
}