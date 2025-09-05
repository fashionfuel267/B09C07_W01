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
            else
            {
                string errmsg = "";
                foreach (var err in ModelState.Values)
                {
                    foreach(var msg in err.Errors)
                    {
                        errmsg +=$" {msg.ErrorMessage} \n";
                    }
                }
                ModelState.AddModelError(string.Empty, errmsg);
                return View(student);
            }
            
        }
        public IActionResult Edit(int id)
        {
            if(id>0)
            {
                var model = schoolCOntext.Students.Find(id);
                return View(model);

            }

            return BadRequest();
        }
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                schoolCOntext.Students.Update(student);
                schoolCOntext.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(student);
        }
        public IActionResult Delete(int id)
        {
            if (id > 0)
            {
                var model = schoolCOntext.Students.Find(id);
                if (model != null)
                {
                    schoolCOntext.Students.Remove(model);
                    schoolCOntext.SaveChanges();
                    return RedirectToAction("Index");
                }
                return NotFound();
            }
            return BadRequest();
        }
    }
}
