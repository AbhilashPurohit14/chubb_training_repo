using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
namespace WebApplication1.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            //ViewData["Name"] = "Rahul";
            //ViewData["Age"] = 22;
            //ViewData["Course"] = "Computer Science";
            //ViewData["Marks"] = 85;

            //List<string> students = new List<string>()
            //{
            //    "Rahul",
            //    "Priya",
            //    "Amit",
            //    "Sneha"
            //};
            //ViewData["Students"] = students;

            //ViewBag.Name = "Rahul"; //dynamic
            //ViewBag.Age = 22;
            //ViewBag.Course = "CS";
            //ViewBag.Marks = 85;

            //List<string> students = new List<string>()
            //{
            //    "Rahul",
            //    "Priya",
            //    "Amit",
            //    "Sneha"
            //};
            //ViewBag.Students = students;

            //ViewData["Name"] = "Rahul";
            //ViewBag.Course = "C#";
            //TempData["Message"] = "Student registered successfully";
            //return RedirectToAction("Details");
            //return View();

            Student stud = new Student
            {
                Id = 101,
                Name = "Rahul",
                Course = "C#",
                Marks = 85
            };

            return View(stud);
        }

        //public IActionResult Details()
        //{
        //    return View();
        //}
        //public IActionResult FirstName()
        //{
        //    return View();
        //}
        //public IActionResult LastName()
        //{
        //    return View();
        //}
    }
}
