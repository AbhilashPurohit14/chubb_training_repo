using Microsoft.AspNetCore.Mvc;

namespace MVC_Exercise.Controllers
{
    public class ReservationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Book()
        {
            TempData["Message"] = "Booking Confirmed";
            ViewData["HotelName"] = "ABC Hotel";
            ViewBag.RoomType = "Single";
            return RedirectToAction("Confirmation");
        }

        public IActionResult Confirmation()
        {
            TempData.Keep("Message");
            return View();
        }
    }
}
