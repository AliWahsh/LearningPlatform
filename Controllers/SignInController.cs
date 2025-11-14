using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Milestone3WebApp.Models;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

namespace Milestone3WebApp.Controllers
{
    public class SignInController : Controller
    {
        private readonly Milestone2DbContext _context;

        public SignInController(Milestone2DbContext context)
        {
            _context = context;
        }

        // GET: SignIn/Index (Shared SignIn Page)
        public IActionResult Index()
        {
            return View(); // Return the shared SignIn view (optional)
        }

        // POST: SignIn/learnerSignIn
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


        // POST: SignIn/instructorSignIn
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

        // POST: SignIn/adminSignIn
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
                    Response.Cookies.Append("LearnerID", adminId.ToString(), new CookieOptions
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
        // GET: SignIn/Logout
        public IActionResult Logout()
        {
            Response.Cookies.Delete("LearnerID");
            Response.Cookies.Delete("InstructorID");
            Response.Cookies.Delete("AdminID");
            return RedirectToAction("Index", "Home");
        }

    }
}
