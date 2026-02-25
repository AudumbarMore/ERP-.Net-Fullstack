using ERPProject_Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPProject_Services.Interfaces
{
    public interface ICourseFeesService
    {
        void AddCourseFees(CourseFeesModel cf);
        void UpdateCourseFees(CourseFeesModel cf);
        void DeleteCourseFees(int id);
        void RestoreCourseFees(int id);
        List<CourseFeesModel> GetAllCourseFees();
        CourseFeesModel GetCourseFeesById(int id);
    }
}
