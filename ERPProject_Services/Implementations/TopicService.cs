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
    public class TopicService : ITopicService
    {
        SqlConnection con = new SqlConnection(ConnectionString.Connection);
        SqlCommand cmd;
        SqlDataReader dr;
        public void AddTopic(TopicModel Topic)
        {
            con.Open();
            cmd = new SqlCommand("sp_Topics", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action ", "insert");
            cmd.Parameters.AddWithValue("@TopicId", Topic.TopicId);
            cmd.Parameters.AddWithValue("@TopicName", Topic.TopicName);
            cmd.Parameters.AddWithValue("@Description", Topic.Description);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void DeleteTopic(int TopicId)
        {
            con.Open();
            cmd = new SqlCommand("sp_Topics", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "delete");
            cmd.Parameters.AddWithValue("@TopicId", TopicId);
            cmd.Parameters.AddWithValue("@TopicName", "");
            cmd.Parameters.AddWithValue("@Description", "");
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public List<TopicModel> GetAllTopic()
        {
            List<TopicModel> lst = new List<TopicModel>();
            con.Open();
            cmd = new SqlCommand("sp_FetchTopic", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TopicId", DBNull.Value);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lst.Add(new TopicModel
                {
                    TopicId = Convert.ToInt32(dr["TopicId"].ToString()),
                    TopicName = dr["TopicName"].ToString(),
                    Description = dr["TopicDescription"].ToString(),

                });
            }
            dr.Close();
            con.Close();
            return lst;
        }

        public TopicModel GetTopicById(int TopicId)
        {
            TopicModel t = null;
            con.Open();
            cmd = new SqlCommand("sp_FetchTopic", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TopicId", TopicId);
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                t = new TopicModel()
                {
                    TopicId = Convert.ToInt32(dr["TopicId"].ToString()),
                    TopicName = dr["TopicName"].ToString(),
                    Description = dr["TopicDescription"].ToString(),

                };
            }
            dr.Close();
            con.Close();
            return t;
        }

        public void RestoreTopic(int TopicId)
        {
            con.Open();
            cmd = new SqlCommand("sp_Topics", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "restore");
            cmd.Parameters.AddWithValue("@TopicId", TopicId);
            cmd.Parameters.AddWithValue("@TopicName", "");
            cmd.Parameters.AddWithValue("@Description", "");
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void UpdateTopic(TopicModel Topic)
        {
            con.Open();
            cmd = new SqlCommand("sp_Topics", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "update");
            cmd.Parameters.AddWithValue("@TopicId", Topic.TopicId);
            cmd.Parameters.AddWithValue("@TopicName", Topic.TopicName);
            cmd.Parameters.AddWithValue("@Description", Topic.Description);
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}
