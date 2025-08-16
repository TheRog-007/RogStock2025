namespace RogStock2025.Screens
{
    partial class frmFind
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
            BTNFind = new Button();
            PANFields = new Panel();
            PANField6 = new Panel();
            DTPField6To = new DateTimePicker();
            DTPField6From = new DateTimePicker();
            NUDField6 = new NumericUpDown();
            TXTField6 = new TextBox();
            LBLField6 = new Label();
            CHKField6 = new CheckBox();
            CMBField6Comparison = new ComboBox();
            PANField5 = new Panel();
            DTPField5To = new DateTimePicker();
            DTPField5From = new DateTimePicker();
            NUDField5 = new NumericUpDown();
            TXTField5 = new TextBox();
            LBLField5 = new Label();
            CHKField5 = new CheckBox();
            CMBField5Comparison = new ComboBox();
            PANField4 = new Panel();
            DTPField4To = new DateTimePicker();
            DTPField4From = new DateTimePicker();
            NUDField4 = new NumericUpDown();
            TXTField4 = new TextBox();
            LBLField4 = new Label();
            CHKField4 = new CheckBox();
            CMBField4Comparison = new ComboBox();
            PANField2 = new Panel();
            DTPField2To = new DateTimePicker();
            DTPField2From = new DateTimePicker();
            NUDField2 = new NumericUpDown();
            TXTField2 = new TextBox();
            LBLField2 = new Label();
            CHKField2 = new CheckBox();
            CMBField2Comparison = new ComboBox();
            PANField3 = new Panel();
            DTPField3o = new DateTimePicker();
            DTPField3From = new DateTimePicker();
            NUDField3 = new NumericUpDown();
            TXTField3 = new TextBox();
            LBLField3 = new Label();
            CHKField3 = new CheckBox();
            CMBField3Comparison = new ComboBox();
            PANField1 = new Panel();
            DTPField1To = new DateTimePicker();
            DTPField1From = new DateTimePicker();
            NUDField1 = new NumericUpDown();
            TXTField1 = new TextBox();
            LBLField1 = new Label();
            CHKField1 = new CheckBox();
            CMBField1Comparison = new ComboBox();
            CHKPanel6 = new CheckBox();
            CHKPanel5 = new CheckBox();
            CHKPanel4 = new CheckBox();
            CHKPanel3 = new CheckBox();
            CHKPanel2 = new CheckBox();
            CHKPanel1 = new CheckBox();
            DGVResults = new DataGridView();
            PANFields.SuspendLayout();
            PANField6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NUDField6).BeginInit();
            PANField5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NUDField5).BeginInit();
            PANField4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NUDField4).BeginInit();
            PANField2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NUDField2).BeginInit();
            PANField3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NUDField3).BeginInit();
            PANField1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NUDField1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DGVResults).BeginInit();
            SuspendLayout();
            // 
            // BTNClose
            // 
            BTNClose.DialogResult = DialogResult.Cancel;
            BTNClose.Location = new Point(663, 60);
            BTNClose.Margin = new Padding(4, 3, 4, 3);
            BTNClose.Name = "BTNClose";
            BTNClose.Size = new Size(88, 27);
            BTNClose.TabIndex = 11;
            BTNClose.Text = "Close";
            BTNClose.UseVisualStyleBackColor = true;
            BTNClose.Click += BTNClose_Click;
            // 
            // BTNFind
            // 
            BTNFind.Location = new Point(663, 12);
            BTNFind.Margin = new Padding(4, 3, 4, 3);
            BTNFind.Name = "BTNFind";
            BTNFind.Size = new Size(88, 27);
            BTNFind.TabIndex = 12;
            BTNFind.Text = "Find";
            BTNFind.UseVisualStyleBackColor = true;
            BTNFind.Click += BTNFind_Click;
            // 
            // PANFields
            // 
            PANFields.BorderStyle = BorderStyle.FixedSingle;
            PANFields.Controls.Add(PANField6);
            PANFields.Controls.Add(PANField5);
            PANFields.Controls.Add(PANField4);
            PANFields.Controls.Add(PANField2);
            PANFields.Controls.Add(PANField3);
            PANFields.Controls.Add(PANField1);
            PANFields.Controls.Add(CHKPanel6);
            PANFields.Controls.Add(CHKPanel5);
            PANFields.Controls.Add(CHKPanel4);
            PANFields.Controls.Add(CHKPanel3);
            PANFields.Controls.Add(CHKPanel2);
            PANFields.Controls.Add(CHKPanel1);
            PANFields.Location = new Point(12, 12);
            PANFields.Name = "PANFields";
            PANFields.Size = new Size(505, 262);
            PANFields.TabIndex = 13;
            // 
            // PANField6
            // 
            PANField6.BorderStyle = BorderStyle.FixedSingle;
            PANField6.Controls.Add(DTPField6To);
            PANField6.Controls.Add(DTPField6From);
            PANField6.Controls.Add(NUDField6);
            PANField6.Controls.Add(TXTField6);
            PANField6.Controls.Add(LBLField6);
            PANField6.Controls.Add(CHKField6);
            PANField6.Controls.Add(CMBField6Comparison);
            PANField6.Enabled = false;
            PANField6.Location = new Point(45, 215);
            PANField6.Name = "PANField6";
            PANField6.Size = new Size(450, 35);
            PANField6.TabIndex = 11;
            // 
            // DTPField6To
            // 
            DTPField6To.Location = new Point(172, 0);
            DTPField6To.Name = "DTPField6To";
            DTPField6To.Size = new Size(47, 23);
            DTPField6To.TabIndex = 12;
            DTPField6To.Visible = false;
            // 
            // DTPField6From
            // 
            DTPField6From.Location = new Point(387, 2);
            DTPField6From.Name = "DTPField6From";
            DTPField6From.Size = new Size(47, 23);
            DTPField6From.TabIndex = 11;
            DTPField6From.Visible = false;
            // 
            // NUDField6
            // 
            NUDField6.Location = new Point(271, 6);
            NUDField6.Name = "NUDField6";
            NUDField6.Size = new Size(72, 23);
            NUDField6.TabIndex = 10;
            NUDField6.Visible = false;
            // 
            // TXTField6
            // 
            TXTField6.Location = new Point(267, 5);
            TXTField6.Name = "TXTField6";
            TXTField6.Size = new Size(106, 23);
            TXTField6.TabIndex = 9;
            TXTField6.Visible = false;
            // 
            // LBLField6
            // 
            LBLField6.AutoSize = true;
            LBLField6.Location = new Point(2, 8);
            LBLField6.Name = "LBLField6";
            LBLField6.Size = new Size(0, 15);
            LBLField6.TabIndex = 7;
            // 
            // CHKField6
            // 
            CHKField6.AutoSize = true;
            CHKField6.Location = new Point(101, 10);
            CHKField6.Name = "CHKField6";
            CHKField6.Size = new Size(15, 14);
            CHKField6.TabIndex = 6;
            CHKField6.UseVisualStyleBackColor = true;
            CHKField6.Visible = false;
            // 
            // CMBField6Comparison
            // 
            CMBField6Comparison.FormattingEnabled = true;
            CMBField6Comparison.Items.AddRange(new object[] { "=", "<", ">", "<>", "LIKE" });
            CMBField6Comparison.Location = new Point(209, 3);
            CMBField6Comparison.Name = "CMBField6Comparison";
            CMBField6Comparison.Size = new Size(48, 23);
            CMBField6Comparison.TabIndex = 2;
            // 
            // PANField5
            // 
            PANField5.BorderStyle = BorderStyle.FixedSingle;
            PANField5.Controls.Add(DTPField5To);
            PANField5.Controls.Add(DTPField5From);
            PANField5.Controls.Add(NUDField5);
            PANField5.Controls.Add(TXTField5);
            PANField5.Controls.Add(LBLField5);
            PANField5.Controls.Add(CHKField5);
            PANField5.Controls.Add(CMBField5Comparison);
            PANField5.Enabled = false;
            PANField5.Location = new Point(45, 174);
            PANField5.Name = "PANField5";
            PANField5.Size = new Size(450, 35);
            PANField5.TabIndex = 10;
            // 
            // DTPField5To
            // 
            DTPField5To.Location = new Point(156, 5);
            DTPField5To.Name = "DTPField5To";
            DTPField5To.Size = new Size(47, 23);
            DTPField5To.TabIndex = 12;
            DTPField5To.Visible = false;
            // 
            // DTPField5From
            // 
            DTPField5From.Location = new Point(387, 1);
            DTPField5From.Name = "DTPField5From";
            DTPField5From.Size = new Size(47, 23);
            DTPField5From.TabIndex = 11;
            DTPField5From.Visible = false;
            // 
            // NUDField5
            // 
            NUDField5.Location = new Point(271, 5);
            NUDField5.Name = "NUDField5";
            NUDField5.Size = new Size(72, 23);
            NUDField5.TabIndex = 10;
            NUDField5.Visible = false;
            // 
            // TXTField5
            // 
            TXTField5.Location = new Point(267, 4);
            TXTField5.Name = "TXTField5";
            TXTField5.Size = new Size(106, 23);
            TXTField5.TabIndex = 9;
            TXTField5.Visible = false;
            // 
            // LBLField5
            // 
            LBLField5.AutoSize = true;
            LBLField5.Location = new Point(4, 8);
            LBLField5.Name = "LBLField5";
            LBLField5.Size = new Size(0, 15);
            LBLField5.TabIndex = 7;
            // 
            // CHKField5
            // 
            CHKField5.AutoSize = true;
            CHKField5.Location = new Point(103, 10);
            CHKField5.Name = "CHKField5";
            CHKField5.Size = new Size(15, 14);
            CHKField5.TabIndex = 6;
            CHKField5.UseVisualStyleBackColor = true;
            CHKField5.Visible = false;
            // 
            // CMBField5Comparison
            // 
            CMBField5Comparison.FormattingEnabled = true;
            CMBField5Comparison.Items.AddRange(new object[] { "=", "<", ">", "<>", "LIKE" });
            CMBField5Comparison.Location = new Point(209, 6);
            CMBField5Comparison.Name = "CMBField5Comparison";
            CMBField5Comparison.Size = new Size(48, 23);
            CMBField5Comparison.TabIndex = 2;
            // 
            // PANField4
            // 
            PANField4.BorderStyle = BorderStyle.FixedSingle;
            PANField4.Controls.Add(DTPField4To);
            PANField4.Controls.Add(DTPField4From);
            PANField4.Controls.Add(NUDField4);
            PANField4.Controls.Add(TXTField4);
            PANField4.Controls.Add(LBLField4);
            PANField4.Controls.Add(CHKField4);
            PANField4.Controls.Add(CMBField4Comparison);
            PANField4.Enabled = false;
            PANField4.Location = new Point(45, 133);
            PANField4.Name = "PANField4";
            PANField4.Size = new Size(450, 35);
            PANField4.TabIndex = 9;
            // 
            // DTPField4To
            // 
            DTPField4To.Location = new Point(167, 7);
            DTPField4To.Name = "DTPField4To";
            DTPField4To.Size = new Size(47, 23);
            DTPField4To.TabIndex = 12;
            DTPField4To.Visible = false;
            // 
            // DTPField4From
            // 
            DTPField4From.Location = new Point(391, 0);
            DTPField4From.Name = "DTPField4From";
            DTPField4From.Size = new Size(47, 23);
            DTPField4From.TabIndex = 11;
            DTPField4From.Visible = false;
            // 
            // NUDField4
            // 
            NUDField4.Location = new Point(275, 4);
            NUDField4.Name = "NUDField4";
            NUDField4.Size = new Size(72, 23);
            NUDField4.TabIndex = 10;
            NUDField4.Visible = false;
            // 
            // TXTField4
            // 
            TXTField4.Location = new Point(271, 3);
            TXTField4.Name = "TXTField4";
            TXTField4.Size = new Size(106, 23);
            TXTField4.TabIndex = 9;
            TXTField4.Visible = false;
            // 
            // LBLField4
            // 
            LBLField4.AutoSize = true;
            LBLField4.Location = new Point(4, 8);
            LBLField4.Name = "LBLField4";
            LBLField4.Size = new Size(0, 15);
            LBLField4.TabIndex = 7;
            // 
            // CHKField4
            // 
            CHKField4.AutoSize = true;
            CHKField4.Location = new Point(103, 10);
            CHKField4.Name = "CHKField4";
            CHKField4.Size = new Size(15, 14);
            CHKField4.TabIndex = 6;
            CHKField4.UseVisualStyleBackColor = true;
            CHKField4.Visible = false;
            // 
            // CMBField4Comparison
            // 
            CMBField4Comparison.FormattingEnabled = true;
            CMBField4Comparison.Items.AddRange(new object[] { "=", "<", ">", "<>", "LIKE" });
            CMBField4Comparison.Location = new Point(209, 3);
            CMBField4Comparison.Name = "CMBField4Comparison";
            CMBField4Comparison.Size = new Size(48, 23);
            CMBField4Comparison.TabIndex = 2;
            // 
            // PANField2
            // 
            PANField2.BorderStyle = BorderStyle.FixedSingle;
            PANField2.Controls.Add(DTPField2To);
            PANField2.Controls.Add(DTPField2From);
            PANField2.Controls.Add(NUDField2);
            PANField2.Controls.Add(TXTField2);
            PANField2.Controls.Add(LBLField2);
            PANField2.Controls.Add(CHKField2);
            PANField2.Controls.Add(CMBField2Comparison);
            PANField2.Enabled = false;
            PANField2.Location = new Point(45, 51);
            PANField2.Name = "PANField2";
            PANField2.Size = new Size(450, 35);
            PANField2.TabIndex = 7;
            // 
            // DTPField2To
            // 
            DTPField2To.Location = new Point(177, 4);
            DTPField2To.Name = "DTPField2To";
            DTPField2To.Size = new Size(47, 23);
            DTPField2To.TabIndex = 12;
            DTPField2To.Visible = false;
            // 
            // DTPField2From
            // 
            DTPField2From.Location = new Point(391, 3);
            DTPField2From.Name = "DTPField2From";
            DTPField2From.Size = new Size(47, 23);
            DTPField2From.TabIndex = 11;
            DTPField2From.Visible = false;
            // 
            // NUDField2
            // 
            NUDField2.Location = new Point(275, 7);
            NUDField2.Name = "NUDField2";
            NUDField2.Size = new Size(72, 23);
            NUDField2.TabIndex = 10;
            NUDField2.Visible = false;
            // 
            // TXTField2
            // 
            TXTField2.Location = new Point(271, 6);
            TXTField2.Name = "TXTField2";
            TXTField2.Size = new Size(106, 23);
            TXTField2.TabIndex = 9;
            TXTField2.Visible = false;
            // 
            // LBLField2
            // 
            LBLField2.AutoSize = true;
            LBLField2.Location = new Point(6, 8);
            LBLField2.Name = "LBLField2";
            LBLField2.Size = new Size(0, 15);
            LBLField2.TabIndex = 7;
            // 
            // CHKField2
            // 
            CHKField2.AutoSize = true;
            CHKField2.Location = new Point(105, 10);
            CHKField2.Name = "CHKField2";
            CHKField2.Size = new Size(15, 14);
            CHKField2.TabIndex = 6;
            CHKField2.UseVisualStyleBackColor = true;
            CHKField2.Visible = false;
            // 
            // CMBField2Comparison
            // 
            CMBField2Comparison.FormattingEnabled = true;
            CMBField2Comparison.Items.AddRange(new object[] { "=", "<", ">", "<>", "LIKE" });
            CMBField2Comparison.Location = new Point(209, 7);
            CMBField2Comparison.Name = "CMBField2Comparison";
            CMBField2Comparison.Size = new Size(48, 23);
            CMBField2Comparison.TabIndex = 3;
            // 
            // PANField3
            // 
            PANField3.BorderStyle = BorderStyle.FixedSingle;
            PANField3.Controls.Add(DTPField3o);
            PANField3.Controls.Add(DTPField3From);
            PANField3.Controls.Add(NUDField3);
            PANField3.Controls.Add(TXTField3);
            PANField3.Controls.Add(LBLField3);
            PANField3.Controls.Add(CHKField3);
            PANField3.Controls.Add(CMBField3Comparison);
            PANField3.Enabled = false;
            PANField3.Location = new Point(45, 92);
            PANField3.Name = "PANField3";
            PANField3.Size = new Size(450, 35);
            PANField3.TabIndex = 8;
            // 
            // DTPField3o
            // 
            DTPField3o.Location = new Point(156, 2);
            DTPField3o.Name = "DTPField3o";
            DTPField3o.Size = new Size(47, 23);
            DTPField3o.TabIndex = 12;
            DTPField3o.Visible = false;
            // 
            // DTPField3From
            // 
            DTPField3From.Location = new Point(396, 4);
            DTPField3From.Name = "DTPField3From";
            DTPField3From.Size = new Size(47, 23);
            DTPField3From.TabIndex = 11;
            DTPField3From.Visible = false;
            // 
            // NUDField3
            // 
            NUDField3.Location = new Point(280, 8);
            NUDField3.Name = "NUDField3";
            NUDField3.Size = new Size(72, 23);
            NUDField3.TabIndex = 10;
            NUDField3.Visible = false;
            // 
            // TXTField3
            // 
            TXTField3.Location = new Point(276, 7);
            TXTField3.Name = "TXTField3";
            TXTField3.Size = new Size(106, 23);
            TXTField3.TabIndex = 9;
            TXTField3.Visible = false;
            // 
            // LBLField3
            // 
            LBLField3.AutoSize = true;
            LBLField3.Location = new Point(6, 8);
            LBLField3.Name = "LBLField3";
            LBLField3.Size = new Size(0, 15);
            LBLField3.TabIndex = 7;
            // 
            // CHKField3
            // 
            CHKField3.AutoSize = true;
            CHKField3.Location = new Point(105, 10);
            CHKField3.Name = "CHKField3";
            CHKField3.Size = new Size(15, 14);
            CHKField3.TabIndex = 6;
            CHKField3.UseVisualStyleBackColor = true;
            CHKField3.Visible = false;
            // 
            // CMBField3Comparison
            // 
            CMBField3Comparison.FormattingEnabled = true;
            CMBField3Comparison.Items.AddRange(new object[] { "=", "<", ">", "<>", "LIKE" });
            CMBField3Comparison.Location = new Point(209, 3);
            CMBField3Comparison.Name = "CMBField3Comparison";
            CMBField3Comparison.Size = new Size(48, 23);
            CMBField3Comparison.TabIndex = 2;
            // 
            // PANField1
            // 
            PANField1.BorderStyle = BorderStyle.FixedSingle;
            PANField1.Controls.Add(DTPField1To);
            PANField1.Controls.Add(DTPField1From);
            PANField1.Controls.Add(NUDField1);
            PANField1.Controls.Add(TXTField1);
            PANField1.Controls.Add(LBLField1);
            PANField1.Controls.Add(CHKField1);
            PANField1.Controls.Add(CMBField1Comparison);
            PANField1.Enabled = false;
            PANField1.Location = new Point(45, 10);
            PANField1.Name = "PANField1";
            PANField1.Size = new Size(450, 35);
            PANField1.TabIndex = 6;
            // 
            // DTPField1To
            // 
            DTPField1To.Location = new Point(177, 4);
            DTPField1To.Name = "DTPField1To";
            DTPField1To.Size = new Size(47, 23);
            DTPField1To.TabIndex = 9;
            DTPField1To.Visible = false;
            // 
            // DTPField1From
            // 
            DTPField1From.Location = new Point(392, 0);
            DTPField1From.Name = "DTPField1From";
            DTPField1From.Size = new Size(47, 23);
            DTPField1From.TabIndex = 8;
            DTPField1From.Visible = false;
            // 
            // NUDField1
            // 
            NUDField1.Location = new Point(276, 4);
            NUDField1.Name = "NUDField1";
            NUDField1.Size = new Size(72, 23);
            NUDField1.TabIndex = 7;
            NUDField1.Visible = false;
            // 
            // TXTField1
            // 
            TXTField1.Location = new Point(272, 3);
            TXTField1.Name = "TXTField1";
            TXTField1.Size = new Size(106, 23);
            TXTField1.TabIndex = 6;
            TXTField1.Visible = false;
            // 
            // LBLField1
            // 
            LBLField1.AutoSize = true;
            LBLField1.Location = new Point(6, 8);
            LBLField1.Name = "LBLField1";
            LBLField1.Size = new Size(0, 15);
            LBLField1.TabIndex = 5;
            // 
            // CHKField1
            // 
            CHKField1.AutoSize = true;
            CHKField1.Location = new Point(105, 10);
            CHKField1.Name = "CHKField1";
            CHKField1.Size = new Size(15, 14);
            CHKField1.TabIndex = 4;
            CHKField1.UseVisualStyleBackColor = true;
            CHKField1.Visible = false;
            // 
            // CMBField1Comparison
            // 
            CMBField1Comparison.FormattingEnabled = true;
            CMBField1Comparison.Items.AddRange(new object[] { "=", "<", ">", "<>", "LIKE" });
            CMBField1Comparison.Location = new Point(209, 7);
            CMBField1Comparison.Name = "CMBField1Comparison";
            CMBField1Comparison.Size = new Size(48, 23);
            CMBField1Comparison.TabIndex = 3;
            // 
            // CHKPanel6
            // 
            CHKPanel6.AutoSize = true;
            CHKPanel6.Location = new Point(17, 225);
            CHKPanel6.Name = "CHKPanel6";
            CHKPanel6.Size = new Size(15, 14);
            CHKPanel6.TabIndex = 5;
            CHKPanel6.UseVisualStyleBackColor = true;
            // 
            // CHKPanel5
            // 
            CHKPanel5.AutoSize = true;
            CHKPanel5.Location = new Point(17, 183);
            CHKPanel5.Name = "CHKPanel5";
            CHKPanel5.Size = new Size(15, 14);
            CHKPanel5.TabIndex = 4;
            CHKPanel5.UseVisualStyleBackColor = true;
            // 
            // CHKPanel4
            // 
            CHKPanel4.AutoSize = true;
            CHKPanel4.Location = new Point(17, 144);
            CHKPanel4.Name = "CHKPanel4";
            CHKPanel4.Size = new Size(15, 14);
            CHKPanel4.TabIndex = 3;
            CHKPanel4.UseVisualStyleBackColor = true;
            // 
            // CHKPanel3
            // 
            CHKPanel3.AutoSize = true;
            CHKPanel3.Location = new Point(17, 99);
            CHKPanel3.Name = "CHKPanel3";
            CHKPanel3.Size = new Size(15, 14);
            CHKPanel3.TabIndex = 2;
            CHKPanel3.UseVisualStyleBackColor = true;
            // 
            // CHKPanel2
            // 
            CHKPanel2.AutoSize = true;
            CHKPanel2.Location = new Point(17, 61);
            CHKPanel2.Name = "CHKPanel2";
            CHKPanel2.Size = new Size(15, 14);
            CHKPanel2.TabIndex = 1;
            CHKPanel2.UseVisualStyleBackColor = true;
            // 
            // CHKPanel1
            // 
            CHKPanel1.AutoSize = true;
            CHKPanel1.Location = new Point(17, 20);
            CHKPanel1.Name = "CHKPanel1";
            CHKPanel1.Size = new Size(15, 14);
            CHKPanel1.TabIndex = 0;
            CHKPanel1.UseVisualStyleBackColor = true;
            // 
            // DGVResults
            // 
            DGVResults.AllowUserToAddRows = false;
            DGVResults.AllowUserToDeleteRows = false;
            DGVResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
            DGVResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGVResults.EditMode = DataGridViewEditMode.EditProgrammatically;
            DGVResults.Enabled = false;
            DGVResults.Location = new Point(6, 332);
            DGVResults.Name = "DGVResults";
            DGVResults.ReadOnly = true;
            DGVResults.ShowEditingIcon = false;
            DGVResults.ShowRowErrors = false;
            DGVResults.Size = new Size(750, 294);
            DGVResults.TabIndex = 14;
            DGVResults.DoubleClick += DGVResults_DoubleClick;
            // 
            // frmFind
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = BTNClose;
            ClientSize = new Size(766, 634);
            Controls.Add(DGVResults);
            Controls.Add(PANFields);
            Controls.Add(BTNFind);
            Controls.Add(BTNClose);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmFind";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Find";
            TopMost = true;
            Load += Form_Find_Load;
            Paint += frmFind_Paint;
            PANFields.ResumeLayout(false);
            PANFields.PerformLayout();
            PANField6.ResumeLayout(false);
            PANField6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NUDField6).EndInit();
            PANField5.ResumeLayout(false);
            PANField5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NUDField5).EndInit();
            PANField4.ResumeLayout(false);
            PANField4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NUDField4).EndInit();
            PANField2.ResumeLayout(false);
            PANField2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NUDField2).EndInit();
            PANField3.ResumeLayout(false);
            PANField3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NUDField3).EndInit();
            PANField1.ResumeLayout(false);
            PANField1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NUDField1).EndInit();
            ((System.ComponentModel.ISupportInitialize)DGVResults).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button BTNClose;
        private Button BTNFind;
        private Panel PANFields;
        private CheckBox CHKPanel6;
        private CheckBox CHKPanel5;
        private CheckBox CHKPanel4;
        private CheckBox CHKPanel3;
        private CheckBox CHKPanel2;
        private CheckBox CHKPanel1;
        private Panel PANField1;
        private Panel PANField2;
        private Panel PANField6;
        private ComboBox CMBField6Comparison;
        private Panel PANField5;
        private ComboBox CMBField5Comparison;
        private Panel PANField4;
        private ComboBox CMBField4Comparison;
        private Panel PANField3;
        private ComboBox CMBField3Comparison;
        private ComboBox CMBField2Comparison;
        private ComboBox CMBField1Comparison;
        private DataGridView DGVResults;
        private CheckBox CHKField1;
        private Label LBLField6;
        private CheckBox CHKField6;
        private Label LBLField5;
        private CheckBox CHKField5;
        private Label LBLField4;
        private CheckBox CHKField4;
        private DateTimePicker DTPField2From;
        private NumericUpDown NUDField2;
        private TextBox TXTField2;
        private Label LBLField2;
        private CheckBox CHKField2;
        private DateTimePicker DTPField3From;
        private NumericUpDown NUDField3;
        private TextBox TXTField3;
        private Label LBLField3;
        private CheckBox CHKField3;
        private DateTimePicker DTPField1From;
        private NumericUpDown NUDField1;
        private TextBox TXTField1;
        private Label LBLField1;
        private DateTimePicker DTPField6From;
        private NumericUpDown NUDField6;
        private TextBox TXTField6;
        private DateTimePicker DTPField5From;
        private NumericUpDown NUDField5;
        private TextBox TXTField5;
        private DateTimePicker DTPField4From;
        private NumericUpDown NUDField4;
        private TextBox TXTField4;
        private DateTimePicker DTPField6To;
        private DateTimePicker DTPField5To;
        private DateTimePicker DTPField4To;
        private DateTimePicker DTPField2To;
        private DateTimePicker DTPField3o;
        private DateTimePicker DTPField1To;
    }
}