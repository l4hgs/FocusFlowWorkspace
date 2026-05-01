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
    public partial class DashboardForm : Form
    {
        private UserControl _nextView;
        private int _animationSpeed = 67; // Adjust this for faster/slower movement
                                          // These stay alive for the entire duration the app is open
        
        public static CountdownTimer TimerLogic = new CountdownTimer();
        private static System.Timers.Timer _backgroundTimer;

        public DashboardForm()
        {
            InitializeComponent();
            SetupGlobalTimer();
           
            // Load the dashboard by default on startup
            Navigation(new DashboardView());
        }



        private void SetupGlobalTimer()
        {
            _backgroundTimer = new System.Timers.Timer(1000);
            _backgroundTimer.Elapsed += (s, e) => TimerLogic.Tick();
            _backgroundTimer.AutoReset = true;
        }

        public static void StartGlobalTimer() => _backgroundTimer.Start();
        public static void StopGlobalTimer() => _backgroundTimer.Stop();

        public void Navigation(UserControl view)
        {
            _nextView = view;

            // 1. Position the new view at the bottom of the panel (off-screen)
            _nextView.Top = pnlMainContent.Height;
            _nextView.Left = 0;
            _nextView.Width = pnlMainContent.Width;
            _nextView.Height = pnlMainContent.Height;

            // 2. Add it to the panel WITHOUT clearing old ones yet
            pnlMainContent.Controls.Add(_nextView);
            _nextView.BringToFront();

            // 3. Start the animation
            PageTransitionTimer.Start();
        }
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            Navigation(new DashboardView());
        }

        private void btnAdaptiveReader_Click(object sender, EventArgs e)
        {
            Navigation(new AdaptiveReaderView());
        }

        private void btnTaskDecomposer_Click(object sender, EventArgs e)
        {
            Navigation(new TaskDecomposerView());
        }

        private void btnSensoryTimer_Click(object sender, EventArgs e)
        {
            Navigation(new SensoryTimerView());
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {

        }

        private void pnlMainContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }
        private void PageTransitionTimer_Tick(object sender, EventArgs e)
        {
            if (_nextView != null)
            {
                // Move the view up
                _nextView.Top -= _animationSpeed;

                // Check if it has reached the top
                if (_nextView.Top <= 0)
                {
                    _nextView.Top = 0;
                    _nextView.Dock = DockStyle.Fill;
                    PageTransitionTimer.Stop();

                    // NOW clear the old controls that are hidden behind it
                    foreach (Control ctrl in pnlMainContent.Controls)
                    {
                        if (ctrl != _nextView)
                        {
                            pnlMainContent.Controls.Remove(ctrl);
                            ctrl.Dispose(); // Clean up memory
                        }
                    }
                }
            }
        }
    }
}
