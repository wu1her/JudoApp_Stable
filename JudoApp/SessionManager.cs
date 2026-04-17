namespace JudoApp
{
    public static class SessionManager
    {
        public static CurrentUser CurrentUser { get; set; }

        public static bool IsLoggedIn
        {
            get { return CurrentUser != null; }
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}