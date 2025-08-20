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
            BTNShow = new Button();
            BTNClose = new Button();
            PANNoFilter = new Panel();
            label1 = new Label();
            CHKAllLots = new CheckBox();
            CMBLOT_ID = new ComboBox();
            CHKALLItems = new CheckBox();
            CMBSTKI_ItemID = new ComboBox();
            LBLSTKI_ItemID = new Label();
            PANNoFilter.SuspendLayout();
            SuspendLayout();
            // 
            // BTNShow
            // 
            BTNShow.Location = new Point(1071, 23);
            BTNShow.Margin = new Padding(4, 3, 4, 3);
            BTNShow.Name = "BTNShow";
            BTNShow.Size = new Size(112, 27);
            BTNShow.TabIndex = 4;
            BTNShow.Text = "Show Report";
            BTNShow.UseVisualStyleBackColor = true;
            BTNShow.Click += BTNShow_Click;
            // 
            // BTNClose
            // 
            BTNClose.DialogResult = DialogResult.Cancel;
            BTNClose.Location = new Point(1071, 82);
            BTNClose.Margin = new Padding(4, 3, 4, 3);
            BTNClose.Name = "BTNClose";
            BTNClose.Size = new Size(112, 27);
            BTNClose.TabIndex = 5;
            BTNClose.Text = "Close";
            BTNClose.UseVisualStyleBackColor = true;
            BTNClose.Click += BTNClose_Click;
            // 
            // PANNoFilter
            // 
            PANNoFilter.BorderStyle = BorderStyle.FixedSingle;
            PANNoFilter.Controls.Add(label1);
            PANNoFilter.Controls.Add(CHKAllLots);
            PANNoFilter.Controls.Add(CMBLOT_ID);
            PANNoFilter.Controls.Add(CHKALLItems);
            PANNoFilter.Controls.Add(CMBSTKI_ItemID);
            PANNoFilter.Controls.Add(LBLSTKI_ItemID);
            PANNoFilter.Location = new Point(14, 14);
            PANNoFilter.Margin = new Padding(4, 3, 4, 3);
            PANNoFilter.Name = "PANNoFilter";
            PANNoFilter.Size = new Size(427, 78);
            PANNoFilter.TabIndex = 61;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Black;
            label1.Location = new Point(30, 44);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(74, 15);
            label1.TabIndex = 61;
            label1.Text = "Lot Number:";
            // 
            // CHKAllLots
            // 
            CHKAllLots.AutoSize = true;
            CHKAllLots.Checked = true;
            CHKAllLots.CheckState = CheckState.Checked;
            CHKAllLots.Location = new Point(376, 43);
            CHKAllLots.Margin = new Padding(4, 3, 4, 3);
            CHKAllLots.Name = "CHKAllLots";
            CHKAllLots.Size = new Size(40, 19);
            CHKAllLots.TabIndex = 3;
            CHKAllLots.Text = "All";
            CHKAllLots.UseVisualStyleBackColor = true;
            CHKAllLots.CheckedChanged += CHKAllLots_CheckedChanged;
            // 
            // CMBLOT_ID
            // 
            CMBLOT_ID.FormattingEnabled = true;
            CMBLOT_ID.Location = new Point(128, 38);
            CMBLOT_ID.Margin = new Padding(4, 3, 4, 3);
            CMBLOT_ID.MaxLength = 30;
            CMBLOT_ID.Name = "CMBLOT_ID";
            CMBLOT_ID.Size = new Size(233, 23);
            CMBLOT_ID.TabIndex = 2;
            CMBLOT_ID.Tag = "1";
            CMBLOT_ID.SelectedValueChanged += CMBLOT_ID_SelectedValueChanged;
            CMBLOT_ID.Leave += CMBLOT_ID_Leave;
            // 
            // CHKALLItems
            // 
            CHKALLItems.AutoSize = true;
            CHKALLItems.Checked = true;
            CHKALLItems.CheckState = CheckState.Checked;
            CHKALLItems.Location = new Point(376, 9);
            CHKALLItems.Margin = new Padding(4, 3, 4, 3);
            CHKALLItems.Name = "CHKALLItems";
            CHKALLItems.Size = new Size(40, 19);
            CHKALLItems.TabIndex = 1;
            CHKALLItems.Text = "All";
            CHKALLItems.UseVisualStyleBackColor = true;
            CHKALLItems.CheckedChanged += CHKALLItems_CheckedChanged;
            // 
            // CMBSTKI_ItemID
            // 
            CMBSTKI_ItemID.FormattingEnabled = true;
            CMBSTKI_ItemID.Location = new Point(128, 7);
            CMBSTKI_ItemID.Margin = new Padding(4, 3, 4, 3);
            CMBSTKI_ItemID.MaxLength = 20;
            CMBSTKI_ItemID.Name = "CMBSTKI_ItemID";
            CMBSTKI_ItemID.Size = new Size(233, 23);
            CMBSTKI_ItemID.TabIndex = 0;
            CMBSTKI_ItemID.Tag = "1";
            CMBSTKI_ItemID.SelectedValueChanged += CMBSTKI_ItemID_SelectedValueChanged;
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
            // frmReportLots
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1197, 627);
            Controls.Add(BTNShow);
            Controls.Add(BTNClose);
            Controls.Add(PANNoFilter);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "frmReportLots";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Report Lots";
            Load += frmReportLots_Load;
            Paint += frmReportLots_Paint;
            PANNoFilter.ResumeLayout(false);
            PANNoFilter.PerformLayout();
            ResumeLayout(false);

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