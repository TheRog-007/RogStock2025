using RogStock2025_Utilities.Screens;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;
/*
   Created 17/02/2025 By Roger Williams

  handles GUI manipulation

*/
namespace RogStock2025_Utilities.Modules
{
    internal static class clsView_Utilities
    {
        //used for readonly datagrid columns
        public static Color CNST_INT_READONLYCOLUMNSCOLOUR = Color.LightGray; // .DarkGray;
        public static string CNST_STR_OPENFORMSCONTROL = "TSCMBOpenForms";


        public static void RemoveFromOpenForms(Form frmTemp, string strText)
        {
            /*
             Created 10/03/2025 By Roger Williams
         
             remove from open forms combobox on the main form
             hides sidebar
            
             VARS

             frmTemp        - main menu
             strText        - text to remove

             Note: also makes sure not duplicating entires

            */

            Control[] aryTemp;
            ToolStrip TLSTemp = null;
            ToolStripComboBox CMBTemp2 = null;

            aryTemp = frmTemp.Controls.Find("TLSMenu", true);
            //TSCMBOpenForms
            foreach (Control ctlTemp in aryTemp)
            {
                if (ctlTemp is ToolStrip)
                {
                    TLSTemp = (ToolStrip)ctlTemp;
                    break;
                }
            }

            var CMBTemp = TLSTemp.Items.Find(CNST_STR_OPENFORMSCONTROL, true);

            if (CMBTemp != null)
            {
                CMBTemp2 = (ToolStripComboBox)CMBTemp[0];
                //remove if already exists
                CMBTemp2.Items.Remove(strText);
                CMBTemp2.Sorted = true;
                TLSTemp.Visible = false;
            }
        }
        public static void AddToOpenForms(Form frmTemp, string strText)
        {
            /*
             Created 10/03/2025 By Roger Williams
         
             stores form name in open forms combobox on the main form
             hides sidebar
            
             VARS

             frmTemp        - main menu
             strText        - text to add

             Note: also makes sure not duplicating entires

            */

            Control[] aryTemp;
            ToolStrip TLSTemp = null;
            ToolStripComboBox CMBTemp2 = null;

            aryTemp = frmTemp.Controls.Find("TLSMenu", true);
            //TSCMBOpenForms
            foreach (Control ctlTemp in aryTemp)
            {
                if (ctlTemp is ToolStrip)
                {
                    TLSTemp = (ToolStrip)ctlTemp;
                    break;
                }
            }

            var CMBTemp = TLSTemp.Items.Find(CNST_STR_OPENFORMSCONTROL, true);

            if (CMBTemp != null)
            {
                CMBTemp2 = (ToolStripComboBox)CMBTemp[0];
                //remove if already exists
                CMBTemp2.Items.Remove(strText);
                CMBTemp2.Items.Add(strText);
                CMBTemp2.Sorted = true;
                TLSTemp.Visible = false;
            }
        }

        public static void OpenForm(string strWhat)
        {
            /*
               Created 17/02/2025 By Roger Williams

               opens form adds to open forms combobox sets as MDI child

            */
       
            Form frmTemp = null;
            Form frmMainTemp = null;

            //first make sure form not already open
            foreach (Form frmFind in Application.OpenForms)
            {
                if (frmFind.Text == strWhat)
                {
                    return;
                }
            }

            switch (strWhat)
            {
                case "Sections":
                    frmTemp = new frmSections_Utilities();
                    break;

                case "Groups":
                    frmTemp = new frmGroups_Utilities();
                    break;

                case "Menu Items":
                    frmTemp= new frmMenuItems_Utilities();
                    break;
                case "Menu Security":
                    frmTemp= new frmMenuSecurity_Utilities();
                    break;
                case "Login Maintenance":
                    frmTemp = new frmLoginMaintenance();
                    break;
            }

            if (frmTemp != null)
            {
                foreach (Form frmFind in Application.OpenForms)
                {
                    if (frmFind.Name  == "frmMain_Utilities")
                    {
                        frmTemp.MdiParent = frmFind;
                        //add to open form combobox
                        AddToOpenForms(frmFind, frmTemp.Text);
                        //hide sidebar
                        frmMainTemp = frmFind;
                        frmMainTemp.Controls["TLSMenu"].Visible = false;
                        break;
                    }
                }

                //position form
                frmTemp.StartPosition = FormStartPosition.Manual;
                frmTemp.Left = 50;
                frmTemp.Top = 5;
                frmTemp.Visible = true;
                frmTemp.Text = strWhat;
            }
        }

