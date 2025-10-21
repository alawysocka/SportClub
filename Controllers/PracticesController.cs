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
    // Wymuszamy, aby do tego kontrolera mieli dostęp tylko zalogowani użytkownicy z rolą "Coach"
    [Authorize(Roles = "Coach")]
    public class PracticesController : Controller
    {
        private readonly SportClubContext _context;
        private readonly UserManager<User> _userManager;

        // Wstrzykujemy kontekst bazy danych i UserManager
        public PracticesController(SportClubContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Prywatna metoda pomocnicza do pobierania ID zalogowanego trenera
        private async Task<int?> GetCurrentCoachIdAsync()
        {
            // Pobieramy zalogowanego użytkownika (z systemu Identity)
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return null;
            }

            // Znajdujemy powiązany z nim profil trenera (z naszej tabeli Coaches)
            var coach = await _context.Coaches.FirstOrDefaultAsync(c => c.UserId == user.Id);

            // Zwracamy ID trenera (z tabeli Coaches)
            return coach?.ID;
        }

        // GET: Practice
        public async Task<IActionResult> Index()
        {
            var coachId = await GetCurrentCoachIdAsync();
            if (coachId == null)
            {
                return Unauthorized("Nie można zidentyfikować profilu trenera.");
            }

            // Pobieramy treningi, ale filtrujemy je po ID zalogowanego trenera
            var practices = await _context.Practices
                .Where(p => p.CoachID == coachId.Value)
                .OrderByDescending(p => p.PracticeDate) // Najnowsze na górze
                .ToListAsync();

            return View(practices);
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

            // 1. Ustaw ID trenera *PRZED* sprawdzeniem walidacji
            // Dzięki temu walidator zobaczy, że CoachID ma poprawną wartość.
            practice.CoachID = coachId.Value;

            // 2. Teraz sprawdź walidację
            if (ModelState.IsValid)
            {
                _context.Add(practice);
                await _context.SaveChangesAsync(); // Zapisujemy trening, aby dostał ID

                // 3. Znajdujemy wszystkich zawodników z grupy (lub grup) tego trenera
                var athletesInGroup = await _context.Athletes
                    .Where(a => a.TrainingGroup.CoachID == coachId.Value)
                    .ToListAsync();

                // 4. Tworzymy listę obecności dla każdego z tych zawodników
                foreach (var athlete in athletesInGroup)
                {
                    var presence = new Presence
                    {
                        PracticeID = practice.ID, // ID nowo utworzonego treningu
                        AthleteID = athlete.ID,
                        Present = false // Domyślnie nieobecny
                    };
                    _context.Presences.Add(presence);
                }

                // 5. Zapisujemy wszystkie wygenerowane rekordy obecności
                await _context.SaveChangesAsync();

                // 6. Przekierowujemy do listy obecności
                // Upewnij się, że nazwa akcji jest poprawna (używaliśmy EditAttendance)
                return RedirectToAction(nameof(Edit), new { id = practice.ID });
            }

            // Jeśli walidacja nadal zawodzi, zwróć widok (teraz zobaczysz błędy)
            return View(practice);
        }

        // GET: Practices/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var coachId = await GetCurrentCoachIdAsync();
            if (coachId == null) return Unauthorized();

            // Pobieramy trening, jego obecności ORAZ dane zawodników
            var practice = await _context.Practices
                .Include(p => p.Presences)
                    .ThenInclude(pr => pr.Athlete)
                .Where(p => p.ID == id && p.CoachID == coachId.Value)
                .FirstOrDefaultAsync();

            if (practice == null)
            {
                return NotFound("Nie znaleziono treningu lub nie masz do niego uprawnień.");
            }

            // Mapujemy dane z bazy na nasz nowy ViewModel
            var viewModel = new PracticeEditViewModel
            {
                PracticeID = practice.ID,
                Title = practice.Title,
                PracticeDate = practice.PracticeDate,
                Attendees = practice.Presences.Select(p => new AthletePresenceViewModel
                {
                    PresenceID = p.ID,
                    AthleteID = p.AthleteID,
                    AthleteFullName = p.Athlete.FullName,
                    IsPresent = p.Present
                }).OrderBy(a => a.AthleteFullName).ToList() // Sortujemy alfabetycznie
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
                    // 1. Aktualizujemy dane samego treningu (Tytuł i Datę)
                    var practiceToUpdate = await _context.Practices
                        .FirstOrDefaultAsync(p => p.ID == model.PracticeID && p.CoachID == coachId.Value);

                    if (practiceToUpdate == null) return Unauthorized();

                    practiceToUpdate.Title = model.Title;
                    practiceToUpdate.PracticeDate = model.PracticeDate;

                    // 2. Aktualizujemy listę obecności (logika z EditAttendance)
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

                    // 3. Zapisujemy obie zmiany (treningu i obecności) na raz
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

            // Jeśli model nie jest poprawny, wracamy do widoku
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

        // POST: Practice/Delete/5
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

            if (practice != null)
            {
                // Uwaga: Usunięcie treningu prawdopodobnie usunie kaskadowo wszystkie 
                // powiązane z nim rekordy obecności (Presence). To jest zazwyczaj pożądane zachowanie.
                _context.Practices.Remove(practice);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Practices/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var coachId = await GetCurrentCoachIdAsync();
            if (coachId == null) return Unauthorized();

            // Pobieramy trening, jego obecności ORAZ dane zawodników
            var practice = await _context.Practices
                .Include(p => p.Coach) // Dołączamy dane trenera
                .Include(p => p.Presences)
                    .ThenInclude(pr => pr.Athlete) // Dołączamy dane zawodników
                .Where(p => p.ID == id && p.CoachID == coachId.Value)
                .FirstOrDefaultAsync();

            if (practice == null)
            {
                return NotFound("Nie znaleziono treningu lub nie masz do niego uprawnień.");
            }

            // Przekazujemy pełny obiekt Practice do widoku
            return View(practice);
        }


    }
}