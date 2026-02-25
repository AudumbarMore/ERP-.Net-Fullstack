using Core_ProjectServices.Interface;
using ERPProject_Model;
using ERPProject_Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LiveERPProject.Areas.Developer.Controllers
{
    [Area("Developer")]
    public class TopicContentController : Controller
    {
        ITopicService topicService;
        ITopicContentService tcService;

        public TopicContentController(ITopicService topicService, ITopicContentService tcService)
        {
            this.topicService = topicService;
            this.tcService = tcService;
        }
        [HttpPost]
        public IActionResult AddTopicContent(string ContentName, string Description, int[] TopicIds)
        {
            if (TopicIds != null && TopicIds.Length > 0)
            {
                foreach (var topicId in TopicIds)
                {
                    TopicContentModel content = new TopicContentModel
                    {
                        TopicId = topicId,
                        ContentName = ContentName,
                        Description = Description
                    };
                    tcService.AddTopicContent(content);
                }
                TempData["msg"] = "Content added successfully!";
            }
            else
            {
                TempData["msg"] = "Please select at least one topic.";
            }

            return RedirectToAction("Index");
        }

        public ActionResult Index()
        {
            // Fetch all topic contents (with TopicName)
            var contentList = tcService.GetAllTopicContent();

            // Fetch all topics for checkboxes
            var topics = topicService.GetAllTopic();

            ViewData["TopicContent"] = contentList;  // For table
            return View(topics);                     // Model = topic list (for checkboxes)
        }



        [HttpPost]
        public List<TopicModel> GetTopic()
        {
            var topicContentList = tcService.GetAllTopicContent();
            var topicList = new List<TopicModel>();

            foreach (var tc in topicContentList)
            {
                var topic = new TopicModel
                {
                    TopicId = tc.TopicId,
                    TopicName = tc.TopicName,
                    IsSelected = false
                };

                topicService.AddTopic(topic);
                topicList.Add(topic);
            }

            return topicList;
        }

        public IActionResult Edit(int Id)
        {
            var model = tcService.GetTopicContentById(Id);
            ViewData["Topics"] = topicService.GetAllTopic(); // for radio buttons
            return View(model);
        }

        // POST: Edit
        [HttpPost]
        public IActionResult Edit(TopicContentModel content)
        {
            tcService.UpdateTopicContent(content);  // update content
            ViewBag.msg = "Updated Successfully";
            ViewData["Topics"] = topicService.GetAllTopic(); // keep topics in view
            return View(content);
        }


        public IActionResult Delete(int id)
        {
            tcService.DeleteTopicContent(id);
            return RedirectToAction("Index");
        }
    }
}