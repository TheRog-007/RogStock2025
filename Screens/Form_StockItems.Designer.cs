namespace RogStock2025.Screens
{
    partial class frmStockItems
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
            BTNSave = new Button();
            BTNClose = new Button();
            LBLSTKI_ItemID = new Label();
            CMBSTKI_ItemID = new ComboBox();
            BTNNew = new Button();
            TABStockItem = new TabControl();
            PGEDesc = new TabPage();
            TXTSTKD_LongDesc = new TextBox();
            LBLSTKD_LongDesc = new Label();
            TXTSTKD_Desc = new TextBox();
            LBLSTKD_Desc = new Label();
            PGEMedia = new TabPage();
            WEBPreview = new WebBrowser();
            label8 = new Label();
            BTNRemoveFile = new Button();
            BTNAddFile = new Button();
            LVMedia = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            label7 = new Label();
            CMBSTKI_UOM = new ComboBox();
            LBLSTKU_Desc = new Label();
            CHKSTKI_LocLot = new CheckBox();
            NUDSTKI_Price = new NumericUpDown();
            LBLSTKI_Price = new Label();
            CMBSTKI_ProductFamily = new ComboBox();
            LBLSTKI_ProductFamily = new Label();
            OFDSelectFile = new OpenFileDialog();
            BTNUndo = new Button();
            BTNDelete = new Button();
            TXTHidden = new TextBox();
            textBox1 = new TextBox();
            BTNFind = new Button();
            TABStockItem.SuspendLayout();
            PGEDesc.SuspendLayout();
            PGEMedia.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NUDSTKI_Price).BeginInit();
            SuspendLayout();
            // 
            // BTNSave
            // 
            BTNSave.Location = new Point(21, 535);
            BTNSave.Margin = new Padding(4, 3, 4, 3);
            BTNSave.Name = "BTNSave";
            BTNSave.Size = new Size(88, 27);
            BTNSave.TabIndex = 7;
            BTNSave.Text = "Save";
            BTNSave.UseVisualStyleBackColor = true;
            BTNSave.Click += BTNSave_Click;
            // 
            // BTNClose
            // 
            BTNClose.DialogResult = DialogResult.Cancel;
            BTNClose.Location = new Point(780, 534);
            BTNClose.Margin = new Padding(4, 3, 4, 3);
            BTNClose.Name = "BTNClose";
            BTNClose.Size = new Size(88, 27);
            BTNClose.TabIndex = 10;
            BTNClose.Text = "Close";
            BTNClose.UseVisualStyleBackColor = true;
            BTNClose.Click += BTNClose_Click;
            // 
            // LBLSTKI_ItemID
            // 
            LBLSTKI_ItemID.AutoSize = true;
            LBLSTKI_ItemID.ForeColor = Color.Red;
            LBLSTKI_ItemID.Location = new Point(9, 16);
            LBLSTKI_ItemID.Margin = new Padding(4, 0, 4, 0);
            LBLSTKI_ItemID.Name = "LBLSTKI_ItemID";
            LBLSTKI_ItemID.Size = new Size(45, 15);
            LBLSTKI_ItemID.TabIndex = 2;
            LBLSTKI_ItemID.Text = "Item ID";
            // 
            // CMBSTKI_ItemID
            // 
            CMBSTKI_ItemID.FormattingEnabled = true;
            CMBSTKI_ItemID.Location = new Point(68, 13);
            CMBSTKI_ItemID.Margin = new Padding(4, 3, 4, 3);
            CMBSTKI_ItemID.MaxLength = 50;
            CMBSTKI_ItemID.Name = "CMBSTKI_ItemID";
            CMBSTKI_ItemID.Size = new Size(354, 23);
            CMBSTKI_ItemID.TabIndex = 0;
            CMBSTKI_ItemID.Tag = "1|string";
            CMBSTKI_ItemID.TextUpdate += CMBSTKI_ItemID_TextUpdate;
            CMBSTKI_ItemID.SelectedValueChanged += CMBSTKI_ItemID_SelectedValueChanged;
            CMBSTKI_ItemID.TextChanged += CMBSTKI_ItemID_TextChanged;
            CMBSTKI_ItemID.Enter += CMBSTKI_ItemID_Enter;
            CMBSTKI_ItemID.Leave += CMBSTKI_ItemID_Leave;
            // 
            // BTNNew
            // 
            BTNNew.Location = new Point(429, 13);
            BTNNew.Margin = new Padding(4, 3, 4, 3);
            BTNNew.Name = "BTNNew";
            BTNNew.Size = new Size(46, 23);
            BTNNew.TabIndex = 1;
            BTNNew.Text = "New";
            BTNNew.UseVisualStyleBackColor = true;
            BTNNew.Click += BTNNew_Click;
            // 
            // TABStockItem
            // 
            TABStockItem.Controls.Add(PGEDesc);
            TABStockItem.Controls.Add(PGEMedia);
            TABStockItem.Location = new Point(23, 100);
            TABStockItem.Margin = new Padding(4, 3, 4, 3);
            TABStockItem.Name = "TABStockItem";
            TABStockItem.SelectedIndex = 0;
            TABStockItem.Size = new Size(854, 427);
            TABStockItem.TabIndex = 6;
            // 
            // PGEDesc
            // 
            PGEDesc.Controls.Add(TXTSTKD_LongDesc);
            PGEDesc.Controls.Add(LBLSTKD_LongDesc);
            PGEDesc.Controls.Add(TXTSTKD_Desc);
            PGEDesc.Controls.Add(LBLSTKD_Desc);
            PGEDesc.Location = new Point(4, 24);
            PGEDesc.Margin = new Padding(4, 3, 4, 3);
            PGEDesc.Name = "PGEDesc";
            PGEDesc.Padding = new Padding(4, 3, 4, 3);
            PGEDesc.Size = new Size(846, 399);
            PGEDesc.TabIndex = 0;
            PGEDesc.Text = "Description";
            PGEDesc.UseVisualStyleBackColor = true;
            // 
            // TXTSTKD_LongDesc
            // 
            TXTSTKD_LongDesc.Location = new Point(24, 172);
            TXTSTKD_LongDesc.Margin = new Padding(4, 3, 4, 3);
            TXTSTKD_LongDesc.MaxLength = 4096;
            TXTSTKD_LongDesc.Multiline = true;
            TXTSTKD_LongDesc.Name = "TXTSTKD_LongDesc";
            TXTSTKD_LongDesc.Size = new Size(790, 199);
            TXTSTKD_LongDesc.TabIndex = 3;
            TXTSTKD_LongDesc.Tag = "string";
            // 
            // LBLSTKD_LongDesc
            // 
            LBLSTKD_LongDesc.AutoSize = true;
            LBLSTKD_LongDesc.Location = new Point(21, 147);
            LBLSTKD_LongDesc.Margin = new Padding(4, 0, 4, 0);
            LBLSTKD_LongDesc.Name = "LBLSTKD_LongDesc";
            LBLSTKD_LongDesc.Size = new Size(97, 15);
            LBLSTKD_LongDesc.TabIndex = 2;
            LBLSTKD_LongDesc.Text = "Long Description";
            // 
            // TXTSTKD_Desc
            // 
            TXTSTKD_Desc.Location = new Point(24, 33);
            TXTSTKD_Desc.Margin = new Padding(4, 3, 4, 3);
            TXTSTKD_Desc.MaxLength = 523;
            TXTSTKD_Desc.Multiline = true;
            TXTSTKD_Desc.Name = "TXTSTKD_Desc";
            TXTSTKD_Desc.Size = new Size(790, 96);
            TXTSTKD_Desc.TabIndex = 1;
            TXTSTKD_Desc.Tag = "1|string";
            // 
            // LBLSTKD_Desc
            // 
            LBLSTKD_Desc.AutoSize = true;
            LBLSTKD_Desc.ForeColor = Color.Red;
            LBLSTKD_Desc.Location = new Point(21, 14);
            LBLSTKD_Desc.Margin = new Padding(4, 0, 4, 0);
            LBLSTKD_Desc.Name = "LBLSTKD_Desc";
            LBLSTKD_Desc.Size = new Size(67, 15);
            LBLSTKD_Desc.TabIndex = 0;
            LBLSTKD_Desc.Text = "Description";
            // 
            // PGEMedia
            // 
            PGEMedia.Controls.Add(WEBPreview);
            PGEMedia.Controls.Add(label8);
            PGEMedia.Controls.Add(BTNRemoveFile);
            PGEMedia.Controls.Add(BTNAddFile);
            PGEMedia.Controls.Add(LVMedia);
            PGEMedia.Controls.Add(label7);
            PGEMedia.Location = new Point(4, 24);
            PGEMedia.Margin = new Padding(4, 3, 4, 3);
            PGEMedia.Name = "PGEMedia";
            PGEMedia.Padding = new Padding(4, 3, 4, 3);
            PGEMedia.Size = new Size(846, 399);
            PGEMedia.TabIndex = 1;
            PGEMedia.Text = "Media";
            PGEMedia.UseVisualStyleBackColor = true;
            // 
            // WEBPreview
            // 
            WEBPreview.Location = new Point(566, 57);
            WEBPreview.Margin = new Padding(4, 3, 4, 3);
            WEBPreview.MinimumSize = new Size(23, 23);
            WEBPreview.Name = "WEBPreview";
            WEBPreview.ScriptErrorsSuppressed = true;
            WEBPreview.Size = new Size(258, 263);
            WEBPreview.TabIndex = 6;
            WEBPreview.WebBrowserShortcutsEnabled = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(554, 23);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(84, 15);
            label8.TabIndex = 5;
            label8.Text = "Image Preview";
            // 
            // BTNRemoveFile
            // 
            BTNRemoveFile.Location = new Point(182, 344);
            BTNRemoveFile.Margin = new Padding(4, 3, 4, 3);
            BTNRemoveFile.Name = "BTNRemoveFile";
            BTNRemoveFile.Size = new Size(94, 27);
            BTNRemoveFile.TabIndex = 4;
            BTNRemoveFile.Text = "Remove File";
            BTNRemoveFile.UseVisualStyleBackColor = true;
            BTNRemoveFile.Click += BTNRemoveFile_Click;
            // 
            // BTNAddFile
            // 
            BTNAddFile.Location = new Point(23, 344);
            BTNAddFile.Margin = new Padding(4, 3, 4, 3);
            BTNAddFile.Name = "BTNAddFile";
            BTNAddFile.Size = new Size(88, 27);
            BTNAddFile.TabIndex = 2;
            BTNAddFile.Text = "Add File";
            BTNAddFile.UseVisualStyleBackColor = true;
            BTNAddFile.Click += BTNAddFile_Click;
            // 
            // LVMedia
            // 
            LVMedia.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2 });
            LVMedia.Location = new Point(27, 57);
            LVMedia.Margin = new Padding(4, 3, 4, 3);
            LVMedia.Name = "LVMedia";
            LVMedia.Size = new Size(506, 262);
            LVMedia.TabIndex = 1;
            LVMedia.UseCompatibleStateImageBehavior = false;
            LVMedia.View = View.Details;
            LVMedia.DoubleClick += LVMedia_DoubleClick;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Path";
            columnHeader1.Width = 600;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "type";
            columnHeader2.Width = 0;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(23, 24);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(112, 15);
            label7.TabIndex = 0;
            label7.Text = "Media Maintenance";
            // 
            // CMBSTKI_UOM
            // 
            CMBSTKI_UOM.FormattingEnabled = true;
            CMBSTKI_UOM.Location = new Point(68, 44);
            CMBSTKI_UOM.Margin = new Padding(4, 3, 4, 3);
            CMBSTKI_UOM.MaxLength = 20;
            CMBSTKI_UOM.Name = "CMBSTKI_UOM";
            CMBSTKI_UOM.Size = new Size(115, 23);
            CMBSTKI_UOM.TabIndex = 2;
            CMBSTKI_UOM.Tag = "1|string";
            CMBSTKI_UOM.Leave += CMBSTKI_UOM_Leave;
            // 
            // LBLSTKU_Desc
            // 
            LBLSTKU_Desc.AutoSize = true;
            LBLSTKU_Desc.ForeColor = Color.Red;
            LBLSTKU_Desc.Location = new Point(9, 51);
            LBLSTKU_Desc.Margin = new Padding(4, 0, 4, 0);
            LBLSTKU_Desc.Name = "LBLSTKU_Desc";
            LBLSTKU_Desc.Size = new Size(35, 15);
            LBLSTKU_Desc.TabIndex = 6;
            LBLSTKU_Desc.Text = "UOM";
            // 
            // CHKSTKI_LocLot
            // 
            CHKSTKI_LocLot.AutoSize = true;
            CHKSTKI_LocLot.Checked = true;
            CHKSTKI_LocLot.CheckState = CheckState.Checked;
            CHKSTKI_LocLot.Location = new Point(651, 45);
            CHKSTKI_LocLot.Margin = new Padding(4, 3, 4, 3);
            CHKSTKI_LocLot.Name = "CHKSTKI_LocLot";
            CHKSTKI_LocLot.Size = new Size(115, 19);
            CHKSTKI_LocLot.TabIndex = 5;
            CHKSTKI_LocLot.Text = "Loc/Lot Tracked?";
            CHKSTKI_LocLot.UseVisualStyleBackColor = true;
            CHKSTKI_LocLot.CheckedChanged += CHKSTKI_LocLot_CheckedChanged;
            // 
            // NUDSTKI_Price
            // 
            NUDSTKI_Price.Location = new Point(539, 44);
            NUDSTKI_Price.Margin = new Padding(4, 3, 4, 3);
            NUDSTKI_Price.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            NUDSTKI_Price.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            NUDSTKI_Price.Name = "NUDSTKI_Price";
            NUDSTKI_Price.Size = new Size(93, 23);
            NUDSTKI_Price.TabIndex = 4;
            NUDSTKI_Price.Tag = "number";
            NUDSTKI_Price.Value = new decimal(new int[] { 1, 0, 0, 131072 });
            // 
            // LBLSTKI_Price
            // 
            LBLSTKI_Price.AutoSize = true;
            LBLSTKI_Price.Location = new Point(481, 48);
            LBLSTKI_Price.Margin = new Padding(4, 0, 4, 0);
            LBLSTKI_Price.Name = "LBLSTKI_Price";
            LBLSTKI_Price.Size = new Size(33, 15);
            LBLSTKI_Price.TabIndex = 10;
            LBLSTKI_Price.Text = "Price";
            // 
            // CMBSTKI_ProductFamily
            // 
            CMBSTKI_ProductFamily.FormattingEnabled = true;
            CMBSTKI_ProductFamily.Location = new Point(310, 44);
            CMBSTKI_ProductFamily.Margin = new Padding(4, 3, 4, 3);
            CMBSTKI_ProductFamily.MaxLength = 30;
            CMBSTKI_ProductFamily.Name = "CMBSTKI_ProductFamily";
            CMBSTKI_ProductFamily.Size = new Size(140, 23);
            CMBSTKI_ProductFamily.TabIndex = 3;
            CMBSTKI_ProductFamily.Tag = "1|string";
            CMBSTKI_ProductFamily.Leave += CMBSTKI_ProductFamily_Leave;
            // 
            // LBLSTKI_ProductFamily
            // 
            LBLSTKI_ProductFamily.AutoSize = true;
            LBLSTKI_ProductFamily.ForeColor = Color.Red;
            LBLSTKI_ProductFamily.Location = new Point(210, 51);
            LBLSTKI_ProductFamily.Margin = new Padding(4, 0, 4, 0);
            LBLSTKI_ProductFamily.Name = "LBLSTKI_ProductFamily";
            LBLSTKI_ProductFamily.Size = new Size(87, 15);
            LBLSTKI_ProductFamily.TabIndex = 8;
            LBLSTKI_ProductFamily.Text = "Product Family";
            // 
            // OFDSelectFile
            // 
            OFDSelectFile.DefaultExt = "*.jpg";
            OFDSelectFile.Filter = "JPEG Image|*.jpg|PNG Image|*.png|GIF Image|*.gif|PDF|*.pdf";
            OFDSelectFile.InitialDirectory = "C:\\";
            OFDSelectFile.RestoreDirectory = true;
            // 
            // BTNUndo
            // 
            BTNUndo.Location = new Point(214, 535);
            BTNUndo.Margin = new Padding(4, 3, 4, 3);
            BTNUndo.Name = "BTNUndo";
            BTNUndo.Size = new Size(88, 27);
            BTNUndo.TabIndex = 8;
            BTNUndo.Text = "Undo";
            BTNUndo.UseVisualStyleBackColor = true;
            BTNUndo.Click += BTNUndo_Click;
            // 
            // BTNDelete
            // 
            BTNDelete.Location = new Point(335, 535);
            BTNDelete.Margin = new Padding(4, 3, 4, 3);
            BTNDelete.Name = "BTNDelete";
            BTNDelete.Size = new Size(88, 27);
            BTNDelete.TabIndex = 9;
            BTNDelete.Text = "Delete";
            BTNDelete.UseVisualStyleBackColor = true;
            BTNDelete.Click += BTNDelete_Click;
            // 
            // TXTHidden
            // 
            TXTHidden.BackColor = SystemColors.Control;
            TXTHidden.Location = new Point(651, 70);
            TXTHidden.Margin = new Padding(4, 3, 4, 3);
            TXTHidden.Name = "TXTHidden";
            TXTHidden.Size = new Size(116, 23);
            TXTHidden.TabIndex = 11;
            TXTHidden.Visible = false;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.Control;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.ForeColor = SystemColors.Control;
            textBox1.Location = new Point(439, 279);
            textBox1.Margin = new Padding(4, 3, 4, 3);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(12, 16);
            textBox1.TabIndex = 44;
            textBox1.TabStop = false;
            // 
            // BTNFind
            // 
            BTNFind.Location = new Point(495, 13);
            BTNFind.Margin = new Padding(4, 3, 4, 3);
            BTNFind.Name = "BTNFind";
            BTNFind.Size = new Size(46, 23);
            BTNFind.TabIndex = 45;
            BTNFind.Text = "Find";
            BTNFind.UseVisualStyleBackColor = true;
            BTNFind.Click += BTNFind_Click;
            // 
            // frmStockItems
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(890, 572);
            Controls.Add(BTNFind);
            Controls.Add(textBox1);
            Controls.Add(TXTHidden);
            Controls.Add(BTNDelete);
            Controls.Add(BTNUndo);
            Controls.Add(CHKSTKI_LocLot);
            Controls.Add(NUDSTKI_Price);
            Controls.Add(LBLSTKI_Price);
            Controls.Add(CMBSTKI_ProductFamily);
            Controls.Add(LBLSTKI_ProductFamily);
            Controls.Add(CMBSTKI_UOM);
            Controls.Add(LBLSTKU_Desc);
            Controls.Add(TABStockItem);
            Controls.Add(BTNNew);
            Controls.Add(CMBSTKI_ItemID);
            Controls.Add(LBLSTKI_ItemID);
            Controls.Add(BTNClose);
            Controls.Add(BTNSave);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "frmStockItems";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Stock Items Maintenance";
            Load += frmStockItems_Load;
            Shown += frmStockItems_Shown;
            Paint += frmStockItems_Paint;
            TABStockItem.ResumeLayout(false);
            PGEDesc.ResumeLayout(false);
            PGEDesc.PerformLayout();
            PGEMedia.ResumeLayout(false);
            PGEMedia.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NUDSTKI_Price).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BTNSave;
        private System.Windows.Forms.Button BTNClose;
        private System.Windows.Forms.Label LBLSTKI_ItemID;
        private System.Windows.Forms.ComboBox CMBSTKI_ItemID;
        private System.Windows.Forms.Button BTNNew;
        private System.Windows.Forms.TabControl TABStockItem;
        private System.Windows.Forms.TabPage PGEDesc;
        private System.Windows.Forms.TextBox TXTSTKD_LongDesc;
        private System.Windows.Forms.Label LBLSTKD_LongDesc;
        private System.Windows.Forms.TextBox TXTSTKD_Desc;
        private System.Windows.Forms.Label LBLSTKD_Desc;
        private System.Windows.Forms.TabPage PGEMedia;
        private System.Windows.Forms.Button BTNRemoveFile;
        private System.Windows.Forms.Button BTNAddFile;
        private System.Windows.Forms.ListView LVMedia;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox CMBSTKI_UOM;
        private System.Windows.Forms.Label LBLSTKU_Desc;
        private System.Windows.Forms.CheckBox CHKSTKI_LocLot;
        private System.Windows.Forms.NumericUpDown NUDSTKI_Price;
        private System.Windows.Forms.Label LBLSTKI_Price;
        protected System.Windows.Forms.ComboBox CMBSTKI_ProductFamily;
        private System.Windows.Forms.Label LBLSTKI_ProductFamily;
        private System.Windows.Forms.WebBrowser WEBPreview;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.OpenFileDialog OFDSelectFile;
        private System.Windows.Forms.Button BTNUndo;
        private System.Windows.Forms.Button BTNDelete;
        private System.Windows.Forms.TextBox TXTHidden;
        private System.Windows.Forms.TextBox textBox1;
        private Button BTNFind;
    }
}