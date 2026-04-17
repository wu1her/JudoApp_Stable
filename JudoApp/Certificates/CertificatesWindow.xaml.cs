using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace JudoApp.Certificates
{
    public partial class CertificatesWindow : Window
    {
        private List<CertificateItem> _allCertificates = new List<CertificateItem>();

        public CertificatesWindow()
        {
            InitializeComponent();

            Loaded += CertificatesWindow_Loaded;
            btnSearch.Click += BtnSearch_Click;
            btnReset.Click += BtnReset_Click;
            btnAddCertificate.Click += BtnAddCertificate_Click;
            btnEditCertificate.Click += BtnEditCertificate_Click;
            btnPreviewCertificate.Click += BtnPreviewCertificate_Click;
            btnDeleteCertificate.Click += BtnDeleteCertificate_Click;
            btnBack.Click += BtnBack_Click;
        }

        private void CertificatesWindow_Loaded(object sender, RoutedEventArgs e)
        {
            CertificateRepository.EnsureTable();
            LoadCertificates();
        }

        private void LoadCertificates()
        {
            try
            {
                _allCertificates = CertificateRepository.GetAll();
                dgCertificates.ItemsSource = _allCertificates;
                UpdateCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки дипломов.\n\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateCount()
        {
            tbCount.Text = "Количество записей: " + dgCertificates.Items.Count;
        }

        private CertificateItem GetSelectedCertificate()
        {
            return dgCertificates.SelectedItem as CertificateItem;
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            string query = tbSearch.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(query))
            {
                dgCertificates.ItemsSource = _allCertificates;
                UpdateCount();
                return;
            }

            var filtered = _allCertificates
                .Where(c =>
                    (!string.IsNullOrWhiteSpace(c.FirstName) && c.FirstName.ToLower().Contains(query)) ||
                    (!string.IsNullOrWhiteSpace(c.LastName) && c.LastName.ToLower().Contains(query)) ||
                    (!string.IsNullOrWhiteSpace(c.SportsClub) && c.SportsClub.ToLower().Contains(query)) ||
                    (!string.IsNullOrWhiteSpace(c.PlaceText) && c.PlaceText.ToLower().Contains(query)) ||
                    (!string.IsNullOrWhiteSpace(c.CompetitionName) && c.CompetitionName.ToLower().Contains(query)))
                .ToList();

            dgCertificates.ItemsSource = filtered;
            UpdateCount();
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            tbSearch.Text = "";
            dgCertificates.ItemsSource = _allCertificates;
            UpdateCount();
        }

        private void BtnAddCertificate_Click(object sender, RoutedEventArgs e)
        {
            CertificateItem newItem = new CertificateItem();

            CertificateEditorWindow editorWindow = new CertificateEditorWindow(newItem, false);
            bool? result = editorWindow.ShowDialog();

            if (result != true)
                return;

            try
            {
                CertificateRepository.Add(editorWindow.Certificate);
                LoadCertificates();

                MessageBox.Show("Диплом успешно добавлен.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления.\n\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnEditCertificate_Click(object sender, RoutedEventArgs e)
        {
            EditSelectedCertificate();
        }

        private void dgCertificates_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            EditSelectedCertificate();
        }

        private void EditSelectedCertificate()
        {
            CertificateItem selected = GetSelectedCertificate();

            if (selected == null)
            {
                MessageBox.Show("Выберите диплом для редактирования.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            CertificateItem editableItem = new CertificateItem
            {
                CertificateID = selected.CertificateID,
                CompetitionName = selected.CompetitionName,
                OrganizerName = selected.OrganizerName,
                AgeClass = selected.AgeClass,
                WeightClass = selected.WeightClass,
                PlaceText = selected.PlaceText,
                FirstName = selected.FirstName,
                LastName = selected.LastName,
                SportsClub = selected.SportsClub,
                CompetitionLocation = selected.CompetitionLocation,
                CompetitionDateText = selected.CompetitionDateText
            };

            CertificateEditorWindow editorWindow = new CertificateEditorWindow(editableItem, true);
            bool? result = editorWindow.ShowDialog();

            if (result != true)
                return;

            try
            {
                CertificateRepository.Update(editorWindow.Certificate);
                LoadCertificates();

                MessageBox.Show("Диплом успешно обновлён.", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения.\n\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnPreviewCertificate_Click(object sender, RoutedEventArgs e)
        {
            CertificateItem selected = GetSelectedCertificate();

            if (selected == null)
            {
                MessageBox.Show("Выберите диплом для просмотра.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            CertificatePreviewWindow window = new CertificatePreviewWindow(selected);
            window.Show();
            Close();
        }

        private void BtnDeleteCertificate_Click(object sender, RoutedEventArgs e)
        {
            CertificateItem selected = GetSelectedCertificate();

            if (selected == null)
            {
                MessageBox.Show("Выберите диплом для удаления.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            MessageBoxResult confirm = MessageBox.Show(
                "Удалить диплом:\n" + selected.LastName + " " + selected.FirstName + "?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
                return;

            try
            {
                CertificateRepository.Delete(selected.CertificateID);
                LoadCertificates();

                MessageBox.Show("Диплом удалён.", "Готово",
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