namespace ClinicSystem.Helpers
{
    public static class SessionHelper
    {
        public static int UserId { get; set; }
        public static int DoctorId { get; set; }   // ← doctor_id from doctors table
        public static string Username { get; set; }
        public static string FullName { get; set; }
        public static string Role { get; set; }   // "Admin", "Receptionist", or "Doctor"
        public static bool IsAdmin => Role == "Admin";

        public static void Clear()
        {
            UserId = 0;
            DoctorId = 0;
            Username = null;
            FullName = null;
            Role = null;
        }
    }
}           