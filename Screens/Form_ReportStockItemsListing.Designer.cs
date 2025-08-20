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
            BTNShow = new Button();
            BTNClose = new Button();
            GRPOptions = new GroupBox();
            RBTNLocLot = new RadioButton();
            RBTNProdFam = new RadioButton();
            RBTNUOM = new RadioButton();
            RBTNNoFilter = new RadioButton();
            PANNoFilter = new Panel();
            CHKNoFilter = new CheckBox();
            CMBSTKI_ItemID = new ComboBox();
            LBLSTKI_ItemID = new Label();
            PANUOM = new Panel();
            CHKUOM = new CheckBox();
            CMBSTKU_Desc = new ComboBox();
            label1 = new Label();
            PANProdFam = new Panel();
            CHKProdFam = new CheckBox();
            CMBSTKP_ProductFamily = new ComboBox();
            label2 = new Label();
            PANLocLot = new Panel();
            CHKAllLocLot = new CheckBox();
            CHKLocLot = new CheckBox();
            CHKLocLotAllItemID = new CheckBox();
            CMBSTKI_ItemIDLocLot = new ComboBox();
            label3 = new Label();
            GRPOptions.SuspendLayout();
            PANNoFilter.SuspendLayout();
            PANUOM.SuspendLayout();
            PANProdFam.SuspendLayout();
            PANLocLot.SuspendLayout();
            SuspendLayout();
            // 
            // BTNShow
            // 
            BTNShow.Location = new Point(1092, 27);
            BTNShow.Margin = new Padding(4, 3, 4, 3);
            BTNShow.Name = "BTNShow";
            BTNShow.Size = new Size(112, 27);
            BTNShow.TabIndex = 14;
            BTNShow.Text = "Show Report";
            BTNShow.UseVisualStyleBackColor = true;
            BTNShow.Click += BTNShow_Click;
            // 
            // BTNClose
            // 
            BTNClose.DialogResult = DialogResult.Cancel;
            BTNClose.Location = new Point(1092, 85);
            BTNClose.Margin = new Padding(4, 3, 4, 3);
            BTNClose.Name = "BTNClose";
            BTNClose.Size = new Size(112, 27);
            BTNClose.TabIndex = 15;
            BTNClose.Text = "Close";
            BTNClose.UseVisualStyleBackColor = true;
            BTNClose.Click += BTNClose_Click;
            // 
            // GRPOptions
            // 
            GRPOptions.Controls.Add(RBTNLocLot);
            GRPOptions.Controls.Add(RBTNProdFam);
            GRPOptions.Controls.Add(RBTNUOM);
            GRPOptions.Controls.Add(RBTNNoFilter);
            GRPOptions.Location = new Point(7, 7);
            GRPOptions.Margin = new Padding(4, 3, 4, 3);
            GRPOptions.Name = "GRPOptions";
            GRPOptions.Padding = new Padding(4, 3, 4, 3);
            GRPOptions.Size = new Size(257, 230);
            GRPOptions.TabIndex = 55;
            GRPOptions.TabStop = false;
            GRPOptions.Text = "Report Options";
            // 
            // RBTNLocLot
            // 
            RBTNLocLot.AutoSize = true;
            RBTNLocLot.Location = new Point(21, 180);
            RBTNLocLot.Margin = new Padding(4, 3, 4, 3);
            RBTNLocLot.Name = "RBTNLocLot";
            RBTNLocLot.Size = new Size(168, 19);
            RBTNLocLot.TabIndex = 3;
            RBTNLocLot.Text = "With Location/Lot Tracking";
            RBTNLocLot.UseVisualStyleBackColor = true;
            RBTNLocLot.CheckedChanged += RBTNLocLot_CheckedChanged;
            // 
            // RBTNProdFam
            // 
            RBTNProdFam.AutoSize = true;
            RBTNProdFam.Location = new Point(20, 126);
            RBTNProdFam.Margin = new Padding(4, 3, 4, 3);
            RBTNProdFam.Name = "RBTNProdFam";
            RBTNProdFam.Size = new Size(121, 19);
            RBTNProdFam.TabIndex = 2;
            RBTNProdFam.Text = "By Product Family";
            RBTNProdFam.UseVisualStyleBackColor = true;
            RBTNProdFam.CheckedChanged += RBTNProdFam_CheckedChanged;
            // 
            // RBTNUOM
            // 
            RBTNUOM.AutoSize = true;
            RBTNUOM.Location = new Point(20, 76);
            RBTNUOM.Margin = new Padding(4, 3, 4, 3);
            RBTNUOM.Name = "RBTNUOM";
            RBTNUOM.Size = new Size(69, 19);
            RBTNUOM.TabIndex = 1;
            RBTNUOM.Text = "By UOM";
            RBTNUOM.UseVisualStyleBackColor = true;
            RBTNUOM.CheckedChanged += RBTNUOM_CheckedChanged;
            // 
            // RBTNNoFilter
            // 
            RBTNNoFilter.AutoSize = true;
            RBTNNoFilter.Checked = true;
            RBTNNoFilter.Location = new Point(21, 31);
            RBTNNoFilter.Margin = new Padding(4, 3, 4, 3);
            RBTNNoFilter.Name = "RBTNNoFilter";
            RBTNNoFilter.Size = new Size(70, 19);
            RBTNNoFilter.TabIndex = 0;
            RBTNNoFilter.TabStop = true;
            RBTNNoFilter.Text = "No Filter";
            RBTNNoFilter.UseVisualStyleBackColor = true;
            RBTNNoFilter.CheckedChanged += RBTNNoFilter_CheckedChanged;
            // 
            // PANNoFilter
            // 
            PANNoFilter.BorderStyle = BorderStyle.FixedSingle;
            PANNoFilter.Controls.Add(CHKNoFilter);
            PANNoFilter.Controls.Add(CMBSTKI_ItemID);
            PANNoFilter.Controls.Add(LBLSTKI_ItemID);
            PANNoFilter.Location = new Point(271, 21);
            PANNoFilter.Margin = new Padding(4, 3, 4, 3);
            PANNoFilter.Name = "PANNoFilter";
            PANNoFilter.Size = new Size(440, 37);
            PANNoFilter.TabIndex = 56;
            // 
            // CHKNoFilter
            // 
            CHKNoFilter.AutoSize = true;
            CHKNoFilter.Checked = true;
            CHKNoFilter.CheckState = CheckState.Checked;
            CHKNoFilter.Location = new Point(376, 9);
            CHKNoFilter.Margin = new Padding(4, 3, 4, 3);
            CHKNoFilter.Name = "CHKNoFilter";
            CHKNoFilter.Size = new Size(40, 19);
            CHKNoFilter.TabIndex = 5;
            CHKNoFilter.Text = "All";
            CHKNoFilter.UseVisualStyleBackColor = true;
            CHKNoFilter.CheckedChanged += CHKNoFilter_CheckedChanged;
            // 
            // CMBSTKI_ItemID
            // 
            CMBSTKI_ItemID.FormattingEnabled = true;
            CMBSTKI_ItemID.Location = new Point(128, 7);
            CMBSTKI_ItemID.Margin = new Padding(4, 3, 4, 3);
            CMBSTKI_ItemID.MaxLength = 20;
            CMBSTKI_ItemID.Name = "CMBSTKI_ItemID";
            CMBSTKI_ItemID.Size = new Size(233, 23);
            CMBSTKI_ItemID.TabIndex = 4;
            CMBSTKI_ItemID.Tag = "1";
            CMBSTKI_ItemID.SelectedValueChanged += CMBSTKI_ItemID_SelectedValueChanged_1;
            CMBSTKI_ItemID.Leave += CMBSTKI_ItemID_Leave;
            // 
            // LBLSTKI_ItemID
            // 
            LBLSTKI_ItemID.AutoSize = true;
            LBLSTKI_ItemID.ForeColor = Color.Black;
            LBLSTKI_ItemID.Location = new Point(30, 8);
            LBLSTKI_ItemID.Margin = new Padding(4, 0, 4, 0);
            LBLSTKI_ItemID.Name = "LBLSTKI_ItemID";
            LBLSTKI_ItemID.Size = new Size(48, 15);
            LBLSTKI_ItemID.TabIndex = 53;
            LBLSTKI_ItemID.Text = "Item ID:";
            // 
            // PANUOM
            // 
            PANUOM.BorderStyle = BorderStyle.FixedSingle;
            PANUOM.Controls.Add(CHKUOM);
            PANUOM.Controls.Add(CMBSTKU_Desc);
            PANUOM.Controls.Add(label1);
            PANUOM.Enabled = false;
            PANUOM.Location = new Point(271, 73);
            PANUOM.Margin = new Padding(4, 3, 4, 3);
            PANUOM.Name = "PANUOM";
            PANUOM.Size = new Size(440, 37);
            PANUOM.TabIndex = 57;
            // 
            // CHKUOM
            // 
            CHKUOM.AutoSize = true;
            CHKUOM.Checked = true;
            CHKUOM.CheckState = CheckState.Checked;
            CHKUOM.Location = new Point(376, 9);
            CHKUOM.Margin = new Padding(4, 3, 4, 3);
            CHKUOM.Name = "CHKUOM";
            CHKUOM.Size = new Size(40, 19);
            CHKUOM.TabIndex = 7;
            CHKUOM.Text = "All";
            CHKUOM.UseVisualStyleBackColor = true;
            CHKUOM.CheckedChanged += CHKUOM_CheckedChanged;
            // 
            // CMBSTKU_Desc
            // 
            CMBSTKU_Desc.FormattingEnabled = true;
            CMBSTKU_Desc.Location = new Point(128, 8);
            CMBSTKU_Desc.Margin = new Padding(4, 3, 4, 3);
            CMBSTKU_Desc.MaxLength = 20;
            CMBSTKU_Desc.Name = "CMBSTKU_Desc";
            CMBSTKU_Desc.Size = new Size(233, 23);
            CMBSTKU_Desc.TabIndex = 6;
            CMBSTKU_Desc.Tag = "1";
            CMBSTKU_Desc.SelectedValueChanged += CMBSTKU_Desc_SelectedValueChanged;
            CMBSTKU_Desc.Leave += CMBSTKU_Desc_Leave;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Black;
            label1.Location = new Point(30, 12);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 53;
            label1.Text = "UOM:";
            // 
            // PANProdFam
            // 
            PANProdFam.BorderStyle = BorderStyle.FixedSingle;
            PANProdFam.Controls.Add(CHKProdFam);
            PANProdFam.Controls.Add(CMBSTKP_ProductFamily);
            PANProdFam.Controls.Add(label2);
            PANProdFam.Enabled = false;
            PANProdFam.Location = new Point(271, 120);
            PANProdFam.Margin = new Padding(4, 3, 4, 3);
            PANProdFam.Name = "PANProdFam";
            PANProdFam.Size = new Size(440, 37);
            PANProdFam.TabIndex = 58;
            // 
            // CHKProdFam
            // 
            CHKProdFam.AutoSize = true;
            CHKProdFam.Checked = true;
            CHKProdFam.CheckState = CheckState.Checked;
            CHKProdFam.Location = new Point(376, 9);
            CHKProdFam.Margin = new Padding(4, 3, 4, 3);
            CHKProdFam.Name = "CHKProdFam";
            CHKProdFam.Size = new Size(40, 19);
            CHKProdFam.TabIndex = 9;
            CHKProdFam.Text = "All";
            CHKProdFam.UseVisualStyleBackColor = true;
            CHKProdFam.CheckedChanged += CHKProdFam_CheckedChanged;
            // 
            // CMBSTKP_ProductFamily
            // 
            CMBSTKP_ProductFamily.FormattingEnabled = true;
            CMBSTKP_ProductFamily.Location = new Point(128, 6);
            CMBSTKP_ProductFamily.Margin = new Padding(4, 3, 4, 3);
            CMBSTKP_ProductFamily.MaxLength = 20;
            CMBSTKP_ProductFamily.Name = "CMBSTKP_ProductFamily";
            CMBSTKP_ProductFamily.Size = new Size(233, 23);
            CMBSTKP_ProductFamily.TabIndex = 8;
            CMBSTKP_ProductFamily.Tag = "1";
            CMBSTKP_ProductFamily.SelectedValueChanged += CMBSTKP_ProductFamily_SelectedValueChanged;
            CMBSTKP_ProductFamily.Leave += CMBSTKP_ProductFamily_Leave;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Black;
            label2.Location = new Point(30, 10);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(90, 15);
            label2.TabIndex = 53;
            label2.Text = "Product Family:";
            // 
            // PANLocLot
            // 
            PANLocLot.BorderStyle = BorderStyle.FixedSingle;
            PANLocLot.Controls.Add(CHKAllLocLot);
            PANLocLot.Controls.Add(CHKLocLot);
            PANLocLot.Controls.Add(CHKLocLotAllItemID);
            PANLocLot.Controls.Add(CMBSTKI_ItemIDLocLot);
            PANLocLot.Controls.Add(label3);
            PANLocLot.Enabled = false;
            PANLocLot.Location = new Point(271, 177);
            PANLocLot.Margin = new Padding(4, 3, 4, 3);
            PANLocLot.Name = "PANLocLot";
            PANLocLot.Size = new Size(440, 60);
            PANLocLot.TabIndex = 59;
            // 
            // CHKAllLocLot
            // 
            CHKAllLocLot.AutoSize = true;
            CHKAllLocLot.Checked = true;
            CHKAllLocLot.CheckState = CheckState.Checked;
            CHKAllLocLot.Location = new Point(262, 37);
            CHKAllLocLot.Margin = new Padding(4, 3, 4, 3);
            CHKAllLocLot.Name = "CHKAllLocLot";
            CHKAllLocLot.Size = new Size(40, 19);
            CHKAllLocLot.TabIndex = 13;
            CHKAllLocLot.Text = "All";
            CHKAllLocLot.UseVisualStyleBackColor = true;
            CHKAllLocLot.CheckedChanged += CHKAllLocLot_CheckedChanged;
            // 
            // CHKLocLot
            // 
            CHKLocLot.AutoSize = true;
            CHKLocLot.Checked = true;
            CHKLocLot.CheckState = CheckState.Checked;
            CHKLocLot.Location = new Point(128, 37);
            CHKLocLot.Margin = new Padding(4, 3, 4, 3);
            CHKLocLot.Name = "CHKLocLot";
            CHKLocLot.Size = new Size(113, 19);
            CHKLocLot.TabIndex = 12;
            CHKLocLot.Text = "Loc/Lot Traking?";
            CHKLocLot.UseVisualStyleBackColor = true;
            // 
            // CHKLocLotAllItemID
            // 
            CHKLocLotAllItemID.AutoSize = true;
            CHKLocLotAllItemID.Checked = true;
            CHKLocLotAllItemID.CheckState = CheckState.Checked;
            CHKLocLotAllItemID.Location = new Point(376, 9);
            CHKLocLotAllItemID.Margin = new Padding(4, 3, 4, 3);
            CHKLocLotAllItemID.Name = "CHKLocLotAllItemID";
            CHKLocLotAllItemID.Size = new Size(40, 19);
            CHKLocLotAllItemID.TabIndex = 11;
            CHKLocLotAllItemID.Text = "All";
            CHKLocLotAllItemID.UseVisualStyleBackColor = true;
            CHKLocLotAllItemID.CheckedChanged += CHKLocLotAllItemID_CheckedChanged;
            // 
            // CMBSTKI_ItemIDLocLot
            // 
            CMBSTKI_ItemIDLocLot.FormattingEnabled = true;
            CMBSTKI_ItemIDLocLot.Location = new Point(128, 6);
            CMBSTKI_ItemIDLocLot.Margin = new Padding(4, 3, 4, 3);
            CMBSTKI_ItemIDLocLot.MaxLength = 20;
            CMBSTKI_ItemIDLocLot.Name = "CMBSTKI_ItemIDLocLot";
            CMBSTKI_ItemIDLocLot.Size = new Size(233, 23);
            CMBSTKI_ItemIDLocLot.TabIndex = 10;
            CMBSTKI_ItemIDLocLot.Tag = "1";
            CMBSTKI_ItemIDLocLot.SelectedValueChanged += CMBSTKI_ItemIDLocLot_SelectedValueChanged;
            CMBSTKI_ItemIDLocLot.Leave += CMBSTKI_ItemIDLocLot_Leave;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Black;
            label3.Location = new Point(30, 10);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(45, 15);
            label3.TabIndex = 53;
            label3.Text = "ItemID:";
            // 
            // frmReportStockItems
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1210, 778);
            Controls.Add(PANLocLot);
            Controls.Add(PANProdFam);
            Controls.Add(PANUOM);
            Controls.Add(PANNoFilter);
            Controls.Add(GRPOptions);
            Controls.Add(BTNShow);
            Controls.Add(BTNClose);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "frmReportStockItems";
            Text = "Report Stock Items";
            Load += frmReportStockItems_Load;
            Shown += frmReportStockItems_Shown;
            Paint += frmReportStockItems_Paint;
            GRPOptions.ResumeLayout(false);
            GRPOptions.PerformLayout();
            PANNoFilter.ResumeLayout(false);
            PANNoFilter.PerformLayout();
            PANUOM.ResumeLayout(false);
            PANUOM.PerformLayout();
            PANProdFam.ResumeLayout(false);
            PANProdFam.PerformLayout();
            PANLocLot.ResumeLayout(false);
            PANLocLot.PerformLayout();
            ResumeLayout(false);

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