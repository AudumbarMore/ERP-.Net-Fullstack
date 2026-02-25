using ERPProject_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPProject_Services.Interfaces
{
    public interface ICourseTopicService
    {
       
            void AddCourseTopic(CourseTopicModel Course);
            void UpdateCourseTopic(CourseTopicModel Course);
            void DeleteCourseTopic(int Id);
            void RestoreCourseTopic(int Id);
            List<CourseTopicModel> GetAllCourseTopics();
            CourseTopicModel GetCourseTopicById(int Id);
        
    }
}
