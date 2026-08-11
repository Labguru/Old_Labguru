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


namespace DentaSoft.Finance
{
    public partial class pg_fi_acc_MOpeningBalance : System.Web.UI.Page
    {
        //*** Replace FI_acc_tinitialbalance With the your table name
        //*** Replace WS_Finance With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_FI_acc_tinitialbalance = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Finance objWS_Finance;
        int pvarDataSet_RowCounter;

        const byte pconstDataSet_Table_FI_acc_tinitialbalancedetail = 0;

        const string pconst_grdInitialBalanceDetail_Select = "Select";
        const string pconst_grdInitialBalanceDetail_ReferenceID = "ReferenceID";
        const string pconst_grdInitialBalanceDetail_GeneralLedgerAccountID = "GeneralLedgerAccountID";
        const string pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdInitialBalanceDetail_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdInitialBalanceDetail_AccountGroupID = "AccountGroupID";
        const string pconst_grdInitialBalanceDetail_AccountGroupCode = "AccountGroupCode@";
        const string pconst_grdInitialBalanceDetail_AccountGroup = "AccountGroup";
        const string pconst_grdInitialBalanceDetail_CreditDebitID = "CreditDebitID";
        const string pconst_grdInitialBalanceDetail_CurrencyID = "CurrencyID#";
        const string pconst_grdInitialBalanceDetail_Currency = "Currency";
        const string pconst_grdInitialBalanceDetail_Amount = "Amount#";
        const string pconst_grdInitialBalanceDetail_BaseAmount = "BaseAmount#";
        const string pconst_grdInitialBalanceDetail_Hidden_Amount = "Hidden_Amount";
        const string pconst_grdInitialBalanceDetail_Hidden_BaseAmount = "Hidden_BaseAmount";
        const string pconst_grdInitialBalanceDetail_Createdby = "Createdby";
        const string pconst_grdInitialBalanceDetail_CreationDate = "CreationDate";
        const string pconst_grdInitialBalanceDetail_ModifyBy = "ModifyBy";
        const string pconst_grdInitialBalanceDetail_ModificationDate = "ModificationDate";

        const int pconst_grdInitialBalanceDetail_ColIndex_Select = 0;
        const int pconst_grdInitialBalanceDetail_ColIndex_Select_Old = 1;
        const int pconst_grdInitialBalanceDetail_ColIndex_ReferenceID = 2;
        const int pconst_grdInitialBalanceDetail_ColIndex_AccountGroupID = 3;
        const int pconst_grdInitialBalanceDetail_ColIndex_AccountGroupCode = 4;
        const int pconst_grdInitialBalanceDetail_ColIndex_AccountGroup = 5;
        const int pconst_grdInitialBalanceDetail_ColIndex_GeneralLedgerAccountID = 6;
        const int pconst_grdInitialBalanceDetail_ColIndex_GeneralLedgerAccountCode = 7;
        const int pconst_grdInitialBalanceDetail_ColIndex_GeneralLedgerAccount = 8;
        const int pconst_grdInitialBalanceDetail_ColIndex_CreditDebitID = 9;
        const int pconst_grdInitialBalanceDetail_ColIndex_CurrencyID = 10;
        const int pconst_grdInitialBalanceDetail_ColIndex_Currency = 11;
        const int pconst_grdInitialBalanceDetail_ColIndex_Amount = 12;
        const int pconst_grdInitialBalanceDetail_ColIndex_BaseAmount = 13;
        const int pconst_grdInitialBalanceDetail_ColIndex_Hidden_Amount = 14;
        const int pconst_grdInitialBalanceDetail_ColIndex_Hidden_BaseAmount = 15;
        const int pconst_grdInitialBalanceDetail_ColIndex_Createdby = 16;
        const int pconst_grdInitialBalanceDetail_ColIndex_CreationDate = 17;
        const int pconst_grdInitialBalanceDetail_ColIndex_ModifyBy = 18;
        const int pconst_grdInitialBalanceDetail_ColIndex_ModificationDate = 19;

        #endregion

