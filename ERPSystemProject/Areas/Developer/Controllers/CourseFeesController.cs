using ERPProject_Model;
using ERPProject_Services.Interfaces;

using ERPProject_Services.Implementations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LiveERPProject.Areas.Developer.Controllers
{
    [Area("Developer")]
    public class CourseFeesController : Controller

    {
        ICourseFeesService coursefeeService;
        ICourseService courseService;
        public CourseFeesController(ICourseFeesService coursefeeService, ICourseService courseService)
        {
            this.coursefeeService = coursefeeService;
            this.courseService = courseService;
        }

        public IActionResult Index()
        {
            var courseFees = coursefeeService.GetAllCourseFees();
            ViewData["CourseFees"] = courseFees;

            ViewBag.course = new SelectList(courseService.GetAllCourse(), "CourseId", "CourseName");
            return View();
        }


        [HttpPost]
        public IActionResult AddCourseFees([FromBody] CourseFeesModel cf)
        {
            if (cf == null || cf.CourseId == 0 || string.IsNullOrEmpty(cf.FeesMode))
            {
                return BadRequest("Invalid course fee data.");
            }

            coursefeeService.AddCourseFees(cf);
            return Ok("Inserted");
        }
        public IActionResult Edit(int Id)
        {
            CourseFeesModel cmodel = coursefeeService.GetCourseFeesById(Id);
            List<CourseFeesModel> lst = coursefeeService.GetAllCourseFees();
            ViewData["courses"] = lst;
            return View(cmodel);
        }
        [HttpPost]
        public IActionResult Edit(CourseFeesModel course)
        {
            coursefeeService.UpdateCourseFees(course);
            ModelState.Clear();
            ViewBag.msg = "Updated Successfully";
            List<CourseFeesModel> lst = coursefeeService.GetAllCourseFees();
            ViewData["courses"] = lst;
            return View(course);
        }
        public IActionResult Delete(int id)
        {
            coursefeeService.DeleteCourseFees(id);
            return RedirectToAction("Index");

        }

        [HttpGet]
        public JsonResult GetCourse(int id)
        {
            var course = courseService.GetCourseById(id);
            return Json(course);
        }

    }
}