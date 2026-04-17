using System.Windows;

namespace JudoApp
{
    public static class AccessHelper
    {
        public static bool EnsureAccess(bool allowed)
        {
            if (allowed)
                return true;

            MessageBox.Show("У вас нет доступа к этому разделу.",
                "Доступ запрещён",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return false;
        }

        public static bool HasParticipantsAccess()
        {
            if (!SessionManager.IsLoggedIn || SessionManager.CurrentUser == null)
                return false;

            return SessionManager.CurrentUser.Role == UserRole.Admin ||
                   SessionManager.CurrentUser.Role == UserRole.Judge;
        }

        public static bool HasGroupsAccess()
        {
            if (!SessionManager.IsLoggedIn || SessionManager.CurrentUser == null)
                return false;

            return SessionManager.CurrentUser.Role == UserRole.Admin ||
                   SessionManager.CurrentUser.Role == UserRole.Judge;
        }

        public static bool HasTatamiAccess()
        {
            if (!SessionManager.IsLoggedIn || SessionManager.CurrentUser == null)
                return false;

            return SessionManager.CurrentUser.Role == UserRole.Admin ||
                   SessionManager.CurrentUser.Role == UserRole.Judge;
        }

        public static bool HasCertificatesAccess()
        {
            if (!SessionManager.IsLoggedIn || SessionManager.CurrentUser == null)
                return false;

            return SessionManager.CurrentUser.Role == UserRole.Admin ||
                   SessionManager.CurrentUser.Role == UserRole.Judge;
        }

        public static bool HasCompetitionAccess()
        {
            if (!SessionManager.IsLoggedIn || SessionManager.CurrentUser == null)
                return false;

            return SessionManager.CurrentUser.Role == UserRole.Admin ||
                   SessionManager.CurrentUser.Role == UserRole.Judge;
        }

        public static bool HasControlAccess()
        {
            if (!SessionManager.IsLoggedIn || SessionManager.CurrentUser == null)
                return false;

            return SessionManager.CurrentUser.Role == UserRole.Admin ||
                   SessionManager.CurrentUser.Role == UserRole.Judge;
        }

        public static bool HasUsersAccess()
        {
            if (!SessionManager.IsLoggedIn || SessionManager.CurrentUser == null)
                return false;

            return SessionManager.CurrentUser.Role == UserRole.Admin;
        }
    }
}