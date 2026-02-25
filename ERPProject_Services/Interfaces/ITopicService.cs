using ERPProject_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPProject_Services.Interfaces
{
    public interface ITopicService
    {
        void AddTopic(TopicModel Topic);
        void UpdateTopic(TopicModel Topic);
        void DeleteTopic(int TopicId);
        void RestoreTopic(int TopicId);
        List<TopicModel> GetAllTopic();
        TopicModel GetTopicById(int TopicId);
    }
}
