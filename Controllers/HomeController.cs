using Microsoft.AspNetCore.Mvc;
using PensionGrantMvc.Data;

namespace PensionGrantMvc.Controllers
{
    public class HomeController : BaseController
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            string month = DateTime.Now.ToString("yyyy-MM");

            ViewBag.Month = month;
            ViewBag.PayPointCount = _context.PayPoints.Count();
            ViewBag.BeneficiaryCount = _context.Beneficiaries.Count();
            ViewBag.ActiveCount = _context.Beneficiaries.Count(b => b.Status == "Active");
            ViewBag.PaidCount = _context.Payments.Count(p => p.PaymentMonth == month && p.Status == "Paid");
            ViewBag.PendingCount = _context.Payments.Count(p => p.PaymentMonth == month && p.Status == "Pending");
            ViewBag.DelayedCount = _context.Payments.Count(p => p.PaymentMonth == month && p.Status == "Delayed");

            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
