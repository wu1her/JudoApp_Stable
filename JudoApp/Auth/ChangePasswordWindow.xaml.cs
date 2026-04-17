using System.Windows;

namespace JudoApp.Auth
{
    public partial class ChangePasswordWindow : Window
    {
        public string NewPassword { get; private set; }

        public ChangePasswordWindow()
        {
            InitializeComponent();

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string password = pbNewPassword.Password;
            string repeatPassword = pbRepeatPassword.Password;

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите новый пароль.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (password.Length < 4)
            {
                MessageBox.Show("Пароль должен быть не короче 4 символов.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (password != repeatPassword)
            {
                MessageBox.Show("Пароли не совпадают.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NewPassword = password;
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}