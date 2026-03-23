using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternshipTrackerSystem
{
    public static class AdminDatabaseConnection
    {
        private const string V = "Data Source=SUHAYB-ENVY/SQLEXPRESS;Initial Catalog=InternshipDB;Integrated Security=True;";

        public static SqlConnection GetConnection()
        {
            // Replace with your server/database info when you integrate SQL Server
            string connStr = V;
            return new SqlConnection(connStr);
        }
    }
}