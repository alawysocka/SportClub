using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportClub.Data;
using SportClub.Models.Identity;

namespace SportClub.Controllers
{
    [Authorize(Roles = "Coach")]
    public class CoachAthletesController : Controller
    {
        private readonly SportClubContext _context;
        private readonly UserManager<User> _userManager;

        public CoachAthletesController(SportClubContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Pomocnicza metoda do pobierania ID trenera
        private async Task<int?> GetCurrentCoachIdAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return null;
            var coach = await _context.Coaches.FirstOrDefaultAsync(c => c.UserId == user.Id);
            return coach?.ID;
        }

        // GET: CoachAthletes
        public async Task<IActionResult> Index()
        {
            var coachId = await GetCurrentCoachIdAsync();
            if (coachId == null) return Unauthorized("Nie można zidentyfikować profilu trenera.");

            var athletes = await _context.Athletes
                .Include(a => a.TrainingGroup)
                .Where(a => a.TrainingGroup.CoachID == coachId.Value)
                .OrderBy(a => a.LastName)
                .ThenBy(a => a.FirstName)
                .AsNoTracking()
                .ToListAsync();

            return View(athletes);
        }

        // GET: CoachAthletes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var coachId = await GetCurrentCoachIdAsync();
            if (coachId == null) return Unauthorized();

            var athlete = await _context.Athletes
                .Include(a => a.TrainingGroup)
                    .ThenInclude(g => g.Coach)
                .Include(a => a.Fees)            
                .Include(a => a.MedicalConsents) 
                .FirstOrDefaultAsync(m => m.ID == id);

            if (athlete == null) return NotFound();

            if (athlete.TrainingGroup.CoachID != coachId.Value)
            {
                return Unauthorized("Brak uprawnień do wyświetlenia danych tego zawodnika.");
            }

            return View(athlete);
        }
    }
}