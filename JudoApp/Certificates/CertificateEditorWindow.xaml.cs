using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace JudoApp.Certificates
{
    public partial class CertificateEditorWindow : Window
    {
        public CertificateItem Certificate { get; private set; }

        private readonly bool _isEditMode;

        public CertificateEditorWindow(CertificateItem certificate, bool isEditMode)
        {
            InitializeComponent();

            Certificate = certificate;
            _isEditMode = isEditMode;

            Loaded += CertificateEditorWindow_Loaded;
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void CertificateEditorWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Title = _isEditMode ? "Редактирование диплома" : "Добавление диплома";
            tbHeader.Text = _isEditMode ? "Редактирование диплома" : "Добавление диплома";

            LoadParticipants();
            FillForm();
        }

        private void LoadParticipants()
        {
            List<KeyValuePair<int, string>> participants = CertificateRepository.GetParticipants();
            participants.Insert(0, new KeyValuePair<int, string>(0, "— Выберите участника —"));

            cbParticipant.ItemsSource = participants;

            if (Certificate.ParticipantID.HasValue)
                cbParticipant.SelectedValue = Certificate.ParticipantID.Value;
            else
                cbParticipant.SelectedIndex = 0;
        }

        private void FillForm()
        {
            tbCertificateId.Text = Certificate.CertificateID > 0
                ? Certificate.CertificateID.ToString()
                : "Новый";

            tbCompetitionName.Text = Certificate.CompetitionName ?? string.Empty;
            tbOrganizerName.Text = Certificate.OrganizerName ?? string.Empty;
            tbAgeClass.Text = Certificate.AgeClass ?? string.Empty;
            tbWeightClass.Text = Certificate.WeightClass ?? string.Empty;
            tbCompetitionLocation.Text = Certificate.CompetitionLocation ?? string.Empty;
            tbCompetitionDateText.Text = Certificate.CompetitionDateText ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(Certificate.PlaceText))
            {
                foreach (ComboBoxItem item in cbPlace.Items)
                {
                    if (item.Content.ToString() == Certificate.PlaceText)
                    {
                        cbPlace.SelectedItem = item;
                        break;
                    }
                }
            }

            if (cbPlace.SelectedItem == null)
                cbPlace.SelectedIndex = 0;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cbParticipant.SelectedValue == null || (int)cbParticipant.SelectedValue == 0)
            {
                MessageBox.Show("Выберите участника.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbPlace.SelectedItem == null)
            {
                MessageBox.Show("Выберите место.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(tbCompetitionName.Text))
            {
                MessageBox.Show("Введите название соревнования.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (tbCompetitionName.Text.Trim().Length < 2)
            {
                MessageBox.Show("Название соревнования должно содержать минимум 2 символа.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(tbOrganizerName.Text) && tbOrganizerName.Text.Trim().Length < 2)
            {
                MessageBox.Show("Организатор должен содержать минимум 2 символа.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(tbAgeClass.Text) && tbAgeClass.Text.Trim().Length < 2)
            {
                MessageBox.Show("Возрастная категория должна содержать минимум 2 символа.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(tbWeightClass.Text) && tbWeightClass.Text.Trim().Length < 2)
            {
                MessageBox.Show("Весовая категория должна содержать минимум 2 символа.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(tbCompetitionLocation.Text) && tbCompetitionLocation.Text.Trim().Length < 2)
            {
                MessageBox.Show("Место проведения должно содержать минимум 2 символа.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(tbCompetitionDateText.Text) && tbCompetitionDateText.Text.Trim().Length < 4)
            {
                MessageBox.Show("Дата соревнования заполнена слишком коротко.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int participantId = (int)cbParticipant.SelectedValue;
            CertificateItem participantData = CertificateRepository.GetParticipantData(participantId);

            if (participantData == null)
            {
                MessageBox.Show("Не удалось загрузить данные участника.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Certificate.ParticipantID = participantId;
            Certificate.PlaceText = ((ComboBoxItem)cbPlace.SelectedItem).Content.ToString();

            Certificate.CompetitionName = tbCompetitionName.Text.Trim();
            Certificate.OrganizerName = string.IsNullOrWhiteSpace(tbOrganizerName.Text) ? null : tbOrganizerName.Text.Trim();
            Certificate.AgeClass = string.IsNullOrWhiteSpace(tbAgeClass.Text) ? null : tbAgeClass.Text.Trim();
            Certificate.WeightClass = string.IsNullOrWhiteSpace(tbWeightClass.Text) ? null : tbWeightClass.Text.Trim();
            Certificate.CompetitionLocation = string.IsNullOrWhiteSpace(tbCompetitionLocation.Text) ? null : tbCompetitionLocation.Text.Trim();
            Certificate.CompetitionDateText = string.IsNullOrWhiteSpace(tbCompetitionDateText.Text) ? null : tbCompetitionDateText.Text.Trim();

            Certificate.FirstName = participantData.FirstName;
            Certificate.LastName = participantData.LastName;
            Certificate.SportsClub = participantData.SportsClub;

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