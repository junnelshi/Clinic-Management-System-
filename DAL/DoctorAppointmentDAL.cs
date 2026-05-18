using ClinicSystem.Helpers;
using ClinicSystem.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace ClinicSystem.DAL
{
    // ─────────────────────────────────────────────
    //  DOCTOR DAL  (Member 2)
    // ─────────────────────────────────────────────
    public static class DoctorDAL
    {
        public static List<Doctor> GetAll(string search = "")
        {
            var list = new List<Doctor>();
            using var conn = DBHelper.GetConnection();
            string sql = @"SELECT * FROM doctors
                           WHERE CONCAT(first_name,' ',last_name) LIKE @s
                           ORDER BY last_name, first_name";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@s", $"%{search}%");
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
                list.Add(MapDoctor(rdr));
            return list;
        }

        public static List<Doctor> GetActive()
        {
            var list = new List<Doctor>();
            using var conn = DBHelper.GetConnection();
            string sql = "SELECT * FROM doctors WHERE is_active=1 ORDER BY last_name";
            using var cmd = new MySqlCommand(sql, conn);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read()) list.Add(MapDoctor(rdr));
            return list;
        }

        public static void Add(Doctor d)
        {
            using var conn = DBHelper.GetConnection();
            string sql = @"INSERT INTO doctors(first_name,last_name,specialization,contact_no,email,schedule)
                           VALUES(@fn,@ln,@sp,@c,@e,@sc)";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@fn", d.FirstName);
            cmd.Parameters.AddWithValue("@ln", d.LastName);
            cmd.Parameters.AddWithValue("@sp", d.Specialization);
            cmd.Parameters.AddWithValue("@c",  d.ContactNo);
            cmd.Parameters.AddWithValue("@e",  d.Email);
            cmd.Parameters.AddWithValue("@sc", d.Schedule);
            cmd.ExecuteNonQuery();
        }

        public static void Update(Doctor d)
        {
            using var conn = DBHelper.GetConnection();
            string sql = @"UPDATE doctors SET first_name=@fn,last_name=@ln,specialization=@sp,
                           contact_no=@c,email=@e,schedule=@sc,is_active=@a WHERE doctor_id=@id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@fn", d.FirstName);
            cmd.Parameters.AddWithValue("@ln", d.LastName);
            cmd.Parameters.AddWithValue("@sp", d.Specialization);
            cmd.Parameters.AddWithValue("@c",  d.ContactNo);
            cmd.Parameters.AddWithValue("@e",  d.Email);
            cmd.Parameters.AddWithValue("@sc", d.Schedule);
            cmd.Parameters.AddWithValue("@a",  d.IsActive);
            cmd.Parameters.AddWithValue("@id", d.DoctorId);
            cmd.ExecuteNonQuery();
        }

        public static void Delete(int id)
        {
            using var conn = DBHelper.GetConnection();
            string sql = "UPDATE doctors SET is_active=0 WHERE doctor_id=@id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        private static Doctor MapDoctor(MySqlDataReader rdr) => new Doctor
        {
            DoctorId       = rdr.GetInt32("doctor_id"),
            FirstName      = rdr.GetString("first_name"),
            LastName       = rdr.GetString("last_name"),
            Specialization = rdr.IsDBNull(rdr.GetOrdinal("specialization")) ? "" : rdr.GetString("specialization"),
            ContactNo      = rdr.IsDBNull(rdr.GetOrdinal("contact_no"))     ? "" : rdr.GetString("contact_no"),
            Email          = rdr.IsDBNull(rdr.GetOrdinal("email"))          ? "" : rdr.GetString("email"),
            Schedule       = rdr.IsDBNull(rdr.GetOrdinal("schedule"))       ? "" : rdr.GetString("schedule"),
            IsActive       = rdr.GetBoolean("is_active")
        };
    }

    // ─────────────────────────────────────────────
    //  APPOINTMENT DAL  (Member 2)
    // ─────────────────────────────────────────────
    public static class AppointmentDAL
    {
        public static List<Appointment> GetAll(string search = "", string status = "")
        {
            var list = new List<Appointment>();
            using var conn = DBHelper.GetConnection();
            string sql = @"SELECT a.*, CONCAT(p.first_name,' ',p.last_name) AS patient_name,
                                  CONCAT('Dr. ',d.first_name,' ',d.last_name) AS doctor_name
                           FROM appointments a
                           JOIN patients p ON a.patient_id = p.patient_id
                           JOIN doctors  d ON a.doctor_id  = d.doctor_id
                           WHERE (CONCAT(p.first_name,' ',p.last_name) LIKE @s)
                             AND (@st = '' OR a.status = @st)
                           ORDER BY a.appt_date DESC, a.appt_time DESC";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@s",  $"%{search}%");
            cmd.Parameters.AddWithValue("@st", status);
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read()) list.Add(MapAppointment(rdr));
            return list;
        }

        public static List<Appointment> GetByDate(DateTime date)
        {
            var list = new List<Appointment>();
            using var conn = DBHelper.GetConnection();
            string sql = @"SELECT a.*, CONCAT(p.first_name,' ',p.last_name) AS patient_name,
                                  CONCAT('Dr. ',d.first_name,' ',d.last_name) AS doctor_name
                           FROM appointments a
                           JOIN patients p ON a.patient_id = p.patient_id
                           JOIN doctors  d ON a.doctor_id  = d.doctor_id
                           WHERE a.appt_date = @d ORDER BY a.appt_time";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@d", date.ToString("yyyy-MM-dd"));
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read()) list.Add(MapAppointment(rdr));
            return list;
        }

        public static void Add(Appointment a)
        {
            using var conn = DBHelper.GetConnection();
            string sql = @"INSERT INTO appointments(patient_id,doctor_id,appt_date,appt_time,reason,status,notes)
                           VALUES(@pid,@did,@ad,@at,@r,@s,@n)";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@pid", a.PatientId);
            cmd.Parameters.AddWithValue("@did", a.DoctorId);
            cmd.Parameters.AddWithValue("@ad",  a.ApptDate.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@at",  a.ApptTime.ToString(@"hh\:mm\:ss"));
            cmd.Parameters.AddWithValue("@r",   a.Reason);
            cmd.Parameters.AddWithValue("@s",   a.Status);
            cmd.Parameters.AddWithValue("@n",   a.Notes);
            cmd.ExecuteNonQuery();
        }

        public static void Update(Appointment a)
        {
            using var conn = DBHelper.GetConnection();
            string sql = @"UPDATE appointments SET patient_id=@pid,doctor_id=@did,appt_date=@ad,
                           appt_time=@at,reason=@r,status=@s,notes=@n WHERE appointment_id=@id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@pid", a.PatientId);
            cmd.Parameters.AddWithValue("@did", a.DoctorId);
            cmd.Parameters.AddWithValue("@ad",  a.ApptDate.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@at",  a.ApptTime.ToString(@"hh\:mm\:ss"));
            cmd.Parameters.AddWithValue("@r",   a.Reason);
            cmd.Parameters.AddWithValue("@s",   a.Status);
            cmd.Parameters.AddWithValue("@n",   a.Notes);
            cmd.Parameters.AddWithValue("@id",  a.AppointmentId);
            cmd.ExecuteNonQuery();
        }

        public static void UpdateStatus(int id, string status)
        {
            using var conn = DBHelper.GetConnection();
            string sql = "UPDATE appointments SET status=@s WHERE appointment_id=@id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@s",  status);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public static void Delete(int id)
        {
            using var conn = DBHelper.GetConnection();
            string sql = "DELETE FROM appointments WHERE appointment_id=@id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        private static Appointment MapAppointment(MySqlDataReader rdr) => new Appointment
        {
            AppointmentId = rdr.GetInt32("appointment_id"),
            PatientId     = rdr.GetInt32("patient_id"),
            DoctorId      = rdr.GetInt32("doctor_id"),
            ApptDate      = rdr.GetDateTime("appt_date"),
            ApptTime      = rdr.GetTimeSpan("appt_time"),
            Reason        = rdr.IsDBNull(rdr.GetOrdinal("reason")) ? "" : rdr.GetString("reason"),
            Status        = rdr.GetString("status"),
            Notes         = rdr.IsDBNull(rdr.GetOrdinal("notes"))  ? "" : rdr.GetString("notes"),
            PatientName   = rdr.GetString("patient_name"),
            DoctorName    = rdr.GetString("doctor_name"),
        };
    }
}
