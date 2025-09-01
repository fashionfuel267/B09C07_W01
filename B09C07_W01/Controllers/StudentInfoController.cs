using B09C07_W01.Models;
using Microsoft.AspNetCore.Mvc;

namespace B09C07_W01.Controllers
{
    public class StudentInfoController : Controller
    {
        private readonly SchoolCOntext schoolCOntext;
        //Constructor
        public StudentInfoController(SchoolCOntext cOntext)
        {
            schoolCOntext=cOntext;
        }

        //Action Method
        [HttpGet]
        public IActionResult Index()
        {
            var model= schoolCOntext.Students.ToList();
            return View(model);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                schoolCOntext.Students.Add(student);
                schoolCOntext.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(student);
        }

    }
}
