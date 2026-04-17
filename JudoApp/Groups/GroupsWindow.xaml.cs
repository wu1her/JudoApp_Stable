using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace JudoApp.Groups
{
    public partial class GroupsWindow : Window
    {
        private List<GroupItem> _allGroups = new List<GroupItem>();

        public GroupsWindow()
        {
            InitializeComponent();

            Loaded += GroupsWindow_Loaded;
            btnSearch.Click += BtnSearch_Click;
            btnReset.Click += BtnReset_Click;
            btnAddGroup.Click += BtnAddGroup_Click;
            btnAddParticipantToGroup.Click += BtnAddParticipantToGroup_Click;
            btnRemoveParticipantFromGroup.Click += BtnRemoveParticipantFromGroup_Click;
            btnBack.Click += BtnBack_Click;
            lbGroups.SelectionChanged += LbGroups_SelectionChanged;
        }

        private void GroupsWindow_Loaded(object sender, RoutedEventArgs e)
        {
            ApplyRoleAccess();
            LoadGroups();
        }

        private void ApplyRoleAccess()
        {
            bool canEdit = SessionManager.IsLoggedIn &&
                           (SessionManager.CurrentUser.Role == UserRole.Admin ||
                            SessionManager.CurrentUser.Role == UserRole.Judge);

            btnAddGroup.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
            btnAddParticipantToGroup.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
            btnRemoveParticipantFromGroup.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadGroups()
        {
            try
            {
                _allGroups = GroupRepository.GetAll();
                FillFilters();
                lbGroups.ItemsSource = _allGroups;
                UpdateCount();
                ClearDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки групп.\n\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FillFilters()
        {
            cbAgeFilter.Items.Clear();
            cbGenderFilter.Items.Clear();
            cbWeightFilter.Items.Clear();

            cbAgeFilter.Items.Add("Все");
            cbGenderFilter.Items.Add("Все");
            cbWeightFilter.Items.Add("Все");

            foreach (string value in _allGroups
                         .Select(g => g.AgeCategoryName)
                         .Where(v => !string.IsNullOrWhiteSpace(v))
                         .Distinct()
                         .OrderBy(v => v))
            {
                cbAgeFilter.Items.Add(value);
            }

            foreach (string value in _allGroups
                         .Select(g => g.Gender)
                         .Where(v => !string.IsNullOrWhiteSpace(v))
                         .Distinct()
                         .OrderBy(v => v))
            {
                cbGenderFilter.Items.Add(value);
            }

            foreach (string value in _allGroups
                         .Select(g => g.WeightCategoryName)
                         .Where(v => !string.IsNullOrWhiteSpace(v))
                         .Distinct()
                         .OrderBy(v => v))
            {
                cbWeightFilter.Items.Add(value);
            }

            cbAgeFilter.SelectedIndex = 0;
            cbGenderFilter.SelectedIndex = 0;
            cbWeightFilter.SelectedIndex = 0;
        }

        private void UpdateCount()
        {
            tbCount.Text = "Количество таблиц групп: " + lbGroups.Items.Count;
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            string searchText = tbSearch.Text;
            string age = cbAgeFilter.SelectedItem as string;
            string gender = cbGenderFilter.SelectedItem as string;
            string weight = cbWeightFilter.SelectedItem as string;

            List<GroupItem> filtered = GroupRepository.FilterGroups(_allGroups, searchText, age, gender, weight);

            lbGroups.ItemsSource = filtered;
            UpdateCount();
            ClearDetails();
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            tbSearch.Text = "";
            cbAgeFilter.SelectedIndex = 0;
            cbGenderFilter.SelectedIndex = 0;
            cbWeightFilter.SelectedIndex = 0;

            lbGroups.ItemsSource = _allGroups;
            UpdateCount();
            ClearDetails();
        }

        private void BtnAddGroup_Click(object sender, RoutedEventArgs e)
        {
            bool canEdit = SessionManager.IsLoggedIn &&
                           (SessionManager.CurrentUser.Role == UserRole.Admin ||
                            SessionManager.CurrentUser.Role == UserRole.Judge);

            if (!canEdit)
            {
                MessageBox.Show("У вас нет прав на добавление групп.", "Доступ запрещён",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            GroupItem newGroup = new GroupItem
            {
                IsFinished = false
            };

            GroupEditorWindow editorWindow = new GroupEditorWindow(newGroup, false);
            bool? result = editorWindow.ShowDialog();

            if (result != true)
                return;

            try
            {
                int newId = GroupRepository.Add(editorWindow.Group);
                LoadGroups();

                GroupItem createdGroup = _allGroups.FirstOrDefault(g => g.ParticipantGroupsID == newId);
                if (createdGroup != null)
                    lbGroups.SelectedItem = createdGroup;

                MessageBox.Show("Группа успешно добавлена.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления группы.\n\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddParticipantToGroup_Click(object sender, RoutedEventArgs e)
        {
            GroupItem selectedGroup = lbGroups.SelectedItem as GroupItem;
            if (selectedGroup == null)
            {
                MessageBox.Show("Сначала выберите группу.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            AddParticipantToGroupWindow window = new AddParticipantToGroupWindow(selectedGroup.ParticipantGroupsID);
            bool? result = window.ShowDialog();

            if (result != true)
                return;

            LoadGroupDetails(selectedGroup);
        }

        private void BtnRemoveParticipantFromGroup_Click(object sender, RoutedEventArgs e)
        {
            GroupItem selectedGroup = lbGroups.SelectedItem as GroupItem;
            GroupParticipantItem selectedParticipant = dgParticipants.SelectedItem as GroupParticipantItem;

            if (selectedGroup == null)
            {
                MessageBox.Show("Сначала выберите группу.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (selectedParticipant == null)
            {
                MessageBox.Show("Выберите участника в таблице группы.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            MessageBoxResult confirm = MessageBox.Show(
                "Удалить участника из группы?\n" +
                selectedParticipant.LastName + " " + selectedParticipant.FirstName,
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
                return;

            try
            {
                GroupRepository.RemoveParticipantFromGroup(selectedGroup.ParticipantGroupsID, selectedParticipant.ParticipantID);
                LoadGroupDetails(selectedGroup);

                MessageBox.Show("Участник удалён из группы.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления участника из группы.\n\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LbGroups_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            GroupItem selected = lbGroups.SelectedItem as GroupItem;
            if (selected == null)
            {
                ClearDetails();
                return;
            }

            LoadGroupDetails(selected);
        }

        private void LoadGroupDetails(GroupItem group)
        {
            tbGroupName.Text = group.GroupName ?? "-";
            tbAgeCategory.Text = group.AgeCategoryName ?? "-";
            tbGender.Text = group.Gender ?? "-";
            tbWeightCategory.Text = group.WeightCategoryName ?? "-";

            dgParticipants.ItemsSource = GroupRepository.GetParticipantsByGroup(group.ParticipantGroupsID);

            List<GroupMatchMatrixRow> matrixRows = GroupRepository.GetMatchMatrix(group.ParticipantGroupsID);
            DataTable table = BuildMatrixTable(matrixRows);
            dgMatchesMatrix.ItemsSource = table.DefaultView;
        }

        private DataTable BuildMatrixTable(List<GroupMatchMatrixRow> rows)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Участник");

            int maxCells = rows.Count == 0 ? 0 : rows.Max(r => r.Cells.Count);

            for (int i = 0; i < maxCells; i++)
            {
                table.Columns.Add("В" + (i + 1));
            }

            foreach (GroupMatchMatrixRow row in rows)
            {
                DataRow dr = table.NewRow();
                dr[0] = row.ParticipantName;

                for (int i = 0; i < row.Cells.Count; i++)
                {
                    dr[i + 1] = row.Cells[i];
                }

                table.Rows.Add(dr);
            }

            return table;
        }

        private void ClearDetails()
        {
            tbGroupName.Text = "-";
            tbAgeCategory.Text = "-";
            tbGender.Text = "-";
            tbWeightCategory.Text = "-";
            dgParticipants.ItemsSource = null;
            dgMatchesMatrix.ItemsSource = null;
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow window = new MainWindow();
            window.Show();
            Close();
        }
    }
}