using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using System.Collections;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_MItem_Configuration : System.Web.UI.Page
    {
        #region Varibles_Declaration

        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        const byte pconstDataSet_Table_MM_MItemConfiguration = 0;
      
        const byte varConstNewRow = 0;
        const byte varConstPreferedOrganizationUnit = 1;
        const byte varConstPreferedWareHouse = 2;
        const byte varConstPreferedStorageLocation = 3;

        // OU ... First Grid...
        const string pconst_grdItemInformation_OU_Edit = "Edit";
        const string pconst_grdItemInformation_OU_Delete = "Delete";
        const string pconst_grdItemInformation_OU_ItemID = "ItemID";
        const string pconst_grdItemInformation_OU_OrganizationUnitID = "OrganizationUnitID#";
        const string pconst_grdItemInformation_OU_OrganizationUnitCode = "OrganizationUnitCode@";
        const string pconst_grdItemInformation_OU_OrganizationUnit = "OrganizationUnit$";
        //const string pconst_grdItemInformation_OU_OrganizationUnit1 = "OrganizationUnit1";
        const string pconst_grdItemInformation_OU_BusinessProcessID = "BusinessProcessID#";
        const string pconst_grdItemInformation_OU_PreferedOrganizationUnitID = "PreferedOrganizationUnitID";
        const string pconst_grdItemInformation_OU_PreferedOrganizationUnitCode = "PreferedOrganizationUnitCode@";
        const string pconst_grdItemInformation_OU_PreferedOrganizationUnit = "PreferedOrganizationUnit";
        const string pconst_grdItemInformation_OU_PreferedWareHouseID = "PreferedWareHouseID";
        const string pconst_grdItemInformation_OU_PreferedWareHouseCode = "PreferedWareHouseCode@";
        const string pconst_grdItemInformation_OU_PreferedWareHouse = "PreferedWareHouse";
        const string pconst_grdItemInformation_OU_StorageLocationID = "StorageLocationID#";
        const string pconst_grdItemInformation_OU_StorageLocationID_Not_Compulsary = "StorageLocationID";
        
        const string pconst_grdItemInformation_OU_StorageLocationCode = "StorageLocationCode@";
        const string pconst_grdItemInformation_OU_StorageLocation = "StorageLocation";
        const string pconst_grdItemInformation_OU_StockStatusID = "StockStatusID";
        const string pconst_grdItemInformation_OU_StockStatus = "StockStatus";
        const string pconst_grdItemInformation_OU_CompanyID = "CompanyID";
        const string pconst_grdItemInformation_OU_CompanyCode = "CompanyCode@";
        const string pconst_grdItemInformation_OU_Company = "Company";
        const string pconst_grdItemInformation_OU_Company1 = "Company1";
        const string pconst_grdItemInformation_OU_Createdby = "Createdby";
        const string pconst_grdItemInformation_OU_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_OU_Modifiedby = "Modifiedby";
        const string pconst_grdItemInformation_OU_ModificationDate = "ModificationDate";


        const int pconst_grdItemInformation_OU_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_OU_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_OU_ColIndex_ItemID = 2;
        const int pconst_grdItemInformation_OU_ColIndex_OrganizationUnitID = 3;
        const int pconst_grdItemInformation_OU_ColIndex_OrganizationUnitCode = 4;
        const int pconst_grdItemInformation_OU_ColIndex_OrganizationUnit = 5;
        //const int pconst_grdItemInformation_OU_ColIndex_OrganizationUnit1 = 5;
        const int pconst_grdItemInformation_OU_ColIndex_BusinessProcessID = 6;
        const int pconst_grdItemInformation_OU_ColIndex_PreferedOrganizationUnitID = 7;
        const int pconst_grdItemInformation_OU_ColIndex_PreferedOrganizationUnitCode = 8;
        const int pconst_grdItemInformation_OU_ColIndex_PreferedOrganizationUnit = 9;
        const int pconst_grdItemInformation_OU_ColIndex_PreferedWareHouseID = 10;
        const int pconst_grdItemInformation_OU_ColIndex_PreferedWareHouseCode = 11;
        const int pconst_grdItemInformation_OU_ColIndex_PreferedWareHouse = 12;
        const int pconst_grdItemInformation_OU_ColIndex_StorageLocationID = 13;
        const int pconst_grdItemInformation_OU_ColIndex_StorageLocationCode = 14;
        const int pconst_grdItemInformation_OU_ColIndex_StorageLocation = 15;
        const int pconst_grdItemInformation_OU_ColIndex_StockStatusID = 16;
        const int pconst_grdItemInformation_OU_ColIndex_StockStatus = 17;
        const int pconst_grdItemInformation_OU_ColIndex_CompanyID = 18;
        const int pconst_grdItemInformation_OU_ColIndex_CompanyCode = 19;
        const int pconst_grdItemInformation_OU_ColIndex_Company = 20;
        const int pconst_grdItemInformation_OU_ColIndex_Company1 = 21;
        const int pconst_grdItemInformation_OU_ColIndex_Createdby = 22;
        const int pconst_grdItemInformation_OU_ColIndex_CreationDate = 23;
        const int pconst_grdItemInformation_OU_ColIndex_Modifiedby = 24;
        const int pconst_grdItemInformation_OU_ColIndex_ModificationDate = 25;

        // WH... Second Grid...
        const string pconst_grdItemInformation_WH_Select1 = "CheckBoxTemplateColumn";
        const string pconst_grdItemInformation_WH_Select = "Select";
        const string pconst_grdItemInformation_WH_WarehouseID = "WarehouseID";
        const string pconst_grdItemInformation_WH_WarehouseCode = "WarehouseCode";
        const string pconst_grdItemInformation_WH_Warehouse = "Warehouse";
        const string pconst_grdItemInformation_WH_Warehouse1 = "Warehouse1";
        const string pconst_grdItemInformation_WH_StockIsManagedInSubDivison = "StockIsManagedInSubDivison";
        const string pconst_grdItemInformation_WH_StorageSectionID = "StorageSectionID";
        const string pconst_grdItemInformation_WH_StorageSectionCode = "StorageSectionCode@";
        const string pconst_grdItemInformation_WH_StorageSection = "StorageSection";
        const string pconst_grdItemInformation_WH_StockIsManagedInStorageBin = "StockIsManagedInStorageBin";
        const string pconst_grdItemInformation_WH_StorageBinID = "StorageBinID";
        const string pconst_grdItemInformation_WH_StorageBinCode = "StorageBinCode@";
        const string pconst_grdItemInformation_WH_StorageBin = "StorageBin";
        const string pconst_grdItemInformation_WH_StockStatusID = "StockStatusID";
        const string pconst_grdItemInformation_WH_StockStatus = "StockStatus";
        const string pconst_grdItemInformation_WH_CompanyID = "CompanyID";
        const string pconst_grdItemInformation_WH_CompanyCode = "CompanyCode";
        const string pconst_grdItemInformation_WH_Company = "Company";
        const string pconst_grdItemInformation_WH_Company1 = "Company1";
        const string pconst_grdItemInformation_WH_Createdby = "Createdby";
        const string pconst_grdItemInformation_WH_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_WH_Modifiedby = "Modifiedby";
        const string pconst_grdItemInformation_WH_ModificationDate = "ModificationDate";

        const int pconst_grdItemInformation_WH_ColIndex_Select = 0;
        const int pconst_grdItemInformation_WH_ColIndex_WareHouseID = 1;
        const int pconst_grdItemInformation_WH_ColIndex_WareHouseCode = 2;
        const int pconst_grdItemInformation_WH_ColIndex_WareHouse = 3;
        const int pconst_grdItemInformation_WH_ColIndex_WareHouse1 = 4;
        const int pconst_grdItemInformation_WH_ColIndex_StockIsManagedInSubDivison = 5;
        const int pconst_grdItemInformation_WH_ColIndex_StorageSectionID = 6;
        const int pconst_grdItemInformation_WH_ColIndex_StorageSectionCode = 7;
        const int pconst_grdItemInformation_WH_ColIndex_StorageSection = 8;
        const int pconst_grdItemInformation_WH_ColIndex_StockIsManagedInStorageBin = 9;
        const int pconst_grdItemInformation_WH_ColIndex_StorageBinID = 10;
        const int pconst_grdItemInformation_WH_ColIndex_StorageBinCode = 11;
        const int pconst_grdItemInformation_WH_ColIndex_StorageBin = 12;
        const int pconst_grdItemInformation_WH_ColIndex_StockStatusID = 13;
        const int pconst_grdItemInformation_WH_ColIndex_StockStatus = 14;
        const int pconst_grdItemInformation_WH_ColIndex_CompanyID = 15;
        const int pconst_grdItemInformation_WH_ColIndex_CompanyCode = 16;
        const int pconst_grdItemInformation_WH_ColIndex_Company = 17;
        const int pconst_grdItemInformation_WH_ColIndex_Company1 = 18;
        const int pconst_grdItemInformation_WH_ColIndex_Createdby = 19;
        const int pconst_grdItemInformation_WH_ColIndex_CreationDate = 20;
        const int pconst_grdItemInformation_WH_ColIndex_Modifiedby = 21;
        const int pconst_grdItemInformation_WH_ColIndex_ModificationDate = 22;

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varItemID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_Warehouse = new DataSet();
            try
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_MItem_Configuration_OU_Search(varItemID);
                SQL_MyDataSet_Detail_Information_Warehouse = objWS_MaterialManagement.MM_MItem_Configuration_WH_Search(varItemID);
                Session["Item_Configuration_OU"] = SQL_MyDataSet_Detail_Information;
                Session["Item_Configuration_WH"] = SQL_MyDataSet_Detail_Information_Warehouse;

                if ((BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["Item_Configuration_OU"] as DataSet).Tables[0], pconst_grdItemInformation_OU_Edit) == true) || (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["Item_Configuration_WH"] as DataSet).Tables[0], pconst_grdItemInformation_WH_Select) == true))
                {
                    ViewState["ScreenInEditMode"] = true;
                }
                else
                {
                    ViewState["ScreenInEditMode"] = false;
                }
                Set_Operation_Button();

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(int varItemID)
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                if (Search_Detail_Information(varItemID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation_OU.DataSource = (DataSet)Session["Item_Configuration_OU"];
                    grdItemInformation_OU.VirtualItemCount = (Session["Item_Configuration_OU"] as DataSet).Tables[0].Rows.Count;
                    grdItemInformation_OU.CurrentPageIndex = 0;
                    grdItemInformation_OU.DataBind();

                    grdItemInformation_WH.DataSource = (DataSet)Session["Item_Configuration_WH"];
                    grdItemInformation_WH.DataBind();

                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["SalesOrganizationInfo_Edit_Row_Warehouse"] = true;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                //BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MM_MItem_Configuration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_MItem_Configuration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, false);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MM_MItem_Configuration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_MItem_Configuration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvCode.ErrorMessage = (Session["MM_MItem_Configuration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                hdfItemID.Value = "";
                txtCode.Text = "";
                txtDescription.Text = "";
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value));

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information_OU = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_WH = new DataSet();
            SQL_MyDataSet_Detail_Information_OU = (DataSet)Session["Item_Configuration_OU"];
            SQL_MyDataSet_Detail_Information_WH = (DataSet)Session["Item_Configuration_WH"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataTable Sql_MYDatatable = new DataTable();
            try
            {
                //if ((BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["Item_Configuration_OU"] as DataSet).Tables[0], pconst_grdItemInformation_OU_Select) == false) && (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["Item_Configuration_WH"] as DataSet).Tables[0], pconst_grdItemInformation_WH_Select) == false))
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation_OU);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //for (int i = 0; i < SQL_MyDataSet_Detail_Information_OU.Tables[0].Rows.Count; i++)
                //{
                //    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_OU.Tables[0].Rows[i][pconst_grdItemInformation_OU_Delete]) == false)
                //    {
                //        if ((Convert.ToString((SQL_MyDataSet_Detail_Information_OU.Tables[0].Rows[i][pconst_grdItemInformation_OU_StorageLocationID])) == BL_Common.Common.Const_Zero_Value_In_String_DataType) || ((SQL_MyDataSet_Detail_Information_OU.Tables[0].Rows[i][pconst_grdItemInformation_OU_StorageLocationID].ToString())) == "")
                //        {
                //            ajxmngr.Alert((Session["MM_MItem_Configuration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                //            if (objLogin_Information.MultiLanguageSupported == true)
                //            {
                //                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation_OU, i, pconst_grdItemInformation_OU_StorageLocationCode, true);
                //            }
                //            else
                //            {
                //                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation_OU, i, pconst_grdItemInformation_OU_StorageLocation, true);
                //            }
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //    else if (Convert.ToString((SQL_MyDataSet_Detail_Information_OU.Tables[0].Rows[i][pconst_grdItemInformation_OU_StorageLocationID])) != "")
                //    {
                //        if (Convert.ToString((SQL_MyDataSet_Detail_Information_OU.Tables[0].Rows[i][pconst_grdItemInformation_OU_StorageLocationID])) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //        {
                //            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_OU.Tables[0].Rows[i][pconst_grdItemInformation_OU_Edit]) == false)
                //            {
                //                ajxmngr.Alert((Session["MM_MItem_Configuration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                //                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation_OU, i, pconst_grdItemInformation_OU_Edit, true);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //        }
                //    }
                //}
                if ((grdItemInformation_OU.EditItems.Count != 0) || (grdItemInformation_OU.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation_OU);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["Item_Configuration_OU"] as DataSet).Tables[0], pconst_grdItemInformation_OU_OrganizationUnitCode, pconst_grdItemInformation_OU_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation_OU);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation_OU, (Session["Item_Configuration_OU"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_OU_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_OU_ColIndex_OrganizationUnitID, pconst_grdItemInformation_OU_ColIndex_BusinessProcessID, pconst_grdItemInformation_OU_ColIndex_StockStatusID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation_OU);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_Select]) == true)
                    {
                        if ((Convert.ToString((SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_StorageSectionID])) == BL_Common.Common.Const_Zero_Value_In_String_DataType) || ((SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_StorageSectionID].ToString())) == "")
                        {
                            ajxmngr.Alert((Session["MM_MItem_Configuration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation_WH, i, pconst_grdItemInformation_WH_StorageSectionCode, true);
                            }
                            else
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation_WH, i, pconst_grdItemInformation_WH_StorageSection, true);
                            }
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        else if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_StockIsManagedInStorageBin]) == true)
                        {
                            if ((Convert.ToString((SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_StorageBinID])) == BL_Common.Common.Const_Zero_Value_In_String_DataType) || ((SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_StorageBinID].ToString())) == "")
                            {
                                ajxmngr.Alert((Session["MM_MItem_Configuration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation_WH, i, pconst_grdItemInformation_WH_StorageBinCode, false);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation_WH, i, pconst_grdItemInformation_WH_StorageBin, false);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                    else if (Convert.ToString((SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_StorageSectionID])) != "")
                    {
                        if (Convert.ToString((SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_StorageSectionID])) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_Select]) == false)
                            {
                                ajxmngr.Alert((Session["MM_MItem_Configuration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation_WH, i, pconst_grdItemInformation_WH_Select1, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            else if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_StockIsManagedInStorageBin]) == true)
                            {
                                if ((Convert.ToString((SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_StorageBinID])) == BL_Common.Common.Const_Zero_Value_In_String_DataType) || ((SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_StorageBinID].ToString())) == "")
                                {
                                    ajxmngr.Alert((Session["MM_MItem_Configuration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation_WH, i, pconst_grdItemInformation_WH_StorageBinCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation_WH, i, pconst_grdItemInformation_WH_StorageBin, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #region Update_Into_Detail_DataSet_OU

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_OU()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_Warehouse = new DataSet();
            try
            {
                //SQL_MyDataSet_Detail_Information = (DataSet)Session["Item_Configuration_OU"];

                //for (int i = 0; i < grdItemInformation_OU.Items.Count; i++)
                //{
                //    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OU_Select] = (grdItemInformation_OU.Items[i][pconst_grdItemInformation_OU_Select].FindControl("chkSelectAll") as CheckBox).Checked;
                //    // SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OU_Select] = (grdItemInformation_OU.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                //    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OU_StorageLocationID] = Convert.ToInt32((grdItemInformation_OU.Items[i][pconst_grdItemInformation_OU_StorageLocationID].Controls[0] as RadNumericTextBox).Text);
                //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OU_StorageLocationID] = Convert.ToInt32((grdItemInformation_OU.Items[i][pconst_grdItemInformation_OU_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdItemInformation_OU.Items[i][pconst_grdItemInformation_OU_StorageLocationID].Controls[0] as RadNumericTextBox).Text);
                //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OU_StorageLocationCode.Remove(pconst_grdItemInformation_OU_StorageLocationCode.IndexOf("@"))] = (grdItemInformation_OU.Items[i][pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).Text;
                //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OU_StorageLocation] = (grdItemInformation_OU.Items[i][pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).Text;
                //}

                //SQL_MyDataSet_Detail_Information.AcceptChanges();
                //Session["Item_Configuration_OU"] = SQL_MyDataSet_Detail_Information;

                SQL_MyDataSet_Detail_Information_Warehouse = (DataSet)Session["Item_Configuration_WH"];

                for (int i = 0; i < grdItemInformation_WH.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information_Warehouse.Tables[0].Rows[i][pconst_grdItemInformation_WH_Select] = (grdItemInformation_WH.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information_Warehouse.Tables[0].Rows[i][pconst_grdItemInformation_WH_StorageSectionID] = Convert.ToInt32((grdItemInformation_WH.Items[i][pconst_grdItemInformation_WH_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdItemInformation_WH.Items[i][pconst_grdItemInformation_WH_StorageSectionID].Controls[0] as RadNumericTextBox).Text);
                    SQL_MyDataSet_Detail_Information_Warehouse.Tables[0].Rows[i][pconst_grdItemInformation_WH_StorageSectionCode.Remove(pconst_grdItemInformation_WH_StorageSectionCode.IndexOf("@"))] = (grdItemInformation_WH.Items[i][pconst_grdItemInformation_WH_StorageSectionCode].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information_Warehouse.Tables[0].Rows[i][pconst_grdItemInformation_WH_StorageSection] = (grdItemInformation_WH.Items[i][pconst_grdItemInformation_WH_StorageSection].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information_Warehouse.Tables[0].Rows[i][pconst_grdItemInformation_WH_StorageBinID] = Convert.ToInt32((grdItemInformation_WH.Items[i][pconst_grdItemInformation_WH_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdItemInformation_WH.Items[i][pconst_grdItemInformation_WH_StorageBinID].Controls[0] as RadNumericTextBox).Text);
                    SQL_MyDataSet_Detail_Information_Warehouse.Tables[0].Rows[i][pconst_grdItemInformation_WH_StorageBinCode.Remove(pconst_grdItemInformation_WH_StorageBinCode.IndexOf("@"))] = (grdItemInformation_WH.Items[i][pconst_grdItemInformation_WH_StorageBinCode].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information_Warehouse.Tables[0].Rows[i][pconst_grdItemInformation_WH_StorageBin] = (grdItemInformation_WH.Items[i][pconst_grdItemInformation_WH_StorageBin].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information_Warehouse.Tables[0].Rows[i][pconst_grdItemInformation_WH_StockIsManagedInStorageBin] = (grdItemInformation_WH.Items[i][pconst_grdItemInformation_WH_StockIsManagedInStorageBin].Controls[0] as CheckBox).Checked;
                }

                SQL_MyDataSet_Detail_Information_Warehouse.AcceptChanges();
                Session["Item_Configuration_WH"] = SQL_MyDataSet_Detail_Information_Warehouse;

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }
        #endregion

        private void SetSelectColumn1()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["Item_Configuration_WH"] as DataSet;
            for (int i = 0; i < grdItemInformation_WH.MasterTableView.Items.Count; i++)
            {
                (grdItemInformation_WH.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_WH_Select]);
            }
        }

        private void SetSelectColumn()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["Item_Configuration_OU"] as DataSet;
            for (int i = 0; i < grdItemInformation_OU.MasterTableView.Items.Count; i++)
            {
                //(grdItemInformation_OU.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OU_Select]);
            }
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration);
                    Session["MM_MItem_Configuration_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, hlnkHelp);

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.LoginLanguageID != (byte)BL_Common.Common.Enum_Auto_Common_Language.English))
                    {
                    //  BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmReorderConfiguration);
                    }

                    txtCode.Text = Server.UrlDecode(Request.QueryString["Code"].ToString());
                    txtDescription.Text = Server.UrlDecode(Request.QueryString["Description"].ToString());

                    if (Request.QueryString["ItemID"] != null)
                    {
                        hdfItemID.Value = Request.QueryString["ItemID"].ToString();
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value));
                    }
                    else
                    {
                        hdfItemID.Value = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value));
                    }

                    ViewState["DataSet_RowCounter"] = -1;
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Validator_Error_Message();

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            //grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_OrganizationUnit1].Visible = true;
                            grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_Company1].Visible = true;

                            grdItemInformation_WH.Columns[pconst_grdItemInformation_WH_ColIndex_WareHouse1].Visible = true;
                            grdItemInformation_WH.Columns[pconst_grdItemInformation_WH_ColIndex_Company1].Visible = true;
                        }
                        else
                        {
                            //grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_OrganizationUnit1].Visible = false;
                            grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_Company1].Visible = false;

                            grdItemInformation_WH.Columns[pconst_grdItemInformation_WH_ColIndex_WareHouse1].Visible = false;
                            grdItemInformation_WH.Columns[pconst_grdItemInformation_WH_ColIndex_Company1].Visible = false;
                        }
                    }
                    else
                    {
                        grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_OrganizationUnitCode].Visible = false;
                        grdItemInformation_WH.Columns[pconst_grdItemInformation_WH_ColIndex_WareHouseCode].Visible = false;

                        grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_CompanyCode].Visible = false;
                        grdItemInformation_WH.Columns[pconst_grdItemInformation_WH_ColIndex_CompanyCode].Visible = false;

                        if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                        {
                            //grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_OrganizationUnit1].Visible = false;
                            grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_Company1].Visible = false;

                            grdItemInformation_WH.Columns[pconst_grdItemInformation_WH_ColIndex_WareHouse1].Visible = false;
                            grdItemInformation_WH.Columns[pconst_grdItemInformation_WH_ColIndex_Company1].Visible = false;
                        }
                    }

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_MaterialManagement = null;
                }
            }
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seven, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, txtCode.Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Seven);

            hdfItemID.Value = My_DataRow["ID"].ToString();
            txtCode.Text = My_DataRow["Code"].ToString();
            txtDescription.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value));
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
        }

        //protected void txtStorageLocation_TextChanged(object sender, EventArgs e)
        //{
        //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
        //DataRow My_DataRow = null;
        //string[] varItemIndex = hdfSearchComponent.Value.Split(new Char[] { ',' });

        //if (hdfSearchComponent.Value != "")
        //{
        //    int varOrganizationUnitID = Convert.ToInt32((grdItemInformation_OU.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_OU_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text);

        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_OU_StorageLocationCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.ToString(), varOrganizationUnitID, false, false, BL_Common.Common.Enum_SituationID.None);
        //    (grdItemInformation_OU.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_OU_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        //    (grdItemInformation_OU.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
        //    (grdItemInformation_OU.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
        //    ViewState["SearchComponentButtonClicked"] = false;
        //}

        private void Set_Receiving_Locations_Conditionaly(GridEditableItem varGridItem,short varSoftWareSubcomponent)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (varSoftWareSubcomponent)
            {
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockissue_OU:
               // case (short)BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSaleReturn:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockReceipt_OU:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Stock_Status_Conversion_OU:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferReceipt_OU:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock_OU:
              //  case (short)BL_Common.Common.Enum_SoftwareSubComponent.OU_TDirectSale:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment_OU:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt:

                    {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                                (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                                (varGridItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox));
                
                            }
                            else
                            {
                                (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                                (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                
                                (varGridItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox));
                
                            }

                            grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_OU_StorageLocationID;
                        
                    }
                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn:
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice:
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                            (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                            (varGridItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox));
                
                        }
                        else
                        {
                            (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                            (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                            (varGridItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox));
                        }

                        grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_OU_StorageLocationID;
                    }
                    break;
                

                
            }
        }
        private void Set_Receiving_Locations(GridEditableItem varGridItem, byte varCase)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (varCase)
            {
                case varConstPreferedOrganizationUnit:
                    {
                        if (
                            (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "" ||
                            (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType
                            )
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                (varGridItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            }
                            else
                            {
                                (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                (varGridItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            }

                            grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_OU_StorageLocationID;
                        }
                        else
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                if (
                                    (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitID].Controls[0] as RadNumericTextBox).Text != (varGridItem[pconst_grdItemInformation_OU_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text)
                                {
                                    (varGridItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).ReadOnly = true;
                                    (varGridItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                    grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_OU_StorageLocationID;
                       
                                }
                                else
                                {
                                    (varGridItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).ReadOnly = false;
                                    (varGridItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                }
                            }
                            else
                            {
                                (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                if (
                                    (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitID].Controls[0] as RadNumericTextBox).Text != (varGridItem[pconst_grdItemInformation_OU_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text)
                                {
                                    (varGridItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).ReadOnly = true;
                                    (varGridItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                    grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_OU_StorageLocationID;
                       
                                }
                                else
                                {
                                    (varGridItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).ReadOnly = false;
                                    (varGridItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                }
                            }

                            if (
                            (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitID].Controls[0] as RadNumericTextBox).Text != (varGridItem[pconst_grdItemInformation_OU_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text)
                            {
                                grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_OU_StorageLocationID_Not_Compulsary;
                            }
                            else
                            {
                                grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_OU_StorageLocationID;
                            }
                        }
                    }
                    break;

                case varConstPreferedWareHouse:
                    {
                        if (
                             (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouseID].Controls[0] as RadNumericTextBox).Text == "" ||
                             (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouseID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType
                             )
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                (varGridItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            }
                            else
                            {
                                (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                (varGridItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            }
                            grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_OU_StorageLocationID;
                        }
                        else
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                (varGridItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            }
                            else
                            {
                                (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                (varGridItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            }

                            grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_OU_StorageLocationID_Not_Compulsary;
                        }
                    }
                    break;
                case varConstPreferedStorageLocation:
                    {
                        if (
                            (varGridItem[grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ||
                            (varGridItem[grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType
                            )
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            }
                            else
                            {
                                (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            }
                            if (
                            (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitID].Controls[0] as RadNumericTextBox).Text != (varGridItem[pconst_grdItemInformation_OU_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text)
                            {
                                grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_OU_StorageLocationID_Not_Compulsary;
                            }
                            else
                            {
                                grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_OU_StorageLocationID;
                            }
                        }
                        else
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            }
                            else
                            {
                                (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                                (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            }

                            grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_OU_StorageLocationID_Not_Compulsary;
                        }
                    }
                    break;

                case varConstNewRow:
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            (varGridItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        }
                        else
                        {
                            (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            (varGridItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).ReadOnly = false;
                            (varGridItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        }

                        grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_OU_StorageLocationID;
                    }
                    break;
            }
        }
        protected void txtStorageLocation_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;

            int varOrganizationUnitID = Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_OU_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_OU_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text);

            if (varOrganizationUnitID != 0)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_OU_StorageLocationCode.ToString()), out My_DataRow,
                    0, (sender as TextBox).Text, varOrganizationUnitID, false, false, BL_Common.Common.Enum_SituationID.None);

                //(varGridEditableItem[pconst_grdItemInformation_OU_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                ViewState["SearchComponentButtonClicked"] = false;

                Set_Receiving_Locations(varGridEditableItem, varConstPreferedStorageLocation);
                if ((varGridEditableItem[grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text == "")
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OU_StockStatusID].Controls[0] as RadComboBox));
                }
            }
            else
            {
                ajxmngr.Alert((Session["MM_MItem_Configuration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OU_OrganizationUnitCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OU_OrganizationUnit].Controls[0] as TextBox));
                }
            }

            hdfSearchComponent.Value = "";
        }

        protected void txtOrganizationUnit_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_OU_OrganizationUnitCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, (sender as TextBox).Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_OU_OrganizationUnitCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, (sender as TextBox).Text);
            (varGridEditableItem[pconst_grdItemInformation_OU_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_OU_OrganizationUnitCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_OU_OrganizationUnit].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            (varGridEditableItem[grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).Text = "";

            if (((varGridEditableItem[pconst_grdItemInformation_OU_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OU_BusinessProcessID].Controls[0] as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            hdfSearchComponent.Value = "";

        }

        protected void txtPreferedOrganizationUnit_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_OU_PreferedOrganizationUnitCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, (sender as TextBox).Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

            (varGridEditableItem[grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).Text ="";
            (varGridEditableItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).Text = "";
           
            Set_Receiving_Locations(varGridEditableItem, varConstPreferedOrganizationUnit);
            if ((varGridEditableItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox));
                }
            }
            else
            {
                if ((varGridEditableItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitID].Controls[0] as RadNumericTextBox).Text == (varGridEditableItem[pconst_grdItemInformation_OU_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text)
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OU_StockStatusID].Controls[0] as RadComboBox));
                }
            }
            hdfSearchComponent.Value = "";
            
    }

        protected void txtPreferedWareHouse_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_OU_PreferedWareHouseCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, (sender as TextBox).Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_OU_PreferedWareHouseCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, (sender as TextBox).Text.Trim(), 0, false, true, false, true, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdItemInformation_OU_PreferedWareHouseID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).Text = "";

            ViewState["SearchComponentButtonClicked"] = false;

            Set_Receiving_Locations(varGridEditableItem, varConstPreferedWareHouse);
            if ((varGridEditableItem[pconst_grdItemInformation_OU_PreferedWareHouseID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox));
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_OU_StockStatusID].Controls[0] as RadComboBox));
            }

            hdfSearchComponent.Value = "";


        }


        protected void txtStorageSection_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;

            string[] varItemIndex = hdfSearchComponent.Value.Split(new Char[] { ',' });

            if (hdfSearchComponent.Value != "")
            {
                int varWarehouseID = Convert.ToInt32((grdItemInformation_WH.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_WH_WarehouseID].Controls[0] as RadNumericTextBox).Text);

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_WH_StorageSectionCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.Trim(), varWarehouseID, false, true, false, true, BL_Common.Common.Enum_SituationID.None);

                (grdItemInformation_WH.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_WH_StorageSectionID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (grdItemInformation_WH.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_WH_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (grdItemInformation_WH.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_WH_StorageSection].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                (grdItemInformation_WH.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_WH_StockIsManagedInStorageBin].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["StockIsManagedInStorageBin"].ToString() == "" ? false : My_DataRow["StockIsManagedInStorageBin"]);

                ViewState["SearchComponentButtonClicked"] = false;

                if ((grdItemInformation_WH.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_WH_StorageSectionID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    (grdItemInformation_WH.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_WH_StorageBinID].Controls[0] as RadNumericTextBox).Text = "";
                    (grdItemInformation_WH.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_WH_StorageBinCode].Controls[0] as TextBox).Text = "";
                    (grdItemInformation_WH.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_WH_StorageBin].Controls[0] as TextBox).Text = "";
                }
            }
        }

        protected void txtStorageBin_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;

            string[] varItemIndex = hdfSearchComponent.Value.Split(new Char[] { ',' });
            if (hdfSearchComponent.Value != "")
            {
                if (Convert.ToInt32((grdItemInformation_WH.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_WH_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdItemInformation_WH.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_WH_StorageSectionID].Controls[0] as RadNumericTextBox).Text) != 0)
                {
                    int varStorageSectionID = Convert.ToInt32((grdItemInformation_WH.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_WH_StorageSectionID].Controls[0] as RadNumericTextBox).Text);

                    if ((varGridEditableItem[pconst_grdItemInformation_WH_StorageSectionID].Controls[0] as RadNumericTextBox).Text != "")
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_WH_StorageBinCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.Trim(), varStorageSectionID, false, false, BL_Common.Common.Enum_SituationID.None);

                        (grdItemInformation_WH.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_WH_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                        (grdItemInformation_WH.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_WH_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                        (grdItemInformation_WH.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_WH_StorageBin].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                        ViewState["SearchComponentButtonClicked"] = false;
                    }
                }
                else
                {
                    ajxmngr.Alert((Session["MM_MItem_Configuration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation_WH.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_WH_StorageBinCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation_WH.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdItemInformation_WH_StorageBin].Controls[0] as TextBox));
                    }
                }
            }
        }

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        #region Operation Butons Click....

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Update_Into_Detail_DataSet_OU() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    string varSalesOrganizationIDCode = "";
                    int varError_Number = 0;
                    try
                    {
                        varError_Number = objWS_MaterialManagement.MM_MItem_Configuration_OU_Save(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), (DataSet)Session["Item_Configuration_OU"], (DataSet)Session["Item_Configuration_WH"]);
                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value));
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString() + " " + varSalesOrganizationIDCode;
                        }
                        //$$$ If insert into database is not sucessful
                        else
                        {
                            //$$$ If Unique Key Violation 
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_MaterialManagement = null;
                    }
                }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
                ViewState["Delete_Confirmation"] = true;
                return;
            }
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            {
                ViewState["Delete_Confirmation"] = false;
                if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                {
                    hdfSoftwareSubComponentID.Value = "";
                    return;
                }
                hdfSoftwareSubComponentID.Value = "";
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    //$$$ If delete from dataset is successful
                    varError_Number = objWS_MaterialManagement.MM_MItem_Configuration_Delete(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value));

                    if (varError_Number == 0)
                    {
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value));
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    }
                }
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_MaterialManagement = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value));
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
        }

        #endregion

        #region Grid Events......

        protected void grd_OU_ToggleRowSelection(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((sender as CheckBox).Checked == false)
            {
                (grdItemInformation_OU.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdItemInformation_OU_StorageLocationID].Controls[0] as RadNumericTextBox).Text = "0";
                (grdItemInformation_OU.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).Text = "";
                (grdItemInformation_OU.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).Text = "";
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation_OU.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation_OU.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox));
                }
            }
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }
        protected void grd_OU_ToggleSelectedState(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DisableSelectAll_UserMappingInfo"]) == false)
            {
                if ((sender as CheckBox).Checked)
                {
                    foreach (GridDataItem dataItem in grdItemInformation_OU.MasterTableView.Items)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
                else
                {
                    foreach (GridDataItem dataItem in grdItemInformation_OU.MasterTableView.Items)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
        }

        protected void grd_WH_ToggleRowSelection(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((sender as CheckBox).Checked == false)
            {
                (grdItemInformation_WH.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdItemInformation_WH_StorageSectionID].Controls[0] as RadNumericTextBox).Text = "0";
                (grdItemInformation_WH.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdItemInformation_WH_StorageSectionCode].Controls[0] as TextBox).Text = "";
                (grdItemInformation_WH.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdItemInformation_WH_StorageSection].Controls[0] as TextBox).Text = "";

                (grdItemInformation_WH.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdItemInformation_WH_StorageBinID].Controls[0] as RadNumericTextBox).Text = "0";
                (grdItemInformation_WH.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdItemInformation_WH_StorageBinCode].Controls[0] as TextBox).Text = "";
                (grdItemInformation_WH.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdItemInformation_WH_StorageBin].Controls[0] as TextBox).Text = "";
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation_WH.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdItemInformation_WH_StorageSectionCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation_WH.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdItemInformation_WH_StorageSection].Controls[0] as TextBox));
                }
            }
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }
        protected void grd_WH_ToggleSelectedState(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DisableSelectAll_UserMappingInfo"]) == false)
            {
                if ((sender as CheckBox).Checked)
                {
                    foreach (GridDataItem dataItem in grdItemInformation_WH.MasterTableView.Items)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
                else
                {
                    foreach (GridDataItem dataItem in grdItemInformation_WH.MasterTableView.Items)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
        }

        protected void grdItemInformation_OU_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["Item_Configuration_OU"] = null;
                Session["Item_Configuration_OU"] = (Session["Item_Configuration_OU_Original"] as DataSet).Copy();
            }

            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {

                    if (grdItemInformation_OU.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }

        }


        #region Update_Single_Row_In_Dataset

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Item_Configuration_OU"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation_OU.PageSize * grdItemInformation_OU.CurrentPageIndex) + e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, (grdItemInformation_OU.PageSize * grdItemInformation_OU.CurrentPageIndex) + e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Item.OwnerTableView.IsItemInserted)
                        {
                            DataSet_Row[pconst_grdItemInformation_OU_Delete] = false;
                            DataSet_Row[pconst_grdItemInformation_OU_ItemID] = 0;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                            Session["Item_Configuration_OU"] = SQL_MyDataSet_Detail_Information;
                            grdItemInformation_OU.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                        }
                        else
                        {
                            DataSet_Row[pconst_grdItemInformation_OU_Edit] = true;
                            Session["Item_Configuration_OU"] = SQL_MyDataSet_Detail_Information;
                        }

                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + (grdItemInformation_OU.PageSize * grdItemInformation_OU.CurrentPageIndex) + e.Item.ItemIndex + ", " + grdItemInformation_OU.Items.Count + " );", true);
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Item_Configuration_OU"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation_OU.PageSize * grdItemInformation_OU.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdItemInformation_OU_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation_OU.PageSize * grdItemInformation_OU.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdItemInformation_OU_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation_OU.PageSize * grdItemInformation_OU.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdItemInformation_OU_Delete].ToString()));
                    Session["Item_Configuration_OU"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varRowIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdItemInformation_OU_OrganizationUnitID)
                {
                    ajxmngr.Alert((Session["MM_MItem_Configuration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation_OU, varRowIndex, pconst_grdItemInformation_OU_OrganizationUnitCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation_OU, varRowIndex, pconst_grdItemInformation_OU_OrganizationUnit, false);
                    
                    }
                }
                if (varColumnUniqueName == pconst_grdItemInformation_OU_BusinessProcessID)
                {
                    ajxmngr.Alert((Session["MM_MItem_Configuration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation_OU, varRowIndex, pconst_grdItemInformation_OU_BusinessProcessID, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_OU_StorageLocationID)
                {
                    ajxmngr.Alert((Session["MM_MItem_Configuration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    //BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation_OU, varRowIndex, pconst_grdItemInformation_OU_StorageLocationID, false);
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation_OU, varRowIndex, pconst_grdItemInformation_OU_StorageLocationCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation_OU, varRowIndex, pconst_grdItemInformation_OU_StorageLocation, false);

                    }
                }
                
                if (varColumnUniqueName == pconst_grdItemInformation_OU_StockStatusID)
                {
                    ajxmngr.Alert((Session["MM_MItem_Configuration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation_OU, varRowIndex, pconst_grdItemInformation_OU_StockStatusID, false);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void grdItemInformation_OU_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation_OU.DataSource = (DataSet)Session["Item_Configuration_OU"];
            }

        }
        protected void grdItemInformation_OU_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdItemInformation_OU.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation_OU, (Session["Item_Configuration_OU"] as DataSet).Tables[pconstDataSet_Table_MM_MItemConfiguration], pconst_grdItemInformation_OU_Edit, pconst_grdItemInformation_OU_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, true, null, grdItemInformation_OU, pconst_grdItemInformation_OU_CreationDate, pconst_grdItemInformation_OU_ModificationDate);
          
        }
        protected void grdItemInformation_OU_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            if ((grdItemInformation_OU.EditItems.Count != 0) || (grdItemInformation_OU.MasterTableView.IsItemInserted == true))
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                e.Canceled = true;
                return;
            }

            ViewState["Set_Edit_Delete_Column"] = true;
            grdItemInformation_OU.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation_OU);
        }

        protected void grdItemInformation_WH_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation_OU.DataSource = (DataSet)Session["Item_Configuration_WH"];
            }

        }
        protected void grdItemInformation_WH_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SalesOrganizationInfo_Edit_Row_Warehouse"]) == true)
            {
                for (int i = 0; i < grdItemInformation_WH.Items.Count; i++)
                {
                    if (i < grdItemInformation_WH.Items.Count)
                    {
                        grdItemInformation_WH.Items[i].Edit = true;
                    }
                }
                grdItemInformation_WH.Rebind();
                SetSelectColumn1();
                ViewState["SalesOrganizationInfo_Edit_Row_Warehouse"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, true, null, grdItemInformation_WH, pconst_grdItemInformation_WH_CreationDate, pconst_grdItemInformation_WH_ModificationDate);
          
        }

        protected void grdItemInformation_OU_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdItemInformation_OU_Row"] = e;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_OrganizationUnitCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_OrganizationUnitCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_OrganizationUnitCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_OU_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation_OU.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPreferedOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_OU_PreferedOrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation_OU.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPreferedWareHouse_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_OU_PreferedWareHouseCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation_OU.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_OU_StorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation_OU.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_OrganizationUnit].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_OrganizationUnit].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_OrganizationUnit].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_OU_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation_OU.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).TextChanged += new EventHandler(txtPreferedOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_OU_PreferedOrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation_OU.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPreferedWareHouse_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_OU_PreferedWareHouseCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation_OU.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_OU_StorageLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation_OU.ID);
                }
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_BusinessProcessID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_BusinessProcessID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbBusinessProcess_SelectedIndexChanged);

            }
        }
        protected void cmbBusinessProcess_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            Set_Receiving_Locations_Conditionaly(varGridEditableItem, Convert.ToInt16((sender as RadComboBox).SelectedValue));

            (varGridEditableItem[grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).Text = "";

            (varGridEditableItem[grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_PreferedOrganizationUnitID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).Text = "";

            (varGridEditableItem[grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_PreferedWareHouseID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox).Text = "";
        }

    

        protected void grdItemInformation_WH_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdItemInformation_WH_Row"] = e;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_WH_StorageSectionCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_WH_StorageSectionCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageSection_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, ((e.Item as GridEditableItem)[pconst_grdItemInformation_WH_StorageSectionCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_WH_StorageSectionCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation_WH.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_WH_StorageBinCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_WH_StorageBinCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageBin_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, ((e.Item as GridEditableItem)[pconst_grdItemInformation_WH_StorageBinCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_WH_StorageBinCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation_WH.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_WH_StorageSection].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_WH_StorageSection].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageSection_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, ((e.Item as GridEditableItem)[pconst_grdItemInformation_WH_StorageSection].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_WH_StorageSectionCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation_WH.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_WH_StorageBin].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_WH_StorageBin].Controls[0] as TextBox).TextChanged += new EventHandler(txtStorageBin_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, ((e.Item as GridEditableItem)[pconst_grdItemInformation_WH_StorageBin].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_WH_StorageBinCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation_WH.ID);
                }
            }
        }


        protected void grdItemInformation_OU_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation_OU, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation_OU, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;


                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation_OU, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_OU_OrganizationUnitCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_OU_StockStatusID].Controls[0] as RadComboBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation_OU, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_OU_OrganizationUnitCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_OU_StockStatusID].Controls[0] as RadComboBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation_OU, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_OU_OrganizationUnit].Controls[0] as TextBox), (item[pconst_grdItemInformation_OU_StockStatusID].Controls[0] as RadComboBox));
                }


                //(item[pconst_grdItemInformation_OU_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_OU_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdItemInformation_OU_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdItemInformation_OU_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

               // BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, true, (e.Item as GridEditableItem), grdItemInformation_OU, pconst_grdItemInformation_OU_CreationDate, pconst_grdItemInformation_OU_ModificationDate);
          

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (item[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocation].HeaderStyle.Font.Italic = true;

                    (item[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_PreferedOrganizationUnit].HeaderStyle.Font.Italic = true;

                    (item[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_PreferedWareHouse].HeaderStyle.Font.Italic = true;

                    (item[pconst_grdItemInformation_OU_CompanyCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_OU_CompanyCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdItemInformation_OU_Company].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_OU_Company].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_Company].HeaderStyle.Font.Italic = true;

                }
                else
                {
                    (item[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocation].HeaderStyle.Font.Italic = false;

                    (item[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_PreferedOrganizationUnit].HeaderStyle.Font.Italic = false;

                    (item[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_PreferedWareHouse].HeaderStyle.Font.Italic = false;

                    (item[pconst_grdItemInformation_OU_Company].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_OU_Company].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdItemInformation_OU_Company1].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_OU_Company1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_Company].HeaderStyle.Font.Italic = true;
                    grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_Company1].HeaderStyle.Font.Italic = true;
                }

                (item[pconst_grdItemInformation_OU_CompanyID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginCompanyID.ToString();
                (item[pconst_grdItemInformation_OU_CompanyCode].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyCode.ToString();
                (item[pconst_grdItemInformation_OU_Company].Controls[0] as TextBox).Text = objLogin_Information.LoginCompany.ToString();

                if (
                    ((item[pconst_grdItemInformation_OU_PreferedOrganizationUnitID].Controls[0] as RadNumericTextBox).Text != "") &&
                    ((item[pconst_grdItemInformation_OU_PreferedOrganizationUnitID].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    )
                {
                    Set_Receiving_Locations(item, varConstPreferedOrganizationUnit);
                }
                else if (
                    ((item[pconst_grdItemInformation_OU_PreferedWareHouseID].Controls[0] as RadNumericTextBox).Text != "") &&
                    ((item[pconst_grdItemInformation_OU_PreferedWareHouseID].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    )
                {
                    Set_Receiving_Locations(item, varConstPreferedWareHouse);
                }
                else if (
                    ((item[grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text != "") &&
                    ((item[grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    )
                {
                    Set_Receiving_Locations(item, varConstPreferedStorageLocation);
                }
                else
                {
                    Set_Receiving_Locations(item, varConstNewRow);
                }

            }
            if (e.Item is GridCommandItem)
            {
                ////BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["MM_MItem_Configuration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            }
        }

        protected void grdItemInformation_WH_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation_WH, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation_WH, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;


                //(item[pconst_grdItemInformation_WH_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_WH_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdItemInformation_WH_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdItemInformation_WH_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

              //  BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, true, (e.Item as GridEditableItem), grdItemInformation_WH, pconst_grdItemInformation_WH_CreationDate, pconst_grdItemInformation_WH_ModificationDate);
          
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (item[pconst_grdItemInformation_WH_StorageSection].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_WH_StorageSection].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    grdItemInformation_WH.Columns[pconst_grdItemInformation_WH_ColIndex_StorageSection].HeaderStyle.Font.Italic = true;

                    (item[pconst_grdItemInformation_WH_StorageBin].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_WH_StorageBin].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    grdItemInformation_WH.Columns[pconst_grdItemInformation_WH_ColIndex_StorageBin].HeaderStyle.Font.Italic = true;

                }
                else
                {
                    (item[pconst_grdItemInformation_WH_StorageSection].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_WH_StorageSection].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    grdItemInformation_WH.Columns[pconst_grdItemInformation_WH_ColIndex_StorageSection].HeaderStyle.Font.Italic = false;

                    (item[pconst_grdItemInformation_WH_StorageBin].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_WH_StorageBin].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    grdItemInformation_WH.Columns[pconst_grdItemInformation_WH_ColIndex_StorageBin].HeaderStyle.Font.Italic = false;
                }
            }
        }

        #endregion

        protected void dsStockStatus_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus, objLogin_Information.LoginLanguageID, false, false);
        }

        protected void dsBusinessProcess_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, objLogin_Information.LoginLanguageID, true);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsBusinessProcess, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration, objLogin_Information.LoginLanguageID, true);
        }

        #region btnSearchComponent & btnrdwinClose....

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            if (hdfSearchComponent.Value != "")
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_OU_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtStorageLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtStorageLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_OU_Row"];
                    if (varGridSearchComponent[3].ToString() == HttpUtility.UrlEncode(pconst_grdItemInformation_OU_PreferedOrganizationUnitCode.ToString()))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtPreferedOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtPreferedOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox), e);
                        }
                    }
                    else if (varGridSearchComponent[3].ToString() == HttpUtility.UrlEncode(pconst_grdItemInformation_OU_OrganizationUnitCode.ToString()))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_OrganizationUnitCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_OrganizationUnit].Controls[0] as TextBox), e);
                        }
                    }

                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_OU_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtPreferedWareHouse_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtPreferedWareHouse_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_WH_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtStorageSection_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_WH_StorageSectionCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtStorageSection_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_WH_StorageSection].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_WH_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtStorageBin_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_WH_StorageBinCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtStorageBin_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_WH_StorageBin].Controls[0] as TextBox), e);
                    }
                }
            }
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_Configuration);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent_Grid.Length == 1)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                        }

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemID);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value));
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation_OU.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_OU_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_OU_StorageLocationCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox);
                                                    //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocationID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    Set_Receiving_Locations((e1.Item as GridEditableItem), varConstPreferedStorageLocation);
                                                    if (((e1.Item as GridEditableItem)[grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox));
                                                        }

                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_StockStatusID].Controls[0] as RadComboBox));
                                                    }
                                                   

                                                }
                                                Session["grdItemInformation_OU_Row"] = null;
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation_OU.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_OU_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_OU_PreferedOrganizationUnitCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedOrganizationUnitID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    
                                                    ((e1.Item as GridEditableItem)[grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).Text = "";
                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).Text = "";
           
            
                                                    if ((((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedOrganizationUnitID].Controls[0] as RadNumericTextBox).Text) != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                                                    }
                                                    hdfSearchComponent.Value = "";
                                                    Set_Receiving_Locations((e1.Item as GridEditableItem), varConstPreferedOrganizationUnit);
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedOrganizationUnitID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedOrganizationUnitCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedOrganizationUnit].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedOrganizationUnitID].Controls[0] as RadNumericTextBox).Text == ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text)
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_StockStatusID].Controls[0] as RadComboBox));
                                                        }
                                                    }

                                                }
                                                else if (varSearchComponent[2].ToString() == pconst_grdItemInformation_OU_OrganizationUnitCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_OrganizationUnitID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_OrganizationUnitCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_OrganizationUnit].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    ((e1.Item as GridEditableItem)[grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).Text = "";
                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).Text = "";

                                                    if ((((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text) != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_BusinessProcessID].Controls[0] as RadComboBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                                                    }
                                                    hdfSearchComponent.Value = "";

                                                }
                                                Session["grdItemInformation_OU_Row"] = null;
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation_OU.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_OU_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_OU_PreferedWareHouseCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedWareHouseID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";

                                                    ((e1.Item as GridEditableItem)[grdItemInformation_OU.Columns[pconst_grdItemInformation_OU_ColIndex_StorageLocationID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocationCode].Controls[0] as TextBox).Text = "";
                                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_StorageLocation].Controls[0] as TextBox).Text = "";

                                                    Set_Receiving_Locations((e1.Item as GridEditableItem), varConstPreferedWareHouse);
                                                    if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedWareHouseID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedWareHouseCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_PreferedWareHouse].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OU_StockStatusID].Controls[0] as RadComboBox));
                                                    }
                                                }
                                                Session["grdItemInformation_OU_Row"] = null;
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection:
                                    {

                                        if (varSearchComponent_Grid[2] == grdItemInformation_WH.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_WH_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdItemInformation_WH_StorageSectionCode)
                                            {
                                                varControlArrayList.Add(grdItemInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_WH_StorageSectionID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add(grdItemInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_WH_StorageSectionCode].Controls[0] as TextBox);
                                                varControlArrayList.Add(grdItemInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_WH_StorageSection].Controls[0] as TextBox);
                                                varControlArrayList.Add(grdItemInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_WH_StockIsManagedInStorageBin].Controls[0] as CheckBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                if ((grdItemInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_WH_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_WH_StorageSectionCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_WH_StorageSection].Controls[0] as TextBox));
                                                    }
                                                }
                                                else
                                                {
                                                    (grdItemInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_WH_StorageBinID].Controls[0] as RadNumericTextBox).Text = "";
                                                    (grdItemInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_WH_StorageBinCode].Controls[0] as TextBox).Text = "";
                                                    (grdItemInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_WH_StorageBin].Controls[0] as TextBox).Text = "";
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_WH_StorageBinCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_WH_StorageBin].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            Session["grdItemInformation_WH_Row"] = null;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin:
                                    {

                                        if (varSearchComponent_Grid[2] == grdItemInformation_WH.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_WH_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdItemInformation_WH_StorageBinCode)
                                            {
                                                varControlArrayList.Add(grdItemInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_WH_StorageBinID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add(grdItemInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_WH_StorageBinCode].Controls[0] as TextBox);
                                                varControlArrayList.Add(grdItemInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_WH_StorageBin].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                if (objLogin_Information.MultiLanguageSupported == true)
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_WH_StorageBinCode].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdItemInformation_WH_StorageBin].Controls[0] as TextBox));
                                                }
                                            }
                                            Session["grdItemInformation_WH_Row"] = null;
                                        }
                                    }
                                    break;
                            }

                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                            hdfSearchComponent.Value = "";
                        }
                    }
                    break;
            }
        }

        #endregion


        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

    }
}