        # region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TInitialbalance, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAccountGroup, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TInitialbalance, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_acc_tinitialbalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_acc_tinitialbalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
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
                ViewState["ReferenceID"] = (Session["FI_acc_tinitialbalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_acc_tinitialbalance].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                cmbStatus.SelectedValue = (Session["FI_acc_tinitialbalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_acc_tinitialbalance].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                ViewState["EditMode"] = true;
                Set_Grid_Value_From_DataSet(objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbAccountGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccountGroup.SelectedValue), Convert.ToInt32(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), false);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New MinimumQuantity

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varReferenceID, int varAccountGroupID, int varStatus, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varAccountGroupID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdInitialBalanceDetail);
                    Session["FI_acc_tinitialbalance_DataSet_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["FI_acc_tinitialbalance_DataSet_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_Finance = new WS_DentaSoft.WS_Finance();

                    //Grid New MinimumQuantity
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Finance.FI_ACC_TCreateInitialBalances_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TInitialbalance, objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyChartOfAccountID, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, varAccountGroupID, varStatus);

                    Session["FI_acc_tinitialbalance_DataSet_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_acc_tinitialbalance_DataSet_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch(Exception ex)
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

        #region Set_Grid_Value_From_DataSet//Grid New MinimumQuantity

        private void Set_Grid_Value_From_DataSet(int varReferenceID, int varAccountGroupID, int varStatusID, bool varFromPageLoad)
        {
            try
            {
                //BL_Common.Grid_Common_Function.Clear_Grid(grdInitialBalanceDetail);
                if (Search_Detail_Information(varReferenceID, varAccountGroupID, varStatusID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["EditMode"] = true;
                    grdInitialBalanceDetail.DataSource = (Session["FI_acc_tinitialbalance_DataSet_Detail"] as DataSet);
                    grdInitialBalanceDetail.VirtualItemCount = (Session["FI_acc_tinitialbalance_DataSet_Detail"] as DataSet).Tables[0].Rows.Count;

                    grdInitialBalanceDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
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
                Sql_MyDataSet = (Session["FI_acc_tinitialbalance_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_tinitialbalance].Rows[pvarDataSet_RowCounter]["ReferenceID"] = ViewState["ReferenceID"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_tinitialbalance].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue);
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["FI_acc_tinitialbalance_DataSet"] = Sql_MyDataSet;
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

        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_acc_tinitialbalance_DataSet_Detail"];

                for (int i = 0; i < grdInitialBalanceDetail.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInitialBalanceDetail_Select] = (grdInitialBalanceDetail.Items[i][pconst_grdInitialBalanceDetail_Select].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInitialBalanceDetail_ColIndex_Amount] = (grdInitialBalanceDetail.Items[i][pconst_grdInitialBalanceDetail_Amount].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInitialBalanceDetail_ColIndex_BaseAmount] = (grdInitialBalanceDetail.Items[i][pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInitialBalanceDetail_Hidden_Amount] = (grdInitialBalanceDetail.Items[i][pconst_grdInitialBalanceDetail_Hidden_Amount].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInitialBalanceDetail_Hidden_BaseAmount] = (grdInitialBalanceDetail.Items[i][pconst_grdInitialBalanceDetail_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInitialBalanceDetail_ColIndex_CurrencyID] = (grdInitialBalanceDetail.Items[i][pconst_grdInitialBalanceDetail_CurrencyID].Controls[0] as RadComboBox).SelectedValue;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInitialBalanceDetail_Currency] = (grdInitialBalanceDetail.Items[i][pconst_grdInitialBalanceDetail_CurrencyID].Controls[0] as RadComboBox).SelectedItem.Text;
                }
                Session["FI_acc_tinitialbalance_DataSet_Detail"] = SQL_MyDataSet_Detail_Information;

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_tinitialbalance].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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
                //*** Screen wise changes
                ViewState["StatusID"] = 0;

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbAccountGroup.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtAccountsAmount.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["FI_acc_tinitialbalance_DataAdapter"] = null;
                Session["FI_acc_tinitialbalance_DataSet"] = null;

                (Session["FI_acc_tinitialbalance_DataSet_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_acc_tinitialbalancedetail].Rows.Clear();
                grdInitialBalanceDetail.Rebind();

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvStatus.ErrorMessage = (Session["FI_acc_tinitialbalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {

            //if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege(false, ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["FI_acc_tinitialbalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //}

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["FI_acc_tinitialbalance_DataSet_Detail"] as DataSet).Tables[0], pconst_grdInitialBalanceDetail_Select) == false)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInitialBalanceDetail);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (Session["FI_acc_tinitialbalance_DataSet_Detail"] as DataSet);

            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInitialBalanceDetail_ColIndex_Select]) == true
               && (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInitialBalanceDetail_ColIndex_Amount]) <= 0
                || Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInitialBalanceDetail_ColIndex_BaseAmount]) <= 0))
                {
                    ajxmngr.Alert((Session["FI_acc_tinitialbalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdInitialBalanceDetail, i, pconst_grdInitialBalanceDetail_Amount);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInitialBalanceDetail_ColIndex_Select]) == true &&
                     Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInitialBalanceDetail_ColIndex_CurrencyID]) == 0)
                {
                    ajxmngr.Alert((Session["FI_acc_tinitialbalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInitialBalanceDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Authorize_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Authorize_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //if (grdInitialBalanceDetail.Items.Count > 0)
            //{
            //    objWS_Finance = new WS_DentaSoft.WS_Finance();
            //    int TotalDebit = 0;
            //    int TotalCredit = 0;
            //    int TotalAmount = 0;
            //    DataSet SQL_MyDataSet_Detail_Info_For_Authorization;

            //    SQL_MyDataSet_Detail_Info_For_Authorization = objWS_Finance.FI_ACC_TCreateInitialBalances_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TInitialbalance, objLogin_Information.OrganizationLanguageID,
            //                    objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyChartOfAccountID, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0,0);

            //    if (SQL_MyDataSet_Detail_Info_For_Authorization != null)
            //    {
            //        for (int i = 0; i < SQL_MyDataSet_Detail_Info_For_Authorization.Tables[0].Rows.Count; i++)
            //        {
            //            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Info_For_Authorization.Tables[0].Rows[i][pconst_grdInitialBalanceDetail_ColIndex_Select]) == true)
            //            {

            //                if (Convert.ToInt32(SQL_MyDataSet_Detail_Info_For_Authorization.Tables[0].Rows[i][pconst_grdInitialBalanceDetail_ColIndex_CreditDebitID]) == Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Debit))
            //                {
            //                    TotalDebit = TotalDebit + Convert.ToInt32(SQL_MyDataSet_Detail_Info_For_Authorization.Tables[0].Rows[i][pconst_grdInitialBalanceDetail_ColIndex_Hidden_BaseAmount]);
            //                }
            //                if (Convert.ToInt32(SQL_MyDataSet_Detail_Info_For_Authorization.Tables[0].Rows[i][pconst_grdInitialBalanceDetail_ColIndex_CreditDebitID]) == Convert.ToInt32(BL_Common.Common.Enum_DebitCredit.Credit))
            //                {
            //                    TotalCredit = TotalCredit + Convert.ToInt32(SQL_MyDataSet_Detail_Info_For_Authorization.Tables[0].Rows[i][pconst_grdInitialBalanceDetail_ColIndex_Hidden_BaseAmount]);
            //                }
            //            }

            //        }
            //    }
            //    TotalAmount = TotalDebit + TotalCredit;
            //    if (TotalAmount != 0)
            //    {
            //        txtAccountsAmount.Text = Convert.ToString(TotalAmount);
            //        SQL_MyDataSet_Detail_Info_For_Authorization = null;
            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

            //    }
            //    else
            //    {
            //        txtAccountsAmount.Text = Convert.ToString(TotalAmount);
            //        SQL_MyDataSet_Detail_Info_For_Authorization = null;
            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            //    }

            //}
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Authorize_Record

        protected BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Authorize_Record(bool varFromAuthorized)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Authorize_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TInitialbalance, Convert.ToInt32(ViewState["ReferenceID"]), 0, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), false, null, null) == 0)
                {
                    if (varFromAuthorized == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString());
                    }
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    if (varFromAuthorized == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                    }
                    cmbStatus.SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            else
            {
                if (varFromAuthorized == false)
                {
                    ajxmngr.Alert((Session["FI_acc_tinitialbalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    cmbStatus.SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString();
                }

            }
            ViewState["StatusID"] = cmbStatus.SelectedValue;
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        }

        #endregion

        #region Insert_Record

        protected int Insert_Record(bool varFromAuthorized)
        {
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_Finance.FI_ACC_TCreateInitialBalances_Insert(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TInitialbalance, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                   objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, Session["FI_acc_tinitialbalance_DataSet_Detail"] as DataSet);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    Search_Header();
                    //Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(cmbAccountGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccountGroup.SelectedValue), false);

                    if (varFromAuthorized == false)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                    }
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
                }
            }
            catch (Exception ex)
            {

                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                //
            }
            finally
            {
                objWS_Finance = null;
            }
            return varError_Number;
        }

        #endregion

        #region Update_Record

        protected int Update_Record(bool varFromAuthorized)
        {
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_Finance.FI_ACC_TCreateInitialBalances_Update(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TInitialbalance,
                                Convert.ToInt32((Session["FI_acc_tinitialbalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_acc_tinitialbalance].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString()),
                                Convert.ToInt16(objLogin_Information.LoginUserID),
                                varFromAuthorized == true ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh),
                                Session["FI_acc_tinitialbalance_DataSet_Detail"] as DataSet);

                //$$$ If update into database is sucessful
                if (varError_Number == 0)
                {
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet() == true)
                    {
                        Set_Control_Value_From_DataSet();

                        if (varFromAuthorized == false)
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        }
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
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
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                //
            }
            finally
            {
                objWS_Finance = null;
            }
            return varError_Number;
        }

        #endregion

        #region Page_Load

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Finance.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TInitialbalance, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_acc_tinitialbalance_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["EditMode"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;

                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TInitialbalance, hlnkHelp);
                    Fill_Combo();
                    Set_Validator_Error_Message();
                    cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh)).ToString();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;

                    Search_Header();

                    if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
                    {
                        ViewState["EditMode"] = true;
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(cmbAccountGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccountGroup.SelectedValue), Convert.ToInt32(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), true);
                    }

                    Set_Operation_Button();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Finance = null;
                }
            }
        }

        #endregion


        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["FI_acc_tinitialbalance_DataSet_Detail"] != null))
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_Finance = new WS_DentaSoft.WS_Finance();
                    int varError_Number = 0;

                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(true);
                                    if (varError_Number == 0)
                                    {
                                        if (Authorize_Record(true) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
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
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(true);

                                    if (varError_Number == 0)
                                    {
                                        if (Authorize_Record(true) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                        {
                                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
                                        }
                                        else
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                        }
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                    }
                                }
                            }
                            break;
                    }
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["FI_acc_tinitialbalance_DataSet_Detail"] != null))
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_Finance = new WS_DentaSoft.WS_Finance();

                    int varError_Number = 0;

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
                                    varError_Number = Insert_Record(false);

                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                Authorize_Record(false);
                            }
                            break;
                    }
                }
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //Search_Header();
            Set_Grid_Value_From_DataSet(objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbAccountGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccountGroup.SelectedValue), Convert.ToInt32(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), false);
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }


        protected void Search_Header()
        {
            objWS_Finance = new WS_DentaSoft.WS_Finance();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                SearchResult = objWS_Finance.FI_ACC_TCreateInitialBalances_Search(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TInitialbalance,
                    objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID,
                    objLogin_Information.LoginUserID,
                    objLogin_Information.LoginReferenceID,
                   Convert.ToInt32(ViewState["ReferenceID"]),
                   Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                   out Sql_MyDataSet, out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["FI_ACC_TInitialBalance_DataSet"] = Sql_MyDataSet;
                    Session["FI_ACC_TInitialBalance_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_tinitialbalance].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ViewState["ScreenInEditMode"] = false;
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());

            }
            finally
            {
                objWS_Finance = null;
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_acc_tinitialbalance_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_tinitialbalance].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_acc_tinitialbalance_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_tinitialbalance].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_tinitialbalance].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString();
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }


        //  grid related code

        protected void grdInitialBalanceDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInitialBalanceDetail.DataSource = (DataSet)Session["FI_acc_tinitialbalance_DataSet_Detail"];
            }
        }


        protected void grdInitialBalanceDetail_PreRender(object source, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //if (Convert.ToBoolean(ViewState["EditMode"]) == true)
            //{
            for (int i = 0; i < grdInitialBalanceDetail.Items.Count; i++)
            {
                grdInitialBalanceDetail.Items[i].Edit = true;
               
            }
            ViewState["EditMode"] = false;
            // }
            grdInitialBalanceDetail.Rebind();
            for (int i = 0; i < grdInitialBalanceDetail.Items.Count; i++)
            {
                if ((grdInitialBalanceDetail.Items[i]["statusID"].Controls[0] as RadNumericTextBox).Text == "2")
                {
                    (grdInitialBalanceDetail.Items[i]["Select"].Controls[0] as CheckBox).Enabled = false;
                }

                RadComboBox cmbGridCurrency = grdInitialBalanceDetail.Items[i][pconst_grdInitialBalanceDetail_CurrencyID].Controls[0] as RadComboBox;

                if (cmbGridCurrency.SelectedValue != "")
                {
                    if (cmbGridCurrency.SelectedValue == Convert.ToString(objLogin_Information.LocalCurrencyID))
                    {
                        (grdInitialBalanceDetail.Items[i][pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as RadNumericTextBox).Enabled = false;
                        (grdInitialBalanceDetail.Items[i][pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as RadNumericTextBox).Text = (grdInitialBalanceDetail.Items[i][pconst_grdInitialBalanceDetail_Amount].Controls[0] as RadNumericTextBox).Text;
                    }
                    else
                    {
                        (grdInitialBalanceDetail.Items[i][pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as RadNumericTextBox).Enabled = true;
                    }
                }
            }
            ViewState["IsFromPageLoad"] = false;
            Authorize_Validation();

        }

        protected void grdInitialBalanceDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInitialBalanceDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInitialBalanceDetail, e);
        }

        protected void grdInitialBalanceDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                ((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_Amount].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_Amount].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(DebitCredit);

                ((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(DebitCredit);

                ((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_CurrencyID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_CurrencyID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(SetBaseAmtReadOnly);
            }
        }

        protected void DebitCredit_SetHidden(GridEditableItem varGridEditableItem)
        {
            if ((varGridEditableItem[pconst_grdInitialBalanceDetail_Amount].Controls[0] as RadNumericTextBox).Text != "")
            {
                if ((varGridEditableItem[pconst_grdInitialBalanceDetail_CreditDebitID].Controls[0] as RadComboBox).SelectedValue == (Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit)).ToString())
                {
                    (varGridEditableItem[pconst_grdInitialBalanceDetail_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal((varGridEditableItem[pconst_grdInitialBalanceDetail_Amount].Controls[0] as RadNumericTextBox).Text) * (-1)).ToString();
                    if ((varGridEditableItem[pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as RadNumericTextBox).Enabled == false)
                    {
                        (varGridEditableItem[pconst_grdInitialBalanceDetail_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal((varGridEditableItem[pconst_grdInitialBalanceDetail_Amount].Controls[0] as RadNumericTextBox).Text) * (-1)).ToString();
                    }
                    else
                    {
                        if ((varGridEditableItem[pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as RadNumericTextBox).Text != "")
                        {
                            (varGridEditableItem[pconst_grdInitialBalanceDetail_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal((varGridEditableItem[pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as RadNumericTextBox).Text) * (-1)).ToString();
                        }
                    }

                }
                else if ((varGridEditableItem[pconst_grdInitialBalanceDetail_CreditDebitID].Controls[0] as RadComboBox).SelectedValue == (Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit)).ToString())
                {
                    (varGridEditableItem[pconst_grdInitialBalanceDetail_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal((varGridEditableItem[pconst_grdInitialBalanceDetail_Amount].Controls[0] as RadNumericTextBox).Text) * (1)).ToString();

                    if ((varGridEditableItem[pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as RadNumericTextBox).Enabled == false)
                    {
                        (varGridEditableItem[pconst_grdInitialBalanceDetail_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal((varGridEditableItem[pconst_grdInitialBalanceDetail_Amount].Controls[0] as RadNumericTextBox).Text) * (1)).ToString();
                    }
                    else
                    {
                        if ((varGridEditableItem[pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as RadNumericTextBox).Text != "")
                        {
                            (varGridEditableItem[pconst_grdInitialBalanceDetail_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal((varGridEditableItem[pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as RadNumericTextBox).Text) * (1)).ToString();
                        }
                    }
                }
            }
            Update_Into_Detail_DataSet();
        }

        protected void DebitCredit(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
            DebitCredit_SetHidden(varGridEditableItem);
        }

        protected void SetBaseAmtReadOnly(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if ((varGridEditableItem[pconst_grdInitialBalanceDetail_CurrencyID].Controls[0] as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if ((varGridEditableItem[pconst_grdInitialBalanceDetail_CurrencyID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(objLogin_Information.LocalCurrencyID))
                {
                    (varGridEditableItem[pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as RadNumericTextBox).Enabled = false;
                    DebitCredit_SetHidden(varGridEditableItem);
                    Update_Into_Detail_DataSet();

                }
                else
                {
                    (varGridEditableItem[pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as RadNumericTextBox).Enabled = true;

                    // new code
                    DebitCredit_SetHidden(varGridEditableItem);
                    Update_Into_Detail_DataSet();
                }
            }
        }

        protected void dsCurrencyID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrencyID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, true);


        }
        protected void dsCreditDebitID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCreditDebitID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_creditdebit, objLogin_Information.LoginLanguageID, true);
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TInitialbalance);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
            }
        }
    }
}
