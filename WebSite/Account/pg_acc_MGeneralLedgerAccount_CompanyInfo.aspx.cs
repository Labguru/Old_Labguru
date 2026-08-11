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
using System.Collections;

namespace DentaSoft.Account
{
    public partial class pg_acc_MGeneralLedgerAccount_CompanyInfo : System.Web.UI.Page
    {
        #region Variables_Declaration

        const byte pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration = 0;

        const string pconst_grdOpeningBalance_Edit = "Edit";
        const string pconst_grdOpeningBalance_Delete = "Delete";
        const string pconst_grdOpeningBalance_OpeningBalanceID = "OpeningBalanceID";
        const string pconst_grdOpeningBalance_GeneralLedgerAccountID = "GeneralLedgerAccountID";
        const string pconst_grdOpeningBalance_CompanyID = "CompanyID";
        const string pconst_grdOpeningBalance_Currency = "CurrencyID#";
        const string pconst_grdOpeningBalance_Balance = "OpeningBalance#";
        const string pconst_grdOpeningBalance_DRCR = "CreditDebitID#";
        const string pconst_grdOpeningBalance_Createdby = "Createdby";
        const string pconst_grdOpeningBalance_CreationDate = "CreationDate";
        const string pconst_grdOpeningBalance_ModifyBy = "ModifyBy";
        const string pconst_grdOpeningBalance_ModificationDate = "ModificationDate";

