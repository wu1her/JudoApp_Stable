using System.Windows;

namespace JudoApp
{
    public partial class CompetitionWindow : Window
    {
        public CompetitionWindow()
        {
            InitializeComponent();
            btnBack.Click += BtnBack_Click;
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow window = new MainWindow();
            window.Show();
            Close();
        }
    }
}