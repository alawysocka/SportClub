using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SportClub.Models.Identity;
using SportClub.Models.ViewModels;

namespace SportClub.Controllers
{
    [AllowAnonymous] 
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
            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values
                                                .SelectMany(v => v.Errors)
                                                .Select(e => e.ErrorMessage));
                throw new Exception($"BŁĄD WALIDACJI FORMULARZA: {errors}");
            }


            var newUser = new User { UserName = model.Email, Email = model.Email, EmailConfirmed = true };

            var result = await _userManager.CreateAsync(newUser, model.Password);

            if (result.Succeeded)
            {
                
                var roleResult = await _userManager.AddToRoleAsync(newUser, "Manager");

                if (!roleResult.Succeeded)
                {
                    var roleErrors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
                    
                    throw new Exception($"Użytkownik utworzony, ale BŁĄD ROLI: {roleErrors}");
                }

                await _signInManager.SignInAsync(newUser, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            
            var identityErrors = string.Join("; ", result.Errors.Select(e => e.Description));

            
            throw new Exception($"IDENTITY ODMÓWIŁO ZAŁOŻENIA KONTA: {identityErrors}");
        }
    }
}