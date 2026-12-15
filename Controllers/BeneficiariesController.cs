using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PensionGrantMvc.Data;
using PensionGrantMvc.Models;

namespace PensionGrantMvc.Controllers
{
    public class BeneficiariesController : BaseController
    {
        private readonly AppDbContext _context;

        public BeneficiariesController(AppDbContext context)
        {
            _context = context;
        }

        private void LoadLists()
        {
            ViewBag.PayPoints = new SelectList(_context.PayPoints.OrderBy(p => p.Name).ToList(), "Id", "Name");
            ViewBag.GrantTypes = new List<string> { "Old Age Pension", "Disability Grant", "Child Grant", "Orphan Grant", "Public Assistance" };
            ViewBag.Statuses = new List<string> { "Active", "Inactive" };
        }

        public IActionResult Index(string search)
        {
            var query = _context.Beneficiaries.Include(b => b.PayPoint).AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(b => b.FullName.Contains(search) || b.NationalId.Contains(search) || b.Village.Contains(search));
            }

            ViewBag.Search = search;
            List<Beneficiary> beneficiaries = query.OrderBy(b => b.FullName).ToList();
            return View(beneficiaries);
        }

        public IActionResult Details(int id)
        {
            Beneficiary beneficiary = _context.Beneficiaries
                .Include(b => b.PayPoint)
                .FirstOrDefault(b => b.Id == id);

            if (beneficiary == null)
            {
                return NotFound();
            }

            ViewBag.Payments = _context.Payments
                .Where(p => p.BeneficiaryId == id)
                .OrderByDescending(p => p.PaymentMonth)
                .ToList();

            return View(beneficiary);
        }

        public IActionResult Create()
        {
            LoadLists();
            return View(new Beneficiary());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Beneficiary beneficiary)
        {
            bool exists = _context.Beneficiaries.Any(b => b.NationalId == beneficiary.NationalId);
            if (exists)
            {
                ModelState.AddModelError("NationalId", "A beneficiary with this national ID already exists");
            }

            if (!ModelState.IsValid)
            {
                LoadLists();
                return View(beneficiary);
            }

            beneficiary.Status = "Active";
            _context.Beneficiaries.Add(beneficiary);
            _context.SaveChanges();

            TempData["Success"] = "Beneficiary registered successfully";
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            Beneficiary beneficiary = _context.Beneficiaries.Find(id);
            if (beneficiary == null)
            {
                return NotFound();
            }

            LoadLists();
            return View(beneficiary);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Beneficiary beneficiary)
        {
            bool exists = _context.Beneficiaries.Any(b => b.NationalId == beneficiary.NationalId && b.Id != beneficiary.Id);
            if (exists)
            {
                ModelState.AddModelError("NationalId", "Another beneficiary already has this national ID");
            }

            if (beneficiary.Status != "Active" && beneficiary.Status != "Inactive")
            {
                ModelState.AddModelError("Status", "Status must be Active or Inactive");
            }

            if (!ModelState.IsValid)
            {
                LoadLists();
                return View(beneficiary);
            }

            _context.Beneficiaries.Update(beneficiary);
            _context.SaveChanges();

            TempData["Success"] = "Beneficiary updated successfully";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangeStatus(int id)
        {
            Beneficiary beneficiary = _context.Beneficiaries.Find(id);
            if (beneficiary == null)
            {
                return NotFound();
            }

            if (beneficiary.Status == "Active")
            {
                beneficiary.Status = "Inactive";
            }
            else
            {
                beneficiary.Status = "Active";
            }

            _context.SaveChanges();

            TempData["Success"] = beneficiary.FullName + " is now " + beneficiary.Status;
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            Beneficiary beneficiary = _context.Beneficiaries
                .Include(b => b.PayPoint)
                .FirstOrDefault(b => b.Id == id);

            if (beneficiary == null)
            {
                return NotFound();
            }

            return View(beneficiary);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            Beneficiary beneficiary = _context.Beneficiaries.Find(id);
            if (beneficiary == null)
            {
                return NotFound();
            }

            bool hasPayments = _context.Payments.Any(p => p.BeneficiaryId == id);
            if (hasPayments)
            {
                TempData["Error"] = "This beneficiary cannot be deleted because they have payment records";
                return RedirectToAction("Index");
            }

            _context.Beneficiaries.Remove(beneficiary);
            _context.SaveChanges();

            TempData["Success"] = "Beneficiary deleted successfully";
            return RedirectToAction("Index");
        }
    }
}
