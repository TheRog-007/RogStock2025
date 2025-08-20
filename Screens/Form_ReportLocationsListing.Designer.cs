namespace RogStock2025.Screens
{
    partial class frmReportLocations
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
            PANNoFilter = new Panel();
            label1 = new Label();
            CHKAllLocations = new CheckBox();
            CMBLOC_Location = new ComboBox();
            CHKALLItems = new CheckBox();
            CMBSTKI_ItemID = new ComboBox();
            LBLSTKI_ItemID = new Label();
            BTNShow = new Button();
            BTNClose = new Button();
            PANNoFilter.SuspendLayout();
            SuspendLayout();
            // 
            // PANNoFilter
            // 
            PANNoFilter.BorderStyle = BorderStyle.FixedSingle;
            PANNoFilter.Controls.Add(label1);
            PANNoFilter.Controls.Add(CHKAllLocations);
            PANNoFilter.Controls.Add(CMBLOC_Location);
            PANNoFilter.Controls.Add(CHKALLItems);
            PANNoFilter.Controls.Add(CMBSTKI_ItemID);
            PANNoFilter.Controls.Add(LBLSTKI_ItemID);
            PANNoFilter.Location = new Point(14, 14);
            PANNoFilter.Margin = new Padding(4, 3, 4, 3);
            PANNoFilter.Name = "PANNoFilter";
            PANNoFilter.Size = new Size(427, 78);
            PANNoFilter.TabIndex = 57;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Black;
            label1.Location = new Point(30, 44);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(56, 15);
            label1.TabIndex = 61;
            label1.Text = "Location:";
            // 
            // CHKAllLocations
            // 
            CHKAllLocations.AutoSize = true;
            CHKAllLocations.Checked = true;
            CHKAllLocations.CheckState = CheckState.Checked;
            CHKAllLocations.Location = new Point(376, 43);
            CHKAllLocations.Margin = new Padding(4, 3, 4, 3);
            CHKAllLocations.Name = "CHKAllLocations";
            CHKAllLocations.Size = new Size(40, 19);
            CHKAllLocations.TabIndex = 3;
            CHKAllLocations.Text = "All";
            CHKAllLocations.UseVisualStyleBackColor = true;
            CHKAllLocations.CheckedChanged += CHKAllLocations_CheckedChanged;
            // 
            // CMBLOC_Location
            // 
            CMBLOC_Location.FormattingEnabled = true;
            CMBLOC_Location.Location = new Point(128, 38);
            CMBLOC_Location.Margin = new Padding(4, 3, 4, 3);
            CMBLOC_Location.MaxLength = 30;
            CMBLOC_Location.Name = "CMBLOC_Location";
            CMBLOC_Location.Size = new Size(233, 23);
            CMBLOC_Location.TabIndex = 2;
            CMBLOC_Location.Tag = "1";
            CMBLOC_Location.SelectedValueChanged += CMBLOC_Location_SelectedValueChanged;
            CMBLOC_Location.Leave += CMBLOC_Location_Leave;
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
            LBLSTKI_ItemID.Location = new Point(33, 12);
            LBLSTKI_ItemID.Margin = new Padding(4, 0, 4, 0);
            LBLSTKI_ItemID.Name = "LBLSTKI_ItemID";
            LBLSTKI_ItemID.Size = new Size(48, 15);
            LBLSTKI_ItemID.TabIndex = 53;
            LBLSTKI_ItemID.Text = "Item ID:";
            // 
            // BTNShow
            // 
            BTNShow.Location = new Point(1077, 23);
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
            BTNClose.Location = new Point(1077, 82);
            BTNClose.Margin = new Padding(4, 3, 4, 3);
            BTNClose.Name = "BTNClose";
            BTNClose.Size = new Size(112, 27);
            BTNClose.TabIndex = 5;
            BTNClose.Text = "Close";
            BTNClose.UseVisualStyleBackColor = true;
            BTNClose.Click += BTNClose_Click;
            // 
            // frmReportLocations
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1198, 627);
            Controls.Add(BTNShow);
            Controls.Add(BTNClose);
            Controls.Add(PANNoFilter);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "frmReportLocations";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Report Locations";
            Load += frmReportLocations_Load;
            Paint += frmReportLocations_Paint;
            PANNoFilter.ResumeLayout(false);
            PANNoFilter.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PANNoFilter;
        private System.Windows.Forms.CheckBox CHKALLItems;
        private System.Windows.Forms.ComboBox CMBSTKI_ItemID;
        private System.Windows.Forms.Label LBLSTKI_ItemID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox CHKAllLocations;
        private System.Windows.Forms.ComboBox CMBLOC_Location;
        private System.Windows.Forms.Button BTNShow;
        private System.Windows.Forms.Button BTNClose;
        private Microsoft.Reporting.WinForms.ReportViewer RPTLocations;
    }
}