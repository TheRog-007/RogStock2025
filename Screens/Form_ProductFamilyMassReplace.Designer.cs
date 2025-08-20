namespace RogStock2025.Screens
{
    partial class frmProductFamilyMassReplace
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
            CMBProdFamTo = new ComboBox();
            label1 = new Label();
            CMBProdFamFrom = new ComboBox();
            LBLSTKP_ProductFamilyFrom = new Label();
            BTNClose = new Button();
            BTNSave = new Button();
            SuspendLayout();
            // 
            // CMBProdFamTo
            // 
            CMBProdFamTo.FormattingEnabled = true;
            CMBProdFamTo.Location = new Point(212, 57);
            CMBProdFamTo.Margin = new Padding(4, 3, 4, 3);
            CMBProdFamTo.MaxLength = 20;
            CMBProdFamTo.Name = "CMBProdFamTo";
            CMBProdFamTo.Size = new Size(233, 23);
            CMBProdFamTo.TabIndex = 1;
            CMBProdFamTo.Tag = "1";
            CMBProdFamTo.SelectedValueChanged += CMBProdFamTo_SelectedValueChanged;
            CMBProdFamTo.Leave += CMBProdFamTo_Leave;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Red;
            label1.Location = new Point(40, 62);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(105, 15);
            label1.TabIndex = 59;
            label1.Text = "Product Family To:";
            // 
            // CMBProdFamFrom
            // 
            CMBProdFamFrom.FormattingEnabled = true;
            CMBProdFamFrom.Location = new Point(212, 24);
            CMBProdFamFrom.Margin = new Padding(4, 3, 4, 3);
            CMBProdFamFrom.MaxLength = 20;
            CMBProdFamFrom.Name = "CMBProdFamFrom";
            CMBProdFamFrom.Size = new Size(233, 23);
            CMBProdFamFrom.TabIndex = 0;
            CMBProdFamFrom.Tag = "1";
            CMBProdFamFrom.SelectedValueChanged += CMBProdFamFrom_SelectedValueChanged;
            CMBProdFamFrom.Leave += CMBProdFamFrom_Leave;
            // 
            // LBLSTKP_ProductFamilyFrom
            // 
            LBLSTKP_ProductFamilyFrom.AutoSize = true;
            LBLSTKP_ProductFamilyFrom.ForeColor = Color.Red;
            LBLSTKP_ProductFamilyFrom.Location = new Point(40, 29);
            LBLSTKP_ProductFamilyFrom.Margin = new Padding(4, 0, 4, 0);
            LBLSTKP_ProductFamilyFrom.Name = "LBLSTKP_ProductFamilyFrom";
            LBLSTKP_ProductFamilyFrom.Size = new Size(121, 15);
            LBLSTKP_ProductFamilyFrom.TabIndex = 58;
            LBLSTKP_ProductFamilyFrom.Text = "Product Family From:";
            // 
            // BTNClose
            // 
            BTNClose.DialogResult = DialogResult.Cancel;
            BTNClose.Location = new Point(402, 115);
            BTNClose.Margin = new Padding(4, 3, 4, 3);
            BTNClose.Name = "BTNClose";
            BTNClose.Size = new Size(88, 27);
            BTNClose.TabIndex = 3;
            BTNClose.Text = "Close";
            BTNClose.UseVisualStyleBackColor = true;
            BTNClose.Click += BTNClose_Click;
            // 
            // BTNSave
            // 
            BTNSave.Location = new Point(24, 117);
            BTNSave.Margin = new Padding(4, 3, 4, 3);
            BTNSave.Name = "BTNSave";
            BTNSave.Size = new Size(88, 27);
            BTNSave.TabIndex = 2;
            BTNSave.Text = "Save";
            BTNSave.UseVisualStyleBackColor = true;
            BTNSave.Click += BTNSave_Click;
            // 
            // frmProductFamilyMassReplace
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(506, 155);
            Controls.Add(CMBProdFamTo);
            Controls.Add(label1);
            Controls.Add(CMBProdFamFrom);
            Controls.Add(LBLSTKP_ProductFamilyFrom);
            Controls.Add(BTNClose);
            Controls.Add(BTNSave);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "frmProductFamilyMassReplace";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Product Family Mass Replace";
            Load += frmProductFamilyMassReplace_Load;
            Paint += frmProductFamilyMassReplace_Paint;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox CMBProdFamTo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox CMBProdFamFrom;
        private System.Windows.Forms.Label LBLSTKP_ProductFamilyFrom;
        private System.Windows.Forms.Button BTNClose;
        private System.Windows.Forms.Button BTNSave;
    }
}