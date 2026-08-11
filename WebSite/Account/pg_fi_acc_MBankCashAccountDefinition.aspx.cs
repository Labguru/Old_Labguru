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
namespace DentaSoft.Account
{
    public partial class pg_fi_acc_MBankCashAccountDefinition : System.Web.UI.Page
    {
        //*** Replace FI_ACC_MBankCashAccountDefinition With the your table name
        //*** Replace WS_Account With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_BankCashAccountDefinition = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;

        int pvarDataSet_RowCounter;

        /// Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdAccountDefinationInformtaion_Edit = "Edit";
        const string pconst_grdAccountDefinationInformtaion_Delete = "Delete";
        const string pconst_grdAccountDefinationInformtaion_BankCashAccountDefinitionDetailID = "BankCashAccountDefinitionDetailID";
        const string pconst_grdAccountDefinationInformtaion_BankCashAccountDefinitionID = "BankCashAccountDefinitionID";
        const string pconst_grdAccountDefinationInformtaion_AccountDefinationUsageTypeID = "AccountDefinationUsageTypeID#";
        const string pconst_grdAccountDefinationInformtaion_AccountDefinationUsageType = "AccountDefinationUsageType";
        const string pconst_grdAccountDefinationInformtaion_ChartOfAccountID = "ChartOfAccountID#";
        const string pconst_grdAccountDefinationInformtaion_ChartOfAccountCode = "ChartOfAccountCode@";
        const string pconst_grdAccountDefinationInformtaion_ChartOfAccount = "ChartOfAccount$";
        const string pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountID = "GeneralLedgerAccountID#";
        const string pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdAccountDefinationInformtaion_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdAccountDefinationInformtaion_CurrencyID = "CurrencyID";
        const string pconst_grdAccountDefinationInformtaion_Currency = "Currency";
        const string pconst_grdAccountDefinationInformtaion_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdAccountDefinationInformtaion_EffectiveFrom_Old = "EffectiveFrom_Old";
        const string pconst_grdAccountDefinationInformtaion_EffectiveTo = "EffectiveTo";
        const string pconst_grdAccountDefinationInformtaion_Createdby = "Createdby";
        const string pconst_grdAccountDefinationInformtaion_CreationDate = "CreationDate";
        const string pconst_grdAccountDefinationInformtaion_ModifyBy = "ModifyBy";
        const string pconst_grdAccountDefinationInformtaion_ModificationDate = "ModificationDate";

        const string pconst_grdAccountDefinationInformtaion_EffectiveFrom_TextBoxID = "txtEffectiveFrom";
        const string pconst_grdAccountDefinationInformtaion_EffectiveFrom_CalendarID = "calEffectiveFrom";

        const string pconst_grdAccountDefinationInformtaion_EffectiveTo_TextBoxID = "txtEffectiveTo";
        const string pconst_grdAccountDefinationInformtaion_EffectiveTo_CalendarID = "calEffectiveTo";

        //*** Changes required grid column index constants

        const int pconst_grdAccountDefinationInformtaion_ColIndex_Edit = 0;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_Delete = 1;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_BankCashAccountDefinitionDetailID = 2;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_BankCashAccountDefinitionID = 3;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_AccountDefinationUsageTypeID = 4;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_AccountDefinationUsageType = 5;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_ChartOfAccountID = 6;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_ChartOfAccountCode = 7;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_ChartOfAccount = 8;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_GeneralLedgerAccountID = 9;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_GeneralLedgerAccountCode = 10;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_GeneralLedgerAccount = 11;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_CurrencyID = 12;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_Currency = 13;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_EffectiveFrom = 14;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_EffectiveTo = 15;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_Createdby = 16;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_CreationDate = 17;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_ModifyBy = 18;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_ModificationDate = 19;

