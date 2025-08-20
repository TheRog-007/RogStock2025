namespace RogStock2025.Screens
{
    partial class frmUOMMaintenance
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
            CMBSTKU_Desc = new ComboBox();
            LBLSTKU_Desc = new Label();
            BTNNew = new Button();
            BTNDelete = new Button();
            BTNUndo = new Button();
            BTNClose = new Button();
            BTNSave = new Button();
            SuspendLayout();
            // 
            // CMBSTKU_Desc
            // 
            CMBSTKU_Desc.FormattingEnabled = true;
            CMBSTKU_Desc.Location = new Point(59, 8);
            CMBSTKU_Desc.Margin = new Padding(4, 3, 4, 3);
            CMBSTKU_Desc.MaxLength = 20;
            CMBSTKU_Desc.Name = "CMBSTKU_Desc";
            CMBSTKU_Desc.Size = new Size(233, 23);
            CMBSTKU_Desc.TabIndex = 0;
            CMBSTKU_Desc.Tag = "1";
            CMBSTKU_Desc.SelectedValueChanged += CMBSTKU_Desc_SelectedValueChanged;
            CMBSTKU_Desc.Leave += CMBSTKU_Desc_Leave;
            // 
            // LBLSTKU_Desc
            // 
            LBLSTKU_Desc.AutoSize = true;
            LBLSTKU_Desc.ForeColor = Color.Red;
            LBLSTKU_Desc.Location = new Point(9, 12);
            LBLSTKU_Desc.Margin = new Padding(4, 0, 4, 0);
            LBLSTKU_Desc.Name = "LBLSTKU_Desc";
            LBLSTKU_Desc.Size = new Size(38, 15);
            LBLSTKU_Desc.TabIndex = 33;
            LBLSTKU_Desc.Text = "UOM:";
            // 
            // BTNNew
            // 
            BTNNew.Location = new Point(304, 8);
            BTNNew.Margin = new Padding(4, 3, 4, 3);
            BTNNew.Name = "BTNNew";
            BTNNew.Size = new Size(46, 23);
            BTNNew.TabIndex = 1;
            BTNNew.Text = "New";
            BTNNew.UseVisualStyleBackColor = true;
            BTNNew.Click += BTNNew_Click;
            // 
            // BTNDelete
            // 
            BTNDelete.Location = new Point(303, 95);
            BTNDelete.Margin = new Padding(4, 3, 4, 3);
            BTNDelete.Name = "BTNDelete";
            BTNDelete.Size = new Size(88, 27);
            BTNDelete.TabIndex = 4;
            BTNDelete.Text = "Delete";
            BTNDelete.UseVisualStyleBackColor = true;
            BTNDelete.Click += BTNDelete_Click;
            // 
            // BTNUndo
            // 
            BTNUndo.Location = new Point(182, 95);
            BTNUndo.Margin = new Padding(4, 3, 4, 3);
            BTNUndo.Name = "BTNUndo";
            BTNUndo.Size = new Size(88, 27);
            BTNUndo.TabIndex = 3;
            BTNUndo.Text = "Undo";
            BTNUndo.UseVisualStyleBackColor = true;
            BTNUndo.Click += BTNUndo_Click;
            // 
            // BTNClose
            // 
            BTNClose.DialogResult = DialogResult.Cancel;
            BTNClose.Location = new Point(491, 95);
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
            BTNSave.Location = new Point(20, 95);
            BTNSave.Margin = new Padding(4, 3, 4, 3);
            BTNSave.Name = "BTNSave";
            BTNSave.Size = new Size(88, 27);
            BTNSave.TabIndex = 2;
            BTNSave.Text = "Save";
            BTNSave.UseVisualStyleBackColor = true;
            BTNSave.Click += BTNSave_Click;
            // 
            // frmUOMMaintenance
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(595, 129);
            Controls.Add(BTNDelete);
            Controls.Add(BTNUndo);
            Controls.Add(BTNClose);
            Controls.Add(BTNSave);
            Controls.Add(CMBSTKU_Desc);
            Controls.Add(LBLSTKU_Desc);
            Controls.Add(BTNNew);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "frmUOMMaintenance";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Stock UOM Maintenance";
            Load += Form_UOMMaintenance_Load;
            Paint += frmUOMMaintenance_Paint;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox CMBSTKU_Desc;
        private System.Windows.Forms.Label LBLSTKU_Desc;
        private System.Windows.Forms.Button BTNNew;
        private System.Windows.Forms.Button BTNDelete;
        private System.Windows.Forms.Button BTNUndo;
        private System.Windows.Forms.Button BTNClose;
        private System.Windows.Forms.Button BTNSave;
    }
}