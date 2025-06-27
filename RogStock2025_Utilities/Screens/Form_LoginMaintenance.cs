using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace RogStock2025_Utilities.Screens
{
    public partial class frmLoginMaintenance : Form
    {
        public bool blnNew = false;

        public frmLoginMaintenance()
        {
            InitializeComponent();
        }
        //************custom code*************

        private void ResetForm(string strKeep, bool blnEnable)
        {
            /*
             Created 18/06/2025 By Roger Williams

             Resets form 
             Enables/Disables form

            VARS

            strKeep     - control to leave
            blnEnable   - enable or disable form

            */

            //reset form
            
            Modules.clsView_Utilities.ResetForm(this, strKeep);
       //     Modules.clsView.EnableDisableForm(this, CNST_STR_FIRSTCONTROL, blnEnable);
            blnNew = false;
        }

        private void SaveRecord()
        {
            /*
              Created 18/06/2025 By Roger Williams

              if new records:
                 - checks user does not already exist
                 - encrypts password
              else
              - encrypts password IF changed

            */

            //MemoryStream memStream = new MemoryStream();
            //StreamWriter sw = new StreamWriter(memStm);

            //sw.Write(yourMysteryObject);

            //SqlCommand sqlCmd = new SqlCommand("INSERT INTO TableName(VarBinaryColumn) VALUES (@VarBinary)", sqlConnection);

            //sqlCmd.Parameters.Add("@VarBinary", SqlDbType.VarBinary, Int32.MaxValue);

            //sqlCmd.Parameters["@VarBinary"].Value = memStream.GetBuffer();

            SqlConnection SQLConn;
            SqlCommand SQLCmd;
            SqlTransaction SQLTransaction = null;

            if (blnNew)
            {
                if (Modules.clsData_Utilities.CheckLoginExists(this.CMBUser.Text))
                {
                    MessageBox.Show("User Already Exists!", "Please Try Again", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            //open database
            try
            {
                using (SQLConn = new SqlConnection(Modules.clsData_Utilities.CNST_STR_ODBC))
                {
                    SQLConn.Open();
                    SQLCmd = SQLConn.CreateCommand();

                    if (blnNew)
                    {
                        //encrypt password


                        SQLCmd.CommandText = "INSERT INTO " + Modules.clsData_Utilities.CNST_STR_LOGIN +
                            " SELECT (LOG_User, LOG_Password) VALUES ('" + this.CMBUser.Text + "'," + this.TXTPassword.Text + ");";
                    }
                    else
                    {
                        //encrypt password IF changed


                        SQLCmd.CommandText = "UPDATE " + Modules.clsData_Utilities.CNST_STR_LOGIN + " SET LOG_Password='" + this.TXTPassword.Text + "' WHERE LOG_User ='" + this.CMBUser.Text + "';";
                    }

                    SQLCmd.ExecuteNonQuery();
                    ResetForm("", true);
                    MessageBox.Show("Record Saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                SQLConn.Close();
            }
            catch (Exception ex)
            {
                SQLTransaction.Rollback();
                MessageBox.Show("Error Saving Data:\n\n" + ex.Message, "Save Failed!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteRecord()
        {
            /*
              Created 25/02/2025 By Roger Williams

              - deletes login record using a transaction

            */

            SqlConnection SQLConn;
            SqlCommand SQLCmdLogin;
            SqlTransaction SQLTransaction;
            int intWritten = 0;

            try
            {
                using (SQLConn = new SqlConnection(Modules.clsData_Utilities.CNST_STR_ODBC))
                {
                    SQLConn.Open();

                    //create command objects for each table
                    SQLCmdLogin = new SqlCommand("DELETE FROM " + Modules.clsData_Utilities.CNST_STR_LOGIN + " WHERE LOG_User = '" + this.CMBUser.Text + "';", SQLConn);
                    //start transction
                    SQLTransaction = SQLConn.BeginTransaction();
                    //assign commands to the transaction
                    SQLCmdLogin.Transaction = SQLTransaction;

                    try
                    {
                        //delete existing
                        SQLCmdLogin.ExecuteNonQuery();

                        //write changes
                        SQLTransaction.Commit();
                        ResetForm("", false);
                        MessageBox.Show("Record Deleted!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        SQLTransaction.Rollback();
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


        //*********** form events *************
        private void frmLoginMaintenance_Load(object sender, EventArgs e)
        {
            Modules.clsData_Utilities.PopulateComboBoxes(this.CMBUser, Modules.clsData_Utilities.CNST_STR_LOGIN, "", "", "", "", "");          
        }

        private void BTNClose_Click(object sender, EventArgs e)
        {
            Modules.clsView_Utilities.RemoveFromOpenForms(this.ParentForm, this.Text);
            this.Close();
        }

        private void BTNSave_Click(object sender, EventArgs e)
        {
            SaveRecord();
        }

        private void BTNNew_Click(object sender, EventArgs e)
        {
            Modules.clsView_Utilities.ResetForm(this,this.CMBUser.Text);
            blnNew = true;

        }
    }
}
