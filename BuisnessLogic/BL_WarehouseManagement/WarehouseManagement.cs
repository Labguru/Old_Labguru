using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace BL_WarehouseManagement
{
    public class WarehouseManagement
    {
        #region Property_Variable_Declaration

        //private static WM_MAssignWarehouseToCompany varClsWM_MAssignWarehouseToCompany;
        //private static WM_MStorageBin varClsWM_MStorageBin;
        private static WM_MStorageSection varClsWM_MStorageSection;
        //private static WM_MStorageType varClsWM_MStorageType;
        private static WM_MWarehouse varClsWM_MWarehouse;
        //private static WM_MWarehousePlanning varClsWM_MWarehousePlanning;
        //private static WM_TStockIssue varClsWM_TStockIssue;
        //private static WM_TStockReceipt varClsWM_TStockReceipt;
        //private static WM_TStockReturn varClsWM_TStockReturn;

        #endregion

        #region Property_Declaration

        //public static WM_MAssignWarehouseToCompany ClsWM_MAssignWarehouseToCompany
        //{
        //    get
        //    {
        //        return varClsWM_MAssignWarehouseToCompany;
        //    }
        //}

        //public static WM_MStorageBin ClsWM_MStorageBin
        //{
        //    get
        //    {
        //        return varClsWM_MStorageBin;
        //    }
        //}

        public static WM_MStorageSection ClsWM_MStorageSection
        {
            get
            {
                return varClsWM_MStorageSection;
            }
        }

        //public static WM_MStorageType ClsWM_MStorageType
        //{
        //    get
        //    {
        //        return varClsWM_MStorageType;
        //    }
        //}

        public static WM_MWarehouse ClsWM_MWarehouse
        {
            get
            {
                return varClsWM_MWarehouse;
            }
        }

        //public static WM_MWarehousePlanning ClsWM_MWarehousePlanning
        //{
        //    get
        //    {
        //        return varClsWM_MWarehousePlanning;
        //    }
        //}

        //public static WM_TStockIssue ClsWM_TStockIssue
        //{
        //    get
        //    {
        //        return varClsWM_TStockIssue;
        //    }
        //}

        //public static WM_TStockReceipt ClsWM_TStockReceipt
        //{
        //    get
        //    {
        //        return varClsWM_TStockReceipt;
        //    }
        //}

        //public static WM_TStockReturn ClsWM_TStockReturn
        //{
        //    get
        //    {
        //        return varClsWM_TStockReturn;
        //    }
        //}

        #endregion

        //#region Class_Initialization

        //public static void Initialize_ClsWM_MAssignWarehouseToCompany()
        //{
        //    varClsWM_MAssignWarehouseToCompany = new WM_MAssignWarehouseToCompany();
        //}

        //public static void Initialize_ClsWM_MStorageBin()
        //{
        //    varClsWM_MStorageBin = new WM_MStorageBin();
        //}

        public static void Initialize_ClsWM_MStorageSection()
        {
            varClsWM_MStorageSection = new WM_MStorageSection();
        }

        //public static void Initialize_ClsWM_MStorageType()
        //{
        //    varClsWM_MStorageType = new WM_MStorageType();
        //}


        public static void Initialize_ClsWM_MWarehouse()
        {
            varClsWM_MWarehouse = new WM_MWarehouse();
        }

        //public static void Initialize_ClsWM_MWarehousePlanning()
        //{
        //    varClsWM_MWarehousePlanning = new WM_MWarehousePlanning();
        //}

        //public static void Initialize_ClsWM_TStockIssue()
        //{
        //    varClsWM_TStockIssue = new WM_TStockIssue();
        //}

        //public static void Initialize_ClsWM_TStockReceipt()
        //{
        //    varClsWM_TStockReceipt = new WM_TStockReceipt();
        //}

        //public static void Initialize_ClsWM_TStockReturn()
        //{
        //    varClsWM_TStockReturn = new WM_TStockReturn();
        //}

        //#endregion
    }
}
