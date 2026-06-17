using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ClassRegistration.Models;

namespace ClassRegistration.Controllers
{
    public class GSUClassController : Controller
    {
        private RegistrationContext context;

        public GSUClassController(RegistrationContext ctx)
        {
            context = ctx;
        }

        public IActionResult Index()
        {
            var classes = context.GSUClasses.OrderBy(c => c.CourseId).ToList();
            return View(classes);
        }

        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Departments = GetDepartments();
            return View("Edit", new GSUClass());
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.Departments = GetDepartments();

            var gsuClass = context.GSUClasses.Find(id);

            return View(gsuClass);
        }

        [HttpPost]
        public IActionResult Edit(GSUClass gsuClass)
        {
            ViewBag.Departments = GetDepartments();

            if (ModelState.IsValid)
            {
                if (gsuClass.CourseId == 0)
                    context.GSUClasses.Add(gsuClass);
                else
                    context.GSUClasses.Update(gsuClass);

                context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(gsuClass);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var gsuClass = context.GSUClasses.Find(id);
            return View(gsuClass);
        }

        [HttpPost]
        public IActionResult Delete(GSUClass gsuClass)
        {
            context.GSUClasses.Remove(gsuClass);
            context.SaveChanges();

            return RedirectToAction("Index");
        }

        private List<SelectListItem> GetDepartments()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Text = "Computer Science", Value = "Computer Science" },
                new SelectListItem { Text = "Health Informatica", Value = "Health Informatica" },
                new SelectListItem { Text = "Math", Value = "Math" },
                new SelectListItem { Text = "Chemistry", Value = "Chemistry" }
            };
        }
    }
}