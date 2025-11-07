using BookStore.Domain.Core.Contract.Service;
using BookStore.Domain.Core.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginDto dto, string role)
        {
            var valid = _userService.ValidateUser(dto);
            if (valid == null)
            {
                ViewBag.Error = "نام کاربری یا رمز عبور اشتباه است.";
                return View();
            }

            if (!string.Equals(valid.Role, role, StringComparison.OrdinalIgnoreCase))
            {
                ViewBag.Error = "شما مجاز به ورود با این نقش نیستید.";
                return View();
            }

            HttpContext.Session.SetInt32("UserId", valid.Id);
            HttpContext.Session.SetString("Username", valid.Username);
            HttpContext.Session.SetString("Role", valid.Role);

            if (valid.Role == "Admin")
                return RedirectToAction("Index", "Admin");
            else
                return RedirectToAction("Index", "Home");
        }


        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}