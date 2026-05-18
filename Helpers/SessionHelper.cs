namespace ClinicSystem.Helpers
{
    public static class SessionHelper
    {
        public static int    UserId   { get; set; }
        public static string Username { get; set; }
        public static string FullName { get; set; }
        public static string Role     { get; set; }   // "Admin" or "Receptionist"

        public static bool IsAdmin => Role == "Admin";

        public static void Clear()
        {
            UserId   = 0;
            Username = null;
            FullName = null;
            Role     = null;
        }
    }
}
