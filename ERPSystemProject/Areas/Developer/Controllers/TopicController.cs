using ERPProject_Model;
using ERPProject_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using ERPProject_Services.Implementations;

namespace ERPSystemProject.Areas.Developer.Controllers
{
    [Area("Developer")]
    public class TopicController : Controller
    {
        ITopicService topicService;

        public TopicController(ITopicService topicService)
        {
            this.topicService=topicService;
        }
        public IActionResult Index()
        {
            List<TopicModel> lst = topicService.GetAllTopic();
            ViewData["Topics"] = lst;
            TopicModel tmodel = new TopicModel();
            return View(tmodel);
        }
        [HttpPost]
        public IActionResult Index(TopicModel topic)
        {
            topicService.AddTopic(topic);
            ModelState.Clear();
            ViewBag.msg = "Topic Added Successfully";
            List<TopicModel> lst = topicService.GetAllTopic();
            ViewData["Topics"] = lst;
            TopicModel tmodel = new TopicModel();
            return View(tmodel);
        }
        public IActionResult Edit(int Id)
        {
            TopicModel tmodel = topicService.GetTopicById(Id);
            List<TopicModel> lst = topicService.GetAllTopic();
            ViewData["Topics"] = lst;
            return View(tmodel);
        }
        [HttpPost]
        public IActionResult Edit(TopicModel topic)
        {
            topicService.UpdateTopic(topic);
            ModelState.Clear();
            ViewBag.msg = "Updated Successfully";
            List<TopicModel> lst = topicService.GetAllTopic();
            ViewData["Topics"] = lst;
            return View(topic);
        }
        public IActionResult Delete(int id)
        {
            topicService.DeleteTopic(id);
            return RedirectToAction("Index");

        }
        [HttpGet]
        public JsonResult GetTopic(int id)
        {
            var topic = topicService.GetTopicById(id);
            return Json(topic);
        }
    }
}
