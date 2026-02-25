using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core_ProjectServices.Interface;
using ERPProject_Model;
using ERPProject_Services.Interfaces;
using Microsoft.Data.SqlClient;

namespace Core_ProjectServices.Implementation
{
    public class TopicContentService : ITopicContentService
    {
        SqlConnection con = new SqlConnection(ConnectionString.Connection);
        SqlCommand cmd;
        SqlDataReader dr;
        public void AddTopicContent(TopicContentModel topiccontent)
        {
            con.Open();
            cmd = new SqlCommand("sp_TopicContents", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "insert");
            cmd.Parameters.AddWithValue("@ContentId", topiccontent.ContentId);
            cmd.Parameters.AddWithValue("@ContentName", topiccontent.ContentName);
            cmd.Parameters.AddWithValue("@TopicId", topiccontent.TopicId);
            cmd.Parameters.AddWithValue("@Description", topiccontent.Description);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void DeleteTopicContent(int ContentId)
        {
            con.Open();
            cmd = new SqlCommand("sp_TopicContents", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "Delete");
            cmd.Parameters.AddWithValue("@ContentId", ContentId);
            cmd.Parameters.AddWithValue("@ContentName", DBNull.Value);
            cmd.Parameters.AddWithValue("@TopicId", DBNull.Value);
            cmd.Parameters.AddWithValue("@Description", DBNull.Value);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public List<TopicContentModel> GetAllTopicContent()
        {
            List<TopicContentModel> lst = new List<TopicContentModel>();
            con.Open();
            cmd = new SqlCommand("sp_FetchTopiContent", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ContentId", DBNull.Value);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lst.Add(new TopicContentModel
                {
                    ContentId = Convert.ToInt32(dr["ContentId"]),
                    ContentName = dr["ContentName"].ToString(),
                    TopicId = Convert.ToInt32(dr["TopicId"]),
                    TopicName = dr["TopicName"].ToString(),
                    Description = dr["ContentDescription"].ToString(),
                });
            }
            dr.Close();
            con.Close();
            return lst;
        }


        public TopicContentModel GetTopicContentById(int ContentId)
        {
            TopicContentModel tcmodel = null;
            con.Open();
            cmd = new SqlCommand("sp_FetchTopiContent", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ContentId", ContentId);
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                tcmodel = new TopicContentModel
                {
                    ContentId = Convert.ToInt32(dr["ContentId"]),
                    ContentName = dr["ContentName"].ToString(),
                    TopicId = Convert.ToInt32(dr["TopicId"]),
                    TopicName = dr["TopicName"].ToString(),
                    Description = dr["ContentDescription"].ToString(),

                };
            }
            dr.Close();
            con.Close();
            return tcmodel;
        }

        public void RestoreTopicContent(int ContentId)
        {
            con.Open();
            cmd = new SqlCommand("sp_TopicContents", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "Restore");
            cmd.Parameters.AddWithValue("@ContentId", ContentId);
            cmd.Parameters.AddWithValue("@ContentName", DBNull.Value);
            cmd.Parameters.AddWithValue("@TopicId", DBNull.Value);
            cmd.Parameters.AddWithValue("@Description", DBNull.Value);
            cmd.ExecuteNonQuery();
            con.Close();

        }

        public void UpdateTopicContent(TopicContentModel topiccontent)
        {
            con.Open();
            cmd = new SqlCommand("sp_TopicContents", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "update");
            cmd.Parameters.AddWithValue("@ContentId", topiccontent.ContentId);
            cmd.Parameters.AddWithValue("@ContentName", topiccontent.ContentName);
            cmd.Parameters.AddWithValue("@TopicId", topiccontent.TopicId);
            cmd.Parameters.AddWithValue("@Description", topiccontent.Description);
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}