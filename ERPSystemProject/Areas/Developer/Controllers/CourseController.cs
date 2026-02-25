using ERPProject_Model;
using ERPProject_Services.Interfaces;
using ERPProject_Services.Implementations;
using Microsoft.AspNetCore.Mvc;

namespace ERPSystemProject.Areas.Developer.Controllers
{
    [Area("Developer")]
    public class CourseController : Controller
    {
        ICourseService courseService;

        public CourseController(ICourseService courseService)
        {
            this.courseService = courseService;
        }
        public IActionResult Index()
        {
            List<CourseModel> lst = courseService.GetAllCourse();
            ViewData["courses"] = lst;
            CourseModel cmodel = new CourseModel();
            return View(cmodel);
        }
        [HttpPost]
        public IActionResult Index(CourseModel course)
        {
            courseService.AddCourse(course);
            ModelState.Clear();
            ViewBag.msg = "Course Added Successfully";
            List<CourseModel> lst = courseService.GetAllCourse();
            ViewData["courses"] = lst;
            CourseModel cmodel = new CourseModel();
            return View(cmodel);
        }
        public IActionResult Edit(int Id)
        {
            CourseModel cmodel = courseService.GetCourseById(Id);
            List<CourseModel> lst = courseService.GetAllCourse();
            ViewData["courses"] = lst;
            return View(cmodel);
        }
        [HttpPost]
        public IActionResult Edit(CourseModel course)
        {
            courseService.UpdateCourse(course);
            ModelState.Clear();
            ViewBag.msg = "Updated Successfully";
            List<CourseModel> lst = courseService.GetAllCourse();
            ViewData["courses"] = lst;
            return View(course);
        }
        public IActionResult Delete(int id)
        {
            courseService.DeleteCourse(id);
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
