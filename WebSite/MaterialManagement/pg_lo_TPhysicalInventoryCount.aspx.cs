using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;
using AjaxControlToolkit;
namespace DentaSoft.MaterialManagement
{
    public partial class pg_lo_TPhysicalInventoryCount : System.Web.UI.Page
    {
        // WS_DentaSoft objWS_MaterialManagement;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        const byte pconstDataSet_Table_LO_MPhysicalInventoryCount = 0;
        const byte pconstDataSet_Table_LO_MPhysicalInventoryCountDetail = 0;

        const byte pconstDataSet_Table_ = 0;
        int pvarDataSet_RowCounter;

        #region Variable
        const string pconst_grdItemInformation_Select = "Select";
        const string pconst_grdItemInformation_SerialNo = "SerialNo";
        const string pconst_grdItemInformation_PhysicalInventoryCountID = "PhysicalInventoryCountID";
        const string pconst_grdItemInformation_PhysicalInventoryCountDetailID = "PhysicalInventoryCountDetailID";
        const string pconst_grdItemInformation_ReferenceID = "ReferenceID";
        const string pconst_grdItemInformation_StatusID = "StatusID";
        const string pconst_grdItemInformation_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdItemInformation_RefDocID = "RefDocID";
        const string pconst_grdItemInformation_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdItemInformation_ItemID = "ItemID#";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item";
        const string pconst_grdItemInformation_SystemCountUnits = "SystemUnits";
        const string pconst_grdItemInformation_CountUnits = "CountUnits#";
        const string pconst_grdItemInformation_ReCountUnits = "ReCountUnits";
        const string pconst_grdItemInformation_PIStatusID = "PIStatusID";
        const string pconst_grdItemInformation_PIStatus = "PIStatus";
        const string pconst_grdItemInformation_CountedDate = "CountedDate";
        const string pconst_grdItemInformation_StockTypeID = "StockTypeID#";
        const string pconst_grdItemInformation_StockType = "StockType";
        const string pconst_grdItemInformation_StockSubTypeID = "StockSubTypeID#";
        const string pconst_grdItemInformation_StockSubType = "StockSubType";
        const string pconst_grdItemInformation_StockStatusID = "StockStatusID#";
        const string pconst_grdItemInformation_StockStatus = "StockStatus";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_Remark1 = "Remark1";
        const string pconst_grdItemInformation_CreatedBy = "CreatedBy";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";
        const string pconst_grdItemInformation_NEW_PIStatus = "New_PIStatus";
        const string pconst_grdItemInformation_RecountProcess = "RecountProcess";

