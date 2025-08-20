namespace RogStock2025.Screens
{
    partial class frmAdjustQuantity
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
            BTNUndo = new Button();
            CMBSTKI_ItemID = new ComboBox();
            LBLSTKI_ItemID = new Label();
            BTNClose = new Button();
            BTNSave = new Button();
            LBLLOC_Name = new Label();
            TXTHidden = new TextBox();
            DGVLocations = new DataGridView();
            DGVLots = new DataGridView();
            label1 = new Label();
            LBLSTKD_Desc = new Label();
            BTNFind = new Button();
            ((System.ComponentModel.ISupportInitialize)DGVLocations).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DGVLots).BeginInit();
            SuspendLayout();
            // 
            // BTNUndo
            // 
            BTNUndo.Location = new Point(215, 549);
            BTNUndo.Margin = new Padding(4, 3, 4, 3);
            BTNUndo.Name = "BTNUndo";
            BTNUndo.Size = new Size(88, 27);
            BTNUndo.TabIndex = 4;
            BTNUndo.Text = "Undo";
            BTNUndo.UseVisualStyleBackColor = true;
            BTNUndo.Click += BTNUndo_Click;
            // 
            // CMBSTKI_ItemID
            // 
            CMBSTKI_ItemID.FormattingEnabled = true;
            CMBSTKI_ItemID.Location = new Point(93, 14);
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
            LBLSTKI_ItemID.Location = new Point(10, 17);
            LBLSTKI_ItemID.Margin = new Padding(4, 0, 4, 0);
            LBLSTKI_ItemID.Name = "LBLSTKI_ItemID";
            LBLSTKI_ItemID.Size = new Size(45, 15);
            LBLSTKI_ItemID.TabIndex = 15;
            LBLSTKI_ItemID.Text = "Item ID";
            // 
            // BTNClose
            // 
            BTNClose.Location = new Point(757, 548);
            BTNClose.Margin = new Padding(4, 3, 4, 3);
            BTNClose.Name = "BTNClose";
            BTNClose.Size = new Size(88, 27);
            BTNClose.TabIndex = 5;
            BTNClose.Text = "Close";
            BTNClose.UseVisualStyleBackColor = true;
            BTNClose.Click += BTNClose_Click;
            // 
            // BTNSave
            // 
            BTNSave.Location = new Point(15, 549);
            BTNSave.Margin = new Padding(4, 3, 4, 3);
            BTNSave.Name = "BTNSave";
            BTNSave.Size = new Size(88, 27);
            BTNSave.TabIndex = 3;
            BTNSave.Text = "Save";
            BTNSave.UseVisualStyleBackColor = true;
            BTNSave.Click += BTNSave_Click;
            // 
            // LBLLOC_Name
            // 
            LBLLOC_Name.AutoSize = true;
            LBLLOC_Name.ForeColor = Color.Red;
            LBLLOC_Name.Location = new Point(9, 84);
            LBLLOC_Name.Margin = new Padding(4, 0, 4, 0);
            LBLLOC_Name.Name = "LBLLOC_Name";
            LBLLOC_Name.Size = new Size(61, 15);
            LBLLOC_Name.TabIndex = 51;
            LBLLOC_Name.Text = "Locations:";
            // 
            // TXTHidden
            // 
            TXTHidden.BackColor = SystemColors.Control;
            TXTHidden.BorderStyle = BorderStyle.None;
            TXTHidden.ForeColor = SystemColors.Control;
            TXTHidden.Location = new Point(0, 0);
            TXTHidden.Margin = new Padding(4, 3, 4, 3);
            TXTHidden.Name = "TXTHidden";
            TXTHidden.Size = new Size(0, 16);
            TXTHidden.TabIndex = 52;
            TXTHidden.TabStop = false;
            // 
            // DGVLocations
            // 
            DGVLocations.AllowUserToAddRows = false;
            DGVLocations.AllowUserToDeleteRows = false;
            DGVLocations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGVLocations.EnableHeadersVisualStyles = false;
            DGVLocations.Location = new Point(14, 114);
            DGVLocations.Margin = new Padding(4, 3, 4, 3);
            DGVLocations.MultiSelect = false;
            DGVLocations.Name = "DGVLocations";
            DGVLocations.Size = new Size(842, 173);
            DGVLocations.TabIndex = 1;
            DGVLocations.CellFormatting += DGVLocations_CellFormatting;
            DGVLocations.Click += DGVLocations_Click;
            // 
            // DGVLots
            // 
            DGVLots.AllowUserToAddRows = false;
            DGVLots.AllowUserToDeleteRows = false;
            DGVLots.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGVLots.EnableHeadersVisualStyles = false;
            DGVLots.Location = new Point(13, 347);
            DGVLots.Margin = new Padding(4, 3, 4, 3);
            DGVLots.MultiSelect = false;
            DGVLots.Name = "DGVLots";
            DGVLots.Size = new Size(842, 173);
            DGVLots.TabIndex = 2;
            DGVLots.CellFormatting += DGVLots_CellFormatting;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Red;
            label1.Location = new Point(8, 317);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(32, 15);
            label1.TabIndex = 54;
            label1.Text = "Lots:";
            // 
            // LBLSTKD_Desc
            // 
            LBLSTKD_Desc.AutoSize = true;
            LBLSTKD_Desc.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LBLSTKD_Desc.Location = new Point(13, 47);
            LBLSTKD_Desc.Margin = new Padding(4, 0, 4, 0);
            LBLSTKD_Desc.Name = "LBLSTKD_Desc";
            LBLSTKD_Desc.Size = new Size(0, 17);
            LBLSTKD_Desc.TabIndex = 56;
            // 
            // BTNFind
            // 
            BTNFind.Location = new Point(461, 13);
            BTNFind.Margin = new Padding(4, 3, 4, 3);
            BTNFind.Name = "BTNFind";
            BTNFind.Size = new Size(46, 23);
            BTNFind.TabIndex = 74;
            BTNFind.Text = "Find";
            BTNFind.UseVisualStyleBackColor = true;
            BTNFind.Click += BTNFind_Click;
            // 
            // frmAdjustQuantity
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(866, 584);
            Controls.Add(BTNFind);
            Controls.Add(LBLSTKD_Desc);
            Controls.Add(DGVLots);
            Controls.Add(label1);
            Controls.Add(DGVLocations);
            Controls.Add(TXTHidden);
            Controls.Add(LBLLOC_Name);
            Controls.Add(BTNUndo);
            Controls.Add(CMBSTKI_ItemID);
            Controls.Add(LBLSTKI_ItemID);
            Controls.Add(BTNClose);
            Controls.Add(BTNSave);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "frmAdjustQuantity";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Adjust Quantity";
            Load += frmAdjustQuantity_Load;
            Shown += frmAdjustQuantity_Shown;
            Paint += frmAdjustQuantity_Paint;
            ((System.ComponentModel.ISupportInitialize)DGVLocations).EndInit();
            ((System.ComponentModel.ISupportInitialize)DGVLots).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button BTNUndo;
        private System.Windows.Forms.ComboBox CMBSTKI_ItemID;
        private System.Windows.Forms.Label LBLSTKI_ItemID;
        private System.Windows.Forms.Button BTNClose;
        private System.Windows.Forms.Button BTNSave;
        private System.Windows.Forms.Label LBLLOC_Name;
        private System.Windows.Forms.TextBox TXTHidden;
        private System.Windows.Forms.DataGridView DGVLocations;
        private System.Windows.Forms.DataGridView DGVLots;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label LBLSTKD_Desc;
        private Button BTNFind;
    }
}