using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FocusFlowWorkspace.Business; // For UIHelper

namespace FocusFlowWorkspace.Presentation
{
    public partial class AdaptiveReaderView : UserControl
    {
        private string _placeholderText = "Paste your text and read using Bionic Reading...";
        public AdaptiveReaderView()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void AdaptiveReaderView_Load(object sender, EventArgs e)
        {
            // Apply rounded corners to your main action button
            // (Assuming you've moved the RoundCorners method to a shared utility or copied it here)
            UIHelper.RoundCorners(btnGenerate, 12);

            // Set a subtle background color for the view
            this.BackColor = Color.FromArgb(249, 250, 251);
            rtbInput.BackColor = Color.White;

            // Initialize placeholder
            rtbInput.Text = _placeholderText;
            rtbInput.ForeColor = Color.Gray;

            // Setup Font Size Input
            numFontSize.Value = 12; // Default size
        }
        private void rtbInput_Enter(object sender, EventArgs e)
        {
            if (rtbInput.Text == _placeholderText)
            {
                rtbInput.Text = "";
                rtbInput.ForeColor = Color.Black;
            }
        }

        private void rtbInput_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbInput.Text))
            {
                rtbInput.Text = _placeholderText;
                rtbInput.ForeColor = Color.Gray;
            }
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            // Create a new font using the current family but the new size
            float newSize = (float)numFontSize.Value;
            rtbInput.Font = new Font(rtbInput.Font.FontFamily, newSize);
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            // Ensure we aren't processing the placeholder text
            if (rtbInput.Text != _placeholderText)
            {
                BionicProcessor.ApplyEffect(rtbInput);
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        // Lock window update via Win32 API for buttery smooth transitions
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wp, IntPtr lp);

        private void lblSubtitle_Click(object sender, EventArgs e)
        {

        }
    }
}
