using System.Windows.Controls;

namespace JudoApp
{
    public partial class CompetitionControl : UserControl
    {
        public CompetitionControl()
        {
            InitializeComponent();

            Loaded += CompetitionControl_Loaded;
            Unloaded += CompetitionControl_Unloaded;
        }

        private void CompetitionControl_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            CompetitionState.Instance.StateChanged += Instance_StateChanged;
            Refresh();
        }

        private void CompetitionControl_Unloaded(object sender, System.Windows.RoutedEventArgs e)
        {
            CompetitionState.Instance.StateChanged -= Instance_StateChanged;
        }

        private void Instance_StateChanged(object sender, System.EventArgs e)
        {
            Refresh();
        }

        public void Refresh()
        {
            CompetitionState state = CompetitionState.Instance;

            tbTatami.Text = state.SelectedTatamiNumber > 0
                ? "ТАТАМИ " + state.SelectedTatamiNumber
                : "ТАТАМИ -";

            MatchDisplayItem current = state.CurrentMatch;
            MatchDisplayItem next = state.NextMatch;

            tbCurrentGroup.Text = current != null ? current.GroupDisplay : "-";
            tbCurrentWhite.Text = current != null ? "Белый: " + current.WhiteDisplay : "Белый: -";
            tbCurrentRed.Text = current != null ? "Красный: " + current.RedDisplay : "Красный: -";

            tbNextGroup.Text = next != null ? next.GroupDisplay : "-";
            tbNextWhite.Text = next != null ? "Белый: " + next.WhiteDisplay : "Белый: -";
            tbNextRed.Text = next != null ? "Красный: " + next.RedDisplay : "Красный: -";

            lblWhiteIppon.Content = current != null ? current.IpponWhite.ToString() : "0";
            lblWhiteWazaari.Content = current != null ? current.WazaariWhite.ToString() : "0";
            lblWhitePenalty.Content = current != null ? current.PenaltyWhite.ToString() : "0";

            lblRedIppon.Content = current != null ? current.IpponRed.ToString() : "0";
            lblRedWazaari.Content = current != null ? current.WazaariRed.ToString() : "0";
            lblRedPenalty.Content = current != null ? current.PenaltyRed.ToString() : "0";

            tbMainTimer.Text = state.MainSecondsLeft + " s";
            tbHoldTimer.Text = state.HoldSecondsLeft + " s";
        }
    }
}