        const int pconst_grdOpeningBalance_ColIndex_Edit = 0;
        const int pconst_grdOpeningBalance_ColIndex_Delete = 1;
        const int pconst_grdOpeningBalance_ColIndex_OpeningBalanceID = 2;
        const int pconst_grdOpeningBalance_ColIndex_GeneralLedgerAccountID = 3;
        const int pconst_grdOpeningBalance_ColIndex_CompanyID = 4;
        const int pconst_grdOpeningBalance_ColIndex_Currency = 5;
        const int pconst_grdOpeningBalance_ColIndex_Balance = 7;
        const int pconst_grdOpeningBalance_ColIndex_DRCR = 8;
        const int pconst_grdOpeningBalance_ColIndex_Createdby = 10;
        const int pconst_grdOpeningBalance_ColIndex_CreationDate = 11;
        const int pconst_grdOpeningBalance_ColIndex_ModifyBy = 12;
        const int pconst_grdOpeningBalance_ColIndex_ModificationDate = 13;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvGeneralLedgerAccountCode.ErrorMessage = (Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvCompanyCode.ErrorMessage = (Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvAccountCurrency.ErrorMessage = (Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdOpeningBalance, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdOpeningBalance, (Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration], BL_Common.Common.Enum_Column_DataType.String, pconst_grdOpeningBalance_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdOpeningBalance_ColIndex_Currency, pconst_grdOpeningBalance_ColIndex_Balance, pconst_grdOpeningBalance_ColIndex_DRCR) == false)
                {
                    ////ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOpeningBalance);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtDateofLastInterestRun.Text != "")
                {
                    if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateofLastInterestRun.Text)).Date <= objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateofLastInterestRun.Text)).Date > objLogin_Information.LoginFinYearEndingDate.Date)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDateofLastInterestRun);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion

        #region Availability_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Availability_Validation()
        {
            try
            {
                // if GLA is Provided then only .. need to do validation ... else any company can be stored..  
                objWS_Account = new WS_DentaSoft.WS_Account();
                int varReturnValue = 0;
                varReturnValue = objWS_Account.ACC_MGeneralLedgerAccount_CompanyConfiguration_Saving_Validation(Convert.ToInt32(hdfGeneralLedgerAccountID.Value), 0, Convert.ToInt32(hdfCompanyID.Value));
                switch (varReturnValue)
                {
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen:
                        {
                            ajxmngr.Alert((Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                Sql_MyDataSet = (DataSet)Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                txtGeneralLedgerAccountCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountCode"].ToString();
                txtGeneralLedgerAccount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccount"].ToString();
                hdfGeneralLedgerAccountID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"].ToString();

                txtCompanyCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompany.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["Company"].ToString();
                hdfCompanyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtAuthorizationGroupCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["AuthorizationGroupCode"].ToString();
                txtAuthorizationGroup.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["AuthorizationGroup"].ToString();
                hdfAuthorizationGroupID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["AuthorizationGroupID"].ToString();

                chkDeactivate.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["BlockForPosting"];
                cmbAccountCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();

                chkOnlyBalanceInLocalCurrency.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["OnlyBalanceInLocalCurrency"];
                chkAvailForJV.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["AvailableForJournalVoucher"];
                chkAllowEntryInOtherCurrency.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["AllowGeneralLedgerEntryInOtherCurrency"];
                chkIsCostCenterMandatory.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["IsCostCenterMandatory"];

                hdfControlAccountTypeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["ControlAccountTypeID"].ToString();

                Set_CostCenter_Mandatory_Enable_Disable();

                txtInterestIndicatorCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["InterestIndicatorCode"].ToString();
                txtInterestIndicator.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["InterestIndicator"].ToString();
                hdfInterestIndicatorID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["InterestIndicatorID"].ToString();

                txtInterestCalculateFrequency.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["Frequency"].ToString());
                cmbFrequencyType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["DurationID"].ToString();

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["DateOfLastInterestRun"].ToString() == "")
                {
                    txtDateofLastInterestRun.Text = "";
                }
                else
                {
                    txtDateofLastInterestRun.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["DateofLastInterestRun"]).ToShortDateString());
                }

                BL_Common.Grid_Common_Function.Clear_Grid(grdOpeningBalance);
                Set_Grid_Value_From_DataSet_OpeningBalance(hdfGeneralLedgerAccountID.Value == "" ? 0 : Convert.ToInt32(hdfGeneralLedgerAccountID.Value), hdfCompanyID.Value == "" ? 0 : Convert.ToInt32(hdfCompanyID.Value), false);
                //*** Screen wise changes

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                Sql_MyDataSet = (DataSet)Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountCode"] = txtGeneralLedgerAccountCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccount"] = txtGeneralLedgerAccount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"] = hdfGeneralLedgerAccountID.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CompanyCode"] = txtCompanyCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["Company"] = txtCompany.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CompanyID"] = hdfCompanyID.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["AuthorizationGroupCode"] = txtAuthorizationGroupCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["AuthorizationGroup"] = txtAuthorizationGroup.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["AuthorizationGroupID"] = Convert.ToInt32(hdfAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizationGroupID.Value);

                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["BlockForPosting"] = chkDeactivate.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbAccountCurrency.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["OnlyBalanceInLocalCurrency"] = chkOnlyBalanceInLocalCurrency.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["AvailableForJournalVoucher"] = chkAvailForJV.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["AllowGeneralLedgerEntryInOtherCurrency"] = chkAllowEntryInOtherCurrency.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["IsCostCenterMandatory"] = chkIsCostCenterMandatory.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["InterestIndicatorCode"] = txtInterestIndicatorCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["InterestIndicator"] = txtInterestIndicator.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["InterestIndicatorID"] = Convert.ToInt32(hdfInterestIndicatorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInterestIndicatorID.Value);

                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["Frequency"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInterestCalculateFrequency.Text.Trim());
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["DurationID"] = cmbFrequencyType.SelectedValue;

                if (txtDateofLastInterestRun.Text == "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["DateOfLastInterestRun"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["DateOfLastInterestRun"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateofLastInterestRun.Text);
                }
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(bool varFromClear, bool varFromSearch)
        {
            try
            {
                //*** Screen wise changes
                if (varFromClear == true)
                {
                    txtGeneralLedgerAccountCode.Text = "";
                    txtGeneralLedgerAccount.Text = "";
                    hdfGeneralLedgerAccountID.Value = "";
                }

                txtAuthorizationGroupCode.Text = "";
                txtAuthorizationGroup.Text = "";
                hdfAuthorizationGroupID.Value = "";

                chkDeactivate.Checked = false;

                chkOnlyBalanceInLocalCurrency.Checked = false;
                chkAllowEntryInOtherCurrency.Checked = false;
                chkAvailForJV.Checked = false;

                txtInterestIndicatorCode.Text = "";
                txtInterestIndicator.Text = "";
                hdfInterestIndicatorID.Value = "";
                //hdfControlAccountTypeID.Value = "";

                txtInterestCalculateFrequency.Text = "";
                cmbFrequencyType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtDateofLastInterestRun.Text = "";

                chkIsCostCenterMandatory.Checked = false;

                Set_CostCenter_Mandatory_Enable_Disable();
                fnSetCompanyInformation(varFromSearch);
                Set_Grid_Value_From_DataSet_OpeningBalance(Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), false);

                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_DataAdapter"] = null;
                Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_DataSet"] = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information//Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_CompanyConfiguration_OpeningBalance(int varGeneralLedgerID, int varCompanyID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromPageLoad == true && varGeneralLedgerID == 0 && varCompanyID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdOpeningBalance);
                    Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
                if (varFromPageLoad == false && varGeneralLedgerID == 0 && varCompanyID == 0)
                {
                    (Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet_Original"] = (Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    SQL_MyDataSet_Detail_Information = objWS_Account.Acc_MGeneralLedgerAccount_CompanyConfiguration_Search_Detail_Information(varGeneralLedgerID, varCompanyID);
                    Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet //Grid New Code

        private void Set_Grid_Value_From_DataSet_OpeningBalance(int varGeneralLedgerAccountID, int varCompanyID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_CompanyConfiguration_OpeningBalance(varGeneralLedgerAccountID, varCompanyID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdOpeningBalance);
                    grdOpeningBalance.DataSource = (DataSet)Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"];
                    grdOpeningBalance.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }


        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtGeneralLedgerAccountCode, txtGeneralLedgerAccountCode.ID, imgbtnGeneralLedgerAccountCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompanyCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtAuthorizationGroupCode, txtAuthorizationGroupCode.ID, imgbtnAuthorizationGroupCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MInterestIndicator, txtInterestIndicatorCode, txtInterestIndicatorCode.ID, imgbtnInterestIndicatorCode.ID, "", 0, "");
        }

        #endregion

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAccountCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFrequencyType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount_CompanyConfiguration, objLogin_Information.LoginLanguageID, true);
        }

        protected void fnSetCompanyInformation(bool varFromSearch)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;
                cmbAccountCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();



                txtCompanyCode.ReadOnly = true;
                txtCompany.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;
            }
            else
            {
                if (varFromSearch == false)
                {
                    hdfCompanyID.Value = "";
                    txtCompanyCode.Text = "";
                    txtCompany.Text = "";
                    cmbAccountCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                    txtCompanyCode.ReadOnly = false;
                    txtCompany.ReadOnly = false;
                    imgbtnCompanyCode.Enabled = true;
                }
            }
        }

        protected void Set_CostCenter_Mandatory_Enable_Disable()
        {
            if (Convert.ToByte(hdfControlAccountTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfControlAccountTypeID.Value) == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Bank_Cash_PTT_Account))
            {
                chkIsCostCenterMandatory.Checked = false;
                chkIsCostCenterMandatory.Enabled = false;
            }
            else
            {
                chkIsCostCenterMandatory.Enabled = true;
            }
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

                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount_CompanyConfiguration, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount_CompanyConfiguration, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmAccMGeneralAccntCompanyConfig);
                  

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    hdfGeneralLedgerAccountID.Value = Request.QueryString["ModuleID"].ToString();
                    txtGeneralLedgerAccountCode.Text = Request.QueryString["Code"].ToString();
                    txtGeneralLedgerAccount.Text = Request.QueryString["Description"].ToString();
                    hdfChartOfAccountID.Value = Request.QueryString["ChartOfAccountID"].ToString();
                    hdfControlAccountTypeID.Value = Request.QueryString["ControlAccountTypeID"].ToString();

                    Set_CostCenter_Mandatory_Enable_Disable();

                    Fill_Combo();
                    Set_Operation_Button();
                    fnSetCompanyInformation(false);
                    Set_Validator_Error_Message();


                    Search_OnChange(Convert.ToInt32((hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value)), Convert.ToInt32((hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value)));
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdOpeningBalance, null);
                    ViewState["Set_Edit_Delete_Column"] = true;

                    Set_Atribute_For_Search_Component_And_Link_Window();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Account = null;
                }
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Availability_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_Account = new WS_DentaSoft.WS_Account();

                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                        int varError_Number = 0;

                        try
                        {
                            //$$$ If Screen is in edit mode then update record
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                DataSet Sql_MyDataSet = new DataSet();
                                Sql_MyDataSet = (DataSet)Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_DataSet"];

                                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                                //*** Screen wise changes for parameters
                                varError_Number = objWS_Account.Acc_MGeneralLedgerAccount_CompanyConfiguration_Update(Convert.ToInt32(hdfGeneralLedgerAccountID.Value),
                                    Convert.ToInt32(hdfCompanyID.Value),
                                   Convert.ToInt32(hdfAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizationGroupID.Value),
                                   Convert.ToByte(cmbAccountCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccountCurrency.SelectedValue),
                                    Convert.ToBoolean(chkDeactivate.Checked),
                                    Convert.ToBoolean(chkOnlyBalanceInLocalCurrency.Checked),
                                    Convert.ToBoolean(chkAvailForJV.Checked),
                                    Convert.ToBoolean(chkAllowEntryInOtherCurrency.Checked), chkIsCostCenterMandatory.Checked,
                                    Convert.ToInt32(hdfInterestIndicatorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInterestIndicatorID.Value),
                                    Convert.ToDecimal(txtInterestCalculateFrequency.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInterestCalculateFrequency.Text.Trim())),
                                    Convert.ToByte(cmbFrequencyType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFrequencyType.SelectedValue),
                                    Convert.ToDateTime(txtDateofLastInterestRun.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateofLastInterestRun.Text))),
                                    (Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] as DataSet));

                                Sql_MyDataSet = null;

                                //$$$ If update into database is sucessful
                                if (varError_Number == 0)
                                {
                                    //$$$ If insert into dataset is sucessful
                                    if (Update_Into_DataSet() == true)
                                    {
                                        //Grid New Code

                                        //Set_Grid_Value_From_DataSet_OpeningBalance(Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), false);

                                        Set_Control_Value_From_DataSet();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    //$$$ If update into dataset is not sucessful
                                    else
                                    {
                                        Clear_Page_Control(false, false);
                                        Set_Operation_Button();

                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                    }
                                }
                                //$$$ If update into database is not sucessful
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
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                                }
                            }
                            //$$$ If Screen is in insert mode then inseert record
                            else
                            {
                                //*** Screen wise changes for parameters
                                varError_Number = objWS_Account.Acc_MGeneralLedgerAccount_CompanyConfiguration_Insert(Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                    Convert.ToInt32(hdfAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizationGroupID.Value),
                                    Convert.ToByte(cmbAccountCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccountCurrency.SelectedValue), (bool)chkDeactivate.Checked,
                                    Convert.ToBoolean(chkOnlyBalanceInLocalCurrency.Checked),
                                    Convert.ToBoolean(chkAvailForJV.Checked),
                                    Convert.ToBoolean(chkAllowEntryInOtherCurrency.Checked), chkIsCostCenterMandatory.Checked,
                                    Convert.ToInt32(hdfInterestIndicatorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInterestIndicatorID.Value),
                                    Convert.ToDecimal(txtInterestCalculateFrequency.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInterestCalculateFrequency.Text.Trim())),
                                    Convert.ToByte(cmbFrequencyType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFrequencyType.SelectedValue),
                                    Convert.ToDateTime(txtDateofLastInterestRun.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtDateofLastInterestRun.Text))),
                                    (Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] as DataSet));

                                //$$$ If insert into database is sucessful
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
                                    Search_OnChange(Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value));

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
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            
                            
                            //$$$ If Screen is in edit mode
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                ajxmngr.Alert(ex.Message);
                                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                            //$$$ If Screen is in insert mode
                            else
                            {
                                ajxmngr.Alert(ex.Message);
                                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }
                        finally
                        {
                            objWS_Account = null;
                        }
                    }
                }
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
                DataSet Sql_MyDataSet = new DataSet();
                Sql_MyDataSet = (DataSet)Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                if ((bool)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["BlockForPosting"] != true)
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    int varError_Number = 0;

                    try
                    {
                        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows.Count;
                        int varDeletedGeneralLedgerAccountID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"];
                        int varDeletedCompanyID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows[pvarDataSet_RowCounter]["CompanyID"];

                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_Account.Acc_MGeneralLedgerAccount_CompanyConfiguration_Delete(varDeletedGeneralLedgerAccountID, varDeletedCompanyID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_DataSet"] = Sql_MyDataSet;

                                //$$$ If only one record was present and that was deleted suceessfully.
                                if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                                {
                                    Clear_Page_Control(false, false);
                                    Set_Operation_Button();
                                }
                                else
                                {
                                    //$$$ If last record was deleted and that was deleted suceessfully.
                                    if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                    {
                                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                    }
                                    Set_Control_Value_From_DataSet();
                                    Set_Operation_Button();

                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                }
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                            }
                        }
                        //$$$ If delete from dataset is not successful
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                        }
                    }
                    catch (Exception ex)
                    {
                        
                        Sql_MyDataSet.RejectChanges();
                        ajxmngr.Alert(ex.Message);
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    }
                    finally
                    {
                        objWS_Account = null;
                        Sql_MyDataSet = null;
                    }
                }
                else
                {
                    ajxmngr.Alert((Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                }
            }
        }

        protected void Search_OnChange(int varGeneralLedgerAccountID, int varCompanyID)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();

            try
            {

                //*** Screen wise changes for parameter
                Sql_MyDataSet = objWS_Account.Acc_MGeneralLedgerAccount_CompanyConfiguration_Search(varGeneralLedgerAccountID, varCompanyID, out SQL_MyDataAdapter);
                //$$$ If in search system found records
                if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                {
                    Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_DataSet"] = Sql_MyDataSet;
                    Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    //lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    Clear_Page_Control(false, true);
                    Set_Operation_Button();
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_DataSet"] = Sql_MyDataSet;

                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control(false, false);
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(false, false);
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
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
                Clear_Page_Control(true, false);
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void MyCustomValidator_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (txtAuthorizationGroupCode.Text == "" && txtAuthorizationGroup.Text == "" && chkDeactivate.Checked == false && cmbAccountCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType && chkOnlyBalanceInLocalCurrency.Checked == false && txtInterestIndicatorCode.Text == "" && txtInterestIndicator.Text == "" && (txtInterestCalculateFrequency.Text == "" || txtInterestCalculateFrequency.Text == BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, BL_Common.Common.Const_Zero_Value_In_String_DataType)) && cmbFrequencyType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType && txtDateofLastInterestRun.Text == "" || (Convert.ToDecimal(txtInterestCalculateFrequency.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInterestCalculateFrequency.Text)) < 0))
            {
                if (Convert.ToDecimal(txtInterestCalculateFrequency.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtInterestCalculateFrequency.Text) < 0)
                {
                    ajxmngr.Alert((Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInterestCalculateFrequency);
                    args.IsValid = false;
                }
                else
                {
                    ajxmngr.Alert((Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorizationGroupCode);
                    args.IsValid = false;
                }
            }
            else if ((Convert.ToDecimal(txtInterestCalculateFrequency.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInterestCalculateFrequency.Text)) != 0) && cmbFrequencyType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFrequencyType);
                args.IsValid = false;
            }
            else if ((Convert.ToDecimal(txtInterestCalculateFrequency.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtInterestCalculateFrequency.Text)) == 0) && cmbFrequencyType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInterestCalculateFrequency);
                args.IsValid = false;
            }
            else
            {
                args.IsValid = true;
            }
        }

        #region Code for Grid

        protected void grdOpeningBalance_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdOpeningBalance.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdOpeningBalance, (Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_MGeneralLedgerAccount_CompanyConfiguration], pconst_grdOpeningBalance_Edit, pconst_grdOpeningBalance_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, null, grdOpeningBalance, pconst_grdOpeningBalance_Balance, pconst_grdOpeningBalance_CreationDate, pconst_grdOpeningBalance_ModificationDate);
        }

        protected void grdOpeningBalance_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdOpeningBalance.DataSource = (DataSet)Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"];
            }
        }

        protected void grdOpeningBalance_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdOpeningBalance, e, BL_Common.Common.Enum_SoftwareComponent.Finance);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdOpeningBalance, e);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdOpeningBalance);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                RadComboBox cmbCurrency = (item[pconst_grdOpeningBalance_Currency].Controls[0] as RadComboBox);
                if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                }

                //(item[pconst_grdOpeningBalance_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdOpeningBalance_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdOpeningBalance_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdOpeningBalance_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,false, Session, item, true, pconst_grdOpeningBalance_Balance, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdOpeningBalance, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdOpeningBalance_Currency].Controls[0] as RadComboBox), (item[pconst_grdOpeningBalance_DRCR].Controls[0] as RadComboBox));
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, item, grdOpeningBalance, pconst_grdOpeningBalance_Balance, pconst_grdOpeningBalance_CreationDate, pconst_grdOpeningBalance_ModificationDate);
            }
        }

        protected void grdOpeningBalance_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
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
                Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] = null;
                Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] = (Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet_Original"] as DataSet).Copy();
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
                    if (grdOpeningBalance.EditItems.Count != 0 || grdOpeningBalance.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"];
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
                                DataSet_Row[pconst_grdOpeningBalance_Delete] = false;
                                DataSet_Row[pconst_grdOpeningBalance_OpeningBalanceID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdOpeningBalance.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdOpeningBalance_Edit] = true;
                                Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }

                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdOpeningBalance.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdOpeningBalance_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdOpeningBalance_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdOpeningBalance_Delete].ToString()));
                    Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_OpeningBalance_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());

            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdOpeningBalance_Currency)
                {
                    ajxmngr.Alert((Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalance, varItemIndex, pconst_grdOpeningBalance_Currency, false);
                }
                else if (varColumnUniqueName == pconst_grdOpeningBalance_Balance)
                {
                    ajxmngr.Alert((Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalance, varItemIndex, pconst_grdOpeningBalance_Balance, false);
                }
                else if (varColumnUniqueName == pconst_grdOpeningBalance_DRCR)
                {
                    ajxmngr.Alert((Session["Acc_MGeneralLedgerAccount_CompanyConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdOpeningBalance, varItemIndex, pconst_grdOpeningBalance_DRCR, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void imgbtnGeneralLedgerAccountCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGeneralLedgerAccountCode_TextChanged(sender, e);
        }

        protected void imgbtnCompanyCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCode_TextChanged(sender, e);
        }

        protected void imgbtnAuthorizationGroupCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAuthorizationGroupCode_TextChanged(sender, e);
        }

        protected void imgbtnInterestIndicatorCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtInterestIndicatorCode_TextChanged(sender, e);
        }

        protected void txtGeneralLedgerAccountCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtGeneralLedgerAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGeneralLedgerAccountCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtGeneralLedgerAccountCode.Text.Trim(), objLogin_Information.NullDate, Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value), 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.None);
            hdfGeneralLedgerAccountID.Value = My_DataRow["ID"].ToString();
            txtGeneralLedgerAccountCode.Text = My_DataRow["Code"].ToString();
            txtGeneralLedgerAccount.Text = My_DataRow["Description"].ToString();
            hdfControlAccountTypeID.Value = My_DataRow["ControlAccountTypeID"].ToString();

            Set_CostCenter_Mandatory_Enable_Disable();

            ViewState["ImageButtonClicked"] = false;
            if (hdfCompanyID.Value != "" && hdfGeneralLedgerAccountID.Value != "")
            {
                Search_OnChange(Convert.ToInt32((hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value)), Convert.ToInt32((hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value)));
            }

            if (hdfGeneralLedgerAccountID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAccountCurrency);
            }
        }

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow, objLogin_Information.LoginPurchaseOrganizationID, objLogin_Information.LoginWarehouseID, txtCompanyCode.Text.Trim(), true, true, 0, 0, BL_Common.Common.Enum_SituationID.None);
            hdfCompanyID.Value = My_DataRow["ID"].ToString();
            txtCompanyCode.Text = My_DataRow["Code"].ToString();
            txtCompany.Text = My_DataRow["Description"].ToString();
            cmbAccountCurrency.SelectedValue = Convert.ToByte(My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"]).ToString();

            //if (hdfCompanyID.Value != "")
            //{
            //    if (Availability_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //    {
            //        hdfCompanyID.Value = "";
            //        txtCompanyCode.Text = "";
            //        txtCompany.Text = "";
            //        cmbAccountCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //    }
            //}
            ViewState["ImageButtonClicked"] = false;
            if (hdfCompanyID.Value != "" && hdfGeneralLedgerAccountID.Value != "")
            {
                Search_OnChange(Convert.ToInt32((hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value)), Convert.ToInt32((hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value)));
            }
        }

        protected void txtAuthorizationGroupCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtAuthorizationGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAuthorizationGroupCode.ID, out My_DataRow);
            hdfAuthorizationGroupID.Value = My_DataRow["ID"].ToString();
            txtAuthorizationGroupCode.Text = My_DataRow["Code"].ToString();
            txtAuthorizationGroup.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (hdfAuthorizationGroupID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorizationGroupCode);
            }
            else
            {
                if (cmbAccountCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAccountCurrency);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkOnlyBalanceInLocalCurrency);
                }
            }
        }

        protected void txtInterestIndicatorCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MInterestIndicator, txtInterestIndicatorCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInterestIndicatorCode.ID, out My_DataRow);

            hdfInterestIndicatorID.Value = My_DataRow["ID"].ToString();
            txtInterestIndicatorCode.Text = My_DataRow["Code"].ToString();
            txtInterestIndicator.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfInterestIndicatorID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInterestIndicatorCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInterestCalculateFrequency);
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

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount_CompanyConfiguration);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                        {
                                            if (varSearchComponent[2].ToString() == txtGeneralLedgerAccountCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfGeneralLedgerAccountID);
                                                varControlArrayList.Add(txtGeneralLedgerAccountCode);
                                                varControlArrayList.Add(txtGeneralLedgerAccount);
                                                varControlArrayList.Add(hdfControlAccountTypeID);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                if (hdfCompanyID.Value != "" && hdfGeneralLedgerAccountID.Value != "")
                                                {
                                                    Search_OnChange(Convert.ToInt32((hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value)), Convert.ToInt32((hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value)));
                                                }
                                                else if (hdfGeneralLedgerAccountID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                                                }
                                                else if (hdfCompanyID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                                }
                                                Set_CostCenter_Mandatory_Enable_Disable();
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
                                                varControlArrayList.Add(cmbAccountCurrency);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfCompanyID.Value != "" && hdfGeneralLedgerAccountID.Value != "")
                                                {
                                                    Search_OnChange(Convert.ToInt32((hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value)), Convert.ToInt32((hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value)));
                                                }
                                                else if (hdfCompanyID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup:
                                        {
                                            if (varSearchComponent[2].ToString() == txtAuthorizationGroupCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfAuthorizationGroupID);
                                                varControlArrayList.Add(txtAuthorizationGroupCode);
                                                varControlArrayList.Add(txtAuthorizationGroup);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfAuthorizationGroupID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorizationGroupCode);
                                                }
                                                else
                                                {
                                                    if (cmbAccountCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAccountCurrency);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkOnlyBalanceInLocalCurrency);
                                                    }
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MInterestIndicator:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInterestIndicatorCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfInterestIndicatorID);
                                                varControlArrayList.Add(txtInterestIndicatorCode);
                                                varControlArrayList.Add(txtInterestIndicator);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfInterestIndicatorID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInterestCalculateFrequency);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInterestIndicatorCode);
                                                }
                                            }
                                        }
                                        break;

                                }

                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";

                            //Search_Component

                        }
                    }
                    break;
            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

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
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        protected void calDateofLastInterestRun_SelectionChanged(object sender, EventArgs e)
        {
            pceDateofLastInterestRun.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calDateofLastInterestRun.SelectedDate.ToShortDateString()));
        }
    }
}
