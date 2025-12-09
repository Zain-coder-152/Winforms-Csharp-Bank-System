using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;

namespace database_project
{
    public class AuditHelper
    {
        public static void LogAction(string user, string action, string description)
        {
            string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "INSERT INTO AuditLog (UserName, ActionType, Description) VALUES (@user, @action, @desc)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@user", user);
                cmd.Parameters.AddWithValue("@action", action);
                cmd.Parameters.AddWithValue("@desc", description);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
