using System.Data.SqlClient;

namespace InternshipTrackerSystem.Helpers
{
    public static class HRDB
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection("Server=SUHAYB-ENVY\\SQLEXPRESS;Database=InternshipDB;Trusted_Connection=True;");

        }
    }
}
