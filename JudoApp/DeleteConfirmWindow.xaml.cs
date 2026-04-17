using System.Windows;

namespace JudoApp
{
    public partial class DeleteConfirmWindow : Window
    {
        public DeleteConfirmWindow(string infoText)
        {
            InitializeComponent();

            tbInfo.Text = infoText;

            btnDelete.Click += BtnDelete_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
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