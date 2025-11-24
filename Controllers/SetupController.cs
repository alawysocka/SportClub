using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SportClub.Models.Identity;
using SportClub.Models.ViewModels;

namespace SportClub.Controllers
{
    [AllowAnonymous] // Ta akcja musi być dostępna dla niezalogowanych!
    public class SetupController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public SetupController(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // GET: /Setup/Index
        public async Task<IActionResult> Index()
        {
            // Zabezpieczenie: Jeśli Koordynator już istnieje, system jest zainicjalizowany
            var managers = await _userManager.GetUsersInRoleAsync("Manager");
            if (managers.Any())
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: /Setup/Index
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SetupViewModel model)
        {
            // 1. Sprawdź, czy walidacja wstępna (wymagane pola, format email) przeszła
            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values
                                                .SelectMany(v => v.Errors)
                                                .Select(e => e.ErrorMessage));
                // PUŁAPKA 1: Jeśli formularz jest źle wypełniony, wyrzuć błąd na ekran
                throw new Exception($"BŁĄD WALIDACJI FORMULARZA: {errors}");
            }

            // 2. Sprawdź, czy rola "Manager" w ogóle istnieje w bazie
            // (Może DbInitializer jej nie utworzył?)
            // UWAGA: Musisz wstrzyknąć RoleManager w konstruktorze, żeby to zadziałało.
            // Jeśli nie chcesz teraz zmieniać konstruktora, zakomentuj ten blok if.
            /*
            if (!await _roleManager.RoleExistsAsync("Manager"))
            {
                throw new Exception("BŁĄD KRYTYCZNY: Rola 'Manager' nie istnieje w bazie danych!");
            }
            */

            var newUser = new User { UserName = model.Email, Email = model.Email, EmailConfirmed = true };

            // 3. Próba utworzenia użytkownika
            var result = await _userManager.CreateAsync(newUser, model.Password);

            if (result.Succeeded)
            {
                // 4. Próba przypisania roli
                var roleResult = await _userManager.AddToRoleAsync(newUser, "Manager");

                if (!roleResult.Succeeded)
                {
                    var roleErrors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
                    // PUŁAPKA 2: Użytkownik powstał, ale rola nie weszła
                    throw new Exception($"Użytkownik utworzony, ale BŁĄD ROLI: {roleErrors}");
                }

                await _signInManager.SignInAsync(newUser, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            // 5. Jeśli dotarliśmy tutaj, to CreateAsync się nie udał
            var identityErrors = string.Join("; ", result.Errors.Select(e => e.Description));

            // PUŁAPKA 3: Pokaż, dlaczego Identity odrzuciło tworzenie konta
            throw new Exception($"IDENTITY ODMÓWIŁO ZAŁOŻENIA KONTA: {identityErrors}");
        }
    }
}