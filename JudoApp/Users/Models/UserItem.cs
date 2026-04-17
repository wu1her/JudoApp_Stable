using JudoApp;

namespace JudoApp.Users
{
    public class UserItem
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public UserRole Role { get; set; }
        public bool IsActive { get; set; }
    }
}