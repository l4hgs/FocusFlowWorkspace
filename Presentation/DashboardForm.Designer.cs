namespace FocusFlowWorkspace.Presentation
{
    partial class DashboardForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardForm));
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.pnlMainContent = new System.Windows.Forms.Panel();
            this.btnTimer = new System.Windows.Forms.Button();
            this.btnDecomposer = new System.Windows.Forms.Button();
            this.btnReader = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.PageTransitionTimer = new System.Windows.Forms.Timer(this.components);
            this.pnlSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.SystemColors.ControlLight;
            this.pnlSidebar.Controls.Add(this.btnTimer);
            this.pnlSidebar.Controls.Add(this.btnDecomposer);
            this.pnlSidebar.Controls.Add(this.btnReader);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(112, 829);
            this.pnlSidebar.TabIndex = 0;
            this.pnlSidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlSidebar_Paint);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "hamburger.png");
            this.imageList1.Images.SetKeyName(1, "dashboard.png");
            this.imageList1.Images.SetKeyName(2, "hourglass.png");
            this.imageList1.Images.SetKeyName(3, "banana.png");
            this.imageList1.Images.SetKeyName(4, "stack-of-books.png");
            this.imageList1.Images.SetKeyName(5, "home.png");
            // 
            // pnlMainContent
            // 
            this.pnlMainContent.Location = new System.Drawing.Point(112, 0);
            this.pnlMainContent.Margin = new System.Windows.Forms.Padding(0);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.Size = new System.Drawing.Size(1488, 829);
            this.pnlMainContent.TabIndex = 1;
            this.pnlMainContent.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMainContent_Paint);
            // 
            // btnTimer
            // 
            this.btnTimer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimer.FlatAppearance.BorderSize = 0;
            this.btnTimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimer.ImageIndex = 2;
            this.btnTimer.ImageList = this.imageList1;
            this.btnTimer.Location = new System.Drawing.Point(25, 450);
            this.btnTimer.Name = "btnTimer";
            this.btnTimer.Size = new System.Drawing.Size(63, 70);
            this.btnTimer.TabIndex = 4;
            this.btnTimer.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnTimer.UseVisualStyleBackColor = true;
            this.btnTimer.Click += new System.EventHandler(this.btnSensoryTimer_Click);
            // 
            // btnDecomposer
            // 
            this.btnDecomposer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDecomposer.FlatAppearance.BorderSize = 0;
            this.btnDecomposer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDecomposer.ImageIndex = 3;
            this.btnDecomposer.ImageList = this.imageList1;
            this.btnDecomposer.Location = new System.Drawing.Point(25, 339);
            this.btnDecomposer.Name = "btnDecomposer";
            this.btnDecomposer.Size = new System.Drawing.Size(63, 70);
            this.btnDecomposer.TabIndex = 3;
            this.btnDecomposer.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDecomposer.UseVisualStyleBackColor = true;
            this.btnDecomposer.Click += new System.EventHandler(this.btnTaskDecomposer_Click);
            // 
            // btnReader
            // 
            this.btnReader.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReader.FlatAppearance.BorderSize = 0;
            this.btnReader.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReader.ImageIndex = 4;
            this.btnReader.ImageList = this.imageList1;
            this.btnReader.Location = new System.Drawing.Point(25, 229);
            this.btnReader.Name = "btnReader";
            this.btnReader.Size = new System.Drawing.Size(63, 70);
            this.btnReader.TabIndex = 2;
            this.btnReader.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnReader.UseVisualStyleBackColor = true;
            this.btnReader.Click += new System.EventHandler(this.btnAdaptiveReader_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.ImageIndex = 5;
            this.btnDashboard.ImageList = this.imageList1;
            this.btnDashboard.Location = new System.Drawing.Point(25, 134);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(63, 70);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDashboard.UseVisualStyleBackColor = true;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // PageTransitionTimer
            // 
            this.PageTransitionTimer.Interval = 1;
            this.PageTransitionTimer.Tick += new System.EventHandler(this.PageTransitionTimer_Tick);
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1600, 829);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlMainContent);
            this.Name = "DashboardForm";
            this.Text = "DashboardForm";
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlMainContent;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Button btnTimer;
        private System.Windows.Forms.Button btnDecomposer;
        private System.Windows.Forms.Button btnReader;
        private System.Windows.Forms.Timer PageTransitionTimer;
    }
}