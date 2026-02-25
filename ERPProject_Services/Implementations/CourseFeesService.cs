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
    public class CourseFeesService : ICourseFeesService
    {
        SqlConnection con = new SqlConnection(ConnectionString.Connection);
        SqlCommand cmd;
        SqlDataReader dr;
        public void AddCourseFees(CourseFeesModel cf)
        {
            con.Open();
            cmd = new SqlCommand("sp_CourseFees",con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "insert");
            cmd.Parameters.AddWithValue("@FeesId", cf.FeesId);
            cmd.Parameters.AddWithValue("@CourseId", cf.CourseId);
            cmd.Parameters.AddWithValue("@FeesMode", cf.FeesMode);
            cmd.Parameters.AddWithValue("@FeesAmount", cf.FeesAmount);
            cmd.Parameters.AddWithValue("@Gst", cf.Gst);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void DeleteCourseFees(int id)
        {
            con.Open();
            cmd = new SqlCommand("sp_CourseFees", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "delete");
            cmd.Parameters.AddWithValue("@FeesId", id);
            cmd.Parameters.AddWithValue("@CourseId", 0);
            cmd.Parameters.AddWithValue("@FeesMode", "");
            cmd.Parameters.AddWithValue("@FeesAmount", 0);
            cmd.Parameters.AddWithValue("@Gst", 0);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public List<CourseFeesModel> GetAllCourseFees()
        {
            List<CourseFeesModel> lst = new List<CourseFeesModel>();
            con.Open();
            cmd = new SqlCommand("sp_FetchCourseFees", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FeesId", 0);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lst.Add(new CourseFeesModel
                {
                    FeesId = Convert.ToInt32(dr["FeesId"].ToString()),
                    CourseId = Convert.ToInt32(dr["CourseId"].ToString()),
                    CourseName = dr["CourseName"].ToString(),
                    CourseCode = Convert.ToInt32(dr["CourseCode"].ToString()),
                    Description = dr["Description"].ToString(),
                    FeesMode = dr["FeesMode"].ToString(),
                    FeesAmount = (float)Convert.ToDouble(dr["FeesAmount"].ToString()),
                    Gst = (float)Convert.ToDouble(dr["Gst"].ToString())
                });
            }
            dr.Close();
            con.Close();
            return lst;
        }

        public CourseFeesModel GetCourseFeesById(int id)
        {
            CourseFeesModel cf = null;
            con.Open();
            cmd = new SqlCommand("sp_FetchCourseFees", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FeesId", id);
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                cf = new CourseFeesModel()
                {
                    FeesId = Convert.ToInt32(dr["FeesId"].ToString()),
                    CourseId = Convert.ToInt32(dr["CourseId"].ToString()),
                    CourseName = dr["CourseName"].ToString(),
                    CourseCode = Convert.ToInt32(dr["CourseCode"].ToString()),
                    Description = dr["Description"].ToString(),
                    FeesMode = dr["FeesMode"].ToString(),
                    FeesAmount = (float)Convert.ToDouble(dr["FeesAmount"].ToString()),
                    Gst = (float)Convert.ToDouble(dr["Gst"].ToString())
                };
            }
            dr.Close();
            con.Close();
            return cf;
        }

        public void RestoreCourseFees(int id)
        {
            con.Open();
            cmd = new SqlCommand("sp_CourseFees",con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "restore");
            cmd.Parameters.AddWithValue("@FeesId", id);
            cmd.Parameters.AddWithValue("@CourseId", 0);
            cmd.Parameters.AddWithValue("@FeesMode", "");
            cmd.Parameters.AddWithValue("@FeesAmount", 0);
            cmd.Parameters.AddWithValue("@Gst", 0);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void UpdateCourseFees(CourseFeesModel cf)
        {
            con.Open();
            cmd = new SqlCommand("sp_CourseFees", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "update");
            cmd.Parameters.AddWithValue("@FeesId", cf.FeesId);
            cmd.Parameters.AddWithValue("@CourseId", cf.CourseId);
            cmd.Parameters.AddWithValue("@FeesMode", cf.FeesMode);
            cmd.Parameters.AddWithValue("@FeesAmount", cf.FeesAmount);
            cmd.Parameters.AddWithValue("@Gst", cf.Gst);
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}
