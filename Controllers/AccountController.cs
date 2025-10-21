using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using SportClub.Models.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SportClub.Data;

namespace SportClub.Controllers
{
    public class AccountController : Controller
    {
        private readonly SportClubContext _context;
        private SignInManager<User> _signInManager;
        private UserManager<User> _userManager;

        public AccountController(SignInManager<User> signInManager, UserManager<User> userManager, SportClubContext context)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _context = context;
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
                // Sprawdzamy czy profil trenera o tym e-mailu istnieje w bazie danych.
                var coach = await _context.Coaches.FirstOrDefaultAsync(c => c.Email == registermodel.Email);

                // Jeśli profil trenera nie istnieje, zablokuj rejestrację.
                if (coach == null)
                {
                    ModelState.AddModelError(string.Empty, "Rejestracja nie jest możliwa. Profil trenera o podanym adresie e-mail nie istnieje w systemie. Skontaktuj się z koordynatorem.");
                    return View(registermodel); // Wróć do widoku z błędem
                }

                // Jeśli profil istnieje, ale jest już połączony z innym kontem użytkownika, zablokuj.
                if (!string.IsNullOrEmpty(coach.UserId))
                {
                    ModelState.AddModelError(string.Empty, "Ten profil trenera jest już powiązany z istniejącym kontem użytkownika.");
                    return View(registermodel);
                }

                // Jeśli profil trenera istnieje, kontynuuj tworzenie konta użytkownika.
                User user = new User
                {
                    UserName = registermodel.Email,
                    Email = registermodel.Email
                };

                IdentityResult result = await _userManager.CreateAsync(user, registermodel.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Coach");

                    // Łączymy nowo utworzone konto z profilem trenera.
                    coach.UserId = user.Id;
                    _context.Update(coach);
                    await _context.SaveChangesAsync();

                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }

                foreach (var err in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, err.Description);
                }
            }

            return View(registermodel);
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

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }


        [Authorize(Roles = "Coach")]
        public string CheckLoginCoach()
        {
            return "Zostałeś zalogowany jako trener.";
        }

        [Authorize(Roles = "Manager")]
        public string CheckLoginManager()
        {
            return "Zostałeś zalogowany jako koordynator.";
        }

    }
}
