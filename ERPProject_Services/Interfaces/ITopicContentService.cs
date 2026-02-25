using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERPProject_Model;

namespace Core_ProjectServices.Interface
{
    public interface ITopicContentService
    {
        void AddTopicContent(TopicContentModel topiccontent);
        void UpdateTopicContent(TopicContentModel topiccontent);
        void DeleteTopicContent(int ContentId);
        void RestoreTopicContent(int ContentId);
        TopicContentModel GetTopicContentById(int ContentId);
        List<TopicContentModel> GetAllTopicContent();
    }
}