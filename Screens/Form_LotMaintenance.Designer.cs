namespace RogStock2025.Screens
{
    partial class frmLotMaintenance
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
            CMBLOT_Nbr = new ComboBox();
            LBLLOT_Nbr = new Label();
            TXTHidden = new TextBox();
            BTNDelete = new Button();
            BTNUndo = new Button();
            CHK_LOT_NonNet = new CheckBox();
            NUDLOT_Qty = new NumericUpDown();
            LBLLOT_Qty = new Label();
            CMBLOT_ItemID = new ComboBox();
            LBLLOT_ItemID = new Label();
            BTNClose = new Button();
            BTNSave = new Button();
            CMBLOT_Location = new ComboBox();
            LBLLOT_Location = new Label();
            LBLSTKD_Desc = new Label();
            LBLLocationQty = new Label();
            LBLTotalLotQtys = new Label();
            LBLTimeDate = new Label();
            BTNFind = new Button();
            ((System.ComponentModel.ISupportInitialize)NUDLOT_Qty).BeginInit();
            SuspendLayout();
            // 
            // CMBLOT_Nbr
            // 
            CMBLOT_Nbr.FormattingEnabled = true;
            CMBLOT_Nbr.Location = new Point(91, 117);
            CMBLOT_Nbr.Margin = new Padding(4, 3, 4, 3);
            CMBLOT_Nbr.Name = "CMBLOT_Nbr";
            CMBLOT_Nbr.Size = new Size(233, 23);
            CMBLOT_Nbr.TabIndex = 2;
            CMBLOT_Nbr.Tag = "1";
            CMBLOT_Nbr.SelectedValueChanged += CMBLOT_Nbr_SelectedValueChanged;
            CMBLOT_Nbr.Leave += CMBLOT_Nbr_Leave;
            // 
            // LBLLOT_Nbr
            // 
            LBLLOT_Nbr.AutoSize = true;
            LBLLOT_Nbr.ForeColor = Color.Red;
            LBLLOT_Nbr.Location = new Point(7, 121);
            LBLLOT_Nbr.Margin = new Padding(4, 0, 4, 0);
            LBLLOT_Nbr.Name = "LBLLOT_Nbr";
            LBLLOT_Nbr.Size = new Size(74, 15);
            LBLLOT_Nbr.TabIndex = 45;
            LBLLOT_Nbr.Text = "Lot Number:";
            // 
            // TXTHidden
            // 
            TXTHidden.BackColor = SystemColors.Control;
            TXTHidden.BorderStyle = BorderStyle.None;
            TXTHidden.ForeColor = SystemColors.Control;
            TXTHidden.Location = new Point(656, 74);
            TXTHidden.Margin = new Padding(4, 3, 4, 3);
            TXTHidden.Name = "TXTHidden";
            TXTHidden.Size = new Size(12, 16);
            TXTHidden.TabIndex = 43;
            TXTHidden.TabStop = false;
            // 
            // BTNDelete
            // 
            BTNDelete.Location = new Point(314, 253);
            BTNDelete.Margin = new Padding(4, 3, 4, 3);
            BTNDelete.Name = "BTNDelete";
            BTNDelete.Size = new Size(88, 27);
            BTNDelete.TabIndex = 7;
            BTNDelete.Text = "Delete";
            BTNDelete.UseVisualStyleBackColor = true;
            BTNDelete.Click += BTNDelete_Click;
            // 
            // BTNUndo
            // 
            BTNUndo.Location = new Point(192, 253);
            BTNUndo.Margin = new Padding(4, 3, 4, 3);
            BTNUndo.Name = "BTNUndo";
            BTNUndo.Size = new Size(88, 27);
            BTNUndo.TabIndex = 6;
            BTNUndo.Text = "Undo";
            BTNUndo.UseVisualStyleBackColor = true;
            BTNUndo.Click += BTNUndo_Click;
            // 
            // CHK_LOT_NonNet
            // 
            CHK_LOT_NonNet.AutoSize = true;
            CHK_LOT_NonNet.Checked = true;
            CHK_LOT_NonNet.CheckState = CheckState.Checked;
            CHK_LOT_NonNet.Location = new Point(186, 152);
            CHK_LOT_NonNet.Margin = new Padding(4, 3, 4, 3);
            CHK_LOT_NonNet.Name = "CHK_LOT_NonNet";
            CHK_LOT_NonNet.Size = new Size(76, 19);
            CHK_LOT_NonNet.TabIndex = 4;
            CHK_LOT_NonNet.Text = "Non Net?";
            CHK_LOT_NonNet.UseVisualStyleBackColor = true;
            // 
            // NUDLOT_Qty
            // 
            NUDLOT_Qty.Location = new Point(91, 148);
            NUDLOT_Qty.Margin = new Padding(4, 3, 4, 3);
            NUDLOT_Qty.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            NUDLOT_Qty.Name = "NUDLOT_Qty";
            NUDLOT_Qty.Size = new Size(65, 23);
            NUDLOT_Qty.TabIndex = 3;
            NUDLOT_Qty.Tag = "1";
            // 
            // LBLLOT_Qty
            // 
            LBLLOT_Qty.AutoSize = true;
            LBLLOT_Qty.ForeColor = Color.Red;
            LBLLOT_Qty.Location = new Point(9, 152);
            LBLLOT_Qty.Margin = new Padding(4, 0, 4, 0);
            LBLLOT_Qty.Name = "LBLLOT_Qty";
            LBLLOT_Qty.Size = new Size(56, 15);
            LBLLOT_Qty.TabIndex = 42;
            LBLLOT_Qty.Text = "Quantity:";
            // 
            // CMBLOT_ItemID
            // 
            CMBLOT_ItemID.FormattingEnabled = true;
            CMBLOT_ItemID.Location = new Point(91, 14);
            CMBLOT_ItemID.Margin = new Padding(4, 3, 4, 3);
            CMBLOT_ItemID.MaxLength = 50;
            CMBLOT_ItemID.Name = "CMBLOT_ItemID";
            CMBLOT_ItemID.Size = new Size(354, 23);
            CMBLOT_ItemID.TabIndex = 0;
            CMBLOT_ItemID.Tag = "1";
            CMBLOT_ItemID.SelectedValueChanged += CMBLOT_ItemID_SelectedValueChanged;
            CMBLOT_ItemID.Leave += CMBLOT_ItemID_Leave;
            // 
            // LBLLOT_ItemID
            // 
            LBLLOT_ItemID.AutoSize = true;
            LBLLOT_ItemID.ForeColor = Color.Red;
            LBLLOT_ItemID.Location = new Point(9, 18);
            LBLLOT_ItemID.Margin = new Padding(4, 0, 4, 0);
            LBLLOT_ItemID.Name = "LBLLOT_ItemID";
            LBLLOT_ItemID.Size = new Size(45, 15);
            LBLLOT_ItemID.TabIndex = 41;
            LBLLOT_ItemID.Text = "Item ID";
            // 
            // BTNClose
            // 
            BTNClose.DialogResult = DialogResult.Cancel;
            BTNClose.Location = new Point(712, 252);
            BTNClose.Margin = new Padding(4, 3, 4, 3);
            BTNClose.Name = "BTNClose";
            BTNClose.Size = new Size(88, 27);
            BTNClose.TabIndex = 8;
            BTNClose.Text = "Close";
            BTNClose.UseVisualStyleBackColor = true;
            BTNClose.Click += BTNClose_Click;
            // 
            // BTNSave
            // 
            BTNSave.Location = new Point(30, 253);
            BTNSave.Margin = new Padding(4, 3, 4, 3);
            BTNSave.Name = "BTNSave";
            BTNSave.Size = new Size(88, 27);
            BTNSave.TabIndex = 5;
            BTNSave.Text = "Save";
            BTNSave.UseVisualStyleBackColor = true;
            BTNSave.Click += BTNSave_Click;
            // 
            // CMBLOT_Location
            // 
            CMBLOT_Location.FormattingEnabled = true;
            CMBLOT_Location.Location = new Point(636, 14);
            CMBLOT_Location.Margin = new Padding(4, 3, 4, 3);
            CMBLOT_Location.MaxLength = 30;
            CMBLOT_Location.Name = "CMBLOT_Location";
            CMBLOT_Location.Size = new Size(233, 23);
            CMBLOT_Location.TabIndex = 1;
            CMBLOT_Location.Tag = "1";
            CMBLOT_Location.SelectedValueChanged += CMBLOT_Location_SelectedValueChanged;
            CMBLOT_Location.Leave += CMBLOT_Location_Leave;
            // 
            // LBLLOT_Location
            // 
            LBLLOT_Location.AutoSize = true;
            LBLLOT_Location.ForeColor = Color.Red;
            LBLLOT_Location.Location = new Point(537, 19);
            LBLLOT_Location.Margin = new Padding(4, 0, 4, 0);
            LBLLOT_Location.Name = "LBLLOT_Location";
            LBLLOT_Location.Size = new Size(91, 15);
            LBLLOT_Location.TabIndex = 47;
            LBLLOT_Location.Text = "Location Name:";
            // 
            // LBLSTKD_Desc
            // 
            LBLSTKD_Desc.AutoSize = true;
            LBLSTKD_Desc.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LBLSTKD_Desc.Location = new Point(12, 43);
            LBLSTKD_Desc.Margin = new Padding(4, 0, 4, 0);
            LBLSTKD_Desc.Name = "LBLSTKD_Desc";
            LBLSTKD_Desc.Size = new Size(0, 17);
            LBLSTKD_Desc.TabIndex = 48;
            // 
            // LBLLocationQty
            // 
            LBLLocationQty.AutoSize = true;
            LBLLocationQty.Location = new Point(13, 77);
            LBLLocationQty.Margin = new Padding(4, 0, 4, 0);
            LBLLocationQty.Name = "LBLLocationQty";
            LBLLocationQty.Size = new Size(0, 15);
            LBLLocationQty.TabIndex = 49;
            // 
            // LBLTotalLotQtys
            // 
            LBLTotalLotQtys.AutoSize = true;
            LBLTotalLotQtys.Location = new Point(284, 77);
            LBLTotalLotQtys.Margin = new Padding(4, 0, 4, 0);
            LBLTotalLotQtys.Name = "LBLTotalLotQtys";
            LBLTotalLotQtys.Size = new Size(0, 15);
            LBLTotalLotQtys.TabIndex = 50;
            // 
            // LBLTimeDate
            // 
            LBLTimeDate.AutoSize = true;
            LBLTimeDate.Location = new Point(492, 77);
            LBLTimeDate.Margin = new Padding(4, 0, 4, 0);
            LBLTimeDate.Name = "LBLTimeDate";
            LBLTimeDate.Size = new Size(0, 15);
            LBLTimeDate.TabIndex = 51;
            // 
            // BTNFind
            // 
            BTNFind.Location = new Point(462, 14);
            BTNFind.Margin = new Padding(4, 3, 4, 3);
            BTNFind.Name = "BTNFind";
            BTNFind.Size = new Size(46, 23);
            BTNFind.TabIndex = 72;
            BTNFind.Text = "Find";
            BTNFind.UseVisualStyleBackColor = true;
            BTNFind.Click += BTNFind_Click;
            // 
            // frmLotMaintenance
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 288);
            Controls.Add(BTNFind);
            Controls.Add(LBLTimeDate);
            Controls.Add(LBLTotalLotQtys);
            Controls.Add(LBLLocationQty);
            Controls.Add(LBLSTKD_Desc);
            Controls.Add(CMBLOT_Location);
            Controls.Add(LBLLOT_Location);
            Controls.Add(CMBLOT_Nbr);
            Controls.Add(LBLLOT_Nbr);
            Controls.Add(TXTHidden);
            Controls.Add(BTNDelete);
            Controls.Add(BTNUndo);
            Controls.Add(CHK_LOT_NonNet);
            Controls.Add(NUDLOT_Qty);
            Controls.Add(LBLLOT_Qty);
            Controls.Add(CMBLOT_ItemID);
            Controls.Add(LBLLOT_ItemID);
            Controls.Add(BTNClose);
            Controls.Add(BTNSave);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "frmLotMaintenance";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Stock Lot Maintenance";
            Load += frmLotMaintenance_Load;
            Shown += frmLotMaintenance_Shown;
            Paint += frmLotMaintenance_Paint;
            ((System.ComponentModel.ISupportInitialize)NUDLOT_Qty).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox CMBLOT_Nbr;
        private System.Windows.Forms.Label LBLLOT_Nbr;
        private System.Windows.Forms.TextBox TXTHidden;
        private System.Windows.Forms.Button BTNDelete;
        private System.Windows.Forms.Button BTNUndo;
        private System.Windows.Forms.CheckBox CHK_LOT_NonNet;
        private System.Windows.Forms.NumericUpDown NUDLOT_Qty;
        private System.Windows.Forms.Label LBLLOT_Qty;
        private System.Windows.Forms.ComboBox CMBLOT_ItemID;
        private System.Windows.Forms.Label LBLLOT_ItemID;
        private System.Windows.Forms.Button BTNClose;
        private System.Windows.Forms.Button BTNSave;
        private System.Windows.Forms.ComboBox CMBLOT_Location;
        private System.Windows.Forms.Label LBLLOT_Location;
        private System.Windows.Forms.Label LBLSTKD_Desc;
        private System.Windows.Forms.Label LBLLocationQty;
        private System.Windows.Forms.Label LBLTotalLotQtys;
        private System.Windows.Forms.Label LBLTimeDate;
        private Button BTNFind;
    }
}