using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using RogStock2025.Screens;

namespace RogStock2025.Screens
{
    public partial class frmMain : Form
    {
        //used when opening forms
        ToolStripMenuItem MNUTemp;

        struct typPassword
        {
            public List<char> aryContents;
            public List<int> aryOrder;
        }
        public frmMain()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection SQLConn = new SqlConnection(Modules.clsData.CNST_STR_ODBC);
            SqlCommand SQLCmd;
            typPassword typTemp;
            char chrTemp;

            typTemp.aryContents = new List<char>();
            typTemp.aryOrder = new List<int>();

            typTemp.aryOrder.Add(4);
            typTemp.aryOrder.Add(3);
            typTemp.aryOrder.Add(2);
            typTemp.aryOrder.Add(1);

            chrTemp = Convert.ToChar("A");
            typTemp.aryContents.Add(chrTemp);
            chrTemp = Convert.ToChar("B");
            typTemp.aryContents.Add(chrTemp);
            chrTemp = Convert.ToChar("C");
            typTemp.aryContents.Add(chrTemp);
            chrTemp = Convert.ToChar("D");
            typTemp.aryContents.Add(chrTemp);

            SQLCmd = SQLConn.CreateCommand();
            SQLCmd.CommandType = CommandType.Text;
       //     SQLCmd.CommandText = "UPDATE Login SET LOG_Test =" + Convert.to typTemp + " WHERE LOG_User = 'test'";
            SQLConn.Open();
            SQLCmd.ExecuteNonQuery();

            SQLConn.Close();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection SQLConn = new SqlConnection(Modules.clsData.CNST_STR_ODBC);
            SqlCommand SQLCmd;
            SqlDataReader SQLRead;
            string strTemp = "";
            bool blnOk = false;

            SQLConn.Open();
            SQLCmd = SQLConn.CreateCommand();
            SQLCmd.CommandText = "SELECT * FROM Login WHERE LOG_User ='test'";
            SQLCmd.CommandType = CommandType.Text;
            SQLRead = SQLCmd.ExecuteReader();

        
        }
        
        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
           Modules.clsData.DeleteCurrentLoginRecord();
        }

        private void MNUStockDescription_Click(object sender, EventArgs e)
        {
         
        }


        //menu item handlers
        private void MNUStockItems_Click(object sender, EventArgs e)
        {
            MNUTemp = (ToolStripMenuItem)sender;
            Modules.clsView.OpenForm(MNUTemp.Text);
        }

        private void MNUStockLocation_Click(object sender, EventArgs e)
        {
            MNUTemp = (ToolStripMenuItem)sender;
            Modules.clsView.OpenForm(MNUTemp.Text);
        }

        private void MNUadjustQuantityToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MNUTemp = (ToolStripMenuItem)sender;
            Modules.clsView.OpenForm(MNUTemp.Text);
        }

        private void MNUStockLot_Click(object sender, EventArgs e)
        {
            MNUTemp = (ToolStripMenuItem)sender;
            Modules.clsView.OpenForm(MNUTemp.Text);
        }

        private void MNUStockProductFamilies_Click(object sender, EventArgs e)
        {
            MNUTemp = (ToolStripMenuItem)sender;
            Modules.clsView.OpenForm(MNUTemp.Text);
        }

        private void MNUUOMMaintenance_Click(object sender, EventArgs e)
        {
            MNUTemp = (ToolStripMenuItem)sender;
            Modules.clsView.OpenForm(MNUTemp.Text);
        }

        private void MNUUseStock_Click(object sender, EventArgs e)
        {
            MNUTemp = (ToolStripMenuItem)sender;
            Modules.clsView.OpenForm(MNUTemp.Text);
        }

        private void MNUkRenameLocation_Click(object sender, EventArgs e)
        {
            MNUTemp = (ToolStripMenuItem)sender;
            Modules.clsView.OpenForm(MNUTemp.Text);
        }

        private void MNUProudctFamilyMassReplace_Click(object sender, EventArgs e)
        {
            MNUTemp = (ToolStripMenuItem)sender;
            Modules.clsView.OpenForm(MNUTemp.Text);
        }

        private void MNUUOMMassReplace_Click(object sender, EventArgs e)
        {
            MNUTemp = (ToolStripMenuItem)sender;
            Modules.clsView.OpenForm(MNUTemp.Text);
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            frmLogin frmTemp;

            //open login screen
            frmTemp = new frmLogin();
            frmTemp.ShowDialog();
        }
        //class end
    }
}
