using System.Data;
using System.Data.SQLite;
using System.Collections.Generic;

namespace SmartLibraryManagementSystem
{
    public class DatabaseHelper
    {
        private string connectionString = "Data Source=LibraryDB.db;Version=3;";

        private SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        // For INSERT / UPDATE / DELETE
        public void ExecuteNonQuery(string query, Dictionary<string, object> parameters = null)
        {
            using (SQLiteConnection con = GetConnection())
            {
                con.Open();
                using (SQLiteCommand cmd = new SQLiteCommand(query, con))
                {
                    if (parameters != null)
                        foreach (var p in parameters)
                            cmd.Parameters.AddWithValue(p.Key, p.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // For SELECT
        public DataTable ExecuteQuery(string query, Dictionary<string, object> parameters = null)
        {
            DataTable dt = new DataTable();

            using (SQLiteConnection con = GetConnection())
            {
                con.Open();
                using (SQLiteCommand cmd = new SQLiteCommand(query, con))
                {
                    if (parameters != null)
                        foreach (var p in parameters)
                            cmd.Parameters.AddWithValue(p.Key, p.Value);

                    using (SQLiteDataAdapter da = new SQLiteDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }
    }
}