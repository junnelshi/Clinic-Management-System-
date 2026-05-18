using ClinicSystem.Helpers;
using ClinicSystem.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace ClinicSystem.DAL
{
    // ─────────────────────────────────────────────
    //  BILLING DAL  (Member 3)
    // ─────────────────────────────────────────────
    public static class BillingDAL
    {
        public static List<Billing> GetAll(string search = "")
        {
            var list = new List<Billing>();
            using var conn = DBHelper.GetConnection();
            string sql = @"SELECT b.*, CONCAT(p.first_name,' ',p.last_name) AS patient_name,
                                  CONCAT('Dr. ',d.first_name,' ',d.last_name) AS doctor_name,
                                  a.appt_date
                           FROM billing b
                           JOIN appointments a ON b.appointment_id = a.appointment_id
                           JOIN patients p ON a.patient_id = p.patient_id
                           JOIN doctors  d ON a.doctor_id  = d.doctor_id
                           WHERE CONCAT(p.first_name,' ',p.last_name) LIKE @s
                           ORDER BY b.created_at DESC";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@s", $"%{search}%");
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read()) list.Add(MapBilling(rdr));
            return list;
        }

        public static Billing GetByAppointmentId(int apptId)
        {
            using var conn = DBHelper.GetConnection();
            string sql = @"SELECT b.*, CONCAT(p.first_name,' ',p.last_name) AS patient_name,
                                  CONCAT('Dr. ',d.first_name,' ',d.last_name) AS doctor_name,
                                  a.appt_date
                           FROM billing b
                           JOIN appointments a ON b.appointment_id = a.appointment_id
                           JOIN patients p ON a.patient_id = p.patient_id
                           JOIN doctors  d ON a.doctor_id  = d.doctor_id
                           WHERE b.appointment_id=@id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", apptId);
            using var rdr = cmd.ExecuteReader();
            return rdr.Read() ? MapBilling(rdr) : null;
        }

        public static Billing GetById(int billId)
        {
            using var conn = DBHelper.GetConnection();
            string sql = @"SELECT b.*, CONCAT(p.first_name,' ',p.last_name) AS patient_name,
                          CONCAT('Dr. ',d.first_name,' ',d.last_name) AS doctor_name,
                          a.appt_date
                   FROM billing b
                   JOIN appointments a ON b.appointment_id = a.appointment_id
                   JOIN patients p ON a.patient_id = p.patient_id
                   JOIN doctors  d ON a.doctor_id  = d.doctor_id
                   WHERE b.bill_id = @id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", billId);
            using var rdr = cmd.ExecuteReader();
            return rdr.Read() ? MapBilling(rdr) : null;
        }

        public static void Add(Billing b)
        {
            using var conn = DBHelper.GetConnection();
            string sql = @"INSERT INTO billing(appointment_id,consultation_fee,other_charges,discount,total_amount,payment_status,remarks)
                           VALUES(@aid,@cf,@oc,@d,@t,@ps,@r)";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@aid", b.AppointmentId);
            cmd.Parameters.AddWithValue("@cf",  b.ConsultationFee);
            cmd.Parameters.AddWithValue("@oc",  b.OtherCharges);
            cmd.Parameters.AddWithValue("@d",   b.Discount);
            cmd.Parameters.AddWithValue("@t",   b.TotalAmount);
            cmd.Parameters.AddWithValue("@ps",  b.PaymentStatus);
            cmd.Parameters.AddWithValue("@r",   b.Remarks);
            cmd.ExecuteNonQuery();
        }

        public static void Update(Billing b)
        {
            using var conn = DBHelper.GetConnection();
            string sql = @"UPDATE billing SET consultation_fee=@cf,other_charges=@oc,discount=@d,
                           total_amount=@t,payment_status=@ps,payment_date=@pd,remarks=@r
                           WHERE bill_id=@id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@cf",  b.ConsultationFee);
            cmd.Parameters.AddWithValue("@oc",  b.OtherCharges);
            cmd.Parameters.AddWithValue("@d",   b.Discount);
            cmd.Parameters.AddWithValue("@t",   b.TotalAmount);
            cmd.Parameters.AddWithValue("@ps",  b.PaymentStatus);
            cmd.Parameters.AddWithValue("@pd",  b.PaymentStatus == "Paid" ? (object)DateTime.Now : DBNull.Value);
            cmd.Parameters.AddWithValue("@r",   b.Remarks);
            cmd.Parameters.AddWithValue("@id",  b.BillId);
            cmd.ExecuteNonQuery();
        }

        // Report: Daily appointments
        public static List<Appointment> GetDailyAppointments(DateTime date)
            => AppointmentDAL.GetByDate(date);

        // Report: Revenue summary by date range
        public static (decimal total, int paid, int unpaid) GetRevenueSummary(DateTime from, DateTime to)
        {
            using var conn = DBHelper.GetConnection();
            string sql = @"SELECT SUM(CASE WHEN payment_status='Paid' THEN total_amount ELSE 0 END) AS total,
                                  SUM(payment_status='Paid')   AS paid_count,
                                  SUM(payment_status='Unpaid') AS unpaid_count
                           FROM billing b
                           JOIN appointments a ON b.appointment_id=a.appointment_id
                           WHERE a.appt_date BETWEEN @f AND @t";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@f", from.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@t", to.ToString("yyyy-MM-dd"));
            using var rdr = cmd.ExecuteReader();
            if (rdr.Read())
                return (rdr.IsDBNull(0) ? 0 : rdr.GetDecimal(0),
                        rdr.IsDBNull(1) ? 0 : rdr.GetInt32(1),
                        rdr.IsDBNull(2) ? 0 : rdr.GetInt32(2));
            return (0, 0, 0);
        }

        private static Billing MapBilling(MySqlDataReader rdr) => new Billing
        {
            BillId          = rdr.GetInt32("bill_id"),
            AppointmentId   = rdr.GetInt32("appointment_id"),
            ConsultationFee = rdr.GetDecimal("consultation_fee"),
            OtherCharges    = rdr.GetDecimal("other_charges"),
            Discount        = rdr.GetDecimal("discount"),
            TotalAmount     = rdr.GetDecimal("total_amount"),
            PaymentStatus   = rdr.GetString("payment_status"),
            PaymentDate     = rdr.IsDBNull(rdr.GetOrdinal("payment_date")) ? (DateTime?)null : rdr.GetDateTime("payment_date"),
            Remarks         = rdr.IsDBNull(rdr.GetOrdinal("remarks")) ? "" : rdr.GetString("remarks"),
            PatientName     = rdr.GetString("patient_name"),
            DoctorName      = rdr.GetString("doctor_name"),
            ApptDate        = rdr.GetDateTime("appt_date"),
        };
    }
}
