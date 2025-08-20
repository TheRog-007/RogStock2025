namespace RogStock2025.Screens
{
    partial class frmLocMaintenance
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
            TXTHidden = new TextBox();
            BTNDelete = new Button();
            BTNUndo = new Button();
            CHK_LOC_NonNet = new CheckBox();
            NUDLOC_Qty = new NumericUpDown();
            LBLLOC_Qty = new Label();
            BTNNew = new Button();
            CMBLOC_ItemID = new ComboBox();
            LBLLOC_ItemID = new Label();
            BTNClose = new Button();
            BTNSave = new Button();
            TXTLOC_Desc = new TextBox();
            LBLLOC_Desc = new Label();
            LBLLOC_Location = new Label();
            CMBLOC_Location = new ComboBox();
            LBLSTKD_Desc = new Label();
            BTNFind = new Button();
            ((System.ComponentModel.ISupportInitialize)NUDLOC_Qty).BeginInit();
            SuspendLayout();
            // 
            // TXTHidden
            // 
            TXTHidden.BackColor = SystemColors.Control;
            TXTHidden.BorderStyle = BorderStyle.None;
            TXTHidden.ForeColor = SystemColors.Control;
            TXTHidden.Location = new Point(592, 228);
            TXTHidden.Margin = new Padding(4, 3, 4, 3);
            TXTHidden.Name = "TXTHidden";
            TXTHidden.Size = new Size(12, 16);
            TXTHidden.TabIndex = 27;
            TXTHidden.TabStop = false;
            // 
            // BTNDelete
            // 
            BTNDelete.Location = new Point(296, 269);
            BTNDelete.Margin = new Padding(4, 3, 4, 3);
            BTNDelete.Name = "BTNDelete";
            BTNDelete.Size = new Size(88, 27);
            BTNDelete.TabIndex = 8;
            BTNDelete.Text = "Delete";
            BTNDelete.UseVisualStyleBackColor = true;
            BTNDelete.Click += BTNDelete_Click;
            // 
            // BTNUndo
            // 
            BTNUndo.Location = new Point(175, 269);
            BTNUndo.Margin = new Padding(4, 3, 4, 3);
            BTNUndo.Name = "BTNUndo";
            BTNUndo.Size = new Size(88, 27);
            BTNUndo.TabIndex = 7;
            BTNUndo.Text = "Undo";
            BTNUndo.UseVisualStyleBackColor = true;
            BTNUndo.Click += BTNUndo_Click;
            // 
            // CHK_LOC_NonNet
            // 
            CHK_LOC_NonNet.AutoSize = true;
            CHK_LOC_NonNet.Checked = true;
            CHK_LOC_NonNet.CheckState = CheckState.Checked;
            CHK_LOC_NonNet.Location = new Point(178, 224);
            CHK_LOC_NonNet.Margin = new Padding(4, 3, 4, 3);
            CHK_LOC_NonNet.Name = "CHK_LOC_NonNet";
            CHK_LOC_NonNet.Size = new Size(76, 19);
            CHK_LOC_NonNet.TabIndex = 5;
            CHK_LOC_NonNet.Text = "Non Net?";
            CHK_LOC_NonNet.UseVisualStyleBackColor = true;
            // 
            // NUDLOC_Qty
            // 
            NUDLOC_Qty.Location = new Point(85, 223);
            NUDLOC_Qty.Margin = new Padding(4, 3, 4, 3);
            NUDLOC_Qty.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            NUDLOC_Qty.Name = "NUDLOC_Qty";
            NUDLOC_Qty.Size = new Size(65, 23);
            NUDLOC_Qty.TabIndex = 4;
            NUDLOC_Qty.Tag = "1";
            // 
            // LBLLOC_Qty
            // 
            LBLLOC_Qty.AutoSize = true;
            LBLLOC_Qty.ForeColor = Color.Red;
            LBLLOC_Qty.Location = new Point(13, 223);
            LBLLOC_Qty.Margin = new Padding(4, 0, 4, 0);
            LBLLOC_Qty.Name = "LBLLOC_Qty";
            LBLLOC_Qty.Size = new Size(56, 15);
            LBLLOC_Qty.TabIndex = 25;
            LBLLOC_Qty.Text = "Quantity:";
            // 
            // BTNNew
            // 
            BTNNew.Location = new Point(834, 16);
            BTNNew.Margin = new Padding(4, 3, 4, 3);
            BTNNew.Name = "BTNNew";
            BTNNew.Size = new Size(46, 23);
            BTNNew.TabIndex = 2;
            BTNNew.Text = "New";
            BTNNew.UseVisualStyleBackColor = true;
            BTNNew.Click += BTNNew_Click;
            // 
            // CMBLOC_ItemID
            // 
            CMBLOC_ItemID.FormattingEnabled = true;
            CMBLOC_ItemID.Location = new Point(69, 14);
            CMBLOC_ItemID.Margin = new Padding(4, 3, 4, 3);
            CMBLOC_ItemID.MaxLength = 50;
            CMBLOC_ItemID.Name = "CMBLOC_ItemID";
            CMBLOC_ItemID.Size = new Size(354, 23);
            CMBLOC_ItemID.TabIndex = 0;
            CMBLOC_ItemID.Tag = "1";
            CMBLOC_ItemID.SelectedValueChanged += CMBLOC_ItemID_SelectedValueChanged;
            CMBLOC_ItemID.Leave += CMBLOC_ItemID_Leave;
            // 
            // LBLLOC_ItemID
            // 
            LBLLOC_ItemID.AutoSize = true;
            LBLLOC_ItemID.ForeColor = Color.Red;
            LBLLOC_ItemID.Location = new Point(10, 17);
            LBLLOC_ItemID.Margin = new Padding(4, 0, 4, 0);
            LBLLOC_ItemID.Name = "LBLLOC_ItemID";
            LBLLOC_ItemID.Size = new Size(48, 15);
            LBLLOC_ItemID.TabIndex = 15;
            LBLLOC_ItemID.Text = "Item ID:";
            // 
            // BTNClose
            // 
            BTNClose.DialogResult = DialogResult.Cancel;
            BTNClose.Location = new Point(786, 268);
            BTNClose.Margin = new Padding(4, 3, 4, 3);
            BTNClose.Name = "BTNClose";
            BTNClose.Size = new Size(88, 27);
            BTNClose.TabIndex = 9;
            BTNClose.Text = "Close";
            BTNClose.UseVisualStyleBackColor = true;
            BTNClose.Click += BTNClose_Click;
            // 
            // BTNSave
            // 
            BTNSave.Location = new Point(13, 269);
            BTNSave.Margin = new Padding(4, 3, 4, 3);
            BTNSave.Name = "BTNSave";
            BTNSave.Size = new Size(88, 27);
            BTNSave.TabIndex = 6;
            BTNSave.Text = "Save";
            BTNSave.UseVisualStyleBackColor = true;
            BTNSave.Click += BTNSave_Click;
            // 
            // TXTLOC_Desc
            // 
            TXTLOC_Desc.Location = new Point(14, 92);
            TXTLOC_Desc.Margin = new Padding(4, 3, 4, 3);
            TXTLOC_Desc.MaxLength = 523;
            TXTLOC_Desc.Multiline = true;
            TXTLOC_Desc.Name = "TXTLOC_Desc";
            TXTLOC_Desc.Size = new Size(866, 96);
            TXTLOC_Desc.TabIndex = 3;
            TXTLOC_Desc.Tag = "0";
            // 
            // LBLLOC_Desc
            // 
            LBLLOC_Desc.AutoSize = true;
            LBLLOC_Desc.ForeColor = Color.Black;
            LBLLOC_Desc.Location = new Point(10, 73);
            LBLLOC_Desc.Margin = new Padding(4, 0, 4, 0);
            LBLLOC_Desc.Name = "LBLLOC_Desc";
            LBLLOC_Desc.Size = new Size(67, 15);
            LBLLOC_Desc.TabIndex = 28;
            LBLLOC_Desc.Text = "Description";
            // 
            // LBLLOC_Location
            // 
            LBLLOC_Location.AutoSize = true;
            LBLLOC_Location.ForeColor = Color.Red;
            LBLLOC_Location.Location = new Point(493, 20);
            LBLLOC_Location.Margin = new Padding(4, 0, 4, 0);
            LBLLOC_Location.Name = "LBLLOC_Location";
            LBLLOC_Location.Size = new Size(91, 15);
            LBLLOC_Location.TabIndex = 30;
            LBLLOC_Location.Text = "Location Name:";
            // 
            // CMBLOC_Location
            // 
            CMBLOC_Location.FormattingEnabled = true;
            CMBLOC_Location.Location = new Point(592, 15);
            CMBLOC_Location.Margin = new Padding(4, 3, 4, 3);
            CMBLOC_Location.MaxLength = 30;
            CMBLOC_Location.Name = "CMBLOC_Location";
            CMBLOC_Location.Size = new Size(233, 23);
            CMBLOC_Location.TabIndex = 1;
            CMBLOC_Location.Tag = "1";
            CMBLOC_Location.SelectedValueChanged += CMBLOC_Location_SelectedValueChanged;
            CMBLOC_Location.Leave += CMBLOC_Location_Leave;
            // 
            // LBLSTKD_Desc
            // 
            LBLSTKD_Desc.AutoSize = true;
            LBLSTKD_Desc.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LBLSTKD_Desc.Location = new Point(13, 46);
            LBLSTKD_Desc.Margin = new Padding(4, 0, 4, 0);
            LBLSTKD_Desc.Name = "LBLSTKD_Desc";
            LBLSTKD_Desc.Size = new Size(0, 17);
            LBLSTKD_Desc.TabIndex = 31;
            // 
            // BTNFind
            // 
            BTNFind.Location = new Point(435, 14);
            BTNFind.Margin = new Padding(4, 3, 4, 3);
            BTNFind.Name = "BTNFind";
            BTNFind.Size = new Size(46, 23);
            BTNFind.TabIndex = 73;
            BTNFind.Text = "Find";
            BTNFind.UseVisualStyleBackColor = true;
            BTNFind.Click += BTNFind_Click;
            // 
            // frmLocMaintenance
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(892, 311);
            Controls.Add(BTNFind);
            Controls.Add(LBLSTKD_Desc);
            Controls.Add(CMBLOC_Location);
            Controls.Add(LBLLOC_Location);
            Controls.Add(TXTLOC_Desc);
            Controls.Add(LBLLOC_Desc);
            Controls.Add(TXTHidden);
            Controls.Add(BTNDelete);
            Controls.Add(BTNUndo);
            Controls.Add(CHK_LOC_NonNet);
            Controls.Add(NUDLOC_Qty);
            Controls.Add(LBLLOC_Qty);
            Controls.Add(BTNNew);
            Controls.Add(CMBLOC_ItemID);
            Controls.Add(LBLLOC_ItemID);
            Controls.Add(BTNClose);
            Controls.Add(BTNSave);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "frmLocMaintenance";
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Stock Location Maintenance";
            TopMost = true;
            Load += Form_LocMaintenance_Load;
            Shown += frmLocMaintenance_Shown;
            Paint += Form_LocMaintenance_Paint;
            ((System.ComponentModel.ISupportInitialize)NUDLOC_Qty).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TXTHidden;
        private System.Windows.Forms.Button BTNDelete;
        private System.Windows.Forms.Button BTNUndo;
        private System.Windows.Forms.CheckBox CHK_LOC_NonNet;
        private System.Windows.Forms.NumericUpDown NUDLOC_Qty;
        private System.Windows.Forms.Label LBLLOC_Qty;
        private System.Windows.Forms.Button BTNNew;
        private System.Windows.Forms.ComboBox CMBLOC_ItemID;
        private System.Windows.Forms.Label LBLLOC_ItemID;
        private System.Windows.Forms.Button BTNClose;
        private System.Windows.Forms.Button BTNSave;
        private System.Windows.Forms.TextBox TXTLOC_Desc;
        private System.Windows.Forms.Label LBLLOC_Desc;
        private System.Windows.Forms.Label LBLLOC_Location;
        private System.Windows.Forms.ComboBox CMBLOC_Location;
        private System.Windows.Forms.Label LBLSTKD_Desc;
        private Button BTNFind;
    }
}