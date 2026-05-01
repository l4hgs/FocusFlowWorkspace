using FocusFlowWorkspace.Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FocusFlowWorkspace.Presentation
{
    public partial class SensoryTimerView : UserControl
    {
        private int _sessionLength = 25;
        private int _breakLength = 5;
        private bool _isSession = true;

        public SensoryTimerView()
        {
            InitializeComponent();
            // Hook into the global logic
            DashboardForm.TimerLogic.Updated += TimerLogic_Updated;
            DashboardForm.TimerLogic.Finished += TimerLogic_Finished;
        }

        private void TimerLogic_Updated(object sender, EventArgs e) => UpdateDisplay();
        private void TimerLogic_Finished(object sender, EventArgs e) => HandleTimerFinished();

        private void SensoryTimerView_Load(object sender, EventArgs e)
        {
            // Set initial state
            ResetToCurrentMode();
            UpdateLengthsDisplay();
        }

        private void UpdateDisplay()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(UpdateDisplay));
                return;
            }

            // Access the global TimerLogic instead of a local variable
            lblCountdown.Text = string.Format("{0:D2}:{1:D2}",
                DashboardForm.TimerLogic.Remaining.Minutes,
                DashboardForm.TimerLogic.Remaining.Seconds);
        }

        // Session Length Controls
        private void btnSessionPlus_Click(object sender, EventArgs e)
        {
            _sessionLength++;
            UpdateLengthsDisplay();
            if (_isSession) ResetToCurrentMode();
        }

        private void btnSessionMinus_Click(object sender, EventArgs e)
        {
            if (_sessionLength > 1) _sessionLength--;
            UpdateLengthsDisplay();
            if (_isSession) ResetToCurrentMode();
        }

        // Break Length Controls
        private void btnBreakPlus_Click(object sender, EventArgs e)
        {
            _breakLength++;
            UpdateLengthsDisplay();
            // If we are currently in a break, update the live countdown immediately
            if (!_isSession) ResetToCurrentMode();
        }

        private void btnBreakMinus_Click(object sender, EventArgs e)
        {
            if (_breakLength > 1) _breakLength--;
            UpdateLengthsDisplay();
            // If we are currently in a break, update the live countdown immediately
            if (!_isSession) ResetToCurrentMode();
        }

        // Update the small labels in the dark cards
        private void UpdateLengthsDisplay()
        {
            lblSessionLengthVal.Text = _sessionLength.ToString();
            lblBreakLengthVal.Text = _breakLength.ToString();
        }

        private void ResetToCurrentMode()
        {
            int minutes = _isSession ? _sessionLength : _breakLength;
            DashboardForm.TimerLogic.Reset(TimeSpan.FromMinutes(minutes));

            lblStatus.Text = _isSession ? "SESSION" : "BREAK";
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (DashboardForm.TimerLogic.IsRunning)
            {
                DashboardForm.TimerLogic.Stop();
                DashboardForm.StopGlobalTimer();
                btnStart.Text = "Start";
            }
            else
            {
                DashboardForm.TimerLogic.Start();
                DashboardForm.StartGlobalTimer();
                btnStart.Text = "Pause";
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            DashboardForm.StopGlobalTimer();
            DashboardForm.TimerLogic.Stop();
            btnStart.Text = "Start";
            ResetToCurrentMode();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            // Unsubscribe to prevent the timer from trying to update a deleted UI
            DashboardForm.TimerLogic.Updated -= TimerLogic_Updated;
            DashboardForm.TimerLogic.Finished -= TimerLogic_Finished;
            base.OnHandleDestroyed(e);
        }

        private void HandleTimerFinished()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(HandleTimerFinished));
                return;
            }

            Console.Beep(800, 150);

            _isSession = !_isSession;
            ResetToCurrentMode();

            // Tell the global logic and the background thread to start again
            DashboardForm.TimerLogic.Start();
            DashboardForm.StartGlobalTimer();

            btnStart.Text = "Pause";
        }
    }
}
