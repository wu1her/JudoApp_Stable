using System;
using System.Windows;

namespace JudoApp.Auth
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();

            btnCreate.Click += BtnCreate_Click;
            btnBack.Click += BtnBack_Click;
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            string username = tbNewUsername.Text.Trim();
            string password = pbNewPassword.Password;
            string repeatPassword = pbRepeatPassword.Password;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Введите имя пользователя.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите пароль.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (password != repeatPassword)
            {
                MessageBox.Show("Пароли не совпадают.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (password.Length < 4)
            {
                MessageBox.Show("Пароль должен быть не короче 4 символов.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (DatabaseHelper.UserExists(username))
                {
                    MessageBox.Show("Пользователь с таким именем уже существует.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                DatabaseHelper.RegisterUser(username, password, UserRole.Guest);

                MessageBox.Show("Аккаунт гостя успешно создан.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                LoginWindow window = new LoginWindow();
                window.Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при регистрации.\n\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow window = new LoginWindow();
            window.Show();
            Close();
        }
    }
}