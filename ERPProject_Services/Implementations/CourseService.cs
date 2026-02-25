using ERPProject_Model;
using ERPProject_Services.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPProject_Services.Implementations
{
    public class CourseService : ICourseService
    {
        SqlConnection con = new SqlConnection(ConnectionString.Connection);
        SqlCommand cmd;
        SqlDataReader dr;
        public void AddCourse(CourseModel Course)
        {
            con.Open();
            cmd = new SqlCommand("sp_Courses", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "insert");
            cmd.Parameters.AddWithValue("@CourseId", Course.CourseId);
            cmd.Parameters.AddWithValue("@CourseName", Course.CourseName);
            cmd.Parameters.AddWithValue("@CourseCode", Course.CourseCode);
            cmd.Parameters.AddWithValue("@Description", Course.Description);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void DeleteCourse(int CourseId)
        {
            con.Open();
            cmd = new SqlCommand("sp_Courses", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "delete");
            cmd.Parameters.AddWithValue("@CourseId", CourseId);
            cmd.Parameters.AddWithValue("@CourseName", "");
            cmd.Parameters.AddWithValue("@CourseCode", 0);
            cmd.Parameters.AddWithValue("@Description", "");

            cmd.ExecuteNonQuery();
            con.Close();
        }

        public List<CourseModel> GetAllCourse()
        {
            List<CourseModel> lst = new List<CourseModel>();
            con.Open();
            cmd = new SqlCommand("sp_FetchCourse", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CourseId", 0);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                //lst.Add(new CourseModel
                //{
                //    CourseId = Convert.ToInt32(dr["CourseId"].ToString()),
                //    CourseName = dr["CourseName"].ToString(),
                //    CourseCode = Convert.ToInt32(dr["CourseCode"].ToString()),
                //    Description = dr["CourseDescription"].ToString(),

                //});


                lst.Add(new CourseModel
                {
                    CourseId = Convert.ToInt32(dr["CourseId"].ToString()),
                    CourseName = dr["CourseName"].ToString(),
                    CourseCode = Convert.ToInt32(dr["CourseCode"].ToString()),
                    Description = dr["CoursesDesription"].ToString(),
                });
            }
            dr.Close();
            return lst;
        }

        public CourseModel GetCourseById(int CourseId)
        {
            CourseModel cf = null;
            con.Open();
            cmd = new SqlCommand("sp_FetchCourse", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CourseId", CourseId);
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                cf = new CourseModel()
                {
                    CourseId = Convert.ToInt32(dr["CourseId"].ToString()),
                    CourseName = dr["CourseName"].ToString(),
                    CourseCode = Convert.ToInt32(dr["CourseCode"].ToString()),
                    Description = dr["CoursesDesription"].ToString(),
                    
                };
            }
            dr.Close();
            con.Close();
            return cf;
        }

        public void RestoreCourse(int CourseId)
        {
            con.Open();
            cmd = new SqlCommand("sp_Courses", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "restore");
            cmd.Parameters.AddWithValue("@CourseId", CourseId);
            cmd.Parameters.AddWithValue("@CourseName", "");
            cmd.Parameters.AddWithValue("@CourseCode", 0);
            cmd.Parameters.AddWithValue("@Description", "");
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void UpdateCourse(CourseModel Course)
        {
            con.Open();
            cmd = new SqlCommand("sp_Courses", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "update");
            cmd.Parameters.AddWithValue("@CourseId", Course.CourseId);
            cmd.Parameters.AddWithValue("@CourseName", Course.CourseName);
            cmd.Parameters.AddWithValue("@CourseCode", Course.CourseCode);
            cmd.Parameters.AddWithValue("@Description", Course.Description);
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}
