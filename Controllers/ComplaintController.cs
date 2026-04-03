using Microsoft.AspNetCore.Mvc;
using HostelManagementSystem.Data;
using HostelManagementSystem.Models;
using System;
using System.Linq;

namespace HostelManagementSystem.Controllers
{
    public class ComplaintController : Controller
    {
        private readonly AppDbContext _context;

        public ComplaintController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var complaints = _context.Complaints.ToList();
            return View(complaints);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Complaint complaint)
        {
            complaint.Status = "Pending";
            complaint.ComplaintDate = DateTime.Now;

            _context.Complaints.Add(complaint);
            _context.SaveChanges();
            return RedirectToAction("MyComplaints");
        }

        public IActionResult MyComplaints(int id)
        {
            var complaints = _context.Complaints
                .Where(c => c.StudentId == id)
                .ToList();

            return View(complaints);
        }

        public IActionResult UpdateStatus(int id)
        {
            var complaint = _context.Complaints.Find(id);
            return View(complaint);
        }

        [HttpPost]
        public IActionResult UpdateStatus(Complaint complaint)
        {
            var complaintData = _context.Complaints.Find(complaint.Id);
            if (complaintData != null)
            {
                complaintData.Status = complaint.Status;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}