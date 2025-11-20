using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportClub.Data;
using SportClub.Models;
using SportClub.Models.Identity;
using SportClub.Models.ViewModels;

namespace SportClub.Controllers
{
    // Zabezpieczenie rolą i wstrzyknięcie zależności
    [Authorize(Roles = "Coach")]
    public class CoachFeesController : Controller
    {
        private readonly SportClubContext _context;
        private readonly UserManager<User> _userManager;

        public CoachFeesController(SportClubContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Metoda pomocnicza: Pobiera ID trenera
        private async Task<int?> GetCurrentCoachIdAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return null;
            var coach = await _context.Coaches.FirstOrDefaultAsync(c => c.UserId == user.Id);
            return coach?.ID;
        }

        // Metoda pomocnicza: Ustalanie domyślnego zakresu dat
        private (DateTime StartDate, DateTime EndDate) GetDefaultDateRange(DateTime? start, DateTime? end)
        {
            DateTime today = DateTime.Today;

            DateTime defaultStart = today.AddMonths(-4);
            DateTime calculatedStart = start.HasValue
                ? new DateTime(start.Value.Year, start.Value.Month, 1)
                : new DateTime(defaultStart.Year, defaultStart.Month, 1);

            DateTime calculatedEnd = end.HasValue
                ? new DateTime(end.Value.Year, end.Value.Month, 1)
                : new DateTime(today.Year, today.Month, 1);

            return (calculatedStart, calculatedEnd);
        }

        // GET: CoachFees/FeesOverview (Przeniesiona akcja)
        public async Task<IActionResult> FeesOverview(DateTime? startDate, DateTime? endDate)
        {
            var coachId = await GetCurrentCoachIdAsync();
            if (coachId == null) return Unauthorized("Nie można zidentyfikować profilu trenera.");

            var (start, end) = GetDefaultDateRange(startDate, endDate);

            var athletes = await _context.Athletes
                .Where(a => a.TrainingGroup.CoachID == coachId.Value && a.IsActive)
                .OrderBy(a => a.LastName)
                .AsNoTracking().ToListAsync();

            var athleteIds = athletes.Select(a => a.ID).ToList();

            var fees = await _context.Fees
                .Where(f => athleteIds.Contains(f.AthleteID) && f.Month >= start && f.Month <= end)
                .ToListAsync();

            List<DateTime> dateRange = new List<DateTime>();
            DateTime currentMonth = start;
            while (currentMonth <= end)
            {
                dateRange.Add(currentMonth);
                currentMonth = currentMonth.AddMonths(1);
            }

            var athleteData = new List<AthleteFeeRowViewModel>();
            foreach (var athlete in athletes)
            {
                var row = new AthleteFeeRowViewModel
                {
                    AthleteFullName = athlete.FullName,
                    FeeStatuses = new Dictionary<DateTime, bool>()
                };

                foreach (var month in dateRange)
                {
                    var fee = fees.FirstOrDefault(f => f.AthleteID == athlete.ID && f.Month.Year == month.Year && f.Month.Month == month.Month);
                    row.FeeStatuses[month] = fee?.Status ?? false;
                }
                athleteData.Add(row);
            }

            var viewModel = new CoachFeesViewModel
            {
                StartDate = start,
                EndDate = end,
                DateRange = dateRange,
                AthleteData = athleteData
            };

            return View(viewModel);
        }
    }
}