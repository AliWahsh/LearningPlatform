using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Milestone3WebApp.Models;

namespace Milestone3WebApp.Controllers
{
    public class PersonalizationProfilesController : Controller
    {
        private readonly Milestone2DbContext _context;

        public PersonalizationProfilesController(Milestone2DbContext context)
        {
            _context = context;
        }

        // GET: PersonalizationProfiles
        public async Task<IActionResult> Index(int? LearnerID)
        {
            var profiles = _context.PersonalizationProfiles
                                   .Include(p => p.Learner)
                                   .AsQueryable();

            // Filter profiles if LearnerID is provided
            if (LearnerID.HasValue && LearnerID > 0)
            {
                profiles = profiles.Where(p => p.Learner.LearnerId == LearnerID);
            }

            return View(await profiles.ToListAsync());
        }



        // GET: PersonalizationProfiles/Details/5
        public async Task<IActionResult> Details(int? learnerId, int? profileId)
        {
            if (learnerId == null || profileId == null)
            {
                return NotFound();
            }

            // Find the PersonalizationProfile using both parts of the composite key
            var personalizationProfile = await _context.PersonalizationProfiles
                .Include(p => p.Learner) // Ensure related Learner data is included
                .FirstOrDefaultAsync(m => m.LearnerId == learnerId && m.ProfileId == profileId);

            if (personalizationProfile == null)
            {
                return NotFound();
            }

            return View(personalizationProfile);
        }


        // GET: PersonalizationProfiles/Create

        // POST: PersonalizationProfiles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        public IActionResult Create()
        {
            ViewData["LearnerId"] = new SelectList(_context.Learners, "LearnerId", "LearnerId");
            return View();
        }

        // POST: PersonalizationProfiles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LearnerId,ProfileId,PreferredContentType,EmotionalState,PersonalityType")] PersonalizationProfile personalizationProfile)
        {
            if (!ModelState.IsValid)
            {
                _context.Add(personalizationProfile);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["LearnerId"] = new SelectList(_context.Learners, "LearnerId", "LearnerId", personalizationProfile.LearnerId);
            return View(personalizationProfile);
        }
        // GET: PersonalizationProfiles/Edit/5
        public async Task<IActionResult> Edit(int? learnerId, int? profileId)
        {
            if (learnerId == null || profileId == null)
            {
                return NotFound();
            }

            // Find the PersonalizationProfile using both parts of the composite key
            var personalizationProfile = await _context.PersonalizationProfiles
                .FindAsync(learnerId, profileId);

            if (personalizationProfile == null)
            {
                return NotFound();
            }

            // Populate the ViewData with LearnerId for dropdown or other logic
            ViewData["LearnerId"] = new SelectList(_context.Learners, "LearnerId", "LearnerId", personalizationProfile.LearnerId);

            return View(personalizationProfile);
        }


        // POST: PersonalizationProfiles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int learnerId, int profileId, PersonalizationProfile model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Find the PersonalizationProfile by the composite key (LearnerId and ProfileId)
                    var personalizationProfile = await _context.PersonalizationProfiles
                        .FirstOrDefaultAsync(p => p.LearnerId == learnerId && p.ProfileId == profileId);

                    if (personalizationProfile == null)
                    {
                        return NotFound();
                    }

                    // Update the properties with the new values
                    personalizationProfile.PreferedContentType = model.PreferedContentType;
                    personalizationProfile.EmotionalState = model.EmotionalState;
                    personalizationProfile.PersonalityType = model.PersonalityType;

                    // Save the changes
                    _context.Update(personalizationProfile);
                    await _context.SaveChangesAsync();

                    // Redirect to the Details page after successful update
                    return RedirectToAction("Details", new { id = profileId });
                }
                catch (Exception ex)
                {
                    // Log the error and show an error message
                    ModelState.AddModelError(string.Empty, $"An error occurred while saving changes: {ex.Message}");
                }
            }

            return View(model); // Return the model with validation errors if any
        }


        // GET: PersonalizationProfiles/Delete/5
        public async Task<IActionResult> Delete(int? learnerId, int? profileId)
        {
            if (learnerId == null || profileId == null)
            {
                return NotFound();
            }

            // Find the PersonalizationProfile using both parts of the composite key
            var personalizationProfile = await _context.PersonalizationProfiles
                .Include(p => p.Learner) // Include the related Learner data
                .FirstOrDefaultAsync(m => m.LearnerId == learnerId && m.ProfileId == profileId);

            if (personalizationProfile == null)
            {
                return NotFound();
            }

            return View(personalizationProfile);
        }


        // POST: PersonalizationProfiles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? learnerId, int? profileId)
        {
            if (learnerId == null || profileId == null)
            {
                return NotFound();
            }

            var personalizationProfile = await _context.PersonalizationProfiles
                .FirstOrDefaultAsync(m => m.LearnerId == learnerId && m.ProfileId == profileId);

            if (personalizationProfile != null)
            {
                _context.PersonalizationProfiles.Remove(personalizationProfile);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index)); // Redirect back to the list of profiles
        }


        private bool PersonalizationProfileExists(int id)
        {
            return _context.PersonalizationProfiles.Any(e => e.ProfileId == id);
        }
    }
}
