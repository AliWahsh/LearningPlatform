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
    public class InstructorsController : Controller
    {
        private readonly Milestone2DbContext _context;

        public InstructorsController(Milestone2DbContext context)
        {
            _context = context;
        }

        // GET: Instructors
        public async Task<IActionResult> Index(int? InstructorID)
{
    // Fetch all instructors with their related courses or profiles
    var instructors = _context.Instructors
                              .AsQueryable();

    // If an InstructorID is provided, filter for that specific instructor
    if (InstructorID.HasValue && InstructorID > 0)
    {
        instructors = instructors.Where(i => i.InstructorId == InstructorID);
    }

    // Return the list to the View
    return View(await instructors.ToListAsync());
}


        // GET: Instructors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var instructor = await _context.Instructors
                .FirstOrDefaultAsync(m => m.InstructorId == id);
            if (instructor == null)
            {
                return NotFound();
            }

            return View(instructor);
        }

        // GET: Instructors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Instructors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Instructor model, string AccessPassword)
        {
            // Define the predefined access password for instructor account creation
            const string predefinedAccessPassword = "7505";

            // Validate the instructor access password
            if (AccessPassword != predefinedAccessPassword)
            {
                ViewData["AccessPasswordError"] = "Invalid Instructor Access Password.";
                return View(model); // Return the view with the error
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Define parameters for the stored procedure
                    var parameters = new[]
                    {
                new SqlParameter("@name", model.Name),
                new SqlParameter("@latest_qualification", model.LatestQualification),
                new SqlParameter("@expertise_area", model.ExpertiseArea),
                new SqlParameter("@email", model.Email),
                new SqlParameter("@password", model.Password)
            };

                    // Execute the stored procedure
                    await _context.Database.ExecuteSqlRawAsync(
                        "EXEC createInstructor @name, @latest_qualification, @expertise_area, @email, @password",
                        parameters
                    );

                    // Redirect to the SignIn page after successful creation
                    return RedirectToAction("SignIn", "Instructors");
                }
                catch (Exception ex)
                {
                    // Handle error (e.g., log it, display an error message)
                    ModelState.AddModelError(string.Empty, $"An error occurred: {ex.Message}");
                }
            }

            // If ModelState is invalid, return the same view with validation errors
            return View(model);
        }

        // GET: Instructors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var instructor = await _context.Instructors.FindAsync(id);
            if (instructor == null)
            {
                return NotFound();
            }
            return View(instructor);
        }

        // POST: Instructors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("InstructorId,Name,LatestQualification,ExpertiseArea,Email")] Instructor instructor)
        {
            if (id != instructor.InstructorId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(instructor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InstructorExists(instructor.InstructorId))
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
            return View(instructor);
        }

        // GET: Instructors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var instructor = await _context.Instructors
                .FirstOrDefaultAsync(m => m.InstructorId == id);
            if (instructor == null)
            {
                return NotFound();
            }

            return View(instructor);
        }

        // POST: Instructors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var instructor = await _context.Instructors.FindAsync(id);
            if (instructor != null)
            {
                _context.Instructors.Remove(instructor);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InstructorExists(int id)
        {
            return _context.Instructors.Any(e => e.InstructorId == id);
        }
        // GET: Instructors/SignIn
        public IActionResult SignIn()
        {
            return View(); // This will render Views/Instructors/SignIn.cshtml
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> instructorSignIn(SignInModel model)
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

                await _context.Database.ExecuteSqlRawAsync("EXEC InstructorSignInProc @email, @password, @success OUTPUT, @id OUTPUT", parameters);

                int success = (int)successParam.Value;
                int instructorId = (int)idParam.Value;

                if (success == 1) // Successful instructor sign-in
                {
                    Response.Cookies.Append("InstructorID", instructorId.ToString(), new CookieOptions
                    {
                        HttpOnly = true,
                        Expires = DateTimeOffset.Now.AddMinutes(30)
                    });

                    return RedirectToAction("Details", "Instructors", new { id = instructorId });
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
