using System;
using System.Windows;

namespace JudoApp.Auth
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();

            Loaded += LoginWindow_Loaded;
            btnLogin.Click += BtnLogin_Click;
            btnGuestQuickLogin.Click += BtnGuestQuickLogin_Click;
            btnRegister.Click += BtnRegister_Click;
            btnChangePassword.Click += BtnChangePassword_Click;
        }

        private void LoginWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                DatabaseHelper.EnsureAuthSchema();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось подготовить таблицу пользователей.\n\n" + ex.Message,
                    "Ошибка БД",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = tbUsername.Text.Trim();
            string password = pbPassword.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                CurrentUser user = DatabaseHelper.Authenticate(username, password);

                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль.", "Ошибка входа",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                SessionManager.CurrentUser = user;

                MainWindow window = new MainWindow();
                window.Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при авторизации.\n\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnGuestQuickLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                CurrentUser user = DatabaseHelper.Authenticate("guest", "guest123");

                if (user == null)
                {
                    MessageBox.Show("Не найден тестовый гость.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                SessionManager.CurrentUser = user;

                MainWindow window = new MainWindow();
                window.Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при входе гостя.\n\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow window = new RegisterWindow();
            window.Show();
            Close();
        }

        private void BtnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            string username = tbUsername.Text.Trim();
            string oldPassword = pbPassword.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(oldPassword))
            {
                MessageBox.Show("Чтобы сменить пароль, сначала введите текущий логин и пароль.",
                    "Смена пароля", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                CurrentUser user = DatabaseHelper.Authenticate(username, oldPassword);

                if (user == null)
                {
                    MessageBox.Show("Текущий логин или пароль неверны.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                ChangePasswordWindow changePasswordWindow = new ChangePasswordWindow();
                bool? result = changePasswordWindow.ShowDialog();

                if (result != true)
                    return;

                DatabaseHelper.ChangePassword(user.UserId, changePasswordWindow.NewPassword);

                MessageBox.Show("Пароль успешно изменён.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при смене пароля.\n\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}