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
using CrystalDecisions.CrystalReports.Engine;


namespace DentaSoft.Account
{
    public partial class pg_fi_acc_MOpeningBalance : System.Web.UI.Page
    {
        //*** Replace FI_acc_tinitialbalance With the your table name
        //*** Replace WS_Account With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_tinitialbalance = 0;
        const byte pconstDataSet_Table_FI_acc_tinitialbalance = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;

        int pvarDataSet_RowCounter;

        const byte pconstDataSet_Table_FI_acc_tinitialbalancedetail = 0;

        const string pconst_grdInitialBalanceDetail_Edit = "Edit";
        const string pconst_grdInitialBalanceDetail_Delete = "Delete";
        const string pconst_grdInitialBalanceDetail_InitialBalanceDetailID = "InitialBalanceDetailID";
        const string pconst_grdInitialBalanceDetail_ReferenceID = "ReferenceID";
        const string pconst_grdInitialBalanceDetail_GeneralLedgerAccountID = "GeneralLedgerAccountID#";
        const string pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdInitialBalanceDetail_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdInitialBalanceDetail_AccountGroupID = "AccountGroupID#";
        const string pconst_grdInitialBalanceDetail_AccountGroupCode = "AccountGroupCode@";
        const string pconst_grdInitialBalanceDetail_AccountGroup = "AccountGroup$";
        const string pconst_grdInitialBalanceDetail_CreditDebitID = "CreditDebitID#";
        const string pconst_grdInitialBalanceDetail_CreditDebitIDNotComp = "CreditDebitID";
        const string pconst_grdInitialBalanceDetail_CurrencyID = "CurrencyID#";
        const string pconst_grdInitialBalanceDetail_Currency = "Currency";
        const string pconst_grdInitialBalanceDetail_Amount = "Amount#";
        const string pconst_grdInitialBalanceDetail_BaseAmount = "BaseAmount#";
        const string pconst_grdInitialBalanceDetail_BaseAmountNotComp = "BaseAmount";
        const string pconst_grdInitialBalanceDetail_Hidden_Amount = "Hidden_Amount";
        const string pconst_grdInitialBalanceDetail_Hidden_BaseAmount = "Hidden_BaseAmount";
        const string pconst_grdInitialBalanceDetail_Createdby = "Createdby";
        const string pconst_grdInitialBalanceDetail_CreationDate = "CreationDate";
        const string pconst_grdInitialBalanceDetail_ModifyBy = "ModifyBy";
        const string pconst_grdInitialBalanceDetail_ModificationDate = "ModificationDate";

        const int pconst_grdInitialBalanceDetail_ColIndex_Edit = 0;
        const int pconst_grdInitialBalanceDetail_ColIndex_Delete = 1;
        const int pconst_grdInitialBalanceDetail_ColIndex_InitialBalanceDetailID = 2;
        const int pconst_grdInitialBalanceDetail_ColIndex_ReferenceID = 3;
        const int pconst_grdInitialBalanceDetail_ColIndex_AccountGroupID = 4;
        const int pconst_grdInitialBalanceDetail_ColIndex_AccountGroupCode = 5;
        const int pconst_grdInitialBalanceDetail_ColIndex_AccountGroup = 6;
        const int pconst_grdInitialBalanceDetail_ColIndex_GeneralLedgerAccountID = 7;
        const int pconst_grdInitialBalanceDetail_ColIndex_GeneralLedgerAccountCode = 8;
        const int pconst_grdInitialBalanceDetail_ColIndex_GeneralLedgerAccount = 9;
        const int pconst_grdInitialBalanceDetail_ColIndex_CreditDebitID = 10;
        const int pconst_grdInitialBalanceDetail_ColIndex_CurrencyID = 11;
        const int pconst_grdInitialBalanceDetail_ColIndex_Currency = 12;
        const int pconst_grdInitialBalanceDetail_ColIndex_Amount = 13;
        const int pconst_grdInitialBalanceDetail_ColIndex_BaseAmount = 14;
        const int pconst_grdInitialBalanceDetail_ColIndex_Hidden_Amount = 15;
        const int pconst_grdInitialBalanceDetail_ColIndex_Hidden_BaseAmount = 16;
        const int pconst_grdInitialBalanceDetail_ColIndex_Createdby = 17;
        const int pconst_grdInitialBalanceDetail_ColIndex_CreationDate = 18;
        const int pconst_grdInitialBalanceDetail_ColIndex_ModifyBy = 19;
        const int pconst_grdInitialBalanceDetail_ColIndex_ModificationDate = 20;

