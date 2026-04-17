using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace JudoApp.Users
{
    public partial class UsersWindow : Window
    {
        private List<UserItem> _allUsers = new List<UserItem>();

        public UsersWindow()
        {
            InitializeComponent();

            Loaded += UsersWindow_Loaded;
            btnSearch.Click += BtnSearch_Click;
            btnReset.Click += BtnReset_Click;
            btnAddUser.Click += BtnAddUser_Click;
            btnEditUser.Click += BtnEditUser_Click;
            btnDeleteUser.Click += BtnDeleteUser_Click;
            btnBack.Click += BtnBack_Click;
        }

        private void UsersWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                _allUsers = UserRepository.GetAll();
                dgUsers.ItemsSource = _allUsers;
                UpdateCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки пользователей.\n\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateCount()
        {
            tbCount.Text = "Количество записей: " + dgUsers.Items.Count;
        }

        private UserItem GetSelectedUser()
        {
            return dgUsers.SelectedItem as UserItem;
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            string query = tbSearch.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(query))
            {
                dgUsers.ItemsSource = _allUsers;
                UpdateCount();
                return;
            }

            var filtered = _allUsers
                .Where(u =>
                    (!string.IsNullOrWhiteSpace(u.Username) && u.Username.ToLower().Contains(query)) ||
                    u.Role.ToString().ToLower().Contains(query) ||
                    (u.IsActive ? "активен" : "неактивен").Contains(query))
                .ToList();

            dgUsers.ItemsSource = filtered;
            UpdateCount();
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            tbSearch.Text = "";
            dgUsers.ItemsSource = _allUsers;
            UpdateCount();
        }

        private void BtnAddUser_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UserItem newUser = new UserItem
                {
                    IsActive = true,
                    Role = UserRole.Guest
                };

                UserEditorWindow editorWindow = new UserEditorWindow(newUser, false);
                bool? result = editorWindow.ShowDialog();

                if (result != true)
                    return;

                UserRepository.Add(
                    editorWindow.User.Username,
                    editorWindow.NewPassword,
                    editorWindow.User.Role,
                    editorWindow.User.IsActive);

                LoadUsers();

                MessageBox.Show("Пользователь успешно добавлен.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления.\n\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnEditUser_Click(object sender, RoutedEventArgs e)
        {
            EditSelectedUser();
        }

        private void dgUsers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            EditSelectedUser();
        }

        private void EditSelectedUser()
        {
            UserItem selected = GetSelectedUser();

            if (selected == null)
            {
                MessageBox.Show("Выберите пользователя для редактирования.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            UserItem editableItem = new UserItem
            {
                UserId = selected.UserId,
                Username = selected.Username,
                Role = selected.Role,
                IsActive = selected.IsActive
            };

            UserEditorWindow editorWindow = new UserEditorWindow(editableItem, true);
            bool? result = editorWindow.ShowDialog();

            if (result != true)
                return;

            try
            {
                UserRepository.Update(editorWindow.User);

                if (!string.IsNullOrWhiteSpace(editorWindow.NewPassword))
                    UserRepository.UpdatePassword(editorWindow.User.UserId, editorWindow.NewPassword);

                LoadUsers();

                MessageBox.Show("Пользователь успешно обновлён.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения.\n\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            UserItem selected = GetSelectedUser();

            if (selected == null)
            {
                MessageBox.Show("Выберите пользователя для удаления.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (SessionManager.IsLoggedIn && selected.UserId == SessionManager.CurrentUser.UserId)
            {
                MessageBox.Show("Нельзя удалить текущего авторизованного пользователя.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult confirm = MessageBox.Show(
                "Удалить пользователя:\n" + selected.Username + "?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
                return;

            try
            {
                UserRepository.Delete(selected.UserId);
                LoadUsers();

                MessageBox.Show("Пользователь удалён.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления.\n\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow window = new MainWindow();
            window.Show();
            Close();
        }
    }
}