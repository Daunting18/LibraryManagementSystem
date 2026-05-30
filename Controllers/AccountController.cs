using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<Member> _userManager;
        private readonly SignInManager<Member> _signInManager;

        public AccountController(UserManager<Member> userManager,  SignInManager<Member> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public async Task <IActionResult> Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task <IActionResult> Login(LoginViewModel login)
        {
            if (!ModelState.IsValid)
                return View(login);

            var check = await _userManager.FindByEmailAsync(login.Email);

            if (check == null)
            {
                ViewBag.Error = "AN ACCOUNT WITH SUCH EMAIL DOES NOT EXIST";
                return View(login);
            }

            var check_2 = await _userManager.FindByNameAsync(login.UserName);

            if (check_2 == null)
            {
                ModelState.AddModelError(string.Empty, "USER NAME DOES NOT EXIST");
                return View(login);
            }

            var check_login = await _signInManager.PasswordSignInAsync(check_2.UserName, login.Password, false, false);

            if (!check_login.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "PASSWORD IS INCORRECT");
                return View(login);
            }

            var get_role = await _userManager.GetRolesAsync(check);

            if (!get_role.Contains("Admin"))
                return RedirectToAction("Index", "Home");

            return RedirectToAction("Privacy", "Home");

        }

        [HttpGet]
        public async Task<IActionResult> Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task <IActionResult> Register(RegisterViewModel register)
        {
            if (!ModelState.IsValid)
            {
                return View(register);
            }

            DateTime now = DateTime.UtcNow;

            var newUser = new Member
            {
                UserName = register.UserName,
                Email = register.Email,
                FullName = register.FullName,
                PhoneNumber = register.PhoneNumber,
                MemberSince = now,
            };

            var add = await _userManager.CreateAsync(newUser, register.Password);

            if (!add.Succeeded)
            {
                foreach (var e in add.Errors)
                {
                    ModelState.AddModelError(string.Empty, e.Description);
                }
                return View(register);
            }

            await _userManager.AddToRoleAsync(newUser, "User");
            return RedirectToAction("Login", "Account");
        }
    }
}
