using System;

namespace ClinicSystem.Models
{
    public class User
    {
        public int    UserId   { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Role     { get; set; }
        public bool   IsActive { get; set; }
    }

    public class Patient
    {
        public int    PatientId  { get; set; }
        public string FirstName  { get; set; }
        public string LastName   { get; set; }
        public DateTime? Birthdate { get; set; }
        public string Gender     { get; set; }
        public string Address    { get; set; }
        public string ContactNo  { get; set; }
        public string Email      { get; set; }

        public string FullName => $"{FirstName} {LastName}";
        public override string ToString() => FullName;
    }

    public class Doctor
    {
        public int    DoctorId       { get; set; }
        public string FirstName      { get; set; }
        public string LastName       { get; set; }
        public string Specialization { get; set; }
        public string ContactNo      { get; set; }
        public string Email          { get; set; }
        public string Schedule       { get; set; }
        public bool   IsActive       { get; set; }

        public string FullName => $"Dr. {FirstName} {LastName}";
        public override string ToString() => FullName;
    }

    public class Appointment
    {
        public int      AppointmentId { get; set; }
        public int      PatientId     { get; set; }
        public int      DoctorId      { get; set; }
        public DateTime ApptDate      { get; set; }
        public TimeSpan ApptTime      { get; set; }
        public string   Reason        { get; set; }
        public string   Status        { get; set; }   // Pending / Done / Cancelled
        public string   Notes         { get; set; }

        // Joined display fields
        public string PatientName { get; set; }
        public string DoctorName  { get; set; }
    }

    public class Billing
    {
        public int      BillId          { get; set; }
        public int      AppointmentId   { get; set; }
        public decimal  ConsultationFee { get; set; }
        public decimal  OtherCharges    { get; set; }
        public decimal  Discount        { get; set; }
        public decimal  TotalAmount     { get; set; }
        public string   PaymentStatus   { get; set; }  // Unpaid / Paid
        public DateTime? PaymentDate    { get; set; }
        public string   Remarks         { get; set; }

        // Joined display fields
        public string PatientName { get; set; }
        public string DoctorName  { get; set; }
        public DateTime ApptDate  { get; set; }
    }
}
