using System;
using MySql.Data.MySqlClient;
using ClinicSystem.Helpers;

namespace ClinicSystem.Helpers
{
    public static class NotificationHelper
    {
        public static void AddNotification(string message, string type)
        {
            using (var conn = DBHelper.GetConnection())
            {
                string query = "INSERT INTO notifications (message, type, created_at) VALUES (@msg, @type, NOW())";
                var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@msg", message);
                cmd.Parameters.AddWithValue("@type", type);
                cmd.ExecuteNonQuery();
            }
        }

        public static int GetUnreadCount()
        {
            using (var conn = DBHelper.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM notifications WHERE is_read = 0";
                var cmd = new MySqlCommand(query, conn);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static void MarkAllRead()
        {
            using (var conn = DBHelper.GetConnection())
            {
                string query = "UPDATE notifications SET is_read = 1";
                var cmd = new MySqlCommand(query, conn);
                cmd.ExecuteNonQuery();
            }
        }
    }
}