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

        // GET: Practices
        public async Task<IActionResult> Index(string titleFilter, string dateFilter)
        {
            var coachId = await GetCurrentCoachIdAsync();
            if (coachId == null)
            {
                return Unauthorized("Nie można zidentyfikować profilu trenera.");
            }

            // Przechowujemy filtry w ViewData, aby formularz je "pamiętał"
            ViewData["CurrentTitleFilter"] = titleFilter;
            ViewData["CurrentDateFilter"] = dateFilter;

            // Zaczynamy od IQueryable
            var practices = from p in _context.Practices
                            select p;

            // 1. ZAWSZE filtrujemy po zalogowanym trenerze
            practices = practices.Where(p => p.CoachID == coachId.Value);

            // 2. Filtrujemy po tytule (jeśli podano)
            if (!String.IsNullOrEmpty(titleFilter))
            {
                practices = practices.Where(p => p.Title.Contains(titleFilter));
            }

            // 3. Filtrujemy po miesiącu (jeśli podano i jest poprawny)
            // DateTime.TryParse poprawnie zinterpretuje format "yyyy-MM" (np. "2025-10")
            if (DateTime.TryParse(dateFilter, out var selectedMonth))
            {
                // Porównujemy tylko rok i miesiąc
                practices = practices.Where(p => p.PracticeDate.Year == selectedMonth.Year &&
                                                 p.PracticeDate.Month == selectedMonth.Month);
            }

            // Sortujemy (najnowsze na górze) i wykonujemy zapytanie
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

            // 1. Pobieramy trening, jego obecności i zapisanych zawodników
            var practice = await _context.Practices
                .Include(p => p.Presences)
                    .ThenInclude(pr => pr.Athlete)
                .Where(p => p.ID == id && p.CoachID == coachId.Value)
                .FirstOrDefaultAsync();

            if (practice == null)
            {
                return NotFound("Nie znaleziono treningu lub nie masz do niego uprawnień.");
            }

            // 2. Tworzymy listę zawodników JUŻ zapisanych na trening (Attendees)
            var attendeesList = practice.Presences.Select(p => new AthletePresenceViewModel
            {
                PresenceID = p.ID,
                AthleteID = p.AthleteID,
                AthleteFullName = p.Athlete.FullName,
                IsPresent = p.Present
            }).OrderBy(a => a.AthleteFullName).ToList();

            // 3. Pobieramy ID wszystkich zawodników, którzy już są na liście, aby ich odfiltrować
            var attendeeIds = attendeesList.Select(a => a.AthleteID).ToHashSet();

            // 4. Pobieramy WSZYSTKIE grupy treningowe (nawet trenera) wraz z ich zawodnikami
            var allGroups = await _context.TrainingGroups
                .Include(g => g.Athletes)
                .OrderBy(g => g.Name)
                .ToListAsync();

            // 5. Budujemy listę "Dostępnych Grup" (AvailableGroups)
            var availableGroupsList = new List<AddableGroupViewModel>();
            foreach (var group in allGroups)
            {
                var groupToAdd = new AddableGroupViewModel
                {
                    GroupID = group.ID,
                    GroupName = group.Name,
                    // Do listy dodajemy tylko tych zawodników, których NIE MA jeszcze na liście obecności
                    AthletesInGroup = group.Athletes
                        .Where(a => !attendeeIds.Contains(a.ID))
                        .Select(a => new AddableAthleteViewModel
                        {
                            AthleteID = a.ID,
                            FullName = a.FullName,
                            AddToPractice = false // Domyślnie nikt nie jest zaznaczony
                        })
                        .OrderBy(a => a.FullName)
                        .ToList()
                };

                // Dodajemy grupę do listy tylko wtedy, gdy są w niej jacyś zawodnicy do dodania
                if (groupToAdd.AthletesInGroup.Any())
                {
                    availableGroupsList.Add(groupToAdd);
                }
            }

            // 6. Składamy finalny ViewModel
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
                    // === CZĘŚĆ 1: Aktualizacja danych treningu (Tytuł i Data) ===
                    var practiceToUpdate = await _context.Practices
                        .FirstOrDefaultAsync(p => p.ID == model.PracticeID && p.CoachID == coachId.Value);

                    if (practiceToUpdate == null) return Unauthorized();

                    practiceToUpdate.Title = model.Title;
                    practiceToUpdate.PracticeDate = model.PracticeDate;

                    // === CZĘŚĆ 2: Aktualizacja istniejącej listy obecności ===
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

                    // === CZĘŚĆ 3: Dodanie NOWYCH zawodników do listy obecności ===
                    if (model.AvailableGroups != null)
                    {
                        foreach (var group in model.AvailableGroups)
                        {
                            foreach (var athleteToAdd in group.AthletesInGroup)
                            {
                                if (athleteToAdd.AddToPractice)
                                {
                                    // Sprawdzamy na wszelki wypadek, czy już nie istnieje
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

                    // 4. Zapisujemy WSZYSTKIE zmiany (aktualizacje i nowe rekordy)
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

                // WAŻNE: Przekierowujemy z powrotem do tej samej strony Edit
                // Dzięki temu trener od razu zobaczy nowo dodanych zawodników na głównej liście obecności.
                return RedirectToAction(nameof(Index));
            }

            // Jeśli model jest nieprawidłowy, wracamy do widoku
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