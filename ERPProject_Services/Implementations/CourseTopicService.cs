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
    public class CourseTopicService : ICourseTopicService
    {
        SqlConnection con = new SqlConnection(ConnectionString.Connection);
        SqlCommand cmd;
        SqlDataReader dr;
        public void AddCourseTopic(CourseTopicModel Course)
        {
            con.Open();
            cmd = new SqlCommand("sp_CourseTopics", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "insert");
            cmd.Parameters.AddWithValue("@CourseTopicId", Course.CourseTopicId);
            cmd.Parameters.AddWithValue("@CourseId", Course.CourseId);
            cmd.Parameters.AddWithValue("@TopicId", Course.TopicId);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void DeleteCourseTopic(int Id)
        {
            con.Open();
            cmd = new SqlCommand("sp_CourseTopics", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "delete");
            cmd.Parameters.AddWithValue("@CourseTopicId", 0);
            cmd.Parameters.AddWithValue("@CourseId", 0);
            cmd.Parameters.AddWithValue("@TopicId", 0);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public List<CourseTopicModel> GetAllCourseTopics()
        {
            List<CourseTopicModel> lst = new List<CourseTopicModel>();
            con.Open();
            cmd = new SqlCommand("sp_FetchCourseTopics", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CourseTopicId", 0);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lst.Add(new CourseTopicModel
                {
                    CourseTopicId = Convert.ToInt32(dr["CourseTopicId"].ToString()),
                    CourseId = Convert.ToInt32(dr["CourseId"].ToString()),
                    CourseName = dr["CourseName"].ToString(),
                    CourseCode = Convert.ToInt32(dr["CourseCode"].ToString()),
                    TopicId = Convert.ToInt32(dr["TopicId"].ToString()),
                    TopicName = dr["TopicName"].ToString()
                });
            }
            dr.Close();
            con.Close();
            return lst;
        }

        public CourseTopicModel GetCourseTopicById(int Id)
        {
            CourseTopicModel cf = null;
            con.Open();
            cmd = new SqlCommand("sp_FetchCourseTopics", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CourseTopicId", Id);
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                cf = new CourseTopicModel()
                {
                    CourseTopicId = Convert.ToInt32(dr["CourseTopicId"].ToString()),
                    CourseId = Convert.ToInt32(dr["CourseId"].ToString()),
                    CourseName = dr["CourseName"].ToString(),
                    CourseCode = Convert.ToInt32(dr["CourseCode"].ToString()),
                    TopicId = Convert.ToInt32(dr["TopicId"].ToString()),
                    TopicName = dr["TopicName"].ToString()

                };
            }
            dr.Close();
            con.Close();
            return cf;
        }

        public void RestoreCourseTopic(int Id)
        {
            con.Open();
            cmd = new SqlCommand("sp_CourseTopics", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "restore");
            cmd.Parameters.AddWithValue("@CourseTopicId", Id);
            cmd.Parameters.AddWithValue("@CourseId", 0);
            cmd.Parameters.AddWithValue("@TopicId", 0);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void UpdateCourseTopic(CourseTopicModel Course)
        {
            con.Open();
            cmd = new SqlCommand("sp_CourseTopics", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "update");
            cmd.Parameters.AddWithValue("@CourseTopicId", Course.CourseTopicId);
            cmd.Parameters.AddWithValue("@CourseId", Course.CourseId);
            cmd.Parameters.AddWithValue("@TopicId", Course.TopicId);
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}
