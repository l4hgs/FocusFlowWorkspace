namespace FocusFlowWorkspace.Presentation
{
    partial class SensoryTimerView
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblSessionLength = new System.Windows.Forms.Label();
            this.lblSessionLengthVal = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSessionPlus = new System.Windows.Forms.Button();
            this.pnlSessionLength = new System.Windows.Forms.Panel();
            this.pnlBreakLength = new System.Windows.Forms.Panel();
            this.lblBreakLength = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblBreakLengthVal = new System.Windows.Forms.Label();
            this.btnBreakPlus = new System.Windows.Forms.Button();
            this.btnBreakMinus = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.pnlTimerCard = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblCountdown = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnSessionMinus = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.pnlSessionLength.SuspendLayout();
            this.pnlBreakLength.SuspendLayout();
            this.panel2.SuspendLayout();
            this.pnlTimerCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1426, 805);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "timer";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(1429, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "timer";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "timer";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 805);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "timer";
            // 
            // lblSessionLength
            // 
            this.lblSessionLength.AutoSize = true;
            this.lblSessionLength.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSessionLength.ForeColor = System.Drawing.Color.White;
            this.lblSessionLength.Location = new System.Drawing.Point(32, 120);
            this.lblSessionLength.Name = "lblSessionLength";
            this.lblSessionLength.Size = new System.Drawing.Size(269, 37);
            this.lblSessionLength.TabIndex = 14;
            this.lblSessionLength.Text = "Session Length";
            // 
            // lblSessionLengthVal
            // 
            this.lblSessionLengthVal.AutoSize = true;
            this.lblSessionLengthVal.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSessionLengthVal.Location = new System.Drawing.Point(103, 25);
            this.lblSessionLengthVal.Name = "lblSessionLengthVal";
            this.lblSessionLengthVal.Size = new System.Drawing.Size(35, 37);
            this.lblSessionLengthVal.TabIndex = 12;
            this.lblSessionLengthVal.Text = "5";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.btnSessionMinus);
            this.panel1.Controls.Add(this.lblSessionLengthVal);
            this.panel1.Controls.Add(this.btnSessionPlus);
            this.panel1.Location = new System.Drawing.Point(48, 17);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(242, 100);
            this.panel1.TabIndex = 13;
            // 
            // btnSessionPlus
            // 
            this.btnSessionPlus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSessionPlus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSessionPlus.Location = new System.Drawing.Point(162, 23);
            this.btnSessionPlus.Name = "btnSessionPlus";
            this.btnSessionPlus.Size = new System.Drawing.Size(54, 46);
            this.btnSessionPlus.TabIndex = 1;
            this.btnSessionPlus.Text = "+";
            this.btnSessionPlus.UseVisualStyleBackColor = true;
            this.btnSessionPlus.Click += new System.EventHandler(this.btnSessionPlus_Click);
            // 
            // pnlSessionLength
            // 
            this.pnlSessionLength.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.pnlSessionLength.Controls.Add(this.lblSessionLength);
            this.pnlSessionLength.Controls.Add(this.panel1);
            this.pnlSessionLength.Location = new System.Drawing.Point(458, 355);
            this.pnlSessionLength.Name = "pnlSessionLength";
            this.pnlSessionLength.Size = new System.Drawing.Size(338, 172);
            this.pnlSessionLength.TabIndex = 11;
            // 
            // pnlBreakLength
            // 
            this.pnlBreakLength.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.pnlBreakLength.Controls.Add(this.lblBreakLength);
            this.pnlBreakLength.Controls.Add(this.panel2);
            this.pnlBreakLength.Location = new System.Drawing.Point(46, 355);
            this.pnlBreakLength.Name = "pnlBreakLength";
            this.pnlBreakLength.Size = new System.Drawing.Size(338, 172);
            this.pnlBreakLength.TabIndex = 10;
            // 
            // lblBreakLength
            // 
            this.lblBreakLength.AutoSize = true;
            this.lblBreakLength.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBreakLength.ForeColor = System.Drawing.Color.White;
            this.lblBreakLength.Location = new System.Drawing.Point(53, 120);
            this.lblBreakLength.Name = "lblBreakLength";
            this.lblBreakLength.Size = new System.Drawing.Size(233, 37);
            this.lblBreakLength.TabIndex = 13;
            this.lblBreakLength.Text = "Break Length";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.lblBreakLengthVal);
            this.panel2.Controls.Add(this.btnBreakPlus);
            this.panel2.Controls.Add(this.btnBreakMinus);
            this.panel2.Location = new System.Drawing.Point(46, 17);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(242, 100);
            this.panel2.TabIndex = 7;
            // 
            // lblBreakLengthVal
            // 
            this.lblBreakLengthVal.AutoSize = true;
            this.lblBreakLengthVal.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBreakLengthVal.Location = new System.Drawing.Point(103, 25);
            this.lblBreakLengthVal.Name = "lblBreakLengthVal";
            this.lblBreakLengthVal.Size = new System.Drawing.Size(35, 37);
            this.lblBreakLengthVal.TabIndex = 12;
            this.lblBreakLengthVal.Text = "5";
            // 
            // btnBreakPlus
            // 
            this.btnBreakPlus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBreakPlus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBreakPlus.Location = new System.Drawing.Point(162, 26);
            this.btnBreakPlus.Name = "btnBreakPlus";
            this.btnBreakPlus.Size = new System.Drawing.Size(54, 46);
            this.btnBreakPlus.TabIndex = 1;
            this.btnBreakPlus.Text = "+";
            this.btnBreakPlus.UseVisualStyleBackColor = true;
            this.btnBreakPlus.Click += new System.EventHandler(this.btnBreakPlus_Click);
            // 
            // btnBreakMinus
            // 
            this.btnBreakMinus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBreakMinus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBreakMinus.Location = new System.Drawing.Point(24, 23);
            this.btnBreakMinus.Name = "btnBreakMinus";
            this.btnBreakMinus.Size = new System.Drawing.Size(54, 46);
            this.btnBreakMinus.TabIndex = 0;
            this.btnBreakMinus.Text = "-";
            this.btnBreakMinus.UseVisualStyleBackColor = true;
            this.btnBreakMinus.Click += new System.EventHandler(this.btnBreakMinus_Click);
            // 
            // btnReset
            // 
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.Location = new System.Drawing.Point(458, 248);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(169, 78);
            this.btnReset.TabIndex = 9;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnStart
            // 
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStart.Location = new System.Drawing.Point(215, 248);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(169, 78);
            this.btnStart.TabIndex = 8;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // pnlTimerCard
            // 
            this.pnlTimerCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTimerCard.Controls.Add(this.pnlSessionLength);
            this.pnlTimerCard.Controls.Add(this.pnlBreakLength);
            this.pnlTimerCard.Controls.Add(this.btnReset);
            this.pnlTimerCard.Controls.Add(this.btnStart);
            this.pnlTimerCard.Controls.Add(this.lblStatus);
            this.pnlTimerCard.Controls.Add(this.lblCountdown);
            this.pnlTimerCard.Location = new System.Drawing.Point(314, 187);
            this.pnlTimerCard.Name = "pnlTimerCard";
            this.pnlTimerCard.Size = new System.Drawing.Size(842, 575);
            this.pnlTimerCard.TabIndex = 7;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(351, 16);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(143, 37);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "SESSION";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblCountdown
            // 
            this.lblCountdown.AutoSize = true;
            this.lblCountdown.Font = new System.Drawing.Font("Consolas", 72F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountdown.Location = new System.Drawing.Point(118, 38);
            this.lblCountdown.Name = "lblCountdown";
            this.lblCountdown.Size = new System.Drawing.Size(625, 225);
            this.lblCountdown.TabIndex = 7;
            this.lblCountdown.Text = "25:00";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.SystemColors.Window;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.Location = new System.Drawing.Point(113, 126);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(525, 37);
            this.lblSubtitle.TabIndex = 9;
            this.lblSubtitle.Text = "Boost your productivity using Sensory Timer";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(107, 48);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(430, 78);
            this.lblTitle.TabIndex = 8;
            this.lblTitle.Text = "Sensory Timer";
            // 
            // btnSessionMinus
            // 
            this.btnSessionMinus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSessionMinus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSessionMinus.Location = new System.Drawing.Point(27, 23);
            this.btnSessionMinus.Name = "btnSessionMinus";
            this.btnSessionMinus.Size = new System.Drawing.Size(54, 46);
            this.btnSessionMinus.TabIndex = 13;
            this.btnSessionMinus.Text = "-";
            this.btnSessionMinus.UseVisualStyleBackColor = true;
            this.btnSessionMinus.Click += new System.EventHandler(this.btnSessionMinus_Click);
            // 
            // SensoryTimerView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlTimerCard);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "SensoryTimerView";
            this.Size = new System.Drawing.Size(1488, 830);
            this.Load += new System.EventHandler(this.SensoryTimerView_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlSessionLength.ResumeLayout(false);
            this.pnlSessionLength.PerformLayout();
            this.pnlBreakLength.ResumeLayout(false);
            this.pnlBreakLength.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.pnlTimerCard.ResumeLayout(false);
            this.pnlTimerCard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblSessionLength;
        private System.Windows.Forms.Label lblSessionLengthVal;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnSessionPlus;
        private System.Windows.Forms.Panel pnlSessionLength;
        private System.Windows.Forms.Panel pnlBreakLength;
        private System.Windows.Forms.Label lblBreakLength;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblBreakLengthVal;
        private System.Windows.Forms.Button btnBreakPlus;
        private System.Windows.Forms.Button btnBreakMinus;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Panel pnlTimerCard;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblCountdown;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnSessionMinus;
    }
}
