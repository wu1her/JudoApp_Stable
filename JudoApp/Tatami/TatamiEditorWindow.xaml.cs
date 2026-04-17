using System.Windows;

namespace JudoApp.Tatami
{
    public partial class TatamiEditorWindow : Window
    {
        public int TatamiNum { get; private set; }

        public TatamiEditorWindow()
        {
            InitializeComponent();

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbTatamiNum.Text))
            {
                MessageBox.Show("Введите номер татами.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(tbTatamiNum.Text.Trim(), out int tatamiNum))
            {
                MessageBox.Show("Номер татами должен быть числом.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (tatamiNum <= 0)
            {
                MessageBox.Show("Номер татами должен быть больше нуля.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            TatamiNum = tatamiNum;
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