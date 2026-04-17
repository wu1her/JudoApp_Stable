using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace JudoApp.Groups
{
    public partial class AddParticipantToGroupWindow : Window
    {
        private readonly int _groupId;
        private List<GroupParticipantItem> _allParticipants = new List<GroupParticipantItem>();

        public AddParticipantToGroupWindow(int groupId)
        {
            InitializeComponent();

            _groupId = groupId;

            Loaded += AddParticipantToGroupWindow_Loaded;
            tbSearch.TextChanged += TbSearch_TextChanged;
            btnAdd.Click += BtnAdd_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void AddParticipantToGroupWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadParticipants();
        }

        private void LoadParticipants()
        {
            _allParticipants = GroupRepository.GetParticipantsNotInGroup(_groupId);
            dgParticipants.ItemsSource = _allParticipants;
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string query = tbSearch.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(query))
            {
                dgParticipants.ItemsSource = _allParticipants;
                return;
            }

            dgParticipants.ItemsSource = _allParticipants
                .Where(p =>
                    (!string.IsNullOrWhiteSpace(p.FirstName) && p.FirstName.ToLower().Contains(query)) ||
                    (!string.IsNullOrWhiteSpace(p.LastName) && p.LastName.ToLower().Contains(query)) ||
                    (!string.IsNullOrWhiteSpace(p.SportsClub) && p.SportsClub.ToLower().Contains(query)))
                .ToList();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            GroupParticipantItem selected = dgParticipants.SelectedItem as GroupParticipantItem;

            if (selected == null)
            {
                MessageBox.Show("Выберите участника.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            GroupRepository.AddParticipantToGroup(_groupId, selected.ParticipantID);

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