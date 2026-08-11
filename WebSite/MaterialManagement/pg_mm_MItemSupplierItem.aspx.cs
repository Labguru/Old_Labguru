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

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_MItemSupplierItem : System.Web.UI.Page
    {
        //*** Replace MM_MSupplierItemInformation With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_SupplierItemInformation = 0;

        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        int pvarDataSet_RowCounter;

        #region grdItemInformation
        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_SupplierItemInformationID = "SupplierItemInformationID";
        const string pconst_grdItemInformation_LanguageID = "LanguageID";
        //const string pconst_grdItemInformation_SupplierID = "SupplierID#";
        //const string pconst_grdItemInformation_SupplierCode = "SupplierCode@";
        //const string pconst_grdItemInformation_Supplier = "Supplier$";
        const string pconst_grdItemInformation_ItemID = "ItemID#";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item";
        const string pconst_grdItemInformation_SupplierItemNumber = "SupplierItemNumber";
        const string pconst_grdItemInformation_SupplierItemNumber1 = "SupplierItemNumber1";
        const string pconst_grdItemInformation_SupplierItemName = "SupplierItemName#";
        const string pconst_grdItemInformation_SupplierItemName1 = "SupplierItemName1";
        const string pconst_grdItemInformation_SupplierGroup = "SupplierGroup";
        const string pconst_grdItemInformation_SupplierGroup1 = "SupplierGroup1";
        const string pconst_grdItemInformation_SupplierSubRange = "SupplierSubRange";
        const string pconst_grdItemInformation_SupplierSubRange1 = "SupplierSubRange1";
        const string pconst_grdItemInformation_Language = "Language";
        const string pconst_grdItemInformation_StrictlyFollowedPermission = "StrictlyFollowedPermission";
        const string pconst_grdItemInformation_SerialNo = "SerialNo";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";
        const string pconst_grdItemInformation_Mapped = "Mapped";

        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 2;
        const int pconst_grdItemInformation_ColIndex_SupplierItemInformationID = 3;
        const int pconst_grdItemInformation_ColIndex_LanguageID = 4;
        //const int pconst_grdItemInformation_ColIndex_SupplierID = 4;
        //const int pconst_grdItemInformation_ColIndex_SupplierCode = 4;
        //const int pconst_grdItemInformation_ColIndex_Supplier = 5;
        const int pconst_grdItemInformation_ColIndex_ItemID = 5;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 6;
        const int pconst_grdItemInformation_ColIndex_Item = 7;
        const int pconst_grdItemInformation_ColIndex_SupplierItemNumber = 8;
        const int pconst_grdItemInformation_ColIndex_SupplierItemNumber1 = 9;
        const int pconst_grdItemInformation_ColIndex_SupplierItemName = 10;
        const int pconst_grdItemInformation_ColIndex_SupplierItemName1 = 11;
        const int pconst_grdItemInformation_ColIndex_SupplierGroup = 12;
        const int pconst_grdItemInformation_ColIndex_SupplierGroup1 = 13;
        const int pconst_grdItemInformation_ColIndex_SupplierSubRange = 14;
        const int pconst_grdItemInformation_ColIndex_SupplierSubRange1 = 15;
        const int pconst_grdItemInformation_ColIndex_Language = 16;
        const int pconst_grdItemInformation_ColIndex_StrictlyFollowedPermission = 17;        
        const int pconst_grdItemInformation_ColIndex_Createdby = 18;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 19;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 20;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 21;
        const int pconst_grdItemInformation_ColIndex_Mapped = 22;
        #endregion

        #region grdItemInformationDetail

        const string pconst_grdItemInformationDetail_Edit = "Edit";
        const string pconst_grdItemInformationDetail_Delete = "Delete";
        const string pconst_grdItemInformationDetail_SupplierID = "SupplierID";
        const string pconst_grdItemInformationDetail_ItemID = "ItemID";
        const string pconst_grdItemInformationDetail_CompanyID = "CompanyID#";
        const string pconst_grdItemInformationDetail_CompanyCode = "CompanyCode@$";
        const string pconst_grdItemInformationDetail_CompanyCode1 = "CompanyCode@";
        const string pconst_grdItemInformationDetail_Company = "Company$";
        const string pconst_grdItemInformationDetail_OrganizationUnitID = "OrganizationUnitID#";
        const string pconst_grdItemInformationDetail_OrganizationUnitCode = "OrganizationUnitCode@$";
        const string pconst_grdItemInformationDetail_OrganizationUnitCode1 = "OrganizationUnitCode@";
        const string pconst_grdItemInformationDetail_OrganizationUnit = "OrganizationUnit$";
        const string pconst_grdItemInformationDetail_LeadDays = "LeadDays#";
        const string pconst_grdItemInformationDetail_PricelistID = "ParentPricelistID";
        const string pconst_grdItemInformationDetail_PricelistCode = "ParentPricelistCode@";
        const string pconst_grdItemInformationDetail_Pricelist = "ParentPricelist$";
        const string pconst_grdItemInformationDetail_Createdby = "Createdby ";
        const string pconst_grdItemInformationDetail_CreationDate = "CreationDate";
        const string pconst_grdItemInformationDetail_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformationDetail_ModificationDate = "ModificationDate";


        const int pconst_grdItemInformationDetail_ColIndex_Edit = 0;
        const int pconst_grdItemInformationDetail_ColIndex_Delete = 1;
        const int pconst_grdItemInformationDetail_ColIndex_SupplierID = 2;
        const int pconst_grdItemInformationDetail_ColIndex_ItemID = 3;
        const int pconst_grdItemInformationDetail_ColIndex_CompanyID = 4;
        const int pconst_grdItemInformationDetail_ColIndex_CompanyCode = 5;
        const int pconst_grdItemInformationDetail_ColIndex_Company = 6;
        const int pconst_grdItemInformationDetail_ColIndex_OrganizationUnitID = 7;
        const int pconst_grdItemInformationDetail_ColIndex_OrganizationUnitCode = 8;
        const int pconst_grdItemInformationDetail_ColIndex_OrganizationUnit = 9;
        const int pconst_grdItemInformationDetail_ColIndex_LeadDays = 10;
        const int pconst_grdItemInformationDetail_ColIndex_PricelistID = 11;
        const int pconst_grdItemInformationDetail_ColIndex_PricelistCode = 12;
        const int pconst_grdItemInformationDetail_ColIndex_Pricelist = 13;
        const int pconst_grdItemInformationDetail_ColIndex_Createdby = 14;
        const int pconst_grdItemInformationDetail_ColIndex_CreationDate = 15;
        const int pconst_grdItemInformationDetail_ColIndex_ModifyBy = 16;
        const int pconst_grdItemInformationDetail_ColIndex_ModificationDate = 17;
        #endregion

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvSupplier.ErrorMessage = (ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvSupplierGetDetail.ErrorMessage = (ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvItemCategory.ErrorMessage = (ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                //BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, false);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_ItemID, pconst_grdItemInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (objWS_MaterialManagement.Check_MM_MCheckSupplier_Deactivated_Islast(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), (objLogin_Information.LoginCompanyID)) == true)
                //{
                //    ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}


                for (int i = 0; i < (ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean((ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false) //&& Convert.ToBoolean((ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_GroupItem]) == false)
                    {
                        for (int j = i + 1; j < (ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[0].Rows.Count; j++)
                        {
                            if ((ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_ColIndex_ItemID] == (ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[0].Rows[j][pconst_grdItemInformation_ColIndex_ItemID])
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                                grdItemInformation.Focus();
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }
                //-------  Detail grtid validation --------//
                //if ((grdItemInformationDetail.EditItems.Count != 0) || (grdItemInformationDetail.MasterTableView.IsItemInserted == true))
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,grdItemInformation );
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemID) == false)
                {
                    //ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, true, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_SupplierItemNumber) == false)
                //{
                //    //ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, true, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_SupplierItemName) == false)
                //{
                //    //ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, true, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_SupplierItemNumber) == false)
                //{
                //    //ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                byte retVal = objWS_MaterialManagement.MM_MSupplierItemInformation_SavingValidations(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID));

                switch (retVal)
                {
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen:
                        {
                            ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        //break;
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One:
                        {

                        }
                        break;
                }

                //for (int i = 0; i < (ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                //{
                //    int varItem = 0;
                //    varItem = Convert.ToInt32((ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_ColIndex_ItemID]);
                //    DataSet dtTempfilterRows = new DataSet();
                //    //dtTempfilterRows = (ViewState["MM_MSupplierItemInformation_Item_Detail"] as DataSet).Copy();
                //    //dtTempfilterRows.Tables[0].Rows.Clear();

                //    DataView dv = (ViewState["MM_MSupplierItemInformation_Item_Detail"] as DataSet).Tables[pconstDataSet_Table_SupplierItemInformation].DefaultView;
                //    dv.RowFilter = "ItemID =" + varItem ;
                //    DataTable dtTable=dv.ToTable();



                //    dtTempfilterRows.Tables.Add(dtTable);                    
                //    ///


                //    if (dtTempfilterRows.Tables[0].Rows.Count > 0)
                //    {
                //        if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, dtTempfilterRows.Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformationDetail_ColIndex_Delete, true, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformationDetail_ColIndex_CompanyID, pconst_grdItemInformationDetail_ColIndex_OrganizationUnitID) == false)
                //        {
                //            ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformationDetail);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //}

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        #endregion
        
        #region CheckForRepeatedItemsContstituent
        private void CheckForRepeatedItemsContstituent()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (ViewState["MM_MSupplierItemInformation_Detail"] as DataSet);
            try
            {

                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        for (int j = i + 1; j < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; j++)
                        {
                            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][(pconst_grdItemInformation_ColIndex_ItemID)].ToString() == SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ColIndex_ItemID].ToString())
                            {
                                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdItemInformation_ColIndex_Mapped]) == true)
                                {
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ColIndex_Delete] = true;
                                }
                                else
                                {
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdItemInformation_ColIndex_Delete] = true;
                                }
                            }
                        }
                    }
                    ViewState["MM_MSupplierItemInformation_Detail"] = SQL_MyDataSet_Detail_Information;
                    DataSet SQL_MyDataSet_Detail_Information_updated = new DataSet();
                    SQL_MyDataSet_Detail_Information_updated = (ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Copy();

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information_updated.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_updated.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == true)
                        {
                            (ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[0].Rows[i].Delete();
                        }
                    }
                    (ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).AcceptChanges();
                    BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                }
            }
            catch  
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }

        }
        #endregion

        #region Search_Detail_Information

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varSupplierItemInformationID, bool varFromPageLoad, byte varMapUnmapID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                if (varSupplierItemInformationID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    ViewState["MM_MSupplierItemInformation_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["MM_MSupplierItemInformation_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else if (varSupplierItemInformationID == 0 && varFromPageLoad == false)
                {
                    (ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_SupplierItemInformation].Rows.Clear();
                    ViewState["MM_MSupplierItemInformation_Detail_Original"] = (ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Copy();
                    returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    returnVal = objWS_MaterialManagement.MM_MSupplierItemInformation_Search_Detail_Information(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), "", Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), varMapUnmapID, out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);
                    if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        (ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                        //ViewState["MM_MSupplierItemInformation_Detail"] = SQL_MyDataSet_Detail_Information;
                        ViewState["MM_MSupplierItemInformation_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                        //ViewState["ItemID"] = (grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_ItemID]).Text;
                        CheckForRepeatedItemsContstituent();
                        returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    }
                    else
                    {
                        returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }                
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

        private void Set_Grid_Value_From_DataSet(int varSupplierItemInformationID, bool varFromPageLoad, byte varMapUnmapID)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                if (Search_Detail_Information(varSupplierItemInformationID, varFromPageLoad, varMapUnmapID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (DataSet)ViewState["MM_MSupplierItemInformation_Detail"];
                    grdItemInformation.VirtualItemCount = (ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[0].Rows.Count;                    
                    grdItemInformation.Rebind();
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Detail_Information

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Item_Detail_Information(int varSupplierID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                if (varSupplierID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformationDetail);
                    ViewState["MM_MSupplierItemInformation_Item_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["MM_MSupplierItemInformation_Item_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varSupplierID == 0 && varFromPageLoad == false)
                {
                    //BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformationDetail);

                    (ViewState["MM_MSupplierItemInformation_Item_Detail"] as DataSet).Tables[pconstDataSet_Table_SupplierItemInformation].Rows.Clear();
                    ViewState["MM_MSupplierItemInformation_Item_Detail_Original"] = (ViewState["MM_MSupplierItemInformation_Item_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_MSupplierItemInformation_Search_Item_Detail_Information(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToInt32(ViewState["ItemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ItemID"].ToString()));

                    //(ViewState["MM_MSupplierItemInformation_Item_Detail"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                    ViewState["MM_MSupplierItemInformation_Item_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_MSupplierItemInformation_Item_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        //#region Set_Grid_Value_From_Item_DataSet

        //private void Set_Grid_Value_From_Item_DataSet(int varItemID, bool varFromPageLoad)
        //{
        //    try
        //    {
        //        if (Search_Item_Detail_Information(varItemID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            grdItemInformationDetail.DataSource = (ViewState["MM_MSupplierItemInformation_Item_Detail"] as DataSet).Tables[pconstDataSet_Table_SupplierItemInformation].Select("ItemID =" + Convert.ToInt32(ViewState["ItemID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ItemID"]));
        //            grdItemInformationDetail.VirtualItemCount = (ViewState["MM_MSupplierItemInformation_Item_Detail"] as DataSet).Tables[0].Rows.Count;
                    
        //            grdItemInformationDetail.DataBind();
        //            ViewState["Set_Edit_Delete_Column_Item"] = true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
        //        throw ex;
        //    }
        //}

        //#endregion

        #region Clear Rows of Grid-Session

        private void Clear_Rows_of_Grid_Session()
        {
            (ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[0].Rows.Clear();
            //(ViewState["MM_MSupplierItemInformation_Item_Detail"] as DataSet).Tables[0].Rows.Clear();
        }
        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_SupplierItemInformation].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                ViewState["SupplierItemInformationID"] = 0;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["Set_Edit_Delete_Column_Item"] = true;
                ViewState["pconst_grdItemInformation_DetailSerialNo"] = 0;

                txtSupplierCode.Text = "";
                txtSupplier.Text = "";
                hdfSupplierID.Value = "";
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtItemCategoryCode.Text = "";
                txtItemCategory.Text = "";
                hdfItemCategoryID.Value = "";

                txtItemGroupCode.Text = "";
                txtItemGroup.Text = "";
                hdfItemGroupID.Value = "";

                txtItemTypeCode.Text = "";
                txtItemType.Text = "";
                hdfItemTypeID.Value = "";

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierItemInformationID"]), true, Convert.ToByte(BL_Common.Common.Enum_Auto_common_MappedUnmapped.Mapped));

                ViewState["grdSupplierItemInformation_ItemsCount"] = 0;

                Session["MM_MSupplierItemInformation_DataAdapter"] = null;
                ViewState["MM_MSupplierItemInformation_DataSet"] = null;
                Session["grdItemInformationDetail_Row"] = null;
                Session["grdItemInformation_Row"] = null;

                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierItemInformation)] = null;

                ViewState["ItemID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //ViewState["SupplierID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;


                //grdItemInformation.DataSource = (ViewState["MM_MSupplierItemInformation_Detail"] as DataSet);
                //grdItemInformation.Rebind();

              //  Set_Grid_Value_From_Item_DataSet(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), true);
                //grdItemInformationDetail.MasterTableView.CommandItemDisplay = GridCommandItemDisplay.None;
                //grdItemInformation.DataSource = (ViewState["MM_MSupplierItemInformation_Item_Detail"] as DataSet);
                //grdItemInformationDetail.Rebind();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo
        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_mapunmap, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false, true);
        }
        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgbtnSupplier.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode, txtItemCategoryCode.ID, imgbtnItemCategory.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCode, txtItemGroupCode.ID, imgbtnItemGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode, txtItemTypeCode.ID, imgbtnItemType.ID, "", 0, "");

        }
        #endregion

        #region Page Load
        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {

                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierItemInformation);
                    ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                   // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmSupplierItemInformation);
                    
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["ItemID"] = 0;
                    //ViewState["SupplierID"] = 0;
                    ViewState["SupplierItemInformationID"] = 0;
                    ViewState["grdSupplierItemInformation_ItemsCount"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Set_Edit_Delete_Column_Item"] = true;
                    ViewState["pconst_grdItemInformation_DetailSerialNo"] = 0;

                    txtMapped.BackColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Const_BackColor_Of_MappedRow); 
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Fill_Combo();
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierItemInformationID"]), true, Convert.ToByte(BL_Common.Common.Enum_Auto_common_MappedUnmapped.Mapped));
                    //Set_Grid_Value_From_Item_DataSet(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), true);

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, null);
                    //BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformationDetail, null);

                    Set_Operation_Button();

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_SupplierItemName1].Visible = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_SupplierItemNumber1].Visible = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_SupplierSubRange1].Visible = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_SupplierGroup1].Visible = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Language].Visible = false;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_SupplierItemName1].Visible = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_SupplierItemNumber1].Visible = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_SupplierSubRange1].Visible = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_SupplierGroup1].Visible = false;
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Language].Visible = true;
                        }
                        else
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Language].Visible = false;
                        }
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                finally
                {
                    objWS_MaterialManagement = null;
                    objLogin_Information = null;
                }
            }
        }
        #endregion

        #region Operation Button
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    int varError_Number = 0;
                    //int varError_Number_Item_Detail = 0;
                    try
                    {


                        varError_Number = objWS_MaterialManagement.MM_MSupplierItemInformation_Save_Detail_Information(Convert.ToInt32(hdfSupplierID.Value.ToString()), (ViewState["MM_MSupplierItemInformation_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierItemInformation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierItemInformation)] as DataSet)));

                        //if (varError_Number == 0)
                        //{
                        //    //varError_Number_Item_Detail = objWS_MaterialManagement.MM_MSupplierItemInformation_Save_Item_Detail_Information(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToInt32(ViewState["ItemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ItemID"].ToString()), objLogin_Information.LoginUserID, (ViewState["MM_MSupplierItemInformation_Item_Detail"] as DataSet));
                        //}

                        if (varError_Number == 0) // && varError_Number_Item_Detail == 0)
                        {
                            Clear_Rows_of_Grid_Session();
                            Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), false, Convert.ToByte(BL_Common.Common.Enum_Auto_common_MappedUnmapped.Mapped));
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        }
                        else
                        {

                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                            }
                        }

                    }
                    catch 
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_MaterialManagement = null;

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

            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_MSupplierItemInformation_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_SupplierItemInformation].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["MM_MSupplierItemInformation_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_SupplierItemInformation].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SupplierItemInformation].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                    }

                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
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
        #endregion

        #region Get Detail
        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), false, Convert.ToByte(cmbStatus.SelectedValue));
               // Set_Grid_Value_From_Item_DataSet(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), false);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
            }
            finally
            {
                //Sql_MyDataSet = null;

                //SQL_MyDataAdapter = null;
            }
        }
        #endregion

        #region grid ItemInformation

        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            for (int i = 0; i < grdItemInformation.Items.Count; i++)
            {
                if (((grdItemInformation.Items[i][pconst_grdItemInformation_Mapped].Controls[0]) as CheckBox).Checked == Convert.ToBoolean(BL_Common.Common.Enum_Auto_common_MappedUnmapped.Mapped))
                {
                    grdItemInformation.Items[i].BackColor = System.Drawing.Color.Aqua;
                }
            }
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column( grdItemInformation, ((ViewState["MM_MSupplierItemInformation_Detail"] as DataSet)).Tables[pconstDataSet_Table_SupplierItemInformation], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);
                    //if (Convert.ToBoolean(grdItemInformation.Items[i][pconst_grdItemInformation_Mapped].Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : grdItemInformation.Items[i][pconst_grdItemInformation_Mapped].Text) == Convert.ToBoolean(BL_Common.Common.Enum_Auto_common_MappedUnmapped.Unmapped))
                    if (((grdItemInformation.Items[i][pconst_grdItemInformation_Mapped].Controls[0]) as CheckBox).Checked == Convert.ToBoolean(BL_Common.Common.Enum_Auto_common_MappedUnmapped.Mapped))
                    {
                        grdItemInformation.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Const_BackColor_Of_MappedRow);
                    }
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdItemInformation, pconst_grdItemInformation_SerialNo, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);
        }

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)ViewState["MM_MSupplierItemInformation_Detail"];
            }
        }

        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);
                //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdItemInformation);

                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    int varModuleDetailID;
                    GridEditableItem item = (GridEditableItem)e.Item;
                    (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    ViewState["pconst_grdItemInformation_DetailSerialNo"] = grdItemInformation.Items.Count + 1;
                    varModuleDetailID = Convert.ToInt32((item[pconst_grdItemInformation_SupplierItemInformationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_SupplierItemInformationID].Controls[0] as RadNumericTextBox).Text);
                    if (varModuleDetailID == 0)
                    {
                        ViewState["grdSupplierItemInformation_ItemsCount"] = grdItemInformation.Items.Count + 1;
                    }
                    else
                    {
                        ViewState["grdSupplierItemInformation_ItemsCount"] = (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).Text;
                    }
                    (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).Text = (grdItemInformation.Items.Count + 1).ToString();
                    ImageButton imgbtnLanguage = (ImageButton)item[pconst_grdItemInformation_Language].FindControl("imgbtnLanguage");
                    if (Convert.ToInt32(varModuleDetailID) != 0)
                    {
                        ViewState["grdSupplierItemInformation_ItemsCount"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                    }
                    else
                    {
                        ViewState["grdSupplierItemInformation_ItemsCount"] = grdItemInformation.Items.Count;
                    }
                    imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierItemInformation) + ",'" + varModuleDetailID + "'," + 0 + ", " + ViewState["grdSupplierItemInformation_ItemsCount"].ToString() + ", false, " + 0 + ")");
                    if (e.Item is GridCommandItem)
                    {
                        Session["grdItemInformation_CommandItem"] = e;
                        hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                    }

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_StrictlyFollowedPermission].Controls[0] as CheckBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_Item].Controls[0] as TextBox), (item[pconst_grdItemInformation_StrictlyFollowedPermission].Controls[0] as CheckBox));
                    }
                    (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                    //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdItemInformation, pconst_grdItemInformation_SerialNo,pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);

                }
                if (e.Item is GridCommandItem)
                {
                    Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                    //hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                    //.hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + pconst_grdItemInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                    hdfItemCommandLabelName.Value = pconst_grdItemInformation_ItemCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                    //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
           
        }

        protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    Session["grdItemInformation_Row"] = e;
                    
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
           
        }

        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            try
            {
                hdfSearchComponent.Value = "";
                //$$$ If New row or exiting row information confirmed by user
                if ((e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                   )
                {
                    ViewState["Set_Edit_Delete_Column_Item"] = true;

                    Update_Single_Row_In_Dataset(e);
                    if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                    {
                        BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_SupplierItemInformation], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                    }
                    ViewState["Enable_Edit_Delete_Column"] = true;
                    if (e.CommandName != RadGrid.PerformInsertCommandName)
                    {
                        ViewState["pconst_grdItemInformation_DetailSerialNo"] = grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_SerialNo].Text;
                    }


                    if (e.CommandName == RadGrid.UpdateCommandName)
                    {
                        //if (grdItemInformationDetail.EditItems.Count > 0 || grdItemInformationDetail.MasterTableView.IsItemInserted == true)
                        //{
                        //    ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                        //    e.Canceled = true;
                        //    return;
                        //}
                        ViewState["SupplierItemInformationID"] = (grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_SupplierItemInformationID].Controls[0] as RadNumericTextBox).Text;
                        
                    }

                    if (e.CommandName == RadGrid.DeleteCommandName)
                    {
                        ViewState["SupplierItemInformationID"] = grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_SupplierItemInformationID].Text;
                        if (Convert.ToInt32(ViewState["SupplierItemInformationID"]) != 0)
                        {
                            ViewState["SupplierItemInformationID"] = 0.ToString();
                        }
                        else
                        {
                            ViewState["SupplierItemInformationID"] = grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_SerialNo].Text;
                        }

                        ViewState["Set_Edit_Delete_Column_Item"] = true;
                        //grdItemInformationDetail.Rebind();

                    }                    
                    if (e.CommandName == RadGrid.InitInsertCommandName)
                    {
                        //if (grdItemInformation.EditItems.Count > 0 || grdItemInformationDetail.EditItems.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true || grdItemInformationDetail.MasterTableView.IsItemInserted == true)
                        //{
                        //    ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                        //    e.Canceled = true;
                        //    return;
                        //}
                    }
                    if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                    {
                        BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["MM_MSupplierItemInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_SupplierItemInformation], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                    }
                }
                else if (e.CommandName == RadGrid.RebindGridCommandName)
                {
                    ViewState["MM_MSupplierItemInformation_Detail"] = null;
                    ViewState["MM_MSupplierItemInformation_Detail"] = (ViewState["MM_MSupplierItemInformation_Detail_Original"] as DataSet).Copy();
                    ViewState["Set_Edit_Delete_Column_Item"] = true;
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
                        else
                        {
                            ViewState["Set_Edit_Delete_Column"] = true;
                            grdItemInformation.Rebind();
                        }

                        ViewState["ItemID"] = (grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_ItemID]).Text;                        
                        //grdItemInformationDetail.Rebind();
                    }

                    if (e.CommandName == RadGrid.InitInsertCommandName)
                    {
                        if (grdItemInformation.EditItems.Count != 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
                        {
                            e.Canceled = true;
                        }
                        if (hdfSupplierID.Value == "")
                        {
                            ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                            e.Canceled = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                        }

                    }
                    if (
                    (e.CommandName == RadGrid.CancelCommandName)
                   )
                    {
                        //if (grdItemInformationDetail.EditItems.Count > 0 || grdItemInformationDetail.MasterTableView.IsItemInserted == true)
                        //{
                        //    ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                        //    e.Canceled = true;
                        //    return;
                        //}

                        DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                        SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_MSupplierItemInformation_Detail"];
                        ViewState["MM_MSupplierItemInformation_Detail"] = SQL_MyDataSet_Detail_Information;
                    }
                }
                if ((e.CommandName == RadGrid.CancelCommandName) || (e.CommandName == RadGrid.InitInsertCommandName))
                {
                    ViewState["pconst_grdItemInformation_DetailSerialNo"] = 0;
                }
                if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == "RowClick"))
                {
                    ViewState["Enable_Edit_Delete_Column"] = true;
                    ViewState["pconst_grdItemInformation_DetailSerialNo"] = grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_SerialNo].Text;
                }

                //if (e.CommandName == "RowClick")
                //{
                //    //if ((grdPreferenceHeadingInformation.EditItems.Count != 0) || (grdPreferenceHeadingInformation.MasterTableView.IsItemInserted == true))
                //    //{
                //    //    e.Canceled = true;
                //    //    return;
                //    //}
                //    if (grdItemInformation.Items.Count != 0)
                //    {
                //        ViewState["Set_Edit_Delete_Column"] = true;
                //        ViewState["ItemID"] = (grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_ItemID]).Text;                        
                //    }
                //    if (e.Item.IsInEditMode == false)
                //    {
                //        ViewState["ItemID"] = (grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_ItemID]).Text;                        
                //        //grdItemInformationDetail.Rebind();
                //    }
                //    if (
                //        (e.CommandName == RadGrid.CancelCommandName)
                //        || (e.CommandName == RadGrid.UpdateCommandName)
                //        || (e.CommandName == RadGrid.PerformInsertCommandName)
                //    )
                //    {
                //        ViewState["Enable_Edit_Delete_Column"] = false;
                //        //grdItemInformationDetail.Rebind();
                //    }
                //    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformationDetail);
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, GridCommandEventArgs e)
        {
            try
            {
                //if (varColumnUniqueName == pconst_grdItemInformation_SupplierID)
                //{
                //    ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr,grdItemInformation, e.Item.ItemIndex, pconst_grdItemInformation_ItemCode);
                //}
                if (varColumnUniqueName == pconst_grdItemInformation_ItemID)
                {
                    ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e.Item.ItemIndex, pconst_grdItemInformation_ItemCode, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_SupplierItemName)
                {
                    ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e.Item.ItemIndex, pconst_grdItemInformation_SupplierItemName, false);
                }
                //if (varColumnUniqueName == pconst_grdItemInformation_SupplierItemNumber)
                //{
                //    ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e.Item.ItemIndex, pconst_grdItemInformation_SupplierItemNumber, false);
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if ((e.Item is GridEditableItem && e.Item.IsInEditMode) || e.CommandName == "RowClick")
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_MSupplierItemInformation_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex];
                        //DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                    }


                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row( e, DataSet_Row, out varCompulsary_Column_UniqueName);
                    if (e.CommandName == "RowClick")
                    {
                        if (Convert.ToBoolean(DataSet_Row[pconst_grdItemInformation_ColIndex_Delete]) == true)
                        {
                            //grdItemInformationDetail.Rebind();
                            e.Canceled = true;
                        }
                    }
                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            ViewState["ItemID"] = Convert.ToInt32(DataSet_Row[pconst_grdItemInformation_ColIndex_ItemID]);
                            //grdItemInformationDetail.Rebind();                            

                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdItemInformation_Delete] = false;
                                DataSet_Row[pconst_grdItemInformation_SupplierItemInformationID] = 0;
                                DataSet_Row[pconst_grdItemInformation_SerialNo] = grdItemInformation.Items.Count + 1;
                                ViewState["pconst_grdItemInformation_DetailSerialNo"] = grdItemInformation.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                ViewState["MM_MSupplierItemInformation_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdItemInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                ViewState["MM_MSupplierItemInformation_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                    }
                }

                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_MSupplierItemInformation_Detail"];
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString()));
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdItemInformation_Delete]);
                    ViewState["MM_MSupplierItemInformation_Detail"] = SQL_MyDataSet_Detail_Information;
                    //Check_Group_Row_Delete(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex], (DataTable)SQL_MyDataSet_Detail_Information.Tables[0], pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_Delete);
                    //grdItemInformationDetail.Rebind();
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

        //#region grid ItemInformationDetail
        //protected void grdItemInformationDetail_PreRender(object source, EventArgs e)
        //{
        //    if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column_Item"]) == true)
        //    {
        //        DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        //        SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_MSupplierItemInformation_Item_Detail"];
        //        DataRow[] MyDataRow_FilteredRows;
        //        DataRow[] SQL_MyDataRowValidRange;

        //        MyDataRow_FilteredRows = SQL_MyDataSet_Detail_Information.Tables[0].Select("ItemID = " + Convert.ToInt32(ViewState["ItemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ItemID"].ToString()));

        //        if (MyDataRow_FilteredRows.Length > 0)
        //        {
        //            DataTable SQL_MyDataTableValidRange = SQL_MyDataSet_Detail_Information.Tables[0].Copy();
        //            SQL_MyDataTableValidRange.TableName = "Item_Detail";
        //            SQL_MyDataTableValidRange.Rows.Clear();
        //            SQL_MyDataRowValidRange = SQL_MyDataSet_Detail_Information.Tables[0].Select("ItemID = " + Convert.ToInt32(ViewState["ItemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ItemID"].ToString()));

        //            for (int i = 0; i < MyDataRow_FilteredRows.Length; i++)
        //            {
        //                SQL_MyDataRowValidRange[i] = SQL_MyDataTableValidRange.NewRow();
        //                for (int j = 0; j < MyDataRow_FilteredRows[i].ItemArray.Length; j++)
        //                {
        //                    SQL_MyDataRowValidRange[i][j] = MyDataRow_FilteredRows[i].ItemArray[j];
        //                }
        //                SQL_MyDataTableValidRange.Rows.Add(SQL_MyDataRowValidRange[i]);
        //            }

        //            for (int i = 0; i < grdItemInformationDetail.Items.Count; i++)
        //            {
        //                BL_Common.Grid_Common_Function.Set_Edit_Delete_Column( grdItemInformationDetail, SQL_MyDataTableValidRange, pconst_grdItemInformationDetail_Edit, pconst_grdItemInformationDetail_Delete, i);
        //            }
        //        }
        //    }
        //    ViewState["Set_Edit_Delete_Column_Item"] = false;
        //}
     

        //protected void grdItemInformationDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        //{
        //    if (e.RebindReason == GridRebindReason.ExplicitRebind)
        //    {
        //        DataRow[] dr;
        //        dr = (ViewState["MM_MSupplierItemInformation_Item_Detail"] as DataSet).Tables[pconstDataSet_Table_SupplierItemInformation].Select("ItemID =" + Convert.ToInt32(ViewState["ItemID"] == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ItemID"].ToString().Trim()));   //+ " and SupplierID =" + Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value.ToString().Trim()));
        //        //grdItemInformationDetail.DataSource = dr;
        //        if (dr.Length == 0)
        //        {
        //            (ViewState["MM_MSupplierItemInformation_Item_Detail_Original"] as DataSet).Tables[0].Rows.Clear();
        //            grdItemInformationDetail.DataSource = (ViewState["MM_MSupplierItemInformation_Item_Detail_Original"] as DataSet); //.Tables[pconstDataSet_Table_SupplierItemInformation];//.Select("ItemID =" + Convert.ToInt32(ViewState["ItemID"] == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ItemID"].ToString().Trim()) + " and SupplierID =" + Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value.ToString().Trim()));
        //        }
        //        else
        //        {
        //            grdItemInformationDetail.DataSource = dr;
        //        }
        //    }
        //}

        //protected void grdItemInformationDetail_ItemDataBound(object sender, GridItemEventArgs e)
        //{
        //    try
        //    {
        //        BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformationDetail, e);
        //        BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformationDetail, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);
        //        //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdItemInformationDetail);

        //        if (e.Item is GridCommandItem)
        //        {
        //            if (grdItemInformation.Items.Count > 0)
        //            {
        //                //if (Convert.ToInt32(ViewState["ItemID"]) != 0)
        //                //{
        //                //    ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text = hdfModuleDetailID.Value;
        //                //    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_CommandItem"];
        //                //    //string test = ((e1.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text;
        //                //    //((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text = ((e1.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text;
        //                //}
        //                //else
        //                //{
        //                //    ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text = "";
        //                //}
        //            }
        //        }

        //        if (e.Item is GridEditableItem && e.Item.IsInEditMode)
        //        {
        //            GridEditableItem item = (GridEditableItem)e.Item;
        //            if ((grdItemInformationDetail.MasterTableView.IsItemInserted == true))
        //            {
        //                (item[pconst_grdItemInformationDetail_CompanyCode].Controls[0] as TextBox).ReadOnly = false;
        //                (item[pconst_grdItemInformationDetail_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
        //            }


        //            //if (objLogin_Information.MultiLanguageSupported == true)
        //            //{
        //            //    //(item[pconst_grdItemInformationDetail_CompanyCode].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Administrator) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany) + ",'" + HttpUtility.UrlEncode(pconst_grdItemInformationDetail_CompanyCode.ToString()) + "')");
        //            //    //(item[pconst_grdItemInformationDetail_OrganizationUnitCode].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Administrator) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit) + ",'" + HttpUtility.UrlEncode(pconst_grdItemInformationDetail_OrganizationUnitCode.ToString()) + "')");
        //            //    //(item[pconst_grdItemInformationDetail_PricelistCode].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList) + ",'" + pconst_grdItemInformationDetail_PricelistCode.ToString() + "')");

        //            //}
        //            //else
        //            //{
        //            //    //(item[pconst_grdItemInformationDetail_Company].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Administrator) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany) + ",'" + HttpUtility.UrlEncode(pconst_grdItemInformationDetail_CompanyCode.ToString()) + "')");
        //            //    //(item[pconst_grdItemInformationDetail_OrganizationUnit].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Administrator) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit) + ",'" + HttpUtility.UrlEncode(pconst_grdItemInformationDetail_OrganizationUnitCode.ToString()) + "')");
        //            //    //(item[pconst_grdItemInformationDetail_Pricelist].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList) + ",'" + pconst_grdItemInformationDetail_PricelistCode.ToString() + "')");
        //            //}

        //            //if ((item[pconst_grdItemInformationDetail_CompanyCode].Controls[0] as TextBox).Text == "")
        //            //{
        //            //    (item[pconst_grdItemInformationDetail_CompanyCode].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyCode;
        //            //    (item[pconst_grdItemInformationDetail_Company].Controls[0] as TextBox).Text = objLogin_Information.LoginCompany;
        //            //    (item[pconst_grdItemInformationDetail_CompanyID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginCompanyID.ToString();
        //            //    (item[pconst_grdItemInformationDetail_OrganizationUnitCode].Controls[0] as TextBox).Text = objLogin_Information.LoginOrganizationUnitCode;
        //            //    (item[pconst_grdItemInformationDetail_OrganizationUnit].Controls[0] as TextBox).Text = objLogin_Information.LoginOrganizationUnit;
        //            //    (item[pconst_grdItemInformationDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginOrganizationUnitID.ToString();
        //            //}
        //        }
        //        if (e.Item is GridCommandItem)
        //        {
        //            Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
        //            hdfFixedColumnText1.Value = pconst_grdItemInformationDetail_CompanyCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert(ex.Message);
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert("");
        //    }
        //}

        //protected void grdItemInformationDetail_ItemCreated(object sender, GridItemEventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    try
        //    {
        //        if (e.Item is GridEditableItem && e.Item.IsInEditMode)
        //        {
        //            Session["grdItemInformationDetail_Row"] = e;

        //            //multilanguage
        //            if (objLogin_Information.MultiLanguageSupported == true)
        //            {
        //                ((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_CompanyCode].Controls[0] as TextBox).AutoPostBack = true;
        //                ((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_CompanyCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompanyCode_TextChanged);
        //                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_CompanyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformationDetail_CompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformationDetail.ID);

        //                ((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_PricelistCode].Controls[0] as TextBox).AutoPostBack = true;
        //                ((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_PricelistCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPricelistCode_TextChanged);
        //                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_PricelistCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformationDetail_PricelistCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformationDetail.ID);

        //                ((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_OrganizationUnitCode].Controls[0] as TextBox).AutoPostBack = true;
        //                ((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_OrganizationUnitCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnitCode_TextChanged);
        //                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_OrganizationUnitCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformationDetail_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformationDetail.ID);
        //            }
        //            else
        //            {
        //                ((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_Company].Controls[0] as TextBox).AutoPostBack = true;
        //                ((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_Company].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompanyCode_TextChanged);
        //                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_Company].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformationDetail_CompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformationDetail.ID);

        //                ((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_Pricelist].Controls[0] as TextBox).AutoPostBack = true;
        //                ((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_Pricelist].Controls[0] as TextBox).TextChanged += new EventHandler(txtPricelistCode_TextChanged);
        //                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_Pricelist].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformationDetail_PricelistCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformationDetail.ID);

        //                ((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_OrganizationUnit].Controls[0] as TextBox).AutoPostBack = true;
        //                ((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_OrganizationUnit].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnitCode_TextChanged);
        //                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_OrganizationUnit].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformationDetail_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformationDetail.ID);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert(ex.Message);
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert("");
        //    }
        //}

        //protected void grdItemInformationDetail_ItemCommand(object source, GridCommandEventArgs e)
        //{
        //    try
        //    {
        //        //$$$ If New row or exiting row information confirmed by user
        //        if (
        //            (e.CommandName == RadGrid.PerformInsertCommandName)
        //            || (e.CommandName == RadGrid.UpdateCommandName)
        //            || (e.CommandName == RadGrid.DeleteCommandName)
        //           )
        //        {
        //            Update_Single_Row_In_Item_Dataset(e);
        //        }
        //        else if (e.CommandName == RadGrid.RebindGridCommandName)
        //        {
        //            ViewState["MM_MSupplierItemInformation_Item_Detail"] = null;
        //            ViewState["MM_MSupplierItemInformation_Item_Detail"] = (ViewState["MM_MSupplierItemInformation_Item_Detail_Original"] as DataSet).Copy();
        //        }

        //        if (
        //                (e.CommandName == RadGrid.EditCommandName)
        //                || (e.CommandName == RadGrid.CancelCommandName)
        //                || (e.CommandName == RadGrid.UpdateCommandName)
        //                || (e.CommandName == RadGrid.InitInsertCommandName)
        //                || (e.CommandName == RadGrid.PerformInsertCommandName)
        //                || (e.CommandName == RadGrid.DeleteCommandName)
        //            )
        //        {
        //            ViewState["Set_Edit_Delete_Column_Item"] = true;

        //            if (e.CommandName == RadGrid.EditCommandName)
        //            {
        //                if (e.Item.OwnerTableView.IsItemInserted == true)
        //                {
        //                    e.Canceled = true;
        //                }
        //            }

        //            if (e.CommandName == RadGrid.InitInsertCommandName)
        //            {
        //                //((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_CompanyCode].Controls[0] as TextBox).ReadOnly = false;
        //                //((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
        //                //e.Item.OwnerTableView.Columns[pconst_grdItemInformationDetail_ColIndex_CompanyCode].UniqueName = pconst_grdItemInformationDetail_CompanyCode1;
        //                //e.Item.OwnerTableView.Columns[pconst_grdItemInformationDetail_ColIndex_OrganizationUnitCode].UniqueName = pconst_grdItemInformationDetail_OrganizationUnitCode1;

        //                if (Convert.ToInt32(ViewState["ItemID"]) == 0)
        //                {
        //                    ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
        //                    e.Canceled = true;
        //                    return;
        //                }

        //                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformationDetail, true) == false)
        //                {
        //                    e.Canceled = true;
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert(ex.Message);
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert("");
        //    }
        //}

        //private void Display_Message_For_Item_Compulsary_Column(string varColumnUniqueName)
        //{
        //    try
        //    {
        //        if (varColumnUniqueName == pconst_grdItemInformationDetail_CompanyID)
        //        {
        //            ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
        //        }
        //        if (varColumnUniqueName == pconst_grdItemInformationDetail_OrganizationUnitID)
        //        {
        //            ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
        //        }
        //        if (varColumnUniqueName == pconst_grdItemInformationDetail_LeadDays)
        //        {
        //            ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
        //        throw ex;
        //    }
        //}

        //private void Update_Single_Row_In_Item_Dataset(GridCommandEventArgs e)
        //{
        //    DataSet SQL_MyDataSet_Item_Detail_Information = new DataSet();
        //    try
        //    {
        //        if (e.Item is GridEditableItem && e.Item.IsInEditMode)
        //        {

        //            SQL_MyDataSet_Item_Detail_Information = (DataSet)ViewState["MM_MSupplierItemInformation_Item_Detail"];
        //            DataRow DataSet_Row = null;
        //            string varCompulsary_Column_UniqueName;
        //            DataRow[] SQL_Filtered_Rows;
        //            SQL_Filtered_Rows = SQL_MyDataSet_Item_Detail_Information.Tables[0].Select("ItemID = " + Convert.ToInt32(ViewState["ItemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ItemID"].ToString()));

        //            if (e.Item.OwnerTableView.IsItemInserted)
        //            {
        //                DataSet_Row = SQL_MyDataSet_Item_Detail_Information.Tables[0].NewRow();
        //            }
        //            else
        //            {
        //                DataSet_Row = SQL_Filtered_Rows[e.Item.ItemIndex];
        //                DataSet_Row[pconst_grdItemInformationDetail_ColIndex_Edit] = true;
        //            }

        //            if (Convert.ToInt32((((e.Item as GridEditableItem)[pconst_grdItemInformationDetail_LeadDays].Controls[0]) as RadNumericTextBox).Text) < 0)
        //            {
        //                e.Canceled = true;
        //                ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
        //            }
        //            else
        //            {
        //                BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row( e, DataSet_Row, out varCompulsary_Column_UniqueName);

        //                if (varCompulsary_Column_UniqueName != "")
        //                {
        //                    Display_Message_For_Item_Compulsary_Column(varCompulsary_Column_UniqueName);
        //                    e.Canceled = true;
        //                }
        //                else
        //                {
        //                    if (e.Canceled == false) ///New added @@@@@@@@
        //                    {///New added @@@@@@@@

        //                        //if(

        //                        if (e.Item.OwnerTableView.IsItemInserted)
        //                        {
        //                            DataSet_Row[pconst_grdItemInformationDetail_Edit] = false;
        //                            DataSet_Row[pconst_grdItemInformationDetail_Delete] = false;
        //                            DataSet_Row[pconst_grdItemInformationDetail_SupplierID] = 0;
        //                            DataSet_Row[pconst_grdItemInformationDetail_ItemID] = Convert.ToInt32(ViewState["ItemID"] == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ItemID"]);
        //                            SQL_MyDataSet_Item_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

        //                            ViewState["MM_MSupplierItemInformation_Item_Detail"] = SQL_MyDataSet_Item_Detail_Information;
        //                            grdItemInformationDetail.VirtualItemCount = SQL_MyDataSet_Item_Detail_Information.Tables[0].Rows.Count;
        //                        }
        //                        else
        //                        {
        //                            DataSet_Row[pconst_grdItemInformationDetail_Edit] = true;
        //                            ViewState["MM_MSupplierItemInformation_Item_Detail"] = SQL_MyDataSet_Item_Detail_Information;
        //                        }
        //                    }
        //                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformationDetail.Items.Count + " );", true);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            SQL_MyDataSet_Item_Detail_Information = (DataSet)ViewState["MM_MSupplierItemInformation_Item_Detail"];
        //            DataRow[] SQL_Filtered_Rows;
        //            SQL_Filtered_Rows = SQL_MyDataSet_Item_Detail_Information.Tables[0].Select("ItemID = " + Convert.ToInt32(ViewState["ItemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ItemID"].ToString()));

        //            DataRow SQL_New_Updated_Row;

        //            SQL_New_Updated_Row = SQL_Filtered_Rows[e.Item.ItemIndex];
        //            SQL_New_Updated_Row[pconst_grdItemInformationDetail_ColIndex_Delete] = !Convert.ToBoolean((SQL_New_Updated_Row[pconst_grdItemInformationDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_New_Updated_Row[pconst_grdItemInformationDetail_Delete].ToString()));
        //            //SQL_MyDataSet_Item_Detail_Information.Tables[0].Rows[(grdItemInformationDetail.CurrentPageIndex * grdItemInformationDetail.PageSize) + e.Item.ItemIndex][pconst_grdItemInformationDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Item_Detail_Information.Tables[0].Rows[(grdItemInformationDetail.CurrentPageIndex * grdItemInformationDetail.PageSize) + e.Item.ItemIndex][pconst_grdItemInformationDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Item_Detail_Information.Tables[0].Rows[(grdItemInformationDetail.CurrentPageIndex * grdItemInformationDetail.PageSize) + e.Item.ItemIndex][pconst_grdItemInformationDetail_Delete].ToString()));
        //            ViewState["MM_MSupplierItemInformation_Item_Detail"] = SQL_MyDataSet_Item_Detail_Information;

        //        }
        //    }
        //    catch
        //    {
        //        e.Canceled = true;
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
        //    }
        //    finally
        //    {
        //        SQL_MyDataSet_Item_Detail_Information = null;
        //    }
        //}

        //#endregion

        #region grid TextChange
        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow,
            //    BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, (sender as TextBox).Text.ToString(), 0, 0);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seven, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow);
                //BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, (sender as TextBox).Text.ToString(), false, true, BL_Common.Common.Enum_SituationID.Seven);
            
            (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
            if (((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_SupplierItemNumber].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
            }
            hdfSearchComponent.Value = "";
        }

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformationDetail_CompanyCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdItemInformationDetail_CompanyID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformationDetail_CompanyCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformationDetail_Company].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
            if (((varGridEditableItem[pconst_grdItemInformationDetail_CompanyID].Controls[0] as RadNumericTextBox).Text) == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformationDetail_CompanyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformationDetail_Company].Controls[0] as TextBox));
                }
                
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformationDetail_OrganizationUnitCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformationDetail_OrganizationUnit].Controls[0] as TextBox));
                }
                
            }
            hdfSearchComponent.Value = "";
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformationDetail_OrganizationUnitCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdItemInformationDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformationDetail_OrganizationUnitCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformationDetail_OrganizationUnit].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
            if (((varGridEditableItem[pconst_grdItemInformationDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text) == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformationDetail_OrganizationUnitCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformationDetail_OrganizationUnit].Controls[0] as TextBox));
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformationDetail_LeadDays].Controls[0] as TextBox));
            }
            hdfSearchComponent.Value = "";
        }

        protected void txtPricelistCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformationDetail_PricelistCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdItemInformationDetail_PricelistID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformationDetail_PricelistCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformationDetail_Pricelist].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
            if (((varGridEditableItem[pconst_grdItemInformationDetail_PricelistID].Controls[0] as RadNumericTextBox).Text) == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformationDetail_PricelistCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformationDetail_Pricelist].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformationDetail_PricelistCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformationDetail_Pricelist].Controls[0] as TextBox));
                }
            }
            hdfSearchComponent.Value = "";
        }

        protected void txtSupplierGrid_TextChanged(object sender, EventArgs e)
        {
            //GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            //DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false,  (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_SupplierCode.ToString()), out My_DataRow);
            //(varGridEditableItem[pconst_grdItemInformation_SupplierID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            //(varGridEditableItem[pconst_grdItemInformation_SupplierCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            //(varGridEditableItem[pconst_grdItemInformation_Supplier].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            //ViewState["SearchComponentButtonClicked"] = false;
            //if (((varGridEditableItem[pconst_grdItemInformation_SupplierID].Controls[0] as RadNumericTextBox).Text) == "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_SupplierCode].Controls[0] as TextBox));
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
            //}

        }
        #endregion

        #region Text Changed

        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow);
                    //objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtSupplierCode.Text.Trim(), false, true, 0, 0, BL_Common.Common.Enum_SituationID.None);
            hdfSupplierID.Value = My_DataRow["ID"].ToString();
            txtSupplierCode.Text = My_DataRow["Code"].ToString();
            txtSupplier.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            ViewState["ItemID"] = "";

            Clear_Rows_of_Grid_Session();
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                Set_Grid_Value_From_DataSet(0, true, Convert.ToByte(BL_Common.Common.Enum_Auto_common_MappedUnmapped.Mapped));
                //BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformationDetail);
              //  Set_Grid_Value_From_Item_DataSet(0, false);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierItemInformation)] = null;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), false, Convert.ToByte(BL_Common.Common.Enum_Auto_common_MappedUnmapped.Mapped));
                //BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformationDetail);
                //Set_Grid_Value_From_Item_DataSet(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), false);
            }
        }

        protected void txtItemCategory_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCategoryCode.ID, out My_DataRow);
                // txtItemCategoryCode.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);

            hdfItemCategoryID.Value = My_DataRow["ID"].ToString();
            ViewState["ItemID"] = My_DataRow["ID"].ToString();
            txtItemCategoryCode.Text = My_DataRow["Code"].ToString();
            txtItemCategory.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
            }

        }

        protected void txtItemGroupCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemGroupCode.ID, out My_DataRow);
                //txtItemGroupCode.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);
            hdfItemGroupID.Value = My_DataRow["ID"].ToString();
            txtItemGroupCode.Text = My_DataRow["Code"].ToString();
            txtItemGroup.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            }

        }

        protected void txtItemTypeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemTypeCode.ID, out My_DataRow);
                //0, txtItemTypeCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.Two);
            hdfItemTypeID.Value = My_DataRow["ID"].ToString();
            txtItemTypeCode.Text = My_DataRow["Code"].ToString();
            txtItemType.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            }

        }

        #endregion

        #region imgbutton_onclick
        protected void imgbtnSupplier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }
        protected void imgbtnItemCategory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCategory_TextChanged(sender, e);
        }
        protected void imgbtnItemGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemGroupCode_TextChanged(sender, e);
        }
        protected void imgbtnItemType_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemTypeCode_TextChanged(sender, e);
        }

        #endregion

        #region btnrdwincolse & SearchComponent
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            ArrayList varControlArrayList = new ArrayList();
            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
            {
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                if (varSearchComponent.Length > 1)
                {
                    switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                    {
                        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                            {
                                BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                                hdfSoftwareSubComponentID.Value = "";
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                            {

                            }
                            break;

                        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                            {
                                BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierItemInformation);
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
                                        #region cases

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                            {
                                                varControlArrayList.Add(hdfSupplierID);
                                                varControlArrayList.Add(txtSupplierCode);
                                                varControlArrayList.Add(txtSupplier);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Clear_Rows_of_Grid_Session();
                                                if (hdfSupplierID.Value != "")
                                                {
                                                    grdItemInformation.Rebind();
                                                    Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierItemInformation)] = null;
                                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), false, Convert.ToByte(BL_Common.Common.Enum_Auto_common_MappedUnmapped.Mapped));
                                                    //Set_Grid_Value_From_Item_DataSet(Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), false);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                                }
                                                else
                                                {
                                                    grdItemInformation.Rebind();
                                                    Set_Grid_Value_From_DataSet(0, true, Convert.ToByte(BL_Common.Common.Enum_Auto_common_MappedUnmapped.Mapped));
                                                   // Set_Grid_Value_From_Item_DataSet(0, false);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory:
                                            {
                                                varControlArrayList.Add(hdfItemCategoryID);
                                                varControlArrayList.Add(txtItemCategoryCode);
                                                varControlArrayList.Add(txtItemCategory);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfItemCategoryID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                                }
                                            } break;


                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup:
                                            {
                                                varControlArrayList.Add(hdfItemGroupID);
                                                varControlArrayList.Add(txtItemGroupCode);
                                                varControlArrayList.Add(txtItemGroup);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfItemGroupID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
                                                }
                                            } break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType:
                                            {
                                                varControlArrayList.Add(hdfItemTypeID);
                                                varControlArrayList.Add(txtItemTypeCode);
                                                varControlArrayList.Add(txtItemType);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfItemTypeID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                                }
                                            } break;


                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                            {
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                        if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ItemCode)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox);
                                                            
                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                            hdfSearchComponent.Value = "";
                                                            ViewState["ItemID"] = ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text;
                                                            if ((((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) == "")
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_SupplierItemNumber].Controls[0] as TextBox));
                                                                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox).Text);
                                                            }
                                                        }
                                                    }
                                                }
                                            } break;


                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                            {
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    if (varSearchComponent_Grid[2] == grdItemInformationDetail.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformationDetail_Row"];
                                                        if (varSearchComponent[2].ToString() == pconst_grdItemInformationDetail_CompanyCode)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_CompanyID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_CompanyCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_Company].Controls[0] as TextBox);
                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                            if ((((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_CompanyID].Controls[0] as RadNumericTextBox).Text) == "")
                                                            {
                                                                if (objLogin_Information.MultiLanguageSupported == true)
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_CompanyCode].Controls[0] as TextBox));
                                                                }
                                                                else
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_Company].Controls[0] as TextBox));
                                                                }

                                                            }
                                                            else
                                                            {
                                                                if (objLogin_Information.MultiLanguageSupported == true)
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_OrganizationUnitCode].Controls[0] as TextBox));
                                                                }
                                                                else
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_OrganizationUnit].Controls[0] as TextBox));
                                                                }

                                                            }
                                                            hdfSearchComponent.Value = "";
                                                        }
                                                        Session["grdItemInformationDetail_Row"] = null;
                                                    }
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                            {
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    if (varSearchComponent_Grid[2] == grdItemInformationDetail.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformationDetail_Row"];
                                                        if (varSearchComponent[2].ToString() == pconst_grdItemInformationDetail_OrganizationUnitCode)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_OrganizationUnitCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_OrganizationUnit].Controls[0] as TextBox);
                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                            if ((((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text) == "")
                                                            {
                                                                if (objLogin_Information.MultiLanguageSupported == true)
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_OrganizationUnitCode].Controls[0] as TextBox));
                                                                }
                                                                else
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_OrganizationUnit].Controls[0] as TextBox));
                                                                }  
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_LeadDays].Controls[0] as TextBox));
                                                            }
                                                            hdfSearchComponent.Value = "";
                                                        }
                                                        Session["grdItemInformationDetail_Row"] = null;
                                                    }
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList:
                                            {
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    if (varSearchComponent_Grid[2] == grdItemInformationDetail.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformationDetail_Row"];
                                                        if (varSearchComponent[2].ToString() == pconst_grdItemInformationDetail_PricelistCode)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_PricelistID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_PricelistCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_Pricelist].Controls[0] as TextBox);
                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                            if ((((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_PricelistID].Controls[0] as RadNumericTextBox).Text) == "")
                                                            {
                                                                if (objLogin_Information.MultiLanguageSupported == true)
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_PricelistCode].Controls[0] as TextBox));
                                                                }
                                                                else
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_Pricelist].Controls[0] as TextBox));
                                                                }
                                                            }
                                                            else
                                                            {
                                                                if (objLogin_Information.MultiLanguageSupported == true)
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_PricelistCode].Controls[0] as TextBox));
                                                                }
                                                                else
                                                                {
                                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_Pricelist].Controls[0] as TextBox));
                                                                }
                                                            }
                                                            hdfSearchComponent.Value = "";
                                                        }
                                                        Session["grdItemInformationDetail_Row"] = null;
                                                    }
                                                }
                                            }
                                            break;
                                        #endregion
                                    }
                                }
                              //  Session[BL_Common.Common.Const_Search_Component_Result_Session] = null;
                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                hdfSoftwareSubComponentID.Value = "";
                            }
                            break;
                    }
                }
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                //if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier))
                //{
                //    ViewState["SearchComponentButtonClicked"] = true;
                //    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                //    if (objLogin_Information.MultiLanguageSupported == true)
                //    {
                //        txtSupplierGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_SupplierCode].Controls[0] as TextBox), e);
                //    }
                //    else
                //    {
                //        txtSupplierGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Supplier].Controls[0] as TextBox), e);
                //    }
                //}
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), e);
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformationDetail_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCompanyCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_CompanyCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCompanyCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_Company].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformationDetail_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtOrganizationUnitCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_OrganizationUnitCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtOrganizationUnitCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_OrganizationUnit].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformationDetail_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtPricelistCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_PricelistCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtPricelistCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformationDetail_Pricelist].Controls[0] as TextBox), e);
                    }
                }
            }
        }
        #endregion

        protected bool Check_Group_Row(DataTable Grid_DataTable, int varExcludeID_ColumnIndex, int varDelete_Column_ColumnIndex, bool varIgnoreDeleteCol, params int[] arrArg_ColIndex)
        {
            DataTable Grid_DataTable_Copy = new DataTable();
            Grid_DataTable_Copy = Grid_DataTable.Copy();
            int varTotalColumnCount = Grid_DataTable.Columns.Count;

            int varMatchedColumnCount;
            int varArrayCounter;

            for (int varLoop1 = 0; varLoop1 < Grid_DataTable.Rows.Count; varLoop1++)
            {
                varMatchedColumnCount = 0;
                if (Convert.ToBoolean(Grid_DataTable_Copy.Rows[varLoop1][arrArg_ColIndex[0]].ToString()) != true)
                {

                    for (int varLoop2 = varLoop1 + 1; varLoop2 < Grid_DataTable.Rows.Count; varLoop2++)
                    {
                        varArrayCounter = 0;
                        for (int varColumnLoop = 0; varColumnLoop < varTotalColumnCount; varColumnLoop++)
                        {
                            if ((varColumnLoop != varExcludeID_ColumnIndex) && (varArrayCounter + 1 <= arrArg_ColIndex.Length))
                            {
                                if (varColumnLoop == varDelete_Column_ColumnIndex)
                                {
                                    if (Convert.ToBoolean(Grid_DataTable_Copy.Rows[varLoop2][varColumnLoop].ToString()) == true || Convert.ToBoolean(Grid_DataTable_Copy.Rows[varLoop1][varColumnLoop].ToString()) == true)
                                    {
                                        break;
                                    }
                                }


                                if (varColumnLoop == arrArg_ColIndex[varArrayCounter])
                                {
                                    varArrayCounter++;

                                    if (Grid_DataTable_Copy.Rows[varLoop1][varColumnLoop].ToString() == Grid_DataTable_Copy.Rows[varLoop2][varColumnLoop].ToString() && Convert.ToBoolean(Grid_DataTable_Copy.Rows[varLoop2][arrArg_ColIndex[0]].ToString()) == false && Grid_DataTable_Copy.Rows[varLoop2][arrArg_ColIndex[1]].ToString() == Grid_DataTable_Copy.Rows[varLoop1][arrArg_ColIndex[1]].ToString())
                                    {
                                        varMatchedColumnCount++;
                                    }


                                    if (varMatchedColumnCount == arrArg_ColIndex.Length - 1)
                                    {
                                        ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                                        return false;
                                    }

                                }

                            }
                        }
                    }
                }
                else if (Convert.ToBoolean(Grid_DataTable_Copy.Rows[varLoop1][varDelete_Column_ColumnIndex].ToString()) == false)
                {
                    for (int varLoop2 = 0; varLoop2 < Grid_DataTable.Rows.Count; varLoop2++)
                    {

                        varArrayCounter = 0;
                        for (int varColumnLoop = 0; varColumnLoop < varTotalColumnCount; varColumnLoop++)
                        {
                            if ((varColumnLoop != varExcludeID_ColumnIndex) && (varArrayCounter + 1 <= arrArg_ColIndex.Length))
                            {
                                if (varColumnLoop == varDelete_Column_ColumnIndex)
                                {
                                    if (Convert.ToBoolean(Grid_DataTable_Copy.Rows[varLoop2][varColumnLoop].ToString()) == true || Convert.ToBoolean(Grid_DataTable_Copy.Rows[varLoop1][varColumnLoop].ToString()) == true)
                                    {
                                        break;
                                    }
                                }

                                else if (varColumnLoop > varDelete_Column_ColumnIndex)
                                {
                                    if (Grid_DataTable_Copy.Rows[varLoop2][arrArg_ColIndex[1]].ToString() == Grid_DataTable_Copy.Rows[varLoop1][arrArg_ColIndex[1]].ToString() && Convert.ToBoolean(Grid_DataTable_Copy.Rows[varLoop2][arrArg_ColIndex[0]].ToString()) == false)
                                    {
                                        ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                                        return false;
                                    }

                                    varArrayCounter++;

                                    if (varLoop1 != varLoop2)
                                    {
                                        if (Convert.ToBoolean(Grid_DataTable_Copy.Rows[varLoop2][arrArg_ColIndex[0]].ToString()) == true && Grid_DataTable_Copy.Rows[varLoop2][arrArg_ColIndex[1]].ToString() == Grid_DataTable_Copy.Rows[varLoop1][arrArg_ColIndex[1]].ToString())
                                        {
                                            varMatchedColumnCount++;
                                        }
                                    }
                                }

                            }

                        }
                        if (varMatchedColumnCount == 0 && varLoop2 == Grid_DataTable.Rows.Count - 1)
                        {
                            ajxmngr.Alert((ViewState["MM_MSupplierItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                            return false;
                        }
                    }

                }

            }
            return true;
        }

        protected void Check_Group_Row_Delete(DataRow Grid_DataRow, DataTable Grid_DataTable, int varItemID_ColumnIndex, int varDelete_Column_ColumnIndex)
        {
            DataTable Grid_DataTable_Copy = new DataTable();
            Grid_DataTable_Copy = Grid_DataTable.Copy();

            int ItemCount = 0;
            int DeleteItemCount = 0;
            for (int varLoop2 = 0; varLoop2 < Grid_DataTable.Rows.Count; varLoop2++)
            {

                if (Grid_DataTable_Copy.Rows[varLoop2][varItemID_ColumnIndex].ToString() == Grid_DataRow[varItemID_ColumnIndex].ToString())
                {
                    ItemCount = ItemCount + 1;
                    if (Convert.ToBoolean(Grid_DataTable_Copy.Rows[varLoop2][varDelete_Column_ColumnIndex].ToString()) == true)
                    {
                        DeleteItemCount++;
                    }
                }
            }
            DataTable SQL_MyDataTable;
            SQL_MyDataTable = (ViewState["MM_MSupplierItemInformation_Item_Detail"] as DataSet).Tables[0];

            if (ItemCount == DeleteItemCount)
            {
                for (int i = 0; i < SQL_MyDataTable.Rows.Count; i++)
                {
                    if (Grid_DataRow[pconst_grdItemInformation_ColIndex_ItemID].ToString() == SQL_MyDataTable.Rows[i][pconst_grdItemInformationDetail_ColIndex_ItemID].ToString())
                    {
                        (ViewState["MM_MSupplierItemInformation_Item_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformationDetail_ColIndex_Delete] = true;
                    }
                }

            }
            else
            {
                for (int i = 0; i < SQL_MyDataTable.Rows.Count; i++)
                {
                    if (Grid_DataRow[pconst_grdItemInformation_ColIndex_ItemID].ToString() == SQL_MyDataTable.Rows[i][pconst_grdItemInformationDetail_ColIndex_ItemID].ToString())
                    {
                        (ViewState["MM_MSupplierItemInformation_Item_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformationDetail_ColIndex_Delete] = false;
                    }
                }

            }

        }
        
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        protected void grdItemInformation_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdItemInformation.Rebind();
            ViewState["Set_Edit_Delete_Column"] = true;
        }
    }
}
