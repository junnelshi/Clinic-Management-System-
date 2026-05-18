using ClinicSystem.Helpers;
using ClinicSystem.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace ClinicSystem.DAL
{
    // ─────────────────────────────────────────────
    //  USER DAL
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
            {
                var user = new User
                {
                    UserId = rdr.GetInt32("user_id"),
                    Username = rdr.GetString("username"),
                    FullName = rdr.GetString("full_name"),
                    Role = rdr.GetString("role")
                };

                // Read doctor_id — may be NULL for non-doctor users
                int doctorIdOrdinal = rdr.GetOrdinal("doctor_id");
                user.DoctorId = rdr.IsDBNull(doctorIdOrdinal)
                    ? 0
                    : rdr.GetInt32(doctorIdOrdinal);

                return user;
            }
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
                    UserId = rdr.GetInt32("user_id"),
                    Username = rdr.GetString("username"),
                    FullName = rdr.GetString("full_name"),
                    Role = rdr.GetString("role"),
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
            cmd.Parameters.AddWithValue("@f", u.FullName);
            cmd.Parameters.AddWithValue("@r", u.Role);
            cmd.Parameters.AddWithValue("@a", u.IsActive);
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
    //  PATIENT DAL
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
            cmd.Parameters.AddWithValue("@bd", (object)p.Birthdate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@g", p.Gender);
            cmd.Parameters.AddWithValue("@a", p.Address);
            cmd.Parameters.AddWithValue("@c", p.ContactNo);
            cmd.Parameters.AddWithValue("@e", p.Email);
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
            cmd.Parameters.AddWithValue("@bd", (object)p.Birthdate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@g", p.Gender);
            cmd.Parameters.AddWithValue("@a", p.Address);
            cmd.Parameters.AddWithValue("@c", p.ContactNo);
            cmd.Parameters.AddWithValue("@e", p.Email);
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

        public static void UpdateStatus(int patientId, string status)
        {
            using var conn = DBHelper.GetConnection();
            string sql = "UPDATE patients SET status=@s WHERE patient_id=@id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@s", status);
            cmd.Parameters.AddWithValue("@id", patientId);
            cmd.ExecuteNonQuery();
        }

        // ── FIX: filters by SessionHelper.DoctorId (doctors.doctor_id),
        //         NOT SessionHelper.UserId (users.user_id).
        //         Also scoped to TODAY only so the queue is always current.
        public static DataTable GetQueueForDoctor()
        {
            using var conn = DBHelper.GetConnection();
            string sql = @"
                SELECT
                    p.patient_id,
                    CONCAT(p.first_name, ' ', p.last_name)  AS 'Patient Name',
                    a.status                                 AS 'Status',
                    a.appt_date                              AS 'Appointment Date',
                    a.appt_time                              AS 'Time',
                    a.reason                                 AS 'Reason'
                FROM appointments a
                JOIN patients p ON a.patient_id = p.patient_id
                WHERE a.doctor_id = @did
                  AND a.appt_date = CURDATE()
                  AND a.status    = 'Pending'
                ORDER BY a.appt_time ASC";

            var adapter = new MySqlDataAdapter(sql, conn);
            // Use DoctorId — the FK into the doctors table, set from users.doctor_id at login
            adapter.SelectCommand.Parameters.AddWithValue("@did", SessionHelper.DoctorId);
            var dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        private static Patient MapPatient(MySqlDataReader rdr) => new Patient
        {
            PatientId = rdr.GetInt32("patient_id"),
            FirstName = rdr.GetString("first_name"),
            LastName = rdr.GetString("last_name"),
            Birthdate = rdr.IsDBNull(rdr.GetOrdinal("birthdate")) ? (DateTime?)null : rdr.GetDateTime("birthdate"),
            Gender = rdr.IsDBNull(rdr.GetOrdinal("gender")) ? "" : rdr.GetString("gender"),
            Address = rdr.IsDBNull(rdr.GetOrdinal("address")) ? "" : rdr.GetString("address"),
            ContactNo = rdr.IsDBNull(rdr.GetOrdinal("contact_no")) ? "" : rdr.GetString("contact_no"),
            Email = rdr.IsDBNull(rdr.GetOrdinal("email")) ? "" : rdr.GetString("email"),
        };
    }
}