
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace featureCrudSkill.Models
{
    public class DBLayer
    {
        string constr = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        // Insert, Update, Delete
        public int AddDeleteUpdate(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    con.Open();

                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Get Data
        public DataTable GetData(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    return dt;
                }
            }
        }
    }
}
