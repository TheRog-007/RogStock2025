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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            TMRMenu = new System.Windows.Forms.Timer(components);
            TLSMenu = new ToolStrip();
            toolStripLabel1 = new ToolStripLabel();
            TSCMBOpenForms = new ToolStripComboBox();
            toolStripSeparator1 = new ToolStripSeparator();
            TSDDBForms = new ToolStripDropDownButton();
            MNUStockForms = new ToolStripMenuItem();
            MNUStockItemsMaintenance = new ToolStripMenuItem();
            MNULocationsMaintenance = new ToolStripMenuItem();
            MNULotMaintenance = new ToolStripMenuItem();
            MNUProductFamilyMaintenance = new ToolStripMenuItem();
            MNUStockUOMMaintenance = new ToolStripMenuItem();
            toolStripDropDownButton1 = new ToolStripDropDownButton();
            MNUItemListing = new ToolStripMenuItem();
            MNUUOMListing = new ToolStripMenuItem();
            MNUProductFamilyListing = new ToolStripMenuItem();
            MNULocations = new ToolStripMenuItem();
            MNULots = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            MNULocationTransactions = new ToolStripMenuItem();
            MNULotTransactions = new ToolStripMenuItem();
            toolStripDropDownButton2 = new ToolStripDropDownButton();
            MNUAdjustQuantity = new ToolStripMenuItem();
            MNUUseStock = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            MNULocationRename = new ToolStripMenuItem();
            MNUProductFamilyMassReplace = new ToolStripMenuItem();
            MNUUomMassReplace = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            toolStripSeparator3 = new ToolStripSeparator();
            BTNExitold = new ToolStripButton();
            toolStripSeparator4 = new ToolStripSeparator();
            BTNShowMenu = new Button();
            PANOptions = new Panel();
            MNUOpenWindows = new MenuStrip();
            MNUWindows = new ToolStripMenuItem();
            PANMenu = new Panel();
            MNUMainMenu = new MenuStrip();
            MNUForms = new ToolStripMenuItem();
            MNUReports = new ToolStripMenuItem();
            MNUOperations = new ToolStripMenuItem();
            PANSections = new Panel();
            PANExit = new Panel();
            BTNExit = new Button();
            BTNShowHide = new Button();
            TLSMenu.SuspendLayout();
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
            // TLSMenu
            // 
            TLSMenu.AutoSize = false;
            TLSMenu.Dock = DockStyle.Right;
            TLSMenu.Font = new Font("Segoe UI Black", 9F);
            TLSMenu.Items.AddRange(new ToolStripItem[] { toolStripLabel1, TSCMBOpenForms, toolStripSeparator1, TSDDBForms, toolStripDropDownButton1, toolStripDropDownButton2, toolStripSeparator3, BTNExitold, toolStripSeparator4 });
            TLSMenu.Location = new Point(1389, 0);
            TLSMenu.Name = "TLSMenu";
            TLSMenu.Size = new Size(187, 923);
            TLSMenu.Stretch = true;
            TLSMenu.TabIndex = 4;
            TLSMenu.Paint += TLSMenu_Paint;
            TLSMenu.Leave += TLSMenu_Leave;
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Font = new Font("Segoe UI", 10F);
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(185, 19);
            toolStripLabel1.Text = "Open Screens";
            // 
            // TSCMBOpenForms
            // 
            TSCMBOpenForms.Name = "TSCMBOpenForms";
            TSCMBOpenForms.Size = new Size(183, 23);
            TSCMBOpenForms.SelectedIndexChanged += TSCMBOpenForms_SelectedIndexChanged;
            TSCMBOpenForms.KeyDown += TSCMBOpenForms_KeyDown;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(185, 6);
            // 
            // TSDDBForms
            // 
            TSDDBForms.BackgroundImageLayout = ImageLayout.None;
            TSDDBForms.DisplayStyle = ToolStripItemDisplayStyle.Text;
            TSDDBForms.DropDownItems.AddRange(new ToolStripItem[] { MNUStockForms });
            TSDDBForms.Font = new Font("Segoe UI", 10F);
            TSDDBForms.Image = (Image)resources.GetObject("TSDDBForms.Image");
            TSDDBForms.ImageTransparentColor = Color.Magenta;
            TSDDBForms.Name = "TSDDBForms";
            TSDDBForms.Size = new Size(185, 23);
            TSDDBForms.Text = "Forms";
            // 
            // MNUStockForms
            // 
            MNUStockForms.DropDownItems.AddRange(new ToolStripItem[] { MNUStockItemsMaintenance, MNULocationsMaintenance, MNULotMaintenance, MNUProductFamilyMaintenance, MNUStockUOMMaintenance });
            MNUStockForms.Name = "MNUStockForms";
            MNUStockForms.Size = new Size(111, 24);
            MNUStockForms.Text = "Stock";
            // 
            // MNUStockItemsMaintenance
            // 
            MNUStockItemsMaintenance.Name = "MNUStockItemsMaintenance";
            MNUStockItemsMaintenance.Size = new Size(289, 24);
            MNUStockItemsMaintenance.Text = "Stock Items Maintenance";
            MNUStockItemsMaintenance.Click += MNUStockItemsMaintenance_Click;
            // 
            // MNULocationsMaintenance
            // 
            MNULocationsMaintenance.Name = "MNULocationsMaintenance";
            MNULocationsMaintenance.Size = new Size(289, 24);
            MNULocationsMaintenance.Text = "Stock Location Maintenance";
            MNULocationsMaintenance.Click += MNULocationsMaintenance_Click;
            // 
            // MNULotMaintenance
            // 
            MNULotMaintenance.Name = "MNULotMaintenance";
            MNULotMaintenance.Size = new Size(289, 24);
            MNULotMaintenance.Text = "Stock Lot Maintenance";
            MNULotMaintenance.Click += MNULotMaintenance_Click;
            // 
            // MNUProductFamilyMaintenance
            // 
            MNUProductFamilyMaintenance.Name = "MNUProductFamilyMaintenance";
            MNUProductFamilyMaintenance.Size = new Size(289, 24);
            MNUProductFamilyMaintenance.Text = "Stock Product Family Maintenance";
            MNUProductFamilyMaintenance.Click += MNUProductFamilyMaintenance_Click;
            // 
            // MNUStockUOMMaintenance
            // 
            MNUStockUOMMaintenance.Name = "MNUStockUOMMaintenance";
            MNUStockUOMMaintenance.Size = new Size(289, 24);
            MNUStockUOMMaintenance.Text = "Stock UOM Maintenance";
            MNUStockUOMMaintenance.Click += MNUStockUOMMaintenanceToolStripMenuItem_Click;
            // 
            // toolStripDropDownButton1
            // 
            toolStripDropDownButton1.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton1.DropDownItems.AddRange(new ToolStripItem[] { MNUItemListing, MNUUOMListing, MNUProductFamilyListing, MNULocations, MNULots, toolStripSeparator2, MNULocationTransactions, MNULotTransactions });
            toolStripDropDownButton1.Font = new Font("Segoe UI", 10F);
            toolStripDropDownButton1.Image = (Image)resources.GetObject("toolStripDropDownButton1.Image");
            toolStripDropDownButton1.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            toolStripDropDownButton1.Size = new Size(185, 23);
            toolStripDropDownButton1.Text = "Reports";
            // 
            // MNUItemListing
            // 
            MNUItemListing.Name = "MNUItemListing";
            MNUItemListing.Size = new Size(213, 24);
            MNUItemListing.Text = "Stock Item Listing";
            MNUItemListing.Click += MNUItemListing_Click;
            // 
            // MNUUOMListing
            // 
            MNUUOMListing.Name = "MNUUOMListing";
            MNUUOMListing.Size = new Size(213, 24);
            MNUUOMListing.Text = "UOM Listing";
            MNUUOMListing.Click += MNUUOMListing_Click;
            // 
            // MNUProductFamilyListing
            // 
            MNUProductFamilyListing.Name = "MNUProductFamilyListing";
            MNUProductFamilyListing.Size = new Size(213, 24);
            MNUProductFamilyListing.Text = "Product Family Listing";
            MNUProductFamilyListing.Click += MNUProducttFamilyListing_Click;
            // 
            // MNULocations
            // 
            MNULocations.Name = "MNULocations";
            MNULocations.Size = new Size(213, 24);
            MNULocations.Text = "Locations Listing";
            MNULocations.Click += MNULocations_Click;
            // 
            // MNULots
            // 
            MNULots.Name = "MNULots";
            MNULots.Size = new Size(213, 24);
            MNULots.Text = "Lots Listing";
            MNULots.Click += MNULots_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(210, 6);
            // 
            // MNULocationTransactions
            // 
            MNULocationTransactions.Name = "MNULocationTransactions";
            MNULocationTransactions.Size = new Size(213, 24);
            MNULocationTransactions.Text = "Location Transactions";
            MNULocationTransactions.Click += MNULocationTransactions_Click;
            // 
            // MNULotTransactions
            // 
            MNULotTransactions.Name = "MNULotTransactions";
            MNULotTransactions.Size = new Size(213, 24);
            MNULotTransactions.Text = "Lot Transactions";
            MNULotTransactions.Click += MNULotTransactions_Click;
            // 
            // toolStripDropDownButton2
            // 
            toolStripDropDownButton2.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton2.DropDownItems.AddRange(new ToolStripItem[] { MNUAdjustQuantity, MNUUseStock, toolStripMenuItem1, MNULocationRename, MNUProductFamilyMassReplace, MNUUomMassReplace, toolStripMenuItem2 });
            toolStripDropDownButton2.Font = new Font("Segoe UI", 10F);
            toolStripDropDownButton2.Image = (Image)resources.GetObject("toolStripDropDownButton2.Image");
            toolStripDropDownButton2.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton2.Name = "toolStripDropDownButton2";
            toolStripDropDownButton2.Size = new Size(185, 23);
            toolStripDropDownButton2.Text = "Operations";
            // 
            // MNUAdjustQuantity
            // 
            MNUAdjustQuantity.Name = "MNUAdjustQuantity";
            MNUAdjustQuantity.Size = new Size(255, 24);
            MNUAdjustQuantity.Text = "Adjust Quantity";
            MNUAdjustQuantity.Click += MNUAdjustQuantity_Click;
            // 
            // MNUUseStock
            // 
            MNUUseStock.Name = "MNUUseStock";
            MNUUseStock.Size = new Size(255, 24);
            MNUUseStock.Text = "Use Stock";
            MNUUseStock.Click += MNUUseStock_Click_1;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(252, 6);
            // 
            // MNULocationRename
            // 
            MNULocationRename.Name = "MNULocationRename";
            MNULocationRename.Size = new Size(255, 24);
            MNULocationRename.Text = "Rename Location";
            MNULocationRename.Click += MNULocationRename_Click;
            // 
            // MNUProductFamilyMassReplace
            // 
            MNUProductFamilyMassReplace.Name = "MNUProductFamilyMassReplace";
            MNUProductFamilyMassReplace.Size = new Size(255, 24);
            MNUProductFamilyMassReplace.Text = "Product Family Mass Replace";
            MNUProductFamilyMassReplace.Click += MNUProductFamilyMassReplace_Click;
            // 
            // MNUUomMassReplace
            // 
            MNUUomMassReplace.Name = "MNUUomMassReplace";
            MNUUomMassReplace.Size = new Size(255, 24);
            MNUUomMassReplace.Text = "UOM Mass Replace";
            MNUUomMassReplace.Click += MNUUomMassReplace_Click_1;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(252, 6);
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(185, 6);
            // 
            // BTNExitold
            // 
            BTNExitold.DisplayStyle = ToolStripItemDisplayStyle.Text;
            BTNExitold.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BTNExitold.Image = (Image)resources.GetObject("BTNExitold.Image");
            BTNExitold.ImageTransparentColor = Color.Magenta;
            BTNExitold.Name = "BTNExitold";
            BTNExitold.Size = new Size(185, 25);
            BTNExitold.Text = "Exit";
            BTNExitold.Click += BTNExit_Click;
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(185, 6);
            // 
            // BTNShowMenu
            // 
            BTNShowMenu.BackgroundImage = (Image)resources.GetObject("BTNShowMenu.BackgroundImage");
            BTNShowMenu.BackgroundImageLayout = ImageLayout.Stretch;
            BTNShowMenu.Location = new Point(1321, 204);
            BTNShowMenu.Margin = new Padding(4);
            BTNShowMenu.Name = "BTNShowMenu";
            BTNShowMenu.Size = new Size(40, 320);
            BTNShowMenu.TabIndex = 6;
            BTNShowMenu.UseVisualStyleBackColor = true;
            BTNShowMenu.Visible = false;
            BTNShowMenu.Click += BTNShowMenu_Click;
            // 
            // PANOptions
            // 
            PANOptions.BackColor = Color.Teal;
            PANOptions.Controls.Add(MNUOpenWindows);
            PANOptions.ForeColor = Color.White;
            PANOptions.Location = new Point(31, 0);
            PANOptions.Margin = new Padding(4);
            PANOptions.Name = "PANOptions";
            PANOptions.Size = new Size(121, 59);
            PANOptions.TabIndex = 8;
            // 
            // MNUOpenWindows
            // 
            MNUOpenWindows.BackColor = Color.SteelBlue;
            MNUOpenWindows.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            MNUOpenWindows.Items.AddRange(new ToolStripItem[] { MNUWindows });
            MNUOpenWindows.Location = new Point(0, 0);
            MNUOpenWindows.Name = "MNUOpenWindows";
            MNUOpenWindows.Size = new Size(121, 27);
            MNUOpenWindows.TabIndex = 2;
            // 
            // MNUWindows
            // 
            MNUWindows.BackColor = Color.SteelBlue;
            MNUWindows.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            MNUWindows.Name = "MNUWindows";
            MNUWindows.Size = new Size(122, 23);
            MNUWindows.Text = "Open Windows";
            // 
            // PANMenu
            // 
            PANMenu.BackColor = Color.Teal;
            PANMenu.Controls.Add(MNUMainMenu);
            PANMenu.ForeColor = Color.White;
            PANMenu.Location = new Point(152, 0);
            PANMenu.Margin = new Padding(4);
            PANMenu.Name = "PANMenu";
            PANMenu.Size = new Size(242, 59);
            PANMenu.TabIndex = 9;
            // 
            // MNUMainMenu
            // 
            MNUMainMenu.BackColor = Color.SteelBlue;
            MNUMainMenu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            MNUMainMenu.Items.AddRange(new ToolStripItem[] { MNUForms, MNUReports, MNUOperations });
            MNUMainMenu.Location = new Point(0, 0);
            MNUMainMenu.Name = "MNUMainMenu";
            MNUMainMenu.RenderMode = ToolStripRenderMode.System;
            MNUMainMenu.Size = new Size(242, 27);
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
            BTNShowHide.BackColor = Color.PowderBlue;
            BTNShowHide.FlatAppearance.MouseDownBackColor = Color.LightGreen;
            BTNShowHide.FlatAppearance.MouseOverBackColor = Color.OliveDrab;
            BTNShowHide.FlatStyle = FlatStyle.Flat;
            BTNShowHide.ForeColor = Color.White;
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
            Controls.Add(TLSMenu);
            Controls.Add(BTNShowMenu);
            Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            IsMdiContainer = true;
            MainMenuStrip = MNUMainMenu;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "frmMain";
            Text = "RogStock 2025";
            FormClosing += frmMain_FormClosing;
            Load += frmMain_Load;
            TLSMenu.ResumeLayout(false);
            TLSMenu.PerformLayout();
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
        private System.Windows.Forms.ToolStrip TLSMenu;
        private System.Windows.Forms.ToolStripComboBox TSCMBOpenForms;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripDropDownButton TSDDBForms;
        private System.Windows.Forms.ToolStripMenuItem MNUStockForms;
        private System.Windows.Forms.ToolStripMenuItem MNUStockItemsMaintenance;
        private System.Windows.Forms.ToolStripMenuItem MNULocationsMaintenance;
        private System.Windows.Forms.ToolStripMenuItem MNULotMaintenance;
        private System.Windows.Forms.ToolStripMenuItem MNUProductFamilyMaintenance;
        private System.Windows.Forms.ToolStripMenuItem MNUStockUOMMaintenance;
        private System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton1;
        private System.Windows.Forms.ToolStripMenuItem MNUItemListing;
        private System.Windows.Forms.ToolStripMenuItem MNUUOMListing;
        private System.Windows.Forms.ToolStripMenuItem MNUProductFamilyListing;
        private System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton2;
        private System.Windows.Forms.ToolStripMenuItem MNUAdjustQuantity;
        private System.Windows.Forms.ToolStripMenuItem MNUUseStock;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem MNULocationRename;
        private System.Windows.Forms.ToolStripMenuItem MNUProductFamilyMassReplace;
        private System.Windows.Forms.ToolStripMenuItem MNUUomMassReplace;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripMenuItem MNULocations;
        private System.Windows.Forms.ToolStripMenuItem MNULots;
        private System.Windows.Forms.Button BTNShowMenu;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem MNULocationTransactions;
        private System.Windows.Forms.ToolStripMenuItem MNULotTransactions;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton BTNExitold;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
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
    }
}