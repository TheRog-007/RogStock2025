namespace RogStock2025.Screens
{
    partial class frmReportLocTRN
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
            PANLocLot = new Panel();
            label3 = new Label();
            CHKAllLocations = new CheckBox();
            CMBLOC_Location = new ComboBox();
            PANProdFam = new Panel();
            CHKAllDates = new CheckBox();
            DTETo = new DateTimePicker();
            DTEFrom = new DateTimePicker();
            label4 = new Label();
            label2 = new Label();
            PANUOM = new Panel();
            CHKALLOperations = new CheckBox();
            CMBLOCT_Operation = new ComboBox();
            label1 = new Label();
            PANNoFilter = new Panel();
            CHKALLItems = new CheckBox();
            CMBSTKI_ItemID = new ComboBox();
            LBLSTKI_ItemID = new Label();
            BTNShow = new Button();
            BTNClose = new Button();
            PANLocLot.SuspendLayout();
            PANProdFam.SuspendLayout();
            PANUOM.SuspendLayout();
            PANNoFilter.SuspendLayout();
            SuspendLayout();
            // 
            // PANLocLot
            // 
            PANLocLot.BorderStyle = BorderStyle.FixedSingle;
            PANLocLot.Controls.Add(label3);
            PANLocLot.Controls.Add(CHKAllLocations);
            PANLocLot.Controls.Add(CMBLOC_Location);
            PANLocLot.Location = new Point(10, 17);
            PANLocLot.Margin = new Padding(4, 3, 4, 3);
            PANLocLot.Name = "PANLocLot";
            PANLocLot.Size = new Size(460, 37);
            PANLocLot.TabIndex = 66;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Black;
            label3.Location = new Point(29, 14);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 64;
            label3.Text = "Location:";
            // 
            // CHKAllLocations
            // 
            CHKAllLocations.AutoSize = true;
            CHKAllLocations.Checked = true;
            CHKAllLocations.CheckState = CheckState.Checked;
            CHKAllLocations.Location = new Point(374, 13);
            CHKAllLocations.Margin = new Padding(4, 3, 4, 3);
            CHKAllLocations.Name = "CHKAllLocations";
            CHKAllLocations.Size = new Size(40, 19);
            CHKAllLocations.TabIndex = 1;
            CHKAllLocations.Text = "All";
            CHKAllLocations.UseVisualStyleBackColor = true;
            CHKAllLocations.CheckedChanged += CHKAllLocations_CheckedChanged;
            // 
            // CMBLOC_Location
            // 
            CMBLOC_Location.FormattingEnabled = true;
            CMBLOC_Location.Location = new Point(127, 8);
            CMBLOC_Location.Margin = new Padding(4, 3, 4, 3);
            CMBLOC_Location.MaxLength = 30;
            CMBLOC_Location.Name = "CMBLOC_Location";
            CMBLOC_Location.Size = new Size(233, 23);
            CMBLOC_Location.TabIndex = 0;
            CMBLOC_Location.Tag = "1";
            CMBLOC_Location.SelectedValueChanged += CMBLOC_Location_SelectedValueChanged;
            CMBLOC_Location.Leave += CMBLOC_Location_Leave;
            // 
            // PANProdFam
            // 
            PANProdFam.BorderStyle = BorderStyle.FixedSingle;
            PANProdFam.Controls.Add(CHKAllDates);
            PANProdFam.Controls.Add(DTETo);
            PANProdFam.Controls.Add(DTEFrom);
            PANProdFam.Controls.Add(label4);
            PANProdFam.Controls.Add(label2);
            PANProdFam.Location = new Point(10, 165);
            PANProdFam.Margin = new Padding(4, 3, 4, 3);
            PANProdFam.Name = "PANProdFam";
            PANProdFam.Size = new Size(460, 37);
            PANProdFam.TabIndex = 65;
            // 
            // CHKAllDates
            // 
            CHKAllDates.AutoSize = true;
            CHKAllDates.Checked = true;
            CHKAllDates.CheckState = CheckState.Checked;
            CHKAllDates.Location = new Point(408, 9);
            CHKAllDates.Margin = new Padding(4, 3, 4, 3);
            CHKAllDates.Name = "CHKAllDates";
            CHKAllDates.Size = new Size(40, 19);
            CHKAllDates.TabIndex = 8;
            CHKAllDates.Text = "All";
            CHKAllDates.UseVisualStyleBackColor = true;
            CHKAllDates.CheckedChanged += CHKAllDates_CheckedChanged;
            // 
            // DTETo
            // 
            DTETo.Format = DateTimePickerFormat.Short;
            DTETo.Location = new Point(284, 7);
            DTETo.Margin = new Padding(4, 3, 4, 3);
            DTETo.MinDate = new DateTime(2025, 1, 1, 0, 0, 0, 0);
            DTETo.Name = "DTETo";
            DTETo.Size = new Size(108, 23);
            DTETo.TabIndex = 7;
            DTETo.ValueChanged += DTETo_ValueChanged;
            // 
            // DTEFrom
            // 
            DTEFrom.Format = DateTimePickerFormat.Short;
            DTEFrom.Location = new Point(104, 6);
            DTEFrom.Margin = new Padding(4, 3, 4, 3);
            DTEFrom.MinDate = new DateTime(2025, 1, 1, 0, 0, 0, 0);
            DTEFrom.Name = "DTEFrom";
            DTEFrom.Size = new Size(108, 23);
            DTEFrom.TabIndex = 6;
            DTEFrom.ValueChanged += DTEFrom_ValueChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.Black;
            label4.Location = new Point(224, 10);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(49, 15);
            label4.TabIndex = 54;
            label4.Text = "Date To:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.Black;
            label2.Location = new Point(30, 9);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(65, 15);
            label2.TabIndex = 53;
            label2.Text = "Date From:";
            // 
            // PANUOM
            // 
            PANUOM.BorderStyle = BorderStyle.FixedSingle;
            PANUOM.Controls.Add(CHKALLOperations);
            PANUOM.Controls.Add(CMBLOCT_Operation);
            PANUOM.Controls.Add(label1);
            PANUOM.Location = new Point(10, 118);
            PANUOM.Margin = new Padding(4, 3, 4, 3);
            PANUOM.Name = "PANUOM";
            PANUOM.Size = new Size(460, 37);
            PANUOM.TabIndex = 64;
            // 
            // CHKALLOperations
            // 
            CHKALLOperations.AutoSize = true;
            CHKALLOperations.Checked = true;
            CHKALLOperations.CheckState = CheckState.Checked;
            CHKALLOperations.Location = new Point(376, 9);
            CHKALLOperations.Margin = new Padding(4, 3, 4, 3);
            CHKALLOperations.Name = "CHKALLOperations";
            CHKALLOperations.Size = new Size(40, 19);
            CHKALLOperations.TabIndex = 5;
            CHKALLOperations.Text = "All";
            CHKALLOperations.UseVisualStyleBackColor = true;
            CHKALLOperations.CheckedChanged += CHKALLOperations_CheckedChanged;
            // 
            // CMBLOCT_Operation
            // 
            CMBLOCT_Operation.FormattingEnabled = true;
            CMBLOCT_Operation.Location = new Point(128, 8);
            CMBLOCT_Operation.Margin = new Padding(4, 3, 4, 3);
            CMBLOCT_Operation.MaxLength = 20;
            CMBLOCT_Operation.Name = "CMBLOCT_Operation";
            CMBLOCT_Operation.Size = new Size(233, 23);
            CMBLOCT_Operation.TabIndex = 4;
            CMBLOCT_Operation.Tag = "1";
            CMBLOCT_Operation.SelectedValueChanged += CMBLOCT_Operation_SelectedValueChanged;
            CMBLOCT_Operation.Leave += CMBLOCT_Operation_Leave;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Black;
            label1.Location = new Point(30, 12);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 53;
            label1.Text = "Operation:";
            // 
            // PANNoFilter
            // 
            PANNoFilter.BorderStyle = BorderStyle.FixedSingle;
            PANNoFilter.Controls.Add(CHKALLItems);
            PANNoFilter.Controls.Add(CMBSTKI_ItemID);
            PANNoFilter.Controls.Add(LBLSTKI_ItemID);
            PANNoFilter.Location = new Point(10, 66);
            PANNoFilter.Margin = new Padding(4, 3, 4, 3);
            PANNoFilter.Name = "PANNoFilter";
            PANNoFilter.Size = new Size(460, 37);
            PANNoFilter.TabIndex = 63;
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
            CHKALLItems.TabIndex = 3;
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
            CMBSTKI_ItemID.TabIndex = 2;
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
            // BTNShow
            // 
            BTNShow.Location = new Point(1073, 17);
            BTNShow.Margin = new Padding(4, 3, 4, 3);
            BTNShow.Name = "BTNShow";
            BTNShow.Size = new Size(112, 27);
            BTNShow.TabIndex = 9;
            BTNShow.Text = "Show Report";
            BTNShow.UseVisualStyleBackColor = true;
            BTNShow.Click += BTNShow_Click;
            // 
            // BTNClose
            // 
            BTNClose.DialogResult = DialogResult.Cancel;
            BTNClose.Location = new Point(1073, 76);
            BTNClose.Margin = new Padding(4, 3, 4, 3);
            BTNClose.Name = "BTNClose";
            BTNClose.Size = new Size(112, 27);
            BTNClose.TabIndex = 10;
            BTNClose.Text = "Close";
            BTNClose.UseVisualStyleBackColor = true;
            BTNClose.Click += BTNClose_Click;
            // 
            // frmReportLocTRN
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1196, 765);
            Controls.Add(PANLocLot);
            Controls.Add(PANProdFam);
            Controls.Add(PANUOM);
            Controls.Add(PANNoFilter);
            Controls.Add(BTNShow);
            Controls.Add(BTNClose);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "frmReportLocTRN";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Report Location Transactions";
            Load += frmReportLocTRN_Load;
            Shown += frmReportLocTRN_Shown;
            Paint += frmReportLocTRN_Paint;
            PANLocLot.ResumeLayout(false);
            PANLocLot.PerformLayout();
            PANProdFam.ResumeLayout(false);
            PANProdFam.PerformLayout();
            PANUOM.ResumeLayout(false);
            PANUOM.PerformLayout();
            PANNoFilter.ResumeLayout(false);
            PANNoFilter.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PANLocLot;
        private System.Windows.Forms.Panel PANProdFam;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel PANUOM;
        private System.Windows.Forms.CheckBox CHKALLOperations;
        private System.Windows.Forms.ComboBox CMBLOCT_Operation;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel PANNoFilter;
        private System.Windows.Forms.CheckBox CHKALLItems;
        private System.Windows.Forms.ComboBox CMBSTKI_ItemID;
        private System.Windows.Forms.Label LBLSTKI_ItemID;
        private Microsoft.Reporting.WinForms.ReportViewer RPTItems;
        private System.Windows.Forms.Button BTNShow;
        private System.Windows.Forms.Button BTNClose;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox CHKAllLocations;
        private System.Windows.Forms.ComboBox CMBLOC_Location;
        private System.Windows.Forms.DateTimePicker DTEFrom;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox CHKAllDates;
        private System.Windows.Forms.DateTimePicker DTETo;
    }
}