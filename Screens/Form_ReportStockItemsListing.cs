using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RogStock2025.Screens
{
    public partial class frmReportStockItems: Form
    {
        /*
              Created 12/03/2025 By Roger Williams

              Uses one unbound comboboxes!

              Manually configures report datasource based on filter criteria


         */

        Pen penTemp;
        bool blnShow = true;
        bool blnOk = true;
        //data table vars
        SqlConnection SQLConn;
        SqlCommand SQLCmd = new SqlCommand();
        SqlDataAdapter DADItems;
        DataSet DSTItems;
        SqlDataAdapter DADMedia;
        DataSet DSTMedia;

        public frmReportStockItems()
        {
            InitializeComponent();
        }

        private void SubReportEventHandler(object sender, SubreportProcessingEventArgs e)
        {
            /*
                   Created 12/03/2025 By Roger Williams

                   This event is called by EACH subreport record
                   Sets the datasource

                   Note: By default report dataset is set to DataSet1 in report designer

            */
            ReportDataSource RDSReportDataSource = new ReportDataSource();
            // Must match the DataSource in the RDL
            RDSReportDataSource.Name = "DataSet1";
            RDSReportDataSource.Value = DSTMedia.Tables["DataSet1"];
            e.DataSources.Add(RDSReportDataSource);
        }

        private void EnableSelection(string strWhat)
        {
            /*
              Created 12/03/2025 By Roger Williams

              Used by radio buttons to enable filter options
              Disables all the others

            */


            //disable all
            this.PANNoFilter.Enabled = false;
            this.PANLocLot.Enabled = false;
            this.PANProdFam.Enabled = false;
            this.PANUOM.Enabled = false;

            switch (strWhat)
            {
                case "nofilter":
                    this.PANNoFilter.Enabled = true;
                    break;
                case "uom":
                    this.PANUOM.Enabled = true;
                    break;
                case "prodfam":
                    this.PANProdFam.Enabled = true;
                    break;
                case "loclot":
                    this.PANLocLot.Enabled = true;
                    break;
            }

        }

        private void CustomLeave(object sender, EventArgs e)
        {
            /*
                   Created 12/03/2025 By Roger Williams

                   Event handler for ALL comboboxes makes sure entries not in list
                   are not accepted
                   If ok sets "ALL" checkbox to false

            */
            ComboBox CMBTemp;

            //data already exists as limited to list values
            CMBTemp = (ComboBox)sender;
            //if in list
            if (Modules.clsView.ValueInCombobox(CMBTemp,CMBTemp.Text))
            {
               switch (CMBTemp.Name)
                {
                    case "CMBSTKI_ItemID":
                        this.CHKNoFilter.Checked = false;
                        break;
                    case "CMBSTKU_Desc":
                        this.CHKUOM.Checked = false;
                        break;
                    case "CMBSTKP_ProductFamily":
                        this.CHKProdFam.Checked = false;
                        break;
                    case "CMBSTKI_ItemIDLocLot":
                        this.CHKLocLotAllItemID.Checked = false;
                        break;
                }
            }

        }
        private void BTNShow_Click(object sender, EventArgs e)
        {
            /*
              Created 10/03/2025 By Roger Williams

              Sets datasource for report IF no filter configures the media sub report
              Else just sets the main report datasource based on filter criteria

            */
            ReportDataSource RDSReportDataSource = new ReportDataSource();


            try
            {
                SQLCmd.Connection = SQLConn;
                //get location data
                DSTItems = new DataSet();
                int intBool = 0;

                //check for filter options
                if (this.PANNoFilter.Enabled)
                {
                    //show items no other filter

                    //check if filtering item ID
                    if (this.CHKNoFilter.Checked)
                    {
                        SQLCmd.CommandText = Modules.clsTables.CNST_STR_SELECT_STOCK_ITEMS;
                    }
                    else
                    {
                        SQLCmd.CommandText = "SELECT * FROM " + Modules.clsTables.CNST_STR_STOCK_ITEMS + " WHERE STKI_ItemID = '" + this.CMBSTKI_ItemID.Text + "';";
                    }

                    //set report path
                    this.RPTItems.LocalReport.ReportPath = Modules.clsData.CNST_STR_REPORT_STOCKITEMS_NOFILTER;
                }

                if (this.PANUOM.Enabled)
                {
                    //show items no other filter
                    //check if filtering item ID
                    if (this.CHKUOM.Checked)
                    {
                        SQLCmd.CommandText = Modules.clsTables.CNST_STR_SELECT_STOCK_ITEMS;
                    }
                    else
                    {
                        SQLCmd.CommandText = "SELECT * FROM " + Modules.clsTables.CNST_STR_STOCK_ITEMS + " WHERE STKI_UOM = '" + this.CMBSTKU_Desc.Text + "';";
                    }

                    //set report path
                    this.RPTItems.LocalReport.ReportPath = Modules.clsData.CNST_STR_REPORT_STOCKITEMS_UOM;
                }

                if (this.PANProdFam.Enabled)
                {
                    //show items no other filter
                    //check if filtering item ID
                    if (this.CHKProdFam.Checked)
                    {
                        SQLCmd.CommandText = Modules.clsTables.CNST_STR_SELECT_STOCK_ITEMS;
                    }
                    else
                    {
                        SQLCmd.CommandText = "SELECT * FROM " + Modules.clsTables.CNST_STR_STOCK_ITEMS + " WHERE STKI_ProductFamily = '" + this.CMBSTKP_ProductFamily.Text + "';";
                    }

                    //set report path
                    this.RPTItems.LocalReport.ReportPath = Modules.clsData.CNST_STR_REPORT_STOCKITEMS_PRODUCTFAMILY;
                }

                if (this.PANLocLot.Enabled)
                {
                    //show items no other filter

                    /*
                       More complex filtering:
                       
                       - Item ID and/or
                       - loc/lot tracked
                    */

                    intBool = this.CHKLocLot.Checked == true ? 1 : 0;

                    //check if filtering item ID
                    if (this.CHKLocLotAllItemID.Checked)
                    {
                        SQLCmd.CommandText = "SELECT * FROM " + Modules.clsTables.CNST_STR_STOCK_ITEMS;
                    }
                    else
                    {
                        SQLCmd.CommandText = "SELECT * FROM " + Modules.clsTables.CNST_STR_STOCK_ITEMS + " WHERE STKI_ItemID = '" + this.CMBSTKI_ItemIDLocLot.Text + "'";
                    }

                    if (this.CHKAllLocLot.Checked == false)
                    {
                        if (SQLCmd.CommandText.Contains("WHERE"))
                        {
                            SQLCmd.CommandText += " AND STKI_LocLot = " + intBool;
                        }
                        else
                        {
                            SQLCmd.CommandText += " WHERE STKI_LocLot = " + intBool;
                        }
                    }

                    SQLCmd.CommandText += ";";

                    //set report path
                    this.RPTItems.LocalReport.ReportPath = Modules.clsData.CNST_STR_REPORT_STOCKITEMS_LOCLOT;
                }

                DADItems = new SqlDataAdapter(SQLCmd);
                DADItems.Fill(DSTItems, Modules.clsTables.CNST_STR_STOCK_ITEMS);

                if (this.RBTNNoFilter.Checked)
                {
                    //sub report datasource
                    this.DSTMedia = new DataSet();
                    SQLCmd.CommandText = "SELECT * FROM " + Modules.clsTables.CNST_STR_STOCK_MEDIA + ";";
                    this.DADMedia = new SqlDataAdapter(SQLCmd);
                    this.DADMedia.Fill(DSTMedia, "DataSet1");
                    this.RPTItems.LocalReport.SubreportProcessing += new SubreportProcessingEventHandler(SubReportEventHandler);
                }

                if (DSTItems.Tables[Modules.clsTables.CNST_STR_STOCK_ITEMS].Rows.Count != 0)
                {
                    //main report datasource
                    RDSReportDataSource.Name = "DataSet1";
                    RDSReportDataSource.Value = DSTItems.Tables[Modules.clsTables.CNST_STR_STOCK_ITEMS];

                    this.RPTItems.LocalReport.DataSources.Clear();
                    this.RPTItems.LocalReport.DataSources.Add(RDSReportDataSource);
                    this.RPTItems.RefreshReport();
                    this.RPTItems.Enabled = true;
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

        private void frmReportStockItems_Load(object sender, EventArgs e)
        {
            /*
              Created 10/03/2025 By Roger Williams

              If no stock items closes form!
              Else populates comboboxes and sets combobox eventhandlers
              and opens sql connection

            */
            if (Modules.clsData.CheckForStockItems())
            {
                penTemp = new Pen(Color.Black, 1);
                penTemp.Color = Color.Black;


                try
                {
                    SQLConn = new SqlConnection(Modules.clsData.CNST_STR_ODBC);
                    SQLConn.Open();
                    Modules.clsData.PopulateComboBoxes(this.CMBSTKI_ItemID, Modules.clsTables.CNST_STR_STOCK_ITEMS, "", "", "", "", "", false);
                    Modules.clsData.PopulateComboBoxes(this.CMBSTKI_ItemIDLocLot, Modules.clsTables.CNST_STR_STOCK_ITEMS, "", "", "", "", "", false);
                    Modules.clsData.PopulateComboBoxes(this.CMBSTKU_Desc, Modules.clsTables.CNST_STR_STOCK_UOM, "", "", "", "", "", false);
                    Modules.clsData.PopulateComboBoxes(this.CMBSTKP_ProductFamily, Modules.clsTables.CNST_STR_STOCK_PRODUCTFAMILY, "", "", "", "", "", false);
                    //set event handlers
                    this.CMBSTKI_ItemID.Leave += CustomLeave;
                    this.CMBSTKI_ItemID.SelectedValueChanged += CustomLeave;
                    this.CMBSTKI_ItemIDLocLot.Leave += CustomLeave;
                    this.CMBSTKI_ItemIDLocLot.SelectedValueChanged += CustomLeave;
                    this.CMBSTKP_ProductFamily.Leave += CustomLeave;
                    this.CMBSTKP_ProductFamily.SelectedValueChanged += CustomLeave;
                    this.CMBSTKU_Desc.Leave += CustomLeave;
                    this.CMBSTKU_Desc.SelectedValueChanged += CustomLeave;
                    this.LocationChanged += Modules.clsView.FormLocationChanged;
                    //apply system theme
                    Modules.clsView.SetTheme(this, null);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Error Cannot Retrieve Data!", "Report Failed", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    blnShow = false;
                }
            }
            else
            {
                blnShow = false;
            }
        }

        private void frmReportStockItems_Paint(object sender, PaintEventArgs e)
        {
            /*
              Created 05/03/2025 By Roger Williams

              Draws line across screen

            */

            //draw line
           e.Graphics.DrawLine(penTemp, 0, 220, this.Width, 220);
        }

        private void frmReportStockItems_Shown(object sender, EventArgs e)
        {
            /*
              Created 10/03/2025 By Roger Williams

              If no stock items closes form!
     

            */
            if (blnShow == false)
            {
                MessageBox.Show("Cannot Continue No Stock Item Records Found", "load Failed!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                BTNClose_Click(sender, e);
            }
        }

        private void CMBSTKI_ItemID_Leave(object sender, EventArgs e)
        {
            /*
                   Created 12/03/2025 By Roger Williams

                   If typed value in list enable form

            */
            if (Modules.clsView.ValueInCombobox(this.CMBSTKI_ItemID, this.CMBSTKI_ItemID.Text))
            {
                this.CHKNoFilter.Checked = false;
            }

            blnOk = false;
        }

        private void CMBSTKI_ItemID_SelectedValueChanged(object sender, EventArgs e)
        {
            /*
                   Created 25/02/2025 By Roger Williams



            */
            this.CHKNoFilter.Checked = false;
            blnOk = true;
        }

        private void CHKAll_CheckedChanged(object sender, EventArgs e)
        {
            /*
                   Created 25/02/2025 By Roger Williams



            */
            if (this.CHKNoFilter.Checked)
            {
                this.CMBSTKI_ItemID.Text = string.Empty;;
            }
        }

        private void RBTNNoFilter_CheckedChanged(object sender, EventArgs e)
        {
            /*
                   Created 25/02/2025 By Roger Williams



            */
            EnableSelection("nofilter");
        }

        private void RBTNUOM_CheckedChanged(object sender, EventArgs e)
        {
            /*
                   Created 25/02/2025 By Roger Williams



            */
            EnableSelection("uom");
        }

        private void RBTNProdFam_CheckedChanged(object sender, EventArgs e)
        {
            /*
                   Created 25/02/2025 By Roger Williams



            */
            EnableSelection("prodfam");
        }

        private void RBTNLocLot_CheckedChanged(object sender, EventArgs e)
        {
            /*
                   Created 25/02/2025 By Roger Williams



            */
            EnableSelection("loclot");
        }

        private void CMBSTKI_ItemID_SelectedValueChanged_1(object sender, EventArgs e)
        {
            /*
                   Created 25/02/2025 By Roger Williams



            */
            if (Modules.clsView.ValueInCombobox(this.CMBSTKI_ItemID, this.CMBSTKI_ItemID.Text))
            {
                this.CHKNoFilter.Checked = false;
            }
        }

        private void CHKNoFilter_CheckedChanged(object sender, EventArgs e)
        {
            /*
                   Created 25/02/2025 By Roger Williams



            */
            if (this.CHKNoFilter.Checked)
            {
                this.CMBSTKI_ItemID.Text = string.Empty;;
            }
        }

        private void CHKUOM_CheckedChanged(object sender, EventArgs e)
        {
            /*
                   Created 25/02/2025 By Roger Williams



            */
            if (this.CHKUOM.Checked)
            {
                this.CMBSTKU_Desc.Text = string.Empty;;
            }
  
        }

        private void CHKProdFam_CheckedChanged(object sender, EventArgs e)
        {
            /*
                   Created 25/02/2025 By Roger Williams



            */
            if (this.CHKProdFam.Checked)
            {
                this.CMBSTKP_ProductFamily.Text = string.Empty;;
            }
   
        }

        private void CHKLocLotAllItemID_CheckedChanged(object sender, EventArgs e)
        {
            /*
                   Created 25/02/2025 By Roger Williams



            */
            if (this.CHKLocLotAllItemID.Checked)
            {
                this.CMBSTKI_ItemIDLocLot.Text = string.Empty;;
            }
    
        }

        private void CHKAllLocLot_CheckedChanged(object sender, EventArgs e)
        {
            /*
                   Created 25/02/2025 By Roger Williams



            */
            if (this.CHKLocLotAllItemID.Checked)
            {
                this.CHKLocLot.Checked = true;
            }
        }

        private void CMBSTKU_Desc_Leave(object sender, EventArgs e)
        {
            /*
                   Created 25/02/2025 By Roger Williams



            */
            if (Modules.clsView.ValueInCombobox(this.CMBSTKI_ItemID, this.CMBSTKI_ItemID.Text))
            {
                this.CHKUOM.Checked = false;
            }
        }

        private void CMBSTKP_ProductFamily_Leave(object sender, EventArgs e)
        {
            /*
                   Created 25/02/2025 By Roger Williams



            */
            if (Modules.clsView.ValueInCombobox(this.CMBSTKI_ItemID, this.CMBSTKI_ItemID.Text))
            {
                this.CHKProdFam.Checked = false;
            }
        }

        private void CMBSTKI_ItemIDLocLot_Leave(object sender, EventArgs e)
        {
            /*
                   Created 25/02/2025 By Roger Williams



            */
            if (Modules.clsView.ValueInCombobox(this.CMBSTKI_ItemID, this.CMBSTKI_ItemID.Text))
            {
                this.CHKLocLotAllItemID.Checked = false;
            }
        }

        private void CMBSTKU_Desc_SelectedValueChanged(object sender, EventArgs e)
        {
            /*
                   Created 25/02/2025 By Roger Williams



            */
            if (Modules.clsView.ValueInCombobox(this.CMBSTKI_ItemID, this.CMBSTKI_ItemID.Text))
            {
                this.CHKUOM.Checked = false;
            }
        }

        private void CMBSTKP_ProductFamily_SelectedValueChanged(object sender, EventArgs e)
        {
            /*
                   Created 25/02/2025 By Roger Williams



            */
            if (Modules.clsView.ValueInCombobox(this.CMBSTKI_ItemID, this.CMBSTKI_ItemID.Text))
            {
                this.CHKProdFam.Checked = false;
            }
        }

        private void CMBSTKI_ItemIDLocLot_SelectedValueChanged(object sender, EventArgs e)
        {
            /*
                   Created 25/02/2025 By Roger Williams



            */
            if (Modules.clsView.ValueInCombobox(this.CMBSTKI_ItemID, this.CMBSTKI_ItemID.Text))
            {
                this.CHKLocLotAllItemID.Checked = false;
            }
        }
    }
}
