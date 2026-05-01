using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace FocusFlowWorkspace.Business
{
    public static class BionicProcessor
    {
        public static void ApplyEffect(RichTextBox rtb)
        {
            if (string.IsNullOrWhiteSpace(rtb.Text)) return;

            // 1. Prevent flickering and preserve current scroll position
            rtb.SuspendLayout();
            int originalSelection = rtb.SelectionStart;

            // 2. Clear previous formatting (set everything to Regular)
            rtb.SelectAll();
            rtb.SelectionFont = new Font(rtb.Font, FontStyle.Regular);

            // 3. Define the "Word" pattern (matches alphanumeric characters)
            // This ignores punctuation so we don't bold commas/periods.
            var wordPattern = new Regex(@"\b\w+\b");
            var matches = wordPattern.Matches(rtb.Text);

            foreach (Match match in matches)
            {
                string word = match.Value;
                int startIndex = match.Index;

                // 4. Calculate fixation (Bionic Reading standard is ~40-50%)
                // Min 1 char, but for very short words (1-3 chars), we bold the first char.
                int boldLength = (word.Length <= 3) ? 1 : (int)Math.Ceiling(word.Length * 0.5);

                // 5. Apply bolding to the fixation part
                rtb.Select(startIndex, boldLength);
                rtb.SelectionFont = new Font(rtb.Font, FontStyle.Bold);
            }

            // 6. Reset cursor to where it was
            rtb.SelectionStart = originalSelection;
            rtb.SelectionLength = 0;
            rtb.ResumeLayout();
        }
    }
}