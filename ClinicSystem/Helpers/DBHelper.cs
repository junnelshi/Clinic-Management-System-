using MySql.Data.MySqlClient;
using System;

namespace ClinicSystem.Helpers
{
    public static class DBHelper
    {
        // ✏️  Change server/user/password to match your MySQL setup
        private const string ConnStr =
            "Server=localhost;Port=3306;Database=clinic_db;Uid=root;Pwd=;";

        public static MySqlConnection GetConnection()
        {
            var conn = new MySqlConnection(ConnStr);
            conn.Open();
            return conn;
        }
    }
}
