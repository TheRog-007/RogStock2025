namespace RogStock2025.Screens
{
    partial class frmReportLots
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
            this.RPTLots = new Microsoft.Reporting.WinForms.ReportViewer();
            this.BTNShow = new System.Windows.Forms.Button();
            this.BTNClose = new System.Windows.Forms.Button();
            this.PANNoFilter = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.CHKAllLots = new System.Windows.Forms.CheckBox();
            this.CMBLOT_ID = new System.Windows.Forms.ComboBox();
            this.CHKALLItems = new System.Windows.Forms.CheckBox();
            this.CMBSTKI_ItemID = new System.Windows.Forms.ComboBox();
            this.LBLSTKI_ItemID = new System.Windows.Forms.Label();
            this.PANNoFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // RPTLots
            // 
            this.RPTLots.Enabled = false;
            this.RPTLots.Location = new System.Drawing.Point(11, 116);
            this.RPTLots.Name = "RPTLots";
         //   this.RPTLots.ServerReport.BearerToken = null;
            this.RPTLots.ServerReport.DisplayName = "UOM Listing";
            this.RPTLots.ServerReport.ReportPath = "/projects/VisualStudio/Csharp/RogStock2025/RogStock_Reports\\rptUOM";
            this.RPTLots.ServerReport.ReportServerUrl = new System.Uri("http://DESKTOP-06NTVAV:80/ReportServer", System.UriKind.Absolute);
            this.RPTLots.Size = new System.Drawing.Size(1008, 419);
            this.RPTLots.TabIndex = 64;
            this.RPTLots.Paint += new System.Windows.Forms.PaintEventHandler(this.frmReportLots_Paint);
            // 
            // BTNShow
            // 
            this.BTNShow.Location = new System.Drawing.Point(918, 20);
            this.BTNShow.Name = "BTNShow";
            this.BTNShow.Size = new System.Drawing.Size(96, 23);
            this.BTNShow.TabIndex = 4;
            this.BTNShow.Text = "Show Report";
            this.BTNShow.UseVisualStyleBackColor = true;
            this.BTNShow.Click += new System.EventHandler(this.BTNShow_Click);
            // 
            // BTNClose
            // 
            this.BTNClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.BTNClose.Location = new System.Drawing.Point(918, 71);
            this.BTNClose.Name = "BTNClose";
            this.BTNClose.Size = new System.Drawing.Size(96, 23);
            this.BTNClose.TabIndex = 5;
            this.BTNClose.Text = "Close";
            this.BTNClose.UseVisualStyleBackColor = true;
            this.BTNClose.Click += new System.EventHandler(this.BTNClose_Click);
            // 
            // PANNoFilter
            // 
            this.PANNoFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PANNoFilter.Controls.Add(this.label1);
            this.PANNoFilter.Controls.Add(this.CHKAllLots);
            this.PANNoFilter.Controls.Add(this.CMBLOT_ID);
            this.PANNoFilter.Controls.Add(this.CHKALLItems);
            this.PANNoFilter.Controls.Add(this.CMBSTKI_ItemID);
            this.PANNoFilter.Controls.Add(this.LBLSTKI_ItemID);
            this.PANNoFilter.Location = new System.Drawing.Point(12, 12);
            this.PANNoFilter.Name = "PANNoFilter";
            this.PANNoFilter.Size = new System.Drawing.Size(366, 68);
            this.PANNoFilter.TabIndex = 61;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(26, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 13);
            this.label1.TabIndex = 61;
            this.label1.Text = "Lot Number:";
            // 
            // CHKAllLots
            // 
            this.CHKAllLots.AutoSize = true;
            this.CHKAllLots.Checked = true;
            this.CHKAllLots.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CHKAllLots.Location = new System.Drawing.Point(322, 37);
            this.CHKAllLots.Name = "CHKAllLots";
            this.CHKAllLots.Size = new System.Drawing.Size(37, 17);
            this.CHKAllLots.TabIndex = 3;
            this.CHKAllLots.Text = "All";
            this.CHKAllLots.UseVisualStyleBackColor = true;
            this.CHKAllLots.CheckedChanged += new System.EventHandler(this.CHKAllLots_CheckedChanged);
            // 
            // CMBLOT_ID
            // 
            this.CMBLOT_ID.FormattingEnabled = true;
            this.CMBLOT_ID.Location = new System.Drawing.Point(110, 33);
            this.CMBLOT_ID.MaxLength = 30;
            this.CMBLOT_ID.Name = "CMBLOT_ID";
            this.CMBLOT_ID.Size = new System.Drawing.Size(200, 21);
            this.CMBLOT_ID.TabIndex = 2;
            this.CMBLOT_ID.Tag = "1";
            this.CMBLOT_ID.SelectedValueChanged += new System.EventHandler(this.CMBLOT_ID_SelectedValueChanged);
            this.CMBLOT_ID.Leave += new System.EventHandler(this.CMBLOT_ID_Leave);
            // 
            // CHKALLItems
            // 
            this.CHKALLItems.AutoSize = true;
            this.CHKALLItems.Checked = true;
            this.CHKALLItems.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CHKALLItems.Location = new System.Drawing.Point(322, 8);
            this.CHKALLItems.Name = "CHKALLItems";
            this.CHKALLItems.Size = new System.Drawing.Size(37, 17);
            this.CHKALLItems.TabIndex = 1;
            this.CHKALLItems.Text = "All";
            this.CHKALLItems.UseVisualStyleBackColor = true;
            this.CHKALLItems.CheckedChanged += new System.EventHandler(this.CHKALLItems_CheckedChanged);
            // 
            // CMBSTKI_ItemID
            // 
            this.CMBSTKI_ItemID.FormattingEnabled = true;
            this.CMBSTKI_ItemID.Location = new System.Drawing.Point(110, 6);
            this.CMBSTKI_ItemID.MaxLength = 20;
            this.CMBSTKI_ItemID.Name = "CMBSTKI_ItemID";
            this.CMBSTKI_ItemID.Size = new System.Drawing.Size(200, 21);
            this.CMBSTKI_ItemID.TabIndex = 0;
            this.CMBSTKI_ItemID.Tag = "1";
            this.CMBSTKI_ItemID.SelectedValueChanged += new System.EventHandler(this.CMBSTKI_ItemID_SelectedValueChanged);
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
            // frmReportLots
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1026, 543);
            this.Controls.Add(this.RPTLots);
            this.Controls.Add(this.BTNShow);
            this.Controls.Add(this.BTNClose);
            this.Controls.Add(this.PANNoFilter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.Name = "frmReportLots";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Report Lots";
            this.Load += new System.EventHandler(this.frmReportLots_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.frmReportLots_Paint);
            this.PANNoFilter.ResumeLayout(false);
            this.PANNoFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer RPTLots;
        private System.Windows.Forms.Button BTNShow;
        private System.Windows.Forms.Button BTNClose;
        private System.Windows.Forms.Panel PANNoFilter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox CHKAllLots;
        private System.Windows.Forms.ComboBox CMBLOT_ID;
        private System.Windows.Forms.CheckBox CHKALLItems;
        private System.Windows.Forms.ComboBox CMBSTKI_ItemID;
        private System.Windows.Forms.Label LBLSTKI_ItemID;
    }
}