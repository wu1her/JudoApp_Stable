using System;
using System.Windows;
using System.Windows.Controls;

namespace JudoApp.Users
{
    public partial class UserEditorWindow : Window
    {
        public UserItem User { get; private set; }
        public string NewPassword { get; private set; }

        private readonly bool _isEditMode;

        public UserEditorWindow(UserItem user, bool isEditMode)
        {
            InitializeComponent();

            User = user;
            _isEditMode = isEditMode;

            Loaded += UserEditorWindow_Loaded;
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void UserEditorWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Title = _isEditMode ? "Редактирование пользователя" : "Добавление пользователя";
            tbHeader.Text = _isEditMode ? "Редактирование пользователя" : "Добавление пользователя";

            FillForm();
        }

        private void FillForm()
        {
            tbUserId.Text = User.UserId > 0
                ? User.UserId.ToString()
                : "Новый";

            tbUsername.Text = User.Username ?? string.Empty;
            chkIsActive.IsChecked = User.IsActive || !_isEditMode;

            foreach (ComboBoxItem item in cbRole.Items)
            {
                if (item.Content.ToString() == User.Role.ToString())
                {
                    cbRole.SelectedItem = item;
                    break;
                }
            }

            if (cbRole.SelectedItem == null)
                cbRole.SelectedIndex = 0;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbUsername.Text))
            {
                MessageBox.Show("Введите логин.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string username = tbUsername.Text.Trim();

            if (username.Length < 3)
            {
                MessageBox.Show("Логин должен содержать минимум 3 символа.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (username.Contains(" "))
            {
                MessageBox.Show("Логин не должен содержать пробелы.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (UserRepository.UsernameExists(username, _isEditMode ? User.UserId : (int?)null))
            {
                MessageBox.Show("Пользователь с таким логином уже существует.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbRole.SelectedItem == null)
            {
                MessageBox.Show("Выберите роль.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string password = pbPassword.Password;
            string repeatPassword = pbRepeatPassword.Password;

            if (!_isEditMode)
            {
                if (string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Введите пароль.", "Ошибка",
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
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(password))
                {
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
                }
            }

            string roleText = ((ComboBoxItem)cbRole.SelectedItem).Content.ToString();

            User.Username = username;
            User.Role = (UserRole)Enum.Parse(typeof(UserRole), roleText);
            User.IsActive = chkIsActive.IsChecked == true;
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