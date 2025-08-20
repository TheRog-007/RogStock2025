namespace RogStock2025.Screens
{
    partial class frmProductFamilyMaintenance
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
            BTNDelete = new Button();
            BTNUndo = new Button();
            BTNClose = new Button();
            BTNSave = new Button();
            CMBSTKP_ProductFamily = new ComboBox();
            LBLSTKP_ProductFamily = new Label();
            BTNNew = new Button();
            TXTSTKP_Desc = new TextBox();
            LBLLOC_Desc = new Label();
            SuspendLayout();
            // 
            // BTNDelete
            // 
            BTNDelete.Location = new Point(298, 110);
            BTNDelete.Margin = new Padding(4, 3, 4, 3);
            BTNDelete.Name = "BTNDelete";
            BTNDelete.Size = new Size(88, 27);
            BTNDelete.TabIndex = 5;
            BTNDelete.Text = "Delete";
            BTNDelete.UseVisualStyleBackColor = true;
            BTNDelete.Click += BTNDelete_Click;
            // 
            // BTNUndo
            // 
            BTNUndo.Location = new Point(176, 110);
            BTNUndo.Margin = new Padding(4, 3, 4, 3);
            BTNUndo.Name = "BTNUndo";
            BTNUndo.Size = new Size(88, 27);
            BTNUndo.TabIndex = 4;
            BTNUndo.Text = "Undo";
            BTNUndo.UseVisualStyleBackColor = true;
            BTNUndo.Click += BTNUndo_Click;
            // 
            // BTNClose
            // 
            BTNClose.DialogResult = DialogResult.Cancel;
            BTNClose.Location = new Point(485, 110);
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
            BTNSave.Location = new Point(14, 110);
            BTNSave.Margin = new Padding(4, 3, 4, 3);
            BTNSave.Name = "BTNSave";
            BTNSave.Size = new Size(88, 27);
            BTNSave.TabIndex = 3;
            BTNSave.Text = "Save";
            BTNSave.UseVisualStyleBackColor = true;
            BTNSave.Click += BTNSave_Click;
            // 
            // CMBSTKP_ProductFamily
            // 
            CMBSTKP_ProductFamily.FormattingEnabled = true;
            CMBSTKP_ProductFamily.Location = new Point(120, 14);
            CMBSTKP_ProductFamily.Margin = new Padding(4, 3, 4, 3);
            CMBSTKP_ProductFamily.MaxLength = 30;
            CMBSTKP_ProductFamily.Name = "CMBSTKP_ProductFamily";
            CMBSTKP_ProductFamily.Size = new Size(233, 23);
            CMBSTKP_ProductFamily.TabIndex = 0;
            CMBSTKP_ProductFamily.Tag = "1";
            CMBSTKP_ProductFamily.SelectedValueChanged += CMBSTKP_ProductFamily_SelectedValueChanged;
            CMBSTKP_ProductFamily.Leave += CMBSTKP_ProductFamily_Leave;
            // 
            // LBLSTKP_ProductFamily
            // 
            LBLSTKP_ProductFamily.AutoSize = true;
            LBLSTKP_ProductFamily.ForeColor = Color.Red;
            LBLSTKP_ProductFamily.Location = new Point(14, 17);
            LBLSTKP_ProductFamily.Margin = new Padding(4, 0, 4, 0);
            LBLSTKP_ProductFamily.Name = "LBLSTKP_ProductFamily";
            LBLSTKP_ProductFamily.Size = new Size(90, 15);
            LBLSTKP_ProductFamily.TabIndex = 40;
            LBLSTKP_ProductFamily.Text = "Product Family:";
            // 
            // BTNNew
            // 
            BTNNew.Location = new Point(365, 15);
            BTNNew.Margin = new Padding(4, 3, 4, 3);
            BTNNew.Name = "BTNNew";
            BTNNew.Size = new Size(46, 23);
            BTNNew.TabIndex = 1;
            BTNNew.Text = "New";
            BTNNew.UseVisualStyleBackColor = true;
            BTNNew.Click += BTNNew_Click;
            // 
            // TXTSTKP_Desc
            // 
            TXTSTKP_Desc.Location = new Point(120, 45);
            TXTSTKP_Desc.Margin = new Padding(4, 3, 4, 3);
            TXTSTKP_Desc.MaxLength = 30;
            TXTSTKP_Desc.Multiline = true;
            TXTSTKP_Desc.Name = "TXTSTKP_Desc";
            TXTSTKP_Desc.Size = new Size(430, 25);
            TXTSTKP_Desc.TabIndex = 2;
            TXTSTKP_Desc.Tag = "0";
            // 
            // LBLLOC_Desc
            // 
            LBLLOC_Desc.AutoSize = true;
            LBLLOC_Desc.ForeColor = Color.Black;
            LBLLOC_Desc.Location = new Point(15, 50);
            LBLLOC_Desc.Margin = new Padding(4, 0, 4, 0);
            LBLLOC_Desc.Name = "LBLLOC_Desc";
            LBLLOC_Desc.Size = new Size(67, 15);
            LBLLOC_Desc.TabIndex = 46;
            LBLLOC_Desc.Text = "Description";
            // 
            // frmProductFamilyMaintenance
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(589, 148);
            Controls.Add(TXTSTKP_Desc);
            Controls.Add(LBLLOC_Desc);
            Controls.Add(BTNDelete);
            Controls.Add(BTNUndo);
            Controls.Add(BTNClose);
            Controls.Add(BTNSave);
            Controls.Add(CMBSTKP_ProductFamily);
            Controls.Add(LBLSTKP_ProductFamily);
            Controls.Add(BTNNew);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "frmProductFamilyMaintenance";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Stock Product Family Maintenance";
            Load += frmProductFamilyMaintenance_Load;
            Paint += frmProductFamilyMaintenance_Paint;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BTNDelete;
        private System.Windows.Forms.Button BTNUndo;
        private System.Windows.Forms.Button BTNClose;
        private System.Windows.Forms.Button BTNSave;
        private System.Windows.Forms.ComboBox CMBSTKP_ProductFamily;
        private System.Windows.Forms.Label LBLSTKP_ProductFamily;
        private System.Windows.Forms.Button BTNNew;
        private System.Windows.Forms.TextBox TXTSTKP_Desc;
        private System.Windows.Forms.Label LBLLOC_Desc;
    }
}