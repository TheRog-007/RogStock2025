using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RogStock2025.Screens
{
    public partial class frmReportLocations : Form
    {


        /*
              Created 10/03/2025 By Roger Williams

              "prints" the report based on filter criteria


         */

        bool blnShow = true;
        //data table vars
        SqlConnection SQLConn;
        SqlCommand SQLCmd = new SqlCommand();
        SqlDataAdapter DADLoc;
        DataSet DSTLoc;
        Pen penTemp;

        public frmReportLocations()
        {
            InitializeComponent();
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

        private void CHKAllLocations_CheckedChanged(object sender, EventArgs e)
        {
            /*
                  Created 10/03/2025 By Roger Williams



             */
            if (this.CHKAllLocations.Checked)
            {
                this.CMBLOC_Location.Text = string.Empty;;
            }
        }

        private void CMBSTKI_ItemID_Leave(object sender, EventArgs e)
        {
            /*
                  Created 10/03/2025 By Roger Williams

                  Checks if typed value in list

             */
            if (Modules.clsView.ValueInCombobox(this.CMBSTKI_ItemID, this.CMBSTKI_ItemID.Text))
            {
                this.CHKALLItems.Checked = false;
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

        private void CMBLOC_Location_Leave(object sender, EventArgs e)
        {
            /*
                  Created 10/03/2025 By Roger Williams

                  Check if typed value in list

             */
            if (Modules.clsView.ValueInCombobox(this.CMBLOC_Location, this.CMBLOC_Location.Text))
            {
                this.CHKAllLocations.Checked = false;
            }
        }

        private void CMBLOC_Location_SelectedValueChanged(object sender, EventArgs e)
        {
            /*
                  Created 10/03/2025 By Roger Williams



             */
            if (Modules.clsView.ValueInCombobox(this.CMBLOC_Location, this.CMBLOC_Location.Text))
            {
                this.CHKAllLocations.Checked = false;
            }
        }

        private void frmReportLocations_Load(object sender, EventArgs e)
        {
            /*
              Created 10/03/2025 By Roger Williams

              If no locations closes form!
              Else populates comboboxes and opens sql connection

            */
            if (Modules.clsData.CheckForLocations())
            {
                try
                {
                    SQLConn = new SqlConnection(Modules.clsData.CNST_STR_ODBC);
                    SQLConn.Open();
                    Modules.clsData.PopulateComboBoxes(this.CMBLOC_Location, Modules.clsTables.CNST_STR_STOCK_LOC, "", "", "", "", "", false);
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


        private void frmReportLocations_Paint(object sender, PaintEventArgs e)
        {
            /*
              Created 5/03/2025 By Roger Williams

              Draws line across screen

            */

            //draw line
             e.Graphics.DrawLine(penTemp, 0, 108, this.Width, 108);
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
                //get location data
                DSTLoc = new DataSet();

                //check for filter options
                if (this.CHKALLItems.Checked)
                {
                    //check if filtering item ID
                    SQLCmd.CommandText = "SELECT * FROM " + Modules.clsTables.CNST_STR_STOCK_LOC;
                }
                else
                {
                    SQLCmd.CommandText = "SELECT * FROM " + Modules.clsTables.CNST_STR_STOCK_LOC + " WHERE LOC_ItemID = '" + this.CMBSTKI_ItemID.Text + "'";
                }


                if (this.CHKAllLocations.Checked == false)
                {
                        if (SQLCmd.CommandText.Contains("WHERE"))
                        {
                            SQLCmd.CommandText += " AND LOC_Location = '" + this.CMBLOC_Location.Text + "'";
                        }
                        else
                        {
                        SQLCmd.CommandText += " WHERE LOC_Location = '" + this.CMBLOC_Location.Text + "'";
                        }
                }

                SQLCmd.CommandText += ";";

                //set report path
                this.RPTLocations.LocalReport.ReportPath = Modules.clsData.CNST_STR_REPORT_LOCATIONS;

                DADLoc = new SqlDataAdapter(SQLCmd);
                DADLoc.Fill(DSTLoc, Modules.clsTables.CNST_STR_STOCK_LOC);

                if (DSTLoc.Tables[Modules.clsTables.CNST_STR_STOCK_LOC].Rows.Count != 0) 
                {
                      //main report datasource
                    RDSReportDataSource.Name = "DataSet1";
                    RDSReportDataSource.Value = DSTLoc.Tables[Modules.clsTables.CNST_STR_STOCK_LOC];

                    this.RPTLocations.LocalReport.DataSources.Clear();
                    this.RPTLocations.LocalReport.DataSources.Add(RDSReportDataSource);
                    this.RPTLocations.RefreshReport();
                    this.RPTLocations.Enabled = true;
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



             */
            Modules.clsView.RemoveFromOpenForms(this.Text);
            this.Close();
        }
    }
}