        //*** Changes required grid column index constants
        const int pconst_grdItemInformation_ColIndex_select = 0;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 1;
        const int pconst_grdItemInformation_ColIndex_PhysicalInventoryCountID = 2;
        const int pconst_grdItemInformation_ColIndex_PhysicalInventoryCountDetailID = 3;
        const int pconst_grdItemInformation_ColIndex_ReferenceID = 4;
        const int pconst_grdItemInformation_ColIndex_StatusID = 5;
        const int pconst_grdItemInformation_ColIndex_RefDocSoftwareSubComponentID = 6;
        const int pconst_grdItemInformation_ColIndex_RefDocID = 7;
        const int pconst_grdItemInformation_ColIndex_RefDocReferenceID = 8;
        const int pconst_grdItemInformation_ColIndex_ItemID = 9;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 10;
        const int pconst_grdItemInformation_ColIndex_Item = 11;
        const int pconst_grdItemInformation_ColIndex_SystemCountUnits = 12;
        const int pconst_grdItemInformation_ColIndex_CountUnits = 13;
        const int pconst_grdItemInformation_ColIndex_ReCountUnits = 14;
        const int pconst_grdItemInformation_ColIndex_PIStatusID = 15;
        const int pconst_grdItemInformation_ColIndex_PIStatus = 16;
        const int pconst_grdItemInformation_ColIndex_CountedDate = 17;
        const int pconst_grdItemInformation_ColIndex_StockTypeID = 18;
        const int pconst_grdItemInformation_ColIndex_StockType = 19;
        const int pconst_grdItemInformation_ColIndex_StockSubTypeID = 20;
        const int pconst_grdItemInformation_ColIndex_StockSubType = 21;
        const int pconst_grdItemInformation_ColIndex_StockStatusID = 22;
        const int pconst_grdItemInformation_ColIndex_StockStatus = 23;
        const int pconst_grdItemInformation_ColIndex_Remark = 24;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 25;
        const int pconst_grdItemInformation_ColIndex_CreatedBy = 26;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 27;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 28;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 29;
        const int pconst_grdItemInformation_ColIndex_New_PIStatus = 30;
        const int pconst_grdItemInformation_ColIndex_RecountProcess = 31;

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varPhysicalInventoryCountD, int varReferenceID, bool varFromPageLoad)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                //BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    Session["LO_MPhysicalInventoryCount_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["LO_MPhysicalInventoryCount_Detail_Original"] = (Session["LO_MPhysicalInventoryCount_Detail"] as DataSet).Copy();
                }


                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.LO_TPhysicalInventoryCount_Search_Detail_Information(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), objLogin_Information.LoginReferenceID, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), varPhysicalInventoryCountD, Convert.ToInt32(hdfPhysicalInventoryPlanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPhysicalInventoryPlanID.Value), Convert.ToInt32(hdfPhysicalInventoryPlanReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPhysicalInventoryPlanReferenceID.Value), 0, Convert.ToInt16(cmbPIStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPIStatus.SelectedValue), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), Convert.ToByte(cmbStocktype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStocktype.SelectedValue), Convert.ToByte(cmbStocksubtype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStocksubtype.SelectedValue), Convert.ToByte(cmbStockStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStockStatus.SelectedValue), Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value), Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value), Convert.ToInt32(hdfStorageBinID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageBinID.Value));

                    Session["LO_MPhysicalInventoryCount_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["LO_MPhysicalInventoryCount_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdItemInformation.VirtualItemCount = (Session["LO_MPhysicalInventoryCount_Detail"] as DataSet).Tables[0].Rows.Count;


                }
                if ((SQL_MyDataSet_Detail_Information == null))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));

                }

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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varPhysicalInventoryCountID, int varReferenceID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varPhysicalInventoryCountID, varReferenceID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (DataSet)Session["LO_MPhysicalInventoryCount_Detail"];
                    grdItemInformation.CurrentPageIndex = 0;
                    grdItemInformation.DataBind();
                    ViewState["ItemInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Update_Into_Detail_DataSet //Grid New Code
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["LO_MPhysicalInventoryCount_Detail"];

                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + i][pconst_grdItemInformation_Select] = (grdItemInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_SerialNo.Replace("#", "")] = Convert.ToInt16((grdItemInformation.Items[i][pconst_grdItemInformation_SerialNo].Controls[0] as RadNumericTextBox).Text);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + i][pconst_grdItemInformation_CountUnits.Replace("#", "")] = Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (grdItemInformation.Items[i][pconst_grdItemInformation_CountUnits].Controls[0] as TextBox).Text));
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + i][pconst_grdItemInformation_ReCountUnits.Replace("#", "")] = Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (grdItemInformation.Items[i][pconst_grdItemInformation_ReCountUnits].Controls[0] as TextBox).Text));
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + i][pconst_grdItemInformation_PIStatusID] = Convert.ToByte((grdItemInformation.Items[i][pconst_grdItemInformation_PIStatusID].Controls[0] as RadComboBox).SelectedValue);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + i][pconst_grdItemInformation_NEW_PIStatus] = Convert.ToByte((grdItemInformation.Items[i][pconst_grdItemInformation_NEW_PIStatus].Controls[0] as RadComboBox).SelectedValue);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + i][pconst_grdItemInformation_RecountProcess] = Convert.ToBoolean((grdItemInformation.Items[i][pconst_grdItemInformation_RecountProcess].Controls[0] as CheckBox).Checked);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + i][pconst_grdItemInformation_CountedDate] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (grdItemInformation.Items[i][pconst_grdItemInformation_CountedDate].FindControl("txtCountedDate") as TextBox).Text);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + i][pconst_grdItemInformation_Remark] = Convert.ToString((grdItemInformation.Items[i][pconst_grdItemInformation_Remark].Controls[0] as TextBox).Text);

                }
                Session["LO_MPhysicalInventoryCount_Detail"] = SQL_MyDataSet_Detail_Information;
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                throw ex;

            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }
        #endregion

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["LO_MPhysicalInventoryCount_Detail"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataTable Sql_MYDatatable = new DataTable();
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            try
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if ((BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["LO_MPhysicalInventoryCount_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_Select) == false))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Freeze)
                {
                    ajxmngr.Alert((Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    if (Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value) == 0)
                    {
                        ajxmngr.Alert((Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragelocationcode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                }
                else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                {
                    if (Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value) == 0)
                    {
                        ajxmngr.Alert((Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageSectioncode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Freeze))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                {
                    int varReturnValue = 0;
                    //varReturnValue = objWS_MaterialManagement.LO_TPhysicalInventoryCount_SavingValidations(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    //    Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value), Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value));

                    switch (varReturnValue)
                    {


                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Location:
                        //    {
                        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Location]["Description"].ToString());
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }
                        //case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Section:
                        //    {
                        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Storage_Section]["Description"].ToString());
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }

                    }


                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Select]) == true)
                        {
                            if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_PIStatusID].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType))
                            {
                                if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_PIStatusID].ToString()) == Convert.ToString((byte)BL_Common.Common.Enum_PIStatus.Recount))
                                {
                                    ajxmngr.Alert((Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ReCountUnits, false);
                                    (grdItemInformation.Items[i][pconst_grdItemInformation_ReCountUnits].Controls[0] as TextBox).ReadOnly = false;
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            else
                            {
                                if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_NEW_PIStatus].ToString()) == Convert.ToString((byte)BL_Common.Common.Enum_PIStatus.Recount))
                                {
                                    ajxmngr.Alert((Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ReCountUnits, false);
                                    (grdItemInformation.Items[i][pconst_grdItemInformation_ReCountUnits].Controls[0] as TextBox).ReadOnly = false;
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            }
                        }
                    }
                }
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Select]) == true)
                    {
                        if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_CountUnits.Remove(pconst_grdItemInformation_CountUnits.Length - 1)].ToString()) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            ajxmngr.Alert((Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_CountUnits, false);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_PIStatusID]) == Convert.ToByte(BL_Common.Common.Enum_PIStatus.Recount))
                    {
                        if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ReCountUnits].ToString()) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            ajxmngr.Alert((Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_CountUnits, false);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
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

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            if (txtPhysicalinvetoryplannocode.Text == "")
            {
                ajxmngr.Alert((Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                return;
            }

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                if (txtStoragelocationcode.Text == "")
                {
                    ajxmngr.Alert((Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragelocationcode);
                    return;
                }
            }
            if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
            {
                if (txtStorageSectioncode.Text == "")
                {
                    ajxmngr.Alert((Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageSectioncode);
                    return;
                }
            }


            try
            {
                SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

                SearchResult = objWS_MaterialManagement.LO_TPhysicalInventoryCount_Search(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfPhysicalInventoryPlanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPhysicalInventoryPlanID.Value), Convert.ToInt32(hdfPhysicalInventoryPlanReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPhysicalInventoryPlanReferenceID.Value), 0, Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value), Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value), Convert.ToInt32(hdfStorageBinID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageBinID.Value),
                    out SQL_MyDataAdapter, out Sql_MyDataSet);

                //*** Screen wise changes for parameter
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    Session["LO_MPhysicalInventoryCount_DataSet"] = Sql_MyDataSet;
                    Session["LO_MPhysicalInventoryCount_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    //lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_TStockTransferNote].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                else
                {
                    Set_Grid_Value_From_DataSet(0, 0, false);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                objWS_MaterialManagement = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


                //*** Screen wise changes
                ViewState["PhysicalInventoryCountID"] = (Session["LO_MPhysicalInventoryCount_DataSet"] as DataSet).Tables[pconstDataSet_Table_LO_MPhysicalInventoryCount].Rows[pvarDataSet_RowCounter]["PhysicalInventoryCountID"].ToString();
                ViewState["ReferenceID"] = (Session["LO_MPhysicalInventoryCount_DataSet"] as DataSet).Tables[pconstDataSet_Table_LO_MPhysicalInventoryCount].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();



                cmbStatus.SelectedValue = (Session["LO_MPhysicalInventoryCount_DataSet"] as DataSet).Tables[pconstDataSet_Table_LO_MPhysicalInventoryCount].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                //txtReversalNumber.Text = (Session["LO_MPhysicalInventoryCount_DataSet"] as DataSet).Tables[pconstDataSet_Table_LO_MPhysicalInventoryCount].Rows[pvarDataSet_RowCounter]["ReversalTransactionnumber"].ToString();
                ActivateRelatedButtons();
                lblCreatedBy.Text = (Session["LO_MPhysicalInventoryCount_DataSet"] as DataSet).Tables[pconstDataSet_Table_LO_MPhysicalInventoryCount].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["LO_MPhysicalInventoryCount_DataSet"] as DataSet).Tables[pconstDataSet_Table_LO_MPhysicalInventoryCount].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = (Session["LO_MPhysicalInventoryCount_DataSet"] as DataSet).Tables[pconstDataSet_Table_LO_MPhysicalInventoryCount].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["LO_MPhysicalInventoryCount_DataSet"] as DataSet).Tables[pconstDataSet_Table_LO_MPhysicalInventoryCount].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());

                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PhysicalInventoryCountID"]), Convert.ToInt32(ViewState["ReferenceID"]), false);
                //grdItemInformation.CurrentPageIndex = 0;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompanyCode.ID, "", 0, "");
            if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryCount_OU))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU, txtPhysicalinvetoryplannocode, txtPhysicalinvetoryplannocode.ID, imgbtnPhysicalinventory.ID, "", 0, "");
            }
            else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryCount_WH))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH, txtPhysicalinvetoryplannocode, txtPhysicalinvetoryplannocode.ID, imgbtnPhysicalinventory.ID, "", 0, "");
            }
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWareHouseCode, txtWareHouseCode.ID, imgbtnWareHouseCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, txtStoragelocationcode, txtStoragelocationcode.ID, imgbtnStoragelocation.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, txtStorageSectioncode, txtStorageSectioncode.ID, imgbtnStorageSection.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, txtStorageBincode, txtStorageBincode.ID, imgbtnStorageBin.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode, txtItemTypeCode.ClientID, imgbtntemType.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCode, txtItemGroupCode.ID, imgbtnItemGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode, txtItemCategoryCode.ID, imgbtntemCategory.ID, "", 0, "");

        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU) + ",'" + ViewState["PhysicalInventoryCountID"].ToString() + "','" + ViewState["ReferenceID"] + "',0,true,0)");
        //}

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                ViewState["PhysicalInventoryCountID"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                //*** Screen wise changes            
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                {
                    hdfCompanyID.Value = "";
                    txtCompanyCode.Text = "";
                    txtCompany.Text = "";
                    txtCompanyCode.ReadOnly = false;
                    imgbtnCompanyCode.Enabled = true;
                }

                hdfPhysicalInventoryPlanID.Value = "";
                txtPhysicalinvetoryplannocode.Text = "";
                txtPhysicalinventoryplandescription.Text = "";
                cmbPIStatus.SelectedValue = "";
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOUCalendarStartingDate.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;

                hdfWarehouseID.Value = "";
                txtWareHouseCode.Text = "";
                txtWareHouse.Text = "";
                txtWareHouseCode.ReadOnly = false;
                imgbtnWareHouseCode.Enabled = true;

                hdfStockIsManagedInSubDivision.Value = "";
                hdfWarehouseCalendarStartingDate.Value = "";

                hdfStoragelcoationID.Value = "";
                txtStoragelocationcode.Text = "";
                txtStoragelocation.Text = "";

                hdfStorageSectionID.Value = "";
                txtStorageSectioncode.Text = "";
                txtStorageSection.Text = "";

                hdfStorageBinID.Value = "";
                txtStorageBincode.Text = "";
                txtStorageBin.Text = "";

                txtStorageBincode.ReadOnly = false;
                txtStoragelocationcode.ReadOnly = false;
                txtStorageSectioncode.ReadOnly = false;

                imgbtnStoragelocation.Enabled = true;
                imgbtnStorageSection.Enabled = true;
                imgbtnStorageBin.Enabled = true;

                hdfItemTypeID.Value = "";
                txtItemTypeCode.Text = "";
                txtItemType.Text = "";
                hdfItemGroupID.Value = "";
                txtItemGroupCode.Text = "";
                txtItemGroup.Text = "";
                hdfItemCategoryID.Value = "";
                txtItemCategoryCode.Text = "";
                txtItemCategory.Text = "";

                cmbStocktype.SelectedValue = "";
                cmbStocksubtype.SelectedValue = "";
                cmbStockStatus.SelectedValue = "";

                ViewState["Search_From_TextChange"] = false;
                ViewState["ScreenInEditMode"] = false;
                ViewState["StatusID"] = 0;
                ViewState["ItemInformation_Edit_Row"] = false;
                Set_Control_Value_AsPerLoginRoleType();

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {

                    Set_Control_Value_AsPerLoginRoleType();
                    Set_Default_Values();
                    txtWareHouseCode.Enabled = false;
                    imgbtnWareHouseCode.Enabled = false;
                }
                else
                {
                    ViewState["OrgUnitID"] = "";
                    ViewState["OrgUnitCode"] = "";
                    ViewState["OrgUnit"] = "";
                    txtWareHouseCode.Enabled = true;
                    imgbtnWareHouseCode.Enabled = true;
                }
                ActivateRelatedButtons();

                ViewState["WareHouseCode"] = "";
                ViewState["OrganizationUnitCode"] = "";
                ViewState["StorageLocationCode"] = "";
                ViewState["StorageSectionCode"] = "";
                ViewState["ConfirmationPostBack_OU"] = false;
                ViewState["ConfirmationPostBack_WH"] = false;
                ViewState["ConfirmationPostBack_SL"] = false;
                ViewState["ConfirmationPostBack_SS"] = false;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PhysicalInventoryCountID"]), Convert.ToInt32(ViewState["ReferenceID"]), true);
                hdfSearchComponent.Value = "";
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                //txtRecord.Text = "";
                //lblRecord.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU)] = null;
                // Set_MultiLanguage_Attribute();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Session["LO_MPhysicalInventoryCount_DataSet_DataAdapter"] = null;
                Session["LO_MPhysicalInventoryCount_DataSet"] = null;


            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void cmbStockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbStocktype.SelectedValue != "" && cmbStocktype.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStocksubtype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, Convert.ToByte(cmbStocktype.SelectedValue), false, true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStocksubtype);
            }
            else
            {
                cmbStocksubtype.Items.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStocksubtype);
            }

        }

        protected void dsStockSubType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockSubType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_StockSubType, objLogin_Information.LoginLanguageID, false, true);
        }

        protected void dsStockType_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
        }

        protected void dsPIStatus_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPIStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_physicalinventory_status, objLogin_Information.LoginLanguageID, true);
        }

        protected void dsStockStatus_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus, objLogin_Information.LoginLanguageID, false, false);
        }

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryCount), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStocktype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPIStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_physicalinventory_status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStocksubtype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_StockSubType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_StockSubType), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStockStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false, true);

        }

        #endregion

        protected void Set_Control_Value_AsPerLoginRoleType()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode.ToString();
                txtCompany.Text = objLogin_Information.LoginCompany.ToString();
                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;

                lblOrganizationUnit.Font.Bold = false;
                lblWareHouse.Font.Bold = false;
                //rqfvOrganizationUnitCode.Enabled = true;
                // SetGridColumn(false, false);


            }

            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {

                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode.ToString();
                txtCompany.Text = objLogin_Information.LoginCompany.ToString();
                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                lblOrganizationUnit.Font.Bold = true;
                lblWareHouse.Font.Bold = false;
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;
                // SetGridColumn(true, false);


            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
            {
                hdfWarehouseID.Value = objLogin_Information.LoginWarehouseID.ToString();
                //txtWareHouseCode.Text = objLogin_Information.LoginWarehouseCode;
                //txtWareHouse.Text = objLogin_Information.LoginWarehouse;
                //hdfWarehouseCalendarStartingDate.Value = objLogin_Information.LoginWHCalenderStartingDate.ToString();
                //hdfStockIsManagedInSubDivision.Value = objLogin_Information.LoginWareHouseStockManagedInStorageSection.ToString();
                lblOrganizationUnit.Font.Bold = false;
                lblWareHouse.Font.Bold = true;
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                //rqfvOrganizationUnitCode.Enabled = false;
                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;
                txtOrganizationUnitCode.Attributes.Remove("onkeydown");
                txtWareHouseCode.Attributes.Remove("onkeydown");
                // SetGridColumn(false, true);


            }
        }

        protected void Set_Default_Values()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
        }

        private void SetGridColumn(bool varFromOU, bool varFromWH)
        {
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if (varFromOU == true)
            //{
            //    if (objLogin_Information.MultiLanguageSupported == true)
            //    {
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].HeaderStyle.Font.Bold = true;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionCode].HeaderStyle.Font.Bold = false;
            //    }
            //    else
            //    {
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].HeaderStyle.Font.Italic = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].HeaderStyle.Font.Bold = false;

            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].HeaderStyle.Font.Italic = true;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBin].HeaderStyle.Font.Italic = true;

            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].HeaderStyle.Font.Bold = true;
            //    }
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName = pconst_grdItemInformation_StorageSectionID.Remove(pconst_grdItemInformation_StorageSectionID.Length - 1);
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].Visible = true;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].Visible = true;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionCode].Visible = false;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].Visible = false;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].Visible = false;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBin].Visible = false;
            //}
            //else if (varFromWH == true)
            //{
            //    if (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value) == true)
            //    {
            //        if (objLogin_Information.MultiLanguageSupported == true)
            //        {
            //            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionCode].HeaderStyle.Font.Bold = true;
            //        }
            //        else
            //        {
            //            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].HeaderStyle.Font.Italic = false;
            //            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].HeaderStyle.Font.Bold = true;
            //            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBin].HeaderStyle.Font.Italic = false;
            //            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].HeaderStyle.Font.Italic = true;
            //            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].HeaderStyle.Font.Bold = false;
            //        }
            //    }
            //    else
            //    {
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName = pconst_grdItemInformation_StorageSectionID.Remove(pconst_grdItemInformation_StorageSectionID.Length - 1);
            //    }
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationID.Remove(pconst_grdItemInformation_StorageLocationID.Length - 1);

            //    if (objLogin_Information.MultiLanguageSupported == true)
            //    {
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].HeaderStyle.Font.Bold = false;
            //    }
            //    else
            //    {
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].HeaderStyle.Font.Bold = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].HeaderStyle.Font.Italic = true;

            //    }
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].Visible = false;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].Visible = false;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionCode].Visible = true;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].Visible = true;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].Visible = true;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBin].Visible = true;
            //}
            //else
            //{
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName = pconst_grdItemInformation_StorageSectionID;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinID].UniqueName = pconst_grdItemInformation_StorageBinID;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationID].UniqueName = pconst_grdItemInformation_StorageLocationID;
            //    if (objLogin_Information.MultiLanguageSupported == true)
            //    {
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].HeaderStyle.Font.Bold = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionCode].HeaderStyle.Font.Bold = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].HeaderStyle.Font.Italic = true;
            //    }
            //    else
            //    {
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].HeaderStyle.Font.Bold = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].HeaderStyle.Font.Bold = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].HeaderStyle.Font.Italic = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].HeaderStyle.Font.Italic = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBin].HeaderStyle.Font.Italic = false;
            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBin].HeaderStyle.Font.Italic = false;

            //    }
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocationCode].Visible = true;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageLocation].Visible = true;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionCode].Visible = true;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSection].Visible = true;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBinCode].Visible = true;
            //    grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageBin].Visible = true;
            //}
            //grdItemInformation.Rebind();
        }

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvPhysicalinvetoryplan.ErrorMessage = (Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvStorageLocation.ErrorMessage = (Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvStorageSection.ErrorMessage = (Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvCompanyCode.ErrorMessage = (Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["PhysicalInventoryCountID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryCount + "," + 0 + ")");
            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    //SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryCount);
                    if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryCount_OU))
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryCount_OU);
                    }
                    else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryCount_WH))
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryCount_WH);
                    }


                    Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryCount, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmPhysicalInventorycount);

                    ViewState["ImageButtonClicked"] = false;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["PhysicalInventoryCountID"] = 0;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["SetReadOnlyColumn"] = true;
                    ViewState["StatusID"] = 0;

                    ViewState["ConfirmationPostBack_Com"] = false;
                    ViewState["ConfirmationPostBack_ShpOU"] = false;
                    ViewState["ConfirmationPostBack_ShpWH"] = false;


                    ViewState["Remember_Com"] = "";
                    ViewState["Remember_ShpOU"] = "";
                    ViewState["Remember_ShpWH"] = "";

                    ViewState["WareHouseCode"] = "";
                    ViewState["OrganizationUnitCode"] = "";
                    ViewState["StorageLocationCode"] = "";
                    ViewState["StorageSectionCode"] = "";

                    ViewState["ConfirmationPostBack_OU"] = false;
                    ViewState["ConfirmationPostBack_WH"] = false;
                    ViewState["ConfirmationPostBack_SL"] = false;
                    ViewState["ConfirmationPostBack_SS"] = false;

                    Fill_Combo();
                    Set_Validator_Error_Message();
                    Set_Default_Values();
                    Set_Control_Value_AsPerLoginRoleType();
                    ActivateRelatedButtons();
                    // Set_MultiLanguage_Attribute();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["StockTransferNoteID"]), Convert.ToInt32(ViewState["ReferenceID"]), true);

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = false;
                    }
                    Set_Operation_Button();
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                    }

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_MaterialManagement = null;
                }
            }
        }

        protected void imgbtnCompanyCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCode_TextChanged(sender, e);
        }

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), txtCompanyCode.Text.Trim(), false, true, 0, 0, BL_Common.Common.Enum_SituationID.Three);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            hdfCompanyID.Value = My_DataRow["ID"].ToString();
            txtCompanyCode.Text = My_DataRow["Code"].ToString();
            txtCompany.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfCompanyID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
        }

        protected void txtOrganizationUnit_TextChanged(object sender, EventArgs e)
        {
            if ((Session["LO_MPhysicalInventoryCount_Detail"] as DataSet).Tables[pconstDataSet_Table_LO_MPhysicalInventoryCountDetail].Rows.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }
            else
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataRow My_DataRow = null;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtOrganizationUnitCode.Text.Trim(), true, true, BL_Common.Common.Enum_SituationID.None);
                hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
                txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
                txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
                ViewState["OrgUnitID"] = My_DataRow["ID"].ToString();
                ViewState["OrgUnitCode"] = My_DataRow["Code"].ToString();
                ViewState["OrgUnit"] = My_DataRow["Description"].ToString();
                hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    hdfWarehouseID.Value = "";
                    txtWareHouseCode.Text = "";
                    txtWareHouse.Text = "";
                    hdfWarehouseCalendarStartingDate.Value = "";

                    hdfStorageSectionID.Value = "";
                    txtStorageSectioncode.Text = "";
                    txtStorageSection.Text = "";


                    hdfStorageBinID.Value = "";
                    txtStorageBincode.Text = "";
                    txtStorageBin.Text = "";

                    txtWareHouseCode.ReadOnly = true;
                    imgbtnWareHouseCode.Enabled = false;
                    lblWareHouse.Font.Bold = false;


                    txtStorageSectioncode.ReadOnly = true;
                    imgbtnStorageSection.Enabled = false;
                    rqfvStorageSection.Enabled = false;
                    lblStorageSectioncode.Font.Bold = false;

                    txtStorageBincode.ReadOnly = true;
                    imgbtnStorageBin.Enabled = false;
                    lblStorageBincode.Font.Bold = false;

                    lblOrganizationUnit.Font.Bold = true;

                    //  SetGridColumn(true, false);
                }
                else
                {
                    if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) == 0)
                    {
                        lblWareHouse.Font.Bold = false;
                        lblOrganizationUnit.Font.Bold = false;
                    }
                    txtWareHouseCode.ReadOnly = false;
                    imgbtnWareHouseCode.Enabled = true;


                    if (Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value) == 0)
                    {
                        lblStorageSectioncode.Font.Bold = false;
                        lblOrganizationUnit.Font.Bold = false;
                    }
                    txtStorageSectioncode.ReadOnly = false;
                    imgbtnStorageSection.Enabled = true;


                    if (Convert.ToInt32(hdfStorageBinID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageBinID.Value) == 0)
                    {
                        lblStorageBincode.Font.Bold = false;
                        lblOrganizationUnit.Font.Bold = false;
                    }
                    txtStorageBincode.ReadOnly = false;
                    imgbtnStorageBin.Enabled = true;
                    rqfvStorageLocation.Enabled = false;
                    //SetGridColumn(false, false);
                }
            }
            // Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
            ViewState["ImageButtonClicked"] = false;

        }

        protected void txtWareHouseCode_TextChanged(object sender, EventArgs e)
        {
            if ((Session["LO_MPhysicalInventoryCount_Detail"] as DataSet).Tables[pconstDataSet_Table_LO_MPhysicalInventoryCountDetail].Rows.Count != 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_WH"] = true;
                return;
            }
            else
            {
                DataRow My_DataRow = null;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWareHouseCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtWareHouseCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), txtWareHouseCode.Text.Trim(), 0, false, true, false, true, BL_Common.Common.Enum_SituationID.None);

                hdfWarehouseID.Value = My_DataRow["ID"].ToString();
                txtWareHouseCode.Text = My_DataRow["Code"].ToString();
                txtWareHouse.Text = My_DataRow["Description"].ToString();
                hdfWarehouseCalendarStartingDate.Value = My_DataRow["WHCalendarStartingDate"].ToString();
                hdfStockIsManagedInSubDivision.Value = My_DataRow["StockIsManagedInSubDivison"].ToString();

                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    hdfOUCalendarStartingDate.Value = "";

                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnit.Enabled = false;


                    hdfStoragelcoationID.Value = "";
                    txtStoragelocationcode.Text = "";
                    txtStoragelocation.Text = "";

                    txtStoragelocationcode.ReadOnly = true;
                    imgbtnStoragelocation.Enabled = false;
                    rqfvStorageLocation.Enabled = false;

                    lblWareHouse.Font.Bold = true;
                    lblOrganizationUnit.Font.Bold = false;
                    lblStorageSectioncode.Font.Bold = true;

                    // rqfvOrganizationUnitCode.Enabled = false;
                    // SetGridColumn(false, true);
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);
                }
                else
                {
                    if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0)
                    {
                        lblWareHouse.Font.Bold = false;
                        lblOrganizationUnit.Font.Bold = false;
                    }
                    //rqfvOrganizationUnitCode.Enabled = true;
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;


                    if (Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value) == 0)
                    {
                        lblWareHouse.Font.Bold = false;
                        lblStoragelocationcode.Font.Bold = false;
                    }
                    rqfvStorageLocation.Enabled = true;
                    txtStoragelocationcode.ReadOnly = false;
                    imgbtnStoragelocation.Enabled = true;

                    // SetGridColumn(false, false);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                }
            }
            // Set_Focus_To_Next_Control(txtWareHouseCode);
            ViewState["WareHouseCode"] = txtWareHouseCode.Text;
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtStorageLocationCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((Session["LO_MPhysicalInventoryCount_Detail"] as DataSet).Tables[pconstDataSet_Table_LO_MPhysicalInventoryCountDetail].Rows.Count != 0)
            {
                //BL_Common.Error_Message.ShowConfirm((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_SL"] = true;
                return;
            }
            else
            {
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    DataRow My_DataRow = null;

                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, txtStoragelocationcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtStoragelocationcode.ID, out My_DataRow,
                        0, txtStoragelocationcode.Text, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), false, false, BL_Common.Common.Enum_SituationID.None);

                    hdfStoragelcoationID.Value = My_DataRow["ID"].ToString();
                    txtStoragelocationcode.Text = My_DataRow["Code"].ToString();
                    txtStoragelocation.Text = My_DataRow["Description"].ToString();
                    ViewState["StorageLocationCode"] = txtStoragelocationcode.Text;
                    ViewState["ImageButtonClicked"] = false;
                    if (hdfStoragelcoationID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragelocationcode);
                    }
                }
                else
                {
                    ajxmngr.Alert((Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
        }

        protected void txtStorageSectionCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((Session["LO_MPhysicalInventoryCount_Detail"] as DataSet).Tables[pconstDataSet_Table_LO_MPhysicalInventoryCountDetail].Rows.Count != 0)
            {
                //BL_Common.Error_Message.ShowConfirm((Session["MM_TStockAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_SS"] = true;
                return;
            }
            else
            {
                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                {
                    DataRow My_DataRow = null;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, txtStorageSectioncode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtStorageSectioncode.ID, out My_DataRow, 0, txtStorageSectioncode.Text.Trim(), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), false, true, false, false, BL_Common.Common.Enum_SituationID.None);


                    hdfStorageSectionID.Value = My_DataRow["ID"].ToString();
                    txtStorageSectioncode.Text = My_DataRow["Code"].ToString();
                    txtStorageSection.Text = My_DataRow["Description"].ToString();
                    ViewState["StorageSectionCode"] = txtStorageSectioncode.Text;
                    ViewState["ImageButtonClicked"] = false;
                    if (hdfStoragelcoationID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageSectioncode);
                    }
                }
                else
                {
                    ajxmngr.Alert((Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                }
            }

        }

        protected void txtStorageBinCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow = null;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, txtStorageBincode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtStorageBincode.ID, out My_DataRow, 0, txtStorageBincode.Text.Trim(), Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value), false, false, BL_Common.Common.Enum_SituationID.None);
            hdfStorageBinID.Value = My_DataRow["ID"].ToString();
            txtStorageBincode.Text = My_DataRow["Code"].ToString();
            txtStorageBin.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfStorageBinID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageBincode);
            }

        }

        protected void txtItemCategoryCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCategoryCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemCategoryID.Value = My_DataRow["ID"].ToString();
            txtItemCategoryCode.Text = My_DataRow["Code"].ToString();
            txtItemCategory.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStocktype);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
            }
        }

        protected void txtItemTypeCode_TextChanged(object sender, EventArgs e)
        {
            //if (txtItemTypeCode.Text != "")
            //{
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemTypeCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemTypeID.Value = My_DataRow["ID"].ToString();
            txtItemTypeCode.Text = My_DataRow["Code"].ToString();
            txtItemType.Text = My_DataRow["Description"].ToString();

            hdfItemCategoryID.Value = My_DataRow["ItemCategoryID"].ToString();
            txtItemCategoryCode.Text = My_DataRow["ItemCategoryCode"].ToString();
            txtItemCategory.Text = My_DataRow["ItemCategory"].ToString();

            if (Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value) != 0)
            {
                if (Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStocktype);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            }
        }

        protected void txtItemGroupCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemGroupCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemGroupID.Value = My_DataRow["ID"].ToString();
            txtItemGroupCode.Text = My_DataRow["Code"].ToString();
            txtItemGroup.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStocktype);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
            }
        }

        protected void imgbtnPhysicalinventory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPhysicalinvetoryplannocode_TextChanged(sender, e);
        }

        protected void imgbtnOrganizationUnitCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnit_TextChanged(sender, e);
        }

        protected void imgbtnWareHouseCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWareHouseCode_TextChanged(sender, e);
        }

        protected void imgbtnStorageLocationCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtStorageLocationCode_TextChanged(sender, e);
        }

        protected void imgbtnStorageSectionCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtStorageSectionCode_TextChanged(sender, e);
        }

        protected void imgbtnStorageBinCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtStorageBinCode_TextChanged(sender, e);
        }

        protected void imgbtntemType_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemTypeCode_TextChanged(sender, e);
        }

        protected void imgbtnItemGroup_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemGroupCode_TextChanged(sender, e);
        }

        protected void imgbtntemCategory_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCategoryCode_TextChanged(sender, e);
        }

        protected void txtPhysicalinvetoryplannocode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            DataRow My_DataRow = null;
            if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryCount_OU))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU, txtPhysicalinvetoryplannocode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPhysicalinvetoryplannocode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtPhysicalinvetoryplannocode.Text, BL_Common.Common.Enum_SituationID.None);
            }
            else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryCount_WH))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH, txtPhysicalinvetoryplannocode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPhysicalinvetoryplannocode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Closed, txtPhysicalinvetoryplannocode.Text, BL_Common.Common.Enum_SituationID.None);
            }
            // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, txtPhysicalinvetoryplannocode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPhysicalinvetoryplannocode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtPhysicalinvetoryplannocode.Text, BL_Common.Common.Enum_SituationID.None);

            hdfPhysicalInventoryPlanID.Value = My_DataRow["ID"].ToString();
            hdfPhysicalInventoryPlanReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            txtPhysicalinvetoryplannocode.Text = My_DataRow["TransactionNumber"].ToString();
            txtPhysicalinventoryplandescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (hdfPhysicalInventoryPlanID.Value != "" && hdfPhysicalInventoryPlanReferenceID.Value != "")
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU, txtPhysicalinvetoryplannocode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPhysicalinvetoryplannocode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfPhysicalInventoryPlanID.Value), Convert.ToInt32(hdfPhysicalInventoryPlanReferenceID.Value), BL_Common.Common.Enum_Common_Status.Authorize, txtPhysicalinvetoryplannocode.Text, BL_Common.Common.Enum_SituationID.Two);

                if (My_DataRow["OrganizationUnitID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {

                        hdfOrganizationUnitID.Value = My_DataRow["OrganizationUnitID"].ToString();
                        txtOrganizationUnitCode.Text = My_DataRow["OrganizationUnitCode"].ToString();
                        txtOrganizationUnit.Text = My_DataRow["OrganizationUnit"].ToString();
                    }
                    ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;

                    hdfStoragelcoationID.Value = My_DataRow["StorageLocationID"].ToString();
                    txtStoragelocationcode.Text = My_DataRow["StorageLocationCode"].ToString();
                    txtStoragelocation.Text = My_DataRow["StorageLocation"].ToString();
                    ViewState["StorageLocationCode"] = txtStoragelocationcode.Text;

                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnit.Enabled = false;
                    if (Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value) != 0)
                    {
                        txtStoragelocationcode.ReadOnly = true;
                        imgbtnStoragelocation.Enabled = false;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                    }
                    else
                    {
                        txtStoragelocationcode.ReadOnly = false;
                        imgbtnStoragelocation.Enabled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragelocationcode);
                    }
                    hdfWarehouseID.Value = "";
                    txtWareHouseCode.Text = "";
                    txtWareHouse.Text = "";
                    hdfWarehouseCalendarStartingDate.Value = "";

                    hdfStorageSectionID.Value = "";
                    txtStorageSectioncode.Text = "";
                    txtStorageSection.Text = "";


                    hdfStorageBinID.Value = "";
                    txtStorageBincode.Text = "";
                    txtStorageBin.Text = "";

                    txtWareHouseCode.ReadOnly = true;
                    imgbtnWareHouseCode.Enabled = false;
                    lblWareHouse.Font.Bold = false;


                    txtStorageSectioncode.ReadOnly = true;
                    imgbtnStorageSection.Enabled = false;
                    rqfvStorageSection.Enabled = false;
                    lblStorageSectioncode.Font.Bold = false;

                    txtStorageBincode.ReadOnly = true;
                    imgbtnStorageBin.Enabled = false;
                    lblStorageBincode.Font.Bold = false;
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,txtItemTypeCode);

                }

                else if (My_DataRow["WarehouseID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                    {
                        hdfWarehouseID.Value = My_DataRow["WarehouseID"].ToString();
                        txtWareHouseCode.Text = My_DataRow["WarehouseCode"].ToString();
                        txtWareHouse.Text = My_DataRow["Warehouse"].ToString();
                    }
                    ViewState["WareHouseCode"] = txtWareHouseCode.Text;

                    hdfStorageSectionID.Value = My_DataRow["StorageSectionID"].ToString();
                    txtStorageSectioncode.Text = My_DataRow["StorageSectionCode"].ToString();
                    txtStorageSection.Text = My_DataRow["StorageSection"].ToString();
                    ViewState["StorageSectionCode"] = txtStorageSectioncode.Text;

                    txtWareHouseCode.ReadOnly = true;
                    imgbtnWareHouseCode.Enabled = false;
                    if (Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value) != 0)
                    {
                        txtStorageSectioncode.ReadOnly = true;
                        imgbtnStorageSection.Enabled = false;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                    }
                    else
                    {
                        txtStorageSectioncode.ReadOnly = false;
                        imgbtnStorageSection.Enabled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageSectioncode);
                    }

                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";


                    hdfStoragelcoationID.Value = "";
                    txtStoragelocationcode.Text = "";
                    txtStoragelocation.Text = "";

                    txtWareHouseCode.ReadOnly = true;
                    imgbtnWareHouseCode.Enabled = false;
                    lblWareHouse.Font.Bold = false;

                    txtStoragelocationcode.ReadOnly = true;
                    imgbtnStoragelocation.Enabled = false;
                    rqfvStorageLocation.Enabled = false;
                    lblStoragelocationcode.Font.Bold = false;

                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnit.Enabled = false;
                    lblOrganizationUnit.Font.Bold = false;

                }
                ViewState["ReorderTolerancePositive"] = My_DataRow["ReorderTolerancePositive"].ToString();
                ViewState["ReorderToleranceNegative"] = My_DataRow["ReorderToleranceNegative"].ToString();
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);

            }
            else
            {
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;
                    hdfWarehouseID.Value = "";
                    txtWareHouseCode.Text = "";
                    txtWareHouse.Text = "";
                    txtWareHouseCode.ReadOnly = false;
                    imgbtnWareHouseCode.Enabled = true;
                }

                hdfStoragelcoationID.Value = "";
                txtStoragelocationcode.Text = "";
                txtStoragelocation.Text = "";

                hdfStorageSectionID.Value = "";
                txtStorageSectioncode.Text = "";
                txtStorageSection.Text = "";



                txtStoragelocationcode.ReadOnly = false;
                imgbtnStoragelocation.Enabled = true;
                rqfvStorageLocation.Enabled = false;
                txtStorageSectioncode.ReadOnly = false;
                imgbtnStorageSection.Enabled = true;
                rqfvStorageSection.Enabled = false;
                txtStorageBincode.ReadOnly = false;
                imgbtnStorageBin.Enabled = true;
                ViewState["ScreenInEditMode"] = false;
                ViewState["StatusID"] = 0;
                cmbStatus.SelectedValue = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PhysicalInventoryCountID"]), Convert.ToInt32(ViewState["ReferenceID"]), true);
                Set_Operation_Button();
            }
        }

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (Session["LO_MPhysicalInventoryCount_Detail"] as DataSet);
            }
        }
        protected void grdItemInformation_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            ViewState["ItemInformation_Edit_Row"] = true;
            Update_Into_Detail_DataSet();
            grdItemInformation.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
        }

        protected void grdItemInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            if ((sender as CheckBox).Checked == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdItemInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdItemInformation_CountUnits].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as CheckBox));
            }
        }

        protected void grdItemInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdItemInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdItemInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdItemInformation_PreRender(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ItemInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    if (i < grdItemInformation.Items.Count)
                    {
                        grdItemInformation.Items[i].Edit = true;
                    }
                }
                grdItemInformation.Rebind();
                //SetSelectColumnForAttributes();
                ViewState["ItemInformation_Edit_Row"] = false;

            }
            BL_Common.Grid_Common_Function.Set_Serial_Number_Select_Grid(grdItemInformation, pconst_grdItemInformation_Select, pconst_grdItemInformation_SerialNo);
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, null, grdItemInformation,
                 pconst_grdItemInformation_SerialNo,
                 pconst_grdItemInformation_SystemCountUnits,
                 pconst_grdItemInformation_CountUnits,
                 pconst_grdItemInformation_ReCountUnits,
                 pconst_grdItemInformation_CreationDate,
                 pconst_grdItemInformation_ModificationDate);
        }

        private void SetSelectColumnForAttributes()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["LO_MPhysicalInventoryCount_Detail"] as DataSet;
            for (int i = 0; i < grdItemInformation.Items.Count; i++)
            {
                (grdItemInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Select]);
            }
        }

        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

                GridEditableItem item = (GridEditableItem)e.Item;

                if ((item[pconst_grdItemInformation_CountedDate].FindControl("txtCountedDate") as TextBox).Text == "")
                {
                    (item[pconst_grdItemInformation_CountedDate].FindControl("txtCountedDate") as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
                }
                //if ((item[pconst_grdItemInformation_PIStatusID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdItemInformation_PIStatusID].Controls[0] as RadComboBox).SelectedValue == "")
                //{
                //    (item[pconst_grdItemInformation_PIStatusID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryCount, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_physicalinventory_status);
                //}
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_SystemCountUnits].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_SystemCountUnits].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_PIStatusID].Controls[0] as RadComboBox).Enabled = false;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, false, pconst_grdItemInformation_CountUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, false, pconst_grdItemInformation_ReCountUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                if ((item[pconst_grdItemInformation_RecountProcess].Controls[0] as CheckBox).Checked == true)
                {
                    (item[pconst_grdItemInformation_CountUnits].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_ReCountUnits].Controls[0] as TextBox).ReadOnly = false;

                }
                else
                {
                    (item[pconst_grdItemInformation_CountUnits].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_ReCountUnits].Controls[0] as TextBox).ReadOnly = true;

                }
                if ((item[pconst_grdItemInformation_CountedDate].FindControl("txtCountedDate") as TextBox).Text != "")
                {
                    (item[pconst_grdItemInformation_CountedDate].FindControl("txtCountedDate") as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (item[pconst_grdItemInformation_CountedDate].FindControl("txtCountedDate") as TextBox).Text)).ToShortDateString());
                }
                BL_Common.Grid_Common_Function.Set_Serial_Number_Select_Grid(grdItemInformation, pconst_grdItemInformation_Select, pconst_grdItemInformation_SerialNo);
                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, item, grdItemInformation,
                // pconst_grdItemInformation_SerialNo,
                // pconst_grdItemInformation_SystemCountUnits,
                // pconst_grdItemInformation_CountUnits,
                // pconst_grdItemInformation_ReCountUnits,
                // pconst_grdItemInformation_CreationDate,
                // pconst_grdItemInformation_ModificationDate);
            }
        }

        protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_CountUnits].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_CountUnits].Controls[0] as TextBox).TextChanged += new EventHandler(txtCountUnits_TextChanged);
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReCountUnits].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_ReCountUnits].Controls[0] as TextBox).TextChanged += new EventHandler(txtReCountUnits_TextChanged);

            }

        }

        protected void txtReCountUnits_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            // objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            //
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            //byte returnval = 0;

            if (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_ReCountUnits].Controls[0] as TextBox).Text)) == Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_SystemCountUnits].Controls[0] as TextBox).Text)))
            {
                ((varGridEditableItem[pconst_grdItemInformation_NEW_PIStatus].Controls[0] as RadComboBox).SelectedValue) = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_PIStatus.No_Adjustment));
            }
            else
            {
                ((varGridEditableItem[pconst_grdItemInformation_NEW_PIStatus].Controls[0] as RadComboBox).SelectedValue) = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_PIStatus.For_Adjustment));

            }
            //returnval = objWS_MaterialManagement.Get_PIStatus(Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_SystemCountUnits].Controls[0] as TextBox).Text), Convert.ToDecimal((varGridEditableItem[pconst_grdItemInformation_CountUnits].Controls[0] as TextBox).Text), Convert.ToDecimal(ViewState["ReorderToleranceNegative"]), Convert.ToDecimal(ViewState["ReorderTolerancePositive"]));
            //switch (returnval)
            //{
            //    case (byte)BL_Common.Common.Enum_PIStatus.For_Adjustment:
            //        {
            //            ((varGridEditableItem[pconst_grdItemInformation_NEW_PIStatus].Controls[0] as RadComboBox).SelectedValue) = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_PIStatus.For_Adjustment));
            //        }
            //        break;
            //    case (byte)BL_Common.Common.Enum_PIStatus.No_Adjustment:
            //        {
            //            ((varGridEditableItem[pconst_grdItemInformation_NEW_PIStatus].Controls[0] as RadComboBox).SelectedValue) = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_PIStatus.No_Adjustment));
            //        }
            //        break;
            //    case (byte)BL_Common.Common.Enum_PIStatus.Recount:
            //        {
            //            ((varGridEditableItem[pconst_grdItemInformation_NEW_PIStatus].Controls[0] as RadComboBox).SelectedValue) = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_PIStatus.Recount));
            //        }
            //        break;
            //}

            //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculation(BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,BL_Common.Common.Enum_Operators.Multiply, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_BasicAmount].Controls[0] as TextBox));
        }

        protected void txtCountUnits_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            byte returnval = 0;
            decimal varMinTolerence = 0;
            decimal varMaxTolerence = 0;
            varMinTolerence = Convert.ToDecimal(ViewState["ReorderToleranceNegative"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReorderToleranceNegative"].ToString());
            varMaxTolerence = Convert.ToDecimal(ViewState["ReorderTolerancePositive"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReorderTolerancePositive"].ToString());

            returnval = objWS_MaterialManagement.Get_PIStatus(Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_SystemCountUnits].Controls[0] as TextBox).Text)), Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (varGridEditableItem[pconst_grdItemInformation_CountUnits].Controls[0] as TextBox).Text)), varMinTolerence, varMaxTolerence);
            switch (returnval)
            {
                case (byte)BL_Common.Common.Enum_PIStatus.For_Adjustment:
                    {
                        ((varGridEditableItem[pconst_grdItemInformation_NEW_PIStatus].Controls[0] as RadComboBox).SelectedValue) = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_PIStatus.For_Adjustment));
                    }
                    break;
                case (byte)BL_Common.Common.Enum_PIStatus.No_Adjustment:
                    {
                        ((varGridEditableItem[pconst_grdItemInformation_NEW_PIStatus].Controls[0] as RadComboBox).SelectedValue) = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_PIStatus.No_Adjustment));
                    }
                    break;
                case (byte)BL_Common.Common.Enum_PIStatus.Recount:
                    {
                        ((varGridEditableItem[pconst_grdItemInformation_NEW_PIStatus].Controls[0] as RadComboBox).SelectedValue) = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_PIStatus.Recount));
                    } (varGridEditableItem[pconst_grdItemInformation_RecountProcess].Controls[0] as CheckBox).Checked = true;

                    break;
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_CountUnits].Controls[0] as TextBox));
            //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculation(BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,BL_Common.Common.Enum_Operators.Multiply, ((e.Item as GridEditableItem)[pconst_grdItemInformation_Units].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_Rate].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_BasicAmount].Controls[0] as TextBox));
        }

        //protected void txtItem_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
        //    DataRow My_DataRow = null;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Seven, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, (sender as TextBox).Text.Trim(), false, false, 0, 0, BL_Common.Common.Enum_SituationID.Seven);

        //    (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        //    (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
        //    (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();



        //    ViewState["SearchComponentButtonClicked"] = false;
        //    if (((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != "")
        //    {
        //        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
        //        {
        //            if (objLogin_Information.MultiLanguageSupported == true)
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox));
        //            }
        //            else
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox));

        //            }
        //        }
        //        else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
        //        {
        //            if (objLogin_Information.MultiLanguageSupported == true)
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox));
        //            }
        //            else
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox));

        //            }
        //        }

        //        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
        //        {
        //            if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) == 0)
        //            {
        //                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), (sender as TextBox).Text.Trim(), false, false, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
        //                (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageLocationID"].ToString();
        //                (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["StorageLocationCode"].ToString();
        //                (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["StorageLocation"].ToString();

        //                if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != 0)
        //                {
        //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_CountUnits].Controls[0] as TextBox));
        //                }
        //            }
        //        }

        //        if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
        //        {
        //            if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) == 0)
        //            {
        //                if (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value) == true)
        //                {
        //                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, 0, 0, Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), (sender as TextBox).Text.Trim(), false, false, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
        //                    (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageSectionID"].ToString();
        //                    (varGridEditableItem[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["StorageSectionCode"].ToString();
        //                    (varGridEditableItem[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).Text = My_DataRow["StorageSection"].ToString();
        //                    (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageBinID"].ToString();
        //                    (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["StorageBinCode"].ToString();
        //                    (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).Text = My_DataRow["StorageBin"].ToString();

        //                    if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text) != 0)
        //                    {
        //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_CountUnits].Controls[0] as TextBox));
        //                    }
        //                    else
        //                    {
        //                        if (Convert.ToInt32((varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) != 0)
        //                        {
        //                            if (objLogin_Information.MultiLanguageSupported == true)
        //                            {
        //                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox));
        //                            }
        //                            else
        //                            {
        //                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox));
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //    }
        //    hdfSearchComponent.Value = "";
        //}

        //protected void txtStorageLocation_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
        //    DataRow My_DataRow = null;

        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageLocationCode.ToString()), out My_DataRow,
        //        0, (sender as TextBox).Text, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), false, false, BL_Common.Common.Enum_SituationID.None);

        //    (varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        //    (varGridEditableItem[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
        //    (varGridEditableItem[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
        //    ViewState["SearchComponentButtonClicked"] = false;

        //    if (((varGridEditableItem[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_CountUnits].Controls[0] as TextBox));
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //    }
        //    hdfSearchComponent.Value = "";
        //}

        //protected void txtStorageSection_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
        //    DataRow My_DataRow = null;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageSectionCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.Trim(), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), false, true, false, false, BL_Common.Common.Enum_SituationID.None);

        //    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName.Contains("#")) == false)
        //    {
        //        (varGridEditableItem[pconst_grdItemInformation_StorageSectionID.Remove(pconst_grdItemInformation_StorageSectionID.Length - 1)].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        //    }
        //    else
        //    {
        //        (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        //    }

        //    (varGridEditableItem[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
        //    (varGridEditableItem[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
        //    ViewState["SearchComponentButtonClicked"] = false;

        //    if ((grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_StorageSectionID].UniqueName.Contains("#")) == false)
        //    {
        //        if (((varGridEditableItem[pconst_grdItemInformation_StorageSectionID.Remove(pconst_grdItemInformation_StorageSectionID.Length - 1)].Controls[0] as RadNumericTextBox).Text) != "")
        //        {
        //            if (objLogin_Information.MultiLanguageSupported == true)
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox));
        //            }
        //            else
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox));

        //            }
        //        }
        //        else
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //    }
        //    else
        //    {
        //        if (((varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) != "")
        //        {
        //            if (objLogin_Information.MultiLanguageSupported == true)
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox));
        //            }
        //            else
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox));

        //            }
        //        }
        //        else
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //    }
        //    hdfSearchComponent.Value = "";
        //}

        //protected void txtStorageBin_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
        //    DataRow My_DataRow = null;

        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_StorageBinCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.Trim(), (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text, false, false, BL_Common.Common.Enum_SituationID.None);
        //    (varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
        //    (varGridEditableItem[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
        //    (varGridEditableItem[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
        //    ViewState["SearchComponentButtonClicked"] = false;

        //    if (((varGridEditableItem[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text) != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_CountUnits].Controls[0] as TextBox));
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //    }
        //    hdfSearchComponent.Value = "";
        //}

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                ViewState["Search_From_TextChange"] = true;
                                btnGetDetail_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Freeze_Successfully]["Description"].ToString();
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Freeze_Successfully]["Description"].ToString();
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                                }
                            }
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, true);
                                txtOrganizationUnit_TextChanged(sender, e);
                            }
                            else
                            {
                                txtOrganizationUnitCode.Text = ViewState["OrganizationUnitCode"].ToString();
                            }
                            //Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_WH"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtWareHouseCode.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, true);
                                txtWareHouseCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtWareHouseCode.Text = ViewState["WareHouseCode"].ToString();
                            }
                            // Set_Focus_To_Next_Control(txtWareHouseCode);
                            ViewState["ConfirmationPostBack_WH"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SL"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtStoragelocationcode.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, true);
                                txtStorageLocationCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtStoragelocationcode.Text = ViewState["StorageLocationCode"].ToString();
                            }
                            //Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                            ViewState["ConfirmationPostBack_SL"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_SS"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtStorageSectioncode.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, true);
                                txtStorageSectionCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtStorageSectioncode.Text = ViewState["StorageSectionCode"].ToString();
                            }
                            //Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                            ViewState["ConfirmationPostBack_SS"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        //if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        //{
                        //    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                        //    if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                        //    {
                        //        // txtOpeningStockNo.Text = ViewState["OpeningStockNo"].ToString();
                        //        ViewState["Search_From_TextChange"] = true;
                        //        //btnSearch_Click(sender, e);
                        //        if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                        //        {
                        //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["OpeningStockNo"];
                        //        }
                        //        else
                        //        {
                        //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["OpeningStockNo"];
                        //        }
                        //    }
                        //    else
                        //    {
                        //        //Clear_Page_Control(true);
                        //        hdfOrganizationUnitID.Value = ViewState["OrgUnitID"].ToString();
                        //        txtOrganizationUnitCode.Text = ViewState["OrgUnitCode"].ToString();
                        //        txtOrganizationUnit.Text = ViewState["OrgUnit"].ToString();
                        //        Set_Operation_Button();
                        //        if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                        //        {
                        //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["OpeningStockNo"];
                        //        }
                        //        else
                        //        {
                        //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["OpeningStockNo"];
                        //        }
                        //    }
                        //    ViewState["OpeningStockNo"] = "";
                        //    ViewState["ConfirmationPostBack_Save"] = false;
                        //    hdfSoftwareSubComponentID.Value = "";
                        //}
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock));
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

                                case (short)(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan):
                                case (short)(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU):
                                case (short)(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_WH):
                                    {
                                        if (varSearchComponent[2].ToString() == txtPhysicalinvetoryplannocode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPhysicalInventoryPlanID);
                                            varControlArrayList.Add(hdfPhysicalInventoryPlanReferenceID);
                                            varControlArrayList.Add(txtPhysicalinvetoryplannocode);
                                            varControlArrayList.Add(txtPhysicalinventoryplandescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            DataRow My_DataRow;


                                            if (hdfPhysicalInventoryPlanID.Value != "" && hdfPhysicalInventoryPlanReferenceID.Value != "")
                                            {
                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan_OU, txtPhysicalinvetoryplannocode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPhysicalinvetoryplannocode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfPhysicalInventoryPlanID.Value), Convert.ToInt32(hdfPhysicalInventoryPlanReferenceID.Value), BL_Common.Common.Enum_Common_Status.Authorize, txtPhysicalinvetoryplannocode.Text, BL_Common.Common.Enum_SituationID.Two);

                                                if (My_DataRow["OrganizationUnitID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                {
                                                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                                                    {

                                                        hdfOrganizationUnitID.Value = My_DataRow["OrganizationUnitID"].ToString();
                                                        txtOrganizationUnitCode.Text = My_DataRow["OrganizationUnitCode"].ToString();
                                                        txtOrganizationUnit.Text = My_DataRow["OrganizationUnit"].ToString();
                                                    }
                                                    ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;

                                                    hdfStoragelcoationID.Value = My_DataRow["StorageLocationID"].ToString();
                                                    txtStoragelocationcode.Text = My_DataRow["StorageLocationCode"].ToString();
                                                    txtStoragelocation.Text = My_DataRow["StorageLocation"].ToString();
                                                    ViewState["StorageLocationCode"] = txtStoragelocationcode.Text;

                                                    txtOrganizationUnitCode.ReadOnly = true;
                                                    imgbtnOrganizationUnit.Enabled = false;
                                                    if (Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value) != 0)
                                                    {
                                                        txtStoragelocationcode.ReadOnly = true;
                                                        imgbtnStoragelocation.Enabled = false;
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                                    }
                                                    else
                                                    {
                                                        txtStoragelocationcode.ReadOnly = false;
                                                        imgbtnStoragelocation.Enabled = true;
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragelocationcode);
                                                    }
                                                    hdfWarehouseID.Value = "";
                                                    txtWareHouseCode.Text = "";
                                                    txtWareHouse.Text = "";
                                                    hdfWarehouseCalendarStartingDate.Value = "";

                                                    hdfStorageSectionID.Value = "";
                                                    txtStorageSectioncode.Text = "";
                                                    txtStorageSection.Text = "";


                                                    hdfStorageBinID.Value = "";
                                                    txtStorageBincode.Text = "";
                                                    txtStorageBin.Text = "";

                                                    txtWareHouseCode.ReadOnly = true;
                                                    imgbtnWareHouseCode.Enabled = false;
                                                    lblWareHouse.Font.Bold = false;


                                                    txtStorageSectioncode.ReadOnly = true;
                                                    imgbtnStorageSection.Enabled = false;
                                                    rqfvStorageSection.Enabled = false;
                                                    lblStorageSectioncode.Font.Bold = false;

                                                    txtStorageBincode.ReadOnly = true;
                                                    imgbtnStorageBin.Enabled = false;
                                                    lblStorageBincode.Font.Bold = false;


                                                }

                                                else if (My_DataRow["WarehouseID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                {
                                                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                                                    {
                                                        hdfWarehouseID.Value = My_DataRow["WarehouseID"].ToString();
                                                        txtWareHouseCode.Text = My_DataRow["WarehouseCode"].ToString();
                                                        txtWareHouse.Text = My_DataRow["Warehouse"].ToString();
                                                    }
                                                    ViewState["WareHouseCode"] = txtWareHouseCode.Text;

                                                    hdfStorageSectionID.Value = My_DataRow["StorageSectionID"].ToString();
                                                    txtStorageSectioncode.Text = My_DataRow["StorageSectionCode"].ToString();
                                                    txtStorageSection.Text = My_DataRow["StorageSection"].ToString();
                                                    ViewState["StorageSectionCode"] = txtStorageSectioncode.Text;

                                                    txtWareHouseCode.ReadOnly = true;
                                                    imgbtnWareHouseCode.Enabled = false;
                                                    if (Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value) != 0)
                                                    {
                                                        txtStorageSectioncode.ReadOnly = true;
                                                        imgbtnStorageSection.Enabled = false;
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                                    }
                                                    else
                                                    {
                                                        txtStorageSectioncode.ReadOnly = false;
                                                        imgbtnStorageSection.Enabled = true;
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageSectioncode);
                                                    }

                                                    hdfOrganizationUnitID.Value = "";
                                                    txtOrganizationUnitCode.Text = "";
                                                    txtOrganizationUnit.Text = "";


                                                    hdfStoragelcoationID.Value = "";
                                                    txtStoragelocationcode.Text = "";
                                                    txtStoragelocation.Text = "";

                                                    txtWareHouseCode.ReadOnly = true;
                                                    imgbtnWareHouseCode.Enabled = false;
                                                    lblWareHouse.Font.Bold = false;

                                                    txtStoragelocationcode.ReadOnly = true;
                                                    imgbtnStoragelocation.Enabled = false;
                                                    rqfvStorageLocation.Enabled = false;
                                                    lblStoragelocationcode.Font.Bold = false;

                                                    txtOrganizationUnitCode.ReadOnly = true;
                                                    imgbtnOrganizationUnit.Enabled = false;
                                                    lblOrganizationUnit.Font.Bold = false;

                                                }
                                                ViewState["ReorderTolerancePositive"] = My_DataRow["ReorderTolerancePositive"].ToString();
                                                ViewState["ReorderToleranceNegative"] = My_DataRow["ReorderToleranceNegative"].ToString();

                                            }
                                            else
                                            {
                                                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                                                {
                                                    hdfOrganizationUnitID.Value = "";
                                                    txtOrganizationUnitCode.Text = "";
                                                    txtOrganizationUnit.Text = "";
                                                    txtOrganizationUnitCode.ReadOnly = false;
                                                    imgbtnOrganizationUnit.Enabled = true;

                                                    hdfWarehouseID.Value = "";
                                                    txtWareHouseCode.Text = "";
                                                    txtWareHouse.Text = "";
                                                    txtWareHouseCode.ReadOnly = false;
                                                    imgbtnWareHouseCode.Enabled = true;
                                                }
                                                hdfStoragelcoationID.Value = "";
                                                txtStoragelocationcode.Text = "";
                                                txtStoragelocation.Text = "";

                                                hdfStorageSectionID.Value = "";
                                                txtStorageSectioncode.Text = "";
                                                txtStorageSection.Text = "";



                                                txtStoragelocationcode.ReadOnly = false;
                                                imgbtnStoragelocation.Enabled = true;
                                                rqfvStorageLocation.Enabled = false;
                                                txtStorageSectioncode.ReadOnly = false;
                                                imgbtnStorageSection.Enabled = true;
                                                rqfvStorageSection.Enabled = false;
                                                txtStorageBincode.ReadOnly = false;
                                                imgbtnStorageBin.Enabled = true;
                                                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PhysicalInventoryCountID"]), Convert.ToInt32(ViewState["ReferenceID"]), true);

                                            }
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanyCode);
                                            varControlArrayList.Add(txtCompany);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCompanyID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalinvetoryplannocode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                    {
                                        if (varSearchComponent[2].ToString() == txtWareHouseCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfWarehouseID);
                                            varControlArrayList.Add(txtWareHouseCode);
                                            varControlArrayList.Add(txtWareHouse);
                                            varControlArrayList.Add(hdfWarehouseCalendarStartingDate);
                                            varControlArrayList.Add(hdfStockIsManagedInSubDivision);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);

                                            if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                                            {
                                                hdfOrganizationUnitID.Value = "";
                                                txtOrganizationUnitCode.Text = "";
                                                txtOrganizationUnit.Text = "";
                                                hdfOUCalendarStartingDate.Value = "";

                                                txtOrganizationUnitCode.ReadOnly = true;
                                                imgbtnOrganizationUnit.Enabled = false;


                                                hdfStoragelcoationID.Value = "";
                                                txtStoragelocationcode.Text = "";
                                                txtStoragelocation.Text = "";

                                                txtStoragelocationcode.ReadOnly = true;
                                                imgbtnStoragelocation.Enabled = false;
                                                rqfvStorageLocation.Enabled = false;
                                                lblStorageSectioncode.Font.Bold = true;


                                                lblWareHouse.Font.Bold = true;
                                                lblOrganizationUnit.Font.Bold = false;

                                                // rqfvOrganizationUnitCode.Enabled = false;
                                                // SetGridColumn(false, true);
                                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOpeningStockNo);
                                            }
                                            else
                                            {
                                                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0)
                                                {
                                                    lblWareHouse.Font.Bold = false;
                                                    lblOrganizationUnit.Font.Bold = false;
                                                }
                                                //rqfvOrganizationUnitCode.Enabled = true;
                                                txtOrganizationUnitCode.ReadOnly = false;
                                                imgbtnOrganizationUnit.Enabled = true;


                                                if (Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value) == 0)
                                                {
                                                    lblWareHouse.Font.Bold = false;
                                                    lblStoragelocationcode.Font.Bold = false;
                                                }
                                                rqfvStorageLocation.Enabled = true;
                                                txtStoragelocationcode.ReadOnly = false;
                                                imgbtnStoragelocation.Enabled = true;

                                                // SetGridColumn(false, false);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                                            }

                                            ViewState["WareHouseCode"] = txtWareHouseCode.Text;
                                            //Set_Focus_To_Next_Control(txtWareHouseCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                            {
                                                hdfWarehouseID.Value = "";
                                                txtWareHouseCode.Text = "";
                                                txtWareHouse.Text = "";
                                                hdfWarehouseCalendarStartingDate.Value = "";

                                                hdfStorageSectionID.Value = "";
                                                txtStorageSectioncode.Text = "";
                                                txtStorageSection.Text = "";


                                                hdfStorageBinID.Value = "";
                                                txtStorageBincode.Text = "";
                                                txtStorageBin.Text = "";

                                                txtWareHouseCode.ReadOnly = true;
                                                imgbtnWareHouseCode.Enabled = false;
                                                lblWareHouse.Font.Bold = false;


                                                txtStorageSectioncode.ReadOnly = true;
                                                imgbtnStorageSection.Enabled = false;
                                                rqfvStorageSection.Enabled = false;
                                                lblStorageSectioncode.Font.Bold = false;

                                                txtStorageBincode.ReadOnly = true;
                                                imgbtnStorageBin.Enabled = false;
                                                lblStorageBincode.Font.Bold = false;

                                                lblOrganizationUnit.Font.Bold = true;

                                                // SetGridColumn(true, false);
                                            }
                                            else
                                            {
                                                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) == 0)
                                                {
                                                    lblWareHouse.Font.Bold = false;
                                                    lblOrganizationUnit.Font.Bold = false;
                                                }
                                                txtWareHouseCode.ReadOnly = false;
                                                imgbtnWareHouseCode.Enabled = true;


                                                if (Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value) == 0)
                                                {
                                                    lblStorageSectioncode.Font.Bold = false;
                                                    lblOrganizationUnit.Font.Bold = false;
                                                }
                                                txtStorageSectioncode.ReadOnly = false;
                                                imgbtnStorageSection.Enabled = true;


                                                if (Convert.ToInt32(hdfStorageBinID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageBinID.Value) == 0)
                                                {
                                                    lblStorageBincode.Font.Bold = false;
                                                    lblOrganizationUnit.Font.Bold = false;
                                                }
                                                txtStorageBincode.ReadOnly = false;
                                                imgbtnStorageBin.Enabled = true;

                                                // SetGridColumn(false, false);
                                            }

                                            ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                            // Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemTypeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemTypeID);
                                            varControlArrayList.Add(txtItemTypeCode);
                                            varControlArrayList.Add(txtItemType);
                                            varControlArrayList.Add(hdfItemCategoryID);
                                            varControlArrayList.Add(txtItemCategoryCode);
                                            varControlArrayList.Add(txtItemCategory);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                            if (hdfItemTypeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                            }
                                            else
                                            {
                                                if (Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value) != 0)
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStocktype);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                                }
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemGroupID);
                                            varControlArrayList.Add(txtItemGroupCode);
                                            varControlArrayList.Add(txtItemGroup);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfItemGroupID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStocktype);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemCategoryCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemCategoryID);
                                            varControlArrayList.Add(txtItemCategoryCode);
                                            varControlArrayList.Add(txtItemCategory);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfItemCategoryID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStocktype);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorage_Location:
                                    {
                                        if (varSearchComponent[2].ToString() == txtStoragelocationcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfStoragelcoationID);
                                            varControlArrayList.Add(txtStoragelocationcode);
                                            varControlArrayList.Add(txtStoragelocation);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfStoragelcoationID.Value != "")
                                            {
                                                ViewState["StorageLocationCode"] = txtStoragelocationcode.Text;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStoragelocationcode);

                                            }
                                            // Set_Focus_To_Next_Control(txtPriceList);
                                        }

                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageSection:
                                    {

                                        if (varSearchComponent[2].ToString() == txtStorageSectioncode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfStorageSectionID);
                                            varControlArrayList.Add(txtStorageSectioncode);
                                            varControlArrayList.Add(txtStorageSection);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfStorageSectionID.Value != "")
                                            {
                                                ViewState["StorageSectionCode"] = txtStorageSectioncode.Text;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageSectioncode);
                                            }
                                            // Set_Focus_To_Next_Control(txtPriceList);
                                        }


                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MStorageBin:
                                    {

                                        if (varSearchComponent[2].ToString() == txtStorageBincode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfStorageBinID);
                                            varControlArrayList.Add(txtStorageBincode);
                                            varControlArrayList.Add(txtStorageBin);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfStorageBinID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStorageBincode);
                                            }
                                            // Set_Focus_To_Next_Control(txtPriceList);
                                        }


                                    }
                                    break;





                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                //    {
                                //        if (hdfSearchComponent.Value != "")
                                //        {
                                //            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                //            {
                                //                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                //                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ItemCode)
                                //                {
                                //                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox);
                                //                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                //                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox);
                                //                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);


                                //                    hdfSearchComponent.Value = "";

                                //                    DataRow My_DataRow;
                                //                    if ((((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) != "")
                                //                    {
                                //                        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                //                        {
                                //                            if (objLogin_Information.MultiLanguageSupported == true)
                                //                            {
                                //                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox));
                                //                            }
                                //                            else
                                //                            {
                                //                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox));

                                //                            }
                                //                        }
                                //                        else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                                //                        {
                                //                            if (objLogin_Information.MultiLanguageSupported == true)
                                //                            {
                                //                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox));
                                //                            }
                                //                            else
                                //                            {
                                //                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox));

                                //                            }
                                //                        }

                                //                        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                //                        {
                                //                            if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) == 0)
                                //                            {
                                //                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, "", false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), "", false, false, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                                //                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageLocationID"].ToString();
                                //                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationCode].Controls[0] as TextBox).Text = My_DataRow["StorageLocationCode"].ToString();
                                //                                ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocation].Controls[0] as TextBox).Text = My_DataRow["StorageLocation"].ToString();

                                //                                if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageLocationID].Controls[0] as RadNumericTextBox).Text) != 0)
                                //                                {
                                //                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CountUnits].Controls[0] as TextBox));
                                //                                }
                                //                            }
                                //                        }

                                //                        if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                                //                        {
                                //                            if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) == 0)
                                //                            {
                                //                                if (hdfStockIsManagedInSubDivision.Value == "" ? false : Convert.ToBoolean(hdfStockIsManagedInSubDivision.Value) == true)
                                //                                {
                                //                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Eight, true, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, "", false, true, HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, 0, 0, Convert.ToByte(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StockStatusID].Controls[0] as RadComboBox).SelectedValue), Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text), "", false, false, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                                //                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageSectionID"].ToString();
                                //                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionCode].Controls[0] as TextBox).Text = My_DataRow["StorageSectionCode"].ToString();
                                //                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSection].Controls[0] as TextBox).Text = My_DataRow["StorageSection"].ToString();
                                //                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text = My_DataRow["StorageBinID"].ToString();
                                //                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox).Text = My_DataRow["StorageBinCode"].ToString();
                                //                                    ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox).Text = My_DataRow["StorageBin"].ToString();

                                //                                    if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinID].Controls[0] as RadNumericTextBox).Text) != 0)
                                //                                    {
                                //                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CountUnits].Controls[0] as TextBox));
                                //                                    }
                                //                                    else
                                //                                    {
                                //                                        if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageSectionID].Controls[0] as RadNumericTextBox).Text) != 0)
                                //                                        {
                                //                                            if (objLogin_Information.MultiLanguageSupported == true)
                                //                                            {
                                //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBinCode].Controls[0] as TextBox));
                                //                                            }
                                //                                            else
                                //                                            {
                                //                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_StorageBin].Controls[0] as TextBox));
                                //                                            }
                                //                                        }
                                //                                    }
                                //                                }
                                //                            }
                                //                        }
                                //                    }
                                //                    else
                                //                    {
                                //                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                //                    }
                                //                }
                                //                Session["grdItemInformation_Row"] = null;
                                //            }
                                //        }
                                //    }
                                //    break;
                            }
                        }

                    }
                    break;
            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
            hdfSearchComponent.Value = "";
        }

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out int varPhysicalInventoryCountID, out int varPhysicalInventoryCountReferenceID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            varPhysicalInventoryCountID = 0;
            varPhysicalInventoryCountReferenceID = 0;
            int varError_Number = 0;
            try
            {

                //*** Screen wise changes for parameters
                varError_Number = objWS_MaterialManagement.LO_TPhysicalInventoryCount_Insert(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(hdfPhysicalInventoryPlanID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPhysicalInventoryPlanID.Value), Convert.ToInt32(hdfPhysicalInventoryPlanReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPhysicalInventoryPlanReferenceID.Value), 0,
                                  Convert.ToInt32(hdfStoragelcoationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStoragelcoationID.Value), Convert.ToInt32(hdfStorageSectionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageSectionID.Value), Convert.ToInt32(hdfStorageBinID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStorageBinID.Value), varFromAuthorized,
                                  (Session["LO_MPhysicalInventoryCount_Detail"] as DataSet), out varPhysicalInventoryCountID, out varPhysicalInventoryCountReferenceID);
                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Freeze)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Save"] = true;
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSTNnumber);
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            finally
            {
                objWS_MaterialManagement = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["LO_MPhysicalInventoryCount_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_MaterialManagement.LO_TPhysicalInventoryCount_Update((int)Sql_MyDataSet.Tables[pconstDataSet_Table_LO_MPhysicalInventoryCount].Rows[pvarDataSet_RowCounter]["PhysicalInventoryCountID"], (int)Sql_MyDataSet.Tables[pconstDataSet_Table_LO_MPhysicalInventoryCount].Rows[pvarDataSet_RowCounter]["ReferenceID"],
                   varFromAuthorized, (DataSet)Session["LO_MPhysicalInventoryCount_Detail"]);
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Freeze)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        Set_Control_Value_From_DataSet();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                    Set_Operation_Button();
                }
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }

                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
            }
            finally
            {
                objWS_MaterialManagement = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (Session["LO_MPhysicalInventoryCount_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                Sql_MyDataSet.Tables[pconstDataSet_Table_LO_MPhysicalInventoryCount].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);


                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["LO_MPhysicalInventoryCount_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }
        #endregion

        #region Cancel_Record

        protected void Cancel_Record()
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["LO_MPhysicalInventoryCount_DataSet"] as DataSet);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryCount), Convert.ToInt32(ViewState["PhysicalInventoryCountID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                //if (Update_Into_DataSet() == true)
                //{
                Set_Control_Value_From_DataSet();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                //}
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        //#region Authorize_Record

        //protected void Authorize_Record()
        //{
        //    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
        //    DataSet Sql_MyDataSet = new DataSet();
        //    Sql_MyDataSet = (Session["LO_MPhysicalInventoryCount_DataSet"] as DataSet);

        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryCount), Convert.ToInt32(ViewState["PhysicalInventoryCountID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, null) == 0)
        //    {
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        //if (Update_Into_DataSet() == true)
        //        //{
        //        Set_Control_Value_From_DataSet();
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
        //        //}
        //        Set_Operation_Button();
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        //    }
        //}

        //#endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, false);
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {

                        int varError_Number = 0;
                        int varPhysicalInventoryCountID = 0;
                        int varReferenceID = 0;
                        switch (Convert.ToByte(cmbStatus.SelectedValue))
                        {
                            case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                                {
                                    if ((bool)ViewState["ScreenInEditMode"] == true)
                                    {
                                        varError_Number = Update_Record(false);
                                        if (varError_Number == 0)
                                        {
                                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                        }
                                        else
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        }
                                    }
                                    else
                                    {
                                        varError_Number = Insert_Record(false, out varPhysicalInventoryCountID, out varReferenceID);
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Freeze:
                                {
                                    varError_Number = Update_Record(true);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Freeze_Successfully]["Description"].ToString();
                                    }
                                    //Authorize_Record();
                                }
                                break;

                            case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                                {
                                    Cancel_Record();
                                }
                                break;
                        }
                    }
                }
            }

        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {

                        int varError_Number = 0;
                        int varPhysicalInventoryCountID = 0;
                        int varReferenceID = 0;



                        switch (Convert.ToByte(cmbStatus.SelectedValue))
                        {
                            case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                                {
                                    varError_Number = Insert_Record(true, out varPhysicalInventoryCountID, out varReferenceID);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Freeze_Sucessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Freeze_Fail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
                                    }
                                }
                                break;
                        }
                    }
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

        protected void btnRefresh_Click(object sender, EventArgs e)
        {

            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["LO_MPhysicalInventoryCount_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);
                    Session["LO_MPhysicalInventoryCount_DataSet"] = Sql_MyDataSet;
                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();


                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }



        }

        //#region Set_Operation_Button

        //private void Set_Operation_Button()
        //{
        //    try
        //    {
        //        BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, false);
        //        //Set_Navigate_Button();
        //        BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["LO_MPhysicalInventoryCount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
        //        throw ex;
        //    }
        //}

        //#endregion

        //#region Set_Navigate_Button

        //protected void Set_Navigate_Button()
        //{
        //    try
        //    {
        //        BL_Common.Form_Common_Method.Set_Navigate_Button((Session["LO_MPhysicalInventoryCount_DataSet"] == null ? null : (Session["LO_MPhysicalInventoryCount_DataSet"] as DataSet).Tables[pconstDataSet_Table_LO_MPhysicalInventoryCount]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
        //        throw ex;
        //    }
        //}

        //#endregion

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void txtCountedDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        protected void calCountedDate_SelectionChanged(object sender, EventArgs e)
        {
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            PopupControlExtender pceCountedDate = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceCountedDate");
            pceCountedDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
        }
    }
}
