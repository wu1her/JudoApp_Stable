using System;
using System.Windows;

namespace JudoApp.Certificates
{
    public partial class CertificatePreviewWindow : Window
    {
        private readonly CertificateItem _certificate;

        public CertificatePreviewWindow(CertificateItem certificate)
        {
            InitializeComponent();

            _certificate = certificate;
            Loaded += CertificatePreviewWindow_Loaded;
            Closed += CertificatePreviewWindow_Closed;
        }

        private void CertificatePreviewWindow_Loaded(object sender, RoutedEventArgs e)
        {
            tbCompetitionName.Text = _certificate.CompetitionName ?? "";
            tbOrganizerName.Text = _certificate.OrganizerName ?? "";

            tbAgeClass.Text = string.IsNullOrWhiteSpace(_certificate.AgeClass)
                ? ""
                : "Age-Class: " + _certificate.AgeClass;

            tbWeightClass.Text = string.IsNullOrWhiteSpace(_certificate.WeightClass)
                ? ""
                : "Weight-Class: " + _certificate.WeightClass;

            tbPlace.Text = _certificate.PlaceText ?? "";
            tbFullName.Text = ((_certificate.LastName ?? "") + " " + (_certificate.FirstName ?? "")).Trim();
            tbSportsClub.Text = _certificate.SportsClub ?? "";

            string location = _certificate.CompetitionLocation ?? "";
            string date = _certificate.CompetitionDateText ?? "";

            if (!string.IsNullOrWhiteSpace(location) && !string.IsNullOrWhiteSpace(date))
                tbCompetitionInfo.Text = location + ", " + date;
            else
                tbCompetitionInfo.Text = location + date;
        }

        private void CertificatePreviewWindow_Closed(object sender, EventArgs e)
        {
            CertificatesWindow window = new CertificatesWindow();
            window.Show();
        }
    }
}