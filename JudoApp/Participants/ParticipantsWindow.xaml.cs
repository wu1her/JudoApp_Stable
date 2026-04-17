using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using JudoApp.Groups;

namespace JudoApp.Participants
{
    public partial class ParticipantsWindow : Window
    {
        private List<ParticipantItem> _allParticipants = new List<ParticipantItem>();

        public ParticipantsWindow()
        {
            InitializeComponent();

            Loaded += ParticipantsWindow_Loaded;
            btnSearch.Click += BtnSearch_Click;
            btnReset.Click += BtnReset_Click;
            btnAddParticipant.Click += BtnAddParticipant_Click;
            btnEditParticipant.Click += BtnEditParticipant_Click;
            btnDeleteParticipant.Click += BtnDeleteParticipant_Click;
            btnBack.Click += BtnBack_Click;
        }

        private void ParticipantsWindow_Loaded(object sender, RoutedEventArgs e)
        {
            ApplyRoleAccess();
            LoadParticipants();
        }

        private void ApplyRoleAccess()
        {
            bool canEdit = SessionManager.IsLoggedIn &&
                           (SessionManager.CurrentUser.Role == UserRole.Admin ||
                            SessionManager.CurrentUser.Role == UserRole.Judge);

            btnAddParticipant.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
            btnEditParticipant.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
            btnDeleteParticipant.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadParticipants()
        {
            try
            {
                _allParticipants = ParticipantRepository.GetAll();
                dgParticipants.ItemsSource = _allParticipants;
                UpdateCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки участников.\n\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateCount()
        {
            tbCount.Text = "Количество записей: " + dgParticipants.Items.Count;
        }

        private ParticipantItem GetSelectedParticipant()
        {
            return dgParticipants.SelectedItem as ParticipantItem;
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            string query = tbSearch.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(query))
            {
                dgParticipants.ItemsSource = _allParticipants;
                UpdateCount();
                return;
            }

            var filtered = _allParticipants
                .Where(p =>
                    (!string.IsNullOrWhiteSpace(p.FirstName) && p.FirstName.ToLower().Contains(query)) ||
                    (!string.IsNullOrWhiteSpace(p.LastName) && p.LastName.ToLower().Contains(query)) ||
                    (!string.IsNullOrWhiteSpace(p.Sportsclub) && p.Sportsclub.ToLower().Contains(query)))
                .ToList();

            dgParticipants.ItemsSource = filtered;
            UpdateCount();
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            tbSearch.Text = "";
            dgParticipants.ItemsSource = _allParticipants;
            UpdateCount();
        }

        private void BtnAddParticipant_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ParticipantItem newParticipant = new ParticipantItem
                {
                    ParticipantID = ParticipantRepository.GetNextParticipantId()
                };

                ParticipantEditorWindow editorWindow = new ParticipantEditorWindow(newParticipant, false);
                bool? result = editorWindow.ShowDialog();

                if (result != true)
                    return;

                ParticipantRepository.Add(editorWindow.Participant);

                // Автоматическое распределение в группу после добавления
                GroupAssignmentService.AssignParticipantToGroup(editorWindow.Participant);

                LoadParticipants();

                MessageBox.Show("Участник успешно добавлен.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления.\n\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnEditParticipant_Click(object sender, RoutedEventArgs e)
        {
            EditSelectedParticipant();
        }

        private void dgParticipants_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            bool canEdit = SessionManager.IsLoggedIn &&
                           (SessionManager.CurrentUser.Role == UserRole.Admin ||
                            SessionManager.CurrentUser.Role == UserRole.Judge);

            if (!canEdit)
                return;

            EditSelectedParticipant();
        }

        private void EditSelectedParticipant()
        {
            ParticipantItem selected = GetSelectedParticipant();

            if (selected == null)
            {
                MessageBox.Show("Выберите участника для редактирования.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            ParticipantItem editableItem = new ParticipantItem
            {
                ParticipantID = selected.ParticipantID,
                FirstName = selected.FirstName,
                LastName = selected.LastName,
                Gender = selected.Gender,
                BirthDate = selected.BirthDate,
                Birthtown = selected.Birthtown,
                Hometown_num = selected.Hometown_num,
                Hometown_name = selected.Hometown_name,
                Weight_kg = selected.Weight_kg,
                ClubID = selected.ClubID,
                Sportsclub = selected.Sportsclub
            };

            ParticipantEditorWindow editorWindow = new ParticipantEditorWindow(editableItem, true);
            bool? result = editorWindow.ShowDialog();

            if (result != true)
                return;

            try
            {
                ParticipantRepository.Update(editorWindow.Participant);

                // Переопределение группы после редактирования:
                // если параметры изменились, участник будет убран из старой группы
                // и добавлен в подходящую или в новую созданную группу
                GroupAssignmentService.ReassignParticipantToGroup(editorWindow.Participant);

                LoadParticipants();

                MessageBox.Show("Участник успешно обновлён.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения.\n\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDeleteParticipant_Click(object sender, RoutedEventArgs e)
        {
            ParticipantItem selected = GetSelectedParticipant();

            if (selected == null)
            {
                MessageBox.Show("Выберите участника для удаления.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            MessageBoxResult confirm = MessageBox.Show(
                "Удалить участника:\n" +
                selected.LastName + " " + selected.FirstName + "?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
                return;

            try
            {
                ParticipantRepository.Delete(selected.ParticipantID);
                LoadParticipants();

                MessageBox.Show("Участник удалён.", "Готово",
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