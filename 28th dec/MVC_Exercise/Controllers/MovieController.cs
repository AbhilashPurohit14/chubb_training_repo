using Microsoft.AspNetCore.Mvc;

namespace MVC_Exercise.Controllers
{
    public class MovieController : Controller
    {
        public IActionResult Index()
        {
            ViewData["MovieName"] = "Interstellar";
            ViewData["Director"] = "Christopher Nolan";
            ViewData["Genre"] = "Science Fiction";
            ViewData["Duration"] = "169 Minutes";
            ViewData["ReleaseYear"] = 2014;

            return View();
        }

        public IActionResult Recommendations()
        {
            List<string> mov = new List<string>
            {
                "Inception",
                "Arrival",
                "Tenet",
                "Dune",
                "Dune 3"
            };
            ViewBag.Movies = mov;
            return View();
        }
    }
}
