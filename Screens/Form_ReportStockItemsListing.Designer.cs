namespace RogStock2025.Screens
{
    partial class frmReportStockItems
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
            this.RPTItems = new Microsoft.Reporting.WinForms.ReportViewer();
            this.BTNShow = new System.Windows.Forms.Button();
            this.BTNClose = new System.Windows.Forms.Button();
            this.GRPOptions = new System.Windows.Forms.GroupBox();
            this.RBTNLocLot = new System.Windows.Forms.RadioButton();
            this.RBTNProdFam = new System.Windows.Forms.RadioButton();
            this.RBTNUOM = new System.Windows.Forms.RadioButton();
            this.RBTNNoFilter = new System.Windows.Forms.RadioButton();
            this.PANNoFilter = new System.Windows.Forms.Panel();
            this.CHKNoFilter = new System.Windows.Forms.CheckBox();
            this.CMBSTKI_ItemID = new System.Windows.Forms.ComboBox();
            this.LBLSTKI_ItemID = new System.Windows.Forms.Label();
            this.PANUOM = new System.Windows.Forms.Panel();
            this.CHKUOM = new System.Windows.Forms.CheckBox();
            this.CMBSTKU_Desc = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.PANProdFam = new System.Windows.Forms.Panel();
            this.CHKProdFam = new System.Windows.Forms.CheckBox();
            this.CMBSTKP_ProductFamily = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.PANLocLot = new System.Windows.Forms.Panel();
            this.CHKAllLocLot = new System.Windows.Forms.CheckBox();
            this.CHKLocLot = new System.Windows.Forms.CheckBox();
            this.CHKLocLotAllItemID = new System.Windows.Forms.CheckBox();
            this.CMBSTKI_ItemIDLocLot = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.GRPOptions.SuspendLayout();
            this.PANNoFilter.SuspendLayout();
            this.PANUOM.SuspendLayout();
            this.PANProdFam.SuspendLayout();
            this.PANLocLot.SuspendLayout();
            this.SuspendLayout();
            // 
            // RPTItems
            // 
            this.RPTItems.Enabled = false;
            this.RPTItems.Location = new System.Drawing.Point(2, 233);
            this.RPTItems.Name = "RPTItems";
         //   this.RPTItems.ServerReport.BearerToken = null;
            this.RPTItems.ServerReport.DisplayName = "UOM Listing";
            this.RPTItems.ServerReport.ReportPath = "/projects/VisualStudio/Csharp/RogStock2025/RogStock_Reports\\rptUOM";
            this.RPTItems.ServerReport.ReportServerUrl = new System.Uri("http://DESKTOP-06NTVAV:80/ReportServer", System.UriKind.Absolute);
            this.RPTItems.Size = new System.Drawing.Size(1030, 439);
            this.RPTItems.TabIndex = 54;
            // 
            // BTNShow
            // 
            this.BTNShow.Location = new System.Drawing.Point(936, 23);
            this.BTNShow.Name = "BTNShow";
            this.BTNShow.Size = new System.Drawing.Size(96, 23);
            this.BTNShow.TabIndex = 14;
            this.BTNShow.Text = "Show Report";
            this.BTNShow.UseVisualStyleBackColor = true;
            this.BTNShow.Click += new System.EventHandler(this.BTNShow_Click);
            // 
            // BTNClose
            // 
            this.BTNClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.BTNClose.Location = new System.Drawing.Point(936, 74);
            this.BTNClose.Name = "BTNClose";
            this.BTNClose.Size = new System.Drawing.Size(96, 23);
            this.BTNClose.TabIndex = 15;
            this.BTNClose.Text = "Close";
            this.BTNClose.UseVisualStyleBackColor = true;
            this.BTNClose.Click += new System.EventHandler(this.BTNClose_Click);
            // 
            // GRPOptions
            // 
            this.GRPOptions.Controls.Add(this.RBTNLocLot);
            this.GRPOptions.Controls.Add(this.RBTNProdFam);
            this.GRPOptions.Controls.Add(this.RBTNUOM);
            this.GRPOptions.Controls.Add(this.RBTNNoFilter);
            this.GRPOptions.Location = new System.Drawing.Point(6, 6);
            this.GRPOptions.Name = "GRPOptions";
            this.GRPOptions.Size = new System.Drawing.Size(220, 199);
            this.GRPOptions.TabIndex = 55;
            this.GRPOptions.TabStop = false;
            this.GRPOptions.Text = "Report Options";
            // 
            // RBTNLocLot
            // 
            this.RBTNLocLot.AutoSize = true;
            this.RBTNLocLot.Location = new System.Drawing.Point(18, 156);
            this.RBTNLocLot.Name = "RBTNLocLot";
            this.RBTNLocLot.Size = new System.Drawing.Size(156, 17);
            this.RBTNLocLot.TabIndex = 3;
            this.RBTNLocLot.Text = "With Location/Lot Tracking";
            this.RBTNLocLot.UseVisualStyleBackColor = true;
            this.RBTNLocLot.CheckedChanged += new System.EventHandler(this.RBTNLocLot_CheckedChanged);
            // 
            // RBTNProdFam
            // 
            this.RBTNProdFam.AutoSize = true;
            this.RBTNProdFam.Location = new System.Drawing.Point(17, 109);
            this.RBTNProdFam.Name = "RBTNProdFam";
            this.RBTNProdFam.Size = new System.Drawing.Size(109, 17);
            this.RBTNProdFam.TabIndex = 2;
            this.RBTNProdFam.Text = "By Product Family";
            this.RBTNProdFam.UseVisualStyleBackColor = true;
            this.RBTNProdFam.CheckedChanged += new System.EventHandler(this.RBTNProdFam_CheckedChanged);
            // 
            // RBTNUOM
            // 
            this.RBTNUOM.AutoSize = true;
            this.RBTNUOM.Location = new System.Drawing.Point(17, 66);
            this.RBTNUOM.Name = "RBTNUOM";
            this.RBTNUOM.Size = new System.Drawing.Size(65, 17);
            this.RBTNUOM.TabIndex = 1;
            this.RBTNUOM.Text = "By UOM";
            this.RBTNUOM.UseVisualStyleBackColor = true;
            this.RBTNUOM.CheckedChanged += new System.EventHandler(this.RBTNUOM_CheckedChanged);
            // 
            // RBTNNoFilter
            // 
            this.RBTNNoFilter.AutoSize = true;
            this.RBTNNoFilter.Checked = true;
            this.RBTNNoFilter.Location = new System.Drawing.Point(18, 27);
            this.RBTNNoFilter.Name = "RBTNNoFilter";
            this.RBTNNoFilter.Size = new System.Drawing.Size(64, 17);
            this.RBTNNoFilter.TabIndex = 0;
            this.RBTNNoFilter.TabStop = true;
            this.RBTNNoFilter.Text = "No Filter";
            this.RBTNNoFilter.UseVisualStyleBackColor = true;
            this.RBTNNoFilter.CheckedChanged += new System.EventHandler(this.RBTNNoFilter_CheckedChanged);
            // 
            // PANNoFilter
            // 
            this.PANNoFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PANNoFilter.Controls.Add(this.CHKNoFilter);
            this.PANNoFilter.Controls.Add(this.CMBSTKI_ItemID);
            this.PANNoFilter.Controls.Add(this.LBLSTKI_ItemID);
            this.PANNoFilter.Location = new System.Drawing.Point(232, 18);
            this.PANNoFilter.Name = "PANNoFilter";
            this.PANNoFilter.Size = new System.Drawing.Size(377, 32);
            this.PANNoFilter.TabIndex = 56;
            // 
            // CHKNoFilter
            // 
            this.CHKNoFilter.AutoSize = true;
            this.CHKNoFilter.Checked = true;
            this.CHKNoFilter.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CHKNoFilter.Location = new System.Drawing.Point(322, 8);
            this.CHKNoFilter.Name = "CHKNoFilter";
            this.CHKNoFilter.Size = new System.Drawing.Size(37, 17);
            this.CHKNoFilter.TabIndex = 5;
            this.CHKNoFilter.Text = "All";
            this.CHKNoFilter.UseVisualStyleBackColor = true;
            this.CHKNoFilter.CheckedChanged += new System.EventHandler(this.CHKNoFilter_CheckedChanged);
            // 
            // CMBSTKI_ItemID
            // 
            this.CMBSTKI_ItemID.FormattingEnabled = true;
            this.CMBSTKI_ItemID.Location = new System.Drawing.Point(110, 6);
            this.CMBSTKI_ItemID.MaxLength = 20;
            this.CMBSTKI_ItemID.Name = "CMBSTKI_ItemID";
            this.CMBSTKI_ItemID.Size = new System.Drawing.Size(200, 21);
            this.CMBSTKI_ItemID.TabIndex = 4;
            this.CMBSTKI_ItemID.Tag = "1";
            this.CMBSTKI_ItemID.SelectedValueChanged += new System.EventHandler(this.CMBSTKI_ItemID_SelectedValueChanged_1);
            this.CMBSTKI_ItemID.Leave += new System.EventHandler(this.CMBSTKI_ItemID_Leave);
            // 
            // LBLSTKI_ItemID
            // 
            this.LBLSTKI_ItemID.AutoSize = true;
            this.LBLSTKI_ItemID.ForeColor = System.Drawing.Color.Black;
            this.LBLSTKI_ItemID.Location = new System.Drawing.Point(26, 7);
            this.LBLSTKI_ItemID.Name = "LBLSTKI_ItemID";
            this.LBLSTKI_ItemID.Size = new System.Drawing.Size(44, 13);
            this.LBLSTKI_ItemID.TabIndex = 53;
            this.LBLSTKI_ItemID.Text = "Item ID:";
            // 
            // PANUOM
            // 
            this.PANUOM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PANUOM.Controls.Add(this.CHKUOM);
            this.PANUOM.Controls.Add(this.CMBSTKU_Desc);
            this.PANUOM.Controls.Add(this.label1);
            this.PANUOM.Enabled = false;
            this.PANUOM.Location = new System.Drawing.Point(232, 63);
            this.PANUOM.Name = "PANUOM";
            this.PANUOM.Size = new System.Drawing.Size(377, 32);
            this.PANUOM.TabIndex = 57;
            // 
            // CHKUOM
            // 
            this.CHKUOM.AutoSize = true;
            this.CHKUOM.Checked = true;
            this.CHKUOM.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CHKUOM.Location = new System.Drawing.Point(322, 8);
            this.CHKUOM.Name = "CHKUOM";
            this.CHKUOM.Size = new System.Drawing.Size(37, 17);
            this.CHKUOM.TabIndex = 7;
            this.CHKUOM.Text = "All";
            this.CHKUOM.UseVisualStyleBackColor = true;
            this.CHKUOM.CheckedChanged += new System.EventHandler(this.CHKUOM_CheckedChanged);
            // 
            // CMBSTKU_Desc
            // 
            this.CMBSTKU_Desc.FormattingEnabled = true;
            this.CMBSTKU_Desc.Location = new System.Drawing.Point(110, 7);
            this.CMBSTKU_Desc.MaxLength = 20;
            this.CMBSTKU_Desc.Name = "CMBSTKU_Desc";
            this.CMBSTKU_Desc.Size = new System.Drawing.Size(200, 21);
            this.CMBSTKU_Desc.TabIndex = 6;
            this.CMBSTKU_Desc.Tag = "1";
            this.CMBSTKU_Desc.SelectedValueChanged += new System.EventHandler(this.CMBSTKU_Desc_SelectedValueChanged);
            this.CMBSTKU_Desc.Leave += new System.EventHandler(this.CMBSTKU_Desc_Leave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(26, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 53;
            this.label1.Text = "UOM:";
            // 
            // PANProdFam
            // 
            this.PANProdFam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PANProdFam.Controls.Add(this.CHKProdFam);
            this.PANProdFam.Controls.Add(this.CMBSTKP_ProductFamily);
            this.PANProdFam.Controls.Add(this.label2);
            this.PANProdFam.Enabled = false;
            this.PANProdFam.Location = new System.Drawing.Point(232, 104);
            this.PANProdFam.Name = "PANProdFam";
            this.PANProdFam.Size = new System.Drawing.Size(377, 32);
            this.PANProdFam.TabIndex = 58;
            // 
            // CHKProdFam
            // 
            this.CHKProdFam.AutoSize = true;
            this.CHKProdFam.Checked = true;
            this.CHKProdFam.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CHKProdFam.Location = new System.Drawing.Point(322, 8);
            this.CHKProdFam.Name = "CHKProdFam";
            this.CHKProdFam.Size = new System.Drawing.Size(37, 17);
            this.CHKProdFam.TabIndex = 9;
            this.CHKProdFam.Text = "All";
            this.CHKProdFam.UseVisualStyleBackColor = true;
            this.CHKProdFam.CheckedChanged += new System.EventHandler(this.CHKProdFam_CheckedChanged);
            // 
            // CMBSTKP_ProductFamily
            // 
            this.CMBSTKP_ProductFamily.FormattingEnabled = true;
            this.CMBSTKP_ProductFamily.Location = new System.Drawing.Point(110, 5);
            this.CMBSTKP_ProductFamily.MaxLength = 20;
            this.CMBSTKP_ProductFamily.Name = "CMBSTKP_ProductFamily";
            this.CMBSTKP_ProductFamily.Size = new System.Drawing.Size(200, 21);
            this.CMBSTKP_ProductFamily.TabIndex = 8;
            this.CMBSTKP_ProductFamily.Tag = "1";
            this.CMBSTKP_ProductFamily.SelectedValueChanged += new System.EventHandler(this.CMBSTKP_ProductFamily_SelectedValueChanged);
            this.CMBSTKP_ProductFamily.Leave += new System.EventHandler(this.CMBSTKP_ProductFamily_Leave);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(26, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 13);
            this.label2.TabIndex = 53;
            this.label2.Text = "Product Family:";
            // 
            // PANLocLot
            // 
            this.PANLocLot.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PANLocLot.Controls.Add(this.CHKAllLocLot);
            this.PANLocLot.Controls.Add(this.CHKLocLot);
            this.PANLocLot.Controls.Add(this.CHKLocLotAllItemID);
            this.PANLocLot.Controls.Add(this.CMBSTKI_ItemIDLocLot);
            this.PANLocLot.Controls.Add(this.label3);
            this.PANLocLot.Enabled = false;
            this.PANLocLot.Location = new System.Drawing.Point(232, 153);
            this.PANLocLot.Name = "PANLocLot";
            this.PANLocLot.Size = new System.Drawing.Size(377, 52);
            this.PANLocLot.TabIndex = 59;
            // 
            // CHKAllLocLot
            // 
            this.CHKAllLocLot.AutoSize = true;
            this.CHKAllLocLot.Checked = true;
            this.CHKAllLocLot.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CHKAllLocLot.Location = new System.Drawing.Point(225, 32);
            this.CHKAllLocLot.Name = "CHKAllLocLot";
            this.CHKAllLocLot.Size = new System.Drawing.Size(37, 17);
            this.CHKAllLocLot.TabIndex = 13;
            this.CHKAllLocLot.Text = "All";
            this.CHKAllLocLot.UseVisualStyleBackColor = true;
            this.CHKAllLocLot.CheckedChanged += new System.EventHandler(this.CHKAllLocLot_CheckedChanged);
            // 
            // CHKLocLot
            // 
            this.CHKLocLot.AutoSize = true;
            this.CHKLocLot.Checked = true;
            this.CHKLocLot.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CHKLocLot.Location = new System.Drawing.Point(110, 32);
            this.CHKLocLot.Name = "CHKLocLot";
            this.CHKLocLot.Size = new System.Drawing.Size(109, 17);
            this.CHKLocLot.TabIndex = 12;
            this.CHKLocLot.Text = "Loc/Lot Traking?";
            this.CHKLocLot.UseVisualStyleBackColor = true;
            // 
            // CHKLocLotAllItemID
            // 
            this.CHKLocLotAllItemID.AutoSize = true;
            this.CHKLocLotAllItemID.Checked = true;
            this.CHKLocLotAllItemID.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CHKLocLotAllItemID.Location = new System.Drawing.Point(322, 8);
            this.CHKLocLotAllItemID.Name = "CHKLocLotAllItemID";
            this.CHKLocLotAllItemID.Size = new System.Drawing.Size(37, 17);
            this.CHKLocLotAllItemID.TabIndex = 11;
            this.CHKLocLotAllItemID.Text = "All";
            this.CHKLocLotAllItemID.UseVisualStyleBackColor = true;
            this.CHKLocLotAllItemID.CheckedChanged += new System.EventHandler(this.CHKLocLotAllItemID_CheckedChanged);
            // 
            // CMBSTKI_ItemIDLocLot
            // 
            this.CMBSTKI_ItemIDLocLot.FormattingEnabled = true;
            this.CMBSTKI_ItemIDLocLot.Location = new System.Drawing.Point(110, 5);
            this.CMBSTKI_ItemIDLocLot.MaxLength = 20;
            this.CMBSTKI_ItemIDLocLot.Name = "CMBSTKI_ItemIDLocLot";
            this.CMBSTKI_ItemIDLocLot.Size = new System.Drawing.Size(200, 21);
            this.CMBSTKI_ItemIDLocLot.TabIndex = 10;
            this.CMBSTKI_ItemIDLocLot.Tag = "1";
            this.CMBSTKI_ItemIDLocLot.SelectedValueChanged += new System.EventHandler(this.CMBSTKI_ItemIDLocLot_SelectedValueChanged);
            this.CMBSTKI_ItemIDLocLot.Leave += new System.EventHandler(this.CMBSTKI_ItemIDLocLot_Leave);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(26, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 13);
            this.label3.TabIndex = 53;
            this.label3.Text = "ItemID:";
            // 
            // frmReportStockItems
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1037, 674);
            this.Controls.Add(this.PANLocLot);
            this.Controls.Add(this.PANProdFam);
            this.Controls.Add(this.PANUOM);
            this.Controls.Add(this.PANNoFilter);
            this.Controls.Add(this.GRPOptions);
            this.Controls.Add(this.RPTItems);
            this.Controls.Add(this.BTNShow);
            this.Controls.Add(this.BTNClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.Name = "frmReportStockItems";
            this.Text = "Report Stock Items";
            this.Load += new System.EventHandler(this.frmReportStockItems_Load);
            this.Shown += new System.EventHandler(this.frmReportStockItems_Shown);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.frmReportStockItems_Paint);
            this.GRPOptions.ResumeLayout(false);
            this.GRPOptions.PerformLayout();
            this.PANNoFilter.ResumeLayout(false);
            this.PANNoFilter.PerformLayout();
            this.PANUOM.ResumeLayout(false);
            this.PANUOM.PerformLayout();
            this.PANProdFam.ResumeLayout(false);
            this.PANProdFam.PerformLayout();
            this.PANLocLot.ResumeLayout(false);
            this.PANLocLot.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer RPTItems;
        private System.Windows.Forms.Button BTNShow;
        private System.Windows.Forms.Button BTNClose;
        private System.Windows.Forms.GroupBox GRPOptions;
        private System.Windows.Forms.RadioButton RBTNUOM;
        private System.Windows.Forms.RadioButton RBTNNoFilter;
        private System.Windows.Forms.RadioButton RBTNLocLot;
        private System.Windows.Forms.RadioButton RBTNProdFam;
        private System.Windows.Forms.Panel PANNoFilter;
        private System.Windows.Forms.CheckBox CHKNoFilter;
        private System.Windows.Forms.ComboBox CMBSTKI_ItemID;
        private System.Windows.Forms.Label LBLSTKI_ItemID;
        private System.Windows.Forms.Panel PANUOM;
        private System.Windows.Forms.CheckBox CHKUOM;
        private System.Windows.Forms.ComboBox CMBSTKU_Desc;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel PANProdFam;
        private System.Windows.Forms.CheckBox CHKProdFam;
        private System.Windows.Forms.ComboBox CMBSTKP_ProductFamily;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel PANLocLot;
        private System.Windows.Forms.CheckBox CHKLocLotAllItemID;
        private System.Windows.Forms.ComboBox CMBSTKI_ItemIDLocLot;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox CHKLocLot;
        private System.Windows.Forms.CheckBox CHKAllLocLot;
    }
}