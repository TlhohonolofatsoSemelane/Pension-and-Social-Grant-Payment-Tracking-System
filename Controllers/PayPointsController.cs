using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PensionGrantMvc.Data;
using PensionGrantMvc.Models;

namespace PensionGrantMvc.Controllers
{
    public class PayPointsController : BaseController
    {
        private readonly AppDbContext _context;

        public PayPointsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<PayPoint> payPoints = _context.PayPoints
                .Include(p => p.Beneficiaries)
                .OrderBy(p => p.Name)
                .ToList();

            return View(payPoints);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PayPoint payPoint)
        {
            bool exists = _context.PayPoints.Any(p => p.Name == payPoint.Name && p.District == payPoint.District);
            if (exists)
            {
                ModelState.AddModelError("Name", "This pay point already exists in this district");
            }

            if (!ModelState.IsValid)
            {
                return View(payPoint);
            }

            _context.PayPoints.Add(payPoint);
            _context.SaveChanges();

            TempData["Success"] = "Pay point added successfully";
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            PayPoint payPoint = _context.PayPoints.Find(id);
            if (payPoint == null)
            {
                return NotFound();
            }

            return View(payPoint);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(PayPoint payPoint)
        {
            bool exists = _context.PayPoints.Any(p => p.Name == payPoint.Name && p.District == payPoint.District && p.Id != payPoint.Id);
            if (exists)
            {
                ModelState.AddModelError("Name", "This pay point already exists in this district");
            }

            if (!ModelState.IsValid)
            {
                return View(payPoint);
            }

            _context.PayPoints.Update(payPoint);
            _context.SaveChanges();

            TempData["Success"] = "Pay point updated successfully";
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            PayPoint payPoint = _context.PayPoints.Find(id);
            if (payPoint == null)
            {
                return NotFound();
            }

            return View(payPoint);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            PayPoint payPoint = _context.PayPoints.Find(id);
            if (payPoint == null)
            {
                return NotFound();
            }

            bool hasBeneficiaries = _context.Beneficiaries.Any(b => b.PayPointId == id);
            if (hasBeneficiaries)
            {
                TempData["Error"] = "This pay point cannot be deleted because beneficiaries are assigned to it";
                return RedirectToAction("Index");
            }

            _context.PayPoints.Remove(payPoint);
            _context.SaveChanges();

            TempData["Success"] = "Pay point deleted successfully";
            return RedirectToAction("Index");
        }
    }
}
