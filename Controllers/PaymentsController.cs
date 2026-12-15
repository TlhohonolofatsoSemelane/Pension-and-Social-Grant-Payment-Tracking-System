using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PensionGrantMvc.Data;
using PensionGrantMvc.Models;

namespace PensionGrantMvc.Controllers
{
    public class PaymentsController : BaseController
    {
        private readonly AppDbContext _context;

        public PaymentsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string month, string status)
        {
            if (string.IsNullOrEmpty(month))
            {
                month = DateTime.Now.ToString("yyyy-MM");
            }

            var query = _context.Payments
                .Include(p => p.Beneficiary)
                .ThenInclude(b => b.PayPoint)
                .Where(p => p.PaymentMonth == month);

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(p => p.Status == status);
            }

            ViewBag.Month = month;
            ViewBag.Status = status;

            List<Payment> payments = query.OrderBy(p => p.Beneficiary.FullName).ToList();
            return View(payments);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Generate(string month)
        {
            if (string.IsNullOrEmpty(month))
            {
                TempData["Error"] = "Please choose a month";
                return RedirectToAction("Index");
            }

            List<Beneficiary> activeBeneficiaries = _context.Beneficiaries
                .Where(b => b.Status == "Active")
                .ToList();

            int created = 0;
            int skipped = 0;

            foreach (Beneficiary beneficiary in activeBeneficiaries)
            {
                bool exists = _context.Payments.Any(p => p.BeneficiaryId == beneficiary.Id && p.PaymentMonth == month);

                if (exists)
                {
                    skipped++;
                }
                else
                {
                    Payment payment = new Payment();
                    payment.BeneficiaryId = beneficiary.Id;
                    payment.PaymentMonth = month;
                    payment.Amount = beneficiary.MonthlyAmount;
                    payment.Status = "Pending";
                    _context.Payments.Add(payment);
                    created++;
                }
            }

            _context.SaveChanges();

            TempData["Success"] = created + " payments created for " + month + ". " + skipped + " already existed.";
            return RedirectToAction("Index", new { month = month });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarkPaid(int id)
        {
            Payment payment = _context.Payments.Find(id);
            if (payment == null)
            {
                return NotFound();
            }

            payment.Status = "Paid";
            payment.PaidDate = DateTime.Today;
            payment.DelayReason = null;
            _context.SaveChanges();

            TempData["Success"] = "Payment marked as Paid";
            return RedirectToAction("Index", new { month = payment.PaymentMonth });
        }

        public IActionResult Delay(int id)
        {
            Payment payment = _context.Payments
                .Include(p => p.Beneficiary)
                .FirstOrDefault(p => p.Id == id);

            if (payment == null)
            {
                return NotFound();
            }

            return View(payment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delay(int id, string delayReason)
        {
            Payment payment = _context.Payments
                .Include(p => p.Beneficiary)
                .FirstOrDefault(p => p.Id == id);

            if (payment == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(delayReason))
            {
                ModelState.AddModelError("DelayReason", "Please write the reason for the delay");
                return View(payment);
            }

            payment.Status = "Delayed";
            payment.DelayReason = delayReason;
            payment.PaidDate = null;
            _context.SaveChanges();

            TempData["Success"] = "Payment marked as Delayed";
            return RedirectToAction("Index", new { month = payment.PaymentMonth });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MarkPending(int id)
        {
            Payment payment = _context.Payments.Find(id);
            if (payment == null)
            {
                return NotFound();
            }

            payment.Status = "Pending";
            payment.PaidDate = null;
            payment.DelayReason = null;
            _context.SaveChanges();

            TempData["Success"] = "Payment changed back to Pending";
            return RedirectToAction("Index", new { month = payment.PaymentMonth });
        }
    }
}
