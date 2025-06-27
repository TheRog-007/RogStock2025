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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.TMRMenu = new System.Windows.Forms.Timer(this.components);
            this.TLSMenu = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.TSCMBOpenForms = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.TSDDBForms = new System.Windows.Forms.ToolStripDropDownButton();
            this.MNUStockForms = new System.Windows.Forms.ToolStripMenuItem();
            this.MNUStockItemsMaintenance = new System.Windows.Forms.ToolStripMenuItem();
            this.MNULocationsMaintenance = new System.Windows.Forms.ToolStripMenuItem();
            this.MNULotMaintenance = new System.Windows.Forms.ToolStripMenuItem();
            this.MNUProductFamilyMaintenance = new System.Windows.Forms.ToolStripMenuItem();
            this.MNUStockUOMMaintenance = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripDropDownButton1 = new System.Windows.Forms.ToolStripDropDownButton();
            this.MNUItemListing = new System.Windows.Forms.ToolStripMenuItem();
            this.MNUUOMListing = new System.Windows.Forms.ToolStripMenuItem();
            this.MNUProductFamilyListing = new System.Windows.Forms.ToolStripMenuItem();
            this.MNULocations = new System.Windows.Forms.ToolStripMenuItem();
            this.MNULots = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.MNULocationTransactions = new System.Windows.Forms.ToolStripMenuItem();
            this.MNULotTransactions = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripDropDownButton2 = new System.Windows.Forms.ToolStripDropDownButton();
            this.MNUAdjustQuantity = new System.Windows.Forms.ToolStripMenuItem();
            this.MNUUseStock = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.MNULocationRename = new System.Windows.Forms.ToolStripMenuItem();
            this.MNUProductFamilyMassReplace = new System.Windows.Forms.ToolStripMenuItem();
            this.MNUUomMassReplace = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.BTNExitold = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.BTNShowMenu = new System.Windows.Forms.Button();
            this.PANOptions = new System.Windows.Forms.Panel();
            this.CMBOpenScreens = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.PANMenu = new System.Windows.Forms.Panel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.MNUForms = new System.Windows.Forms.ToolStripMenuItem();
            this.MNUReports = new System.Windows.Forms.ToolStripMenuItem();
            this.MNUOperations = new System.Windows.Forms.ToolStripMenuItem();
            this.PANSections = new System.Windows.Forms.Panel();
            this.BTNExit = new System.Windows.Forms.Button();
            this.BTNShowHide = new System.Windows.Forms.Button();
            this.TLSMenu.SuspendLayout();
            this.PANOptions.SuspendLayout();
            this.PANMenu.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.PANSections.SuspendLayout();
            this.SuspendLayout();
            // 
            // TMRMenu
            // 
            this.TMRMenu.Enabled = true;
            this.TMRMenu.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // TLSMenu
            // 
            this.TLSMenu.AutoSize = false;
            this.TLSMenu.Dock = System.Windows.Forms.DockStyle.Right;
            this.TLSMenu.Font = new System.Drawing.Font("Segoe UI Black", 9F);
            this.TLSMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel1,
            this.TSCMBOpenForms,
            this.toolStripSeparator1,
            this.TSDDBForms,
            this.toolStripDropDownButton1,
            this.toolStripDropDownButton2,
            this.toolStripSeparator3,
            this.BTNExitold,
            this.toolStripSeparator4});
            this.TLSMenu.Location = new System.Drawing.Point(1389, 0);
            this.TLSMenu.Name = "TLSMenu";
            this.TLSMenu.Size = new System.Drawing.Size(187, 923);
            this.TLSMenu.Stretch = true;
            this.TLSMenu.TabIndex = 4;
            this.TLSMenu.Paint += new System.Windows.Forms.PaintEventHandler(this.TLSMenu_Paint);
            this.TLSMenu.Leave += new System.EventHandler(this.TLSMenu_Leave);
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(185, 19);
            this.toolStripLabel1.Text = "Open Screens";
            // 
            // TSCMBOpenForms
            // 
            this.TSCMBOpenForms.Name = "TSCMBOpenForms";
            this.TSCMBOpenForms.Size = new System.Drawing.Size(183, 23);
            this.TSCMBOpenForms.SelectedIndexChanged += new System.EventHandler(this.TSCMBOpenForms_SelectedIndexChanged);
            this.TSCMBOpenForms.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TSCMBOpenForms_KeyDown);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(185, 6);
            // 
            // TSDDBForms
            // 
            this.TSDDBForms.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.TSDDBForms.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.TSDDBForms.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MNUStockForms});
            this.TSDDBForms.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.TSDDBForms.Image = ((System.Drawing.Image)(resources.GetObject("TSDDBForms.Image")));
            this.TSDDBForms.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TSDDBForms.Name = "TSDDBForms";
            this.TSDDBForms.Size = new System.Drawing.Size(185, 23);
            this.TSDDBForms.Text = "Forms";
            // 
            // MNUStockForms
            // 
            this.MNUStockForms.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MNUStockItemsMaintenance,
            this.MNULocationsMaintenance,
            this.MNULotMaintenance,
            this.MNUProductFamilyMaintenance,
            this.MNUStockUOMMaintenance});
            this.MNUStockForms.Name = "MNUStockForms";
            this.MNUStockForms.Size = new System.Drawing.Size(111, 24);
            this.MNUStockForms.Text = "Stock";
            // 
            // MNUStockItemsMaintenance
            // 
            this.MNUStockItemsMaintenance.Name = "MNUStockItemsMaintenance";
            this.MNUStockItemsMaintenance.Size = new System.Drawing.Size(289, 24);
            this.MNUStockItemsMaintenance.Text = "Stock Items Maintenance";
            this.MNUStockItemsMaintenance.Click += new System.EventHandler(this.MNUStockItemsMaintenance_Click);
            // 
            // MNULocationsMaintenance
            // 
            this.MNULocationsMaintenance.Name = "MNULocationsMaintenance";
            this.MNULocationsMaintenance.Size = new System.Drawing.Size(289, 24);
            this.MNULocationsMaintenance.Text = "Stock Location Maintenance";
            this.MNULocationsMaintenance.Click += new System.EventHandler(this.MNULocationsMaintenance_Click);
            // 
            // MNULotMaintenance
            // 
            this.MNULotMaintenance.Name = "MNULotMaintenance";
            this.MNULotMaintenance.Size = new System.Drawing.Size(289, 24);
            this.MNULotMaintenance.Text = "Stock Lot Maintenance";
            this.MNULotMaintenance.Click += new System.EventHandler(this.MNULotMaintenance_Click);
            // 
            // MNUProductFamilyMaintenance
            // 
            this.MNUProductFamilyMaintenance.Name = "MNUProductFamilyMaintenance";
            this.MNUProductFamilyMaintenance.Size = new System.Drawing.Size(289, 24);
            this.MNUProductFamilyMaintenance.Text = "Stock Product Family Maintenance";
            this.MNUProductFamilyMaintenance.Click += new System.EventHandler(this.MNUProductFamilyMaintenance_Click);
            // 
            // MNUStockUOMMaintenance
            // 
            this.MNUStockUOMMaintenance.Name = "MNUStockUOMMaintenance";
            this.MNUStockUOMMaintenance.Size = new System.Drawing.Size(289, 24);
            this.MNUStockUOMMaintenance.Text = "Stock UOM Maintenance";
            this.MNUStockUOMMaintenance.Click += new System.EventHandler(this.MNUStockUOMMaintenanceToolStripMenuItem_Click);
            // 
            // toolStripDropDownButton1
            // 
            this.toolStripDropDownButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripDropDownButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MNUItemListing,
            this.MNUUOMListing,
            this.MNUProductFamilyListing,
            this.MNULocations,
            this.MNULots,
            this.toolStripSeparator2,
            this.MNULocationTransactions,
            this.MNULotTransactions});
            this.toolStripDropDownButton1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.toolStripDropDownButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripDropDownButton1.Image")));
            this.toolStripDropDownButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            this.toolStripDropDownButton1.Size = new System.Drawing.Size(185, 23);
            this.toolStripDropDownButton1.Text = "Reports";
            // 
            // MNUItemListing
            // 
            this.MNUItemListing.Name = "MNUItemListing";
            this.MNUItemListing.Size = new System.Drawing.Size(213, 24);
            this.MNUItemListing.Text = "Stock Item Listing";
            this.MNUItemListing.Click += new System.EventHandler(this.MNUItemListing_Click);
            // 
            // MNUUOMListing
            // 
            this.MNUUOMListing.Name = "MNUUOMListing";
            this.MNUUOMListing.Size = new System.Drawing.Size(213, 24);
            this.MNUUOMListing.Text = "UOM Listing";
            this.MNUUOMListing.Click += new System.EventHandler(this.MNUUOMListing_Click);
            // 
            // MNUProductFamilyListing
            // 
            this.MNUProductFamilyListing.Name = "MNUProductFamilyListing";
            this.MNUProductFamilyListing.Size = new System.Drawing.Size(213, 24);
            this.MNUProductFamilyListing.Text = "Product Family Listing";
            this.MNUProductFamilyListing.Click += new System.EventHandler(this.MNUProducttFamilyListing_Click);
            // 
            // MNULocations
            // 
            this.MNULocations.Name = "MNULocations";
            this.MNULocations.Size = new System.Drawing.Size(213, 24);
            this.MNULocations.Text = "Locations Listing";
            this.MNULocations.Click += new System.EventHandler(this.MNULocations_Click);
            // 
            // MNULots
            // 
            this.MNULots.Name = "MNULots";
            this.MNULots.Size = new System.Drawing.Size(213, 24);
            this.MNULots.Text = "Lots Listing";
            this.MNULots.Click += new System.EventHandler(this.MNULots_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(210, 6);
            // 
            // MNULocationTransactions
            // 
            this.MNULocationTransactions.Name = "MNULocationTransactions";
            this.MNULocationTransactions.Size = new System.Drawing.Size(213, 24);
            this.MNULocationTransactions.Text = "Location Transactions";
            this.MNULocationTransactions.Click += new System.EventHandler(this.MNULocationTransactions_Click);
            // 
            // MNULotTransactions
            // 
            this.MNULotTransactions.Name = "MNULotTransactions";
            this.MNULotTransactions.Size = new System.Drawing.Size(213, 24);
            this.MNULotTransactions.Text = "Lot Transactions";
            this.MNULotTransactions.Click += new System.EventHandler(this.MNULotTransactions_Click);
            // 
            // toolStripDropDownButton2
            // 
            this.toolStripDropDownButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripDropDownButton2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MNUAdjustQuantity,
            this.MNUUseStock,
            this.toolStripMenuItem1,
            this.MNULocationRename,
            this.MNUProductFamilyMassReplace,
            this.MNUUomMassReplace,
            this.toolStripMenuItem2});
            this.toolStripDropDownButton2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.toolStripDropDownButton2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripDropDownButton2.Image")));
            this.toolStripDropDownButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripDropDownButton2.Name = "toolStripDropDownButton2";
            this.toolStripDropDownButton2.Size = new System.Drawing.Size(185, 23);
            this.toolStripDropDownButton2.Text = "Operations";
            // 
            // MNUAdjustQuantity
            // 
            this.MNUAdjustQuantity.Name = "MNUAdjustQuantity";
            this.MNUAdjustQuantity.Size = new System.Drawing.Size(255, 24);
            this.MNUAdjustQuantity.Text = "Adjust Quantity";
            this.MNUAdjustQuantity.Click += new System.EventHandler(this.MNUAdjustQuantity_Click);
            // 
            // MNUUseStock
            // 
            this.MNUUseStock.Name = "MNUUseStock";
            this.MNUUseStock.Size = new System.Drawing.Size(255, 24);
            this.MNUUseStock.Text = "Use Stock";
            this.MNUUseStock.Click += new System.EventHandler(this.MNUUseStock_Click_1);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(252, 6);
            // 
            // MNULocationRename
            // 
            this.MNULocationRename.Name = "MNULocationRename";
            this.MNULocationRename.Size = new System.Drawing.Size(255, 24);
            this.MNULocationRename.Text = "Rename Location";
            this.MNULocationRename.Click += new System.EventHandler(this.MNULocationRename_Click);
            // 
            // MNUProductFamilyMassReplace
            // 
            this.MNUProductFamilyMassReplace.Name = "MNUProductFamilyMassReplace";
            this.MNUProductFamilyMassReplace.Size = new System.Drawing.Size(255, 24);
            this.MNUProductFamilyMassReplace.Text = "Product Family Mass Replace";
            this.MNUProductFamilyMassReplace.Click += new System.EventHandler(this.MNUProductFamilyMassReplace_Click);
            // 
            // MNUUomMassReplace
            // 
            this.MNUUomMassReplace.Name = "MNUUomMassReplace";
            this.MNUUomMassReplace.Size = new System.Drawing.Size(255, 24);
            this.MNUUomMassReplace.Text = "UOM Mass Replace";
            this.MNUUomMassReplace.Click += new System.EventHandler(this.MNUUomMassReplace_Click_1);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(252, 6);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(185, 6);
            // 
            // BTNExitold
            // 
            this.BTNExitold.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.BTNExitold.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.BTNExitold.Image = ((System.Drawing.Image)(resources.GetObject("BTNExitold.Image")));
            this.BTNExitold.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.BTNExitold.Name = "BTNExitold";
            this.BTNExitold.Size = new System.Drawing.Size(185, 25);
            this.BTNExitold.Text = "Exit";
            this.BTNExitold.Click += new System.EventHandler(this.BTNExit_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(185, 6);
            // 
            // BTNShowMenu
            // 
            this.BTNShowMenu.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BTNShowMenu.BackgroundImage")));
            this.BTNShowMenu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BTNShowMenu.Location = new System.Drawing.Point(1321, 204);
            this.BTNShowMenu.Margin = new System.Windows.Forms.Padding(4);
            this.BTNShowMenu.Name = "BTNShowMenu";
            this.BTNShowMenu.Size = new System.Drawing.Size(40, 320);
            this.BTNShowMenu.TabIndex = 6;
            this.BTNShowMenu.UseVisualStyleBackColor = true;
            this.BTNShowMenu.Visible = false;
            this.BTNShowMenu.Click += new System.EventHandler(this.BTNShowMenu_Click);
            // 
            // PANOptions
            // 
            this.PANOptions.Controls.Add(this.CMBOpenScreens);
            this.PANOptions.Controls.Add(this.label1);
            this.PANOptions.Location = new System.Drawing.Point(31, 0);
            this.PANOptions.Margin = new System.Windows.Forms.Padding(4);
            this.PANOptions.Name = "PANOptions";
            this.PANOptions.Size = new System.Drawing.Size(178, 59);
            this.PANOptions.TabIndex = 8;
            // 
            // CMBOpenScreens
            // 
            this.CMBOpenScreens.FormattingEnabled = true;
            this.CMBOpenScreens.Location = new System.Drawing.Point(13, 29);
            this.CMBOpenScreens.Name = "CMBOpenScreens";
            this.CMBOpenScreens.Size = new System.Drawing.Size(153, 24);
            this.CMBOpenScreens.TabIndex = 1;
            this.CMBOpenScreens.SelectedIndexChanged += new System.EventHandler(this.CMBOpenScreens_SelectedIndexChanged);
            this.CMBOpenScreens.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CMBOpenScreens_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Open Screens";
            // 
            // PANMenu
            // 
            this.PANMenu.Controls.Add(this.menuStrip1);
            this.PANMenu.Location = new System.Drawing.Point(208, 0);
            this.PANMenu.Margin = new System.Windows.Forms.Padding(4);
            this.PANMenu.Name = "PANMenu";
            this.PANMenu.Size = new System.Drawing.Size(373, 59);
            this.PANMenu.TabIndex = 9;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MNUForms,
            this.MNUReports,
            this.MNUOperations});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(373, 27);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // MNUForms
            // 
            this.MNUForms.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MNUForms.Name = "MNUForms";
            this.MNUForms.Size = new System.Drawing.Size(64, 23);
            this.MNUForms.Text = "Forrms";
            // 
            // MNUReports
            // 
            this.MNUReports.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MNUReports.Name = "MNUReports";
            this.MNUReports.Size = new System.Drawing.Size(68, 23);
            this.MNUReports.Text = "Reports";
            // 
            // MNUOperations
            // 
            this.MNUOperations.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MNUOperations.Name = "MNUOperations";
            this.MNUOperations.Size = new System.Drawing.Size(89, 23);
            this.MNUOperations.Text = "Operations";
            // 
            // PANSections
            // 
            this.PANSections.Controls.Add(this.BTNExit);
            this.PANSections.Location = new System.Drawing.Point(0, 55);
            this.PANSections.Margin = new System.Windows.Forms.Padding(4);
            this.PANSections.Name = "PANSections";
            this.PANSections.Size = new System.Drawing.Size(165, 450);
            this.PANSections.TabIndex = 10;
            // 
            // BTNExit
            // 
            this.BTNExit.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNExit.Location = new System.Drawing.Point(23, 415);
            this.BTNExit.Name = "BTNExit";
            this.BTNExit.Size = new System.Drawing.Size(118, 27);
            this.BTNExit.TabIndex = 0;
            this.BTNExit.Text = "Exit";
            this.BTNExit.UseVisualStyleBackColor = true;
            this.BTNExit.Click += new System.EventHandler(this.BTNExit_Click);
            // 
            // BTNShowHide
            // 
            this.BTNShowHide.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTNShowHide.Location = new System.Drawing.Point(0, 0);
            this.BTNShowHide.Margin = new System.Windows.Forms.Padding(4);
            this.BTNShowHide.Name = "BTNShowHide";
            this.BTNShowHide.Size = new System.Drawing.Size(33, 55);
            this.BTNShowHide.TabIndex = 11;
            this.BTNShowHide.UseVisualStyleBackColor = true;
            this.BTNShowHide.Click += new System.EventHandler(this.BTNShowHide_Click);
            this.BTNShowHide.Paint += new System.Windows.Forms.PaintEventHandler(this.BTNShowHide_Paint);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1576, 923);
            this.Controls.Add(this.BTNShowHide);
            this.Controls.Add(this.PANMenu);
            this.Controls.Add(this.PANSections);
            this.Controls.Add(this.PANOptions);
            this.Controls.Add(this.TLSMenu);
            this.Controls.Add(this.BTNShowMenu);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "frmMain";
            this.Text = "RogStock 2025";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.TLSMenu.ResumeLayout(false);
            this.TLSMenu.PerformLayout();
            this.PANOptions.ResumeLayout(false);
            this.PANOptions.PerformLayout();
            this.PANMenu.ResumeLayout(false);
            this.PANMenu.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.PANSections.ResumeLayout(false);
            this.ResumeLayout(false);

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
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem MNUForms;
        private System.Windows.Forms.ToolStripMenuItem MNUReports;
        private System.Windows.Forms.ToolStripMenuItem MNUOperations;
        private System.Windows.Forms.Button BTNExit;
    }
}