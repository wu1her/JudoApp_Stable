using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace JudoApp.Participants
{
    public partial class ParticipantEditorWindow : Window
    {
        public ParticipantItem Participant { get; private set; }

        private readonly bool _isEditMode;

        public ParticipantEditorWindow(ParticipantItem participant, bool isEditMode)
        {
            InitializeComponent();

            Participant = participant;
            _isEditMode = isEditMode;

            Loaded += ParticipantEditorWindow_Loaded;
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void ParticipantEditorWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Title = _isEditMode ? "Редактирование участника" : "Добавление участника";
            tbHeader.Text = _isEditMode ? "Редактирование участника" : "Добавление участника";

            LoadClubs();
            FillForm();
        }

        private void LoadClubs()
        {
            List<KeyValuePair<int, string>> clubs = ParticipantRepository.GetClubs();
            clubs.Insert(0, new KeyValuePair<int, string>(0, "— Без клуба —"));

            cbClubs.ItemsSource = clubs;

            if (Participant.ClubID.HasValue)
                cbClubs.SelectedValue = Participant.ClubID.Value;
            else
                cbClubs.SelectedIndex = 0;
        }

        private void FillForm()
        {
            tbParticipantId.Text = Participant.ParticipantID.ToString();
            tbFirstName.Text = Participant.FirstName ?? string.Empty;
            tbLastName.Text = Participant.LastName ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(Participant.Gender))
            {
                foreach (ComboBoxItem item in cbGender.Items)
                {
                    if (item.Content.ToString() == Participant.Gender)
                    {
                        cbGender.SelectedItem = item;
                        break;
                    }
                }
            }

            dpBirthDate.SelectedDate = Participant.BirthDate == default(DateTime)
                ? (DateTime?)null
                : Participant.BirthDate;

            tbBirthtown.Text = Participant.Birthtown ?? string.Empty;
            tbHometownNum.Text = Participant.Hometown_num ?? string.Empty;
            tbHometownName.Text = Participant.Hometown_name ?? string.Empty;
            tbWeight.Text = Participant.Weight_kg.HasValue ? Participant.Weight_kg.Value.ToString() : string.Empty;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbFirstName.Text))
            {
                MessageBox.Show("Введите имя.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(tbLastName.Text))
            {
                MessageBox.Show("Введите фамилию.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (tbFirstName.Text.Trim().Length < 2)
            {
                MessageBox.Show("Имя должно содержать минимум 2 символа.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (tbLastName.Text.Trim().Length < 2)
            {
                MessageBox.Show("Фамилия должна содержать минимум 2 символа.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbGender.SelectedItem == null)
            {
                MessageBox.Show("Выберите пол.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!dpBirthDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату рождения.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dpBirthDate.SelectedDate.Value > DateTime.Today)
            {
                MessageBox.Show("Дата рождения не может быть в будущем.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(tbHometownNum.Text))
            {
                if (!int.TryParse(tbHometownNum.Text.Trim(), out int postalCode))
                {
                    MessageBox.Show("Почтовый индекс должен быть числом.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (postalCode < 0)
                {
                    MessageBox.Show("Почтовый индекс не может быть отрицательным.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            int? weight = null;
            if (!string.IsNullOrWhiteSpace(tbWeight.Text))
            {
                if (!int.TryParse(tbWeight.Text.Trim(), out int parsedWeight))
                {
                    MessageBox.Show("Вес должен быть числом.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (parsedWeight < 0)
                {
                    MessageBox.Show("Вес не может быть отрицательным.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                weight = parsedWeight;
            }

            string gender = ((ComboBoxItem)cbGender.SelectedItem).Content.ToString();

            Participant.FirstName = tbFirstName.Text.Trim();
            Participant.LastName = tbLastName.Text.Trim();
            Participant.Gender = gender;
            Participant.BirthDate = dpBirthDate.SelectedDate.Value;
            Participant.Birthtown = string.IsNullOrWhiteSpace(tbBirthtown.Text) ? null : tbBirthtown.Text.Trim();
            Participant.Hometown_num = string.IsNullOrWhiteSpace(tbHometownNum.Text) ? null : tbHometownNum.Text.Trim();
            Participant.Hometown_name = string.IsNullOrWhiteSpace(tbHometownName.Text) ? null : tbHometownName.Text.Trim();
            Participant.Weight_kg = weight;

            if (cbClubs.SelectedValue != null && Convert.ToInt32(cbClubs.SelectedValue) != 0)
            {
                Participant.ClubID = Convert.ToInt32(cbClubs.SelectedValue);
                KeyValuePair<int, string> selectedClub = (KeyValuePair<int, string>)cbClubs.SelectedItem;
                Participant.Sportsclub = selectedClub.Value;
            }
            else
            {
                Participant.ClubID = null;
                Participant.Sportsclub = null;
            }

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