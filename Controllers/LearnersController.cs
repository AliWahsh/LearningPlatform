using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Milestone3WebApp.Models;

namespace Milestone3WebApp.Controllers
{
    public class LearnersController : Controller
    {
        private readonly Milestone2DbContext _context;

        public LearnersController(Milestone2DbContext context)
        {
            _context = context;
        }

        // GET: Learners
        public async Task<IActionResult> Index(int? LearnerID)
        {
            // Fetch all learners with their related Personalization Profiles
            var learners = _context.Learners
                                   .Include(l => l.PersonalizationProfiles)
                                   .AsQueryable();

            // If a LearnerID is provided, filter for that specific learner
            if (LearnerID.HasValue && LearnerID > 0)
            {
                learners = learners.Where(l => l.LearnerId == LearnerID);
            }

            // Return the list to the View
            return View(await learners.ToListAsync());
        }


        // GET: Learners/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var learner = await _context.Learners
                .FirstOrDefaultAsync(m => m.LearnerId == id);
            if (learner == null)
            {
                return NotFound();
            }

            return View(learner);
        }

        // GET: Learners/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Learner model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Define parameters for the stored procedure
                    var parameters = new[]
                    {
                new SqlParameter("@first_name", model.FirstName),
                new SqlParameter("@last_name", model.LastName),
                new SqlParameter("@birth_date", model.BirthDate),
                new SqlParameter("@gender", model.Gender),
                new SqlParameter("@email", model.Email),
                new SqlParameter("@counrty", model.Country),
                new SqlParameter("@cultural_background", model.CulturalBackground),
                new SqlParameter("@password", model.Password),
                new SqlParameter("@id", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Output }
            };

                    // Execute the stored procedure
                    await _context.Database.ExecuteSqlRawAsync(
                        "EXEC createLearner @first_name, @last_name, @birth_date, @gender, @email, @counrty, @cultural_background, @password, @id OUTPUT",
                        parameters
                    );

                    // Retrieve the newly created LearnerID
                    int learnerId = (int)parameters[8].Value;

                    // Redirect to the SignIn page
                    return RedirectToAction("SignIn");
                }
                catch (Exception ex)
                {
                    // Handle error (e.g., log it, display an error message)
                    ModelState.AddModelError(string.Empty, $"An error occurred: {ex.Message}");
                }
            }

            return View(model);
        }





        // GET: Learners/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var learner = await _context.Learners.FindAsync(id);
            if (learner == null)
            {
                return NotFound();
            }
            return View(learner);
        }

        // POST: Learners/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LearnerId,FirstName,LastName,Gender,BirthDate,Country,CulturalBackground")] Learner learner)
        {
            if (id != learner.LearnerId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(learner);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LearnerExists(learner.LearnerId))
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
            return View(learner);
        }

        // GET: Learners/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var learner = await _context.Learners
                .FirstOrDefaultAsync(m => m.LearnerId == id);
            if (learner == null)
            {
                return NotFound();
            }

            return View(learner);
        }

        // POST: Learners/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var learner = await _context.Learners.FindAsync(id);
            if (learner != null)
            {
                _context.Learners.Remove(learner);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LearnerExists(int id)
        {
            return _context.Learners.Any(e => e.LearnerId == id);
        }

        public IActionResult SignIn()
        {
            return View();  // This will look for SignIn.cshtml inside the Views/Learners folder
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> learnerSignIn(SignInModel model)
        {
            if (ModelState.IsValid)
            {
                var successParam = new SqlParameter("@success", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Output };
                var idParam = new SqlParameter("@id", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Output };

                var parameters = new[]
                {
            new SqlParameter("@email", model.Email),
            new SqlParameter("@password", model.Password),
            successParam,
            idParam
        };

                await _context.Database.ExecuteSqlRawAsync("EXEC learnerSignInProc @email, @password, @success OUTPUT, @id OUTPUT", parameters);

                int success = (int)successParam.Value;
                int learnerId = (int)idParam.Value;

                if (success == 1) // Successful learner sign-in
                {
                    Response.Cookies.Append("LearnerID", learnerId.ToString(), new CookieOptions
                    {
                        HttpOnly = true,
                        Expires = DateTimeOffset.Now.AddMinutes(30)
                    });

                    return RedirectToAction("Details", "Learners", new { id = learnerId });
                }
                else
                {
                    // Add an error message when the credentials are invalid
                    ModelState.AddModelError(string.Empty, "Invalid email or password.");
                }
            }

            return View("SignIn"); // Return the view with validation errors if any
        }


    }
}