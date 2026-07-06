using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace MVC.Controllers
{
    public class VisitorController : Controller
    {
        private readonly ILogger<VisitorController> _logger;

        public VisitorController(
            ILogger<VisitorController> logger)
        {
            _logger = logger;
        }

        private string GetRole()
        {
            return HttpContext.Session
                .GetString("Role") ?? "";
        }

        public IActionResult Create()
        {
            try
            {
                if (GetRole() == "")
                {
                    return RedirectToAction(
                        "Login",
                        "Account"
                    );
                }

                if (GetRole() == "Admin")
                {
                    return RedirectToAction(
                        "AdminApproval"
                    );
                }

                return View();
            }

            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while loading Create page"
                );

                return View("Error");
            }
        }

        public IActionResult MyRequests()
        {
            try
            {
                if (GetRole() == "")
                {
                    return RedirectToAction(
                        "Login",
                        "Account"
                    );
                }

                if (GetRole() == "Admin")
                {
                    return RedirectToAction(
                        "AdminApproval"
                    );
                }

                return View();
            }

            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while loading MyRequests page"
                );

                return View("Error");
            }
        }

        public IActionResult AdminApproval()
        {
            try
            {
                if (GetRole() == "")
                {
                    return RedirectToAction(
                        "Login",
                        "Account"
                    );
                }

                if (GetRole() == "Employee")
                {
                    return RedirectToAction(
                        "MyRequests"
                    );
                }

                return View();
            }

            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while loading AdminApproval page"
                );

                return View("Error");
            }
        }
    }
}