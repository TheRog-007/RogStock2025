namespace RogStock2025.Screens
{
    partial class frmReportLotTRN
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
            CMBLOT_Nbr = new ComboBox();
            label3 = new Label();
            CHKALLLots = new CheckBox();
            PANProdFam = new Panel();
            CHKAllDates = new CheckBox();
            DTETo = new DateTimePicker();
            DTEFrom = new DateTimePicker();
            label4 = new Label();
            label2 = new Label();
            PANUOM = new Panel();
            CHKALLOperations = new CheckBox();
            CMBLOTT_Operation = new ComboBox();
            label1 = new Label();
            PANNoFilter = new Panel();
            CHKALLItems = new CheckBox();
            CMBSTKI_ItemID = new ComboBox();
            LBLSTKI_ItemID = new Label();
            BTNShow = new Button();
            BTNClose = new Button();
            panel1 = new Panel();
            label5 = new Label();
            CHKAllLocations = new CheckBox();
            CMBLOC_Location = new ComboBox();
            PANLocLot.SuspendLayout();
            PANProdFam.SuspendLayout();
            PANUOM.SuspendLayout();
            PANNoFilter.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // PANLocLot
            // 
            PANLocLot.BorderStyle = BorderStyle.FixedSingle;
            PANLocLot.Controls.Add(CMBLOT_Nbr);
            PANLocLot.Controls.Add(label3);
            PANLocLot.Controls.Add(CHKALLLots);
            PANLocLot.Location = new Point(14, 14);
            PANLocLot.Margin = new Padding(4, 3, 4, 3);
            PANLocLot.Name = "PANLocLot";
            PANLocLot.Size = new Size(460, 37);
            PANLocLot.TabIndex = 73;
            // 
            // CMBLOT_Nbr
            // 
            CMBLOT_Nbr.FormattingEnabled = true;
            CMBLOT_Nbr.Location = new Point(128, 7);
            CMBLOT_Nbr.Margin = new Padding(4, 3, 4, 3);
            CMBLOT_Nbr.Name = "CMBLOT_Nbr";
            CMBLOT_Nbr.Size = new Size(233, 23);
            CMBLOT_Nbr.TabIndex = 0;
            CMBLOT_Nbr.Tag = "1";
            CMBLOT_Nbr.SelectedValueChanged += CMBLOT_Nbr_SelectedValueChanged;
            CMBLOT_Nbr.Leave += CMBLOT_Nbr_Leave;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.Black;
            label3.Location = new Point(29, 14);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(27, 15);
            label3.TabIndex = 64;
            label3.Text = "Lot:";
            // 
            // CHKALLLots
            // 
            CHKALLLots.AutoSize = true;
            CHKALLLots.Checked = true;
            CHKALLLots.CheckState = CheckState.Checked;
            CHKALLLots.Location = new Point(374, 13);
            CHKALLLots.Margin = new Padding(4, 3, 4, 3);
            CHKALLLots.Name = "CHKALLLots";
            CHKALLLots.Size = new Size(40, 19);
            CHKALLLots.TabIndex = 1;
            CHKALLLots.Text = "All";
            CHKALLLots.UseVisualStyleBackColor = true;
            CHKALLLots.CheckedChanged += CHKALLLots_CheckedChanged;
            // 
            // PANProdFam
            // 
            PANProdFam.BorderStyle = BorderStyle.FixedSingle;
            PANProdFam.Controls.Add(CHKAllDates);
            PANProdFam.Controls.Add(DTETo);
            PANProdFam.Controls.Add(DTEFrom);
            PANProdFam.Controls.Add(label4);
            PANProdFam.Controls.Add(label2);
            PANProdFam.Location = new Point(14, 117);
            PANProdFam.Margin = new Padding(4, 3, 4, 3);
            PANProdFam.Name = "PANProdFam";
            PANProdFam.Size = new Size(460, 37);
            PANProdFam.TabIndex = 72;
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
            CHKAllDates.TabIndex = 10;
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
            DTETo.TabIndex = 9;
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
            DTEFrom.TabIndex = 8;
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
            PANUOM.Controls.Add(CMBLOTT_Operation);
            PANUOM.Controls.Add(label1);
            PANUOM.Location = new Point(498, 69);
            PANUOM.Margin = new Padding(4, 3, 4, 3);
            PANUOM.Name = "PANUOM";
            PANUOM.Size = new Size(460, 37);
            PANUOM.TabIndex = 71;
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
            CHKALLOperations.TabIndex = 7;
            CHKALLOperations.Text = "All";
            CHKALLOperations.UseVisualStyleBackColor = true;
            CHKALLOperations.CheckedChanged += CHKALLOperations_CheckedChanged;
            // 
            // CMBLOTT_Operation
            // 
            CMBLOTT_Operation.FormattingEnabled = true;
            CMBLOTT_Operation.Location = new Point(128, 8);
            CMBLOTT_Operation.Margin = new Padding(4, 3, 4, 3);
            CMBLOTT_Operation.MaxLength = 20;
            CMBLOTT_Operation.Name = "CMBLOTT_Operation";
            CMBLOTT_Operation.Size = new Size(233, 23);
            CMBLOTT_Operation.TabIndex = 6;
            CMBLOTT_Operation.Tag = "1";
            CMBLOTT_Operation.SelectedValueChanged += CMBLOTT_Operation_SelectedValueChanged;
            CMBLOTT_Operation.Leave += CMBLOTT_Operation_Leave;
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
            PANNoFilter.Location = new Point(14, 62);
            PANNoFilter.Margin = new Padding(4, 3, 4, 3);
            PANNoFilter.Name = "PANNoFilter";
            PANNoFilter.Size = new Size(460, 37);
            PANNoFilter.TabIndex = 70;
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
            BTNShow.Location = new Point(1078, 14);
            BTNShow.Margin = new Padding(4, 3, 4, 3);
            BTNShow.Name = "BTNShow";
            BTNShow.Size = new Size(112, 27);
            BTNShow.TabIndex = 11;
            BTNShow.Text = "Show Report";
            BTNShow.UseVisualStyleBackColor = true;
            BTNShow.Click += BTNShow_Click;
            // 
            // BTNClose
            // 
            BTNClose.DialogResult = DialogResult.Cancel;
            BTNClose.Location = new Point(1078, 73);
            BTNClose.Margin = new Padding(4, 3, 4, 3);
            BTNClose.Name = "BTNClose";
            BTNClose.Size = new Size(112, 27);
            BTNClose.TabIndex = 12;
            BTNClose.Text = "Close";
            BTNClose.UseVisualStyleBackColor = true;
            BTNClose.Click += BTNClose_Click;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label5);
            panel1.Controls.Add(CHKAllLocations);
            panel1.Controls.Add(CMBLOC_Location);
            panel1.Location = new Point(498, 14);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(460, 37);
            panel1.TabIndex = 74;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.Black;
            label5.Location = new Point(29, 14);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(56, 15);
            label5.TabIndex = 64;
            label5.Text = "Location:";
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
            CHKAllLocations.TabIndex = 5;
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
            CMBLOC_Location.TabIndex = 4;
            CMBLOC_Location.Tag = "1";
            CMBLOC_Location.SelectedValueChanged += CMBLOC_Location_SelectedValueChanged;
            CMBLOC_Location.Leave += CMBLOC_Location_Leave;
            // 
            // frmReportLotTRN
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1199, 737);
            Controls.Add(panel1);
            Controls.Add(PANLocLot);
            Controls.Add(PANProdFam);
            Controls.Add(PANUOM);
            Controls.Add(PANNoFilter);
            Controls.Add(BTNShow);
            Controls.Add(BTNClose);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "frmReportLotTRN";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Report Lot Transactions";
            Load += frmReportLotTRN_Load;
            Shown += frmReportLotTRN_Shown;
            Paint += frmReportLotTRN_Paint;
            PANLocLot.ResumeLayout(false);
            PANLocLot.PerformLayout();
            PANProdFam.ResumeLayout(false);
            PANProdFam.PerformLayout();
            PANUOM.ResumeLayout(false);
            PANUOM.PerformLayout();
            PANNoFilter.ResumeLayout(false);
            PANNoFilter.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PANLocLot;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox CHKALLLots;
        private System.Windows.Forms.Panel PANProdFam;
        private System.Windows.Forms.CheckBox CHKAllDates;
        private System.Windows.Forms.DateTimePicker DTETo;
        private System.Windows.Forms.DateTimePicker DTEFrom;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel PANUOM;
        private System.Windows.Forms.CheckBox CHKALLOperations;
        private System.Windows.Forms.ComboBox CMBLOTT_Operation;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel PANNoFilter;
        private System.Windows.Forms.CheckBox CHKALLItems;
        private System.Windows.Forms.ComboBox CMBSTKI_ItemID;
        private System.Windows.Forms.Label LBLSTKI_ItemID;
        private Microsoft.Reporting.WinForms.ReportViewer RPTItems;
        private System.Windows.Forms.Button BTNShow;
        private System.Windows.Forms.Button BTNClose;
        private System.Windows.Forms.ComboBox CMBLOT_Nbr;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox CHKAllLocations;
        private System.Windows.Forms.ComboBox CMBLOC_Location;
    }
}