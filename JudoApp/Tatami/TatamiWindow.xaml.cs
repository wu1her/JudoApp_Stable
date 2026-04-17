using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace JudoApp.Tatami
{
    public partial class TatamiWindow : Window
    {
        private List<TatamiTableItem> _allTatamiTables = new List<TatamiTableItem>();
        private List<TatamiMatchItem> _currentTatamiMatches = new List<TatamiMatchItem>();

        public TatamiWindow()
        {
            InitializeComponent();

            Loaded += TatamiWindow_Loaded;
            btnSearch.Click += BtnSearch_Click;
            btnReset.Click += BtnReset_Click;
            btnAddTatami.Click += BtnAddTatami_Click;
            btnBack.Click += BtnBack_Click;
            lbTatami.SelectionChanged += LbTatami_SelectionChanged;
        }

        private void TatamiWindow_Loaded(object sender, RoutedEventArgs e)
        {
            ApplyRoleAccess();
            LoadTatamiTables();
        }

        private void ApplyRoleAccess()
        {
            bool canEdit = SessionManager.IsLoggedIn &&
                           (SessionManager.CurrentUser.Role == UserRole.Admin ||
                            SessionManager.CurrentUser.Role == UserRole.Judge);

            btnAddTatami.Visibility = canEdit ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadTatamiTables()
        {
            try
            {
                _allTatamiTables = TatamiRepository.GetTatamiTables();
                lbTatami.ItemsSource = _allTatamiTables;
                UpdateCount();
                ClearDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки таблиц татами.\n\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateCount()
        {
            tbCount.Text = "Количество таблиц татами: " + lbTatami.Items.Count;
        }

        private void LbTatami_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            TatamiTableItem selected = lbTatami.SelectedItem as TatamiTableItem;
            if (selected == null)
            {
                ClearDetails();
                return;
            }

            LoadTatamiMatches(selected);
        }

        private void LoadTatamiMatches(TatamiTableItem tatami)
        {
            tbTatamiHeader.Text = tatami.DisplayName;

            _currentTatamiMatches = TatamiRepository.GetMatchesByTatami(tatami.TatamiID);
            dgTatamiMatches.ItemsSource = _currentTatamiMatches;

            FillFilters();
        }

        private void FillFilters()
        {
            string selectedAge = cbAgeFilter.SelectedItem as string;
            string selectedGender = cbGenderFilter.SelectedItem as string;
            string selectedWeight = cbWeightFilter.SelectedItem as string;

            cbAgeFilter.Items.Clear();
            cbGenderFilter.Items.Clear();
            cbWeightFilter.Items.Clear();

            cbAgeFilter.Items.Add("Все");
            cbGenderFilter.Items.Add("Все");
            cbWeightFilter.Items.Add("Все");

            foreach (string value in _currentTatamiMatches
                         .Select(m => m.AgeCategory)
                         .Where(v => !string.IsNullOrWhiteSpace(v))
                         .Distinct()
                         .OrderBy(v => v))
            {
                cbAgeFilter.Items.Add(value);
            }

            foreach (string value in _currentTatamiMatches
                         .Select(m => m.Gender)
                         .Where(v => !string.IsNullOrWhiteSpace(v))
                         .Distinct()
                         .OrderBy(v => v))
            {
                cbGenderFilter.Items.Add(value);
            }

            foreach (string value in _currentTatamiMatches
                         .Select(m => m.WeightCategory)
                         .Where(v => !string.IsNullOrWhiteSpace(v))
                         .Distinct()
                         .OrderBy(v => v))
            {
                cbWeightFilter.Items.Add(value);
            }

            cbAgeFilter.SelectedItem = cbAgeFilter.Items.Contains(selectedAge) ? selectedAge : "Все";
            cbGenderFilter.SelectedItem = cbGenderFilter.Items.Contains(selectedGender) ? selectedGender : "Все";
            cbWeightFilter.SelectedItem = cbWeightFilter.Items.Contains(selectedWeight) ? selectedWeight : "Все";
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (lbTatami.SelectedItem == null)
            {
                MessageBox.Show("Сначала выберите татами.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string searchText = tbSearch.Text;
            string age = cbAgeFilter.SelectedItem as string;
            string gender = cbGenderFilter.SelectedItem as string;
            string weight = cbWeightFilter.SelectedItem as string;

            List<TatamiMatchItem> filtered = TatamiRepository.FilterMatches(
                _currentTatamiMatches,
                searchText,
                age,
                gender,
                weight);

            dgTatamiMatches.ItemsSource = filtered;
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            tbSearch.Text = "";
            cbAgeFilter.SelectedIndex = 0;
            cbGenderFilter.SelectedIndex = 0;
            cbWeightFilter.SelectedIndex = 0;
            dgTatamiMatches.ItemsSource = _currentTatamiMatches;
        }

        private void BtnAddTatami_Click(object sender, RoutedEventArgs e)
        {
            TatamiEditorWindow window = new TatamiEditorWindow();
            bool? result = window.ShowDialog();

            if (result != true)
                return;

            try
            {
                int newId = TatamiRepository.AddTatami(window.TatamiNum);
                LoadTatamiTables();

                TatamiTableItem createdTatami = _allTatamiTables.FirstOrDefault(t => t.TatamiID == newId);
                if (createdTatami != null)
                    lbTatami.SelectedItem = createdTatami;

                MessageBox.Show("Татами успешно добавлен.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления татами.\n\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearDetails()
        {
            tbTatamiHeader.Text = "Татами -";
            dgTatamiMatches.ItemsSource = null;

            cbAgeFilter.Items.Clear();
            cbGenderFilter.Items.Clear();
            cbWeightFilter.Items.Clear();

            cbAgeFilter.Items.Add("Все");
            cbGenderFilter.Items.Add("Все");
            cbWeightFilter.Items.Add("Все");

            cbAgeFilter.SelectedIndex = 0;
            cbGenderFilter.SelectedIndex = 0;
            cbWeightFilter.SelectedIndex = 0;
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow window = new MainWindow();
            window.Show();
            Close();
        }
    }
}