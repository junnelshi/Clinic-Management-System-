using System;
using System.ComponentModel;

namespace ClinicSystem.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public int DoctorId { get; set; }  // ← ADDED: carries doctor_id through to session
    }

    public class Patient
    {
        public int PatientId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? Birthdate { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public string ContactNo { get; set; }
        public string Email { get; set; }

        [Browsable(false)]
        public string FullName => $"{FirstName} {LastName}";
        public override string ToString() => FullName;
    }

    public class Doctor
    {
        public int DoctorId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Specialization { get; set; }
        public string ContactNo { get; set; }
        public string Email { get; set; }
        public string Schedule { get; set; }
        public bool IsActive { get; set; }

        [Browsable(false)]
        public string FullName => $"Dr. {FirstName} {LastName}";
        public override string ToString() => FullName;
    }

    public class Appointment
    {
        public int AppointmentId { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime ApptDate { get; set; }
        public TimeSpan ApptTime { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }

        // Joined display fields
        public string PatientName { get; set; }
        public string DoctorName { get; set; }

        [Browsable(false)]
        public string AppointmentDisplay =>
            $"{ApptDate:MM/dd/yyyy}  {ApptTime:hh\\:mm}  |  {PatientName}  |  {Reason}";
    }

    public class Billing
    {
        public int BillId { get; set; }
        public int AppointmentId { get; set; }
        public decimal ConsultationFee { get; set; }
        public decimal OtherCharges { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string Remarks { get; set; }

        // Joined display fields
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        public DateTime ApptDate { get; set; }
    }
}