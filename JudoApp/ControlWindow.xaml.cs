using System;
using System.Windows;

namespace JudoApp
{
    public partial class ControlWindow : Window
    {
        public ControlWindow()
        {
            InitializeComponent();

            Loaded += ControlWindow_Loaded;
            Closed += ControlWindow_Closed;

            btnBack.Click += BtnBack_Click;
            btnLoadTatami.Click += BtnLoadTatami_Click;
            btnToggleMainTimer.Click += BtnToggleMainTimer_Click;
            btnToggleHoldTimer.Click += BtnToggleHoldTimer_Click;
            btnWhiteWazaari.Click += (s, e) => AddActionWhiteWazaari();
            btnRedWazaari.Click += (s, e) => AddActionRedWazaari();
            btnWhiteIppon.Click += (s, e) => AddActionWhiteIppon();
            btnRedIppon.Click += (s, e) => AddActionRedIppon();
            btnWhitePenalty.Click += (s, e) => AddActionWhitePenalty();
            btnRedPenalty.Click += (s, e) => AddActionRedPenalty();
            btnUndo.Click += BtnUndo_Click;
            btnEndMatch.Click += BtnEndMatch_Click;
        }

        private void ControlWindow_Loaded(object sender, RoutedEventArgs e)
        {
            CompetitionState.Instance.StateChanged += Instance_StateChanged;
            RefreshWindowHeader();
        }

        private void ControlWindow_Closed(object sender, EventArgs e)
        {
            CompetitionState.Instance.StateChanged -= Instance_StateChanged;
        }

        private void Instance_StateChanged(object sender, EventArgs e)
        {
            RefreshWindowHeader();
        }

        private void RefreshWindowHeader()
        {
            tbTatamiTitle.Text = CompetitionState.Instance.SelectedTatamiNumber > 0
                ? "ТАТАМИ " + CompetitionState.Instance.SelectedTatamiNumber
                : "ТАТАМИ -";
        }

        private void BtnLoadTatami_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(tbTatamiNumber.Text.Trim(), out int tatamiNumber) || tatamiNumber <= 0)
            {
                MessageBox.Show("Введите корректный номер татами.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int? tatamiId = CompetitionRepository.GetTatamiIdByNumber(tatamiNumber);
            if (!tatamiId.HasValue)
            {
                MessageBox.Show("Татами с таким номером не найден.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            CompetitionState.Instance.SelectedTatamiNumber = tatamiNumber;
            CompetitionState.Instance.SelectedTatamiId = tatamiId.Value;
            CompetitionState.Instance.Matches = CompetitionRepository.GetMatchesByTatami(tatamiId.Value);
            CompetitionState.Instance.CurrentMatchIndex = 0;
            CompetitionState.Instance.UndoStack.Clear();
            CompetitionState.Instance.ResetTimers();
            CompetitionState.Instance.NotifyChanged();

            if (CompetitionState.Instance.CurrentMatch == null)
            {
                MessageBox.Show("Для этого татами нет матчей.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnToggleMainTimer_Click(object sender, RoutedEventArgs e)
        {
            if (CompetitionState.Instance.CurrentMatch == null)
            {
                MessageBox.Show("Сначала загрузите татами и матч.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            CompetitionState.Instance.ToggleMainTimer();
        }

        private void BtnToggleHoldTimer_Click(object sender, RoutedEventArgs e)
        {
            if (CompetitionState.Instance.CurrentMatch == null)
            {
                MessageBox.Show("Сначала загрузите татами и матч.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            CompetitionState.Instance.ToggleHoldTimer();
        }

        private bool EnsureCurrentMatch()
        {
            if (CompetitionState.Instance.CurrentMatch != null)
                return true;

            MessageBox.Show("Нет текущей схватки.", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return false;
        }

        private void PushUndo(Action undoAction)
        {
            CompetitionState.Instance.UndoStack.Push(new ScoreAction { UndoAction = undoAction });
        }

        private void AddActionWhiteWazaari()
        {
            if (!EnsureCurrentMatch()) return;
            CompetitionState.Instance.CurrentMatch.WazaariWhite++;
            PushUndo(() => CompetitionState.Instance.CurrentMatch.WazaariWhite--);
            CompetitionState.Instance.NotifyChanged();
        }

        private void AddActionRedWazaari()
        {
            if (!EnsureCurrentMatch()) return;
            CompetitionState.Instance.CurrentMatch.WazaariRed++;
            PushUndo(() => CompetitionState.Instance.CurrentMatch.WazaariRed--);
            CompetitionState.Instance.NotifyChanged();
        }

        private void AddActionWhiteIppon()
        {
            if (!EnsureCurrentMatch()) return;
            CompetitionState.Instance.CurrentMatch.IpponWhite++;
            PushUndo(() => CompetitionState.Instance.CurrentMatch.IpponWhite--);
            CompetitionState.Instance.NotifyChanged();
        }

        private void AddActionRedIppon()
        {
            if (!EnsureCurrentMatch()) return;
            CompetitionState.Instance.CurrentMatch.IpponRed++;
            PushUndo(() => CompetitionState.Instance.CurrentMatch.IpponRed--);
            CompetitionState.Instance.NotifyChanged();
        }

        private void AddActionWhitePenalty()
        {
            if (!EnsureCurrentMatch()) return;
            CompetitionState.Instance.CurrentMatch.PenaltyWhite++;
            PushUndo(() => CompetitionState.Instance.CurrentMatch.PenaltyWhite--);
            CompetitionState.Instance.NotifyChanged();
        }

        private void AddActionRedPenalty()
        {
            if (!EnsureCurrentMatch()) return;
            CompetitionState.Instance.CurrentMatch.PenaltyRed++;
            PushUndo(() => CompetitionState.Instance.CurrentMatch.PenaltyRed--);
            CompetitionState.Instance.NotifyChanged();
        }

        private void BtnUndo_Click(object sender, RoutedEventArgs e)
        {
            if (CompetitionState.Instance.UndoStack.Count == 0)
                return;

            ScoreAction action = CompetitionState.Instance.UndoStack.Pop();
            action.UndoAction?.Invoke();
            CompetitionState.Instance.NotifyChanged();
        }

        private void BtnEndMatch_Click(object sender, RoutedEventArgs e)
        {
            MatchDisplayItem match = CompetitionState.Instance.CurrentMatch;
            if (match == null)
            {
                MessageBox.Show("Нет текущей схватки.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            match.WinnerParticipantID = CompetitionRepository.DetermineWinner(match);
            match.MatchStatus = "Completed";

            try
            {
                CompetitionRepository.SaveMatchResult(match);

                CompetitionState.Instance.UndoStack.Clear();
                CompetitionState.Instance.StopMainTimer();
                CompetitionState.Instance.StopHoldTimer();

                CompetitionState.Instance.CurrentMatchIndex++;
                CompetitionState.Instance.ResetTimers();
                CompetitionState.Instance.NotifyChanged();

                if (CompetitionState.Instance.CurrentMatch == null)
                {
                    MessageBox.Show("Все схватки на этом татами завершены.", "Готово",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения результата.\n\n" + ex.Message,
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