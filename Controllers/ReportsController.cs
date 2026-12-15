using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PensionGrantMvc.Data;
using PensionGrantMvc.Models;

namespace PensionGrantMvc.Controllers
{
    public class ReportsController : BaseController
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string month)
        {
            if (string.IsNullOrEmpty(month))
            {
                month = DateTime.Now.ToString("yyyy-MM");
            }

            List<Payment> payments = _context.Payments
                .Include(p => p.Beneficiary)
                .ThenInclude(b => b.PayPoint)
                .Where(p => p.PaymentMonth == month)
                .ToList();

            ReportViewModel report = new ReportViewModel();
            report.Month = month;
            report.TotalCount = payments.Count;
            report.PaidCount = payments.Count(p => p.Status == "Paid");
            report.PendingCount = payments.Count(p => p.Status == "Pending");
            report.DelayedCount = payments.Count(p => p.Status == "Delayed");
            report.AmountPaid = payments.Where(p => p.Status == "Paid").Sum(p => p.Amount);
            report.AmountToPay = payments.Where(p => p.Status != "Paid").Sum(p => p.Amount);
            report.UnpaidPayments = payments
                .Where(p => p.Status != "Paid")
                .OrderBy(p => p.Beneficiary.FullName)
                .ToList();

            return View(report);
        }
    }
}