        public static void FormLocationChanged(object sender, EventArgs e)
        {
            /*
               Created 13/03/2025 By Roger Williams

               Stops form being moved over show menu button!

            */
            Form frmTemp = (Form)sender;
            
            if (frmTemp.Left < 20)
            {
                frmTemp.Left = 20;
            }
        }

        public static void OpenSelectedForm(string strForm)
        {
            /*
               Created 10/03/2025 By Roger Williams

               shows the form in strForm

            */


            foreach (Form frmTemp in Application.OpenForms)
            {
                if (frmTemp.Text == strForm)
                {
                    frmTemp.BringToFront();
                }
            }

        }
    
        public static void EnableDisableForm(Form frmTemp, string strFirstControl, bool blnEnable)
        {
            /*
               Created 18/02/2025 By Roger Williams

                enables/disables form controls except:
            
                btnNew, btnClose and control name passed in strFirstControl

            */

            foreach (Control ctlTemp in frmTemp.Controls)
            {
                try
                {
                    if (ctlTemp.Name != strFirstControl && ctlTemp.Name != "BTNNew" && ctlTemp.Name != "BTNClose")
                    {
                        ctlTemp.Enabled = blnEnable;
                    }
                }
                catch (Exception ex)
                {
                    //Whoops! - ignore only here if looking for a property a control does not have
                }
            }


        }
        public static void ResetForm(Form frmTemp, string strIgnore)
        {
            /*
             Created 18/02/2025 By Roger Williams

             resets the passed form vars controls except strIgnore

              resets:
                - textbox
                - checkbox
                - listview
                - treeview
                - combobox
                - radiobutton

            */
            TreeView TRVTemp;
            ListView LSTTemp;
            CheckBox CHKTemp;
            RadioButton RBTNTemp;
            NumericUpDown NUDTemp;

            int intNum = 0;
            TabControl tabTemp;

            foreach (Control ctlTemp in frmTemp.Controls)
            {
                if (ctlTemp is TabControl)
                {
                    //iterate through tab page controls
                    tabTemp = (TabControl)ctlTemp;

                    for (intNum = 0; intNum < tabTemp.TabPages.Count; intNum++)
                    {
                        foreach (Control ctlTemp2 in tabTemp.TabPages[intNum].Controls)
                        { 
                        try
                        {
                            if (ctlTemp2 is ComboBox || ctlTemp2 is TextBox)
                            {
                                ctlTemp2.Text = "";
                            }
                            if (ctlTemp2 is CheckBox)
                            {
                                CHKTemp = (CheckBox)ctlTemp2;
                                CHKTemp.Checked = false;
                            }
                            if (ctlTemp2 is RadioButton)
                            {
                                RBTNTemp = (RadioButton)ctlTemp2;
                                RBTNTemp.Checked = false;
                            }
                            if (ctlTemp2 is ListView)
                            {
                                LSTTemp = (ListView)ctlTemp2;
                                LSTTemp.Items.Clear();
                            }
                            if (ctlTemp2 is TreeView)
                            {
                                TRVTemp = (TreeView)ctlTemp2;
                                TRVTemp.Nodes.Clear();
                            }
                            if (ctlTemp2 is NumericUpDown)
                            {
                                NUDTemp = (NumericUpDown)ctlTemp2;
                                NUDTemp.Value = NUDTemp.Minimum;
                            }
                        }
                        catch (Exception ex)
                        {
                            //whoops! - ignore only here if looking for a property a control does not have
                        }
                    }
                }
                }    
                
                try
                {
                    if (ctlTemp.Name != strIgnore)
                    { 
                        if (ctlTemp is ComboBox || ctlTemp is TextBox)
                        {
                            ctlTemp.Text = "";
                        }
                        if (ctlTemp is CheckBox)
                        {
                            CHKTemp = (CheckBox)ctlTemp;
                            CHKTemp.Checked = false;
                        }
                        if (ctlTemp is RadioButton)
                        {
                            RBTNTemp = (RadioButton)ctlTemp;
                            RBTNTemp.Checked = false;
                        }
                        if (ctlTemp is ListView)
                        {
                            LSTTemp = (ListView)ctlTemp;
                            LSTTemp.Items.Clear();
                        }
                        if (ctlTemp is TreeView)
                        {
                            TRVTemp = (TreeView)ctlTemp;
                            TRVTemp.Nodes.Clear();
                        }
                        if (ctlTemp is NumericUpDown)
                        {
                            NUDTemp = (NumericUpDown)ctlTemp;
                            NUDTemp.Value = NUDTemp.Minimum;
                        }
                    }

                }
                catch (Exception ex)
                {
                    //whoops! - ignore only here if looking for a property a control does not have
                }
            }
        }

