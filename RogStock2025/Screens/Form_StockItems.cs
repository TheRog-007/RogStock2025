using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Linq.Expressions;
using System.Reflection;
using System.Xml.Serialization;
using System.Data.SqlTypes;

namespace RogStock2025.Screens
{
    /*
       Created 18/02/2025 By Roger Williams

       CRUD form for stock items

       uses tables:

       Stock_Items
       Stock_Description
       Stock_Media

       Uses an old skool approach to data handling no data binding!:)
       Partially for fun but also because listviews cannot be data bound (BOO!)

    */
    public partial class frmStockItems : Form
    {
        //first control on form (focus) used by enabledisableform
        readonly string CNST_STR_FIRSTCONTROL = "CMBSTKI_ItemID";
        //datasets used to checking if data changed
        DataSet DSTDataItems = new DataSet();
        DataSet DSTDataDescription = new DataSet();
        DataSet DSTDataMedia = new DataSet();
        bool blnNew = false;
        bool blnOk = false;
        bool blnLoading = false;
        bool blnShow = true;
        Pen penTemp;

        public frmStockItems()
        {
            InitializeComponent();
        }

        //other

        private void ResetForm(string strKeep, bool blnEnable)
        {
            /*
              Created 25/02/2025 By Roger Williams

             Resets form 
             Enables/Disables form

            VARS

            strKeep     - control to leave
            blnEnable   - enable or disable form

            */

            //reset form
            Modules.clsView.ResetForm(this, strKeep);
            Modules.clsView.EnableDisableForm(this, CNST_STR_FIRSTCONTROL, blnEnable);
            blnNew = false;
        }

        //data

