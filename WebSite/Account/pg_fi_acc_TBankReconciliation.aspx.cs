using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;
using System.Collections;
using AjaxControlToolkit;
using System.Data.OleDb;

namespace DentaSoft.Account
{
    public partial class pg_fi_acc_TBankReconciliation : System.Web.UI.Page
    {

        #region Varibles_Declaration

        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;

        const byte pconstDataSet_Table_TBankReconcilition = 0;
        const byte pconstDataSet_Table_FI_ACC_TBankReconcilition_Detail = 0;

        const string pconst_grdBankReconcilition_Select = "Select";
        const string pconst_grdBankReconcilition_BankReconciliationDetailID = "BankReconciliationDetailID";
        const string pconst_grdBankReconcilition_ReferenceID = "ReferenceID";
        const string pconst_grdBankReconcilition_BankReconciliationID = "BankReconciliationID";
        const string pconst_grdBankReconcilition_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdBankReconcilition_RefDocID = "RefDocID";
        const string pconst_grdBankReconcilition_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdBankReconcilition_RefDocSoftwareSubComponent = "RefDocSoftwareSubComponent";
        const string pconst_grdBankReconcilition_RefDocDate = "RefDocDate";
        const string pconst_grdBankReconcilition_RefDocNo = "RefDocNo";
        const string pconst_grdBankReconcilition_Description = "Description";
        const string pconst_grdBankReconcilition_ReceiptRoute = "ReceiptRoute";
        const string pconst_grdBankReconcilition_Instrumentno = "Instrumentno";
        const string pconst_grdBankReconcilition_InstrumentDate = "InstrumentDate";
        const string pconst_grdBankReconcilition_Credit = "CreditAmount";
        const string pconst_grdBankReconcilition_Debit = "DebitAmount";
        const string pconst_grdBankReconcilition_Bankdate = "Bankdate";
        const string pconst_grdBankReconcilition_Day = "Day";
        const string pconst_grdBankReconcilition_Month = "Month";
        const string pconst_grdBankReconcilition_Year = "Year";
        const string pconst_grdBankReconcilition_Remark = "Remark";
        const string pconst_grdBankReconcilition_Remark1 = "Remark1";
        const string pconst_grdBankReconcilition_Createdby = "Createdby";
        const string pconst_grdBankReconcilition_CreationDate = "CreationDate";
        const string pconst_grdBankReconcilition_ModifyBy = "ModifyBy";
        const string pconst_grdBankReconcilition_ModificationDate = "ModificationDate";
        const string pconst_grdBankReconcilition_Reconcilled = "Reconcilled";

        const string pconst_grdBankReconcilition_Bankdate_TextBoxID = "txtBankDate";
        const string pconst_grdBankReconcilition_Bankdate_CalendarID = "calBankDate";




        const int pconst_grdBankReconcilition_ColIndex_Select = 0;
        const int pconst_grdBankReconcilition_ColIndex_BankReconciliationDetailID = 1;
        const int pconst_grdBankReconcilition_ColIndex_ReferenceID = 2;
        const int pconst_grdBankReconcilition_ColIndex_BankReconciliationID = 3;
        const int pconst_grdBankReconcilition_ColIndex_RefDocSoftwareSubComponentID = 4;
        const int pconst_grdBankReconcilition_ColIndex_RefDocID = 5;
        const int pconst_grdBankReconcilition_ColIndex_RefDocSoftwareSubComponent = 6;
        const int pconst_grdBankReconcilition_ColIndex_RefDocReferenceID = 7;
        const int pconst_grdBankReconcilition_ColIndex_RefDocDate = 8;
        const int pconst_grdBankReconcilition_ColIndex_RefDocNo = 9;
        const int pconst_grdBankReconcilition_ColIndex_Description = 10;
        const int pconst_grdBankReconcilition_ColIndex_ReceiptRoute = 11;
        const int pconst_grdBankReconcilition_ColIndex_InstrumentNo = 12;
        const int pconst_grdBankReconcilition_ColIndex_InstrumentDate = 13;
        const int pconst_grdBankReconcilition_ColIndex_DebitAmount = 14;
        const int pconst_grdBankReconcilition_ColIndex_CreditAmount = 15;
        const int pconst_grdBankReconcilition_ColIndex_BankDate = 16;
        const int pconst_grdBankReconcilition_ColIndex_Day = 17;
        const int pconst_grdBankReconcilition_ColIndex_Month = 18;
        const int pconst_grdBankReconcilition_ColIndex_Year = 19;
        const int pconst_grdBankReconcilition_ColIndex_Remark = 20;
        const int pconst_grdBankReconcilition_ColIndex_Remark1 = 21;
        const int pconst_grdBankReconcilition_ColIndex_Reconcilled = 22;
        const int pconst_grdBankReconcilition_ColIndex_Createdby = 23;
        const int pconst_grdBankReconcilition_ColIndex_CreationDate = 24;
        const int pconst_grdBankReconcilition_ColIndex_ModifyBy = 25;
        const int pconst_grdBankReconcilition_ColIndex_ModificationDate = 26;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvOrganizationUnit.ErrorMessage = (ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvTransactionNumber.ErrorMessage = (ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvTransactionDate.ErrorMessage = (ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnit);
                throw ex;
            }
        }

