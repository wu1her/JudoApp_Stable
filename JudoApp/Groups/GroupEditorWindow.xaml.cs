using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace JudoApp.Groups
{
    public partial class GroupEditorWindow : Window
    {
        public GroupItem Group { get; private set; }

        private readonly bool _isEditMode;

        public GroupEditorWindow(GroupItem group, bool isEditMode)
        {
            InitializeComponent();

            Group = group;
            _isEditMode = isEditMode;

            Loaded += GroupEditorWindow_Loaded;
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void GroupEditorWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Title = _isEditMode ? "Редактирование группы" : "Добавление группы";
            tbHeader.Text = _isEditMode ? "Редактирование группы" : "Добавление группы";

            LoadLookups();
            FillForm();
        }

        private void LoadLookups()
        {
            var ageCategories = GroupRepository.GetAgeCategories();
            ageCategories.Insert(0, new KeyValuePair<int, string>(0, "— Не выбрано —"));
            cbAgeCategory.ItemsSource = ageCategories;

            var weightCategories = GroupRepository.GetWeightCategories();
            weightCategories.Insert(0, new KeyValuePair<int, string>(0, "— Не выбрано —"));
            cbWeightCategory.ItemsSource = weightCategories;

            var tatami = GroupRepository.GetTatami();
            tatami.Insert(0, new KeyValuePair<int, string>(0, "— Не выбрано —"));
            cbTatami.ItemsSource = tatami;
        }

        private void FillForm()
        {
            tbGroupId.Text = Group.ParticipantGroupsID > 0
                ? Group.ParticipantGroupsID.ToString()
                : "Новый";

            tbGroupName.Text = Group.GroupName ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(Group.Gender))
            {
                foreach (ComboBoxItem item in cbGender.Items)
                {
                    if (item.Content.ToString() == Group.Gender)
                    {
                        cbGender.SelectedItem = item;
                        break;
                    }
                }
            }

            cbAgeCategory.SelectedValue = Group.AgeCategoryID ?? 0;
            cbWeightCategory.SelectedValue = Group.WeightID ?? 0;
            cbTatami.SelectedValue = Group.TatamiID ?? 0;
            chkIsFinished.IsChecked = Group.IsFinished;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbGroupName.Text))
            {
                MessageBox.Show("Введите название группы.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (tbGroupName.Text.Trim().Length < 2)
            {
                MessageBox.Show("Название группы должно содержать минимум 2 символа.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbGender.SelectedItem == null)
            {
                MessageBox.Show("Выберите пол.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbAgeCategory.SelectedValue == null || Convert.ToInt32(cbAgeCategory.SelectedValue) == 0)
            {
                MessageBox.Show("Выберите возрастную категорию.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbWeightCategory.SelectedValue == null || Convert.ToInt32(cbWeightCategory.SelectedValue) == 0)
            {
                MessageBox.Show("Выберите весовую категорию.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string gender = ((ComboBoxItem)cbGender.SelectedItem).Content.ToString();

            Group.GroupName = tbGroupName.Text.Trim();
            Group.Gender = gender;
            Group.IsFinished = chkIsFinished.IsChecked == true;

            Group.AgeCategoryID = cbAgeCategory.SelectedValue != null && Convert.ToInt32(cbAgeCategory.SelectedValue) != 0
                ? Convert.ToInt32(cbAgeCategory.SelectedValue)
                : (int?)null;

            Group.WeightID = cbWeightCategory.SelectedValue != null && Convert.ToInt32(cbWeightCategory.SelectedValue) != 0
                ? Convert.ToInt32(cbWeightCategory.SelectedValue)
                : (int?)null;

            Group.TatamiID = cbTatami.SelectedValue != null && Convert.ToInt32(cbTatami.SelectedValue) != 0
                ? Convert.ToInt32(cbTatami.SelectedValue)
                : (int?)null;

            if (cbAgeCategory.SelectedItem is KeyValuePair<int, string> agePair && agePair.Key != 0)
                Group.AgeCategoryName = agePair.Value;
            else
                Group.AgeCategoryName = null;

            if (cbWeightCategory.SelectedItem is KeyValuePair<int, string> weightPair && weightPair.Key != 0)
                Group.WeightCategoryName = weightPair.Value;
            else
                Group.WeightCategoryName = null;

            if (cbTatami.SelectedItem is KeyValuePair<int, string> tatamiPair && tatamiPair.Key != 0)
                Group.TatamiName = tatamiPair.Value;
            else
                Group.TatamiName = null;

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