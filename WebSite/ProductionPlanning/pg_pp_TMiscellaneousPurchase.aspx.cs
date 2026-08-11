using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Configuration;
using System.Collections;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TMiscellaneousPurchase : System.Web.UI.Page
    {
        //*** Replace pp_TMiscellaneousPurchase With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TMiscellaneousPurchase = 0;

        const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Finance objWS_Finance;
        int pvarDataSet_RowCounter;

        const string pconst_grdInvoiceTCD_GroupTCDID = "GroupTCDID";
        const string pconst_grdInvoiceTCD_TCDID = "TCDID";
        const string pconst_grdInvoiceTCD_TCDCode = "TCDCode@";
        const string pconst_grdInvoiceTCD_TCD = "TCD";
        const string pconst_grdInvoiceTCD_TCD1 = "TCD1";
        const string pconst_grdInvoiceTCD_Percentage = "Percentage";
        const string pconst_grdInvoiceTCD_Amount = "Amount";
        const string pconst_grdInvoiceTCD_SupplierID = "SupplierID";
        const string pconst_grdInvoiceTCD_SupplierCode = "SupplierCode";
        const string pconst_grdInvoiceTCD_Supplier = "Supplier";
        const string pconst_grdInvoiceTCD_GeneralLedgerAccountID = "GeneralLedgerAccountID";
        const string pconst_grdInvoiceTCD_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdInvoiceTCD_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdInvoiceTCD_CommonGroupTCDDetailID = "CommonGroupTCDDetailID";
        const string pconst_grdInvoiceTCD_ModuleSoftwareSubComponentID = "ModuleSoftwareSubComponentID";
        const string pconst_grdInvoiceTCD_ModuleID = "ModuleID";
        const string pconst_grdInvoiceTCD_ModuleReferenceID = "ModuleReferenceID";
        const string pconst_grdInvoiceTCD_Fixed = "Fixed";
        const string pconst_grdInvoiceTCD_TCDTypeID = "TCDTypeID";
        const string pconst_grdInvoiceTCD_TCDBasisID = "TCDBasisID";
        const string pconst_grdInvoiceTCD_IsDocumentLevel = "IsDocumentLevel";
        const string pconst_grdInvoiceTCD_IsItemWise = "IsItemWise";
        const string pconst_grdInvoiceTCD_RoundTypeID = "RoundTypeID";
        const string pconst_grdInvoiceTCD_Remark = "Remark";

        const int pconst_grdInvoiceTCD_ColIndex_GroupTCDID = 0;
        const int pconst_grdInvoiceTCD_ColIndex_TCDID = 1;
        const int pconst_grdInvoiceTCD_ColIndex_TCDCode = 2;
        const int pconst_grdInvoiceTCD_ColIndex_TCD = 3;
        const int pconst_grdInvoiceTCD_ColIndex_TCD1 = 4;
        const int pconst_grdInvoiceTCD_ColIndex_Percentage = 5;
        const int pconst_grdInvoiceTCD_ColIndex_Amount = 6;
        const int pconst_grdInvoiceTCD_ColIndex_SupplierID = 7;
        const int pconst_grdInvoiceTCD_ColIndex_SupplierCode = 8;
        const int pconst_grdInvoiceTCD_ColIndex_Supplier = 9;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccountID = 10;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccountCode = 11;
        const int pconst_grdInvoiceTCD_ColIndex_GeneralLedgerAccount = 12;
        const int pconst_grdInvoiceTCD_ColIndex_CommonGroupTCDDetailID = 13;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleSoftwareSubComponentID = 14;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleID = 15;
        const int pconst_grdInvoiceTCD_ColIndex_ModuleReferenceID = 16;
        const int pconst_grdInvoiceTCD_ColIndex_Fixed = 17;
        const int pconst_grdInvoiceTCD_ColIndex_TCDTypeID = 18;
        const int pconst_grdInvoiceTCD_ColIndex_TCDBasisID = 19;
        const int pconst_grdInvoiceTCD_ColIndex_IsDocumentLevel = 20;
        const int pconst_grdInvoiceTCD_ColIndex_IsItemWise = 21;
        const int pconst_grdInvoiceTCD_ColIndex_RoundTypeID = 22;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvTransactionNo.ErrorMessage = (ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvTransactionDate.ErrorMessage = (ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvPurchasetype.ErrorMessage = (ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvsuppliercode.ErrorMessage = (ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvsuppliername.ErrorMessage = (ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvsuppliertype.ErrorMessage = (ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvOrganizationunit.ErrorMessage = (ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet) == null ? null : (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, false);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                DateTime varEffectiveFrom;
                DateTime varEffectiveTo;

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblTransactionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpTransactionDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((dtpDueDate.SelectedDate != null) && (dtpDueDate.SelectedDate <= objLogin_Information.LoginFinYearStartingDate || dtpDueDate.SelectedDate > objLogin_Information.LoginFinYearEndingDate))
                {
                    ajxmngr.Alert((ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDueDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) == 0)
                {
                    ajxmngr.Alert((ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGrossAmount);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                // account checking for purchase

                objWS_Finance = new WS_DentaSoft.WS_Finance();
                if (objWS_Finance.Check_Accountdefination_GL(Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    Convert.ToInt16(cmbPurchaseType.SelectedValue),
                    0,
                    0,
                    Convert.ToDateTime(dtpTransactionDate.SelectedDate),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == false)
                {
                    ajxmngr.Alert((ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurchaseType);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                // account checking for Supplier

                objWS_Finance = new WS_DentaSoft.WS_Finance();
                if (objWS_Finance.Check_Accountdefination_GL(Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier),
                    Convert.ToByte(cmbSuppliertype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSuppliertype.SelectedValue),
                    Convert.ToInt32(hdfsupplierid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfsupplierid.Value),
                    Convert.ToDateTime(dtpTransactionDate.SelectedDate), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
                    ) == false)
                {
                    ajxmngr.Alert((ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSuppliertype);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Search_Detail_Information_Invoice_TCD //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            objWS_General = new WS_DentaSoft.WS_General();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PP_TMiscellaneousPurchase, 0, 0, 0, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR),0);
                    Session["Common_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PP_TMiscellaneousPurchase, Convert.ToInt32(ViewState["MiscellaneousPurchaseID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR),0);
                    Session["Common_Invoice_TCD_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["Common_Invoice_TCD_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet_Invoice_TCD//Grid New Code

        private void Set_Grid_Value_From_DataSet_Invoice_TCD(bool varIsDocumentLevel, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_Invoice_TCD(varIsDocumentLevel, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdInvoiceTCD.DataSource = (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
                    grdInvoiceTCD.VirtualItemCount = (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count;

                    grdInvoiceTCD.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["MiscellaneousPurchaseID"] = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["MiscellaneousPurchaseID"].ToString();
                ViewState["ReferenceID"] = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                txtTransactionNo.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                dtpTransactionDate.SelectedDate = Convert.ToDateTime((Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                txtReferenceEntryNo.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["EntryDate"]);

                cmbPurchaseType.SelectedValue = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["PurchaseTypeID"].ToString();
                cmbPurchaseType.Enabled = false;

                hdfPayTermID.Value = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["PayTermID"].ToString();
                txtPayTermCode.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["PayTermCode"].ToString();
                txtPayTerm.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["PayTerm"].ToString();
                hdfGroupTCDID.Value = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                txtGroupTCD.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();
                txtGrossAmount.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["BaseAmount"].ToString();

                hdfsupplierid.Value = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["SupplierID"].ToString();
                txtSuppliername.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["SupplierName"].ToString();
                txtSuppliercode.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["SupplierCode"].ToString();
                txtsupplierdescription.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["Supplier"].ToString();
                cmbSuppliertype.SelectedValue = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["OneTimeRegularID"].ToString();

                hdfOrganizationUnitID.Value = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(cmbPurchaseType.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value), true);
                //cmbNumberingType.SelectedValue = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                //cmbNumberingType.Enabled = false;
                //Set_Numbering_System_ViewState();

                //txtNumberingTypeDescription.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"].ToString();
                
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;

                cmbCurrency.SelectedValue = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();

                if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
                {
                    txtExchangeRate.ReadOnly = true;
                }
                else
                {
                    txtExchangeRate.ReadOnly = false;
                }
                txtExchangeRate.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();

                Set_Grid_Value_From_DataSet_Invoice_TCD(false, false);

                if (Session["Common_Invoice_TCD_DataSet"] != null)
                {
                    objWS_General = new WS_DentaSoft.WS_General();
                    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], true);
                    txtTCDAmount.Text = objWS_General.Compute_Net_Amount((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();
                }
                else
                {
                    txtTCDAmount.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }

                txtNetAmount.Text = (Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) + Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text)).ToString();

                if (Convert.ToDateTime((Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["DueDate"]) == objLogin_Information.NullDate)
                {
                    dtpDueDate.SelectedDate = null;
                }
                else
                {
                    dtpDueDate.SelectedDate = Convert.ToDateTime((Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["DueDate"]);
                }
                txtRemark.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                //*** Screen wise changes

                lblCreatedBy.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();

                if ((objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)) && (bool)ViewState["ScreenInEditMode"] == true)
                {
                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnit.Enabled = false;
                }
                else
                {
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;
                }

                cmbNumberingType.Items.Clear();

                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                   // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TMiscellaneousPurchase, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(cmbPurchaseType.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                }
                Set_Numbering_System_ViewState();
                if (cmbNumberingType.Items.Count > 0)
                {
                    cmbNumberingType.SelectedValue = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                    txtNumberingTypeDescription.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"].ToString();
                    cmbNumberingType.Enabled = false;
                }
                Set_Value_OnChange_SupplierType();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNo);

                lblRecord.Text = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtTransactionNo.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["Transactiondate"] = dtpTransactionDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["SupplierID"] = Convert.ToInt32(hdfsupplierid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfsupplierid.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["SupplierCode"] = txtSuppliercode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["Supplier"] = txtsupplierdescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["SupplierName"] = txtSuppliername.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["PayTermID"] = Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["PayTermCode"] = txtPayTermCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["PayTerm"] = txtPayTerm.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCD.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["BaseAmount"] = Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text);

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["DueDate"] = Convert.ToDateTime(dtpDueDate.SelectedDate == null ? objLogin_Information.NullDate : dtpDueDate.SelectedDate); ;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["PP_TMiscellaneousPurchase_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }
        #endregion

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            if (cmbNumberingType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual)) || (Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue) == 0))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                rqfvTransactionNo.Enabled = true;
            }
            else
            {
                ViewState["AutomaticNumberingSystem"] = true;
                rqfvTransactionNo.Enabled = false;
            }
            Numbering_Type_Defined();
        }

        #endregion

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                if (cmbNumberingType.Items.Count == 1 && cmbNumberingType.Items[0].Text == "")
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }
#endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                ViewState["MiscellaneousPurchaseID"] = 0;
                txtTransactionNo.Text = "";
                dtpTransactionDate.SelectedDate = null;
                txtReferenceEntryNo.Text = "";
                dtpEntryDate.SelectedDate = null;

                cmbPurchaseType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbPurchaseType.Enabled = true;


                txtSuppliername.Text = "";
                txtsupplierdescription.Text = "";
                txtSuppliercode.Text = "";
                hdfsupplierid.Value = "";

                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtExchangeRate.Text = "";
                txtExchangeRate.ReadOnly = false;

                hdfPayTermID.Value = "";
                txtPayTermCode.Text = "";
                txtPayTerm.Text = "";
                hdfGroupTCDID.Value = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCD.Text = "";
                txtGrossAmount.Text = "";
                txtTCDAmount.Text = "";
                txtNetAmount.Text = "";
                dtpDueDate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;
                dtpTransactionDate.SelectedDate = null;
                txtRemark.Text = "";
                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    hdfOUCalendarStartingDate.Value = "";

                    cmbNumberingType.Items.Clear();
                    txtNumberingTypeDescription.Text = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    imgbtnOrganizationUnit.Enabled = true;
                    cmbNumberingType.Enabled = true;
                }
                else
                {
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurchaseType);
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }

                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                Set_Grid_Value_From_DataSet_Invoice_TCD(false, false);
                hdfSearchComponent.Value = "";
                cmbSuppliertype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                Set_Value_OnChange_SupplierType();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_TMiscellaneousPurchase_DataAdapter"] = null;
                Session["PP_TMiscellaneousPurchase_DataSet"] = null;

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TMiscellaneousPurchase, txtTransactionNo, txtTransactionNo.ID, imgbtnTransactionNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode, txtPayTermCode.ID, imgbtnPayTerm.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.PP_MGroupTCD, txtGroupTCDCode, txtGroupTCDCode.ID, imgbtnGroupTCDCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, txtSuppliercode, txtSuppliercode.ID, imgbtnsuppliercode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");

            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TMiscellaneousPurchase, hlnkHelp);

        }
        #endregion

        #region Set_Value_To_DateTime_Controls

        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            dtpTransactionDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpDueDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Set_Value_To_DateTime_Controls();
            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            txtExchangeRate.Text = Convert.ToString(1);
            txtExchangeRate.ReadOnly = true;
            cmbSuppliertype.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], 0, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            Set_Value_OnChange_SupplierType();

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurchaseType);
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            Set_Numbering_System_ViewState();
        }

        #endregion

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSuppliertype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPurchaseType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.PurchaseTypeAcountDefination, false, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TPurchase, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["MiscellaneousPurchaseID"] = 0;
                    Set_Operation_Button();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Fill_Combo();

                    Set_Default_Value_In_Controls();
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;

                    if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != (byte)BL_Common.Common.Enum_Auto_Common_Language.English))
                    {
                        grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = true;
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text((ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTMiscellaneousPurchase);
                    }
                    else
                    {
                        grdInvoiceTCD.Columns[pconst_grdInvoiceTCD_ColIndex_TCD1].Visible = false;
                    }

                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, true);
                    Set_Value_OnChange_SupplierType();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            objWS_General = new WS_DentaSoft.WS_General();
            string varMiscellaneousPurchaseTransactionNumber;
            int varMiscellaneousPurchaseID = 0;
            int varMiscellaneousPurchaseReferenceID = 0;
            int varError_Number = 0;

            if (Page.IsValid)
            {
                if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                        try
                        {
                            //$$$ If Screen is in edit mode then update record
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                                //*** Screen wise changes for parameters

                                varError_Number = objWS_ProductionPlanning.PP_TMiscellaneousPurchase_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_TMiscellaneousPurchase, Convert.ToInt32(ViewState["MiscellaneousPurchaseID"]), Convert.ToInt32(ViewState["ReferenceID"]), txtTransactionNo.Text, Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToInt32(cmbPurchaseType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPurchaseType.SelectedValue), Convert.ToByte(cmbSuppliertype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSuppliertype.SelectedValue), Convert.ToInt32(hdfsupplierid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfsupplierid.Value), txtSuppliername.Text, Convert.ToDateTime(dtpDueDate.SelectedDate == null ? objLogin_Information.NullDate : dtpDueDate.SelectedDate), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text), Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value), Convert.ToInt32((Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString()), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDecimal(txtGrossAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text.Trim()), Convert.ToDecimal(txtTCDAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text.Trim()), Convert.ToDecimal(txtNetAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text.Trim()), txtRemark.Text, objLogin_Information.LoginUserID, (Session["Common_Invoice_TCD_DataSet"] as DataSet), Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]));

                                //$$$ If update into database is sucessful
                                if (varError_Number == 0)
                                {
                                    //$$$ If insert into dataset is sucessful
                                    if (Update_Into_DataSet() == true)
                                    {
                                        Set_Control_Value_From_DataSet();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    //$$$ If update into dataset is not sucessful
                                    else
                                    {
                                        Clear_Page_Control();
                                        Set_Operation_Button();
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                    }
                                }
                                //$$$ If update into database is not sucessful
                                else
                                {
                                    //$$$ If Unique Key Violation 
                                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                    }
                                    else if (varError_Number == BL_Common.Common.Account_Not_Defined_Violation)
                                    {
                                        ajxmngr.Alert((ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }
                                    //$$$ If Other than Unique Key Violation 
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                }
                            }

                            //$$$ If Screen is in insert mode then insert record
                            else
                            {
                                //*** Screen wise changes for parameters         

                                varError_Number = objWS_ProductionPlanning.PP_TMiscellaneousPurchase_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_TMiscellaneousPurchase, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginReferenceID, objLogin_Information.LoginLanguageID, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), txtTransactionNo.Text, Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToInt32(cmbPurchaseType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPurchaseType.SelectedValue), Convert.ToByte(cmbSuppliertype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSuppliertype.SelectedValue), Convert.ToInt32(hdfsupplierid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfsupplierid.Value), txtSuppliername.Text, Convert.ToDateTime(dtpDueDate.SelectedDate == null ? objLogin_Information.NullDate : dtpDueDate.SelectedDate), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToDecimal(txtExchangeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExchangeRate.Text), Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), Convert.ToDecimal(txtGrossAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text.Trim()), Convert.ToDecimal(txtTCDAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text.Trim()), Convert.ToDecimal(txtNetAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text.Trim()), txtRemark.Text, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (Session["Common_Invoice_TCD_DataSet"] as DataSet), out varMiscellaneousPurchaseTransactionNumber, out varMiscellaneousPurchaseID, out varMiscellaneousPurchaseReferenceID);
                                //$$$ If insert into database is sucessful

                                if (varError_Number == 0)
                                {
                                    Clear_Page_Control(true);
                                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varMiscellaneousPurchaseTransactionNumber;
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varMiscellaneousPurchaseTransactionNumber;
                               
                                }
                                //$$$ If insert into database is not sucessful
                                else
                                {
                                    //$$$ If Unique Key Violation 
                                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                    }
                                    else if (varError_Number == BL_Common.Common.Account_Not_Defined_Violation)
                                    {
                                        ajxmngr.Alert((ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }
                                    //$$$ If Other than Unique Key Violation 
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                    }
                                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                                    {
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurchaseType);
                                    }
                                    else
                                    {
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }
                                }
                            }
                        }
                        catch
                        {
                            //$$$ If Screen is in edit mode
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNo);
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                            //$$$ If Screen is in insert mode
                            else
                            {
                                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurchaseType);
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                }
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            }
                        }
                        finally
                        {
                            objWS_ProductionPlanning = null;
                        }
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_TMiscellaneousPurchase_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TMiscellaneousPurchase, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, 0, objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, txtTransactionNo.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, "", objLogin_Information.NullDate, 0, 0, 0, "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_TMiscellaneousPurchase_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TMiscellaneousPurchase, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, txtTransactionNo.Text, Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToInt32(cmbPurchaseType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPurchaseType.SelectedValue), Convert.ToByte(cmbSuppliertype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSuppliertype.SelectedValue), Convert.ToInt32(hdfsupplierid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfsupplierid.Value), txtSuppliername.Text, Convert.ToDateTime(dtpDueDate.SelectedDate == null ? objLogin_Information.NullDate : dtpDueDate.SelectedDate), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value), Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value), txtRemark.Text, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_TMiscellaneousPurchase_DataSet"] = Sql_MyDataSet;
                    Session["PP_TMiscellaneousPurchase_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurchaseType);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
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
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet);
                    int varTotalCount = (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows.Count;
                    int varDeletedMiscellaneousPurchaseID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[(int)ViewState["DataSet_RowCounter"]]["MiscellaneousPurchaseID"]);
                    int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"]);

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_TMiscellaneousPurchase_Delete(varDeletedMiscellaneousPurchaseID, varDeletedReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["PP_TMiscellaneousPurchase_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet();
                                Set_Navigate_Button();
                            }
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNo);
                    }
                }
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["PP_TMiscellaneousPurchase_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_TMiscellaneousPurchase_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_TMiscellaneousPurchase_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TMiscellaneousPurchase].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;

            }
        }
        protected void cmbNumberingType_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {

            if (cmbNumberingType.Items.Count > 0)
            {
                txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSuppliertype);
                }
                else
                {
                    if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNo);
                    }
                }
            }
        }
        protected void cmbSuppliertype_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            Set_Value_OnChange_SupplierType();
            if (cmbSuppliertype.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSuppliercode);
            }
            else if (cmbSuppliertype.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSuppliername);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSuppliertype);
            }
        }

        private void Set_Value_OnChange_SupplierType()
        {
            if (cmbSuppliertype.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Auto_Common_Onetimeregular.One_Time))
            {
                txtSuppliername.Enabled = true;
                txtSuppliercode.Enabled = false;
                imgbtnsuppliercode.Enabled = false;
                rqfvsuppliercode.Enabled = false;
                rqfvsuppliername.Enabled = true;
                txtsupplierdescription.Text = "";
                txtSuppliercode.Text = "";
                hdfsupplierid.Value = "";
                lblsuppliercode.Font.Bold = false;
                lblsuppliername.Font.Bold = true;
            }
            else if (cmbSuppliertype.SelectedValue == Convert.ToString((byte)BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, txtSuppliercode, txtSuppliercode.ID, imgbtnsuppliercode.ID, "", 0, "");
                txtSuppliername.Enabled = false;
                txtSuppliercode.Enabled = true;
                imgbtnsuppliercode.Enabled = true;
                rqfvsuppliername.Enabled = false;
                rqfvsuppliercode.Enabled = true;
                txtSuppliername.Text = "";
                lblsuppliercode.Font.Bold = true;
                lblsuppliername.Font.Bold = false;
            }
            else
            {
                txtSuppliername.Text = "";
                txtsupplierdescription.Text = "";
                txtSuppliercode.Text = "";
                hdfsupplierid.Value = "";
                imgbtnsuppliercode.Enabled = false;
                rqfvsuppliername.Enabled = false;
                rqfvsuppliercode.Enabled = false;
                lblsuppliercode.Font.Bold = false;
                lblsuppliername.Font.Bold = false;
            }
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (hdfOrganizationUnitID.Value != "")
            {
                if (Convert.ToInt16(cmbPurchaseType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPurchaseType.SelectedValue) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(cmbPurchaseType.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value), true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    }
                    else
                    {
                        txtNumberingTypeDescription.Text = "";
                    }
                    Set_Numbering_System_ViewState();
                    if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSuppliertype);
                    }
                    else
                    {
                        if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNo);
                        }
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurchaseType);
                    cmbNumberingType.Items.Clear();
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void cmbPurchaseType_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                if (Convert.ToInt16(cmbPurchaseType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPurchaseType.SelectedValue) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(cmbPurchaseType.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value), true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    }
                    else
                    {
                        txtNumberingTypeDescription.Text = "";
                    }
                    Set_Numbering_System_ViewState();
                    if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                    {
                        if (dtpTransactionDate.SelectedDate != null && dtpEntryDate.SelectedDate != null)
                        {
                            if (Convert.ToByte(cmbSuppliertype.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSuppliercode);
                            }
                            else if (Convert.ToByte(cmbSuppliertype.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_Common_Onetimeregular.One_Time)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSuppliername);
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSuppliertype);
                            }
                        }
                        else
                        {
                            if (dtpTransactionDate.SelectedDate == null)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                            }
                        }
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNo);
                    }
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurchaseType);
                }
            }
            else
            {
                cmbNumberingType.Items.Clear();
                ajxmngr.Alert((ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtTransactionNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TMiscellaneousPurchase, txtTransactionNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTransactionNo.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtTransactionNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTransactionNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TMiscellaneousPurchase, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtTransactionNo.Text.Trim(), "", 0, 0, 0, 0);

            if (My_DataRow["ID"].ToString() != "")
            {
                txtTransactionNo.Text = My_DataRow["TransactionNumber"].ToString();
                dtpTransactionDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                if (dtpTransactionDate.SelectedDate != null && dtpEntryDate.SelectedDate != null)
                {
                    if (Convert.ToByte(cmbSuppliertype.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSuppliercode);
                    }
                    else if (Convert.ToByte(cmbSuppliertype.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_Common_Onetimeregular.One_Time)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSuppliername);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSuppliertype);
                    }
                }
                else
                {
                    if (dtpTransactionDate.SelectedDate == null)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    }
                }
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtPayTermCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayTermCode.ID, out My_DataRow);
            hdfPayTermID.Value = My_DataRow["ID"].ToString();
            txtPayTermCode.Text = My_DataRow["Code"].ToString();
            txtPayTerm.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (hdfPayTermID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
            }
        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32(e.Value) == objLogin_Information.LocalCurrencyID)
            {
                txtExchangeRate.Text = "1";
                txtExchangeRate.ReadOnly = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                txtExchangeRate.Text = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToByte(objLogin_Information.LocalCurrencyID)));
                txtExchangeRate.ReadOnly = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExchangeRate);
            }

        }

        protected void txtGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow);
            hdfGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtGroupTCDCode.Text = My_DataRow["Code"].ToString();
            txtGroupTCD.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGrossAmount);
                Set_Invoice_TCD();
                txtNetAmount.Text = (Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) + Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text)).ToString();
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                Set_Grid_Value_From_DataSet_Invoice_TCD(true, true);
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                txtTCDAmount.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNetAmount.Text = txtGrossAmount.Text;
                grdInvoiceTCD.Rebind();
            }

        }

        protected void txtSuppliercode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_QuickSearch, txtSuppliercode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSuppliercode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtSuppliercode.Text.Trim(), true, false);
                hdfsupplierid.Value = My_DataRow["ID"].ToString();
                txtSuppliercode.Text = My_DataRow["Code"].ToString();
                txtsupplierdescription.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;

                if (hdfsupplierid.Value != "")
                {
                    if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSuppliercode);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TMiscellaneousPurchase_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtGeneralLedgerAccount_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_GeneralLedgerAccountCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            if ((varGridEditableItem[pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInvoiceTCD_Remark].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtSupplier_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_SupplierCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            if ((varGridEditableItem[pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtPercent_TextChanged(object sender, EventArgs e)
        {
            Update_Into_Detail_DataSet();
            if (txtGrossAmount.Text != "")
            {
                objWS_General = new WS_DentaSoft.WS_General();
                objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], true);
               // txtTCDAmount.Text = objWS_General.Compute_Net_Amount((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();
               // txtNetAmount.Text = (Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) + objWS_General.Compute_Net_Amount((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information])).ToString();
            }
            txtNetAmount.Text = (Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) + Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text)).ToString();
            grdInvoiceTCD.Rebind();
        }

        protected void txtAmount_TextChanged(object sender, EventArgs e)
        {
            Update_Into_Detail_DataSet();
            if (txtGrossAmount.Text != "")
            {
                objWS_General = new WS_DentaSoft.WS_General();
                objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information],true);
               // txtTCDAmount.Text = objWS_General.Compute_Net_Amount((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();
               // txtNetAmount.Text = (Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) + objWS_General.Compute_Net_Amount((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information])).ToString();
            }
            txtNetAmount.Text = (Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) + Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text)).ToString();
            grdInvoiceTCD.Rebind();
        }

        protected void imgbtnsuppliercode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSuppliercode_TextChanged(sender, e);
        }

        protected void imgbtnTransactionNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTransactionNo_TextChanged(sender, e);
        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }
        protected void imgbtnPayTerm_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPayTermCode_TextChanged(sender, e);
        }
        protected void imgbtnGroupTCDCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCDCode_TextChanged(sender, e);
        }

        protected void grdInvoiceTCD_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceTCD.DataSource = (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information];
            }
        }

        protected void txtBaseAmount_TextChanged(object sender, EventArgs e)
        {
            Update_Into_Detail_DataSet();
            if (txtGrossAmount.Text != "")
            {
                objWS_General = new WS_DentaSoft.WS_General();
                objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
               // txtTCDAmount.Text = objWS_General.Compute_Net_Amount((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();
               // txtNetAmount.Text = (Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) + objWS_General.Compute_Net_Amount((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information])).ToString();
            }
            txtNetAmount.Text = (Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) + Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text)).ToString();
            grdInvoiceTCD.Rebind();
        }

        protected void grdInvoiceTCD_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column_Invoice_TCD"]) == true)
            {
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    if ((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Fixed].Controls[0] as CheckBox).Checked == false)
                    {
                        grdInvoiceTCD.Items[i].Edit = true;
                    }
                }
                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = false;
                grdInvoiceTCD.Rebind();
            }
        }
        protected void grdInvoiceTCD_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalAmount = 0;
            if ((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Count > 0)
            {
                foreach (DataRow row in (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows)
                {
                    if (Convert.ToByte(row[pconst_grdInvoiceTCD_TCDTypeID]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDouble(row[pconst_grdInvoiceTCD_Amount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : row[pconst_grdInvoiceTCD_Amount].ToString());
                    }
                }
                txtTCDAmount.Text = varTotalAmount.ToString();
                
                if (e.Column.UniqueName == pconst_grdInvoiceTCD_Amount)
                {
                    e.Result = varTotalAmount;


                }

            }
        }

        protected void grdInvoiceTCD_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInvoiceTCD, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInvoiceTCD, e);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                if (Convert.ToByte((item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Percentage)
                {
                    (item[pconst_grdInvoiceTCD_Amount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdInvoiceTCD_Amount].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                }
                if (Convert.ToByte((item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdInvoiceTCD_TCDBasisID].Controls[0] as RadNumericTextBox).Text) == (byte)BL_Common.Common.Enum_Auto_fi_acc_tcdbasis.Flat)
                {
                    (item[pconst_grdInvoiceTCD_Percentage].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdInvoiceTCD_Percentage].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                }

                (item[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            }
        }

        protected void grdInvoiceTCD_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdInvoiceTCD_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Percentage].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtPercent_TextChanged);

                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Amount].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtAmount_TextChanged);

                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralLedgerAccount_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInvoiceTCD.ID);

                if (objLogin_Information.MultiLanguageSupported == false)
                {
                    ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).TextChanged += new EventHandler(txtSupplier_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_Supplier.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInvoiceTCD.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSupplier_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, ((e.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInvoiceTCD_SupplierCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInvoiceTCD.ID);
                }
            }
        }

        protected void dtpTransactionDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            Set_Invoice_TCD();
        }

        private void Set_Invoice_TCD()
        {
            if (Session["Common_Invoice_TCD_DataSet"] != null)
            {
                if (hdfGroupTCDID.Value == "" || dtpTransactionDate.SelectedDate == null)
                {
                    (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows.Clear();
                    (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].AcceptChanges();
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                }
                Update_Into_Detail_DataSet();
                if (txtGrossAmount.Text != "")
                {
                    objWS_General = new WS_DentaSoft.WS_General();
                    objWS_General.Calculate_Grid_Percentage_Amount(Convert.ToDecimal(txtGrossAmount.Text), 0, (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_Slab_Information], (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_OtherTCD_Information], false);
                    txtTCDAmount.Text = objWS_General.Compute_Net_Amount((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information]).ToString();
                    txtNetAmount.Text = (Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) + Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text)).ToString();
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Invoice_TCD(true, false);
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                    txtTCDAmount.Text = "";
                    txtNetAmount.Text = "";
                }
                grdInvoiceTCD.Rebind();
            }
        }

        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            try
            {
                for (int i = 0; i < grdInvoiceTCD.Items.Count; i++)
                {
                    if (grdInvoiceTCD.Items[i].IsInEditMode == true)
                    {
                        if (Convert.ToInt32((Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_TCDID]) == Convert.ToInt32((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_TCDID].Controls[0] as RadNumericTextBox).Text))
                        {
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Percentage] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Percentage].Controls[0] as RadNumericTextBox).Text;
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Amount] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Amount].Controls[0] as RadNumericTextBox).Text;
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_CommonGroupTCDDetailID] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_CommonGroupTCDDetailID].Controls[0] as RadNumericTextBox).Text;
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierID] = Convert.ToInt32((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text);
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_SupplierCode] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox).Text;
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_Supplier] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox).Text;
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_GeneralLedgerAccountID] = Convert.ToInt32((grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text);
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_GeneralLedgerAccountCode] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox).Text;
                            (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].Rows[i][pconst_grdInvoiceTCD_GeneralLedgerAccount] = (grdInvoiceTCD.Items[i][pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox).Text;
                        }
                    }
                }
                (Session["Common_Invoice_TCD_DataSet"] as DataSet).Tables[pconstDataSet_Table_Invoice_TCD_Information].AcceptChanges();
                (Session["Common_Invoice_TCD_DataSet"] as DataSet).AcceptChanges();
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return returnVal;
        }

        #endregion

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtSupplier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtSupplier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];

                    txtGeneralLedgerAccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                }
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                        
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TMiscellaneousPurchase);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPayTermCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPayTermID);
                                            varControlArrayList.Add(txtPayTermCode);
                                            varControlArrayList.Add(txtPayTerm);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfPayTermID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                                    {
                                        if (varSearchComponent[2].ToString() == txtGroupTCDCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGroupTCDID);
                                            varControlArrayList.Add(txtGroupTCDCode);
                                            varControlArrayList.Add(txtGroupTCD);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfGroupTCDID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGrossAmount);
                                                Set_Invoice_TCD();
                                                txtNetAmount.Text = (Convert.ToDecimal(txtGrossAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGrossAmount.Text) + Convert.ToDecimal(txtTCDAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTCDAmount.Text)).ToString();
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                                Set_Grid_Value_From_DataSet_Invoice_TCD(true, true);
                                                ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;
                                                txtTCDAmount.Text = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                                txtNetAmount.Text = txtGrossAmount.Text;
                                                grdInvoiceTCD.Rebind();
                                            }
                                        }
                                    }
                                    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TMiscellaneousPurchase:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtTransactionNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtTransactionNo);
                                            varControlArrayList.Add(dtpTransactionDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                            if (txtTransactionNo.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNo);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_QuickSearch:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            
                                            if (varSearchComponent_Grid[2] == grdInvoiceTCD.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdInvoiceTCD_SupplierCode)
                                                {
                                                    varControlArrayList.Add(grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add(grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add(grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if ((grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_SupplierID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_SupplierCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_Supplier].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdInvoiceTCD_Row"] = null;
                                            }
                                        }
                                        else
                                        {
                                            if (varSearchComponent[2].ToString() == txtSuppliercode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfsupplierid);
                                                varControlArrayList.Add(txtSuppliercode);
                                                varControlArrayList.Add(txtsupplierdescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfsupplierid.Value != "")
                                                {
                                                    if (Convert.ToByte(cmbCurrency.SelectedValue) == objLogin_Information.LocalCurrencyID)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                                                    }
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSuppliercode);
                                                }
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                if (Convert.ToInt16(cmbPurchaseType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPurchaseType.SelectedValue) != 0)
                                                {
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(cmbPurchaseType.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value), true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    }
                                                    else
                                                    {
                                                        txtNumberingTypeDescription.Text = "";
                                                    }
                                                    Set_Numbering_System_ViewState();
                                                    if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSuppliertype);
                                                    }
                                                    else
                                                    {
                                                        if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNo);
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurchaseType);
                                                    cmbNumberingType.Items.Clear();
                                                }
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount:
                                    {
                                        if (varSearchComponent_Grid[2] == grdInvoiceTCD.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdInvoiceTCD_GeneralLedgerAccountCode)
                                            {
                                                varControlArrayList.Add(grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add(grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                varControlArrayList.Add(grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_GeneralLedgerAccount].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if ((grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_Remark].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdInvoiceTCD.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdInvoiceTCD_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                }
                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdInvoiceTCD_Row"] = null;
                                        }
                                    }
                                    break;
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                        hdfSearchComponent.Value = "";
                    }
                    break;
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
    }
}