        #endregion

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_bankreconciliation_banktype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOption, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_bankreconciliation_option, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceiptRoute, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
        }

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["FI_ACC_TBankReconcilition_DataSet"] == null ? null : (ViewState["FI_ACC_TBankReconcilition_DataSet"] as DataSet).Tables[pconstDataSet_Table_TBankReconcilition]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnit);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                Set_Navigate_Button();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnit);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = varRowCounter;

                ////*** Screen wise changes
                ViewState["BankReconciliationID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["BankReconciliationID"].ToString();
                hdfTransactionNumberID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["BankReconciliationID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                hdfRefrenceID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                //*** Screen wise changes


                hdfOrganizationUnitID.Value = (Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"]).ToString();
                txtOrganizationUnitCode.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"]).ToString();
                txtOrganizationUnit.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["OrganizationUnit"]).ToString();

                cmbNumberingType.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["NumberingsystemID"]).ToString();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                txtTransactionNumber.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["Transactionnumber"]).ToString();
                dtpTransactionDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                //Set_Calendar_Property(dtpTransactionDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["Transactiondate"]));
                dtpOperationalDate.Value = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToString();
                txtReferenceEntryNumber.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"]).ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //Set_Calendar_Property(dtpEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["EntryDate"]));
                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                btnGetData.Enabled = false;
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation)] = null;


                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["BankReconciliationID"]), false, false);
                btnAccountEffect.Visible = false;

                ViewState["Set_Edit_Delete_Column"] = true;
                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows.Count.ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varBudgetAccountDefinationID, bool varFromClearScreen, bool varGetDetail)
        {
            try
            {
                if (Search_Detail_Information(varBudgetAccountDefinationID, varFromClearScreen, varGetDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdBankReconcilition.VirtualItemCount = (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Rows.Count;
                    grdBankReconcilition.CurrentPageIndex = 0;
                    grdBankReconcilition.DataSource = (DataSet)ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"];
                    grdBankReconcilition.DataBind();
                    ViewState["BankReconcilition_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnit);
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varBankReconcilitionID, bool varFromClearScreen, bool varGetDetail)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varFromClearScreen == true && varBankReconcilitionID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdBankReconcilition);
                    ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                    ViewState["FI_ACC_TBankReconcilition_Detail_Dataset_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromClearScreen == false && varBankReconcilitionID == 0)
                {
                    (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["FI_ACC_TBankReconcilition_Detail_Dataset_Original"] = (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    ////Grid New Code
                    ////*** Screen wise changes for parameter
                    //SQL_MyDataSet_Detail_Information = objWS_Account.FI_ACC_TBankReconciliation_Search_Detail_Information(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfRefrenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefrenceID.Value), varBankReconcilitionID, 0, 0, 0, 0,  objLogin_Information.NullDate,  objLogin_Information.NullDate, false);

                    //ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                    //ViewState["FI_ACC_TBankReconcilition_Detail_Dataset_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                    //objWS_Account = new WS_MetaCube.WS_Account();
                    //DataRow[] dr;
                    //dr = (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Select("RefDocSoftwaresubcomponentID =" + cmbRefDocType.SelectedValue);

                    if (varGetDetail == false && (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet) != null)
                    {
                        (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                        ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] = null;
                    }
                    //Grid New Code
                    //*** Screen wise changes for parameter
                    returnVal = objWS_Account.FI_ACC_TBankReconciliation_Search_Detail_Information(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(hdfRefrenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefrenceID.Value), varBankReconcilitionID, varBankReconcilitionID, 0, 0, 0, 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate,
                         objLogin_Information.NullDate, objLogin_Information.NullDate,
                        false,
                        Convert.ToInt32(cmbReceiptRoute.SelectedValue == "" ? "0" : cmbReceiptRoute.SelectedValue),


                        (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] == null ? null : (varBankReconcilitionID != 0 ? null : (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet))),
                        txtRefNumber.Text.Trim(),
                        Convert.ToDateTime(dtpRefdate.SelectedDate == null ? objLogin_Information.NullDate : dtpRefdate.SelectedDate),
                        Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text),
                        txtInstrumentNumber.Text.Trim(), null, false,
                        out SQL_MyDataSet_Detail_Information,
                        out SQL_MyDataAdapter);

                    ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert("No record Found.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetData);

                    }

                    //if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //{
                    //    if (varGetDetail == true)
                    //    {
                    //        (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                    //    }
                    //    else
                    //    {
                    //        ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                    //    }
                    //}
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)ViewState["FI_ACC_TBankReconcilition_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["StatusID"] = ViewState["StatusID"].ToString();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = cmbNumberingType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingTypeDescription.Text;
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtTransactionNumber.Text;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["Transactiondate"] = dtpTransactionDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNumber.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["FI_ACC_TBankReconcilition_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
            return varReturnVal;
        }

        #endregion


        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_DataSet_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"];
            SQL_MyDataSet_Detail_DataSet_Information = (DataSet)ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_Account = new WS_DentaSoft.WS_Account();
            try
            {
                //if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //$$ Check Privileges
                //if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //$$ Check Privileges

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0], pconst_grdBankReconcilition_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankReconcilition);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    try
                    {


                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_Select]) == true)
                        {
                            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_Bankdate] == System.DBNull.Value)
                            //if (Convert.ToDateTime((grdBankReconcilition.Items[(grdBankReconcilition.PageSize * grdBankReconcilition.CurrentPageIndex) + i][pconst_grdBankReconcilition_Bankdate].Controls[0] as RadDatePicker).SelectedDate) == objLogin_Information.NullDate)
                            {
                                ajxmngr.Alert((ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString() + ", Transaction No. " + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_RefDocNo].ToString());
                                //  BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdBankReconcilition, i, pconst_grdBankReconcilition_Bankdate, false);
                                // ViewState["BankReconcilition_Edit_Row"] = true;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if ((Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_Bankdate]) > objLogin_Information.ServerDate.Date))
                            //if (Convert.ToDateTime((grdBankReconcilition.Items[(grdBankReconcilition.PageSize * grdBankReconcilition.CurrentPageIndex) + i][pconst_grdBankReconcilition_Bankdate].Controls[0] as RadDatePicker).SelectedDate) > objLogin_Information.ServerDate.Date)
                            {
                                ajxmngr.Alert("Bank Date can't be future date" + ", Transaction No. " + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_RefDocNo].ToString());
                                // BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdBankReconcilition, i, pconst_grdBankReconcilition_Bankdate, false);
                                //ViewState["BankReconcilition_Edit_Row"] = true;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_InstrumentDate].ToString() != "" && Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_Bankdate]) < Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_InstrumentDate]))
                            {
                                ajxmngr.Alert((ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString() + ", Transaction No. " + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_RefDocNo].ToString());
                                //BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdBankReconcilition, i, pconst_grdBankReconcilition_Bankdate, false);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if ((Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_Bankdate]) < Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_RefDocDate])))
                            {
                                ajxmngr.Alert("Bank Date can't be less than Transaction  date" + ", Transaction No. " + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_RefDocNo].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if ((bool)ViewState["ScreenInEditMode"] == false)
                            {
                                string varErrormessage = "";
                                //if (Convert.ToBoolean(objWS_Account.FI_ACC_TBankReconciliation_SavingValidationDetail(
                                //    Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_RefDocSoftwareSubComponentID]),
                                //    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_RefDocID]),
                                //    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_RefDocReferenceID]),
                                //    Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))) == true)
                                varErrormessage = (objWS_Account.FI_ACC_TBankReconciliation_SavingValidationDetail(
                                   Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_RefDocSoftwareSubComponentID]),
                                   Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_RefDocID]),
                                   Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_RefDocReferenceID]),
                                   Convert.ToByte(BL_Common.Common.Enum_SituationID.Two)));
                                if (varErrormessage != "")
                                {
                                    ajxmngr.Alert("Bank Reconciliation already done for this transaction no. " + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_RefDocNo]);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
              

                objWS_Account = new WS_DentaSoft.WS_Account();
                int varReturnValue = 0;

                varReturnValue = objWS_Account.FI_ACC_TBankReconciliation_SavingValidations(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                switch (varReturnValue)
                {
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven:
                        {
                            ajxmngr.Alert((ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnit);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                }


                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }

            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                ////*** Screen wise changes


                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                txtTransactionNumber.Text = "";
                txtReferenceEntryNumber.Text = "";
                dtpTransactionDate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;
                dtpTransactionFrom.SelectedDate = null;
                dtpTransactionTo.SelectedDate = null;

                txtRemark.Text = "";
                txtBankCode.Text = "";
                txtBank.Text = "";
                cmbType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbOption.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfBankID.Value = "";
                hdfCashID.Value = "";
                hdfEffectiveFrom.Value = "";
                hdfEffectiveTo.Value = "";
                txtFinancialYear.Text = "";
                txtFinancialYearDescription.Text = "";
                dtpEffectivefrom.SelectedDate = null;
                dtpEffectiveto.SelectedDate = null;
                dtpFromDate.SelectedDate = null;
                dtpToDate.SelectedDate = null;

                //Set_Calendar_Property(dtpTransactionDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpEntryDate, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpEffectivefrom, objLogin_Information.ServerDate);
                //Set_Calendar_Property(dtpEffectiveto, objLogin_Information.ServerDate);
                btnAccountEffect.Visible = false;
                txtRefNumber.Text = "";
                dtpRefdate.SelectedDate = null;
                txtNetAmount.Text = "";
                txtInstrumentNumber.Text = "";
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";

                lblBankBalance.Text = "";
                lblBookBalance.Text = "";

                btnGetData.Enabled = true;

                lblBankBalance.Text = "";
                lblBookBalance.Text = "";


                lblRecord.Text = "";
                txtRecord.Text = "";
                ViewState["BankReconciliationID"] = 0;
                dtpSelectAll.SelectedDate = null;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation)] = null;

                Session["FI_acc_TBankReconcilition_DataAdapter"] = null;
                ViewState["FI_ACC_TBankReconcilition_DataSet"] = null;
                ViewState["ScreenInEditMode"] = false;
                ViewState["Detail_Info_Changed"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["BankReconciliationID"]), false, false);
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls(true);
                }
                else
                {
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                }

                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;

                    cmbNumberingType.Items.Clear();
                    txtNumberingTypeDescription.Text = "";

                    cmbNumberingType.Enabled = true;

                }


                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.                
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Value_To_DateTime_Controls

        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpTransactionDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEffectiveto.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            dtpFromDate.SelectedDate = new DateTime(objLogin_Information.ServerDate.Year, objLogin_Information.ServerDate.Month, 1);
            dtpToDate.SelectedDate = objLogin_Information.ServerDate;
            //dtpTransactionFrom.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).AddDays(-30);
            //dtpTransactionTo.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            //Set_Calendar_Property(dtpTransactionDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(dtpEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(dtpEffectiveto, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
        }

        #endregion

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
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

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Set_Focus_To_Next_Control(cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblTransactionNumber.Font.Bold = true;
                lblTransactionNumber.Font.Italic = true;
                rqfvTransactionNumber.Enabled = true;
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblTransactionNumber.Font.Bold = false;
                lblTransactionNumber.Font.Italic = false;
                rqfvTransactionNumber.Enabled = false;
            }
            Set_Focus_To_Next_Control(cmbNumberingType);
        }

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingType.SelectedValue != "")
            {
                Set_Numbering_System_ViewState();
            }
        }

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtOrganizationUnitCode || sender == imgbtnOrganizationUnit)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtTransactionNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                }
                else if (dtpTransactionDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                }

                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (txtBankCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (cmbType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
                }
                else if (cmbOption.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOption);
                }
                else if (txtFinancialYear.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFinancialYear);
                }
                else if (dtpEffectivefrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectivefrom);
                }
                else if (dtpEffectiveto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectivefrom);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetData);
                }
            }
            else if (sender == cmbNumberingType)
            {
                if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingType.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtTransactionNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                }
                else if (dtpTransactionDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                }

                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (txtBankCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (cmbType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
                }
                else if (cmbOption.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOption);
                }
                else if (txtFinancialYear.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFinancialYear);
                }
                else if (dtpEffectivefrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectivefrom);
                }
                else if (dtpEffectiveto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectivefrom);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetData);
                }
            }
            else if (sender == txtTransactionNumber || sender == imgbtnTransactionNumber)
            {
                if (txtTransactionNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                }
                else if (dtpTransactionDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                }

                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (txtBankCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (cmbType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
                }
                else if (cmbOption.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOption);
                }
                else if (txtFinancialYear.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFinancialYear);
                }
                else if (dtpEffectivefrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectivefrom);
                }
                else if (dtpEffectiveto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectivefrom);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetData);
                }
            }
            else if (sender == dtpTransactionDate)
            {
                if (dtpTransactionDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                }

                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtReferenceEntryNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceEntryNumber);
                }
                else if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (txtBankCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (cmbType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
                }
                else if (cmbOption.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOption);
                }
                else if (txtFinancialYear.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFinancialYear);
                }
                else if (dtpEffectivefrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectivefrom);
                }
                else if (dtpEffectiveto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectivefrom);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetData);
                }
            }
            else if (sender == dtpEntryDate)
            {
                if (dtpEntryDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
                else if (txtBankCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (cmbType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
                }
                else if (cmbOption.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOption);
                }
                else if (txtFinancialYear.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFinancialYear);
                }
                else if (dtpEffectivefrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectivefrom);
                }
                else if (dtpEffectiveto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectivefrom);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetData);
                }
            }
            else if (sender == txtBankCode || sender == imgbtnBank)
            {
                if (txtBankCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
                else if (cmbType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
                }
                else if (cmbOption.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOption);
                }
                else if (txtFinancialYear.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFinancialYear);
                }
                else if (dtpEffectivefrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectivefrom);
                }
                else if (dtpEffectiveto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectivefrom);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetData);
                }
            }
            else if (sender == txtFinancialYear || sender == imgbtnFinancialYear)
            {
                if (txtFinancialYear.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFinancialYear);
                }
                else if (dtpEffectivefrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectivefrom);
                }
                else if (dtpEffectiveto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectivefrom);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetData);
                }
            }
            else if (sender == dtpEffectivefrom)
            {
                if (dtpEffectivefrom.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectivefrom);
                }
                else if (dtpEffectiveto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectivefrom);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetData);
                }
            }
            else if (sender == dtpEffectiveto)
            {
                if (dtpEffectiveto.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectivefrom);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetData);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetData);
            }

        }

        #region Set_Default_OU_Value

        protected void Set_Default_OU_Value(bool varSearchNumberingSystem)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;

                if (varSearchNumberingSystem == true)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                    }
                }

                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                cmbNumberingType.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
        }

        #endregion

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation) + ",'" + ViewState["BankReconciliationID"].ToString() + "',0,0,true,'')");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation) + ",'" + ViewState["BankReconciliationID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,0)", true);
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation, txtTransactionNumber, txtTransactionNumber.ID, imgbtnTransactionNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode, txtBankCode.ID, imgbtnBank.ID, "", 0, "");
            }
            else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCode, txtBankCode.ID, imgbtnBank.ID, "", 0, "");
            }
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtFinancialYear, txtFinancialYear.ID, imgbtnFinancialYear.ID, "", 0, "");
            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingTypeDescription, txtNumberingTypeDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation);
        }

        protected void Set_Default_Value_In_Controls(bool varSearchNumberingSystem)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Fill_Combo();
            cmbType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_bankreconciliation_banktype);
            cmbOption.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_bankreconciliation_option);

            Set_Value_To_DateTime_Controls();
            ViewState["FromPageLoad"] = true;

            //hdfYearID.Value = objLogin_Information.LoginFinancialYearID.ToString();
            //txtFinancialYear.Text = objLogin_Information.LoginFinancialYear;

            Set_Default_OU_Value(varSearchNumberingSystem);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation, hlnkHelp);

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTBankReconciliation);

                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["BankReconciliationID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["BankReconcilition_Edit_Row"] = true;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["Detail_Info_Changed"] = false;
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmTBankReconciliation, 12114, 2, "A", "Metacube", "Common_i18N");

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["BudgetAccountDefinationID"]), true, false);
                    //Grid New Code

                    //multilanguage
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdBankReconcilition, null);

                    if ((objLogin_Information.MultiLanguageSupported == true) || (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                    {
                        if (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                        {
                            grdBankReconcilition.Columns[pconst_grdBankReconcilition_ColIndex_Remark1].Visible = true;
                        }
                        else
                        {
                            grdBankReconcilition.Columns[pconst_grdBankReconcilition_ColIndex_Remark1].Visible = false;
                        }
                    }
                    else
                    {
                        grdBankReconcilition.Columns[pconst_grdBankReconcilition_ColIndex_Remark1].Visible = false;
                    }
                    Set_Default_Value_In_Controls(true);
                    btnAccountEffect.Visible = false;
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Validator_Error_Message();
                    Set_Operation_Button();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtTransactionNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
                    Page_Locking_Setup();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                finally
                {
                    objWS_Account = null;
                }
            }
        }

        #region Update_Record

        private int Update_Record(bool varFromAuthorized, object sender)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (ViewState["FI_ACC_TBankReconcilition_DataSet"] as DataSet);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_Account.FI_ACC_TBankReconciliation_Update(Convert.ToInt32(ViewState["BankReconciliationID"]), Convert.ToInt32(ViewState["ReferenceID"]), txtTransactionNumber.Text.Trim(), Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), txtRemark.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation)] as DataSet).Copy()), Convert.ToString(((DataSet)ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"]).DataSetName), Convert.ToString(((DataSet)ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"]).Tables[0].TableName), objLogin_Information.LoginUserID);

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //Set_Bank_Balance();
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        Set_Control_Value_From_DataSet((ViewState["FI_ACC_TBankReconcilition_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
                else
                {
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

                varError_Number = -1;
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                if (varFromAuthorized == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out int varBankReconciliationID, object sender)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            varBankReconciliationID = 0;
            string varTransactionnumberout = "";
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                //*** Screen wise changes for parameters
                varError_Number = objWS_Account.FI_ACC_TBankReconciliation_Insert(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    1, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                    txtTransactionNumber.Text.Trim(), Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate), txtReferenceEntryNumber.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                    txtRemark.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized, out varTransactionnumberout, (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet),
                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation)] as DataSet).Copy()),
                    Convert.ToString(((DataSet)ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"]).DataSetName), Convert.ToString(((DataSet)ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"]).Tables[0].TableName), objLogin_Information.LoginUserID);
                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        //Set_Bank_Balance();
                    }
                    ViewState["FromAuthorized"] = varFromAuthorized;
                    ViewState["Transactionnumber"] = varTransactionnumberout;
                    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Save"] = true;
                    //Clear_Page_Control(true);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varTransactionnumberout;

                    Set_Operation_Button();
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));

                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }

        #endregion

        #region Cancel_Record

        protected void Cancel_Record(object sender)
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation, Convert.ToInt32(ViewState["BankReconciliationID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        #endregion

        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                for (int i = 0; i < grdBankReconcilition.Items.Count; i++)
                {
                    if (Convert.ToBoolean((grdBankReconcilition.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked) == true && (grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Bankdate].Controls[0] as RadDatePicker).SelectedDate == null)
                    {
                        ajxmngr.Alert((ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdBankReconcilition, i, pconst_grdBankReconcilition_Bankdate, false);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                SQL_MyDataSet_Detail_Information = (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet);
                for (int i = 0; i < grdBankReconcilition.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_ACC_TBankReconcilition_Detail].Rows[(grdBankReconcilition.PageSize * grdBankReconcilition.CurrentPageIndex) + i][pconst_grdBankReconcilition_Select] = (grdBankReconcilition.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    if ((grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Bankdate].Controls[0] as RadDatePicker).SelectedDate != null)
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_ACC_TBankReconcilition_Detail].Rows[(grdBankReconcilition.PageSize * grdBankReconcilition.CurrentPageIndex) + i][pconst_grdBankReconcilition_Bankdate] = (grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Bankdate].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Bankdate].Controls[0] as RadDatePicker).SelectedDate.ToString()));

                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_ACC_TBankReconcilition_Detail].Rows[(grdBankReconcilition.PageSize * grdBankReconcilition.CurrentPageIndex) + i][pconst_grdBankReconcilition_Remark] = Convert.ToString((grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Remark].Controls[0] as TextBox).Text);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_ACC_TBankReconcilition_Detail].Rows[(grdBankReconcilition.PageSize * grdBankReconcilition.CurrentPageIndex) + i][pconst_grdBankReconcilition_Remark1] = Convert.ToString((grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Remark1].Controls[0] as TextBox).Text);
                }
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                //cmbStatus.SelectedValue = "2";
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] != null))
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {

                        int varBankReconciliationID = 0;
                        int varError_Number = 0;
                        //switch (Convert.ToByte(cmbStatus.SelectedValue))
                        //{
                        //case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                        //case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                        //    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            varError_Number = Update_Record(true, sender);
                            if (varError_Number == 0)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                        }
                        else
                        {
                            varError_Number = Insert_Record(true, out varBankReconciliationID, sender);
                        }
                        //}
                        //break;
                        //case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                        //    {
                        //        Update_Record(true, sender);
                        //        if (varError_Number == 0)
                        //        {
                        //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                        //        }
                        //        else
                        //        {
                        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                        //        }
                        //    }
                        //    break;
                        //case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                        //    {
                        //        Cancel_Record(sender);
                        //    }
                        //    break;
                        //}
                    }
                }
            }
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] != null))
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        int varError_Number = 0;
                        int varBankReconciliationID = 0;
                        //switch (Convert.ToByte(cmbStatus.SelectedValue))
                        //{
                        //case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            varError_Number = Update_Record(true, sender);
                            if (varError_Number == 0)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                            }
                        }
                        else
                        {
                            varError_Number = Insert_Record(true, out varBankReconciliationID, sender);
                            if (varError_Number == 0)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                            }
                        }
                        //break;
                        //}
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Account.FI_ACC_TBankReconciliation_Search(0, 0, 0, 0, 0, txtTransactionNumber.Text.Trim(),
                         objLogin_Information.NullDate,
                        "", objLogin_Information.NullDate, "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_Account.FI_ACC_TBankReconciliation_Search(
                           Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                           Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                           Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                           0,
                        Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                        txtTransactionNumber.Text.Trim(),
                        Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate),
                        txtReferenceEntryNumber.Text.Trim(),
                        Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), txtRemark.Text.Trim(),
                        out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["FI_ACC_TBankReconcilition_DataSet"] = Sql_MyDataSet;
                    Session["FI_acc_TBankReconcilition_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();
                    //cmbPaymentTo.Enabled = true;

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString());
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }

        }

        protected void btnGetData_Click(object sender, EventArgs e)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful varReturnVal;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            int varBankReconcilitionID = 0;
            try
            {

                //if (dtpTransactionFrom.SelectedDate == null || dtpTransactionTo.SelectedDate == null)
                //{
                //    ajxmngr.Alert("Please Provide Transaction Date (From and To)");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionFrom);
                //    return;
                //}

                if (txtBankCode.Text != "")
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                    //*** Screen wise changes for parameter
                    varReturnVal = objWS_Account.FI_ACC_TBankReconciliation_Search_Detail_Information(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(objLogin_Information.LoginReferenceID), 0, 0, Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value), Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value)
                        , Convert.ToByte(cmbType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbType.SelectedValue), Convert.ToByte(cmbOption.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOption.SelectedValue), Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value), Convert.ToDateTime(dtpEffectivefrom.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectivefrom.SelectedDate), Convert.ToDateTime(dtpEffectiveto.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveto.SelectedDate),

                        dtpTransactionFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionFrom.SelectedDate.Value,
                        dtpTransactionTo.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionTo.SelectedDate.Value,
                        //objLogin_Information.NullDate, objLogin_Information.NullDate,
                        true,
                        Convert.ToInt32(cmbReceiptRoute.SelectedValue == "" ? "0" : cmbReceiptRoute.SelectedValue),
                        (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] == null ? null : (varBankReconcilitionID != 0 ? null : (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet))),
                        txtRefNumber.Text.Trim(),
                        Convert.ToDateTime(dtpRefdate.SelectedDate == null ? objLogin_Information.NullDate : dtpRefdate.SelectedDate),
                        Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text),
                        txtInstrumentNumber.Text.Trim(), null, false,
                        out SQL_MyDataSet_Detail_Information,
                        out SQL_MyDataAdapter
                        );
                    if (SQL_MyDataSet_Detail_Information != null)
                    {
                        ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                        ViewState["FI_ACC_TBankReconcilition_Detail_Dataset_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                        ViewState["BankReconcilition_Edit_Row"] = true;
                        grdBankReconcilition.VirtualItemCount = (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Rows.Count;
                        grdBankReconcilition.CurrentPageIndex = 0;
                        grdBankReconcilition.DataSource = (DataSet)ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"];
                        grdBankReconcilition.DataBind();
                    }

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                    }
                }
                else
                {
                    ajxmngr.Alert("Please Provide Bank");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetData);
            }
        }

        protected void AfterAttach_Click(DataTable BankReco)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful varReturnVal;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            int varBankReconcilitionID = 0;
            try
            {

                //if (dtpTransactionFrom.SelectedDate == null || dtpTransactionTo.SelectedDate == null)
                //{
                //    ajxmngr.Alert("Please Provide Transaction Date (From and To)");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionFrom);
                //    return;
                //}

                if (txtBankCode.Text != "")
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                    //*** Screen wise changes for parameter
                    varReturnVal = objWS_Account.FI_ACC_TBankReconciliation_Search_Detail_Information(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, Convert.ToInt32(objLogin_Information.LoginReferenceID), 0, 0, Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value), Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value)
                        , Convert.ToByte(cmbType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbType.SelectedValue), Convert.ToByte(cmbOption.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOption.SelectedValue), Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value), Convert.ToDateTime(dtpEffectivefrom.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectivefrom.SelectedDate), Convert.ToDateTime(dtpEffectiveto.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveto.SelectedDate),

                        dtpTransactionFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionFrom.SelectedDate.Value,
                        dtpTransactionTo.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionTo.SelectedDate.Value,
                        //objLogin_Information.NullDate, objLogin_Information.NullDate,
                        true,
                        Convert.ToInt32(cmbReceiptRoute.SelectedValue == "" ? "0" : cmbReceiptRoute.SelectedValue),
                        (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] == null ? null : (varBankReconcilitionID != 0 ? null : (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet))),
                        txtRefNumber.Text.Trim(),
                        Convert.ToDateTime(dtpRefdate.SelectedDate == null ? objLogin_Information.NullDate : dtpRefdate.SelectedDate),
                        Convert.ToDecimal(txtNetAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtNetAmount.Text),
                        txtInstrumentNumber.Text.Trim(), BankReco, true,
                        out SQL_MyDataSet_Detail_Information,
                        out SQL_MyDataAdapter
                        );
                    if (SQL_MyDataSet_Detail_Information != null)
                    {
                        ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                        ViewState["FI_ACC_TBankReconcilition_Detail_Dataset_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                        ViewState["BankReconcilition_Edit_Row"] = true;
                        grdBankReconcilition.VirtualItemCount = (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Rows.Count;
                        grdBankReconcilition.CurrentPageIndex = 0;
                        grdBankReconcilition.DataSource = (DataSet)ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"];
                        grdBankReconcilition.DataBind();
                    }

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                    }
                }
                else
                {
                    ajxmngr.Alert("Please Provide Bank");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetData);
            }
        }

        protected void txtBankCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow = null;
            lblBankBalance.Text = "";
            lblBookBalance.Text = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCode.ID, out My_DataRow, 0, 0, txtBankCode.Text, false, true, 0, BL_Common.Common.Enum_SituationID.None);

                hdfBankID.Value = My_DataRow["ID"].ToString();
                txtBankCode.Text = My_DataRow["Code"].ToString();
                txtBank.Text = My_DataRow["Description"].ToString();
            }
            else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCode.ID, out My_DataRow, 0, txtBankCode.Text.Trim(), false, true, 0, BL_Common.Common.Enum_SituationID.None);

                hdfCashID.Value = My_DataRow["ID"].ToString();
                txtBankCode.Text = My_DataRow["Code"].ToString();
                txtBank.Text = My_DataRow["Description"].ToString();
            }
            if (My_DataRow["ID"].ToString() != "")
            {
                //Set_Bank_Balance();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnBank_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBankCode_TextChanged(sender, e);
        }

        protected void imgbtnTransactionNumber_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation, txtTransactionNumber.Text.Trim(), true, true, txtTransactionNumber.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, txtTransactionNumber.Text, BL_Common.Common.Enum_SituationID.One);
            if (My_DataRow["ID"].ToString() != "")
            {
                hdfTransactionNumberID.Value = My_DataRow["ID"].ToString();
                txtTransactionNumber.Text = My_DataRow["TransactionNumber"].ToString();

                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtOrganizationUnitCode.Text, false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());

            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            if (My_DataRow["ID"].ToString() != "")
            {

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    Set_Focus_To_Next_Control(sender as Control);
                }
            }
            else
            {
                cmbNumberingType.Items.Clear();
                cmbNumberingType.SelectedValue = "";
                txtNumberingTypeDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnOrganizationUnit_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void txtFinancialYear_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtFinancialYear.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtFinancialYear.ID, out My_DataRow);
            hdfYearID.Value = My_DataRow["ID"].ToString();
            txtFinancialYear.Text = My_DataRow["Code"].ToString();
            txtFinancialYearDescription.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectivefrom);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFinancialYear);
            }
        }

        protected void imgbtnFinancialYear_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtFinancialYear_TextChanged(sender, e);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_ACC_TBankReconcilition_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["FI_ACC_TBankReconcilition_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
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
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        #region Navigation Button Events

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                Set_Control_Value_From_DataSet((ViewState["FI_ACC_TBankReconcilition_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet((ViewState["FI_ACC_TBankReconcilition_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["FI_ACC_TBankReconcilition_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_TBankReconcilition].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                    //Set_Navigate_Button();
                    Set_Operation_Button();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
        }

        #endregion

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }

        }
        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                //By Vikram
                #region ForNumberingSystem

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForNumberingSystem:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingType.ID, false);

                        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        {
                            Search_For_NumberingSystem();
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation), (ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            Set_Operation_Button();
                        }


                    }
                    break;

                #endregion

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
                                txtTransactionNumber.Text = ViewState["Transactionnumber"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["Transactionnumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["Transactionnumber"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["Transactionnumber"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["Transactionnumber"];
                                }
                            }
                            ViewState["Transactionnumber"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }










                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails:
                                    {
                                        if (varSearchComponent[2].ToString() == txtBankCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfBankID);
                                            varControlArrayList.Add(txtBankCode);
                                            varControlArrayList.Add(txtBank);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfBankID.Value != "")
                                            {

                                                //Set_Bank_Balance();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                                            }
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail:
                                    {
                                        if (varSearchComponent[2].ToString() == txtBankCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCashID);
                                            varControlArrayList.Add(txtBankCode);
                                            varControlArrayList.Add(txtBank);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCashID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                                            }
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

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    Set_Numbering_System_ViewState();
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(sender as Control);
                                                }
                                                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                            }
                                            else
                                            {
                                                cmbNumberingType.Items.Clear();
                                                cmbNumberingType.SelectedValue = "";
                                                txtNumberingTypeDescription.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation:
                                    {
                                        if (varSearchComponent[2].ToString() == txtTransactionNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfTransactionNumberID);
                                            varControlArrayList.Add(hdfRefrenceID);
                                            varControlArrayList.Add(txtTransactionNumber);
                                            varControlArrayList.Add(dtpTransactionDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfTransactionNumberID.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar:
                                    {
                                        if (varSearchComponent[2].ToString() == txtFinancialYear.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfYearID);
                                            varControlArrayList.Add(txtFinancialYear);
                                            varControlArrayList.Add(txtFinancialYearDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfYearID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectivefrom);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFinancialYear);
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

        #region Check_For_Change_Grid
        //private bool Check_For_Change_Grid(DataRow DataSet_Row, GridCommandEventArgs e)
        //{
        //    //if (
        //    //   (Convert.ToString(DataSet_Row[pconst_grdBudgetDefinationInformation_GeneralLedgerAccount.Remove(pconst_grdBudgetDefinationInformation_GeneralLedgerAccount.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdBudgetDefinationInformation_GeneralLedgerAccount.Remove(pconst_grdBudgetDefinationInformation_GeneralLedgerAccount.Length - 1)]) != Convert.ToString((Session["FI_MA_MBudgetDefination_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail].Rows[e.Item.ItemIndex][pconst_grdBudgetDefinationInformation_GeneralLedgerAccount.Remove(pconst_grdBudgetDefinationInformation_GeneralLedgerAccount.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["FI_MA_MBudgetDefination_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail].Rows[e.Item.ItemIndex][pconst_grdBudgetDefinationInformation_GeneralLedgerAccount.Remove(pconst_grdBudgetDefinationInformation_GeneralLedgerAccount.Length - 1)]))
        //    //    || (Convert.ToString(DataSet_Row[pconst_grdBudgetDefinationInformation_CostCenter.Remove(pconst_grdBudgetDefinationInformation_CostCenter.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdBudgetDefinationInformation_CostCenter.Remove(pconst_grdBudgetDefinationInformation_CostCenter.Length - 1)]) != Convert.ToString((Session["FI_MA_MBudgetDefination_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail].Rows[e.Item.ItemIndex][pconst_grdBudgetDefinationInformation_CostCenter.Remove(pconst_grdBudgetDefinationInformation_CostCenter.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["FI_MA_MBudgetDefination_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail].Rows[e.Item.ItemIndex][pconst_grdBudgetDefinationInformation_CostCenter.Remove(pconst_grdBudgetDefinationInformation_CostCenter.Length - 1)]))
        //    //    || (Convert.ToString(DataSet_Row[pconst_grdBudgetDefinationInformation_BudgetAmount.Remove(pconst_grdBudgetDefinationInformation_BudgetAmount.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdBudgetDefinationInformation_BudgetAmount.Remove(pconst_grdBudgetDefinationInformation_BudgetAmount.Length - 1)]) != Convert.ToString((Session["FI_MA_MBudgetDefination_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail].Rows[e.Item.ItemIndex][pconst_grdBudgetDefinationInformation_BudgetAmount.Remove(pconst_grdBudgetDefinationInformation_BudgetAmount.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["FI_MA_MBudgetDefination_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail].Rows[e.Item.ItemIndex][pconst_grdBudgetDefinationInformation_BudgetAmount.Remove(pconst_grdBudgetDefinationInformation_BudgetAmount.Length - 1)]))
        //    //   )
        //    //{
        //    //    return true;
        //    //}
        //    //else
        //    //{
        //    //    return false;
        //    //}


        //}
        #endregion

        protected void grdBankReconcilition_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                if (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] != null)
                {
                    foreach (DataRow row in (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Rows)
                    {
                        row[pconst_grdBankReconcilition_Select] = true;
                    }

                }
                foreach (GridDataItem dataItem in grdBankReconcilition.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                if (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] != null)
                {
                    foreach (DataRow row in (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Rows)
                    {
                        row[pconst_grdBankReconcilition_Select] = false;
                    }

                }
                foreach (GridDataItem dataItem in grdBankReconcilition.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
            Update_Into_Detail_DataSet_1();
        }

        protected void grdBankReconcilition_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            Update_Into_Detail_DataSet_1();
        }

        protected void grdBankReconcilition_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdBankReconcilition, e);
                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdBankReconcilition, e, BL_Common.Common.Enum_SoftwareComponent.Account);

                //(item[pconst_grdBankReconcilition_Credit].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdBankReconcilition_Credit].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdBankReconcilition_Debit].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdBankReconcilition_Debit].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdBankReconcilition_RefDocDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdBankReconcilition_RefDocDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdBankReconcilition_InstrumentDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdBankReconcilition_InstrumentDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdBankReconcilition_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdBankReconcilition_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdBankReconcilition_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdBankReconcilition_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdBankReconcilition, pconst_grdBankReconcilition_Bankdate, pconst_grdBankReconcilition_Bankdate_TextBoxID, pconst_grdBankReconcilition_Bankdate_CalendarID);

                //for (int j = 0; j < (item[pconst_grdBankReconcilition_Bankdate].Controls.Count); j++)
                //{
                //    if ((item[pconst_grdBankReconcilition_Bankdate].Controls[j] is TextBox))
                //    {
                //        if ((item[pconst_grdBankReconcilition_Bankdate].Controls[j] as TextBox).Text != "")
                //        {
                //            (item[pconst_grdBankReconcilition_Bankdate].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (item[pconst_grdBankReconcilition_Bankdate].Controls[j] as TextBox).Text)).ToShortDateString());
                //        }
                //    }
                //}

                // BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdBankReconcilition, pconst_grdBankReconcilition_Credit, pconst_grdBankReconcilition_Debit, pconst_grdBankReconcilition_CreationDate, pconst_grdBankReconcilition_ModificationDate);
                //(item[pconst_grdBankReconcilition_RefDocDate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((item[pconst_grdBankReconcilition_RefDocDate].Controls[0] as TextBox).Text).ToShortDateString());
                //  (item[pconst_grdBankReconcilition_RefDocDate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((item[pconst_grdBankReconcilition_RefDocDate].Controls[0] as TextBox).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((item[pconst_grdBankReconcilition_RefDocDate].Controls[0] as TextBox).Text)).ToShortDateString());
                //   (item[pconst_grdBankReconcilition_InstrumentDate].Controls[0] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((item[pconst_grdBankReconcilition_InstrumentDate].Controls[0] as TextBox).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((item[pconst_grdBankReconcilition_InstrumentDate].Controls[0] as TextBox).Text)).ToShortDateString());
            }
        }

        protected void grdBankReconcilition_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdBankReconcilition.DataSource = (DataSet)ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"];
            }
        }

        protected void grdBankReconcilition_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["BankReconcilition_Edit_Row"] == true)
            {
                for (int i = 0; i < grdBankReconcilition.Items.Count; i++)
                {
                    grdBankReconcilition.Items[i].Edit = true;
                    // for (int j = 0; j < (grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Bankdate].Controls.Count); j++)
                    // {
                    //if ((grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Bankdate].Controls[j] is TextBox))
                    //{
                    //    if ((grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Bankdate].Controls[j] as TextBox).Text != "")
                    //    {
                    //        (grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Bankdate].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Bankdate].Controls[j] as TextBox).Text)).ToShortDateString());
                    //    }
                    //}
                    //  }
                }
                grdBankReconcilition.Rebind();
                SetSelectColumnForAttributes();
                ViewState["BankReconcilition_Edit_Row"] = false;
            }

            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdBankReconcilition, pconst_grdBankReconcilition_Credit, pconst_grdBankReconcilition_Debit, pconst_grdBankReconcilition_CreationDate, pconst_grdBankReconcilition_ModificationDate);
        }

        private void SetSelectColumnForAttributes()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet;

            if (SQL_MyDataSet_Detail_Information != null)
            {
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < grdBankReconcilition.Items.Count; i++)
                    {
                        (grdBankReconcilition.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdBankReconcilition.PageSize * grdBankReconcilition.CurrentPageIndex) + i][pconst_grdBankReconcilition_Select]);
                    }
                    //CheckChanged();
                }
            }
        }

        protected void CheckChanged()
        {
            DataTable Sql_MYDatatable = new DataTable();
            Sql_MYDatatable = (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[pconstDataSet_Table_FI_ACC_TBankReconcilition_Detail];

            for (int i = 0; i < grdBankReconcilition.Items.Count; i++)
            {
                if (((bool)Sql_MYDatatable.Rows[i][pconst_grdBankReconcilition_Reconcilled] == true)) // &&  cmbStatus.SelectedValue == "2"
                {
                    (grdBankReconcilition.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Enabled = false;
                }
            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        //protected void calTransactionDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceTransactionDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calTransactionDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpTransactionDate);
        //}

        //protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpEntryDate);
        //}

        //protected void calEffectivefrom_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEffectivefrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calEffectivefrom.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpEffectivefrom);
        //}

        //protected void calEffectiveto_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEffectiveto.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calEffectiveto.SelectedDate.ToShortDateString()));
        //    Set_Focus_To_Next_Control(dtpEffectiveto);
        //}

        //private void //Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == dtpTransactionDate.ID)
        //    {
        //        calTransactionDate.VisibleDate = varDate;
        //        calTransactionDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpEntryDate.ID)
        //    {
        //        calEntryDate.VisibleDate = varDate;
        //        calEntryDate.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpEffectivefrom.ID)
        //    {
        //        calEffectivefrom.VisibleDate = varDate;
        //        calEffectivefrom.SelectedDate = varDate;
        //    }
        //    else if ((sender as TextBox).ID == dtpEffectiveto.ID)
        //    {
        //        calEffectiveto.VisibleDate = varDate;
        //        calEffectiveto.SelectedDate = varDate;
        //    }
        //}

        protected void calBankDate_SelectionChanged(object sender, EventArgs e)
        {
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            PopupControlExtender pceBankDate = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceBankDate");
            pceBankDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdBankReconcilition.Items[itm.ItemIndex][pconst_grdBankReconcilition_Remark].Controls[0] as TextBox));
        }

        protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    Set_Focus_To_Next_Control(sender as TextBox);
                    //Set_Calendar_Property(sender as TextBox, varSelectedDate);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        protected void txtBankDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdBankReconcilition.Items[itm.ItemIndex][pconst_grdBankReconcilition_Remark].Controls[0] as TextBox));
                }
                (grdBankReconcilition.Items[itm.ItemIndex][pconst_grdBankReconcilition_Bankdate].FindControl("calBankDate") as Calendar).SelectedDate = varSelectedDate;
                (grdBankReconcilition.Items[itm.ItemIndex][pconst_grdBankReconcilition_Bankdate].FindControl("calBankDate") as Calendar).VisibleDate = varSelectedDate;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        protected void calBankDate_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;

            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdBankReconcilition_Bankdate].Controls[0] as RadDatePicker));

        }
        protected void cmbReceiptRoute_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtBankCode.Text = "";
            txtBank.Text = "";
            hdfBankID.Value = "";
            hdfCashID.Value = "";
            if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode, txtBankCode.ID, imgbtnBank.ID, "", 0, "");
            }
            else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCode, txtBankCode.ID, imgbtnBank.ID, "", 0, "");
            }
            Set_Focus_To_Next_Control(sender as Control);
        }

        private void Set_Bank_Balance()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet DS_BankBalance = new BL_Common.Form_Common_Method().Get_BANK_BALANCE(
                       objLogin_Information.LoginCompanyID, objLogin_Information.LoginCompanyChartOfAccountID,
                       Convert.ToInt32(objLogin_Information.LoginReferenceID),
                                           Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                                           objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ?
                            BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,
                                             //dtpTransactionFrom.SelectedDate.Value, dtpTransactionTo.SelectedDate.Value
                                             // objLogin_Information.NullDate, objLogin_Information.NullDate
                                             dtpFromDate.SelectedDate.Value, dtpToDate.SelectedDate.Value);

            if (DS_BankBalance.Tables[0].Rows.Count > 0)
            {
                lblBankBalance.Text = DS_BankBalance.Tables[0].Rows[0]["Balance_Bank"].ToString();
                lblBookBalance.Text = DS_BankBalance.Tables[0].Rows[0]["Balance_Book"].ToString();
            }
            else
            {
                lblBankBalance.Text = "0";
                lblBookBalance.Text = "0";
            }

        }
        protected void btnok_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"];
            if (dtpSelectAll.SelectedDate == null)
            {
                ajxmngr.Alert("Please Select Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSelectAll);
                return;
            }
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_Select]) == true)
                {
                    Convert.ToDateTime((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_Bankdate]) = dtpSelectAll.SelectedDate);
                }
                else
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankReconcilition_Bankdate] = System.DBNull.Value;
                }
            }
            grdBankReconcilition.DataSource = SQL_MyDataSet_Detail_Information;
            grdBankReconcilition.DataBind();
            ViewState["BankReconcilition_Edit_Row"] = true;
        }

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;

            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_ACC_TBankReconcilition_Detail].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }

            return varReturnVal;
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_TEmployeeAdvance_DataSet"];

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
                objWS_Account = new WS_DentaSoft.WS_Account();

                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["FI_ACC_TBankReconcilition_DataSet"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_ACC_TBankReconcilition_Detail].Rows.Count;
                    int varBankReconciliationID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_FI_ACC_TBankReconcilition_Detail].Rows[pvarDataSet_RowCounter]["BankReconciliationID"];
                    int varDeletedReferenceID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_FI_ACC_TBankReconcilition_Detail].Rows[pvarDataSet_RowCounter]["ReferenceID"];
                    //$$$ If delete from dataset is successful

                    if (Delete_From_DataSet(Sql_MyDataSet) == true)
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.FI_ACC_TBankReconciliation_Delete(varBankReconciliationID, varDeletedReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["FI_ACC_TBankReconcilition_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                                Set_Navigate_Button();
                            }
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                            Sql_MyDataSet.RejectChanges();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                        }
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    }
                }
                catch (Exception ex)
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    throw ex;
                }
                finally
                {
                    objWS_Account = null;
                    Sql_MyDataSet = null;
                }

            }
        }

        protected void btnAccountEffect_Click(object sender, EventArgs e)//04/09/2017 Vivek
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation, txtTransactionNumber.Text, 0);
            grdAccountEffect.DataSource = SQL_MyDataSet_Detail_Information;
            grdAccountEffect.DataBind();
            tltpAccountEffect.Visible = true;
            tltpAccountEffect.Show();
        }

        protected void grdBankReconcilition_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet_1();
            grdBankReconcilition.Rebind();
            ViewState["BankReconcilition_Edit_Row"] = true;
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_1()//For paging
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataSet_Detail_Information = (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet);
                for (int i = 0; i < grdBankReconcilition.Items.Count; i++)
                {

                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_ACC_TBankReconcilition_Detail].Rows[(grdBankReconcilition.PageSize * grdBankReconcilition.CurrentPageIndex) + i][pconst_grdBankReconcilition_Select] = (grdBankReconcilition.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_ACC_TBankReconcilition_Detail].Rows[(grdBankReconcilition.PageSize * grdBankReconcilition.CurrentPageIndex) + i][pconst_grdBankReconcilition_Remark] = Convert.ToString((grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Remark].Controls[0] as TextBox).Text);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_ACC_TBankReconcilition_Detail].Rows[(grdBankReconcilition.PageSize * grdBankReconcilition.CurrentPageIndex) + i][pconst_grdBankReconcilition_Remark1] = Convert.ToString((grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Remark1].Controls[0] as TextBox).Text);

                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_ACC_TBankReconcilition_Detail].Rows[(grdBankReconcilition.PageSize * grdBankReconcilition.CurrentPageIndex) + i][pconst_grdBankReconcilition_Remark] = (grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Remark].Controls[0] as TextBox).Text;
                    if ((grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Bankdate].Controls[0] as RadDatePicker).SelectedDate != null)
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_ACC_TBankReconcilition_Detail].Rows[(grdBankReconcilition.PageSize * grdBankReconcilition.CurrentPageIndex) + i][pconst_grdBankReconcilition_Bankdate] = (grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Bankdate].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Bankdate].Controls[0] as RadDatePicker).SelectedDate.ToString()));


                    ////  --
                    //  SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_ACC_TBankReconcilition_Detail].Rows[i][pconst_grdBankReconcilition_Select] = (grdBankReconcilition.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    //  if ((grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Bankdate].Controls[0] as RadDatePicker).SelectedDate != null)
                    //      SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_ACC_TBankReconcilition_Detail].Rows[i][pconst_grdBankReconcilition_Bankdate] = (grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Bankdate].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Bankdate].Controls[0] as RadDatePicker).SelectedDate.ToString()));

                    //  SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_ACC_TBankReconcilition_Detail].Rows[i][pconst_grdBankReconcilition_Remark] = Convert.ToString((grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Remark].Controls[0] as TextBox).Text);
                    //  SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_ACC_TBankReconcilition_Detail].Rows[i][pconst_grdBankReconcilition_Remark1] = Convert.ToString((grdBankReconcilition.Items[i][pconst_grdBankReconcilition_Remark1].Controls[0] as TextBox).Text);
                }
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void btnAttached_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet ds_result = new DataSet();
            ViewState["Grid_Result"] = null;
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {
                ajxmngr.Alert("Cannot be upload file in screen edit mode");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                return;
            }

            if (txtBankCode.Text == "")
            {
                ajxmngr.Alert("Please Provide Bank");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                return;
            }
            try
            {
                if (fuBtnUpload.HasFile == true)
                {
                    string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                    if (varFileExt.ToLower() == ".xls" || varFileExt.ToLower() == ".xlsx")
                    {
                        string strFileName = fuBtnUpload.FileName;
                        string strFileType = varFileExt;
                        string strNewPath = string.Empty;

                        //if (varFileExt.ToLower() == ".xls")
                        //{
                        //    if (strFileName.Remove(strFileName.LastIndexOf("."), 4) != "BankReconciliation")
                        //    {
                        //        ajxmngr.Alert("File name is not same as dowloaded file name.");
                        //        return;
                        //    }
                        //}

                        //if (varFileExt.ToLower() == ".xlsx")
                        //{
                        //    if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "BankReconciliation")
                        //    {
                        //        ajxmngr.Alert("File name is not same as dowloaded file name.");
                        //        return;
                        //    }
                        //}
                        if (varFileExt.ToLower() == ".xls")
                        {
                            strFileType = ".xls";//".xlsx";
                            strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xls";// ".xlsx";
                            fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                            strNewPath = Server.MapPath("~/Import/" + strFileName);
                        }
                        else if (varFileExt.ToLower() == ".xlsx")
                        {
                            strFileType = ".xlsx";//".xlsx";
                            strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xlsx";// ".xlsx";
                            fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                            strNewPath = Server.MapPath("~/Import/" + strFileName);
                        }
                        else
                        {
                            fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                            strNewPath = Server.MapPath("~/Import/" + strFileName);
                        }
                        ViewState["strFileType"] = strFileType;
                        ViewState["strNewPath"] = strNewPath;

                        ds_result = objWS_Account.FI_ACC_TBankReconciliation_Search_Detail_Information_Excel((ViewState["strFileType"].ToString()), ViewState["strNewPath"].ToString());


                        if (ds_result != null && ds_result.Tables[0].Rows.Count > 0)
                        {
                            ds_result.Tables[0].Columns.Add("BankDate", typeof(DateTime));
                            for (int i = 0; i < ds_result.Tables[0].Rows.Count; i++)
                            {
                                try
                                {
                                    if (ds_result.Tables[0].Rows[i][pconst_grdBankReconcilition_Day] != System.DBNull.Value && ds_result.Tables[0].Rows[i][pconst_grdBankReconcilition_Month] != System.DBNull.Value && ds_result.Tables[0].Rows[i][pconst_grdBankReconcilition_Year] != System.DBNull.Value)
                                    {
                                        int varDay = Convert.ToInt32(ds_result.Tables[0].Rows[i][pconst_grdBankReconcilition_Day]);
                                        int varMonth = Convert.ToInt32(ds_result.Tables[0].Rows[i][pconst_grdBankReconcilition_Month]);
                                        int varYear = Convert.ToInt32(ds_result.Tables[0].Rows[i][pconst_grdBankReconcilition_Year]);
                                        DateTime BankDate = new DateTime(varYear, varMonth, varDay);
                                        ds_result.Tables[0].Rows[i]["BankDate"] = BankDate.Date;
                                        //BankDate = Convert.ToDateTime(ds_result.Tables[0].Rows[i][pconst_grdBankReconcilition_Bankdate]);
                                    }
                                }
                                catch (Exception)
                                {
                                    ajxmngr.Alert("Bank Date is not in correct format for transaction No.: " + ds_result.Tables[0].Rows[i]["Transaction No#"] + ", correct it and try again");
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                    return;
                                }
                            }
                            ds_result.Tables[0].Columns.Remove("Day");
                            ds_result.Tables[0].Columns.Remove("Month");
                            ds_result.Tables[0].Columns.Remove("Year");
                            AfterAttach_Click(ds_result.Tables[0]);
                            //ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] = ds_result;
                            //ViewState["FI_ACC_TBankReconcilition_Detail_Dataset_Original"] = ds_result.Copy();
                            //if (ds_result.Tables[0].Columns.Count != grdBankReconcilition.Columns.Count)
                            //{
                            //    ajxmngr.Alert("Column Mismatch in Excel !!!");
                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            //    return;
                            //}
                            //for (int i = 0; i < ds_result.Tables[0].Rows.Count; i++)
                            //{
                            //    try
                            //    {
                            //        DateTime BankDate;
                            //        if (ds_result.Tables[0].Rows[i][pconst_grdBankReconcilition_Bankdate] != System.DBNull.Value)
                            //        {
                            //            Convert.ToBoolean(ds_result.Tables[0].Rows[i]["Select"] = true);
                            //            ds_result.Tables[0].Rows[i][pconst_grdBankReconcilition_Bankdate] = Convert.ToDateTime(ds_result.Tables[0].Rows[i][pconst_grdBankReconcilition_Bankdate]).Date;
                            //            BankDate = Convert.ToDateTime(ds_result.Tables[0].Rows[i][pconst_grdBankReconcilition_Bankdate]);
                            //        }
                            //    }
                            //    catch (Exception)
                            //    {
                            //        ajxmngr.Alert("Bank Date is not in correct format for transaction No.: " + ds_result.Tables[0].Rows[i][pconst_grdBankReconcilition_RefDocNo] + ", correct it and try again");
                            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            //        return;
                            //    }
                            //}

                            //var rows = (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Select("Bankdate is null");
                            //foreach (var row in rows)
                            //    row.Delete();

                            //(ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).AcceptChanges();
                            //ViewState["BankReconcilition_Edit_Row"] = true;

                            //grdBankReconcilition.VirtualItemCount = (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Rows.Count;
                            //grdBankReconcilition.CurrentPageIndex = 0;
                            //grdBankReconcilition.DataSource = (DataSet)ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"];
                            //grdBankReconcilition.DataBind();
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            ajxmngr.Alert("Incorrect data found in file.");
                        }

                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        ajxmngr.Alert("File type should be .xls or .xslx");
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    ajxmngr.Alert("File not found");
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                ajxmngr.Alert(ex.Message);
            }
            objWS_Account.Dispose();
        }

        protected void gridBtnExcel_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Columns.Remove("BankReconciliationDetailID");
            (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Columns.Remove("ReferenceID");
            (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Columns.Remove("BankReconciliationID");
            (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Columns.Remove("RefDocSoftwareSubComponentID");
            (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Columns.Remove("RefDocID");
            (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Columns.Remove("RefDocReferenceID");
            (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Columns.Remove("Remark1");
            (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Columns.Remove("Reconcilled");
            (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Columns.Remove("Bank");

            dt = (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Copy();
            dt.Columns["RefDocSoftwareSubComponent"].ColumnName = "Transaction Type";
            dt.Columns["RefDocNo"].ColumnName = "Transaction No";
            dt.Columns["RefDocDate"].ColumnName = "Transaction Date";
            dt.Columns["Description"].ColumnName = "Party";





            //for (int j = 0; j < (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Rows.Count; j++)
            ////for (DataRow dr in (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Rows)
            //{
            //    (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Rows[j]["RefDocDate"] = Convert.ToDateTime((ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Rows[j]["RefDocDate"]).ToString("dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            //    //d = dr["RefDocDate"].ToString();
            //    //DateTime date = Convert.ToDateTime(d);
            //    //d = Convert.ToDateTime(dt.Rows[j]["RefDocDate"]).ToString("dd-MM-yyyy");//date.ToString("dd/MM/yyyy");
            //    //dt.Rows[j]["RefDocDate"] = d;
            //    //j++;
            //}
            //(ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).AcceptChanges();
            //dt = (ViewState["FI_ACC_TBankReconcilition_Detail_Dataset"] as DataSet).Tables[0].Copy();

            string FileName = "BankReconciliation_RawData";

            string attachment = "attachment; filename=" + FileName + ".xls";
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("content-disposition", attachment);
            HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
            string sTab = "";
            foreach (DataColumn dc in dt.Columns)
            {
                HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                sTab = "\t";
            }
            HttpContext.Current.Response.Write("\n");
            int i;
            foreach (DataRow dr in dt.Rows)
            {
                sTab = "";
                for (i = 0; i < dt.Columns.Count; i++)
                {
                    HttpContext.Current.Response.Write(sTab + dr[i].ToString());
                    sTab = "\t";
                }
                HttpContext.Current.Response.Write("\n");
            }
            HttpContext.Current.Response.End();
        }
        protected void grdBankReconcilition_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (e.CommandName == RadGrid.ExportToExcelCommandName)
            {
                grdBankReconcilition.MasterTableView.GetColumn("BankDate").Visible = false;
            }
        }
        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (dtpTransactionDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TBankReconciliation), Convert.ToInt32(objLogin_Information.LoginUserID), dtpTransactionDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                //btnSave_Top.Enabled = false;
                dtpTransactionDate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                return;
            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    //btnSave_Top.Enabled = Convert.ToBoolean((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["MM_Tpurchaseorder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                }
            }
        }

        protected void dtpTransactionDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            Page_Locking_Setup();
        }

        protected void btnBankDetails_Click(object sender, EventArgs e)
        {

            if (txtBankCode.Text==""|| txtBankCode.Text == null)
            {
                ajxmngr.Alert("Please Select Bank");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCode);
                return;
            }
            else if (dtpFromDate.SelectedDate==null)
            {
                ajxmngr.Alert("Please Select From Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                return;
            }
            else if (dtpToDate.SelectedDate==null)
            {
                ajxmngr.Alert("Please Select To Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpToDate);
                return ;
            }          
          else
            {
                Set_Bank_Balance();
            }


        }

        protected void grdBankReconcilition_ItemCreated(object sender, GridItemEventArgs e)
        {
              //Below code has been added by amit on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                    if (Convert.ToBoolean((ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcell");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankReconcilition);

                }

            }

        }

        protected void grdAccountEffect_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by amit on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                    if (Convert.ToBoolean((ViewState["FI_ACC_TBankReconciliation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcell");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankReconcilition);

                }

            }
        }
    }
}