        #endregion

        # region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TInitialbalance, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAccountGroup, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TInitialbalance, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["ReferenceID"] = (Session["FI_acc_tinitialbalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_acc_tinitialbalance].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                cmbStatus.SelectedValue = (Session["FI_acc_tinitialbalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_acc_tinitialbalance].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(cmbAccountGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccountGroup.SelectedValue), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                ViewState["ScreenInEditMode"] = true;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New MinimumQuantity

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varReferenceID, int varAccountGroupID, bool varFromClearScreen, byte varSituationID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varAccountGroupID == 0 && varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdInitialBalanceDetail);
                    Session["FI_acc_tinitialbalance_DataSet_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["FI_acc_tinitialbalance_DataSet_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //Grid New MinimumQuantity
                    //*** Screen wise changes for parameter

                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_ACC_TCreateInitialBalances_Search_Detail_Information(varAccountGroupID, varSituationID);


                    Session["FI_acc_tinitialbalance_DataSet_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_acc_tinitialbalance_DataSet_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet//Grid New MinimumQuantity

        private void Set_Grid_Value_From_DataSet(int varReferenceID, int varAccountGroupID, bool varFromClearScreen, byte varSituationID)
        {
            try
            {
                if (Search_Detail_Information(varReferenceID, varAccountGroupID, varFromClearScreen, varSituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdInitialBalanceDetail.DataSource = (DataSet)Session["FI_acc_tinitialbalance_DataSet_Detail"];
                    grdInitialBalanceDetail.VirtualItemCount = (Session["FI_acc_tinitialbalance_DataSet_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdInitialBalanceDetail.CurrentPageIndex = 0;
                    grdInitialBalanceDetail.DataBind();
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Calculate_Debit_Credit();
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());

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
                Sql_MyDataSet.Tables[pconstDataSet_Table_tinitialbalance].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["FI_acc_tinitialbalance_DataSet"] = Sql_MyDataSet;
                ViewState["ScreenInEditMode"] = true;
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

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                ViewState["ReferenceID"] = 0;
                ViewState["StatusID"] = 0;

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["FI_acc_tinitialbalance_DataAdapter"] = null;
                Session["FI_acc_tinitialbalance_DataSet"] = null;

                Set_Grid_Value_From_DataSet(objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbAccountGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccountGroup.SelectedValue), true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_Common = new WS_DentaSoft.WS_Common();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_acc_tinitialbalance_DataSet_Detail"];

            if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["FI_acc_tinitialbalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdInitialBalanceDetail, false) == false)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_acc_tinitialbalance_DataSet_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_acc_tinitialbalancedetail], pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode, pconst_grdInitialBalanceDetail_Delete, false) == false)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInitialBalanceDetail);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdInitialBalanceDetail, (Session["FI_acc_tinitialbalance_DataSet_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_acc_tinitialbalancedetail], BL_Common.Common.Enum_Column_DataType.String, pconst_grdInitialBalanceDetail_ColIndex_Delete, true, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdInitialBalanceDetail_ColIndex_GeneralLedgerAccountID, pconst_grdInitialBalanceDetail_ColIndex_CurrencyID) == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInitialBalanceDetail);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
            {
                ajxmngr.Alert((Session["FI_acc_tinitialbalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)))
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                int varReturnValue = 0;
                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //{
                //    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdInitialBalanceDetail_Delete] == false))
                //    {
                        int varOutputRowCounter = 0;
                        decimal varMinimumRate = 0;
                        decimal varMaximumRate = 0;
                        varReturnValue = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TInitialbalance,
                            (Session["FI_acc_tinitialbalance_DataSet_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_acc_tinitialbalancedetail], true,
                            objLogin_Information.NullDate, Convert.ToByte(objLogin_Information.LocalCurrencyID),
                            Convert.ToInt32(ViewState["ReferenceID"]), 0, objLogin_Information.LoginCompanyID,
                            0, 0, 0,
                            0, 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);


                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four:
                                {
                                    ajxmngr.Alert((Session["FI_acc_tinitialbalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five:
                                {
                                    ajxmngr.Alert((Session["FI_acc_tinitialbalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six:
                                {
                                    ajxmngr.Alert((Session["FI_acc_tinitialbalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven:
                                {
                                    ajxmngr.Alert((Session["FI_acc_tinitialbalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                                    //BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdInitialBalanceDetail, varOutputRowCounter, pconst_grdInitialBalanceDetail_CurrencyID, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight:
                                {
                                    ajxmngr.Alert((Session["FI_acc_tinitialbalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                                    // BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdInitialBalanceDetail, varOutputRowCounter, pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                //    }
                //}
            }


            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvStatus.ErrorMessage = (Session["FI_acc_tinitialbalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }


        #endregion

        #region Authorize_Record

        protected void Authorize_Record()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TInitialbalance, objLogin_Information.LoginCompanyFinYearReferenceID, objLogin_Information.LoginCompanyFinYearReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, null, null) == 0)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString());
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                    cmbStatus.SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString();
                }
            }
            else
            {
                ajxmngr.Alert((Session["FI_acc_tinitialbalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                cmbStatus.SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString();

            }
        }

        protected int Insert_Record(bool varFromAuthorized, BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            int varError_Number = 0;
            objWS_Account = new WS_DentaSoft.WS_Account();
            int varInitialbalaneReferenceID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if ((ViewState["ReferenceID"]).ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    //*** Screen wise changes for parameters
                    varError_Number = objWS_Account.FI_ACC_TCreateInitialBalances_Insert(
                  Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh), varFromAuthorized, Session["FI_acc_tinitialbalance_DataSet_Detail"] as DataSet, out varInitialbalaneReferenceID);
                }
                else
                {
                    Update_Record(false, BL_Common.Common.Enum_Operation_Button.Save);
                }

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    Set_Grid_Value_From_DataSet(objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbAccountGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccountGroup.SelectedValue), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            catch
            {
                varError_Number = -1;
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }

        protected int Update_Record(bool varFromAuthorized, BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_Account.FI_ACC_TCreateInitialBalances_Update(
                                Convert.ToInt32((Session["FI_acc_tinitialbalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_acc_tinitialbalance].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString()),
                                Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh),
                                varFromAuthorized,
                                Session["FI_acc_tinitialbalance_DataSet_Detail"] as DataSet);

                //$$$ If update into database is sucessful
                if (varError_Number == 0)
                {
                    //$$$ If insert into dataset is sucessful
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (Update_Into_DataSet() == true)
                    {
                        Set_Grid_Value_From_DataSet(objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbAccountGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccountGroup.SelectedValue), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();

                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            catch
            {
                varError_Number = -1;
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TInitialbalance, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_acc_tinitialbalance_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TInitialbalance, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmOpeningBalance);

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    Set_Validator_Error_Message();
                    SearchRecord();
                    Set_Operation_Button();
                    Fill_Combo();
                    Set_Default_Value_In_Controls();

                    //SearchRecord();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Account = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataSet Sql_MyDataSet = new DataSet();

                SearchResult = objWS_Account.FI_ACC_TCreateInitialBalances_Search(
                    objLogin_Information.LoginReferenceID,
                    0,
                    out Sql_MyDataSet, out SQL_MyDataAdapter);

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    Session["FI_acc_tinitialbalance_DataSet"] = Sql_MyDataSet;
                    Session["FI_AA_MAssetInitialBalance_DataSet_DataAdapter"] = SQL_MyDataAdapter;
                    ViewState["ReferenceID"] = (Session["FI_acc_tinitialbalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_acc_tinitialbalance].Rows[0]["ReferenceID"].ToString();
                    ViewState["StatusID"] = (Session["FI_acc_tinitialbalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_acc_tinitialbalance].Rows[0]["StatusID"].ToString();

                }
                else if (Convert.ToByte(cmbStatus.SelectedValue) != (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                {
                    ViewState["ReferenceID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    ViewState["StatusID"] = Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                }



                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;

                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true, BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAccountGroup);
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(true, BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAccountGroup);
                                }
                            }
                            break;
                    }

                }
            }
        }

        //protected void btnSaveAndAuthorize_OnClick(object sender, EventArgs e)
        //{
        //    if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["FI_acc_tinitialbalance_DataSet_Detail"] != null))
        //    {
        //        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            objWS_Account = new WS_MetaCube.WS_Account();

        //            string varCode;
        //            int varError_Number = 0;

        //            switch (Convert.ToByte(cmbStatus.SelectedValue))
        //            {
        //                case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
        //                    {
        //                        if ((bool)ViewState["ScreenInEditMode"] == true)
        //                        {
        //                            varError_Number = Update_Record(true);
        //                            if (varError_Number == 0)
        //                            {
        //                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
        //                            }
        //                            else
        //                            {
        //                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
        //                            }
        //                        }
        //                        else
        //                        {
        //                            varError_Number = Insert_Record(true);
        //                        }
        //                    }
        //                    break;
        //                case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
        //                    {
        //                        Authorize_Record();
        //                    }
        //                    break;
        //            }
        //        }
        //    }
        //}

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_MLedger_Initial_Balance.rpt"));
            if (objWS_Report.Acc_Ledger_Initial_Balance(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TInitialbalance, Convert.ToInt32(objLogin_Information.LoginCompanyChartOfAccountID), objLogin_Information.LoginCompanyChartOfAccountCode.ToString(), objLogin_Information.LoginCompanyChartOfAccount.ToString(), Convert.ToString(cmbAccountGroup.SelectedItem.Text.Trim())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet Sql_MyDataSet = new DataSet();

            SearchResult = objWS_Account.FI_ACC_TCreateInitialBalances_Search(
                objLogin_Information.LoginReferenceID,
                0,
                out Sql_MyDataSet, out SQL_MyDataAdapter);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {

                Session["FI_acc_tinitialbalance_DataSet"] = Sql_MyDataSet;
                Session["FI_AA_MAssetInitialBalance_DataSet_DataAdapter"] = SQL_MyDataAdapter;
                ViewState["ReferenceID"] = (Session["FI_acc_tinitialbalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_acc_tinitialbalance].Rows[0]["ReferenceID"].ToString();
                ViewState["StatusID"] = (Session["FI_acc_tinitialbalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_acc_tinitialbalance].Rows[0]["StatusID"].ToString();

            }
            else if (Convert.ToByte(cmbStatus.SelectedValue) != (byte)BL_Common.Common.Enum_Common_Status.Authorize)
            {
                ViewState["ReferenceID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["StatusID"] = Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
            }


            if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                //string varCode;
                //int varAssetInitialReferenceID = 0;
                int varError_Number = 0;

                switch (Convert.ToByte(cmbStatus.SelectedValue))
                {
                    case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                        {
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(false, BL_Common.Common.Enum_Operation_Button.Save);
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
                                varError_Number = Insert_Record(false, BL_Common.Common.Enum_Operation_Button.Save);
                            }
                        }
                        break;
                    case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                        {
                            Update_Record(true, BL_Common.Common.Enum_Operation_Button.Save);
                            if (varError_Number == 0)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                            }

                        }
                        break;
                }

            }
        }

        private void SearchRecord()
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                //*** Screen wise changes for parameter
                SearchResult = objWS_Account.FI_ACC_TCreateInitialBalances_Search(
                    objLogin_Information.LoginReferenceID,
                    Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                    out Sql_MyDataSet, out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["FI_acc_tinitialbalance_DataSet"] = Sql_MyDataSet;
                    Session["FI_acc_tinitialbalance_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_tinitialbalance].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    Set_Grid_Value_From_DataSet(objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbAccountGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccountGroup.SelectedValue), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
                }
            }
            catch (Exception ex)
            {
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

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            SearchRecord();
            Set_Grid_Value_From_DataSet(objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbAccountGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccountGroup.SelectedValue), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));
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
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        #region Grid_Event

        protected void grdInitialBalanceDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInitialBalanceDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdInitialBalanceDetail, e);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,false, Session, item, true, pconst_grdInitialBalanceDetail_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,false, Session, item, true, pconst_grdInitialBalanceDetail_BaseAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
         
                if (grdInitialBalanceDetail.MasterTableView.IsItemInserted == true)
                {
                    (item[pconst_grdInitialBalanceDetail_CurrencyID].Controls[0] as RadComboBox).SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                }

                TextBox txtAmount = item[pconst_grdInitialBalanceDetail_Amount].Controls[0] as TextBox;
                TextBox txtBaseAmount = item[pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as TextBox;

                //((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (Convert.ToByte((item[pconst_grdInitialBalanceDetail_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == objLogin_Information.LocalCurrencyID)
                {
                    txtBaseAmount.Enabled = false;
                }
                else
                {
                    txtBaseAmount.Enabled = true;
                }
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, true, item, grdInitialBalanceDetail, pconst_grdInitialBalanceDetail_Amount, pconst_grdInitialBalanceDetail_BaseAmount, pconst_grdInitialBalanceDetail_CreationDate, pconst_grdInitialBalanceDetail_ModificationDate);
            }
            //if (e.Item is GridCommandItem)
            //{
            //    BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["FI_acc_tinitialbalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            //    hdfFixedColumnText1.Value = pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode + "," + pconst_grdInitialBalanceDetail_GeneralLedgerAccount + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //}
        }

        protected void grdInitialBalanceDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInitialBalanceDetail.MasterTableView.DataSource = (DataSet)Session["FI_acc_tinitialbalance_DataSet_Detail"];
            }
        }

        protected void grdInitialBalanceDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdInitialBalanceDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdInitialBalanceDetail, (Session["FI_acc_tinitialbalance_DataSet_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_acc_tinitialbalancedetail], pconst_grdInitialBalanceDetail_Edit, pconst_grdInitialBalanceDetail_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, true, null, grdInitialBalanceDetail, pconst_grdInitialBalanceDetail_Amount, pconst_grdInitialBalanceDetail_BaseAmount, pconst_grdInitialBalanceDetail_CreationDate, pconst_grdInitialBalanceDetail_ModificationDate);
        }
        protected void grdInitialBalanceDetail_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            if ((grdInitialBalanceDetail.EditItems.Count != 0) || (grdInitialBalanceDetail.MasterTableView.IsItemInserted == true))
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                e.Canceled = true;
                return;
            }

            ViewState["Set_Edit_Delete_Column"] = true;
            grdInitialBalanceDetail.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInitialBalanceDetail);
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varRowIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_acc_tinitialbalance_DataSet_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdInitialBalanceDetail.PageSize * grdInitialBalanceDetail.CurrentPageIndex)+ e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, (grdInitialBalanceDetail.PageSize * grdInitialBalanceDetail.CurrentPageIndex)+ e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdInitialBalanceDetail_Delete] = false;
                                DataSet_Row[pconst_grdInitialBalanceDetail_InitialBalanceDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                Session["FI_acc_tinitialbalance_DataSet_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdInitialBalanceDetail_Edit] = true;
                                Session["FI_acc_tinitialbalance_DataSet_Detail"] = SQL_MyDataSet_Detail_Information;
                            }

                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + (grdInitialBalanceDetail.PageSize * grdInitialBalanceDetail.CurrentPageIndex)+ e.Item.ItemIndex + ", " + grdInitialBalanceDetail.Items.Count + " );", true);

                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_acc_tinitialbalance_DataSet_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdInitialBalanceDetail.PageSize * grdInitialBalanceDetail.CurrentPageIndex)+ e.Item.ItemIndex][pconst_grdInitialBalanceDetail_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdInitialBalanceDetail.PageSize * grdInitialBalanceDetail.CurrentPageIndex)+ e.Item.ItemIndex][pconst_grdInitialBalanceDetail_Delete]);
                    Session["FI_acc_tinitialbalance_DataSet_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                e.Canceled = true;
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void grdInitialBalanceDetail_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalDebitAmount = 0;
            double varTotalCreditAmount = 0;

            if ((Session["FI_acc_tinitialbalance_DataSet_Detail"] as DataSet).Tables.Count > 0)
            {

                foreach (DataRow row in (Session["FI_acc_tinitialbalance_DataSet_Detail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdInitialBalanceDetail_Delete]) == false)
                    {
                        if (Convert.ToByte(row[pconst_grdInitialBalanceDetail_CreditDebitID]) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit))
                        {
                            varTotalDebitAmount = varTotalDebitAmount + Convert.ToDouble(row[pconst_grdInitialBalanceDetail_BaseAmount]);
                        }
                    }
                }

                foreach (DataRow row in (Session["FI_acc_tinitialbalance_DataSet_Detail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdInitialBalanceDetail_Delete]) == false)
                    {
                        if (Convert.ToByte(row[pconst_grdInitialBalanceDetail_CreditDebitID]) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit))
                        {
                            varTotalCreditAmount = varTotalCreditAmount + Convert.ToDouble(row[pconst_grdInitialBalanceDetail_BaseAmount]);
                        }
                    }
                }
            }
            if (e.Column.UniqueName == pconst_grdInitialBalanceDetail_BaseAmount)
            {
                e.Result = varTotalDebitAmount;
                txtDebitAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,true, varTotalDebitAmount.ToString());
                txtCreditAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session,true, varTotalCreditAmount.ToString());
            }
        }

        protected void Calculate_Debit_Credit()
        {
            double varTotalDebitAmount = 0;
            double varTotalCreditAmount = 0;

            if ((Session["FI_acc_tinitialbalance_DataSet_Detail"] as DataSet).Tables.Count > 0)
            {

                foreach (DataRow row in (Session["FI_acc_tinitialbalance_DataSet_Detail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdInitialBalanceDetail_Delete]) == false)
                    {
                        if (Convert.ToByte(row[pconst_grdInitialBalanceDetail_CreditDebitIDNotComp]) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit))
                        {
                            varTotalDebitAmount = varTotalDebitAmount + Convert.ToDouble(row[pconst_grdInitialBalanceDetail_BaseAmountNotComp]);
                        }
                    }
                }

                foreach (DataRow row in (Session["FI_acc_tinitialbalance_DataSet_Detail"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdInitialBalanceDetail_Delete]) == false)
                    {
                        if (Convert.ToByte(row[pconst_grdInitialBalanceDetail_CreditDebitIDNotComp]) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit))
                        {
                            varTotalCreditAmount = varTotalCreditAmount + Convert.ToDouble(row[pconst_grdInitialBalanceDetail_BaseAmountNotComp]);
                        }
                    }
                }
            }

            txtDebitAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalDebitAmount.ToString());
            txtCreditAmount.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varTotalCreditAmount.ToString());
        }

        protected void grdInitialBalanceDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";

            if (
                  (e.CommandName == RadGrid.PerformInsertCommandName)
                  || (e.CommandName == RadGrid.UpdateCommandName)
                  || (e.CommandName == RadGrid.DeleteCommandName)
                 )
            {
                Update_Single_Row_In_Dataset(e);
                ViewState["Set_Edit_Delete_Column"] = true;

            }

            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["FI_acc_tinitialbalance_DataSet_Detail"] = null;
                Session["FI_acc_tinitialbalance_DataSet_Detail"] = (Session["FI_acc_tinitialbalance_DataSet_Detail_Original"] as DataSet).Copy();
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
                    if ((grdInitialBalanceDetail.EditItems.Count != 0) || (grdInitialBalanceDetail.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == "RowClick"))
            {
                ViewState["Set_Edit_Delete_Column"] = true;
            }
        }

        protected void grdInitialBalanceDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                Session["grdInitialBalanceDetail_Row"] = e;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdInitialBalanceDetail, pconst_grdInitialBalanceDetail_Amount, pconst_grdInitialBalanceDetail_BaseAmount);

                ((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_AccountGroupCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_AccountGroupCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtAccountGroupCode_TextChanged);

                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup, ((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_AccountGroupCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInitialBalanceDetail_AccountGroupCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInitialBalanceDetail.ID);

                ((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralLedgerAccountCode_TextChanged);

                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdInitialBalanceDetail.Columns[pconst_grdInitialBalanceDetail_ColIndex_GeneralLedgerAccount].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdInitialBalanceDetail.ID);

                ((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_Amount].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_Amount].Controls[0] as TextBox).TextChanged += new EventHandler(SetBaseAmtReadOnly);

                ((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as TextBox).TextChanged += new EventHandler(DebitCredit);

                ((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_CurrencyID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_CurrencyID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(SetBaseAmtReadOnly);

                ((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_CurrencyID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_CurrencyID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(SetBaseAmtReadOnly);
            }
        }

        protected void txtGeneralLedgerAccountCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32((varGridEditableItem[pconst_grdInitialBalanceDetail_AccountGroupID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInitialBalanceDetail_AccountGroupID].Controls[0] as RadNumericTextBox).Text) != 0)
            {
                DataRow My_DataRow;

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.Trim(), objLogin_Information.NullDate, objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, Convert.ToInt32((varGridEditableItem[pconst_grdInitialBalanceDetail_AccountGroupID].Controls[0] as RadNumericTextBox).Text), 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                (varGridEditableItem[pconst_grdInitialBalanceDetail_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdInitialBalanceDetail_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                if (Convert.ToInt32((varGridEditableItem[pconst_grdInitialBalanceDetail_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInitialBalanceDetail_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInitialBalanceDetail_CreditDebitID].Controls[0] as RadComboBox));
                    BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdInitialBalanceDetail, (varGridEditableItem[pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdInitialBalanceDetail_GeneralLedgerAccount].Controls[0] as TextBox).Text);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
            }
            else
            {
                (varGridEditableItem[pconst_grdInitialBalanceDetail_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdInitialBalanceDetail_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";

                if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInitialBalanceDetail_AccountGroupCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInitialBalanceDetail_AccountGroup].Controls[0] as TextBox));
                }
            }


            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInitialBalanceDetail_Row"];
                    txtGeneralLedgerAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInitialBalanceDetail_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtAccountGroupCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_AccountGroupCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtAccountGroupCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_AccountGroup].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void txtAccountGroupCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbAccountGroup.SelectedValue) != 0)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Five, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdInitialBalanceDetail_AccountGroupCode.ToString()), out My_DataRow, Convert.ToInt32(cmbAccountGroup.SelectedValue), objLogin_Information.LoginCompanyChartOfAccountID, (sender as TextBox).Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.Five));

                (varGridEditableItem[pconst_grdInitialBalanceDetail_AccountGroupID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdInitialBalanceDetail_AccountGroupCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdInitialBalanceDetail_AccountGroup].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                (varGridEditableItem[pconst_grdInitialBalanceDetail_CreditDebitID].Controls[0] as RadComboBox).SelectedValue = My_DataRow["DebitCreditID"].ToString();
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdInitialBalanceDetail_AccountGroupCode.ToString()), out My_DataRow);

                (varGridEditableItem[pconst_grdInitialBalanceDetail_AccountGroupID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdInitialBalanceDetail_AccountGroupCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdInitialBalanceDetail_AccountGroup].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                (varGridEditableItem[pconst_grdInitialBalanceDetail_CreditDebitID].Controls[0] as RadComboBox).SelectedValue = My_DataRow["DebitCreditID"].ToString();
            }
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";

            if (Convert.ToInt32((varGridEditableItem[pconst_grdInitialBalanceDetail_AccountGroupID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdInitialBalanceDetail_AccountGroupID].Controls[0] as RadNumericTextBox).Text) != 0)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdInitialBalanceDetail_AccountGroupCode].Controls[0] as TextBox));
            }
        }

        #endregion

        protected void DebitCredit_SetHidden(GridEditableItem varGridEditableItem)
        {
            TextBox txtAmount = varGridEditableItem[pconst_grdInitialBalanceDetail_Amount].Controls[0] as TextBox;
            TextBox txtBaseAmt = varGridEditableItem[pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as TextBox;
            RadComboBox cmb = varGridEditableItem[pconst_grdInitialBalanceDetail_CreditDebitID].Controls[0] as RadComboBox;

            //TextBox txtAmt = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Hidden_Amount].Controls[0] as TextBox;
            //TextBox txtTotalAmt = varGridEditableItem[pconst_grdJournalVoucherDetailInformation_Hidden_BaseAmount].Controls[0] as TextBox;

            if (txtAmount.Text != "")
            {
                if (cmb.SelectedIndex == (byte)BL_Common.Common.Enum_DebitCredit.Credit)
                {
                    (varGridEditableItem[pconst_grdInitialBalanceDetail_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) * (-1)).ToString();
                    if (txtBaseAmt.Enabled == false)
                    {
                        (varGridEditableItem[pconst_grdInitialBalanceDetail_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) * (-1)).ToString();
                    }
                    else
                    {
                        if (txtBaseAmt.Text != "")
                        {
                            (varGridEditableItem[pconst_grdInitialBalanceDetail_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBaseAmt.Text)) * (-1)).ToString();
                        }
                    }
                }
                else if (cmb.SelectedIndex == (byte)BL_Common.Common.Enum_DebitCredit.Debit)
                {
                    (varGridEditableItem[pconst_grdInitialBalanceDetail_Hidden_Amount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) * (1)).ToString();

                    if (txtBaseAmt.Enabled == false)
                    {
                        (varGridEditableItem[pconst_grdInitialBalanceDetail_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAmount.Text)) * (1)).ToString();
                    }
                    else
                    {
                        if (txtBaseAmt.Text != "")
                        {
                            (varGridEditableItem[pconst_grdInitialBalanceDetail_Hidden_BaseAmount].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtBaseAmt.Text)) * (1)).ToString();
                        }
                    }
                }
            }

        }

        protected void DebitCredit(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DebitCredit_SetHidden(varGridEditableItem);

            //ViewState["SenderForDebitCredit_SetHidden"] = sender; 


        }

        protected void SetBaseAmtReadOnly(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem;
            if (sender is TextBox)
            {
                varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            }
            else
            {
                varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            }

            //ViewState["SenderForDebitCredit_SetHidden"] = sender; 
            RadComboBox cmbGridCurrency = varGridEditableItem[pconst_grdInitialBalanceDetail_CurrencyID].Controls[0] as RadComboBox;
            TextBox txtAmount = varGridEditableItem[pconst_grdInitialBalanceDetail_Amount].Controls[0] as TextBox;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbGridCurrency.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (cmbGridCurrency.SelectedValue == Convert.ToString(objLogin_Information.LocalCurrencyID))
                {
                    (varGridEditableItem[pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as TextBox).Text = txtAmount.Text;
                    (varGridEditableItem[pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as TextBox).Enabled = false;
                    DebitCredit_SetHidden(varGridEditableItem);

                }
                else
                {
                    (varGridEditableItem[pconst_grdInitialBalanceDetail_BaseAmount].Controls[0] as TextBox).Enabled = true;
                }
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAmount);
        }

        protected void dsCurrencyID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrencyID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, true);
        }

        protected void dsCreditDebitID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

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
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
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
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup:
                                    {
                                        if (varSearchComponent_Grid[2] == grdInitialBalanceDetail.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInitialBalanceDetail_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdInitialBalanceDetail_AccountGroupCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_AccountGroupID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_AccountGroupCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_AccountGroup].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_CreditDebitID].Controls[0] as RadComboBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_AccountGroupID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_AccountGroupID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_AccountGroupCode].Controls[0] as TextBox));
                                                }
                                            }
                                            hdfSearchComponent.Value = "";
                                            Session["grdInitialBalanceDetail_Row"] = null;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                    {
                                        if (varSearchComponent_Grid[2] == grdInitialBalanceDetail.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInitialBalanceDetail_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_GeneralLedgerAccount].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ((e1.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != 0)
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_CreditDebitID].Controls[0] as RadComboBox));
                                                    BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdInitialBalanceDetail, ((e1.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_GeneralLedgerAccount].Controls[0] as TextBox).Text);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdInitialBalanceDetail_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                }
                                            }
                                            hdfSearchComponent.Value = "";
                                            Session["grdInitialBalanceDetail_Row"] = null;
                                        }
                                    }
                                    break;
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                    }
                    break;
            }
        }
    }
}
