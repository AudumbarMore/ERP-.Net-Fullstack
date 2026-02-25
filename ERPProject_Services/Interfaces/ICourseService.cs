using ERPProject_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace ERPProject_Services.Interfaces
{
    public interface ICourseService
    {
        void AddCourse(CourseModel Course);
        void UpdateCourse(CourseModel Course);
        void DeleteCourse(int CourseId);
        void RestoreCourse(int CourseId);
        List<CourseModel> GetAllCourse();
        CourseModel GetCourseById(int CourseId);
    }
}
