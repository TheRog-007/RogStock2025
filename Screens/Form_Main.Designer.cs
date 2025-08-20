namespace RogStock2025.Screens
{
    partial class frmMain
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
            components = new System.ComponentModel.Container();
            TMRMenu = new System.Windows.Forms.Timer(components);
            PANOptions = new Panel();
            MNUOpenWindows = new MenuStrip();
            MNUWindows = new ToolStripMenuItem();
            PANMenu = new Panel();
            MNUMainMenu = new MenuStrip();
            MNUForms = new ToolStripMenuItem();
            MNUReports = new ToolStripMenuItem();
            MNUOperations = new ToolStripMenuItem();
            MNUArrangeWindows = new ToolStripMenuItem();
            MNUCascade = new ToolStripMenuItem();
            MNUHorizontal = new ToolStripMenuItem();
            MNUVertical = new ToolStripMenuItem();
            PANSections = new Panel();
            PANExit = new Panel();
            BTNExit = new Button();
            BTNShowHide = new Button();
            PANOptions.SuspendLayout();
            MNUOpenWindows.SuspendLayout();
            PANMenu.SuspendLayout();
            MNUMainMenu.SuspendLayout();
            PANSections.SuspendLayout();
            PANExit.SuspendLayout();
            SuspendLayout();
            // 
            // TMRMenu
            // 
            TMRMenu.Interval = 4000;
            TMRMenu.Tick += TMRMenu_Tick;
            // 
            // PANOptions
            // 
            PANOptions.BackColor = Color.Teal;
            PANOptions.Controls.Add(MNUOpenWindows);
            PANOptions.ForeColor = Color.White;
            PANOptions.Location = new Point(31, 0);
            PANOptions.Margin = new Padding(4);
            PANOptions.Name = "PANOptions";
            PANOptions.Size = new Size(268, 59);
            PANOptions.TabIndex = 8;
            // 
            // MNUOpenWindows
            // 
            MNUOpenWindows.BackColor = Color.SteelBlue;
            MNUOpenWindows.Items.AddRange(new ToolStripItem[] { MNUWindows });
            MNUOpenWindows.Location = new Point(0, 0);
            MNUOpenWindows.Name = "MNUOpenWindows";
            MNUOpenWindows.Size = new Size(268, 27);
            MNUOpenWindows.TabIndex = 1;
            MNUOpenWindows.Text = "menuStrip1";
            // 
            // MNUWindows
            // 
            MNUWindows.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            MNUWindows.ForeColor = Color.White;
            MNUWindows.Name = "MNUWindows";
            MNUWindows.Size = new Size(122, 23);
            MNUWindows.Text = "Open Windows";
            // 
            // PANMenu
            // 
            PANMenu.BackColor = Color.Teal;
            PANMenu.Controls.Add(MNUMainMenu);
            PANMenu.ForeColor = Color.White;
            PANMenu.Location = new Point(299, 0);
            PANMenu.Margin = new Padding(4);
            PANMenu.Name = "PANMenu";
            PANMenu.Size = new Size(383, 59);
            PANMenu.TabIndex = 9;
            // 
            // MNUMainMenu
            // 
            MNUMainMenu.BackColor = Color.SteelBlue;
            MNUMainMenu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            MNUMainMenu.Items.AddRange(new ToolStripItem[] { MNUForms, MNUReports, MNUOperations, MNUArrangeWindows });
            MNUMainMenu.Location = new Point(0, 0);
            MNUMainMenu.Name = "MNUMainMenu";
            MNUMainMenu.RenderMode = ToolStripRenderMode.System;
            MNUMainMenu.Size = new Size(383, 27);
            MNUMainMenu.TabIndex = 0;
            MNUMainMenu.Text = "menuStrip1";
            // 
            // MNUForms
            // 
            MNUForms.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            MNUForms.ForeColor = Color.White;
            MNUForms.Name = "MNUForms";
            MNUForms.Size = new Size(68, 23);
            MNUForms.Text = "Forrms";
            // 
            // MNUReports
            // 
            MNUReports.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            MNUReports.ForeColor = Color.White;
            MNUReports.Name = "MNUReports";
            MNUReports.Size = new Size(73, 23);
            MNUReports.Text = "Reports";
            // 
            // MNUOperations
            // 
            MNUOperations.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            MNUOperations.ForeColor = Color.White;
            MNUOperations.Name = "MNUOperations";
            MNUOperations.Size = new Size(95, 23);
            MNUOperations.Text = "Operations";
            // 
            // MNUArrangeWindows
            // 
            MNUArrangeWindows.DropDownItems.AddRange(new ToolStripItem[] { MNUCascade, MNUHorizontal, MNUVertical });
            MNUArrangeWindows.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            MNUArrangeWindows.ForeColor = Color.White;
            MNUArrangeWindows.Name = "MNUArrangeWindows";
            MNUArrangeWindows.Size = new Size(141, 23);
            MNUArrangeWindows.Text = "Arrange Windows";
            MNUArrangeWindows.Visible = false;
            // 
            // MNUCascade
            // 
            MNUCascade.ForeColor = Color.White;
            MNUCascade.Name = "MNUCascade";
            MNUCascade.Size = new Size(180, 24);
            MNUCascade.Text = "Cascade";
            MNUCascade.Click += MNUCascade_Click;
            // 
            // MNUHorizontal
            // 
            MNUHorizontal.ForeColor = Color.White;
            MNUHorizontal.Name = "MNUHorizontal";
            MNUHorizontal.Size = new Size(180, 24);
            MNUHorizontal.Text = "Horizontal";
            MNUHorizontal.Click += MNUHorizontal_Click;
            // 
            // MNUVertical
            // 
            MNUVertical.ForeColor = Color.White;
            MNUVertical.Name = "MNUVertical";
            MNUVertical.Size = new Size(180, 24);
            MNUVertical.Text = "Vertical";
            MNUVertical.Click += MNUVertical_Click;
            // 
            // PANSections
            // 
            PANSections.BackColor = Color.Teal;
            PANSections.Controls.Add(PANExit);
            PANSections.ForeColor = Color.White;
            PANSections.Location = new Point(0, 55);
            PANSections.Margin = new Padding(4);
            PANSections.Name = "PANSections";
            PANSections.Size = new Size(152, 488);
            PANSections.TabIndex = 10;
            // 
            // PANExit
            // 
            PANExit.Controls.Add(BTNExit);
            PANExit.Location = new Point(1, 432);
            PANExit.Name = "PANExit";
            PANExit.Size = new Size(142, 48);
            PANExit.TabIndex = 11;
            // 
            // BTNExit
            // 
            BTNExit.FlatAppearance.BorderColor = Color.White;
            BTNExit.FlatAppearance.MouseDownBackColor = Color.ForestGreen;
            BTNExit.FlatAppearance.MouseOverBackColor = Color.OliveDrab;
            BTNExit.FlatStyle = FlatStyle.Flat;
            BTNExit.Font = new Font("Segoe UI Black", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BTNExit.Location = new Point(9, 11);
            BTNExit.Name = "BTNExit";
            BTNExit.Size = new Size(124, 27);
            BTNExit.TabIndex = 1;
            BTNExit.Text = "Exit";
            BTNExit.UseVisualStyleBackColor = true;
            BTNExit.Click += BTNExit_Click;
            // 
            // BTNShowHide
            // 
            BTNShowHide.BackColor = Color.CadetBlue;
            BTNShowHide.FlatAppearance.MouseDownBackColor = Color.LightGreen;
            BTNShowHide.FlatAppearance.MouseOverBackColor = Color.DeepSkyBlue;
            BTNShowHide.FlatStyle = FlatStyle.Flat;
            BTNShowHide.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BTNShowHide.ForeColor = Color.SteelBlue;
            BTNShowHide.Location = new Point(0, 0);
            BTNShowHide.Margin = new Padding(4);
            BTNShowHide.Name = "BTNShowHide";
            BTNShowHide.Size = new Size(33, 58);
            BTNShowHide.TabIndex = 11;
            BTNShowHide.UseVisualStyleBackColor = false;
            BTNShowHide.Click += BTNShowHide_Click;
            BTNShowHide.Paint += BTNShowHide_Paint;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkKhaki;
            ClientSize = new Size(1576, 923);
            Controls.Add(BTNShowHide);
            Controls.Add(PANMenu);
            Controls.Add(PANSections);
            Controls.Add(PANOptions);
            Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            IsMdiContainer = true;
            MainMenuStrip = MNUMainMenu;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "frmMain";
            Text = "RogStock 2025";
            FormClosing += frmMain_FormClosing;
            Load += frmMain_Load;
            PANOptions.ResumeLayout(false);
            PANOptions.PerformLayout();
            MNUOpenWindows.ResumeLayout(false);
            MNUOpenWindows.PerformLayout();
            PANMenu.ResumeLayout(false);
            PANMenu.PerformLayout();
            MNUMainMenu.ResumeLayout(false);
            MNUMainMenu.PerformLayout();
            PANSections.ResumeLayout(false);
            PANExit.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer TMRMenu;
        private System.Windows.Forms.Panel PANOptions;
        private System.Windows.Forms.Panel PANMenu;
        private System.Windows.Forms.Panel PANSections;
        private System.Windows.Forms.Button BTNShowHide;
        private System.Windows.Forms.ComboBox CMBOpenScreens;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MenuStrip MNUMainMenu;
        private System.Windows.Forms.ToolStripMenuItem MNUForms;
        private System.Windows.Forms.ToolStripMenuItem MNUReports;
        private System.Windows.Forms.ToolStripMenuItem MNUOperations;
        private Panel PANExit;
        private Button BTNExit;
        private MenuStrip MNUOpenWindows;
        private ToolStripMenuItem MNUWindows;
        private ToolStripMenuItem MNUArrangeWindows;
        private ToolStripMenuItem MNUCascade;
        private ToolStripMenuItem MNUHorizontal;
        private ToolStripMenuItem MNUVertical;
    }
}