namespace RogStock2025.Screens
{
    partial class frmUseStock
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
            DGVLots = new DataGridView();
            label1 = new Label();
            TXTHidden = new TextBox();
            BTNUndo = new Button();
            CMBSTKI_ItemID = new ComboBox();
            LBLSTKI_ItemID = new Label();
            BTNClose = new Button();
            BTNSave = new Button();
            CMBLOC_Location = new ComboBox();
            LBLLOC_Location = new Label();
            NUDLOC_Qty = new NumericUpDown();
            LBLLOC_Qty = new Label();
            LBLSTKD_Desc = new Label();
            BTNFind = new Button();
            ((System.ComponentModel.ISupportInitialize)DGVLots).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NUDLOC_Qty).BeginInit();
            SuspendLayout();
            // 
            // DGVLots
            // 
            DGVLots.AllowUserToAddRows = false;
            DGVLots.AllowUserToDeleteRows = false;
            DGVLots.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGVLots.EnableHeadersVisualStyles = false;
            DGVLots.Location = new Point(14, 166);
            DGVLots.Margin = new Padding(4, 3, 4, 3);
            DGVLots.MultiSelect = false;
            DGVLots.Name = "DGVLots";
            DGVLots.Size = new Size(842, 173);
            DGVLots.TabIndex = 3;
            DGVLots.CellFormatting += DGVLots_CellFormatting;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Black;
            label1.Location = new Point(9, 136);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(32, 15);
            label1.TabIndex = 64;
            label1.Text = "Lots:";
            // 
            // TXTHidden
            // 
            TXTHidden.BackColor = SystemColors.Control;
            TXTHidden.BorderStyle = BorderStyle.None;
            TXTHidden.ForeColor = SystemColors.Control;
            TXTHidden.Location = new Point(441, 320);
            TXTHidden.Margin = new Padding(4, 3, 4, 3);
            TXTHidden.Name = "TXTHidden";
            TXTHidden.Size = new Size(12, 16);
            TXTHidden.TabIndex = 62;
            TXTHidden.TabStop = false;
            // 
            // BTNUndo
            // 
            BTNUndo.Location = new Point(180, 374);
            BTNUndo.Margin = new Padding(4, 3, 4, 3);
            BTNUndo.Name = "BTNUndo";
            BTNUndo.Size = new Size(88, 27);
            BTNUndo.TabIndex = 5;
            BTNUndo.Text = "Undo";
            BTNUndo.UseVisualStyleBackColor = true;
            BTNUndo.Click += BTNUndo_Click;
            // 
            // CMBSTKI_ItemID
            // 
            CMBSTKI_ItemID.FormattingEnabled = true;
            CMBSTKI_ItemID.Location = new Point(112, 15);
            CMBSTKI_ItemID.Margin = new Padding(4, 3, 4, 3);
            CMBSTKI_ItemID.MaxLength = 50;
            CMBSTKI_ItemID.Name = "CMBSTKI_ItemID";
            CMBSTKI_ItemID.Size = new Size(354, 23);
            CMBSTKI_ItemID.TabIndex = 0;
            CMBSTKI_ItemID.Tag = "1";
            CMBSTKI_ItemID.SelectedValueChanged += CMBSTKI_ItemID_SelectedValueChanged;
            CMBSTKI_ItemID.Leave += CMBSTKI_ItemID_Leave;
            // 
            // LBLSTKI_ItemID
            // 
            LBLSTKI_ItemID.AutoSize = true;
            LBLSTKI_ItemID.ForeColor = Color.Red;
            LBLSTKI_ItemID.Location = new Point(10, 18);
            LBLSTKI_ItemID.Margin = new Padding(4, 0, 4, 0);
            LBLSTKI_ItemID.Name = "LBLSTKI_ItemID";
            LBLSTKI_ItemID.Size = new Size(45, 15);
            LBLSTKI_ItemID.TabIndex = 57;
            LBLSTKI_ItemID.Text = "Item ID";
            // 
            // BTNClose
            // 
            BTNClose.Location = new Point(755, 373);
            BTNClose.Margin = new Padding(4, 3, 4, 3);
            BTNClose.Name = "BTNClose";
            BTNClose.Size = new Size(88, 27);
            BTNClose.TabIndex = 6;
            BTNClose.Text = "Close";
            BTNClose.UseVisualStyleBackColor = true;
            BTNClose.Click += BTNClose_Click;
            // 
            // BTNSave
            // 
            BTNSave.Location = new Point(18, 374);
            BTNSave.Margin = new Padding(4, 3, 4, 3);
            BTNSave.Name = "BTNSave";
            BTNSave.Size = new Size(88, 27);
            BTNSave.TabIndex = 4;
            BTNSave.Text = "Save";
            BTNSave.UseVisualStyleBackColor = true;
            BTNSave.Click += BTNSave_Click;
            // 
            // CMBLOC_Location
            // 
            CMBLOC_Location.FormattingEnabled = true;
            CMBLOC_Location.Location = new Point(112, 91);
            CMBLOC_Location.Margin = new Padding(4, 3, 4, 3);
            CMBLOC_Location.MaxLength = 30;
            CMBLOC_Location.Name = "CMBLOC_Location";
            CMBLOC_Location.Size = new Size(233, 23);
            CMBLOC_Location.TabIndex = 1;
            CMBLOC_Location.Tag = "1";
            CMBLOC_Location.SelectedValueChanged += CMBLOC_Location_SelectedValueChanged;
            CMBLOC_Location.Leave += CMBLOC_Location_Leave;
            // 
            // LBLLOC_Location
            // 
            LBLLOC_Location.AutoSize = true;
            LBLLOC_Location.ForeColor = Color.Red;
            LBLLOC_Location.Location = new Point(10, 95);
            LBLLOC_Location.Margin = new Padding(4, 0, 4, 0);
            LBLLOC_Location.Name = "LBLLOC_Location";
            LBLLOC_Location.Size = new Size(91, 15);
            LBLLOC_Location.TabIndex = 67;
            LBLLOC_Location.Text = "Location Name:";
            // 
            // NUDLOC_Qty
            // 
            NUDLOC_Qty.Location = new Point(493, 92);
            NUDLOC_Qty.Margin = new Padding(4, 3, 4, 3);
            NUDLOC_Qty.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            NUDLOC_Qty.Name = "NUDLOC_Qty";
            NUDLOC_Qty.Size = new Size(65, 23);
            NUDLOC_Qty.TabIndex = 2;
            NUDLOC_Qty.Tag = "1";
            // 
            // LBLLOC_Qty
            // 
            LBLLOC_Qty.AutoSize = true;
            LBLLOC_Qty.ForeColor = Color.Red;
            LBLLOC_Qty.Location = new Point(370, 94);
            LBLLOC_Qty.Margin = new Padding(4, 0, 4, 0);
            LBLLOC_Qty.Name = "LBLLOC_Qty";
            LBLLOC_Qty.Size = new Size(105, 15);
            LBLLOC_Qty.TabIndex = 69;
            LBLLOC_Qty.Text = "Location Quantity:";
            // 
            // LBLSTKD_Desc
            // 
            LBLSTKD_Desc.AutoSize = true;
            LBLSTKD_Desc.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LBLSTKD_Desc.Location = new Point(13, 47);
            LBLSTKD_Desc.Margin = new Padding(4, 0, 4, 0);
            LBLSTKD_Desc.Name = "LBLSTKD_Desc";
            LBLSTKD_Desc.Size = new Size(0, 17);
            LBLSTKD_Desc.TabIndex = 70;
            // 
            // BTNFind
            // 
            BTNFind.Location = new Point(489, 15);
            BTNFind.Margin = new Padding(4, 3, 4, 3);
            BTNFind.Name = "BTNFind";
            BTNFind.Size = new Size(46, 23);
            BTNFind.TabIndex = 71;
            BTNFind.Text = "Find";
            BTNFind.UseVisualStyleBackColor = true;
            BTNFind.Click += BTNFind_Click;
            // 
            // frmUseStock
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(873, 405);
            Controls.Add(BTNFind);
            Controls.Add(LBLSTKD_Desc);
            Controls.Add(NUDLOC_Qty);
            Controls.Add(LBLLOC_Qty);
            Controls.Add(CMBLOC_Location);
            Controls.Add(LBLLOC_Location);
            Controls.Add(DGVLots);
            Controls.Add(label1);
            Controls.Add(TXTHidden);
            Controls.Add(BTNUndo);
            Controls.Add(CMBSTKI_ItemID);
            Controls.Add(LBLSTKI_ItemID);
            Controls.Add(BTNClose);
            Controls.Add(BTNSave);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "frmUseStock";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Use Stock";
            Load += frmUseStock_Load;
            Shown += frmUseStock_Shown;
            Paint += frmUseStock_Paint;
            ((System.ComponentModel.ISupportInitialize)DGVLots).EndInit();
            ((System.ComponentModel.ISupportInitialize)NUDLOC_Qty).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView DGVLots;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TXTHidden;
        private System.Windows.Forms.Button BTNUndo;
        private System.Windows.Forms.ComboBox CMBSTKI_ItemID;
        private System.Windows.Forms.Label LBLSTKI_ItemID;
        private System.Windows.Forms.Button BTNClose;
        private System.Windows.Forms.Button BTNSave;
        private System.Windows.Forms.ComboBox CMBLOC_Location;
        private System.Windows.Forms.Label LBLLOC_Location;
        private System.Windows.Forms.NumericUpDown NUDLOC_Qty;
        private System.Windows.Forms.Label LBLLOC_Qty;
        private System.Windows.Forms.Label LBLSTKD_Desc;
        private Button BTNFind;
    }
}