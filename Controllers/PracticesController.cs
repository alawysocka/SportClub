using System.Linq;
using System.Security.Claims;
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
    [Authorize(Roles = "Coach")]
    public class PracticesController : Controller
    {
        private readonly SportClubContext _context;
        private readonly UserManager<User> _userManager;

        public PracticesController(SportClubContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private async Task<int?> GetCurrentCoachIdAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return null;
            }
            var coach = await _context.Coaches.FirstOrDefaultAsync(c => c.UserId == user.Id);

            return coach?.ID;
        }

        // GET: Practices
        public async Task<IActionResult> Index(string titleFilter, string dateFilter)
        {
            var coachId = await GetCurrentCoachIdAsync();
            if (coachId == null)
            {
                return Unauthorized("Nie można zidentyfikować profilu trenera.");
            }

            ViewData["CurrentTitleFilter"] = titleFilter;
            ViewData["CurrentDateFilter"] = dateFilter;

            var practices = from p in _context.Practices
                            select p;

            practices = practices.Where(p => p.CoachID == coachId.Value);

            if (!String.IsNullOrEmpty(titleFilter))
            {
                practices = practices.Where(p => p.Title.Contains(titleFilter));
            }

            if (DateTime.TryParse(dateFilter, out var selectedMonth))
            {
                practices = practices.Where(p => p.PracticeDate.Year == selectedMonth.Year &&
                                                 p.PracticeDate.Month == selectedMonth.Month);
            }

            var model = await practices.OrderByDescending(p => p.PracticeDate)
                                     .AsNoTracking()
                                     .ToListAsync();

            return View(model);
        }

        // GET: Practice/Create
        public IActionResult Create()
        {
            var newPractice = new Practice
            {
                PracticeDate = DateTime.Today
            };
            return View(newPractice);
        }

        // POST: Practice/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,PracticeDate")] Practice practice)
        {
            var coachId = await GetCurrentCoachIdAsync();
            if (coachId == null)
            {
                return Unauthorized();
            }

            practice.CoachID = coachId.Value;

            if (ModelState.IsValid)
            {
                _context.Add(practice);
                await _context.SaveChangesAsync(); 

                var athletesInGroup = await _context.Athletes
                    .Where(a => a.TrainingGroup.CoachID == coachId.Value)
                    .ToListAsync();

                foreach (var athlete in athletesInGroup)
                {
                    var presence = new Presence
                    {
                        PracticeID = practice.ID, 
                        AthleteID = athlete.ID,
                        Present = false 
                    };
                    _context.Presences.Add(presence);
                }

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Edit), new { id = practice.ID });
            }

            return View(practice);
        }

        // GET: Practices/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var coachId = await GetCurrentCoachIdAsync();
            if (coachId == null) return Unauthorized();

            var practice = await _context.Practices
                .Include(p => p.Presences)
                    .ThenInclude(pr => pr.Athlete)
                .Where(p => p.ID == id && p.CoachID == coachId.Value)
                .FirstOrDefaultAsync();

            if (practice == null)
            {
                return NotFound("Nie znaleziono treningu lub nie masz do niego uprawnień.");
            }

            var attendeesList = practice.Presences.Select(p => new AthletePresenceViewModel
            {
                PresenceID = p.ID,
                AthleteID = p.AthleteID,
                AthleteFullName = p.Athlete.FullName,
                IsPresent = p.Present
            }).OrderBy(a => a.AthleteFullName).ToList();

            var attendeeIds = attendeesList.Select(a => a.AthleteID).ToHashSet();

            var allGroups = await _context.TrainingGroups
                .Include(g => g.Athletes)
                .OrderBy(g => g.Name)
                .ToListAsync();

            var availableGroupsList = new List<AddableGroupViewModel>();
            foreach (var group in allGroups)
            {
                var groupToAdd = new AddableGroupViewModel
                {
                    GroupID = group.ID,
                    GroupName = group.Name,
                    AthletesInGroup = group.Athletes
                        .Where(a => !attendeeIds.Contains(a.ID))
                        .Select(a => new AddableAthleteViewModel
                        {
                            AthleteID = a.ID,
                            FullName = a.FullName,
                            AddToPractice = false
                        })
                        .OrderBy(a => a.FullName)
                        .ToList()
                };

                if (groupToAdd.AthletesInGroup.Any())
                {
                    availableGroupsList.Add(groupToAdd);
                }
            }

            var viewModel = new PracticeEditViewModel
            {
                PracticeID = practice.ID,
                Title = practice.Title,
                PracticeDate = practice.PracticeDate,
                Attendees = attendeesList,
                AvailableGroups = availableGroupsList
            };

            return View(viewModel);
        }


        // POST: Practices/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PracticeEditViewModel model)
        {
            if (id != model.PracticeID) return NotFound();

            var coachId = await GetCurrentCoachIdAsync();
            if (coachId == null) return Unauthorized();

            if (ModelState.IsValid)
            {
                try
                {
                    var practiceToUpdate = await _context.Practices
                        .FirstOrDefaultAsync(p => p.ID == model.PracticeID && p.CoachID == coachId.Value);

                    if (practiceToUpdate == null) return Unauthorized();

                    practiceToUpdate.Title = model.Title;
                    practiceToUpdate.PracticeDate = model.PracticeDate;

                    if (model.Attendees != null)
                    {
                        var presenceIds = model.Attendees.Select(a => a.PresenceID).ToList();
                        var presencesToUpdate = await _context.Presences
                            .Where(p => presenceIds.Contains(p.ID))
                            .ToListAsync();
                        var presencesDict = presencesToUpdate.ToDictionary(p => p.ID);

                        foreach (var attendee in model.Attendees)
                        {
                            if (presencesDict.TryGetValue(attendee.PresenceID, out var dbPresence))
                            {
                                dbPresence.Present = attendee.IsPresent;
                            }
                        }
                    }

                    if (model.AvailableGroups != null)
                    {
                        foreach (var group in model.AvailableGroups)
                        {
                            foreach (var athleteToAdd in group.AthletesInGroup)
                            {
                                if (athleteToAdd.AddToPractice)
                                {
                                    
                                    bool alreadyExists = await _context.Presences
                                        .AnyAsync(p => p.PracticeID == model.PracticeID && p.AthleteID == athleteToAdd.AthleteID);

                                    if (!alreadyExists)
                                    {
                                        var newPresence = new Presence
                                        {
                                            PracticeID = model.PracticeID,
                                            AthleteID = athleteToAdd.AthleteID,
                                            Present = true 
                                        };
                                        _context.Presences.Add(newPresence);
                                    }
                                }
                            }
                        }
                    }

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Practices.Any(e => e.ID == model.PracticeID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return RedirectToAction(nameof(Index));
            }


            return View(model);
        }

        // GET: Practice/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var coachId = await GetCurrentCoachIdAsync();
            if (coachId == null)
            {
                return Unauthorized();
            }

            var practice = await _context.Practices
                .FirstOrDefaultAsync(p => p.ID == id && p.CoachID == coachId.Value);

            if (practice == null)
            {
                return NotFound("Nie znaleziono treningu lub nie masz do niego uprawnień.");
            }

            return View(practice);
        }

        // POST: Practices/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var coachId = await GetCurrentCoachIdAsync();
            if (coachId == null)
            {
                return Unauthorized();
            }

            var practice = await _context.Practices
                .FirstOrDefaultAsync(p => p.ID == id && p.CoachID == coachId.Value);

            if (practice == null)
            {
                return NotFound();
            }

            var presencesToDelete = await _context.Presences
                .Where(p => p.PracticeID == id)
                .ToListAsync();

            if (presencesToDelete.Any())
            {
                _context.Presences.RemoveRange(presencesToDelete);
            }

            _context.Practices.Remove(practice);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Practices/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var coachId = await GetCurrentCoachIdAsync();
            if (coachId == null) return Unauthorized();

            var practice = await _context.Practices
                .Include(p => p.Coach) 
                .Include(p => p.Presences)
                    .ThenInclude(pr => pr.Athlete) 
                .Where(p => p.ID == id && p.CoachID == coachId.Value)
                .FirstOrDefaultAsync();

            if (practice == null)
            {
                return NotFound("Nie znaleziono treningu lub nie masz do niego uprawnień.");
            }

            return View(practice);
        }


    }
}