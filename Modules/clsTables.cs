using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RogStock2025.Modules
{
    internal class clsTables
    {
        //tables
        public static readonly string CNST_STR_LOCTRN = "Loc_TRN";
        public static readonly string CNST_STR_LOTTRN = "Lot_TRN";

        public static readonly string CNST_STR_LOGIN = "Login";
        public static readonly string CNST_STR_LOGINCURRENT = "Login_Current";

        public static readonly string CNST_STR_FIND_RELATIONS = "Find_Relations";
        public static readonly string CNST_STR_FIND_FIELDINFO = "Find_FieldInfo";

        public static readonly string CNST_STR_MENU_GROUPS = "Menu_Groups";
        public static readonly string CNST_STR_MENU_MENUITEMS = "Menu_MenuItems";
        public static readonly string CNST_STR_MENU_AREAS = "Menu_Areas";
        public static readonly string CNST_STR_MENU_USERGROUPS = "Menu_UsersGroups";

        public static readonly string CNST_STR_STOCK_LOC = "Stock_Loc";
        public static readonly string CNST_STR_STOCK_LOT = "Stock_Lot";
        public static readonly string CNST_STR_STOCK_ITEMS = "Stock_Items";
        public static readonly string CNST_STR_STOCK_VENDORS = "Stock_Vendors";
        public static readonly string CNST_STR_STOCK_DESCRIPTION = "Stock_Description";
        public static readonly string CNST_STR_STOCK_MEDIA = "Stock_Media";
        public static readonly string CNST_STR_STOCK_PRODUCTFAMILY = "Stock_ProductFamily";
        public static readonly string CNST_STR_STOCK_UOM = "Stock_UOM";

        //select queries
        public static readonly string CNST_STR_SELECT_STOCK_ITEMS = "SELECT * FROM " + CNST_STR_STOCK_ITEMS + " ORDER BY STKI_ItemID;";
        public static readonly string CNST_STR_SELECT_STOCK_DESCRIPTION = "SELECT * FROM " + CNST_STR_STOCK_DESCRIPTION + " ORDER BY STKD_ItemID;";
        public static readonly string CNST_STR_SELECT_STOCK_MEDIA = "SELECT * FROM " + CNST_STR_STOCK_MEDIA + " ORDER BY STKM_ItemID;";
        public static readonly string CNST_STR_SELECT_STOCK_LOC = "SELECT * FROM " + CNST_STR_STOCK_LOC + " ORDER BY LOC_ItemID;";
        public static readonly string CNST_STR_SELECT_STOCK_LOT = "SELECT * FROM " + CNST_STR_STOCK_LOT + " ORDER BY LOT_ItemID;";
        public static readonly string CNST_STR_SELECT_STOCK_UOM = "SELECT * FROM " + CNST_STR_STOCK_UOM + " ORDER BY STKU_Desc";
        public static readonly string CNST_STR_SELECT_STOCK_PRODUCTFAMILY = "SELECT * FROM " + CNST_STR_STOCK_PRODUCTFAMILY + ";";
        public static readonly string CNST_STR_SELECT_LOCTRN = "SELECT * FROM " + CNST_STR_LOCTRN + " ORDER BY LOCT_ItemID;";
        public static readonly string CNST_STR_SELECT_LOTTRN = "SELECT * FROM " + CNST_STR_LOTTRN + " ORDER BY LOTT_ItemID;";

        //find types
        public static readonly string CNST_STR_FINDSTOCKITEM = "FindStockItem";
        public static readonly string CNST_STR_FINDSTOCKDESCRIPTION = "FindStockDescription";
        public static readonly string CNST_STR_FINDLOCTRN = "FindLocTransaction";
        public static readonly string CNST_STR_FINDLOTTRN = "FindLotTransaction";
        public static readonly string CNST_STR_FINDLOC = "FindLocation";
        public static readonly string CNST_STR_FINDLOT = "FindLot";
        public static readonly string CNST_STR_FINDMEDIA = "FindMedia";
        public static readonly string CNST_STR_FINDUOM = "FindUOM";


        //SQl tables schema data - name, key field name
        //primary key list
        public static Dictionary<string, string> dicSQLSchema_PrimaryKey = new Dictionary<string, string>();
        //"secondary key" (most commonly used in form searches is actually second column in table)
        public static Dictionary<string, string> dicSQLSchema_SecondaryKey = new Dictionary<string, string>();
        //"tertiary" key (least commonly used in form searches is actually third column in table)
        public static Dictionary<string, string> dicSQLSchema_TertiaryKey = new Dictionary<string, string>();


        public static string GetPrimaryField(string strWhat)
        {
            /*
                 Created 07/08/2025 By Roger Williams

                 Looks through dicSQLSchema_PrimaryKey for the passed table then returns primary key

            */

            string strTemp = String.Empty;

            Modules.clsTables.dicSQLSchema_PrimaryKey.TryGetValue(strWhat, out strTemp);

            return strTemp;

        }

        public static string GetSecondaryField(string strWhat)
        {
            /*
                 Created 07/08/2025 By Roger Williams

                 Looks through dicSQLSchema_SecondaryKey for the passed table then returns primary key

            */

            string strTemp = String.Empty;

            Modules.clsTables.dicSQLSchema_SecondaryKey.TryGetValue(strWhat, out strTemp);

            return strTemp;

        }

        public static string GetTertiaryField(string strWhat)
        {
            /*
                 Created 07/08/2025 By Roger Williams

                 Looks through dicSQLSchema_TertiaryKey for the passed table then returns primary key

            */

            string strTemp = String.Empty;

            Modules.clsTables.dicSQLSchema_TertiaryKey.TryGetValue(strWhat, out strTemp);

            return strTemp;

        }
    }
}
