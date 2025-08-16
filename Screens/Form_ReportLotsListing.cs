using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
//using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RogStock2025.Screens
{
    public partial class frmReportLots: Form
    {
        /*
              Created 10/03/2025 By Roger Williams

              "prints" the report based on filter criteria


         */
        bool blnShow = true;
        //data table vars
        SqlConnection SQLConn;
        SqlCommand SQLCmd = new SqlCommand();
        SqlDataAdapter DADLot;
        DataSet DSTLot;
        Pen penTemp;

        public frmReportLots()
        {
            InitializeComponent();
        }

        private void BTNShow_Click(object sender, EventArgs e)
        {
            /*
              Created 10/03/2025 By Roger Williams

              Sets datasource for report sets the main report datasource based on filter criteria

            */

            ReportDataSource RDSReportDataSource = new ReportDataSource();


            try
            {
                SQLCmd.Connection = SQLConn;
                //get Lotation data
                DSTLot = new DataSet();

                //check for filter options
                if (this.CHKALLItems.Checked)
                {
                    //check if filtering item ID
                    SQLCmd.CommandText = "SELECT * FROM " + Modules.clsTables.CNST_STR_STOCK_LOT;
                }
                else
                {
                    SQLCmd.CommandText = "SELECT * FROM " + Modules.clsTables.CNST_STR_STOCK_LOT + " WHERE LOT_ItemID = '" + this.CMBSTKI_ItemID.Text + "'";
                }


                if (this.CHKAllLots.Checked == false)
                {
                    if (SQLCmd.CommandText.Contains("WHERE"))
                    {
                        SQLCmd.CommandText += " AND LOT_ID = " + this.CMBLOT_ID.Text;
                    }
                    else
                    {
                        SQLCmd.CommandText += " WHERE LOT_ID = " + this.CMBLOT_ID.Text;
                    }
                }

                SQLCmd.CommandText += ";";

                //set report path
                this.RPTLots.LocalReport.ReportPath = Modules.clsData.CNST_STR_REPORT_LOTS;

                this.DADLot = new SqlDataAdapter(SQLCmd);
                this.DADLot.Fill(DSTLot, Modules.clsTables.CNST_STR_STOCK_LOT);

                //cehck if records to print
                if (this.DSTLot.Tables[Modules.clsTables.CNST_STR_STOCK_LOT].Rows.Count != 0)
                { 
                    //main report datasource
                    RDSReportDataSource.Name = "DataSet1";
                    RDSReportDataSource.Value = DSTLot.Tables[Modules.clsTables.CNST_STR_STOCK_LOT];

                    this.RPTLots.LocalReport.DataSources.Clear();
                    this.RPTLots.LocalReport.DataSources.Add(RDSReportDataSource);
                    this.RPTLots.RefreshReport();
                    this.RPTLots.Enabled = true;
                }
                else
                {
                    MessageBox.Show("No Records Found!", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error Cannot Retrieve Data!", "Report Failed", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }

        }

        private void BTNClose_Click(object sender, EventArgs e)
        {
            /*
                  Created 10/03/2025 By Roger Williams

                  "prints" the report based on filter criteria


             */
            Modules.clsView.RemoveFromOpenForms(this.Text);
            this.Close();
        }

        private void frmReportLots_Load(object sender, EventArgs e)
        {
            /*
               Created 10/03/2025 By Roger Williams

               If no Lot closes form!
               Else populates comboboxes and opens sql connection

             */
            if (Modules.clsData.CheckForStockItems())
            {
                try
                {
                    SQLConn = new SqlConnection(Modules.clsData.CNST_STR_ODBC);
                    SQLConn.Open();
                    Modules.clsData.PopulateComboBoxes(this.CMBLOT_ID, Modules.clsTables.CNST_STR_STOCK_LOT, "", "", "", "", "", false);
                    Modules.clsData.PopulateComboBoxes(this.CMBSTKI_ItemID, Modules.clsTables.CNST_STR_STOCK_ITEMS, "", "", "", "", "", false);
                    this.LocationChanged += Modules.clsView.FormLocationChanged;
                    penTemp = new Pen(Color.Black, 1);
                    penTemp.Color = Color.Black;
                    //apply system theme
                    Modules.clsView.SetTheme(this, null);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Error Cannot Retrieve Data!", "Report Failed", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    blnShow = false;
                }
            }
        }

        private void CMBSTKI_ItemID_Leave(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams

                   If typed value in list enable form

            */
            if (Modules.clsView.ValueInCombobox(this.CMBSTKI_ItemID, this.CMBSTKI_ItemID.Text))
            {
                this.CHKALLItems.Checked = false;
            }
        }



        private void CMBLOT_ID_Leave(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams

                   If typed value in list enable form

            */
            if (Modules.clsView.ValueInCombobox(this.CMBLOT_ID, this.CMBLOT_ID.Text))
            {
                this.CHKAllLots.Checked = false;
            }
        }

        private void CMBLOT_ID_SelectedValueChanged(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            if (Modules.clsView.ValueInCombobox(this.CMBLOT_ID, this.CMBLOT_ID.Text))
            {
                this.CHKAllLots.Checked = false;
            }
        }

        private void CMBSTKI_ItemID_SelectedValueChanged(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            if (Modules.clsView.ValueInCombobox(this.CMBSTKI_ItemID, this.CMBSTKI_ItemID.Text))
            {
                this.CHKALLItems.Checked = false;
            }
        }

        private void CHKALLItems_CheckedChanged(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            if (this.CHKALLItems.Checked)
            {
                this.CMBSTKI_ItemID.Text = string.Empty;;
            }
        }

        private void CHKAllLots_CheckedChanged(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            if (this.CHKAllLots.Checked)
            {
                this.CMBLOT_ID.Text = string.Empty;;
            }
        }

        private void frmReportLots_Paint(object sender, PaintEventArgs e)
        {
            /*
              Created 5/03/2025 By Roger Williams

              Draws line across screen

            */

            //draw line
            e.Graphics.DrawLine(penTemp, 0, 108, this.Width, 108);
        }
    }
}
