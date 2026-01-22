using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SportClub.Data;
using SportClub.Models;


namespace SportClub.Controllers
{
    [Authorize(Roles = "Manager")]
    public class MedicalConsentsController : Controller
    {
        private readonly SportClubContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public MedicalConsentsController(SportClubContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _webHostEnvironment = hostEnvironment;
        }

        // GET: MedicalConsents
        public async Task<IActionResult> Index(string searchString)
        {
            ViewData["CurrentFilter"] = searchString;

            var medicalConsents = _context.MedicalConsents
                .Include(m => m.Athlete)
                .AsQueryable(); 

            if (!String.IsNullOrEmpty(searchString))
            {
                medicalConsents = medicalConsents.Where(m => m.Athlete.LastName.Contains(searchString)
                                                          || m.Athlete.FirstName.Contains(searchString));
            }

            var model = await medicalConsents
                .OrderBy(m => m.Athlete.LastName)
                .ThenBy(m => m.Athlete.FirstName)
                .ToListAsync();

            return View(model);
        }


        // GET: MedicalConsents/Create
        public IActionResult Create()
        {
            ViewData["AthleteID"] = new SelectList(_context.Athletes, "ID", "FullName");
            var model = new MedicalConsent
            {
                EntryDate = DateTime.Today
            };
            return View(model);
        }

        // POST: MedicalConsents/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ValidityDate,EntryDate,AthleteID")] MedicalConsent medicalConsent, IFormFile? consentFile)
        {
            if (consentFile != null && consentFile.Length > 0)
            {
                if (consentFile.ContentType != "application/pdf")
                {
                    ModelState.AddModelError("ScanFilePath", "Dozwolone są tylko pliki w formacie PDF.");
                }
                else
                {
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(consentFile.FileName);
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await consentFile.CopyToAsync(fileStream);
                    }
                    medicalConsent.ScanFilePath = "/uploads/" + uniqueFileName;
                }
            }

            if (ModelState.IsValid)
            {
                _context.Add(medicalConsent);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["AthleteID"] = new SelectList(_context.Athletes, "ID", "FullName", medicalConsent.AthleteID);
            return View(medicalConsent);
        }

        // GET: MedicalConsents/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalConsent = await _context.MedicalConsents.FindAsync(id);
            if (medicalConsent == null)
            {
                return NotFound();
            }
            ViewData["AthleteID"] = new SelectList(_context.Athletes, "ID", "FullName", medicalConsent.AthleteID);
            return View(medicalConsent);
        }

        // POST: MedicalConsents/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,ValidityDate,EntryDate,ScanFilePath,AthleteID")] MedicalConsent medicalConsent, IFormFile? consentFile)
        {
            if (id != medicalConsent.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
               
                if (consentFile != null && consentFile.Length > 0)
                {
                    if (consentFile.ContentType != "application/pdf")
                    {
                        ModelState.AddModelError("ScanFilePath", "Dozwolone są tylko pliki w formacie PDF.");
                    }
                    else
                    {
                        
                        if (!string.IsNullOrEmpty(medicalConsent.ScanFilePath))
                        {
                            string oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, medicalConsent.ScanFilePath.TrimStart('/'));
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }

                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(consentFile.FileName);
                        string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                        string newFilePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(newFilePath, FileMode.Create))
                        {
                            await consentFile.CopyToAsync(fileStream);
                        }

                        medicalConsent.ScanFilePath = "/uploads/" + uniqueFileName;
                    }
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Update(medicalConsent);
                        await _context.SaveChangesAsync();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!MedicalConsentExists(medicalConsent.ID))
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
            }


            ViewData["AthleteID"] = new SelectList(_context.Athletes, "ID", "FullName", medicalConsent.AthleteID);
            return View(medicalConsent);
        }

        // GET: MedicalConsents/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalConsent = await _context.MedicalConsents
                .Include(m => m.Athlete)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (medicalConsent == null)
            {
                return NotFound();
            }

            return View(medicalConsent);
        }

        // POST: MedicalConsents/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var medicalConsent = await _context.MedicalConsents.FindAsync(id);
            if (medicalConsent != null)
            {
                
                if (!string.IsNullOrEmpty(medicalConsent.ScanFilePath))
                {
                    string filePath = Path.Combine(_webHostEnvironment.WebRootPath, medicalConsent.ScanFilePath.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                _context.MedicalConsents.Remove(medicalConsent);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }


        private bool MedicalConsentExists(int id)
        {
            return _context.MedicalConsents.Any(e => e.ID == id);
        }
    }
}
