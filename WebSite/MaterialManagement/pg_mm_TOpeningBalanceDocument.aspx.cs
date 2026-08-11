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
    public partial class pg_mm_TOpeningBalanceDocument : System.Web.UI.Page
    {
        //*** Replace MM_TOpeningBalanceDocument  With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration
        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdOpeningBalanceDocumentInformation_Edit = "Edit";
        const string pconst_grdOpeningBalanceDocumentInformation_Delete = "Delete";
        const string pconst_grdOpeningBalanceDocumentInformation_OpeningBalanceDocumentID = "OpeningBalanceDocumentID";
        const string pconst_grdOpeningBalanceDocumentInformation_ReferenceID = "ReferenceID";
        const string pconst_grdOpeningBalanceDocumentInformation_ModuleSoftwareSubComponentID = "ModuleSoftwareSubComponentID";
        const string pconst_grdOpeningBalanceDocumentInformation_ModuleID = "ModuleID";
        const string pconst_grdOpeningBalanceDocumentInformation_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID#";
        const string pconst_grdOpeningBalanceDocumentInformation_RefDocSoftwareSubComponent = "RefDocSoftwareSubComponent";
        const string pconst_grdOpeningBalanceDocumentInformation_RefDocNumber = "RefDocNumber#";
        const string pconst_grdOpeningBalanceDocumentInformation_RefDocDate = "ReferenceDocDate#";
        const string pconst_grdOpeningBalanceDocumentInformation_RefDocDueDate = "RefDocDueDate";
        const string pconst_grdOpeningBalanceDocumentInformation_RefDocEntryNumber = "RefDocEntryNumber";
        const string pconst_grdOpeningBalanceDocumentInformation_RefDocEntryNumber1 = "RefDocEntryNumber1";
        const string pconst_grdOpeningBalanceDocumentInformation_CurrencyID = "CurrencyID#";
        const string pconst_grdOpeningBalanceDocumentInformation_Currency = "Currency";
        const string pconst_grdOpeningBalanceDocumentInformation_ExchangeRate = "ExchangeRate#";
        const string pconst_grdOpeningBalanceDocumentInformation_RefDocAmount = "RefDocAmount#";
        const string pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount = "RefDocBalanceAmount";
        const string pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount1 = "RefDocBalanceAmount";
        const string pconst_grdOpeningBalanceDocumentInformation_CreditDebitID = "CreditDebitID";
        const string pconst_grdOpeningBalanceDocumentInformation_CreditDebitID1 = "CreditDebitID";
        const string pconst_grdOpeningBalanceDocumentInformation_CreditDebit = "CreditDebit";
        const string pconst_grdOpeningBalanceDocumentInformation_CompanyID = "CompanyID#";
        const string pconst_grdOpeningBalanceDocumentInformation_CompanyCode = "CompanyCode@";
        const string pconst_grdOpeningBalanceDocumentInformation_Company = "Company$";
        const string pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationID = "PurchasingOrganizationID";
        const string pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationCode = "PurchasingOrganizationCode@";
        const string pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganization = "PurchasingOrganization$$";
        const string pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitCode = "OrganizationUnitCode@";
        const string pconst_grdOpeningBalanceDocumentInformation_OrganizationUnit = "OrganizationUnit$$";
        const string pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeID = "SalePersonEmployeeID";
        const string pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeCode = "SalePersonEmployeeCode@";
        const string pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployee = "SalePersonEmployee$$";
        const string pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchID = "CustomerSupplierBranchID";
        const string pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchCode = "CustomerSupplierBranchCode@";
        const string pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranch = "CustomerSupplierBranch";
        const string pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount_Old = "Hidden_RefDocBalanceAmount";
        const string pconst_grdOpeningBalanceDocumentInformation_Remark = "Remark";
        const string pconst_grdOpeningBalanceDocumentInformation_Remark1 = "Remark1";
        const string pconst_grdOpeningBalanceDocumentInformation_Createdby = "Createdby";
        const string pconst_grdOpeningBalanceDocumentInformation_CreationDate = "CreationDate";
        const string pconst_grdOpeningBalanceDocumentInformation_ModifyBy = "ModifyBy";
        const string pconst_grdOpeningBalanceDocumentInformation_ModificationDate = "ModificationDate";
        const string pconst_grdOpeningBalanceDocumentInformation_FromYearEnd = "FromYearEnd";
        const string pconst_grdOpeningBalanceDocumentInformation_Ref = "Ref";
        /*const string pconst_grdOpeningBalanceDocumentInformation_RefDocDate_TextBoxID = "txtRefDocDate";
        const string pconst_grdOpeningBalanceDocumentInformation_RefDocDate_CalenderID = "calRefDocDate";
        const string pconst_grdOpeningBalanceDocumentInformation_RefDocDueDate_TextBoxID = "txtRefDocDueDate";
        const string pconst_grdOpeningBalanceDocumentInformation_RefDocDueDate_CalenderID = "calRefDocDueDate";*/

        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_Edit = 0;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_Delete = 1;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_OpeningBalanceDocumentID = 2;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_ModuleSoftwareSubComponentID = 4;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_ModuleID = 5;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocSoftwareSubComponentID = 6;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocSoftwareSubComponent = 7;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocNumber = 8;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocDate = 9;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocDueDate = 10;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocEntryNumber = 11;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocEntryNumber1 = 12;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_CurrencyID = 13;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_Currency = 14;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_ExchangeRate = 15;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocAmount = 16;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocBalanceAmount = 17;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_CreditDebitID = 18;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_CreditDebit = 19;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_CompanyID = 20;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_CompanyCode = 21;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_Company = 22;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_PurchasingOrganizationID = 23;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_PurchasingOrganizationCode = 24;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_PurchasingOrganization = 25;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_OrganizationUnitID = 26;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_OrganizationUnitCode = 27;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_OrganizationUnit = 28;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_SalePersonEmployeeID = 29;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_SalePersonEmployeeCode = 30;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_SalePersonEmployee = 31;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_CustomerSupplierBranchID = 32;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_CustomerSupplierBranchCode = 33;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_CustomerSupplierBranch = 34;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocBalanceAmount_Old = 35;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_Remark = 36;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_Remark1 = 37;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_Createdby = 38;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_CreationDate = 39;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_ModifyBy = 40;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_ModificationDate = 41;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_FromYearEnd = 42;
        const int pconst_grdOpeningBalanceDocumentInformation_ColIndex_Ref = 43;
        //*** Changes required grid column index constants        

        const byte pconstDataSet_Table_OpeningBalanceDocument = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;


        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message(int varSupcust)
        {
            try
            {
                //*** Screen wise changes
                if (varSupcust == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_OpeningBalanceDocument))
                {
                    rqfvModule.ErrorMessage = (ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                }
                if (varSupcust == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument))
                {
                    rqfvModule.ErrorMessage = (ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtModuleCode);
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdOpeningBalanceDocumentInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["MM_TOpeningBalanceDocument"] as DataSet).Tables[0], pconst_grdOpeningBalanceDocumentInformation_CreditDebitID, pconst_grdOpeningBalanceDocumentInformation_Delete, false) == false)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOpeningBalanceDocumentInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdOpeningBalanceDocumentInformation, (ViewState["MM_TOpeningBalanceDocument"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdOpeningBalanceDocumentInformation_ColIndex_Delete, true, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocSoftwareSubComponentID, pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocNumber, pconst_grdOpeningBalanceDocumentInformation_ColIndex_CurrencyID, pconst_grdOpeningBalanceDocumentInformation_ColIndex_CompanyID, pconst_grdOpeningBalanceDocumentInformation_ColIndex_PurchasingOrganizationID, pconst_grdOpeningBalanceDocumentInformation_ColIndex_OrganizationUnitID) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOpeningBalanceDocumentInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataSet SQL_MyDataSet_Detail_Information;
                SQL_MyDataSet_Detail_Information = (ViewState["MM_TOpeningBalanceDocument"] as DataSet);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    //if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOpeningBalanceDocumentInformation_RefDocAmount]) < Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount]))
                    //if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOpeningBalanceDocumentInformation_RefDocAmount.Remove(pconst_grdOpeningBalanceDocumentInformation_RefDocAmount.Length - 1)]) < Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount]))
                    //{
                    //    ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalanceDocumentInformation, i, pconst_grdOpeningBalanceDocumentInformation_RefDocAmount, true);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                    if (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOpeningBalanceDocumentInformation_RefDocDate.Remove(pconst_grdOpeningBalanceDocumentInformation_RefDocDate.Length - 1)]) >= objLogin_Information.LoginFinYearStartingDate.Date)
                    {
                        ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalanceDocumentInformation, i, pconst_grdOpeningBalanceDocumentInformation_RefDocDate, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOpeningBalanceDocumentInformation_RefDocAmount.Remove(pconst_grdOpeningBalanceDocumentInformation_RefDocAmount.Length - 1)]) <= 0)
                    {
                        ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalanceDocumentInformation, i, pconst_grdOpeningBalanceDocumentInformation_RefDocAmount, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    //if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount]) <= 0)
                    //{
                    //    ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                    //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalanceDocumentInformation, i, pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount, true);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    //if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOpeningBalanceDocumentInformation_ExchangeRate.Remove(pconst_grdOpeningBalanceDocumentInformation_ExchangeRate.Length - 1)]) <= 0)
                    //{
                    //    ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                    //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalanceDocumentInformation, i, pconst_grdOpeningBalanceDocumentInformation_ExchangeRate, true);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                }


                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                int varReturnValue = 0;
                SQL_MyDataSet_Detail_Information = (ViewState["MM_TOpeningBalanceDocument"] as DataSet);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    int varOpeningBlanceDocumentID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOpeningBalanceDocumentInformation_OpeningBalanceDocumentID]);
                    int varOpeningBlanceDocumentReferenceID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOpeningBalanceDocumentInformation_ReferenceID]);
                    short varRefDocSoftwaresubcomponentID = Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOpeningBalanceDocumentInformation_RefDocSoftwareSubComponentID.Remove(pconst_grdOpeningBalanceDocumentInformation_RefDocSoftwareSubComponentID.Length - 1)]);
                    decimal varRefDocBalanceAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount]);
                    decimal varRefDocBalanceAmount_Old = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount_Old]);
                    //bool varFromDelete = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOpeningBalanceDocumentInformation_Delete]);

                    bool varFromDelete = false, varFromUpdate = false, varFromInsert = false;

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOpeningBalanceDocumentInformation_OpeningBalanceDocumentID].ToString()) != 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOpeningBalanceDocumentInformation_Delete]) == true))
                    {
                        varFromDelete = true;
                    }
                    else if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOpeningBalanceDocumentInformation_OpeningBalanceDocumentID].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOpeningBalanceDocumentInformation_Edit]) == true))
                    {
                        varFromUpdate = true;
                    }
                    else if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOpeningBalanceDocumentInformation_OpeningBalanceDocumentID].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdOpeningBalanceDocumentInformation_Delete]) == false))
                    {
                        varFromInsert = true;
                    }

                    varReturnValue = objWS_MaterialManagement.MM_TOpeningBalanceDocument_SavingValidations_Detail(varOpeningBlanceDocumentID, varOpeningBlanceDocumentReferenceID, varRefDocSoftwaresubcomponentID, varRefDocBalanceAmount, varRefDocBalanceAmount_Old, varFromDelete, varFromUpdate, varFromInsert);

                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen:
                            {
                                ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalanceDocumentInformation, i, pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty:
                            {
                                ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalanceDocumentInformation, i, pconst_grdOpeningBalanceDocumentInformation_Delete, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo:
                            {
                                ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalanceDocumentInformation, i, pconst_grdOpeningBalanceDocumentInformation_Delete, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtModuleCode);
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                //Set_Navigate_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtModuleCode);
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code //Check This For reference ID

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(short varModuleSOftwareSubComponentID, int varModuleID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();


            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdOpeningBalanceDocumentInformation);
                if (varModuleID == 0 && varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdOpeningBalanceDocumentInformation);
                    ViewState["MM_TOpeningBalanceDocument"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["MM_TOpeningBalanceDocument_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                    txtDebitBaseamount.Text = "";
                    txtCreditbaseamount.Text = "";
                }
                else if (varModuleID == 0 && varFromClearScreen == true)
                {
                    (ViewState["MM_TOpeningBalanceDocument"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["MM_TOpeningBalanceDocument_Original"] = (ViewState["MM_TOpeningBalanceDocument"] as DataSet).Copy();

                    txtDebitBaseamount.Text = "";
                    txtCreditbaseamount.Text = "";
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TOpeningBalanceDocument_Search_Detail_Information(0, (BL_Common.Common.Enum_SoftwareSubComponent)varModuleSOftwareSubComponentID, varModuleID);
                    ViewState["MM_TOpeningBalanceDocument"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_TOpeningBalanceDocument_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                    {
                        decimal varCreditSum = 0, varDebitSum = 0;
                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_OpeningBalanceDocument].Rows.Count; i++)
                        {
                            if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_OpeningBalanceDocument].Rows[i][pconst_grdOpeningBalanceDocumentInformation_CreditDebitID1]) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit))
                            {
                                varCreditSum = varCreditSum + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_OpeningBalanceDocument].Rows[i][pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount1]);
                            }
                            if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_OpeningBalanceDocument].Rows[i][pconst_grdOpeningBalanceDocumentInformation_CreditDebitID1]) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit))
                            {
                                varDebitSum = varDebitSum + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_OpeningBalanceDocument].Rows[i][pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount1]);
                            }
                        }
                        txtDebitBaseamount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varDebitSum.ToString());
                        txtCreditbaseamount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varCreditSum.ToString());
                    }
                    else
                    {
                        txtDebitBaseamount.Text = "";
                        txtCreditbaseamount.Text = "";
                    }
                    ViewState["SetReadOnlyColumn"] = true;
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

        private void Set_Grid_Value_From_DataSet(short varModuelSoftwareSubcomponentID, int varModuleID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varModuelSoftwareSubcomponentID, varModuleID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdOpeningBalanceDocumentInformation.DataSource = (DataSet)ViewState["MM_TOpeningBalanceDocument"];
                    grdOpeningBalanceDocumentInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtModuleCode);
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                //*** Screen wise changes
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["BankDetailID"] = 0;
                ViewState["SetReadOnlyColumn"] = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOpeningBalanceDocumentInformation);
                txtDebitBaseamount.Text = "";
                txtCreditbaseamount.Text = "";

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtModuleCode);
            }
            finally
            {

            }
        }

        #endregion

        protected void imgSupplierCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtModuleCode_TextChanged(sender, e);
        }

        protected void Set_Component_Search_Attribute(int varSupcust)
        {
            if (varSupcust == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_OpeningBalanceDocument))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtModuleCode, txtModuleCode.ID, imgSupplierCode.ID, "", 0, "");
            }
            if (varSupcust == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtModuleCode, txtModuleCode.ID, imgSupplierCode.ID, "", 0, "");
            }
        }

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

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningBalanceDocument);
                    ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["ModuleID"] = 0;
                    int supcust = Convert.ToInt32(ViewState["ModuleSoftwareSubComponentID"]);
                    ViewState["ModuleSoftwareSubComponentID"] = Request.QueryString["SSCID"];
                    ViewState["ModuleID"] = Convert.ToInt32(Request.QueryString["ModuleID"]);
                    hdfModuleID.Value = Request.QueryString["ModuleID"];
                    if (Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument))
                    {
                        supcust = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument);
                        ViewState["ModuleSoftwareSubComponentID"] = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument);
                        Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), false);

                        // grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_SalePersonEmployeeID].UniqueName = grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_SalePersonEmployeeID].UniqueName.Insert(pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeID.Length, "#");
                        grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_SalePersonEmployeeCode].Visible = false;
                        grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_SalePersonEmployee].Visible = false;
                    }
                    else
                    {
                        supcust = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_OpeningBalanceDocument);
                        ViewState["ModuleSoftwareSubComponentID"] = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_OpeningBalanceDocument);
                        Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), false);
                        if (grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_SalePersonEmployeeID].UniqueName.Contains("#"))
                        {
                            grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_SalePersonEmployeeID].UniqueName = grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_SalePersonEmployeeID].UniqueName.Remove(grdOpeningBalanceDocumentInformation.MasterTableView.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_SalePersonEmployeeID].UniqueName.IndexOf("#"));

                        }

                        grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_SalePersonEmployeeCode].Visible = false;
                        grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_SalePersonEmployee].Visible = false;

                    }

                    ViewState["SetReadOnlyColumn"] = true;
                    //  BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmOpeningBalanceDocument);


                    txtModuleCode.Text = Server.UrlDecode(Request.QueryString["Code"]).ToString();
                    txtModuleDescription.Text = Server.UrlDecode(Request.QueryString["Description"]).ToString();

                    if (supcust == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_OpeningBalanceDocument))
                    {
                        lblSupplierCode.Visible = true;
                    }
                    else
                    {
                        lblCustomerCode.Visible = true;
                    }
                    Set_Component_Search_Attribute(supcust);
                    Set_Validator_Error_Message(supcust);

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_Remark1].Visible = true;
                        }
                        else
                        {
                            grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_Remark1].Visible = false;
                        }
                    }
                    else
                    {
                        grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_OrganizationUnitCode].Visible = false;
                        grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_CompanyCode].Visible = false;
                        grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_PurchasingOrganizationCode].Visible = false;
                        grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_CustomerSupplierBranchCode].Visible = false;

                        if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                        {
                            grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_Remark1].Visible = false;
                        }
                    }

                    Set_SalePerson();
                    Set_Operation_Button();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOpeningBalanceDocumentInformation);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();


                    if (objLogin_Information.LoginRoleTypeID == 1)
                    {
                        lblAlert.Text = "Insert and Update not allowed at Company Level Login.";
                        btnSave.Visible = false;
                    }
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


        private void Set_SalePerson()
        {
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    int varError_Number = 0;
                    try
                    {
                        //*** Screen wise changes for parameters
                        varError_Number = objWS_MaterialManagement.MM_TOpeningBalanceDocument_Save_Detail_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningBalanceDocument,
                        objLogin_Information.LoginReferenceID,
                        Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]),
                        Convert.ToInt32(hdfModuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfModuleID.Value),
                        (ViewState["MM_TOpeningBalanceDocument"] as DataSet));

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            ViewState["ModuleID"] = 0;
                            Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(hdfModuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfModuleID.Value), true);
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString() + " ";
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
                                Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), true);
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }
                    }
                    catch
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_MaterialManagement = null;
                        objLogin_Information = null;
                    }
                }
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, e.Argument.ToString(), "", true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningBalanceDocument);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent_Grid[2] == grdOpeningBalanceDocumentInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOpeningBalanceDocumentInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdOpeningBalanceDocumentInformation_CompanyCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CompanyID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CompanyID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganization].Controls[0] as TextBox));
                                                    }
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            Session["grdOpeningBalanceDocumentInformation_Row"] = null;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization:
                                    {
                                        if (varSearchComponent_Grid[2] == grdOpeningBalanceDocumentInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOpeningBalanceDocumentInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganization].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnit].Controls[0] as TextBox));
                                                    }
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganization].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            Session["grdOpeningBalanceDocumentInformation_Row"] = null;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    {
                                        if (varSearchComponent_Grid[2] == grdOpeningBalanceDocumentInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOpeningBalanceDocumentInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnit].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployee].Controls[0] as TextBox));
                                                    }
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnit].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            Session["grdOpeningBalanceDocumentInformation_Row"] = null;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent_Grid[2] == grdOpeningBalanceDocumentInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOpeningBalanceDocumentInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployee].Controls[0] as TextBox);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranch].Controls[0] as TextBox));
                                                    }
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployee].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            Session["grdOpeningBalanceDocumentInformation_Row"] = null;
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                    {
                                        if (varSearchComponent_Grid[2] == grdOpeningBalanceDocumentInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOpeningBalanceDocumentInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranch].Controls[0] as TextBox);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_Remark].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_Remark1].Controls[0] as TextBox));
                                                    }
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_Remark].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_Remark1].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            Session["grdOpeningBalanceDocumentInformation_Row"] = null;
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtModuleCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfModuleID);
                                            varControlArrayList.Add(txtModuleCode);
                                            varControlArrayList.Add(txtModuleDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            ViewState["ModuleID"] = hdfModuleID.Value;
                                            Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleID"]), false);
                                            if (hdfModuleID.Value != "")
                                            {
                                                ViewState["ModuleID"] = hdfModuleID.Value;
                                                Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), false);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOpeningBalanceDocumentInformation);
                                            }
                                            else
                                            {
                                                Set_Grid_Value_From_DataSet(0, 0, false);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtModuleCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {
                                        if (varSearchComponent[2].ToString() == txtModuleCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfModuleID);
                                            varControlArrayList.Add(txtModuleCode);
                                            varControlArrayList.Add(txtModuleDescription);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            ViewState["ModuleID"] = hdfModuleID.Value;
                                            Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleID"]), false);
                                            if (hdfModuleID.Value != "")
                                            {
                                                ViewState["ModuleID"] = hdfModuleID.Value;
                                                Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), false);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOpeningBalanceDocumentInformation);
                                            }
                                            else
                                            {
                                                Set_Grid_Value_From_DataSet(0, 0, false);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtModuleCode);
                                            }
                                        }
                                    }
                                    break;


                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                        break;
                    }
            }
        }

        protected void grdOpeningBalanceDocumentInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn"] == true)
            {
                for (int i = 0; i < grdOpeningBalanceDocumentInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdOpeningBalanceDocumentInformation, (ViewState["MM_TOpeningBalanceDocument"] as DataSet).Tables[pconstDataSet_Table_OpeningBalanceDocument], pconst_grdOpeningBalanceDocumentInformation_Edit, pconst_grdOpeningBalanceDocumentInformation_Delete, i);
                    for (int j = 0; j < (grdOpeningBalanceDocumentInformation.Items[i][grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocDate].UniqueName].Controls.Count); j++)
                    {
                        if ((grdOpeningBalanceDocumentInformation.Items[i][grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocDate].UniqueName].Controls[j] is TextBox))
                        {
                            if ((grdOpeningBalanceDocumentInformation.Items[i][grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocDate].UniqueName].Controls[j] as TextBox).Text != "")
                            {
                                (grdOpeningBalanceDocumentInformation.Items[i][grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocDate].UniqueName].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (grdOpeningBalanceDocumentInformation.Items[i][grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocDate].UniqueName].Controls[j] as TextBox).Text)).ToShortDateString());
                            }
                        }
                    }
                    for (int j = 0; j < (grdOpeningBalanceDocumentInformation.Items[i][grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocDueDate].UniqueName].Controls.Count); j++)
                    {
                        if ((grdOpeningBalanceDocumentInformation.Items[i][grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocDueDate].UniqueName].Controls[j] is TextBox))
                        {
                            if ((grdOpeningBalanceDocumentInformation.Items[i][grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocDueDate].UniqueName].Controls[j] as TextBox).Text != "")
                            {
                                (grdOpeningBalanceDocumentInformation.Items[i][grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocDueDate].UniqueName].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (grdOpeningBalanceDocumentInformation.Items[i][grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocDueDate].UniqueName].Controls[j] as TextBox).Text)).ToShortDateString());
                            }
                        }
                    }
                }

                ViewState["SetReadOnlyColumn"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdOpeningBalanceDocumentInformation,
                    pconst_grdOpeningBalanceDocumentInformation_ExchangeRate,
                    pconst_grdOpeningBalanceDocumentInformation_RefDocAmount,
                    pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount,
                    pconst_grdOpeningBalanceDocumentInformation_CreationDate,
                    pconst_grdOpeningBalanceDocumentInformation_ModificationDate);
        }

        protected void grdOpeningBalanceDocumentInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdOpeningBalanceDocumentInformation.DataSource = (DataSet)ViewState["MM_TOpeningBalanceDocument"];
            }
        }

        protected void grdOpeningBalanceDocumentInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdOpeningBalanceDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdOpeningBalanceDocumentInformation, e);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //if ((item[pconst_grdOpeningBalanceDocumentInformation_FromYearEnd].Controls[0] as CheckBox).Checked == true)
                //{
                //    (item[pconst_grdOpeningBalanceDocumentInformation_Edit].Controls[0] as ImageButton).Enabled = false;
                //}
                //else
                //{
                //    (item[pconst_grdOpeningBalanceDocumentInformation_Edit].Controls[0] as ImageButton).Enabled = true;
                //}
                (item[pconst_grdOpeningBalanceDocumentInformation_CompanyID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginCompanyID.ToString();
                (item[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox).Text = objLogin_Information.LoginCompany;
                (item[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyCode;

                (item[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                if ((item[pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount].Controls[0] as TextBox).Text == "")
                {
                    (item[pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount].Controls[0] as TextBox).Text = "0";
                }
                if ((item["Ref"].Controls[0] as TextBox).Text == "")
                {
                    (item["Ref"].Controls[0] as TextBox).Text = "false";
                }
                (item[pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginOrganizationUnitID.ToString();
                (item[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnit].Controls[0] as TextBox).Text = objLogin_Information.LoginOULegacyCode;
                (item[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = objLogin_Information.LoginOULegacyCode;
                (item[pconst_grdOpeningBalanceDocumentInformation_RefDocDueDate].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate;



                if ((short)ViewState["ModuleSoftwareSubComponentID"] == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_OpeningBalanceDocument)
                    (item[pconst_grdOpeningBalanceDocumentInformation_CreditDebitID].Controls[0] as RadComboBox).SelectedValue = "1";
                else
                    (item[pconst_grdOpeningBalanceDocumentInformation_CreditDebitID].Controls[0] as RadComboBox).SelectedValue = "2";

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {

                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdOpeningBalanceDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdOpeningBalanceDocumentInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox), (item[pconst_grdOpeningBalanceDocumentInformation_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdOpeningBalanceDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdOpeningBalanceDocumentInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox), (item[pconst_grdOpeningBalanceDocumentInformation_Remark1].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdOpeningBalanceDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdOpeningBalanceDocumentInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox), (item[pconst_grdOpeningBalanceDocumentInformation_Remark].Controls[0] as TextBox));
                }

               (item[pconst_grdOpeningBalanceDocumentInformation_CreditDebitID].Controls[0] as RadComboBox).Enabled = false;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (item[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchCode].Controls[0] as TextBox).Visible = true;
                    (item[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranch].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranch].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_CustomerSupplierBranch].HeaderStyle.Font.Italic = true;

                    (item[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitCode].Controls[0] as TextBox).Visible = true;
                    (item[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnit].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_OrganizationUnit].HeaderStyle.Font.Italic = true;

                    grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_Company].HeaderStyle.Font.Italic = true;
                    grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_PurchasingOrganization].HeaderStyle.Font.Italic = true;

                    grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_Remark1].Visible = true;

                    (item[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployee].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                }
                else
                {
                    (item[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchCode].Controls[0] as TextBox).Visible = false;
                    (item[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranch].Controls[0] as TextBox).ReadOnly = false;
                    grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_CustomerSupplierBranch].HeaderStyle.Font.Italic = false;

                    (item[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitCode].Controls[0] as TextBox).Visible = false;
                    //(item[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
                    //  grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_OrganizationUnit].HeaderStyle.Font.Italic = false;

                    // grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_Company].HeaderStyle.Font.Italic = false;
                    grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_PurchasingOrganization].HeaderStyle.Font.Italic = false;

                    grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_Remark1].Visible = false;
                    (item[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployee].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployee].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                }

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdOpeningBalanceDocumentInformation_RefDocAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdOpeningBalanceDocumentInformation_ExchangeRate, BL_Common.Common.Enum_TypeOfDecimalColumns.ExchangeRate);

                //(item[pconst_grdOpeningBalanceDocumentInformation_RefDocAmount].Controls[0] as RadNumericTextBox).MinValue = 0;
                //(item[pconst_grdOpeningBalanceDocumentInformation_RefDocAmount].Controls[0] as RadNumericTextBox).MaxValue = 922337203685477.4000;
                //(item[pconst_grdOpeningBalanceDocumentInformation_RefDocAmount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                //(item[pconst_grdOpeningBalanceDocumentInformation_RefDocAmount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                //(item[pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).MinValue = 0;
                //(item[pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).MaxValue = 922337203685477.4000;
                //(item[pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                //(item[pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                //(item[pconst_grdOpeningBalanceDocumentInformation_ExchangeRate].Controls[0] as RadNumericTextBox).MinValue = 0;
                //(item[pconst_grdOpeningBalanceDocumentInformation_ExchangeRate].Controls[0] as RadNumericTextBox).MaxValue = 922337203685477.4000;
                //(item[pconst_grdOpeningBalanceDocumentInformation_ExchangeRate].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                //(item[pconst_grdOpeningBalanceDocumentInformation_ExchangeRate].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;
                //(item[pconst_grdOpeningBalanceDocumentInformation_ExchangeRate].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 4;


                if (Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument) && (item[pconst_grdOpeningBalanceDocumentInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == "0")
                {
                    (item[pconst_grdOpeningBalanceDocumentInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningBalanceDocument, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_softwaresubcomponent_refdoctype);
                }

                RefDocSoftwareSubComponentID_SelectedIndexChanged((item[pconst_grdOpeningBalanceDocumentInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox), null);

                if (((item[pconst_grdOpeningBalanceDocumentInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == "" ||
                    ((item[pconst_grdOpeningBalanceDocumentInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    (item[pconst_grdOpeningBalanceDocumentInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                }
                if (Convert.ToInt32((item[pconst_grdOpeningBalanceDocumentInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToInt32(objLogin_Information.LocalCurrencyID))
                {
                    (item[pconst_grdOpeningBalanceDocumentInformation_ExchangeRate].Controls[0] as TextBox).Text = BL_Common.Common.Const_Local_Exchange_Rate.ToString();
                    (item[pconst_grdOpeningBalanceDocumentInformation_ExchangeRate].Controls[0] as TextBox).ReadOnly = true;
                }

                int varOpeningBlanceDocumentID = 0;
                varOpeningBlanceDocumentID = Convert.ToInt32((item[pconst_grdOpeningBalanceDocumentInformation_OpeningBalanceDocumentID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdOpeningBalanceDocumentInformation_OpeningBalanceDocumentID].Controls[0] as RadNumericTextBox).Text);
                if (varOpeningBlanceDocumentID != 0)
                {
                    (item[pconst_grdOpeningBalanceDocumentInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).Enabled = false;
                }

                //(item[pconst_grdOpeningBalanceDocumentInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdOpeningBalanceDocumentInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdOpeningBalanceDocumentInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdOpeningBalanceDocumentInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdOpeningBalanceDocumentInformation, pconst_grdOpeningBalanceDocumentInformation_RefDocDate, pconst_grdOpeningBalanceDocumentInformation_RefDocDate_TextBoxID, pconst_grdOpeningBalanceDocumentInformation_RefDocDate_CalenderID);
                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdOpeningBalanceDocumentInformation, pconst_grdOpeningBalanceDocumentInformation_RefDocDueDate, pconst_grdOpeningBalanceDocumentInformation_RefDocDueDate_TextBoxID, pconst_grdOpeningBalanceDocumentInformation_RefDocDueDate_CalenderID);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdOpeningBalanceDocumentInformation,
                    pconst_grdOpeningBalanceDocumentInformation_ExchangeRate,
                    pconst_grdOpeningBalanceDocumentInformation_RefDocAmount,
                    pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount,
                    pconst_grdOpeningBalanceDocumentInformation_CreationDate,
                    pconst_grdOpeningBalanceDocumentInformation_ModificationDate);
            }
            if (e.Item is GridCommandItem)
            {
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);

                hdfFixedColumnText1.Value = pconst_grdOpeningBalanceDocumentInformation_RefDocSoftwareSubComponentID + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                // hdfFixedColumnText1.Value = grdOpeningBalanceDocumentInformation.Columns[pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocSoftwareSubComponentID].UniqueName + "," + pconst_grdOpeningBalanceDocumentInformation_RefDocSoftwareSubComponent + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdOpeningBalanceDocumentInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdOpeningBalanceDocumentInformation_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {

                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtOU_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningBalanceDocumentInformation.ID);

                    //((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox).AutoPostBack = true;
                    //((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompany_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningBalanceDocumentInformation_CompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningBalanceDocumentInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPurchasingOrganization_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningBalanceDocumentInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerSupplierBranch_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningBalanceDocumentInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployee_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningBalanceDocumentInformation.ID);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningBalanceDocumentInformation.ID);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnit].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnit].Controls[0] as TextBox).TextChanged += new EventHandler(txtOU_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnit].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningBalanceDocumentInformation.ID);

                    //((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox).AutoPostBack = true;
                    //((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompany_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningBalanceDocumentInformation_CompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningBalanceDocumentInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganization].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganization].Controls[0] as TextBox).TextChanged += new EventHandler(txtPurchasingOrganization_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganization].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningBalanceDocumentInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranch].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranch].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerSupplierBranch_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranch].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningBalanceDocumentInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployee].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployee].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployee_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOpeningBalanceDocumentInformation.ID);

                }


                //((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_RefDocAmount].Controls[0] as RadNumericTextBox).MinValue = 0;
                //((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount].Controls[0] as RadNumericTextBox).MinValue = 0;

                ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CurrencyID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CurrencyID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbCurrency_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(RefDocSoftwareSubComponentID_SelectedIndexChanged);
            }
        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            RadComboBox cmbCurrency = varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_CurrencyID].Controls[0] as RadComboBox;
            TextBox txtExchangeRate = varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_ExchangeRate].Controls[0] as TextBox;
            TextBox txtAmount = varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_RefDocAmount].Controls[0] as TextBox;
            txtExchangeRate.Text = "";

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
            {
                txtExchangeRate.Text = BL_Common.Common.Const_Local_Exchange_Rate.ToString();
                txtExchangeRate.ReadOnly = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
            }
            else
            {
                txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(objLogin_Information.NullDate), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID)));
                txtExchangeRate.ReadOnly = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
            }
        }

        protected void RefDocSoftwareSubComponentID_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            RadComboBox cmbRefDocSoftwareSubComponentID = varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_RefDocSoftwareSubComponentID].Controls[0] as RadComboBox;
            RadComboBox cmbCreditDebitID = varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_CreditDebitID].Controls[0] as RadComboBox;
            int RefID = Convert.ToInt32(cmbRefDocSoftwareSubComponentID.SelectedValue);
            if(RefID==(int)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt
              || RefID == (int)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note)
            {
                cmbCreditDebitID.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit));
            }
            else
            {
                cmbCreditDebitID.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit));
            }

           

            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if ((cmbRefDocSoftwareSubComponentID.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (cmbRefDocSoftwareSubComponentID.SelectedValue != ""))
            //{
            //    int varRefDocSoftwareSubComponentID = Convert.ToInt16(cmbRefDocSoftwareSubComponentID.SelectedValue);
            //    switch (varRefDocSoftwareSubComponentID)
            //    {
            //        case (int)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance:
            //     //   case (int)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote:
            //        case (int)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice:
            //        case (int)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice:
            //       // case (int)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale:
            //        //case (int)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitNote_WOI:
            //        //case (int)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitNote_WOI:
            //            {
            //                cmbCreditDebitID.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit));
            //            }
            //            break;

            //        //case (int)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note:
            //        //case (int)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt:
            //        //case (int)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice:
            //        //case (int)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice:
            //        //case (int)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierCreditNote_WOI:
            //        //case (int)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerCreditNote_WOI:

            //            {
            //                cmbCreditDebitID.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit));
            //            }
            //            break;
            //    }
            //}
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocSoftwareSubComponentID);
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOpeningBalanceDocumentInformation_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        //txtCompany_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        //txtCompany_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox), e);
                    }

                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOpeningBalanceDocumentInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtPurchasingOrganization_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtPurchasingOrganization_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganization].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOpeningBalanceDocumentInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtOU_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtOU_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnit].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOpeningBalanceDocumentInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtEmployee_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtEmployee_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployee].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdOpeningBalanceDocumentInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCustomerSupplierBranch_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCustomerSupplierBranch_TextChanged(((e1.Item as GridEditableItem)[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranch].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void txtPurchasingOrganization_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganization].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (((varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnit].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganization].Controls[0] as TextBox));

                }
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtCustomerSupplierBranch_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_OpeningBalanceDocument))
            {

                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchCode.ToString()), out My_DataRow);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), (sender as TextBox).ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfModuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfModuleID.Value), 0, "", (sender as TextBox).Text.Trim(), 0, false, 0, true);
            }
            else
            {
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchCode.ToString()), out My_DataRow, Convert.ToInt32(hdfModuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfModuleID.Value), 0, (sender as TextBox).Text, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), (sender as TextBox).ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfModuleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfModuleID.Value), 0, "", (sender as TextBox).Text.Trim(), 0, false, 0, true);
            }
            (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranch].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (((varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_Remark].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_Remark1].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranch].Controls[0] as TextBox));

                }
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (((varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranchCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_CustomerSupplierBranch].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployee].Controls[0] as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void grdOpeningBalanceDocumentInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            {
                //if ((grdOpeningBalanceDocumentInformation.Items[e.Item.ItemIndex][pconst_grdOpeningBalanceDocumentInformation_Ref].Text == pconst_grdBlankSpace) &&
                //    (Convert.ToBoolean(grdOpeningBalanceDocumentInformation.Items[e.Item.ItemIndex][pconst_grdOpeningBalanceDocumentInformation_Ref].Text) == true)
                //         && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
                //{
                //    e.Canceled = true;
                //    ajxmngr.Alert("Edit/Delete Not Allowed.");
                //    return;
                //}

                if ((Convert.ToBoolean(grdOpeningBalanceDocumentInformation.Items[e.Item.ItemIndex][pconst_grdOpeningBalanceDocumentInformation_Ref].Text) != false) &&
                    (grdOpeningBalanceDocumentInformation.Items[e.Item.ItemIndex][pconst_grdOpeningBalanceDocumentInformation_Ref].Text != pconst_grdBlankSpace) &&
                    ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Reference Exists. Edit/Delete Not Allowed.");
                    return;
                }
            }
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                if (e.CommandName == RadGrid.UpdateCommandName)
                {
                    if (Convert.ToBoolean((ViewState["MM_TOpeningBalanceDocument"] as DataSet).Tables[pconstDataSet_Table_OpeningBalanceDocument].Rows[e.Item.ItemIndex][pconst_grdOpeningBalanceDocumentInformation_ColIndex_FromYearEnd]) == true)
                    {
                        ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                        e.Canceled = true;
                        return;
                    }
                }
                if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    if (Convert.ToBoolean((ViewState["MM_TOpeningBalanceDocument"] as DataSet).Tables[pconstDataSet_Table_OpeningBalanceDocument].Rows[e.Item.ItemIndex][pconst_grdOpeningBalanceDocumentInformation_ColIndex_FromYearEnd]) == true)
                    {
                        ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                        e.Canceled = true;
                        return;
                    }
                }

                Update_Single_Row_In_Dataset(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["MM_TOpeningBalanceDocument"] = null;
                ViewState["MM_TOpeningBalanceDocument"] = (ViewState["MM_TOpeningBalanceDocument_Original"] as DataSet).Copy();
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
                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (Convert.ToBoolean((ViewState["MM_TOpeningBalanceDocument"] as DataSet).Tables[pconstDataSet_Table_OpeningBalanceDocument].Rows[e.Item.ItemIndex][pconst_grdOpeningBalanceDocumentInformation_ColIndex_FromYearEnd]) == true)
                    {
                        ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                        e.Canceled = true;
                        return;
                    }
                }

                ViewState["SetReadOnlyColumn"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TOpeningBalanceDocument"];
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdOpeningBalanceDocumentInformation.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        protected void txtOU_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnit].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (((varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployee].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnitCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_OrganizationUnit].Controls[0] as TextBox));

                }
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtCompany_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdOpeningBalanceDocumentInformation_CompanyCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_CompanyID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (((varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_CompanyID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganization].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_CompanyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdOpeningBalanceDocumentInformation_Company].Controls[0] as TextBox));
                }
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdOpeningBalanceDocumentInformation_RefDocSoftwareSubComponentID)
                {
                    ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalanceDocumentInformation, varItemIndex, pconst_grdOpeningBalanceDocumentInformation_RefDocSoftwareSubComponentID, false);
                }
                if (varColumnUniqueName == pconst_grdOpeningBalanceDocumentInformation_RefDocNumber)
                {
                    ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalanceDocumentInformation, varItemIndex, pconst_grdOpeningBalanceDocumentInformation_RefDocNumber, false);
                }
                if (varColumnUniqueName == pconst_grdOpeningBalanceDocumentInformation_RefDocDate)
                {
                    ajxmngr.Alert("Please Provide Reference Document Date.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalanceDocumentInformation, varItemIndex, pconst_grdOpeningBalanceDocumentInformation_RefDocDate, false);
                }
                //if (varColumnUniqueName == pconst_grdOpeningBalanceDocumentInformation_RefDocDueDate)
                //{
                //    ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalanceDocumentInformation, varItemIndex, pconst_grdOpeningBalanceDocumentInformation_RefDocDueDate, false);
                //}
                //if (varColumnUniqueName == pconst_grdOpeningBalanceDocumentInformation_CurrencyID)
                //{
                //    ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalanceDocumentInformation, varItemIndex, pconst_grdOpeningBalanceDocumentInformation_CurrencyID, false);
                //}
                if (varColumnUniqueName == pconst_grdOpeningBalanceDocumentInformation_CreditDebitID)
                {
                    ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalanceDocumentInformation, varItemIndex, pconst_grdOpeningBalanceDocumentInformation_CreditDebitID, false);
                }
                if (varColumnUniqueName == pconst_grdOpeningBalanceDocumentInformation_CompanyID)
                {
                    ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalanceDocumentInformation, varItemIndex, pconst_grdOpeningBalanceDocumentInformation_CompanyCode, false);
                }
                //if (varColumnUniqueName == pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationID)
                //{
                //    ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalanceDocumentInformation, varItemIndex, pconst_grdOpeningBalanceDocumentInformation_PurchasingOrganizationCode, false);
                //}
                //if (varColumnUniqueName == pconst_grdOpeningBalanceDocumentInformation_ExchangeRate)
                //{
                //    ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalanceDocumentInformation, varItemIndex, pconst_grdOpeningBalanceDocumentInformation_ExchangeRate, false);

                //}
                //if (varColumnUniqueName == pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeID)
                //{

                //    ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalanceDocumentInformation, varItemIndex, pconst_grdOpeningBalanceDocumentInformation_SalePersonEmployeeCode, false);

                //}
                if (varColumnUniqueName == pconst_grdOpeningBalanceDocumentInformation_RefDocAmount)
                {
                    ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalanceDocumentInformation, varItemIndex, pconst_grdOpeningBalanceDocumentInformation_RefDocAmount, false);
                }
                if (varColumnUniqueName == pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount)
                {
                    ajxmngr.Alert((ViewState["MM_TOpeningBalanceDocument_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalanceDocumentInformation, varItemIndex, pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount, false);
                }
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
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TOpeningBalanceDocument"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdOpeningBalanceDocumentInformation_Delete] = false;
                                DataSet_Row[pconst_grdOpeningBalanceDocumentInformation_OpeningBalanceDocumentID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["MM_TOpeningBalanceDocument"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdOpeningBalanceDocumentInformation_Edit] = true;
                                ViewState["MM_TOpeningBalanceDocument"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdOpeningBalanceDocumentInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_TOpeningBalanceDocument"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdOpeningBalanceDocumentInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdOpeningBalanceDocumentInformation_Delete]);
                    ViewState["MM_TOpeningBalanceDocument"] = SQL_MyDataSet_Detail_Information;
                }

                txtDebitBaseamount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Debit, pconst_grdOpeningBalanceDocumentInformation_CreditDebitID1, pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount1, pconst_grdOpeningBalanceDocumentInformation_Delete, false)).ToString());
                txtCreditbaseamount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (BL_Common.Grid_Common_Function.Get_Total_For_Debit_Credit(SQL_MyDataSet_Detail_Information.Tables[0], BL_Common.Common.Enum_DebitCredit.Credit, pconst_grdOpeningBalanceDocumentInformation_CreditDebitID1, pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount1, pconst_grdOpeningBalanceDocumentInformation_Delete, false)).ToString());
            }
            catch(Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOpeningBalanceDocumentInformation);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void dtsCreditDebit_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dtsCreditDebit, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_creditdebit);
        }

        protected void dtsCurrency_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dtsCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency);
        }

        protected void dsRefDocSoftwareSubComponentID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ViewState["ModuleSoftwareSubComponentID"] = Request.QueryString["SSCID"];
            if (Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument))
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRefDocSoftwareSubComponentID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningBalanceDocument, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, objLogin_Information.LoginLanguageID, true);
            }
            else
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRefDocSoftwareSubComponentID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningBalanceDocument, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, objLogin_Information.LoginLanguageID, true);
            }
            //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRefDocSoftwareSubComponentID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningBalanceDocument, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, objLogin_Information.LoginLanguageID,true);
        }

        protected void dtsPartyTransactiontypeID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dtsPartyTransactiontypeID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_partytransactiontype, objLogin_Information.LoginLanguageID, true);
        }

        protected void txtModuleCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow = null;
            DataSet My_DataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_OpeningBalanceDocument))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtModuleCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtModuleCode.ID, out My_DataRow);
                hdfModuleID.Value = My_DataRow["ID"].ToString();
                txtModuleCode.Text = My_DataRow["Code"].ToString();
                txtModuleDescription.Text = My_DataRow["Description"].ToString();
            }
            if (Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtModuleCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtModuleCode.ID, out My_DataRow);
                hdfModuleID.Value = My_DataRow["ID"].ToString();
                txtModuleCode.Text = My_DataRow["Code"].ToString();
                txtModuleDescription.Text = My_DataRow["Description"].ToString();
            }
            if (hdfModuleID.Value != "")
            {
                ViewState["ModuleID"] = hdfModuleID.Value;
                Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOpeningBalanceDocumentInformation);
            }
            else
            {
                Set_Grid_Value_From_DataSet(0, 0, false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtModuleCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void grdOpeningBalanceDocumentInformation_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalBalAmt = 0;
            double varTotalDocAmt = 0;
            double varTotalBalAmtLocal = 0;
            if ((ViewState["MM_TOpeningBalanceDocument"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (ViewState["MM_TOpeningBalanceDocument"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdOpeningBalanceDocumentInformation_Delete]) == false)
                    {
                        varTotalDocAmt = varTotalDocAmt + Convert.ToDouble(row[pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocAmount]);
                        varTotalBalAmt = varTotalBalAmt + Convert.ToDouble(row[pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocBalanceAmount]);
                        varTotalBalAmtLocal = varTotalBalAmtLocal + Convert.ToDouble(row[pconst_grdOpeningBalanceDocumentInformation_ColIndex_RefDocBalanceAmount]);
                    }
                }
            }

            if (varTotalBalAmtLocal >= BL_Common.Common.Const_Decimal_Max_Value)
            {
                varTotalBalAmtLocal = BL_Common.Common.Const_Decimal_Max_Value;
            }
            else if (varTotalBalAmt >= BL_Common.Common.Const_Decimal_Max_Value)
            {
                varTotalBalAmt = BL_Common.Common.Const_Decimal_Max_Value;
            }

            if (e.Column.UniqueName == pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount)
            {
                e.Result = varTotalBalAmt;
            }
            if (e.Column.UniqueName == pconst_grdOpeningBalanceDocumentInformation_RefDocBalanceAmount)
            {
                e.Result = varTotalBalAmtLocal;
            }
            if (e.Column.UniqueName == pconst_grdOpeningBalanceDocumentInformation_RefDocAmount)
            {
                e.Result = varTotalDocAmt;
            }
        }

        /*protected void calRefDocDate_SelectionChanged(object sender, EventArgs e)
        {
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            PopupControlExtender pceRefDocDate = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceRefDocDate");
            pceRefDocDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdOpeningBalanceDocumentInformation_RefDocDueDate].FindControl("txtRefDocDueDate") as TextBox));
        }

        protected void txtRefDocDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdOpeningBalanceDocumentInformation_RefDocDueDate].FindControl("txtRefDocDueDate") as TextBox));
                    (itm[pconst_grdOpeningBalanceDocumentInformation_RefDocDate].FindControl("calRefDocDate") as Calendar).SelectedDate = varSelectedDate;
                    (itm[pconst_grdOpeningBalanceDocumentInformation_RefDocDate].FindControl("calRefDocDate") as Calendar).VisibleDate = varSelectedDate;
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        protected void calRefDocDate_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdOpeningBalanceDocumentInformation_RefDocDate].FindControl("txtRefDocDate") as TextBox));

        }

        protected void calRefDocDueDate_SelectionChanged(object sender, EventArgs e)
        {
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            PopupControlExtender pceRefDocDueDate = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceRefDocDueDate");
            pceRefDocDueDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdOpeningBalanceDocumentInformation_RefDocEntryNumber].Controls[0] as TextBox));
        }

        protected void txtRefDocDueDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdOpeningBalanceDocumentInformation_RefDocDueDate].FindControl("txtRefDocDueDate") as TextBox));
                    (itm[pconst_grdOpeningBalanceDocumentInformation_RefDocDueDate].FindControl("calRefDocDueDate") as Calendar).SelectedDate = varSelectedDate;
                    (itm[pconst_grdOpeningBalanceDocumentInformation_RefDocDueDate].FindControl("calRefDocDueDate") as Calendar).VisibleDate = varSelectedDate;
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        protected void calRefDocDueDate_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdOpeningBalanceDocumentInformation_RefDocDueDate].FindControl("txtRefDocDueDate") as TextBox));

        }*/


    }
}
