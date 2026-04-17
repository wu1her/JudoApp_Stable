using JudoApp.Auth;
using JudoApp.Certificates;
using JudoApp.Groups;
using JudoApp.Participants;
using JudoApp.Tatami;
using JudoApp.Users;
using System.Windows;

namespace JudoApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            Loaded += MainWindow_Loaded;

            btnParticipants.Click += BtnParticipants_Click;
            btnGroups.Click += BtnGroups_Click;
            btnTatami.Click += BtnTatami_Click;
            btnCompetition.Click += BtnCompetition_Click;
            btnControl.Click += BtnControl_Click;
            btnCertificates.Click += BtnCertificates_Click;
            btnUsers.Click += BtnUsers_Click;
            btnLogout.Click += BtnLogout_Click;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (!SessionManager.IsLoggedIn)
            {
                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();
                Close();
                return;
            }

            tbUserInfo.Text = "Пользователь: " + SessionManager.CurrentUser.Username +
                              " | Роль: " + SessionManager.CurrentUser.Role;

            ApplyAccessRules();
        }

        private void ApplyAccessRules()
        {
            UserRole role = SessionManager.CurrentUser.Role;

            btnParticipants.Visibility = Visibility.Visible;
            btnGroups.Visibility = Visibility.Visible;
            btnTatami.Visibility = Visibility.Visible;

            btnCompetition.Visibility =
                (role == UserRole.Judge || role == UserRole.Admin)
                ? Visibility.Visible
                : Visibility.Collapsed;

            btnControl.Visibility =
                (role == UserRole.Judge || role == UserRole.Admin)
                ? Visibility.Visible
                : Visibility.Collapsed;

            btnCertificates.Visibility =
                (role == UserRole.Judge || role == UserRole.Admin)
                ? Visibility.Visible
                : Visibility.Collapsed;

            btnUsers.Visibility =
                role == UserRole.Admin
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void BtnParticipants_Click(object sender, RoutedEventArgs e)
        {
            if (!AccessHelper.EnsureAccess(AccessHelper.HasParticipantsAccess()))
                return;

            ParticipantsWindow window = new ParticipantsWindow();
            window.Show();
            Close();
        }

        private void BtnGroups_Click(object sender, RoutedEventArgs e)
        {
            if (!AccessHelper.EnsureAccess(AccessHelper.HasGroupsAccess()))
                return;

            GroupsWindow window = new GroupsWindow();
            window.Show();
            Close();
        }

        private void BtnTatami_Click(object sender, RoutedEventArgs e)
        {
            if (!AccessHelper.EnsureAccess(AccessHelper.HasTatamiAccess()))
                return;

            TatamiWindow window = new TatamiWindow();
            window.Show();
            Close();
        }

        private void BtnCompetition_Click(object sender, RoutedEventArgs e)
        {
            if (!AccessHelper.EnsureAccess(AccessHelper.HasCompetitionAccess()))
                return;

            CompetitionWindow window = new CompetitionWindow();
            window.Show();
            Close();
        }

        private void BtnControl_Click(object sender, RoutedEventArgs e)
        {
            if (!AccessHelper.EnsureAccess(AccessHelper.HasControlAccess()))
                return;

            ControlWindow window = new ControlWindow();
            window.Show();
            Close();
        }

        private void BtnCertificates_Click(object sender, RoutedEventArgs e)
        {
            if (!AccessHelper.EnsureAccess(AccessHelper.HasCertificatesAccess()))
                return;

            CertificatesWindow window = new CertificatesWindow();
            window.Show();
            Close();
        }

        private void BtnUsers_Click(object sender, RoutedEventArgs e)
        {
            if (!AccessHelper.EnsureAccess(AccessHelper.HasUsersAccess()))
                return;

            UsersWindow window = new UsersWindow();
            window.Show();
            Close();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            SessionManager.Logout();

            LoginWindow window = new LoginWindow();
            window.Show();
            Close();
        }
    }
}