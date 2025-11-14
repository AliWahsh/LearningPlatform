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
    public class AdminsController : Controller
    {
        private readonly Milestone2DbContext _context;

        public AdminsController(Milestone2DbContext context)
        {
            _context = context;
        }

        // GET: Admins
        public async Task<IActionResult> Index()
        {
            return View(await _context.Admins.ToListAsync());
        }

        // GET: Admins/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var admin = await _context.Admins
                .FirstOrDefaultAsync(m => m.AdminId == id);
            if (admin == null)
            {
                return NotFound();
            }

            return View(admin);
        }

        // GET: Admins/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admins/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Admin model, string AccessPassword)
        {
            // Define the predefined access password for admin account creation
            const string predefinedAccessPassword = "7505"; // You can adjust this as needed

            // Validate the admin access password
            if (AccessPassword != predefinedAccessPassword)
            {
                ViewData["AccessPasswordError"] = "Invalid Admin Access Password.";
                return View(model); // Return the view with the error if password is incorrect
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Define parameters for the stored procedure
                    var parameters = new[]
                    {
                new SqlParameter("@name", model.Name),
                new SqlParameter("@email", model.Email),
                new SqlParameter("@password", model.Password)
            };

                    // Execute the stored procedure for creating an admin
                    await _context.Database.ExecuteSqlRawAsync(
                        "EXEC createAdmin @name, @email, @password",
                        parameters
                    );

                    // Redirect to the SignIn page after successful creation
                    return RedirectToAction("SignIn", "Admins");  // Redirect to Admin SignIn page or any other page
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


        // GET: Admins/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var admin = await _context.Admins.FindAsync(id);
            if (admin == null)
            {
                return NotFound();
            }
            return View(admin);
        }

        // POST: Admins/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AdminId,Name,Email")] Admin admin)
        {
            if (id != admin.AdminId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(admin);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AdminExists(admin.AdminId))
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
            return View(admin);
        }

        // GET: Admins/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var admin = await _context.Admins
                .FirstOrDefaultAsync(m => m.AdminId == id);
            if (admin == null)
            {
                return NotFound();
            }

            return View(admin);
        }

        // POST: Admins/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var admin = await _context.Admins.FindAsync(id);
            if (admin != null)
            {
                _context.Admins.Remove(admin);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AdminExists(int id)
        {
            return _context.Admins.Any(e => e.AdminId == id);
        }

        public IActionResult SignIn()
        {
            return View();  // This will look for SignIn.cshtml inside the Views/Learners folder
        }
        // POST: SignIn/learnerSignIn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> adminSignIn(SignInModel model)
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

                await _context.Database.ExecuteSqlRawAsync("EXEC AdminSignInProc @email, @password, @success OUTPUT, @id OUTPUT", parameters);

                int success = (int)successParam.Value;
                int adminId = (int)idParam.Value;

                if (success == 1) // Successful learner sign-in
                {
                    Response.Cookies.Append("AdminID", adminId.ToString(), new CookieOptions
                    {
                        HttpOnly = true,
                        Expires = DateTimeOffset.Now.AddMinutes(30)
                    });

                    return RedirectToAction("Details", "Admins", new { id = adminId });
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
