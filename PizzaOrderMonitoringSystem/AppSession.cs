namespace PizzaOrderMonitoringSystem
{
    public sealed class AppSession
    {
        public AppSession(int userId, string username, string role)
        {
            UserId = userId;
            Username = username;
            Role = role;
        }

        public int UserId { get; private set; }

        public string Username { get; private set; }

        public string Role { get; private set; }

        public bool IsAdmin
        {
            get { return Role == UserRole.Admin; }
        }
    }

    public static class UserRole
    {
        public const string Admin = "Admin";
        public const string Staff = "Staff";
    }
}
