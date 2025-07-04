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
                User user = new Models.Identity.User
                {
                    UserName = registermodel.Email,
                    Email = registermodel.Email
                };

                IdentityResult result = await _userManager.CreateAsync(user, registermodel.Password);



                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Coach");

                    // Przypisanie użytkownika do istniejącego trenera
                    var coach = await _context.Coaches.FirstOrDefaultAsync(c => c.Email == registermodel.Email);
                    if (coach != null)
                    {
                        coach.UserId = user.Id;
                        _context.Coaches.Update(coach);
                        await _context.SaveChangesAsync();
                    }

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
                    // Pobierz zalogowanego użytkownika
                    var user = await _userManager.FindByEmailAsync(loginmodel.Email);

                    // Znajdź trenera powiązanego z tym e-mailem
                    var coach = await _context.Coaches
                        .FirstOrDefaultAsync(c => c.Email == loginmodel.Email);

                    if (coach != null)
                    {
                        // Przekazanie imienia i nazwiska trenera do widoku przez TempData
                        TempData["LoginMessage"] = $"Zostałeś zalogowany jako trener: {coach.FirstName} {coach.LastName}";
                    }
                    else
                    {
                        TempData["LoginMessage"] = $"Zostałeś zalogowany jako użytkownik: {user.Email}";
                    }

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
            return "Zostałeś zalogowany jako koordynator.";
        }

    }
}
