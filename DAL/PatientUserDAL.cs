using ClinicSystem.Helpers;
using ClinicSystem.Models;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace ClinicSystem.DAL
{
    // ─────────────────────────────────────────────
    //  USER DAL  (Member 1)
    // ─────────────────────────────────────────────
    public static class UserDAL
    {
        public static User Login(string username, string password)
        {
            using var conn = DBHelper.GetConnection();
            string sql = "SELECT * FROM users WHERE username=@u AND password=@p AND is_active=1";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);
            using var rdr = cmd.ExecuteReader();
            if (rdr.Read())
                return new User
                {
                    UserId   = rdr.GetInt32("user_id"),
                    Username = rdr.GetString("username"),
                    FullName = rdr.GetString("full_name"),
                    Role     = rdr.GetString("role")
                };
            return null;
        }

        public static List<User> GetAll()
        {
            var list = new List<User>();
            using var conn = DBHelper.GetConnection();
            string sql = "SELECT * FROM users ORDER BY full_name";
            using var cmd = new MySqlCommand(sql, conn);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(new User
                {
                    UserId   = rdr.GetInt32("user_id"),
                    Username = rdr.GetString("username"),
                    FullName = rdr.GetString("full_name"),
                    Role     = rdr.GetString("role"),
                    IsActive = rdr.GetBoolean("is_active")
                });
            return list;
        }

        public static void Add(User u)
        {
            using var conn = DBHelper.GetConnection();
            string sql = "INSERT INTO users(username,password,full_name,role) VALUES(@u,@p,@f,@r)";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", u.Username);
            cmd.Parameters.AddWithValue("@p", u.Password);
            cmd.Parameters.AddWithValue("@f", u.FullName);
            cmd.Parameters.AddWithValue("@r", u.Role);
            cmd.ExecuteNonQuery();
        }

        public static void Update(User u)
        {
            using var conn = DBHelper.GetConnection();
            string sql = "UPDATE users SET full_name=@f,role=@r,is_active=@a WHERE user_id=@id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@f",  u.FullName);
            cmd.Parameters.AddWithValue("@r",  u.Role);
            cmd.Parameters.AddWithValue("@a",  u.IsActive);
            cmd.Parameters.AddWithValue("@id", u.UserId);
            cmd.ExecuteNonQuery();
        }

        public static void Delete(int userId)
        {
            using var conn = DBHelper.GetConnection();
            string sql = "UPDATE users SET is_active=0 WHERE user_id=@id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }
    }

    // ─────────────────────────────────────────────
    //  PATIENT DAL  (Member 1)
    // ─────────────────────────────────────────────
    public static class PatientDAL
    {
        public static List<Patient> GetAll(string search = "")
        {
            var list = new List<Patient>();
            using var conn = DBHelper.GetConnection();
            string sql = @"SELECT * FROM patients
                           WHERE CONCAT(first_name,' ',last_name) LIKE @s
                           ORDER BY last_name, first_name";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@s", $"%{search}%");
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(MapPatient(rdr));
            return list;
        }

        public static Patient GetById(int id)
        {
            using var conn = DBHelper.GetConnection();
            string sql = "SELECT * FROM patients WHERE patient_id=@id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var rdr = cmd.ExecuteReader();
            return rdr.Read() ? MapPatient(rdr) : null;
        }

        public static void Add(Patient p)
        {
            using var conn = DBHelper.GetConnection();
            string sql = @"INSERT INTO patients(first_name,last_name,birthdate,gender,address,contact_no,email)
                           VALUES(@fn,@ln,@bd,@g,@a,@c,@e)";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@fn", p.FirstName);
            cmd.Parameters.AddWithValue("@ln", p.LastName);
            cmd.Parameters.AddWithValue("@bd", (object)p.Birthdate ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@g",  p.Gender);
            cmd.Parameters.AddWithValue("@a",  p.Address);
            cmd.Parameters.AddWithValue("@c",  p.ContactNo);
            cmd.Parameters.AddWithValue("@e",  p.Email);
            cmd.ExecuteNonQuery();
        }

        public static void Update(Patient p)
        {
            using var conn = DBHelper.GetConnection();
            string sql = @"UPDATE patients SET first_name=@fn,last_name=@ln,birthdate=@bd,
                           gender=@g,address=@a,contact_no=@c,email=@e WHERE patient_id=@id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@fn", p.FirstName);
            cmd.Parameters.AddWithValue("@ln", p.LastName);
            cmd.Parameters.AddWithValue("@bd", (object)p.Birthdate ?? System.DBNull.Value);
            cmd.Parameters.AddWithValue("@g",  p.Gender);
            cmd.Parameters.AddWithValue("@a",  p.Address);
            cmd.Parameters.AddWithValue("@c",  p.ContactNo);
            cmd.Parameters.AddWithValue("@e",  p.Email);
            cmd.Parameters.AddWithValue("@id", p.PatientId);
            cmd.ExecuteNonQuery();
        }

        public static void Delete(int id)
        {
            using var conn = DBHelper.GetConnection();
            string sql = "DELETE FROM patients WHERE patient_id=@id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        private static Patient MapPatient(MySqlDataReader rdr) => new Patient
        {
            PatientId = rdr.GetInt32("patient_id"),
            FirstName = rdr.GetString("first_name"),
            LastName  = rdr.GetString("last_name"),
            Birthdate = rdr.IsDBNull(rdr.GetOrdinal("birthdate")) ? (DateTime?)null : rdr.GetDateTime("birthdate"),
            Gender    = rdr.IsDBNull(rdr.GetOrdinal("gender"))    ? "" : rdr.GetString("gender"),
            Address   = rdr.IsDBNull(rdr.GetOrdinal("address"))   ? "" : rdr.GetString("address"),
            ContactNo = rdr.IsDBNull(rdr.GetOrdinal("contact_no"))? "" : rdr.GetString("contact_no"),
            Email     = rdr.IsDBNull(rdr.GetOrdinal("email"))     ? "" : rdr.GetString("email"),
        };
    }
}
