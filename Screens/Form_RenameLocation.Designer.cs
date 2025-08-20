namespace RogStock2025.Screens
{
    partial class frmRenameLocation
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
            CMBLOC_Location = new ComboBox();
            LBLLOC_Location = new Label();
            BTNClose = new Button();
            BTNSave = new Button();
            label1 = new Label();
            TXTLocTo = new TextBox();
            SuspendLayout();
            // 
            // CMBLOC_Location
            // 
            CMBLOC_Location.FormattingEnabled = true;
            CMBLOC_Location.Location = new Point(119, 14);
            CMBLOC_Location.Margin = new Padding(4, 3, 4, 3);
            CMBLOC_Location.MaxLength = 30;
            CMBLOC_Location.Name = "CMBLOC_Location";
            CMBLOC_Location.Size = new Size(233, 23);
            CMBLOC_Location.TabIndex = 0;
            CMBLOC_Location.Tag = "1";
            CMBLOC_Location.SelectedValueChanged += CMBLOC_Location_SelectedValueChanged;
            CMBLOC_Location.Leave += CMBLOC_Location_Leave;
            // 
            // LBLLOC_Location
            // 
            LBLLOC_Location.AutoSize = true;
            LBLLOC_Location.ForeColor = Color.Red;
            LBLLOC_Location.Location = new Point(20, 18);
            LBLLOC_Location.Margin = new Padding(4, 0, 4, 0);
            LBLLOC_Location.Name = "LBLLOC_Location";
            LBLLOC_Location.Size = new Size(87, 15);
            LBLLOC_Location.TabIndex = 46;
            LBLLOC_Location.Text = "Location From:";
            // 
            // BTNClose
            // 
            BTNClose.DialogResult = DialogResult.Cancel;
            BTNClose.Location = new Point(349, 105);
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
            BTNSave.Location = new Point(18, 106);
            BTNSave.Margin = new Padding(4, 3, 4, 3);
            BTNSave.Name = "BTNSave";
            BTNSave.Size = new Size(88, 27);
            BTNSave.TabIndex = 2;
            BTNSave.Text = "Save";
            BTNSave.UseVisualStyleBackColor = true;
            BTNSave.Click += BTNSave_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Red;
            label1.Location = new Point(20, 52);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(71, 15);
            label1.TabIndex = 47;
            label1.Text = "Location To:";
            // 
            // TXTLocTo
            // 
            TXTLocTo.Location = new Point(120, 52);
            TXTLocTo.Margin = new Padding(4, 3, 4, 3);
            TXTLocTo.MaxLength = 30;
            TXTLocTo.Name = "TXTLocTo";
            TXTLocTo.Size = new Size(231, 23);
            TXTLocTo.TabIndex = 1;
            TXTLocTo.Tag = "1";
            TXTLocTo.Leave += TXTLocTo_Leave;
            // 
            // frmRenameLocation
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(453, 145);
            Controls.Add(TXTLocTo);
            Controls.Add(label1);
            Controls.Add(CMBLOC_Location);
            Controls.Add(LBLLOC_Location);
            Controls.Add(BTNClose);
            Controls.Add(BTNSave);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "frmRenameLocation";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Rename Location";
            Load += frmRenameLocation_Load;
            Shown += frmRenameLocation_Shown;
            Paint += frmRenameLocation_Paint;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox CMBLOC_Location;
        private System.Windows.Forms.Label LBLLOC_Location;
        private System.Windows.Forms.Button BTNClose;
        private System.Windows.Forms.Button BTNSave;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TXTLocTo;
    }
}