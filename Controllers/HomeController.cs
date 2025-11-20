using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportClub.Data;
using SportClub.Models.Identity;

namespace SportClub.Controllers
{
    public class HomeController : Controller
    {
        private readonly SportClubContext _context;
        private readonly UserManager<User> _userManager;

        public HomeController(SportClubContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private async Task<int?> GetCurrentCoachIdAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return null;
            var coach = await _context.Coaches.FirstOrDefaultAsync(c => c.UserId == user.Id);
            return coach?.ID;
        }

        // GET: Home/Index
        public async Task<IActionResult> Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Coach"))
                {
                    await LoadCoachDashboardData();
                }

                if (User.IsInRole("Manager"))
                {
                    await LoadManagerDashboardData();
                }
            }
            return View();
        }

        // PRYWATNE METODY OBLICZAJ¥CE STATYSTYKI TRENERA

        private async Task LoadCoachDashboardData()
        {
            var coachId = await GetCurrentCoachIdAsync();
            if (coachId == null) return;

            // Ustalanie bie¿¹cego miesi¹ca (1. dzieñ)
            DateTime currentMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            // Liczba zawodników w grupie 
            int groupSize = await _context.Athletes
                .CountAsync(a => a.TrainingGroup.CoachID == coachId && a.IsActive);

            // Treningi w ostatnim miesi¹cu
            DateTime lastMonth = DateTime.Today.AddDays(-30);
            int practiceCount = await _context.Practices
                .CountAsync(p => p.CoachID == coachId && p.PracticeDate >= lastMonth);

            // Iloœæ niezap³aconych sk³adek w bie¿¹cym miesi¹cu
            var activeAthleteIds = await _context.Athletes
                .Where(a => a.TrainingGroup.CoachID == coachId && a.IsActive)
                .Select(a => a.ID)
                .ToListAsync();

            int unpaidFeesCount = await _context.Fees
                .CountAsync(f => activeAthleteIds.Contains(f.AthleteID) &&
                                f.Status == false &&
                                f.Month == currentMonth);

            ViewBag.GroupSize = groupSize;
            ViewBag.CoachPracticesLastMonth = practiceCount;
            ViewBag.UnpaidFeesCount = unpaidFeesCount; 
                                                       
        }

        // PRYWATNE METODY OBLICZAJ¥CE STATYSTYKI KOORDYNATORA

        private async Task LoadManagerDashboardData()
        {
            //  Zgodnoœæ Finansowa (Sk³adki)
            DateTime currentMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            // Liczba wszystkich aktywnych zawodników
            int totalActiveAthletes = await _context.Athletes.CountAsync(); 

            // Liczba zawodników z zaleg³oœciami w bie¿¹cym miesi¹cu (op³ata wygenerowana i status = false)
            int unpaidCount = await _context.Fees
                .CountAsync(f => f.Status == false && f.Month == currentMonth);


            // Badania Wygasaj¹ce (w ci¹gu 30 dni)
            DateTime soonToExpire = DateTime.Today.AddDays(30);
            int expiringConsents = await _context.MedicalConsents
                // Sprawdzamy, czy data wa¿noœci jest w zakresie od dziœ do +30 dni
                .CountAsync(m => m.ValidityDate >= DateTime.Today && m.ValidityDate <= soonToExpire);

            // £¹czna Liczba Treningów (w ostatnich 90 dniach)
            DateTime last90Days = DateTime.Today.AddDays(-90);
            int totalPractices = await _context.Practices
                .CountAsync(p => p.PracticeDate >= last90Days);


            ViewBag.OwedAthletes = unpaidCount;
            ViewBag.TotalAthletes = totalActiveAthletes;
            ViewBag.ExpiringConsents = expiringConsents;
            ViewBag.TotalPractices = totalPractices;
        }
    }
}