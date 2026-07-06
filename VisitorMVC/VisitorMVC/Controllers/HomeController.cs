using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using System.Diagnostics;

namespace MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            try
            {
                return View();
            }

            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while loading Index page"
                );

                return View("Error");
            }
        }

        public IActionResult Privacy()
        {
            try
            {
                return View();
            }

            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while loading Privacy page"
                );

                return View("Error");
            }
        }

        public IActionResult Error()
        {
            try
            {
                return View(

                    new ErrorViewModel
                    {
                        RequestId =

                            Activity.Current?.Id
                            ??
                            HttpContext.TraceIdentifier
                    }
                );
            }

            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while loading Error page"
                );

                return Content(
                    "Something went wrong"
                );
            }
        }
    }
}