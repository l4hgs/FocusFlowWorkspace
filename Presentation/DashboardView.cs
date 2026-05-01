using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using FocusFlowWorkspace.Business;

namespace FocusFlowWorkspace.Presentation
{
    public partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnStartReading_Click(object sender, EventArgs e)
        {
            // Access the main form and use the existing Navigation method
            if (this.ParentForm is DashboardForm mainForm)
            {
                mainForm.Navigation(new AdaptiveReaderView());
            }
        }

        private void btnStartDecomposing_Click(object sender, EventArgs e)
        {
            if (this.ParentForm is DashboardForm mainForm)
            {
                mainForm.Navigation(new TaskDecomposerView());
            }
        }

        private void btnStartTimer_Click(object sender, EventArgs e)
        {
            if (this.ParentForm is DashboardForm mainForm)
            {
                mainForm.Navigation(new SensoryTimerView());
            }
        }

        private void DashboardView_Load(object sender, EventArgs e)
        {
            UIHelper.RoundCorners(pnlCard1, 30);
            UIHelper.RoundCorners(pnlCard2, 30);
            UIHelper.RoundCorners(pnlCard3, 30);

            UIHelper.RoundCorners(btnStartReading, 12);
            UIHelper.RoundCorners(btnStartDecomposing, 12);
            UIHelper.RoundCorners(btnStartTimer, 12);
        }

        private void pnlCard2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnMenuToggle_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click_1(object sender, EventArgs e)
        {

        }

        private void PageTransitionTimer_Tick(object sender, EventArgs e)
        {

        }

        private void description1_Click(object sender, EventArgs e)
        {

        }
    }
}
