using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using SportClub.Models.Identity;
using Microsoft.AspNetCore.Authorization;

namespace SportClub.Controllers
{
    public class AccountController : Controller
    {

        private SignInManager<AppUser> _signInManager;
        private UserManager<AppUser> _userManager;

        public AccountController(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registermodel)
        {
            if (ModelState.IsValid)
            {
                AppUser user = new Models.Identity.AppUser
                {
                    UserName = registermodel.Email,
                    Email = registermodel.Email
                };

                IdentityResult result = await _userManager.CreateAsync(user, registermodel.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Coach");
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }

                foreach (var err in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, err.Description);
                }
            }

            return View(); 
        }




        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginmodel)
        {
            if (ModelState.IsValid)
            {
                // Próba zalogowania użytkownika
                var result = await _signInManager.PasswordSignInAsync(
                    loginmodel.Email,
                    loginmodel.Password,
                    isPersistent: false, // false = nie zapamiętuj na dłużej
                    lockoutOnFailure: false // false = nie blokuj po błędnych próbach
                );

                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError(string.Empty, "Nieprawidłowy login lub hasło.");
            }

            return View();
        }

        [Authorize(Roles = "Coach")]
        public string CheckLoginCoach()
        {
            return "Zostałeś zalogowany jako trener.";
        }

        [Authorize(Roles = "Manager")]
        public string CheckLoginManager()
        {
            return "Zostałeś zalogowany jako m=koordynator.";
        }

    }
}
