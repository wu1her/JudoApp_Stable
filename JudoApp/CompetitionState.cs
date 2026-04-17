using System;
using System.Collections.Generic;
using System.Windows.Threading;

namespace JudoApp
{
    public class MatchDisplayItem
    {
        public int MatchesID { get; set; }
        public int ParticipantGroupsID { get; set; }
        public int TatamiID { get; set; }

        public string GroupDisplay { get; set; }

        public int WhiteParticipantID { get; set; }
        public string WhiteDisplay { get; set; }

        public int RedParticipantID { get; set; }
        public string RedDisplay { get; set; }

        public int? WinnerParticipantID { get; set; }

        public int IpponWhite { get; set; }
        public int WazaariWhite { get; set; }
        public int PenaltyWhite { get; set; }

        public int IpponRed { get; set; }
        public int WazaariRed { get; set; }
        public int PenaltyRed { get; set; }

        public string MatchStatus { get; set; }
    }

    public class ScoreAction
    {
        public Action UndoAction { get; set; }
    }

    public sealed class CompetitionState
    {
        private static readonly CompetitionState _instance = new CompetitionState();
        public static CompetitionState Instance => _instance;

        private readonly DispatcherTimer _mainTimer;
        private readonly DispatcherTimer _holdTimer;

        private CompetitionState()
        {
            _mainTimer = new DispatcherTimer();
            _mainTimer.Interval = TimeSpan.FromSeconds(1);
            _mainTimer.Tick += MainTimer_Tick;

            _holdTimer = new DispatcherTimer();
            _holdTimer.Interval = TimeSpan.FromSeconds(1);
            _holdTimer.Tick += HoldTimer_Tick;

            ResetAll();
        }

        public event EventHandler StateChanged;

        public int SelectedTatamiNumber { get; set; }
        public int SelectedTatamiId { get; set; }

        public List<MatchDisplayItem> Matches { get; set; } = new List<MatchDisplayItem>();
        public int CurrentMatchIndex { get; set; }

        public int MainSecondsLeft { get; set; }
        public int HoldSecondsLeft { get; set; }

        public bool IsMainTimerRunning { get; set; }
        public bool IsHoldTimerRunning { get; set; }

        public Stack<ScoreAction> UndoStack { get; } = new Stack<ScoreAction>();

        public MatchDisplayItem CurrentMatch
        {
            get
            {
                if (Matches == null || Matches.Count == 0)
                    return null;

                if (CurrentMatchIndex < 0 || CurrentMatchIndex >= Matches.Count)
                    return null;

                return Matches[CurrentMatchIndex];
            }
        }

        public MatchDisplayItem NextMatch
        {
            get
            {
                if (Matches == null || Matches.Count == 0)
                    return null;

                int nextIndex = CurrentMatchIndex + 1;
                if (nextIndex < 0 || nextIndex >= Matches.Count)
                    return null;

                return Matches[nextIndex];
            }
        }

        public void NotifyChanged()
        {
            StateChanged?.Invoke(this, EventArgs.Empty);
        }

        public void StartMainTimer()
        {
            IsMainTimerRunning = true;
            _mainTimer.Start();
            NotifyChanged();
        }

        public void StopMainTimer()
        {
            IsMainTimerRunning = false;
            _mainTimer.Stop();
            NotifyChanged();
        }

        public void ToggleMainTimer()
        {
            if (IsMainTimerRunning)
                StopMainTimer();
            else
                StartMainTimer();
        }

        public void StartHoldTimer()
        {
            IsHoldTimerRunning = true;
            _holdTimer.Start();
            NotifyChanged();
        }

        public void StopHoldTimer()
        {
            IsHoldTimerRunning = false;
            _holdTimer.Stop();
            NotifyChanged();
        }

        public void ToggleHoldTimer()
        {
            if (IsHoldTimerRunning)
                StopHoldTimer();
            else
                StartHoldTimer();
        }

        public void ResetTimers()
        {
            MainSecondsLeft = 120;
            HoldSecondsLeft = 20;
            StopMainTimer();
            StopHoldTimer();
            NotifyChanged();
        }

        public void ResetAll()
        {
            SelectedTatamiNumber = 0;
            SelectedTatamiId = 0;
            Matches = new List<MatchDisplayItem>();
            CurrentMatchIndex = 0;
            MainSecondsLeft = 120;
            HoldSecondsLeft = 20;
            IsMainTimerRunning = false;
            IsHoldTimerRunning = false;
            UndoStack.Clear();
            _mainTimer.Stop();
            _holdTimer.Stop();
            NotifyChanged();
        }

        private void MainTimer_Tick(object sender, EventArgs e)
        {
            if (MainSecondsLeft > 0)
            {
                MainSecondsLeft--;
                NotifyChanged();
            }
            else
            {
                StopMainTimer();
            }
        }

        private void HoldTimer_Tick(object sender, EventArgs e)
        {
            if (HoldSecondsLeft > 0)
            {
                HoldSecondsLeft--;
                NotifyChanged();
            }
            else
            {
                StopHoldTimer();
            }
        }
    }
}