        ///Grid New Code

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvcmbAccountType.ErrorMessage = (Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["FI_ACC_MBankCashAccountDefinition_DataSet"] as DataSet) == null ? null : (Session["FI_ACC_MBankCashAccountDefinition_DataSet"] as DataSet).Tables[pconstDataSet_Table_BankCashAccountDefinition]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        protected void dsControlAccountType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsControlAccountType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_FI_accountdefinationusagetype, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, objLogin_Information.LoginLanguageID, true);
        }


        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAccountDefinationInformtaion, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_Acc_MBankCashAccountDefinition_Detail"] as DataSet).Tables[0], pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountID, pconst_grdAccountDefinationInformtaion_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountDefinationInformtaion);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Date_Information_With_Repeated_Column(Session, ajxmngr, grdAccountDefinationInformtaion, (Session["FI_Acc_MBankCashAccountDefinition_Detail"] as DataSet).Tables[pconstDataSet_Table_BankCashAccountDefinition], pconst_grdAccountDefinationInformtaion_ColIndex_EffectiveFrom, grdAccountDefinationInformtaion.Columns[pconst_grdAccountDefinationInformtaion_ColIndex_EffectiveFrom].UniqueName, pconst_grdAccountDefinationInformtaion_ColIndex_EffectiveTo, grdAccountDefinationInformtaion.Columns[pconst_grdAccountDefinationInformtaion_ColIndex_EffectiveTo].UniqueName, pconst_grdAccountDefinationInformtaion_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAccountDefinationInformtaion_ColIndex_AccountDefinationUsageTypeID, pconst_grdAccountDefinationInformtaion_ColIndex_ChartOfAccountID, pconst_grdAccountDefinationInformtaion_ColIndex_CurrencyID) == false)
                {
                    // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountDefinationInformtaion);
                    BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAccountDefinationInformtaion, 0, pconst_grdAccountDefinationInformtaion_EffectiveFrom, "txtEffectiveFrom", true);
                    ViewState["Set_Edit_Delete_Column"] = true;
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //try
                //{
                //    DataSet Sql_MyDataSet = (Session["FI_Acc_MBankCashAccountDefinition_Detail"] as DataSet);
                //    for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                //    {
                //        if (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_Delete]) == false)
                //        {
                //            if (Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_EffectiveFrom_Old] == DBNull.Value)
                //            {
                //                if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_EffectiveFrom.Remove(pconst_grdAccountDefinationInformtaion_EffectiveFrom.IndexOf("#"))]) < BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).Date)
                //                {
                //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDefinationInformtaion, i, pconst_grdAccountDefinationInformtaion_EffectiveFrom, true);
                //                    ajxmngr.Alert((Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //                if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_EffectiveFrom.Remove(pconst_grdAccountDefinationInformtaion_EffectiveFrom.IndexOf("#"))]) <= objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_EffectiveFrom.Remove(pconst_grdAccountDefinationInformtaion_EffectiveFrom.IndexOf("#"))]) > objLogin_Information.LoginFinYearEndingDate.Date)
                //                {
                //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDefinationInformtaion, i, pconst_grdAccountDefinationInformtaion_EffectiveFrom, true);
                //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //            }
                //            else if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_EffectiveFrom.Remove(pconst_grdAccountDefinationInformtaion_EffectiveFrom.IndexOf("#"))]) != Convert.ToDateTime(Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_EffectiveFrom_Old]) ? objLogin_Information.NullDate : Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_EffectiveFrom_Old]))
                //            {
                //                if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_EffectiveFrom.Remove(pconst_grdAccountDefinationInformtaion_EffectiveFrom.IndexOf("#"))]) < BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).Date)
                //                {
                //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDefinationInformtaion, i, pconst_grdAccountDefinationInformtaion_EffectiveFrom, true);
                //                    ajxmngr.Alert((Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //                if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_EffectiveFrom.Remove(pconst_grdAccountDefinationInformtaion_EffectiveFrom.IndexOf("#"))]) <= objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_EffectiveFrom.Remove(pconst_grdAccountDefinationInformtaion_EffectiveFrom.IndexOf("#"))]) > objLogin_Information.LoginFinYearEndingDate.Date)
                //                {
                //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDefinationInformtaion, i, pconst_grdAccountDefinationInformtaion_EffectiveFrom, true);
                //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //            }
                //        }
                //    }
                //}
                //catch
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Set_Grid_Value_From_DataSet_FirstTime()
        {
            DataSet SQL_My_DataSet;
            try
            {
                SQL_My_DataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAccountDefinationInformtaion);
                Session["FI_Acc_MBankCashAccountDefinition_Detail"] = SQL_My_DataSet;
                grdAccountDefinationInformtaion.DataSource = (DataSet)Session["FI_Acc_MBankCashAccountDefinition_Detail"];
                grdAccountDefinationInformtaion.DataBind();
            }
            catch (Exception ex)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                throw ex;
            }
            finally
            {
                SQL_My_DataSet = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varBankCashAccountDefinitionID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromClearScreen == true)
                {
                    (Session["FI_Acc_MBankCashAccountDefinition_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["FI_Acc_MBankCashAccountDefinition_Detail_Original"] = (Session["FI_Acc_MBankCashAccountDefinition_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_ACC_MBankCashAccountDefinition_Search_Detail_Information(varBankCashAccountDefinitionID);

                    Session["FI_Acc_MBankCashAccountDefinition_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_Acc_MBankCashAccountDefinition_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(int varBankCashAccountDefinitionID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varBankCashAccountDefinitionID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdAccountDefinationInformtaion);
                    grdAccountDefinationInformtaion.DataSource = (DataSet)Session["FI_Acc_MBankCashAccountDefinition_Detail"];
                    grdAccountDefinationInformtaion.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());

            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_ACC_MBankCashAccountDefinition_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                ViewState["BankCashAccountDefinitionID"] = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankCashAccountDefinitionID"];
                cmbAccountType.SelectedValue = Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankCashID"]).ToString();
                if (cmbAccountType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Bank).ToString())
                {
                    hdfBankDetailID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankDetailID"].ToString();
                    txtCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankDetailCode"].ToString();
                    txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankDetail"].ToString();
                    cmbCurrency.SelectedValue = Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankDetailCurrencyID"]).ToString();

                    hdfCashDetailID.Value = "";
                }
                else if (cmbAccountType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Cash).ToString())
                {
                    hdfCashDetailID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["CashDetailID"].ToString();
                    txtCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["CashDetailCode"].ToString();
                    txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["CashDetail"].ToString();
                    cmbCurrency.SelectedValue = Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["CashDetailCurrencyID"]).ToString();

                    hdfBankDetailID.Value = "";
                }

                cmbAccountType.Enabled = false;
                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["Remark"].ToString();


                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition)] = null;
                ViewState["SetEditDeleteColumn"] = true;
                Set_Grid_Value_From_DataSet((int)ViewState["BankCashAccountDefinitionID"], false);


                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());


                //lblCreationDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["CreationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                //lblModificationDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["ModificationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows.Count.ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAccountType);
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

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            if (cmbAccountType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Bank).ToString())
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            }
            else if (cmbAccountType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Cash).ToString())
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            }
            else if (cmbAccountType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            }
        }
        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_ACC_MBankCashAccountDefinition_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankCashID"] = cmbAccountType.SelectedValue;
                if (cmbAccountType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Bank).ToString())
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankDetailID"] = hdfBankDetailID.Value;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankDetailCode"] = txtCode.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankDetail"] = txtDescription.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankDetailCurrencyID"] = cmbCurrency.SelectedValue;

                }
                else if (cmbAccountType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Cash).ToString())
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["CashDetailID"] = hdfCashDetailID.Value;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["CashDetailCode"] = txtCode.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["CashDetail"] = txtDescription.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["CashDetailCurrencyID"] = cmbCurrency.SelectedValue;
                }


                Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text;

                Sql_MyDataSet.AcceptChanges();
                Session["FI_ACC_MBankCashAccountDefinition_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter].Delete();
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

        private void Clear_Page_Control()
        {
            try
            {
                txtCode.Text = "";
                txtDescription.Text = "";
                hdfCashDetailID.Value = "";
                hdfBankDetailID.Value = "";
                cmbAccountType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbAccountType.Enabled = true;

                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtRemark.Text = "";

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";


                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["Search_From_TextChange"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["FI_ACC_MBankCashAccountDefinition_DataAdapter"] = null;
                Session["FI_ACC_MBankCashAccountDefinition_DataSet"] = null;


                ViewState["BankCashAccountDefinitionID"] = 0;
                ViewState["SetEditDeleteColumn"] = true;


                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition)] = null;

                BL_Common.Grid_Common_Function.Clear_Grid(grdAccountDefinationInformtaion);
                Set_Grid_Value_From_DataSet((int)ViewState["BankCashAccountDefinitionID"], true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAccountType);

            }
            catch (Exception ex)
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Saving_Validation_For_Multilanguage

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation_For_Multilanguage()
        {
            DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition)] as DataSet);
            if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition), Convert.ToInt32(ViewState["BankCashAccountDefinitionID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition)] = SQL_MyDataSet_MultiLanguage_Information;
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition) + ",'" + ViewState["BankCashAccountDefinitionID"].ToString() + "',0,0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition) + ",'" + ViewState["BankCashAccountDefinitionID"].ToString() + "',0,0,true,0)", true);
        }

        protected void cmbAccountType_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Atribute_For_Search_Component_And_Link_Window();
            if (txtCode.Text != "" || grdAccountDefinationInformtaion.Items.Count > 0)
            {
                hdfBankDetailID.Value = "";
                hdfCashDetailID.Value = "";
                txtDescription.Text = "";
                txtCode.Text = "";
                txtRemark.Text = "";
                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                if ((Session["FI_Acc_MBankCashAccountDefinition_Detail"] as DataSet) != null && (Session["FI_Acc_MBankCashAccountDefinition_Detail"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    (Session["FI_Acc_MBankCashAccountDefinition_Detail"] as DataSet).Tables[0].Rows.Clear();
                }

                BL_Common.Grid_Common_Function.Clear_Grid(grdAccountDefinationInformtaion);
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
        }

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);

            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                objWS_Account = new WS_DentaSoft.WS_Account();
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, hlnkHelp);

                    {
                        // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMBankCashAccountDefinition);
                    }
                    ViewState["BankCashAccountDefinitionID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["SetEditDeleteColumn"] = true;
                    ViewState["Search_From_TextChange"] = false;

                    Set_Validator_Error_Message();
                    Fill_Combo();
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Set_Grid_Value_From_DataSet_FirstTime();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAccountType);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAccountDefinationInformtaion, null);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Account = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    string varBankCashAccountDefinitionCode;
                    int varError_Number = 0;

                    try
                    {
                        if (Saving_Validation_For_Multilanguage() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            //$$$ If Screen is in edit mode then update record
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                DataSet Sql_MyDataSet = new DataSet();
                                Sql_MyDataSet = (DataSet)Session["FI_ACC_MBankCashAccountDefinition_DataSet"];
                                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                                varError_Number = objWS_Account.FI_ACC_MBankCashAccountDefinition_Update(
                                    (int)Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankCashAccountDefinitionID"],
                                    Convert.ToByte(cmbAccountType.SelectedValue),
                                    Convert.ToInt32(hdfBankDetailID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankDetailID.Value),
                                    Convert.ToInt32(hdfCashDetailID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashDetailID.Value),
                                    txtRemark.Text.Trim(),
                                    false,
                                    (Session["FI_Acc_MBankCashAccountDefinition_Detail"] as DataSet),
                                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition)] as DataSet).Copy()));
                                Sql_MyDataSet = null;

                                //$$$ If update into database is sucessful
                                if (varError_Number == 0)
                                {
                                    //$$$ If insert into dataset is sucessful
                                    if (Update_Into_DataSet())
                                    {
                                        //$$$ If update suceesful then search for detail information again. as PER GENERAL TESTING FINAL
                                        Set_Control_Value_From_DataSet();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    //$$$ If update into dataset is not sucessful
                                    else
                                    {
                                        Clear_Page_Control();
                                        Set_Operation_Button();

                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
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
                                }
                            }
                            //$$$ If Screen is in insert mode then inseert record
                            else
                            {
                                //*** Screen wise changes for parameters
                                varError_Number = objWS_Account.FI_ACC_MBankCashAccountDefinition_Insert(
                                    Convert.ToByte(cmbAccountType.SelectedValue),
                                    Convert.ToInt32(hdfBankDetailID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankDetailID.Value),
                                    Convert.ToInt32(hdfCashDetailID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashDetailID.Value),
                                    txtRemark.Text.Trim(),
                                    false,
                                    (Session["FI_Acc_MBankCashAccountDefinition_Detail"] as DataSet),
                                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition)] as DataSet).Copy()),
                                    out varBankCashAccountDefinitionCode);

                                //$$$ If insert into database is sucessful
                                if (varError_Number == 0)
                                {
                                    Clear_Page_Control();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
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
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {


                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert(ex.Message);
                            // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert(ex.Message);
                            //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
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

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {

                SearchResult = objWS_Account.FI_ACC_MBankCashAccountDefinition_Search(
                    Convert.ToByte(cmbAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccountType.SelectedValue),
                    Convert.ToInt32(hdfBankDetailID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankDetailID.Value),
                    Convert.ToInt32(hdfCashDetailID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashDetailID.Value),
                    txtRemark.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);


                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["FI_ACC_MBankCashAccountDefinition_DataSet"] = Sql_MyDataSet;
                    Session["FI_ACC_MBankCashAccountDefinition_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    // this event is called from two actions btnsearch click and text change of account so need to clear the grid  
                    // if no data exists for the passed parameter then here we are clearing the existing_grid data....
                    txtRemark.Text = "";
                    Set_Grid_Value_From_DataSet((int)ViewState["BankCashAccountDefinitionID"], true);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);

                    if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) != true)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {


                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_Account = null;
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
                //objWS_Account = new MetaCube.WebRef_Admin.WS_Account();
                objWS_Account = new WS_DentaSoft.WS_Account();

                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();


                try
                {
                    Sql_MyDataSet = (DataSet)Session["FI_ACC_MBankCashAccountDefinition_DataSet"];


                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows.Count;

                    int varDeletedBankCashAccountDefinitionID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankCashAccountDefinitionID"]; ;

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.FI_ACC_MBankCashAccountDefinition_Delete(varDeletedBankCashAccountDefinitionID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["FI_ACC_MBankCashAccountDefinition_DataSet"] = Sql_MyDataSet;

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
                                Set_Control_Value_From_DataSet();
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
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                    }
                }
                catch (Exception ex)
                {


                    Sql_MyDataSet.RejectChanges();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                }
                finally
                {
                    objWS_Account = null;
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

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
            }
            finally
            {

            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
            }
            finally
            {

            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();


            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_ACC_MBankCashAccountDefinition_DataSet"];


                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Page_Control();
            Set_Operation_Button();

        }


        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {

                DataSet Sql_MyDataSet = new DataSet();

                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                try
                {

                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_ACC_MBankCashAccountDefinition_DataAdapter"];

                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_ACC_MBankCashAccountDefinition_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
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
                catch (Exception ex)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                }
                finally
                {
                    Sql_MyDataSet = null;

                    SQL_MyDataAdapter = null;
                }
            }
            //$$$ If Screen in insert mode
            else
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
        }

        protected void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAccountType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_bankcash, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.

        protected void grdAccountDefinationInformtaion_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["SetEditDeleteColumn"] == true)
            {
                for (int i = 0; i < grdAccountDefinationInformtaion.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAccountDefinationInformtaion, (Session["FI_Acc_MBankCashAccountDefinition_Detail"] as DataSet).Tables[pconstDataSet_Table_BankCashAccountDefinition], pconst_grdAccountDefinationInformtaion_Edit, pconst_grdAccountDefinationInformtaion_Delete, i);

                    //for (int j = 0; j < (grdAccountDefinationInformtaion.Items[i][grdAccountDefinationInformtaion.Columns[pconst_grdAccountDefinationInformtaion_ColIndex_EffectiveFrom].UniqueName].Controls.Count); j++)
                    //{
                    //    if ((grdAccountDefinationInformtaion.Items[i][grdAccountDefinationInformtaion.Columns[pconst_grdAccountDefinationInformtaion_ColIndex_EffectiveFrom].UniqueName].Controls[j] is TextBox))
                    //    {
                    //        if ((grdAccountDefinationInformtaion.Items[i][grdAccountDefinationInformtaion.Columns[pconst_grdAccountDefinationInformtaion_ColIndex_EffectiveFrom].UniqueName].Controls[j] as TextBox).Text != "")
                    //        {
                    //            (grdAccountDefinationInformtaion.Items[i][grdAccountDefinationInformtaion.Columns[pconst_grdAccountDefinationInformtaion_ColIndex_EffectiveFrom].UniqueName].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdAccountDefinationInformtaion.Items[i][grdAccountDefinationInformtaion.Columns[pconst_grdAccountDefinationInformtaion_ColIndex_EffectiveFrom].UniqueName].Controls[j] as TextBox).Text)).ToShortDateString());
                    //        }
                    //    }

                    //}
                    //for (int j = 0; j < (grdAccountDefinationInformtaion.Items[i][grdAccountDefinationInformtaion.Columns[pconst_grdAccountDefinationInformtaion_ColIndex_EffectiveTo].UniqueName].Controls.Count); j++)
                    //{
                    //    if ((grdAccountDefinationInformtaion.Items[i][grdAccountDefinationInformtaion.Columns[pconst_grdAccountDefinationInformtaion_ColIndex_EffectiveTo].UniqueName].Controls[j] is TextBox))
                    //    {
                    //        if ((grdAccountDefinationInformtaion.Items[i][grdAccountDefinationInformtaion.Columns[pconst_grdAccountDefinationInformtaion_ColIndex_EffectiveTo].UniqueName].Controls[j] as TextBox).Text != "")
                    //        {
                    //            (grdAccountDefinationInformtaion.Items[i][grdAccountDefinationInformtaion.Columns[pconst_grdAccountDefinationInformtaion_ColIndex_EffectiveTo].UniqueName].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdAccountDefinationInformtaion.Items[i][grdAccountDefinationInformtaion.Columns[pconst_grdAccountDefinationInformtaion_ColIndex_EffectiveTo].UniqueName].Controls[j] as TextBox).Text)).ToShortDateString());
                    //        }
                    //    }

                    //}
                }
                ViewState["SetEditDeleteColumn"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdAccountDefinationInformtaion, pconst_grdAccountDefinationInformtaion_CreationDate, pconst_grdAccountDefinationInformtaion_ModificationDate);
        }

        protected void grdAccountDefinationInformtaion_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAccountDefinationInformtaion.DataSource = ((DataSet)Session["FI_Acc_MBankCashAccountDefinition_Detail"]);
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.

        protected void grdAccountDefinationInformtaion_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAccountDefinationInformtaion, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAccountDefinationInformtaion, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdAccountDefinationInformtaion);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                //(item[pconst_grdAccountDefinationInformtaion_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdAccountDefinationInformtaion_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdAccountDefinationInformtaion_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdAccountDefinationInformtaion_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdAccountDefinationInformtaion, pconst_grdAccountDefinationInformtaion_CreationDate, pconst_grdAccountDefinationInformtaion_ModificationDate);


                if ((item[pconst_grdAccountDefinationInformtaion_ChartOfAccountCode].Controls[0] as TextBox).Text == "")
                {
                    (item[pconst_grdAccountDefinationInformtaion_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginCompanyChartOfAccountID.ToString();
                    (item[pconst_grdAccountDefinationInformtaion_ChartOfAccountCode].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyChartOfAccountCode.ToString();
                    (item[pconst_grdAccountDefinationInformtaion_ChartOfAccount].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyChartOfAccount.ToString();
                }

                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdAccountDefinationInformtaion, pconst_grdAccountDefinationInformtaion_EffectiveFrom, pconst_grdAccountDefinationInformtaion_EffectiveFrom_TextBoxID, pconst_grdAccountDefinationInformtaion_EffectiveFrom_CalendarID);
                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdAccountDefinationInformtaion, pconst_grdAccountDefinationInformtaion_EffectiveTo, pconst_grdAccountDefinationInformtaion_EffectiveTo_TextBoxID, pconst_grdAccountDefinationInformtaion_EffectiveTo_CalendarID);

                RadComboBox cmbUsage = (item[pconst_grdAccountDefinationInformtaion_AccountDefinationUsageTypeID].Controls[0] as RadComboBox);
                if (cmbAccountType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Bank).ToString())
                {
                    foreach (RadComboBoxItem itm in cmbUsage.Items)
                    {
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank).ToString())
                        {
                            itm.Enabled = true;
                        }
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank_charge).ToString())
                        {
                            itm.Enabled = true;
                        }
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Cash).ToString())
                        {
                            itm.Enabled = false;
                        }
                    }

                }
                else if (cmbAccountType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Cash).ToString())
                {
                    foreach (RadComboBoxItem itm in cmbUsage.Items)
                    {
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank).ToString())
                        {
                            itm.Enabled = false;
                        }
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank_charge).ToString())
                        {
                            itm.Enabled = false;
                        }
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Cash).ToString())
                        {
                            itm.Enabled = true;
                        }
                    }
                }


                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountDefinationInformtaion, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAccountDefinationInformtaion_AccountDefinationUsageTypeID].Controls[0] as RadComboBox), (item[pconst_grdAccountDefinationInformtaion_EffectiveTo].FindControl("txtEffectiveTo") as TextBox));
            }
            //if (e.Item is GridCommandItem)
            //{
            //    hdfFixedColumnText1.Value = pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode + "," + pconst_grdAccountDefinationInformtaion_GeneralLedgerAccount + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //    BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);


            //}
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.

        protected void grdAccountDefinationInformtaion_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["AccountDefinationInformationCommon"] = e;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartOfAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartOfAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtChartOfAccountCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartOfAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformtaion_ChartOfAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformtaion.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartOfAccount].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartOfAccount].Controls[0] as TextBox).TextChanged += new EventHandler(txtChartOfAccountCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartOfAccount].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformtaion_ChartOfAccount.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformtaion.ID);
                }

                ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralLedgerAccountCode_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdAccountDefinationInformtaion.Columns[pconst_grdAccountDefinationInformtaion_ColIndex_GeneralLedgerAccount].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformtaion.ID);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdAccountDefinationInformtaion.Columns[pconst_grdAccountDefinationInformtaion_ColIndex_GeneralLedgerAccount].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformtaion.ID);

                ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbAccountDefinationUsageType_SelectedIndexChanged);
            }
        }


        protected void grdAccountDefinationInformtaion_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (e.CommandName == RadGrid.InitInsertCommandName)
            {
                // to store data in grid Commision grp is mandatory as based on Commision grp search is getting called and grid is agIN set... 
                if (txtCode.Text == "")
                {
                    ajxmngr.Alert((Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    e.Canceled = true;
                }
            }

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
                Session["FI_Acc_MBankCashAccountDefinition_Detail"] = null;
                Session["FI_Acc_MBankCashAccountDefinition_Detail"] = (Session["FI_Acc_MBankCashAccountDefinition_Detail_Original"] as DataSet).Copy();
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
                ViewState["SetEditDeleteColumn"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdAccountDefinationInformtaion.EditItems.Count != 0 || grdAccountDefinationInformtaion.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdAccountDefinationInformtaion_AccountDefinationUsageTypeID)
                {
                    ajxmngr.Alert((Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDefinationInformtaion, varItemIndex, pconst_grdAccountDefinationInformtaion_AccountDefinationUsageTypeID, false);
                }
                if (varColumnUniqueName == pconst_grdAccountDefinationInformtaion_ChartOfAccountID)
                {
                    ajxmngr.Alert((Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDefinationInformtaion, varItemIndex, pconst_grdAccountDefinationInformtaion_ChartOfAccountCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDefinationInformtaion, varItemIndex, pconst_grdAccountDefinationInformtaion_ChartOfAccount, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountID)
                {
                    ajxmngr.Alert((Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDefinationInformtaion, varItemIndex, pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDefinationInformtaion, varItemIndex, pconst_grdAccountDefinationInformtaion_GeneralLedgerAccount, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdAccountDefinationInformtaion_EffectiveFrom)
                {
                    ajxmngr.Alert((Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    //BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAccountDefinationInformtaion, varItemIndex, pconst_grdAccountDefinationInformtaion_EffectiveFrom, "txtEffectiveFrom", false);
                    //BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDefinationInformtaion, varItemIndex, pconst_grdAccountDefinationInformtaion_EffectiveFrom, false);
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountDefinationInformtaion, varItemIndex, pconst_grdAccountDefinationInformtaion_EffectiveFrom);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        //multilanguage
        //Grid New Code

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_Acc_MBankCashAccountDefinition_Detail"];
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
                        if (e.Item.OwnerTableView.IsItemInserted)
                        {
                            DataSet_Row[pconst_grdAccountDefinationInformtaion_Delete] = false;
                            DataSet_Row[pconst_grdAccountDefinationInformtaion_BankCashAccountDefinitionDetailID] = 0;
                            DataSet_Row[pconst_grdAccountDefinationInformtaion_CurrencyID] = Convert.ToByte(cmbCurrency.SelectedValue);

                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                            Session["FI_Acc_MBankCashAccountDefinition_Detail"] = SQL_MyDataSet_Detail_Information;
                        }
                        else
                        {
                            DataSet_Row[pconst_grdAccountDefinationInformtaion_Edit] = true;
                            Session["FI_Acc_MBankCashAccountDefinition_Detail"] = SQL_MyDataSet_Detail_Information;
                        }
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAccountDefinationInformtaion.Items.Count + " );", true);
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_Acc_MBankCashAccountDefinition_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformtaion_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformtaion_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformtaion_Delete].ToString()));
                    Session["FI_Acc_MBankCashAccountDefinition_Detail"] = SQL_MyDataSet_Detail_Information;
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

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbAccountType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (cmbAccountType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Bank).ToString())
                {
                    DataRow My_DataRow;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
                    ViewState["ImageButtonClicked"] = false;

                    hdfBankDetailID.Value = My_DataRow["ID"].ToString();
                    txtCode.Text = My_DataRow["Code"].ToString();
                    txtDescription.Text = My_DataRow["Description"].ToString();
                    cmbCurrency.SelectedValue = Convert.ToByte(My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"]).ToString();
                    ViewState["Search_From_TextChange"] = true;
                    if (hdfBankDetailID.Value != "")
                    {
                        btnSearch_Click(sender, e);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                }

                else if (cmbAccountType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_bankcash.Cash).ToString())
                {
                    DataRow My_DataRow;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
                    ViewState["ImageButtonClicked"] = false;

                    hdfCashDetailID.Value = My_DataRow["ID"].ToString();
                    txtCode.Text = My_DataRow["Code"].ToString();
                    txtDescription.Text = My_DataRow["Description"].ToString();
                    cmbCurrency.SelectedValue = Convert.ToByte(My_DataRow["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["CurrencyID"]).ToString();

                    ViewState["Search_From_TextChange"] = true;


                    if (hdfCashDetailID.Value != "")
                    {
                        btnSearch_Click(sender, e);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                }
            }
            else
            {
                ajxmngr.Alert((Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAccountType);
            }
        }


        protected void txtGeneralLedgerAccountCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            int varChartOfAccountID = Convert.ToInt32((varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text);
            byte varAccountDefinitionUsageTypeID = Convert.ToByte((varGridEditableItem[pconst_grdAccountDefinationInformtaion_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).SelectedValue);
            if (varChartOfAccountID != 0 && varAccountDefinitionUsageTypeID != 0)
            {
                DataRow My_DataRow;
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Five, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text, objLogin_Information.NullDate, varChartOfAccountID, 0, 0, varAccountDefinitionUsageTypeID, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Five);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                    ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch,
                    (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode.ToString()),
                    out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                    objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID,
                    BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Bank_Cash_PTT_Account, false, 0, 0, 0);

                (varGridEditableItem[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                hdfSearchComponent.Value = "";
                ViewState["SearchComponentButtonClicked"] = false;

                if ((varGridEditableItem[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_EffectiveFrom].FindControl("txtEffectiveFrom") as TextBox));
                    BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdAccountDefinationInformtaion, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccount].Controls[0] as TextBox).Text);

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
            }
            else
            {
                if (varAccountDefinitionUsageTypeID == 0)
                {
                    ajxmngr.Alert((Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_AccountDefinationUsageTypeID].Controls[0] as RadComboBox));
                }
                else if (varChartOfAccountID == 0)
                {
                    ajxmngr.Alert((Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartOfAccountCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartOfAccount].Controls[0] as TextBox));
                    }
                }
            }

        }

        protected void txtChartOfAccountCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformtaion_ChartOfAccountCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.ToString(), false, false, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformtaion_ChartOfAccountCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartOfAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartOfAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode].Controls[0] as TextBox));

                (varGridEditableItem[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartOfAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartOfAccount].Controls[0] as TextBox));
                }
            }

        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition);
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

                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfBankDetailID);
                                                varControlArrayList.Add(txtCode);
                                                varControlArrayList.Add(txtDescription);
                                                varControlArrayList.Add(cmbCurrency);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                if (hdfBankDetailID.Value != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCashDetailID);
                                                varControlArrayList.Add(txtCode);
                                                varControlArrayList.Add(txtDescription);
                                                varControlArrayList.Add(cmbCurrency);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                if (hdfCashDetailID.Value != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdAccountDefinationInformtaion.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdAccountDefinationInformtaion_ChartOfAccountCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartOfAccountID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartOfAccountCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartOfAccount].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                                        //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        Session["AccountDefinationInformationCommon"] = null;
                                                        hdfSearchComponent.Value = "";

                                                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                                                        objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                                                        if (((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode].Controls[0] as TextBox));

                                                            ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartOfAccountCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartOfAccount].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    Session["AccountDefinationInformationCommon"] = null;
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {

                                                if (varSearchComponent_Grid[2] == grdAccountDefinationInformtaion.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccount].Controls[0] as TextBox);

                                                        //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.None);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        Session["AccountDefinationInformationCommon"] = null;
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_EffectiveFrom].FindControl("txtEffectiveFrom") as TextBox));
                                                            BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdAccountDefinationInformtaion, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccount].Controls[0] as TextBox).Text);
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    Session["AccountDefinationInformationCommon"] = null;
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

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtChartOfAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartOfAccountCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtChartOfAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartOfAccount].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtGeneralLedgerAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtGeneralLedgerAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccount].Controls[0] as TextBox), e);
                    }
                }

            }
        }

        protected void cmbAccountDefinationUsageType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            (varGridEditableItem[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountDefinationInformtaion_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.MultiLanguageSupported == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartOfAccountCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartOfAccount].Controls[0] as TextBox));
            }
        }


        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        //protected void calEffectiveFrom_SelectionChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    PopupControlExtender pceEffectiveFrom = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceEffectiveFrom");
        //    pceEffectiveFrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdAccountDefinationInformtaion_EffectiveTo].FindControl("txtEffectiveTo") as TextBox));
        //}
        //protected void txtEffectiveFrom_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";

        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdAccountDefinationInformtaion_EffectiveTo].FindControl("txtEffectiveTo") as TextBox));
        //            (itm[pconst_grdAccountDefinationInformtaion_EffectiveFrom].FindControl("calEffectiveFrom") as Calendar).SelectedDate = varSelectedDate;
        //            (itm[pconst_grdAccountDefinationInformtaion_EffectiveFrom].FindControl("calEffectiveFrom") as Calendar).VisibleDate = varSelectedDate;
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}


        //protected void calEffectiveTo_SelectionChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    PopupControlExtender pceEffectiveTo = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceEffectiveTo");
        //    pceEffectiveTo.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdAccountDefinationInformtaion_EffectiveTo].FindControl("txtEffectiveTo") as TextBox));

        //}
        //protected void txtEffectiveTo_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    try
        //    {
        //        GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";

        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdAccountDefinationInformtaion_EffectiveTo].FindControl("txtEffectiveTo") as TextBox));
        //            (itm[pconst_grdAccountDefinationInformtaion_EffectiveTo].FindControl("calEffectiveTo") as Calendar).SelectedDate = varSelectedDate;
        //            (itm[pconst_grdAccountDefinationInformtaion_EffectiveTo].FindControl("calEffectiveTo") as Calendar).VisibleDate = varSelectedDate;
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}

        //protected void calEffectiveFrom_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        //{
        //    Page page = HttpContext.Current.CurrentHandler as Page;
        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;

        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdAccountDefinationInformtaion_EffectiveFrom].FindControl("txtEffectiveFrom") as TextBox));
        //}
        //protected void calEffectiveTo_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        //{
        //    Page page = HttpContext.Current.CurrentHandler as Page;

        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdAccountDefinationInformtaion_EffectiveTo].FindControl("txtEffectiveTo") as TextBox));

        //}

    }
}