        public static bool ValueInCombobox(ComboBox CMBTemp, string strValue)
        {
            /*
             Created 05/03/2025 By Roger Williams

             Validates contens of passed combobox to see if passed value is in the list

             VARS

             cbmtemp        - combobox to validate
             strvalue       - what to find  

             returns true if ok

            */

            int intNum = 0;

            if (strValue == "")
            {
                return false;
            }

            intNum = CMBTemp.Items.IndexOf(strValue);

            if (intNum == -1)
            {
                CMBTemp.Text = "";
                CMBTemp.Focus();
                MessageBox.Show("Data Not In List", "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            return true;
        }
        public static bool ValidateRequiredFields(Form frmTemp)
        {
        /*
         Created 17/02/2025 By Roger Williams

         Validates form required fields populated - uses tag if 1 required field

         VARS

         frmTemp        - form to validate

         returns true if ok

        */
            List<string> lstErrors = new List<string>();
            string strTemp = "";
            int intNum = 0;
            TabControl tabTemp;

            foreach (Control ctlTemp in frmTemp.Controls)
            {
                try
                {
                    if (ctlTemp is TabControl)
                    {
                        //iterate through tab page controls
                        tabTemp = (TabControl)ctlTemp;

                        for (intNum = 0; intNum < tabTemp.TabPages.Count; intNum++)
                        {
                            tabTemp.SelectedIndex = intNum;

                            //check each page for required fields
                            foreach (Control ctlTab in tabTemp.SelectedTab.Controls)
                            {
                                try
                                {
                                    if (ctlTab.Tag.ToString() == "1")
                                    {
                                        strTemp = ctlTab.Name.Substring(3, ctlTab.Name.Length - 3);

                                        if (ctlTab.Text.Length == 0)
                                        {
                                            strTemp = tabTemp.SelectedTab.Controls["LBL" + strTemp].Text;
                                            lstErrors.Add(strTemp);
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    //whoops! - ignore only here if looking for a property a control does not have
                                }
                            }
                        }
                        //reset tab selected
                        tabTemp.SelectedIndex = 0;
                    }
                    if (ctlTemp.Tag.ToString() == "1")
                    {
                        strTemp = ctlTemp.Name.Substring(3, ctlTemp.Name.Length - 3);

                        if (ctlTemp.Text.Length == 0)
                        {
                            strTemp = frmTemp.Controls["LBL" + strTemp].Text;
                            lstErrors.Add(strTemp);
                        }
                    }
                }
                catch (Exception ex)
                {
                    //whoops! ignore on purpose only here because control does not have the TAG property
                }
            }

            if (lstErrors.Count != 0)
            {
              strTemp = "";
              //create messagebox to user showing missing required fields
              for (intNum = 0; intNum != lstErrors.Count; intNum++)
              {
                  strTemp = strTemp + lstErrors[intNum].ToString() + "\n";
              }

              MessageBox.Show("These Fields Are Missing Required Data:\n\n" + strTemp, "Required Data Missing", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }
            else
            {
                return true;
            }
        }

        //class end
    }
    }
