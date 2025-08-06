using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SportClub.Data;
using SportClub.Models;

namespace SportClub.Controllers
{
    public class TrainingGroupsController : Controller
    {
        private readonly SportClubContext _context;

        public TrainingGroupsController(SportClubContext context)
        {
            _context = context;
        }

        // GET: TrainingGroups
        public async Task<IActionResult> Index()
        {
            var sportClubContext = _context.TrainingGroups.Include(t => t.Coach);
            return View(await sportClubContext.ToListAsync());
        }

        // GET: TrainingGroups/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trainingGroup = await _context.TrainingGroups
                .Include(t => t.Coach)
                .Include(a => a.Athletes)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (trainingGroup == null)
            {
                return NotFound();
            }

            return View(trainingGroup);
        }

        // GET: TrainingGroups/Create
        public IActionResult Create()
        {
            ViewData["CoachID"] = new SelectList(_context.Coaches, "ID", "Email");
            return View();
        }

        // POST: TrainingGroups/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Name,CoachID")] TrainingGroup trainingGroup)
        {
            if (ModelState.IsValid)
            {
                _context.Add(trainingGroup);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CoachID"] = new SelectList(_context.Coaches, "ID", "Email", trainingGroup.CoachID);
            return View(trainingGroup);
        }

        // GET: TrainingGroups/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trainingGroup = await _context.TrainingGroups.FindAsync(id);
            if (trainingGroup == null)
            {
                return NotFound();
            }
            ViewData["CoachID"] = new SelectList(_context.Coaches, "ID", "Email", trainingGroup.CoachID);
            return View(trainingGroup);
        }

        // POST: TrainingGroups/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Name,CoachID")] TrainingGroup trainingGroup)
        {
            if (id != trainingGroup.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(trainingGroup);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TrainingGroupExists(trainingGroup.ID))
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
            ViewData["CoachID"] = new SelectList(_context.Coaches, "ID", "Email", trainingGroup.CoachID);
            return View(trainingGroup);
        }

        // GET: TrainingGroups/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trainingGroup = await _context.TrainingGroups
                .Include(t => t.Coach)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (trainingGroup == null)
            {
                return NotFound();
            }

            return View(trainingGroup);
        }

        // POST: TrainingGroups/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var trainingGroup = await _context.TrainingGroups.FindAsync(id);
            if (trainingGroup != null)
            {
                _context.TrainingGroups.Remove(trainingGroup);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TrainingGroupExists(int id)
        {
            return _context.TrainingGroups.Any(e => e.ID == id);
        }
    }
}
