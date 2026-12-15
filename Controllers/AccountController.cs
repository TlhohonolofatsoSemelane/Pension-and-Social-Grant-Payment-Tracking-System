using Microsoft.AspNetCore.Mvc;
using PensionGrantMvc.Data;
using PensionGrantMvc.Helpers;
using PensionGrantMvc.Models;

namespace PensionGrantMvc.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("Username") != null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string hash = PasswordHelper.Hash(model.Password);
            User user = _context.Users.FirstOrDefault(u => u.Username == model.Username && u.PasswordHash == hash);

            if (user == null)
            {
                ModelState.AddModelError("", "Wrong username or password");
                return View(model);
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("Username", user.Username);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult ChangePassword()
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction("Login");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            User user = _context.Users.Find(userId.Value);

            if (user.PasswordHash != PasswordHelper.Hash(model.CurrentPassword))
            {
                ModelState.AddModelError("CurrentPassword", "Current password is wrong");
                return View(model);
            }

            user.PasswordHash = PasswordHelper.Hash(model.NewPassword);
            _context.SaveChanges();

            TempData["Success"] = "Password changed successfully";
            return RedirectToAction("Index", "Home");
        }
    }
}
