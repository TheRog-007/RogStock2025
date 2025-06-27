namespace RogStock2025_Utilities.Screens
{
    partial class frmMain_Utilities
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain_Utilities));
            TMRMenu = new System.Windows.Forms.Timer(components);
            TLSMenu = new ToolStrip();
            toolStripLabel1 = new ToolStripLabel();
            TSCMBOpenForms = new ToolStripComboBox();
            toolStripSeparator1 = new ToolStripSeparator();
            TSDDBMenu = new ToolStripDropDownButton();
            MNUSections = new ToolStripMenuItem();
            MNUGroups = new ToolStripMenuItem();
            MNUMenuItems = new ToolStripMenuItem();
            MNUSecurity = new ToolStripMenuItem();
            MNULogins = new ToolStripDropDownButton();
            MNULoginMaintenance = new ToolStripMenuItem();
            toolStripDropDownButton2 = new ToolStripDropDownButton();
            MNUUomMassReplace = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            toolStripSeparator3 = new ToolStripSeparator();
            BTNExit = new ToolStripButton();
            toolStripSeparator4 = new ToolStripSeparator();
            BTNShowMenu = new Button();
            TLSMenu.SuspendLayout();
            SuspendLayout();
            // 
            // TMRMenu
            // 
            TMRMenu.Enabled = true;
            TMRMenu.Tick += timer1_Tick;
            // 
            // TLSMenu
            // 
            TLSMenu.AutoSize = false;
            TLSMenu.Dock = DockStyle.Left;
            TLSMenu.Items.AddRange(new ToolStripItem[] { toolStripLabel1, TSCMBOpenForms, toolStripSeparator1, TSDDBMenu, MNULogins, toolStripDropDownButton2, toolStripSeparator3, BTNExit, toolStripSeparator4 });
            TLSMenu.Location = new Point(0, 0);
            TLSMenu.Name = "TLSMenu";
            TLSMenu.Size = new Size(163, 865);
            TLSMenu.Stretch = true;
            TLSMenu.TabIndex = 4;
            TLSMenu.Paint += TLSMenu_Paint;
            TLSMenu.Leave += TLSMenu_Leave;
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Font = new Font("Segoe UI", 10F);
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(161, 19);
            toolStripLabel1.Text = "Open Screens";
            // 
            // TSCMBOpenForms
            // 
            TSCMBOpenForms.Name = "TSCMBOpenForms";
            TSCMBOpenForms.Size = new Size(159, 23);
            TSCMBOpenForms.SelectedIndexChanged += TSCMBOpenForms_SelectedIndexChanged;
            TSCMBOpenForms.KeyDown += TSCMBOpenForms_KeyDown;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(161, 6);
            // 
            // TSDDBMenu
            // 
            TSDDBMenu.BackgroundImageLayout = ImageLayout.None;
            TSDDBMenu.DisplayStyle = ToolStripItemDisplayStyle.Text;
            TSDDBMenu.DropDownItems.AddRange(new ToolStripItem[] { MNUSections, MNUGroups, MNUMenuItems, MNUSecurity });
            TSDDBMenu.Font = new Font("Segoe UI", 10F);
            TSDDBMenu.Image = (Image)resources.GetObject("TSDDBMenu.Image");
            TSDDBMenu.ImageTransparentColor = Color.Magenta;
            TSDDBMenu.Name = "TSDDBMenu";
            TSDDBMenu.Size = new Size(161, 23);
            TSDDBMenu.Text = "Menu";
            // 
            // MNUSections
            // 
            MNUSections.Name = "MNUSections";
            MNUSections.Size = new Size(180, 24);
            MNUSections.Text = "Sections";
            MNUSections.Click += MNUSections_Click;
            // 
            // MNUGroups
            // 
            MNUGroups.Name = "MNUGroups";
            MNUGroups.Size = new Size(180, 24);
            MNUGroups.Text = "Groups";
            MNUGroups.Click += MNUGroups_Click;
            // 
            // MNUMenuItems
            // 
            MNUMenuItems.Name = "MNUMenuItems";
            MNUMenuItems.Size = new Size(180, 24);
            MNUMenuItems.Text = "Menu Items";
            MNUMenuItems.Click += MNUMenuItems_Click;
            // 
            // MNUSecurity
            // 
            MNUSecurity.Name = "MNUSecurity";
            MNUSecurity.Size = new Size(180, 24);
            MNUSecurity.Text = "Menu Security";
            MNUSecurity.Click += MNUSecurity_Click;
            // 
            // MNULogins
            // 
            MNULogins.DisplayStyle = ToolStripItemDisplayStyle.Text;
            MNULogins.DropDownItems.AddRange(new ToolStripItem[] { MNULoginMaintenance });
            MNULogins.Font = new Font("Segoe UI", 10F);
            MNULogins.Image = (Image)resources.GetObject("MNULogins.Image");
            MNULogins.ImageTransparentColor = Color.Magenta;
            MNULogins.Name = "MNULogins";
            MNULogins.Size = new Size(161, 23);
            MNULogins.Text = "Logins";
            // 
            // MNULoginMaintenance
            // 
            MNULoginMaintenance.Name = "MNULoginMaintenance";
            MNULoginMaintenance.Size = new Size(195, 24);
            MNULoginMaintenance.Text = "Login Maintenance";
            MNULoginMaintenance.Click += MNULoginMaintenance_Click;
            // 
            // toolStripDropDownButton2
            // 
            toolStripDropDownButton2.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton2.DropDownItems.AddRange(new ToolStripItem[] { MNUUomMassReplace, toolStripMenuItem2 });
            toolStripDropDownButton2.Font = new Font("Segoe UI", 10F);
            toolStripDropDownButton2.Image = (Image)resources.GetObject("toolStripDropDownButton2.Image");
            toolStripDropDownButton2.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton2.Name = "toolStripDropDownButton2";
            toolStripDropDownButton2.Size = new Size(161, 23);
            toolStripDropDownButton2.Text = "Operations";
            // 
            // MNUUomMassReplace
            // 
            MNUUomMassReplace.Name = "MNUUomMassReplace";
            MNUUomMassReplace.Size = new Size(198, 24);
            MNUUomMassReplace.Text = "UOM Mass Replace";
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(195, 6);
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(161, 6);
            // 
            // BTNExit
            // 
            BTNExit.DisplayStyle = ToolStripItemDisplayStyle.Text;
            BTNExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BTNExit.Image = (Image)resources.GetObject("BTNExit.Image");
            BTNExit.ImageTransparentColor = Color.Magenta;
            BTNExit.Name = "BTNExit";
            BTNExit.Size = new Size(161, 25);
            BTNExit.Text = "Exit";
            BTNExit.Click += BTNExit_Click;
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(161, 6);
            // 
            // BTNShowMenu
            // 
            BTNShowMenu.BackgroundImage = (Image)resources.GetObject("BTNShowMenu.BackgroundImage");
            BTNShowMenu.BackgroundImageLayout = ImageLayout.Stretch;
            BTNShowMenu.Location = new Point(0, 188);
            BTNShowMenu.Margin = new Padding(4, 3, 4, 3);
            BTNShowMenu.Name = "BTNShowMenu";
            BTNShowMenu.Size = new Size(35, 300);
            BTNShowMenu.TabIndex = 6;
            BTNShowMenu.UseVisualStyleBackColor = true;
            BTNShowMenu.Visible = false;
            BTNShowMenu.Click += BTNShowMenu_Click;
            // 
            // frmMain_Utilities
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1379, 865);
            Controls.Add(TLSMenu);
            Controls.Add(BTNShowMenu);
            IsMdiContainer = true;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "frmMain_Utilities";
            Text = "RogStock 2025 - Utilities";
            FormClosing += frmMain_FormClosing;
            Load += frmMain_Load;
            TLSMenu.ResumeLayout(false);
            TLSMenu.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer TMRMenu;
        private System.Windows.Forms.ToolStrip TLSMenu;
        private System.Windows.Forms.ToolStripComboBox TSCMBOpenForms;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripDropDownButton TSDDBMenu;
        private System.Windows.Forms.ToolStripMenuItem MNUSections;
        private System.Windows.Forms.ToolStripDropDownButton MNULogins;
        private System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton2;
        private System.Windows.Forms.ToolStripMenuItem MNUUomMassReplace;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.Button BTNShowMenu;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton BTNExit;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem MNULoginMaintenance;
        private ToolStripMenuItem MNUGroups;
        private ToolStripMenuItem MNUMenuItems;
        private ToolStripMenuItem MNUSecurity;
    }
}