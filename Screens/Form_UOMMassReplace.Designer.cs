namespace RogStock2025.Screens
{
    partial class frmUOMMassReplace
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
            label1 = new Label();
            CMBUOM_DescFrom = new ComboBox();
            LBLUOM_Desc = new Label();
            BTNClose = new Button();
            BTNSave = new Button();
            CMBUOM_DescTo = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Red;
            label1.Location = new Point(23, 52);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 53;
            label1.Text = "UOM To:";
            // 
            // CMBUOM_DescFrom
            // 
            CMBUOM_DescFrom.FormattingEnabled = true;
            CMBUOM_DescFrom.Location = new Point(122, 14);
            CMBUOM_DescFrom.Margin = new Padding(4, 3, 4, 3);
            CMBUOM_DescFrom.MaxLength = 20;
            CMBUOM_DescFrom.Name = "CMBUOM_DescFrom";
            CMBUOM_DescFrom.Size = new Size(233, 23);
            CMBUOM_DescFrom.TabIndex = 0;
            CMBUOM_DescFrom.Tag = "1";
            CMBUOM_DescFrom.SelectedValueChanged += CMBUOM_DescFrom_SelectedValueChanged;
            CMBUOM_DescFrom.Leave += CMBUOM_DescFrom_Leave;
            // 
            // LBLUOM_Desc
            // 
            LBLUOM_Desc.AutoSize = true;
            LBLUOM_Desc.ForeColor = Color.Red;
            LBLUOM_Desc.Location = new Point(23, 18);
            LBLUOM_Desc.Margin = new Padding(4, 0, 4, 0);
            LBLUOM_Desc.Name = "LBLUOM_Desc";
            LBLUOM_Desc.Size = new Size(69, 15);
            LBLUOM_Desc.TabIndex = 52;
            LBLUOM_Desc.Text = "UOM From:";
            // 
            // BTNClose
            // 
            BTNClose.DialogResult = DialogResult.Cancel;
            BTNClose.Location = new Point(352, 105);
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
            BTNSave.Location = new Point(21, 106);
            BTNSave.Margin = new Padding(4, 3, 4, 3);
            BTNSave.Name = "BTNSave";
            BTNSave.Size = new Size(88, 27);
            BTNSave.TabIndex = 2;
            BTNSave.Text = "Save";
            BTNSave.UseVisualStyleBackColor = true;
            BTNSave.Click += BTNSave_Click;
            // 
            // CMBUOM_DescTo
            // 
            CMBUOM_DescTo.FormattingEnabled = true;
            CMBUOM_DescTo.Location = new Point(122, 46);
            CMBUOM_DescTo.Margin = new Padding(4, 3, 4, 3);
            CMBUOM_DescTo.MaxLength = 20;
            CMBUOM_DescTo.Name = "CMBUOM_DescTo";
            CMBUOM_DescTo.Size = new Size(233, 23);
            CMBUOM_DescTo.TabIndex = 1;
            CMBUOM_DescTo.Tag = "1";
            CMBUOM_DescTo.SelectedValueChanged += CMBUOM_DescTo_SelectedValueChanged;
            CMBUOM_DescTo.Leave += CMBUOM_DescTo_Leave;
            // 
            // frmUOMMassReplace
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(449, 142);
            Controls.Add(CMBUOM_DescTo);
            Controls.Add(label1);
            Controls.Add(CMBUOM_DescFrom);
            Controls.Add(LBLUOM_Desc);
            Controls.Add(BTNClose);
            Controls.Add(BTNSave);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "frmUOMMassReplace";
            Text = "UOM Mass Replace";
            Load += frmUOMMassReplace_Load;
            Shown += frmUOMMassReplace_Shown;
            Paint += frmUOMMassReplace_Paint;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox CMBUOM_DescFrom;
        private System.Windows.Forms.Label LBLUOM_Desc;
        private System.Windows.Forms.Button BTNClose;
        private System.Windows.Forms.Button BTNSave;
        private System.Windows.Forms.ComboBox CMBUOM_DescTo;
    }
}