        private bool CheckForUOMProdFam()
        /*
             Created 06/03/2025 By Roger Williams
         
             Returns true if UOM AND product family records exist in the database

        */
        {

            SqlConnection SQLConn;
            SqlCommand SQLCmd;
            SqlDataAdapter DADTemp;
            DataSet DSTTemp;
            int intCount = 0;
            bool blnOk = true;

            try
            {
                using (SQLConn = new SqlConnection(Modules.clsData.CNST_STR_ODBC))
                {
                    SQLConn.Open();
                    //load stock items
                    SQLCmd = new SqlCommand("SELECT * FROM " + Modules.clsData.CNST_STR_STOCK_UOM + ";", SQLConn);
                    DADTemp = new SqlDataAdapter(SQLCmd);
                    DSTTemp = new DataSet();

                    if (DADTemp.Fill(DSTTemp, Modules.clsData.CNST_STR_STOCK_LOT) == 0)
                    {
                        blnOk = false;
                    }

                    SQLCmd.CommandText = "SELECT * FROM " + Modules.clsData.CNST_STR_STOCK_PRODUCTFAMILY + ";";
                    DADTemp = new SqlDataAdapter(SQLCmd);
                    DSTTemp = new DataSet();

                    if (DADTemp.Fill(DSTTemp, Modules.clsData.CNST_STR_STOCK_LOT) == 0)
                    {
                        blnOk = false;
                    }
                    //any records?
                    return blnOk;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Opening Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }     
        private void LoadRecord()
        {
            /*
              Created 18/02/2025 By Roger Williams
              
              - Populates the form
              - Populates dataset with table and a COPY of the table
              - Enables the form

            Note: recads from these tables:
                  - Stock_Items
                  - Stock_Description
                  - Stock_Media
                  - Stock_Vendors <- implement in version 2

            */
            SqlConnection SQLConn;
            SqlCommand SQLCmd;
            SqlDataReader SQLRead;
            DataRowCollection DRCRows;
            ListViewItem LVITemp;
            DataRow DARRow;
            SqlDataAdapter DADTemp;

            string strSQL1 = "SELECT * FROM " + Modules.clsData.CNST_STR_STOCK_ITEMS + " WHERE STKI_ItemID ='" + this.CMBSTKI_ItemID.Text + "';";
            string strSQL2 = "SELECT * FROM " + Modules.clsData.CNST_STR_STOCK_DESCRIPTION + " WHERE STKD_ItemID ='" + this.CMBSTKI_ItemID.Text + "';";
            string strSQL3 = "SELECT * FROM " + Modules.clsData.CNST_STR_STOCK_MEDIA + " WHERE STKM_ItemID ='" + this.CMBSTKI_ItemID.Text + "';";

            blnLoading = true;
            //reset form except item id combobox
            ResetForm("CMBSTKI_ItemID",false);
         

            try
            {
                using (SQLConn = new SqlConnection(Modules.clsData.CNST_STR_ODBC))
                {
                    SQLConn.Open();
                    SQLCmd = SQLConn.CreateCommand();
                    SQLCmd.CommandText = strSQL1;
                    SQLCmd.CommandType = CommandType.Text;
                    SQLRead = SQLCmd.ExecuteReader();

                    if (SQLRead.Read())
                    {
                        SQLRead.Close();
                        //clear existing records
                        if (DSTDataItems.Tables.Count > 0 )
                        { 
                            DSTDataDescription.Tables[Modules.clsData.CNST_STR_STOCK_DESCRIPTION].Clear();
                            DSTDataItems.Tables[Modules.clsData.CNST_STR_STOCK_ITEMS].Clear();
                            DSTDataMedia.Tables[Modules.clsData.CNST_STR_STOCK_MEDIA].Clear();
                        }
                        ////get record into into dataset
                        DADTemp = new SqlDataAdapter(strSQL1, SQLConn);
                        DADTemp.SelectCommand.CommandText = strSQL1;
                        DADTemp.Fill(DSTDataItems, Modules.clsData.CNST_STR_STOCK_ITEMS);
                        DADTemp.SelectCommand.CommandText = strSQL2;
                        DADTemp.Fill(DSTDataDescription, Modules.clsData.CNST_STR_STOCK_DESCRIPTION);
                        DADTemp.SelectCommand.CommandText = strSQL3;
                        DADTemp.Fill(DSTDataMedia, Modules.clsData.CNST_STR_STOCK_MEDIA);
                        //populate form 
                        DARRow = DSTDataItems.Tables[Modules.clsData.CNST_STR_STOCK_ITEMS].Rows[0];
                        this.CMBSTKI_ProductFamily.Text = DARRow["STKI_ProductFamily"].ToString();
                        this.CMBSTKI_UOM.Text = DARRow["STKI_UOM"].ToString();
                        this.CHKSTKI_LocLot.Checked = (bool)DARRow["STKI_LocLot"];
                        this.NUDSTKI_Price.Value = (decimal)DARRow["STKI_Price"];
                        //get description data from datasetcur
                        //Note: only need to read first record as 1 - 1 relationship
                        DARRow = DSTDataDescription.Tables[Modules.clsData.CNST_STR_STOCK_DESCRIPTION].Rows[0];

                        this.TXTSTKD_Desc.Text = DARRow["STKD_Desc"].ToString();
                        this.TXTSTKD_LongDesc.Text = DARRow["STKD_LongDesc"].ToString();

                        ////read media into listview
                        DRCRows = DSTDataMedia.Tables[Modules.clsData.CNST_STR_STOCK_MEDIA].Rows;
                        //clear listview
                        this.LVMedia.Items.Clear();

                        foreach (DataRow DARTemp in DRCRows)
                        {
                            LVITemp = new ListViewItem();
                            LVITemp.Text = DARTemp["STKM_Path"].ToString();
                            LVITemp.SubItems.Add(DARTemp["STKM_Type"].ToString());
                            this.LVMedia.Items.Add(LVITemp);
                        }

                        SQLConn.Close();
                        //enable form
                        Modules.clsView.EnableDisableForm(this, CNST_STR_FIRSTCONTROL, true);
                        //update hidden text control with item id
                        this.TXTHidden.Text = this.CMBSTKI_ItemID.Text;
                    }
                    else
                    {
                        MessageBox.Show("No Records Found", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
            }
            catch (Exception ex)
            {
                //Whoops!
                MessageBox.Show("Error Opening Database - Check SQL Server", "Database Open Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            blnLoading = false;
        }
        private void DeleteRecord()
        {
            /*
              Created 25/02/2025 By Roger Williams

              - Deletes current record using a transaction
              - clears form 
              - clears datasets

            */

            SqlConnection SQLConn;
            SqlConnection SQLConnLot;
            SqlDataAdapter DADLot;
            DataSet DSTLot;
            SqlCommand SQLCmdLots;
            SqlCommand SQLCmdItems;
            SqlCommand SQLCmdDesc;
            SqlCommand SQLCmdMedia;
            SqlTransaction SQLTRNSave;
            //int intDeleted = 0;
            int intWritten = 0;

            try
            {
                using (SQLConn = new SqlConnection(Modules.clsData.CNST_STR_ODBC))
                {
                    SQLConn.Open();

                    //create command objects for each table
                    SQLCmdItems = new SqlCommand("DELETE FROM " + Modules.clsData.CNST_STR_STOCK_ITEMS + " WHERE STKI_ItemID = '" + this.CMBSTKI_ItemID.Text + "';", SQLConn);
                    SQLCmdDesc = new SqlCommand("DELETE FROM " + Modules.clsData.CNST_STR_STOCK_DESCRIPTION + " WHERE STKD_ItemID = '" + this.CMBSTKI_ItemID.Text + "';", SQLConn);
                    SQLCmdMedia = new SqlCommand("DELETE FROM " + Modules.clsData.CNST_STR_STOCK_MEDIA + " WHERE STKM_ItemID = '" + this.CMBSTKI_ItemID.Text + "';", SQLConn);
                    //start transction
                    SQLTRNSave = SQLConn.BeginTransaction();
                    //assign commands to the transaction
                    SQLCmdDesc.Transaction = SQLTRNSave;
                    SQLCmdItems.Transaction = SQLTRNSave;
                    SQLCmdMedia.Transaction = SQLTRNSave;


                    try
                    {
                        //delete existing
                        SQLCmdItems.CommandType = CommandType.Text;
                        SQLCmdMedia.ExecuteNonQuery();

                        SQLCmdDesc.CommandType = CommandType.Text;
                        SQLCmdMedia.ExecuteNonQuery();

                        SQLCmdMedia.CommandType = CommandType.Text;
                        SQLCmdMedia.ExecuteNonQuery();

                        //check for loc/lot tracking
                        if (this.CHKSTKI_LocLot.Checked)
                        {
                                //get lot rows into dstlot
                                using (SQLConnLot = new SqlConnection(Modules.clsData.CNST_STR_ODBC))
                                {
                                    DADLot = new SqlDataAdapter("SELECT * FROM " + Modules.clsData.CNST_STR_STOCK_LOT + " WHERE LOT_ItemID = '" + this.CMBSTKI_ItemID.Text + "';", SQLConnLot);
                                    DSTLot = new DataSet();
                                    DADLot.Fill(DSTLot, Modules.clsData.CNST_STR_STOCK_LOT);
                                    SQLCmdLots = new SqlCommand();
                                    SQLCmdLots.Connection = SQLConnLot;
                                    SQLCmdLots.Transaction = SQLTRNSave;

                                    //get lot info write TRN delete
                                    foreach (DataRow DTRTemp in DSTLot.Tables[Modules.clsData.CNST_STR_STOCK_LOT].Rows)
                                    {
                                        //create TRN lot
                                        SQLCmdLots.CommandText = "INSERT INTO " + Modules.clsData.CNST_STR_LOTTRN + " (LOTT_ItemID, LOTT_Nbr, LOTT_Qty, LOTT_Location, LOTT_Operation) " +
                                                            "VALUES ('" + this.CMBSTKI_ItemID.Text + "'," + DTRTemp["LOT_ID"] + "," + DTRTemp["LOT_Qty"] + ",'" + DTRTemp["LOT_Location"] + "','" + Modules.clsData.CNST_STR_OPERATION_DELETE + "');";
                                        //write LOT TRN record
                                        SQLCmdLots.ExecuteNonQuery();

                                        //delete existing lot
                                        SQLCmdLots.CommandText = "DELETE FROM " + Modules.clsData.CNST_STR_STOCK_LOT + "  WHERE LOT_ID = " + DTRTemp["LOT_ID"] + ";";
                                        //write LOT record
                                        SQLCmdLots.ExecuteNonQuery();
                                    }
                                }
                        }
                       
                        //write changes
                        SQLTRNSave.Commit();
                        Modules.clsData.PopulateComboBoxes(this.CMBSTKI_ItemID, Modules.clsData.CNST_STR_STOCK_ITEMS, "", "", "", "", "");
                        ResetForm("", false);
                        MessageBox.Show("Record Deleted!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        SQLTRNSave.Rollback();
                        MessageBox.Show("Error Deleting Data:\n" + ex.Message, "Delete Failed!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    SQLConn.Close();
                }
            }
            catch (Exception ex)
            {
                //Whoops!
                MessageBox.Show("Error Accessing Database:\n" + ex.Message, "Delete Failed!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SaveRecord()
        {
            /*
              Created 18/02/2025 By Roger Williams

              - Saves record to stock_teims and stock_description (stock_vendors -> v2)
              - Clears form 
              - If new just writes form contents if existing post dataset table changes
              - If loc/lot tracking set to off check no existing lots for item if so DELETES them

            */

            SqlConnection SQLConn; 
            SqlCommand SQLCmdItems;
            SqlCommand SQLCmdDesc;
            SqlCommand SQLCmdMedia;
            SqlTransaction SQLTRNSave;
            int intNum = 0;
            int intWritten = 0;
            int intBoolean = 0;
            SqlDataAdapter DADTemp1;
            SqlDataAdapter DADTemp2;

            string strSQL1 = "SELECT * FROM " + Modules.clsData.CNST_STR_STOCK_ITEMS+ " ORDER BY STKI_ItemID;";
            string strSQL2 = "SELECT * FROM " + Modules.clsData.CNST_STR_STOCK_DESCRIPTION + ";";
            string strSQL3 = "SELECT * FROM " + Modules.clsData.CNST_STR_STOCK_MEDIA + ";";

            //check required fields completed
            if (Modules.clsView.ValidateRequiredFields(this))
            {

                //check if already exists
                if (Modules.clsData.StockItemIDExists(this.CMBSTKI_ItemID.Text))
                {
                    MessageBox.Show("Cannot Add " + this.CMBSTKI_ItemID.Text + " As It Already Exists!", "Duplicate Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                try
                {
                    using (SQLConn = new SqlConnection(Modules.clsData.CNST_STR_ODBC))
                    {
                        SQLConn.Open();

                        //create data adapters for update
                        DADTemp1 = new SqlDataAdapter(strSQL1, SQLConn);
                        DADTemp2 = new SqlDataAdapter(strSQL2, SQLConn);
                        //create command objects for each table
                        SQLCmdItems = new SqlCommand("DELETE FROM " + Modules.clsData.CNST_STR_STOCK_ITEMS + " WHERE STKI_ItemID = '" + this.CMBSTKI_ItemID.Text +"';", SQLConn);          
                        SQLCmdDesc = new SqlCommand("DELETE FROM " + Modules.clsData.CNST_STR_STOCK_DESCRIPTION + " WHERE STKD_ItemID = '" + this.CMBSTKI_ItemID.Text +"';", SQLConn);     
                        SQLCmdMedia = new SqlCommand("DELETE FROM " + Modules.clsData.CNST_STR_STOCK_MEDIA + " WHERE STKM_ItemID = '"  + this.CMBSTKI_ItemID.Text + "';", SQLConn);          
                        //start transction
                        SQLTRNSave = SQLConn.BeginTransaction();
                        //assign commands to the transaction
                        SQLCmdDesc.Transaction = SQLTRNSave;
                        SQLCmdItems.Transaction = SQLTRNSave;
                        SQLCmdMedia.Transaction = SQLTRNSave;

                        try
                        {
                            if (!blnNew)
                            {
                                //delete existing
                                intWritten = SQLCmdItems.ExecuteNonQuery();
                                intWritten = SQLCmdDesc.ExecuteNonQuery();
                                intWritten = SQLCmdMedia.ExecuteNonQuery();
                            }

                            //insert records!
                            intBoolean = this.CHKSTKI_LocLot.Checked == true ? -1 : 0;
                            SQLCmdItems.CommandText = "INSERT INTO " + Modules.clsData.CNST_STR_STOCK_ITEMS + " (STKI_ItemID, STKI_UOM, STKI_ProductFamily, STKI_Price, STKI_LocLot) " +
                                                      "VALUES('" + this.CMBSTKI_ItemID.Text + "','" + this.CMBSTKI_UOM.Text + "','" + this.CMBSTKI_ProductFamily.Text + "'," + this.NUDSTKI_Price.Value + "," + intBoolean + ");";
                            SQLCmdDesc.CommandText = "INSERT INTO " + Modules.clsData.CNST_STR_STOCK_DESCRIPTION + " (STKD_ItemID, STKD_Desc, STKD_LongDesc) " +
                                                      "VALUES('" + this.CMBSTKI_ItemID.Text + "','" + this.TXTSTKD_Desc.Text + "','" + this.TXTSTKD_LongDesc.Text + "');";

                            intWritten = SQLCmdItems.ExecuteNonQuery();
                            intWritten = SQLCmdDesc.ExecuteNonQuery();

                            //store media files if any
                            for (intNum = 0; intNum != this.LVMedia.Items.Count; intNum++)
                            {                                                                                                                                                                                                                    //subitems start at 1
                                SQLCmdMedia.CommandText = "INSERT INTO " + Modules.clsData.CNST_STR_STOCK_MEDIA + " (STKM_ItemID, STKM_Path, STKM_Type) VALUES ('" + this.CMBSTKI_ItemID.Text + "','" + this.LVMedia.Items[intNum].Text + "','" + this.LVMedia.Items[intNum].SubItems[1].Text + "');";
                                intWritten = SQLCmdMedia.ExecuteNonQuery();
                            }

                            //check lots for item ID and loc/lot tracking switched OFF
                            if (this.CHKSTKI_LocLot.Checked == false)
                            { 
                               if (Modules.clsData.CheckForLotsForItemID(this.CMBSTKI_ItemID.Text))
                               {
                                   SQLCmdItems.CommandText = "DELETE FROM " + Modules.clsData.CNST_STR_STOCK_LOT + " WHERE LOT_ItemID = '" + this.CMBSTKI_ItemID.Text + "';";
                                   SQLCmdItems.ExecuteNonQuery();
                               }
                            }
                           
                            //write changes
                            SQLTRNSave.Commit();
                            //reset form
                            ResetForm("", false);
                            Modules.clsData.PopulateComboBoxes(this.CMBSTKI_ItemID, Modules.clsData.CNST_STR_STOCK_ITEMS, "", "", "", "", "");
                            MessageBox.Show("Record Saved!","Success",MessageBoxButtons.OK,MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                           SQLTRNSave.Rollback();
                           MessageBox.Show("Error Saving Data:\n" + ex.Message,"Save Failed!",MessageBoxButtons.OK,MessageBoxIcon.Error);  
                        }

                        SQLConn.Close();
                    }
                }
                catch (Exception ex)
                {
                    //Whoops!                
                    MessageBox.Show("Error Accessing Database:\n" + ex.Message, "Save Failed!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool CheckForChanges()
        {
            /*
              Created 19/02/2025 By Roger Williams

              Checks datasets and compares values to controls to see if any changes


            */

            int intChangesMade = 0;
            int intNum = 0;
            DataRow DARRow;

            //first check if dataset is initialied (data loaded from table)
            if (DSTDataItems is null)
            {
                return false;
            }
            //check stock items
            DARRow = DSTDataItems.Tables[Modules.clsData.CNST_STR_STOCK_ITEMS].Rows[0];
            if (DARRow["STKI_ProductFamily"].ToString() != this.CMBSTKI_ProductFamily.Text)
            {
                intChangesMade++;
            }
            if (DARRow["STKI_UOM"].ToString() != this.CMBSTKI_UOM.Text)
            {
                intChangesMade++;
            }
            if ((decimal)DARRow["STKI_Price"] != this.NUDSTKI_Price.Value)
            {
                intChangesMade++;
            }
            if ((bool)DARRow["STKI_LocLot"] != this.CHKSTKI_LocLot.Checked)
            {
                intChangesMade++;
            }
            //check description
            DARRow = DSTDataDescription.Tables[Modules.clsData.CNST_STR_STOCK_DESCRIPTION].Rows[0];
            if (DARRow["STKD_Desc"].ToString() != this.TXTSTKD_Desc.Text)
            {
                intChangesMade++;
            }
            if (DARRow["STKD_LongDesc"].ToString() != this.TXTSTKD_LongDesc.Text)
            {
                intChangesMade++;
            }
            //check media
            for (intNum = 0; intNum != this.LVMedia.Items.Count; intNum++)
            {
                if (DSTDataMedia.Tables[Modules.clsData.CNST_STR_STOCK_MEDIA].Select("STKM_ItemID ='" + this.CMBSTKI_ItemID.Text + "' AND STKM_Path ='" + this.LVMedia.Items[intNum].Text + "'").Length == 0)
                {
                    intChangesMade++;
                }
            }

            if (intChangesMade != 0)
            {
                return true;
            }
            else
            { 
                return false;
            }
        }

        private void AddFile()
        {
                /*
                Created 17/02/2025 By Roger Williams

                Adds selected file to list

                */

            ListViewItem LVITemp;
            string strTemp1 = "";
            int intNum1 = 0;
            string[] aryFilter;

            this.OFDSelectFile.Title = "Select File To Associate With " + this.CMBSTKI_ItemID.Text;
            this.OFDSelectFile.FileName = "";
            this.OFDSelectFile.FilterIndex = 1;
            this.OFDSelectFile.ShowDialog();

            if (this.OFDSelectFile.FileName != "")
            {
                LVITemp = new ListViewItem();
                LVITemp.Text = this.OFDSelectFile.FileName;
                intNum1 = this.OFDSelectFile.FilterIndex;


                //extract filter first part
                if (intNum1 == 1)
                {
                    strTemp1 = this.OFDSelectFile.Filter.Substring(0, this.OFDSelectFile.Filter.IndexOf("|"));
                }
                else
                {
                    aryFilter = this.OFDSelectFile.Filter.Split('|');
                    intNum1 = intNum1 * 2 - 2;
                    strTemp1 = aryFilter[intNum1];
                }

                LVITemp.SubItems.Add(strTemp1);
                this.LVMedia.Items.Add(LVITemp);
            }
        }

        //other
        private void RemoveFile()
        {
            /*
               Created 17/02/2025 By Roger Williams

               Removes selectred item

             */
            if (this.LVMedia.SelectedItems.Count != 0)
            {
                this.LVMedia.Items.RemoveAt(this.LVMedia.SelectedItems[0].Index);
            }
        }

        //form events
        private void frmStockItems_Load(object sender, EventArgs e)
        {
            /*
              Created 17/02/2025 By Roger Williams
              
              Populates the comboboxes with table values and disables form 

               First checks if any UOM and product family records, if not wont open!

            */

            if (CheckForUOMProdFam() == false)
            {
                //no lots for location!
                MessageBox.Show("No Product Family or UOM Records Available - Cannot Continue!\n\nPlease Check Stock UOM Maintenance and Stock Product Family Maintenance Screens For Data ", "No Records Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                blnShow = false;
            }

            Modules.clsData.PopulateComboBoxes(this.CMBSTKI_ItemID, Modules.clsData.CNST_STR_STOCK_ITEMS, "", "", "", "", "");
            Modules.clsData.PopulateComboBoxes(this.CMBSTKI_ProductFamily, Modules.clsData.CNST_STR_STOCK_PRODUCTFAMILY, "", "", "", "", "");
            Modules.clsData.PopulateComboBoxes(this.CMBSTKI_UOM, Modules.clsData.CNST_STR_STOCK_UOM, "", "", "", "", "");
            Modules.clsView.EnableDisableForm(this, CNST_STR_FIRSTCONTROL, false);
            //create pen for line drawing
            penTemp = new Pen(Color.Black, 1);
            penTemp.Color = Color.Black;
            this.LocationChanged += Modules.clsView.FormLocationChanged;
        }

        private void frmStockItems_Paint(object sender, PaintEventArgs e)
        {
            /*
              Created 17/02/2025 By Roger Williams
              
              Draws line across screen
            */

            //draw line
            e.Graphics.DrawLine(penTemp, 0, 80, this.Width, 80);
        }

        private void BTNSave_Click(object sender, EventArgs e)
        {
            /*
              Created 17/02/2025 By Roger Williams
              
            */
            SaveRecord();
        }

        private void BTNAddFile_Click(object sender, EventArgs e)
        {
            /*
              Created 17/02/2025 By Roger Williams

               Allows user to add mdeia file  
            */

            AddFile();
        }

        private void LVMedia_DoubleClick(object sender, EventArgs e)
        {
            //previews the file (if possible)

            this.WEBPreview.Navigate(this.LVMedia.SelectedItems[0].Text);
        }

        private void BTNClose_Click(object sender, EventArgs e)
        {
            /*
              Created 17/02/2025 By Roger Williams
              
            */
            Modules.clsView.RemoveFromOpenForms(this.ParentForm, this.Text);
            this.Close();
        }

        private void BTNRemoveFile_Click(object sender, EventArgs e)
        {
            /*
              Created 17/02/2025 By Roger Williams
              
              Remove selected media file
            */
            RemoveFile();
        }

        private void BTNNew_Click(object sender, EventArgs e)
        {
            /*
              Created 17/02/2025 By Roger Williams
              
            */
            blnNew = true;
            //enable form
            Modules.clsView.EnableDisableForm(this, CNST_STR_FIRSTCONTROL, true);
            //reset form
            Modules.clsView.ResetForm(this, "");
        }

        private void CMBSTKI_ItemID_SelectedValueChanged(object sender, EventArgs e)
        {
            /*
                   Created 17/02/2025 By Roger Williams

                   Load selected record

            */

            blnOk = true;

            if (blnNew)
            {
                //if new record do nothing
                return;
            }
    
            if (this.CMBSTKI_ItemID.SelectedIndex != -1)
            {

                if (this.TXTHidden.Text == this.CMBSTKI_ItemID.Text)
                {
                    return;
                }

                if (!blnLoading)
                {
                    //if no records load!
                    LoadRecord();
                }
            }
        }
        private void CMBSTKI_ItemID_TextUpdate(object sender, EventArgs e)
        {
            /*
              Created 17/02/2025 By Roger Williams
              
            */
            if (blnNew)
            {
                //if new record do nothing
                this.TXTHidden.Text = this.CMBSTKI_ItemID.Text;
            }
        }

        private void BTNUndo_Click(object sender, EventArgs e)
        {
            /*
            Created 19/02/2025 By Roger Williams

            undoes changes if made

            */

            if (blnNew || CheckForChanges())
            {
                if (MessageBox.Show("Lose Changes?", "Changes Made", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.No)
                {
                   SaveRecord();
                }
                else
                {
                    if (!blnNew)
                    {
                        LoadRecord();
                    }
                    else
                    {
                        ResetForm("", false);
                    }
                }
            }          
        }

        private void CMBSTKI_ItemID_TextChanged(object sender, EventArgs e)
        {
            /*
              Created 17/02/2025 By Roger Williams
              
            */
            //if new record set txthidden and its changed property
            if (blnNew)
            { 
              this.TXTHidden.Text = this.CMBSTKI_ItemID.Text;
              this.TXTHidden.Modified = true;
            }

        }

        private void CMBSTKI_ItemID_Enter(object sender, EventArgs e)
        {
            /*
              Created 17/02/2025 By Roger Williams
              
              Updates hidden text box
            */
            this.TXTHidden.Text = this.CMBSTKI_ItemID.Text;
        }

        private void BTNDelete_Click(object sender, EventArgs e)
        {
            /*
              Created 17/02/2025 By Roger Williams
              
              Delete item
            */
            string strMessage = "";
       

            if (blnNew)
            {
                BTNUndo_Click(sender, e);
                return;
            }

            if (this.CHKSTKI_LocLot.Checked == false)
            {
                strMessage = "Delete Stock Item?";
            }
            else
            {
                strMessage = "Delete Stock Item?\n\nThis Item Is Location and Lot Tracked\nDeleting This Item Will Delete ALL Associated Locations AND Lots\n\nAre You Sure?";
            }

            if (MessageBox.Show(strMessage, "Delete Data", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                //delete record 
                DeleteRecord();
            }
        }

        private void CHKSTKI_LocLot_CheckedChanged(object sender, EventArgs e)
        {
            /*
              Created 17/02/2025 By Roger Williams
              
              Checks for existing lots if switched off

            */


            if (blnNew || blnLoading)
            {
                return;
            }

            if (this.CHKSTKI_LocLot.Checked == false)
            {
                //check no lots for item id
                if (Modules.clsData.CheckForLotsForItemID(this.CMBSTKI_ItemID.Text))
                {
                    MessageBox.Show("Clearing This Will Delete ALL Associated Lots When Saved", "Lot Deletion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void CMBSTKI_ItemID_Leave(object sender, EventArgs e)
        {
            /*
              Created 17/02/2025 By Roger Williams
              
              If not new item check if type value exists in list

            */
            if (!blnOk)
            {
                if (blnNew)
                {
                    //if new record do nothing
                    return;
                }

                if (this.CMBSTKI_ItemID.SelectedIndex != -1)
                {
                    if (Modules.clsView.ValueInCombobox(this.CMBSTKI_ItemID, this.CMBSTKI_ItemID.Text))
                    {
                        if (this.TXTHidden.Text == this.CMBSTKI_ItemID.Text)
                        {
                            return;
                        }


                        if (!blnLoading)
                        {
                            //if no records load!
                            LoadRecord();
                        }
                    }
                }
            }

            blnOk = false;
        }

        private void CMBSTKI_UOM_Leave(object sender, EventArgs e)
        {
            /*
              Created 17/02/2025 By Roger Williams

              Checked type value in list
              
            */
            Modules.clsView.ValueInCombobox(this.CMBSTKI_UOM, this.CMBSTKI_UOM.Text);
        }

        private void CMBSTKI_ProductFamily_Leave(object sender, EventArgs e)
        {
            /*
              Created 17/02/2025 By Roger Williams

              Checked type value in list
              
            */
            Modules.clsView.ValueInCombobox(this.CMBSTKI_ProductFamily, this.CMBSTKI_ProductFamily.Text);
        }

         private void frmStockItems_Shown(object sender, EventArgs e)
        {
            /*
              Created 17/02/2025 By Roger Williams

              If missing records in UOM/Product Family tables close form!
              
            */
            if (blnShow == false)
            {
                BTNClose_Click(sender, e);
            }
        }

        //class end
    }
}
