namespace RogStock2025.Screens
{
    partial class frmReportProductFamilyListing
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
            BTNClose = new Button();
            panel1 = new Panel();
            BTNShow = new Button();
            CHKAll = new CheckBox();
            CMBSTKP_ProductFamily = new ComboBox();
            LBLSTKP_ProdFam = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // BTNClose
            // 
            BTNClose.DialogResult = DialogResult.Cancel;
            BTNClose.Location = new Point(1106, 18);
            BTNClose.Margin = new Padding(4, 3, 4, 3);
            BTNClose.Name = "BTNClose";
            BTNClose.Size = new Size(88, 27);
            BTNClose.TabIndex = 3;
            BTNClose.Text = "Close";
            BTNClose.UseVisualStyleBackColor = true;
            BTNClose.Click += BTNClose_Click;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(BTNShow);
            panel1.Controls.Add(CHKAll);
            panel1.Controls.Add(CMBSTKP_ProductFamily);
            panel1.Controls.Add(LBLSTKP_ProdFam);
            panel1.Location = new Point(18, 14);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(563, 44);
            panel1.TabIndex = 49;
            // 
            // BTNShow
            // 
            BTNShow.Location = new Point(418, 7);
            BTNShow.Margin = new Padding(4, 3, 4, 3);
            BTNShow.Name = "BTNShow";
            BTNShow.Size = new Size(112, 27);
            BTNShow.TabIndex = 2;
            BTNShow.Text = "Show Report";
            BTNShow.UseVisualStyleBackColor = true;
            BTNShow.Click += BTNShow_Click;
            // 
            // CHKAll
            // 
            CHKAll.AutoSize = true;
            CHKAll.Checked = true;
            CHKAll.CheckState = CheckState.Checked;
            CHKAll.Location = new Point(352, 12);
            CHKAll.Margin = new Padding(4, 3, 4, 3);
            CHKAll.Name = "CHKAll";
            CHKAll.Size = new Size(40, 19);
            CHKAll.TabIndex = 1;
            CHKAll.Text = "All";
            CHKAll.UseVisualStyleBackColor = true;
            // 
            // CMBSTKP_ProductFamily
            // 
            CMBSTKP_ProductFamily.FormattingEnabled = true;
            CMBSTKP_ProductFamily.Location = new Point(105, 7);
            CMBSTKP_ProductFamily.Margin = new Padding(4, 3, 4, 3);
            CMBSTKP_ProductFamily.MaxLength = 20;
            CMBSTKP_ProductFamily.Name = "CMBSTKP_ProductFamily";
            CMBSTKP_ProductFamily.Size = new Size(233, 23);
            CMBSTKP_ProductFamily.TabIndex = 0;
            CMBSTKP_ProductFamily.Tag = "1";
            // 
            // LBLSTKP_ProdFam
            // 
            LBLSTKP_ProdFam.AutoSize = true;
            LBLSTKP_ProdFam.ForeColor = Color.Black;
            LBLSTKP_ProdFam.Location = new Point(7, 12);
            LBLSTKP_ProdFam.Margin = new Padding(4, 0, 4, 0);
            LBLSTKP_ProdFam.Name = "LBLSTKP_ProdFam";
            LBLSTKP_ProdFam.Size = new Size(90, 15);
            LBLSTKP_ProdFam.TabIndex = 48;
            LBLSTKP_ProdFam.Text = "Product Family:";
            // 
            // frmReportProductFamilyListing
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1213, 758);
            Controls.Add(panel1);
            Controls.Add(BTNClose);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "frmReportProductFamilyListing";
            Text = "Product Family Listing";
            Load += frmReportProductFamilyListing_Load;
            Shown += frmReportProductFamilyListing_Shown;
            Paint += frmReportProductFamilyListing_Paint;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer RPTProdFam;
        private System.Windows.Forms.Button BTNClose;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button BTNShow;
        private System.Windows.Forms.CheckBox CHKAll;
        private System.Windows.Forms.ComboBox CMBSTKP_ProductFamily;
        private System.Windows.Forms.Label LBLSTKP_ProdFam;
    }
}