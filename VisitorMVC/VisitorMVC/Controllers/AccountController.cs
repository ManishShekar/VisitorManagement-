using Microsoft.AspNetCore.Mvc;

namespace MVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            ILogger<AccountController> logger)
        {
            _logger = logger;
        }

        public IActionResult Login()
        {

            try
            {
                return View();
            }

            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while loading login page"
                );

                return View("Error");
            }
        }

        [HttpPost]
        public IActionResult SaveSession(
            [FromForm] string role,
            [FromForm] string username)
        {
            try
            {
                HttpContext.Session.SetString(
                    "Role",
                    role
                );

                HttpContext.Session.SetString(
                    "Username",
                    username
                );

                return Ok();
            }

            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while saving session"
                );

                throw;
            }
        }

        public IActionResult Logout()
        {
            try
            {
                HttpContext.Session.Clear();

                return RedirectToAction(
                    "Login"
                );
            }

            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while logout"
                );

                return View("Error");
            }
        }
    }
}