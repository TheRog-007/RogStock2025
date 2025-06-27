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
using Microsoft.Data.SqlClient;
using RogStock2025.Screens;
using static System.Net.Mime.MediaTypeNames;
using System.Drawing.Drawing2D;


namespace RogStock2025.Screens
{
    public partial class frmMain : Form
    {       /*
                   Created 13/02/2025 By Roger Williams

                   Main menu screen!

            */

       
        //used for custom paint event
        SolidBrush brush = new SolidBrush(Color.Teal);
        Rectangle bounds = new Rectangle();
        StringFormat string_format = new StringFormat();
        Font fntTemp = new Font("Segoe UI", 38);

        //used by "mainmenu"
        bool blnShowMenu = false;
        Brush bruMenu1 = new SolidBrush(Color.Black);
        Brush bruMenu2 = new SolidBrush(Color.White);
        Point pntTemp = new Point(10, 10);
        Font fntMenu = new Font("Segoe UI", 11);

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            /*
                   Created 17/02/2025 By Roger Williams


                   
            */
            Modules.clsData.DeleteCurrentLoginRecord();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            /*
                   Created 13/02/2025 By Roger Williams

                   Show login screen

            */
            frmLogin frmTemp;
            //open login screen
            frmTemp = new frmLogin();
            frmTemp.ShowDialog();
            //set main menu controls
            this.PANMenu.Height = 0;
            this.PANMenu.Top = 0;
            this.PANSections.Height = 0;
            this.PANOptions.Height = 0;
            this.BTNShowHide.Top = 0;
        }

        private void ShowMenuItem(string strWhat)
        {
            /*
             Created 13/03/2025 By Roger Williams

             Opens menu item!
             Partially hide the menu strip

            */
            Modules.clsView.OpenForm(strWhat);
            blnShowMenu = false;
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            /*
             Created 10/03/2025 By Roger Williams

             Shows/hides main menu

            */
    
                if (blnShowMenu)
                {
                  //  this.TLSMenu.Width = 140;
                    this.TLSMenu.Visible = true;
                    this.BTNShowMenu.Visible = false;
                }
                else
                {
                 //   this.TLSMenu.Width = 50;
                    this.TLSMenu.Visible = false;
                    this.BTNShowMenu.Visible = true;
                }
            }

        //menu click events
        private void MNUStockItemsMaintenance_Click(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            ShowMenuItem(this.MNUStockItemsMaintenance.Text);
        }

        private void MNUAdjustQuantity_Click(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            ShowMenuItem(this.MNUAdjustQuantity.Text);
        }

        private void MNUUseStock_Click_1(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            ShowMenuItem(this.MNUUseStock.Text);
        }

        private void MNULocationRename_Click(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            ShowMenuItem(this.MNULocationRename.Text);
        }

        private void MNUProductFamilyMassReplace_Click(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            ShowMenuItem(this.MNUProductFamilyMassReplace.Text);
        }

        private void MNUUomMassReplace_Click_1(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            ShowMenuItem(this.MNUUomMassReplace.Text);
        }

        private void MNUItemListing_Click(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            ShowMenuItem(this.MNUItemListing.Text);
        }

        private void MNULocationsMaintenance_Click(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            ShowMenuItem(this.MNULocationsMaintenance.Text);
        }

        private void MNULotMaintenance_Click(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            ShowMenuItem(this.MNULotMaintenance.Text);
        }

        private void MNUProductFamilyMaintenance_Click(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            ShowMenuItem(this.MNUProductFamilyMaintenance.Text);
        }

        private void MNUStockUOMMaintenanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            ShowMenuItem(this.MNUStockUOMMaintenance.Text);
        }

        private void MNUUOMListing_Click(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            ShowMenuItem(this.MNUUOMListing.Text);
        }

        private void MNUProducttFamilyListing_Click(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            ShowMenuItem(this.MNUProductFamilyListing.Text);
        }

        private void MNULocations_Click(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            ShowMenuItem(this.MNULocations.Text);
        }

        private void MNULots_Click(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            ShowMenuItem(this.MNULots.Text);
        }

        private void MNULocationTransactions_Click(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            ShowMenuItem(this.MNULocationTransactions.Text);
        }

        private void MNULotTransactions_Click(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            ShowMenuItem(this.MNULotTransactions.Text);
        }

        //other form events
        private void TSCMBOpenForms_KeyDown(object sender, KeyEventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


                   Stop user entering text
            */
            e.SuppressKeyPress = true;
        }

        private void TSCMBOpenForms_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*
                   Created 17/02/2025 By Roger Williams



            */
            //show form
            Modules.clsView.OpenSelectedForm(this.TSCMBOpenForms.Text);
        }


        private void BTNShowMenu_Click(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams

                   Show menu

            */
            blnShowMenu = true;          
        }


        private void TLSMenu_Leave(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams

                   Hide menu
                 
            */
            blnShowMenu = false;
        }

        private void BTNExit_Click(object sender, EventArgs e)
        {
            /*
                   Created 10/03/2025 By Roger Williams


            */
            this.Close();
        }

        private void TLSMenu_Paint(object sender, PaintEventArgs e)
        {
            /*
                   Created 12/03/2025 By Roger Williams


                   Custom paint event draws text on toolstripmenu
            */


            // Make a rotated rectangle at the origin.
                bounds.Height = 720;
                bounds.Width = 140;
                Rectangle rotated_bounds = new Rectangle(0, 20, bounds.Height, bounds.Width);

                // Rotate.
                e.Graphics.ResetTransform();
                e.Graphics.RotateTransform(-90);

                // Translate to move the rectangle to the correct position.
                e.Graphics.TranslateTransform(bounds.Left, bounds.Bottom, MatrixOrder.Append);

                // Draw the text.
                e.Graphics.DrawString("RogStock 2025", fntTemp, brush, rotated_bounds, string_format);
            
        }

        private void BTNShowHide_Click(object sender, EventArgs e)
        {
            /*
               Created 26/06/2025 By Roger Williams

               shows hides the main menu controls
               

            */


            int intNum = 0;

            blnShowMenu = !blnShowMenu;
            /*
      
            menu panel defaults

            x: 0
            y: 0
            h: 50
            
            sectiion panel defaults

            x: 1
            y: 60
            h: 230

            */


            //process
            if (blnShowMenu)
            {
                for (intNum = 0; intNum != 58; intNum++)
                {
                    this.PANMenu.Height++;
                    this.PANMenu.Update();
                    this.PANOptions.Height++;
                    this.PANOptions.Update();
                }
                for (intNum = 0; intNum != 450; intNum++)
                {
                    this.PANSections.Height++;
                    this.PANSections.Update();
                }

                //remove button border
                this.BTNShowHide.FlatAppearance.BorderSize = 0;
            }
            else
            {
                for (intNum = 0; intNum != 58; intNum++)
                {
                    this.PANMenu.Height--;
                    this.PANMenu.Update();
                    this.PANOptions.Height--;
                    this.PANOptions.Update();
                }
                for (intNum = 0; intNum != 450; intNum++)
                {
                    this.PANSections.Height--;
                    this.PANSections.Update();
                }

                //reset button border
                this.BTNShowHide.FlatAppearance.BorderSize = 1;
            }
        }

        private void BTNShowHide_Paint(object sender, PaintEventArgs e)
        {
            Graphics graTemp = e.Graphics;
            GraphicsState state = graTemp.Save();  //save state
            int intNum = 0;
            Random rndTemp;

            graTemp.ResetTransform();

            // Rotate.
            graTemp.RotateTransform(90);

            // Translate to desired position. Be sure to append
            // the rotation so it occurs after the rotation.
            graTemp.TranslateTransform(27, 8, MatrixOrder.Append);

      //      rndTemp = new Random();
      //      intNum = rndTemp.Next(1,12);


            if (blnShowMenu)
            {
                // Draw the text at the origin.
                graTemp.DrawString("Hide", fntMenu, bruMenu1, 0, 0);
            }
            else
            {
                graTemp.DrawString("Menu", fntMenu, bruMenu1, 0, 0);
            }

                // Restore the graphics state.
                graTemp.Restore(state);
        }

        private void CMBOpenScreens_KeyDown(object sender, KeyEventArgs e)
        {
            /*
               Created 27/06/2025 By Roger Williams


               Stop user entering text
            */
            e.SuppressKeyPress = true;
        }

        private void CMBOpenScreens_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*
                   Created 27/06/2025 By Roger Williams

                   open selected form

            */
                        //show form
            Modules.clsView.OpenSelectedForm(this.CMBOpenScreens.Text);
        }


        //class end
    }
}
