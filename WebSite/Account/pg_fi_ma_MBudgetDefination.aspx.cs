using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Configuration;
using System.Data.SqlClient;
using System.Configuration;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data;
using System.Collections;

namespace DentaSoft.Account
{
    public partial class pg_fi_ma_MBudgetDefination : System.Web.UI.Page
    {
        //*** Replace FI_MChartOfAccount With the your table name
        //*** Replace WS_Account With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_BudgetDefinationAccount = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;

        const byte pconstDataSet_Table_FI_MA_MBudgetDefination_Detail = 0;

        const string pconst_grdBudgetDefinationInformation_Edit = "Edit";
        const string pconst_grdBudgetDefinationInformation_Delete = "Delete";
        const string pconst_grdBudgetDefinationInformation_BudgetAccountDefinationDetailID = "BudgetAccountDefinationDetailID";
        const string pconst_grdBudgetDefinationInformation_BudgetAccountDefinationID = "BudgetAccountDefinationID";
        const string pconst_grdBudgetDefinationInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID#";
        const string pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdBudgetDefinationInformation_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdBudgetDefinationInformation_AccountGroupID = "AccountGroupID";
        const string pconst_grdBudgetDefinationInformation_AccountGroupCode = "AccountGroupCode@";
        const string pconst_grdBudgetDefinationInformation_AccountGroup = "AccountGroup";
        const string pconst_grdBudgetDefinationInformation_CostCenterID = "CostCenterID";
        const string pconst_grdBudgetDefinationInformation_CostCenterCode = "CostCenterCode@";
        const string pconst_grdBudgetDefinationInformation_CostCenter = "CostCenter";
        const string pconst_grdBudgetDefinationInformation_CurrencyID = "CurrencyID#";
        const string pconst_grdBudgetDefinationInformation_Currency = "Currency";
        const string pconst_grdBudgetDefinationInformation_BudgetAmount = "BudgetAmount#";
        const string pconst_grdBudgetDefinationInformation_AmendmentNo = "AmendmentNo";
        const string pconst_grdBudgetDefinationInformation_IsLastAmendment = "IsLastAmendment";
        const string pconst_grdBudgetDefinationInformation_AmmendTrue = "AmmendTrue";
        const string pconst_grdBudgetDefinationInformation_Remark = "Remark";
        const string pconst_grdBudgetDefinationInformation_Remark1 = "Remark1";
        const string pconst_grdBudgetDefinationInformation_Createdby = "Createdby";
        const string pconst_grdBudgetDefinationInformation_CreationDate = "CreationDate";
        const string pconst_grdBudgetDefinationInformation_ModifyBy = "ModifyBy";
        const string pconst_grdBudgetDefinationInformation_ModificationDate = "ModificationDate";

        const int pconst_grdBudgetDefinationInformation_ColIndex_Edit = 0;
        const int pconst_grdBudgetDefinationInformation_ColIndex_Delete = 1;
        const int pconst_grdBudgetDefinationInformation_ColIndex_BudgetAccountDefinationDetailID = 2;
        const int pconst_grdBudgetDefinationInformation_ColIndex_BudgetAccountDefinationID = 3;
        const int pconst_grdBudgetDefinationInformation_ColIndex_GeneralLedgerAccountID = 4;
        const int pconst_grdBudgetDefinationInformation_ColIndex_GeneralLedgerAccountCode = 5;
        const int pconst_grdBudgetDefinationInformation_ColIndex_GeneralLedgerAccount = 6;
        const int pconst_grdBudgetDefinationInformation_ColIndex_AccountGroupID = 7;
        const int pconst_grdBudgetDefinationInformation_ColIndex_AccountGroupCode = 8;
        const int pconst_grdBudgetDefinationInformation_ColIndex_AccountGroup = 9;
        const int pconst_grdBudgetDefinationInformation_ColIndex_CostCenterID = 10;
        const int pconst_grdBudgetDefinationInformation_ColIndex_CostCenterCode = 11;
        const int pconst_grdBudgetDefinationInformation_ColIndex_CostCenter = 12;
        const int pconst_grdBudgetDefinationInformation_ColIndex_CurrencyID = 13;
        const int pconst_grdBudgetDefinationInformation_ColIndex_Currency = 14;
        const int pconst_grdBudgetDefinationInformation_ColIndex_BudgetAmount = 15;
        const int pconst_grdBudgetDefinationInformation_ColIndex_AmendmentNo = 16;
        const int pconst_grdBudgetDefinationInformation_ColIndex_IsLastAmendment = 17;
        const int pconst_grdBudgetDefinationInformation_ColIndex_AmmendTrue = 18;
        const int pconst_grdBudgetDefinationInformation_ColIndex_Remark = 19;
        const int pconst_grdBudgetDefinationInformation_ColIndex_Remark1 = 20;
        const int pconst_grdBudgetDefinationInformation_ColIndex_Createdby = 21;
        const int pconst_grdBudgetDefinationInformation_ColIndex_CreationDate = 22;
        const int pconst_grdBudgetDefinationInformation_ColIndex_ModifyBy = 23;
        const int pconst_grdBudgetDefinationInformation_ColIndex_ModificationDate = 24;

        const string pconst_grdYearInformation_Select = "Select";
        const string pconst_grdYearInformation_BudgetAccountDefinationID = "BudgetAccountDefinationID";
        const string pconst_grdYearInformation_CalendarDetailID = "CalendarDetailID";
        const string pconst_grdYearInformation_CalendarDetailCode = "CalendarDetailCode";
        const string pconst_grdYearInformation_CalendarDetail = "CalendarDetail";

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvYear.ErrorMessage = (Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvPeriod.ErrorMessage = (Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvStatus.ErrorMessage = (Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["FI_MA_MBudgetDefination_DataSet"] == null ? null : (Session["FI_MA_MBudgetDefination_DataSet"] as DataSet).Tables[pconstDataSet_Table_BudgetDefinationAccount]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool varIsRecordWise_Max_AmendmentNo)
        {
            try
            {
                pvarDataSet_RowCounter = varRowCounter;

                //*** Screen wise changes
                ViewState["BudgetAccountDefinationID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[pvarDataSet_RowCounter]["BudgetAccountDefinationID"].ToString();
                ViewState["ReferenceID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                //*** Screen wise changes

                cmbStatus.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[pvarDataSet_RowCounter]["StatusID"]).ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                hdfYearID.Value = (Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[pvarDataSet_RowCounter]["CalendarID"]).ToString();
                txtYearcode.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[pvarDataSet_RowCounter]["CalendarCode"]).ToString();
                txtYear.Text = (Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[pvarDataSet_RowCounter]["Calendar"]).ToString();

                txtYearcode.Enabled = false;
                imgbtnYear.Enabled = false;
                btnGetDetail.Enabled = false;


                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());

                //lblCreationDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[pvarDataSet_RowCounter]["CreationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                //lblModificationDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[pvarDataSet_RowCounter]["ModificationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MA_MBudgetDefination)] = null;
                


                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["BudgetAccountDefinationID"]),Convert.ToInt32(ViewState["ReferenceID"]), false,false);

                if (varIsRecordWise_Max_AmendmentNo == true)
                {
                    txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                    lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows.Count.ToString());
                }
                ViewState["Set_Edit_Delete_Column"] = true;
                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows.Count.ToString());
                ActivateRelatedButtons();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button, object sender)
        {
            int varGeneralLedgerAccoutID;
            int varCostCenterID;
            bool varCheckBudgetAmount = false;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_DataSet_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_MA_MBudgetDefination_DataSet"];
            SQL_MyDataSet_Detail_DataSet_Information = (DataSet)Session["FI_MA_MBudgetDefination_Detail_DataSet"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    if (Convert.ToByte((Session["FI_MA_MBudgetDefination_DataSet"] as DataSet).Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                    {
                        ajxmngr.Alert((Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    //if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete && (bool)(Session["FI_MA_MBudgetDefination_DataSet"] as DataSet).Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == true || (bool)(Session["FI_MA_MBudgetDefination_DataSet"] as DataSet).Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == false || (bool)(Session["FI_MA_MBudgetDefination_DataSet"] as DataSet).Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == true)
                    //{
                    //    ajxmngr.Alert((Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                }
                else
                {
                    if (
                       (
                           enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                       )
                       ||
                       (
                           enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize
                       )

                       )
                    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            //if ((((bool)(Session["FI_MA_MBudgetDefination_DataSet"] as DataSet).Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == true) || ((bool)(Session["FI_MA_MBudgetDefination_DataSet"] as DataSet).Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == false)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                            //{
                            //    if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            //    {
                            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }
                            //}
                            if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdBudgetDefinationInformation, (Session["FI_MA_MBudgetDefination_Detail_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdBudgetDefinationInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdBudgetDefinationInformation_ColIndex_GeneralLedgerAccountID, pconst_grdBudgetDefinationInformation_ColIndex_CostCenterID) == false)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBudgetDefinationInformation);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }


                            for (int i = 0; i < SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows.Count; i++)
                            {
                                varGeneralLedgerAccoutID = Convert.ToInt32(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i][pconst_grdBudgetDefinationInformation_GeneralLedgerAccountID]);
                                varCostCenterID = Convert.ToInt32(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i][pconst_grdBudgetDefinationInformation_CostCenterID]);

                                if (varGeneralLedgerAccoutID!= 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i][pconst_grdBudgetDefinationInformation_Delete]) == false)
                                {
                                    if (varCostCenterID != 0)
                                    {
                                        if (Check_For_BudgetAmount(true, i) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    }
                                }
                            }

                        }
                        else
                        {
                            if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdBudgetDefinationInformation, (Session["FI_MA_MBudgetDefination_Detail_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdBudgetDefinationInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdBudgetDefinationInformation_ColIndex_GeneralLedgerAccountID, pconst_grdBudgetDefinationInformation_ColIndex_CostCenterID) == false)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBudgetDefinationInformation);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                        //if (((bool)(Session["FI_MA_MBudgetDefination_DataSet"] as DataSet).Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == true) || ((bool)(Session["FI_MA_MBudgetDefination_DataSet"] as DataSet).Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == false))
                        //{
                        //    if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        //    {
                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }
                        //}
                        //objWS_Account = new WS_MetaCube.WS_Account();
                        //byte varSituationID = 0;
                        //bool varValid = false;

                        //int varError_Number = 0;
                        //varError_Number = objWS_Account.Check_Fi_MA_MBudgetAccountDefination_Combination(objLogin_Information.LoginReferenceID,
                        //    Convert.ToInt32(hdfYearID.Value == "" ? "" : hdfYearID.Value),
                        //    Convert.ToInt32(hdfPeriodID.Value == "" ? "" : hdfPeriodID.Value),
                        //    out varValid, out varSituationID);
                        //if (varValid == false)
                        //{
                        //    ajxmngr.Alert((Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}
                    }

                    for (int i = 0; i < SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToDecimal(SQL_MyDataSet_Detail_DataSet_Information.Tables[0].Rows[i]["BudgetAmount"]) > 0)
                        {
                            varCheckBudgetAmount = true;
                        }
                    }
                    if(varCheckBudgetAmount == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBudgetDefinationInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_MA_MBudgetDefination_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail], pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode, pconst_grdBudgetDefinationInformation_Delete, false) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBudgetDefinationInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_MA_MBudgetDefination_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail], pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode, pconst_grdBudgetDefinationInformation_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBudgetDefinationInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdBudgetDefinationInformation, false) == false)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount)] as DataSet);
                    //if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount), Convert.ToInt32(ViewState["BudgetAccountDefinationID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    //{
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount)] = SQL_MyDataSet_MultiLanguage_Information;

                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion


        #region Check_For_BudgetAmount
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_For_BudgetAmount(bool varForGeneralLedgerAccount, int varRowIndex)
        {
            try
            {
                DataSet Sql_MyDataSet = (Session["FI_MA_MBudgetDefination_Detail_DataSet"] as DataSet);

                int varBudgetAmount = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[varRowIndex][pconst_grdBudgetDefinationInformation_BudgetAmount]);
                int varGeneralLedgerAccountID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[varRowIndex][pconst_grdBudgetDefinationInformation_GeneralLedgerAccountID]);
                int varCostCenterID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[varRowIndex][pconst_grdBudgetDefinationInformation_CostCenterID]);

                if (varForGeneralLedgerAccount)
                {
                    if (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[varRowIndex][pconst_grdBudgetDefinationInformation_Delete]) == false)
                    {
                        DataRow[] Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdBudgetDefinationInformation_GeneralLedgerAccountID + "=" + varGeneralLedgerAccountID + pconst_grdBudgetDefinationInformation_Delete + " = False");
                        if (varBudgetAmount > Convert.ToInt32(Sql_MyDataRow[0][pconst_grdBudgetDefinationInformation_ColIndex_BudgetAmount]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBudgetDefinationInformation, varRowIndex, pconst_grdBudgetDefinationInformation_BudgetAmount, true);
                            ajxmngr.Alert((Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }                
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion


        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_MA_MBudgetDefination_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkDeactivate.Checked;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[pvarDataSet_RowCounter]["CarryForward"] = chkCarryforward.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[pvarDataSet_RowCounter]["StatusID"] = ViewState["StatusID"].ToString();
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["FI_MA_MBudgetDefination_DataSet"] = Sql_MyDataSet;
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

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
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
                txtYearcode.Text = "";
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbAccountgroup.SelectedValue = "";
                cmbCurrency.SelectedValue = "";
                txtAccountfromcode.Text = "";
                txtAccountfrom.Text = "";
                hdfAccountfromID.Value = "";
                txtAccounttocode.Text = "";
                txtAccountto.Text = "";
                hdfAccounttoID.Value = "";
                txtCostcenterfromcode.Text = "";
                txtCostcenterfrom.Text = "";
                hdfCostcenterfromID.Value = "";
                txtCostcenterto.Text = "";
                txtCostcenterto.Text = "";                
                txtYearcode.Text = "";
                txtYear.Text = "";
                hdfYearID.Value = "";
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                ChkTruncated.Checked = false;
                ChkAccountclose.Checked = false;

                txtYearcode.Enabled = true;
                imgbtnYear.Enabled = true;
                btnGetDetail.Enabled = true;

                hdfCostcentertoID.Value = "";
                txtCostcentertocode.Text = "";
                txtCostcenterto.Text = "";                

                lblRecord.Text = "";
                txtRecord.Text = "";
                ViewState["BudgetAccountDefinationID"] = 0;
                ViewState["ReferenceID"] = 0;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MA_MBudgetDefination)] = null;
                Set_Atribute_For_Search_Component_And_Link_Window();
                
                Session["FI_MA_MBudgetDefination_DataAdapter"] = null;
                Session["FI_MA_MBudgetDefination_DataSet"] = null;
                ViewState["ScreenInEditMode"] = false;
                ViewState["Detail_Info_Changed"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["BudgetAccountDefinationID"]),Convert.ToInt32(ViewState["ReferenceID"]), false,false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.                
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                throw ex;
            }
        }

        #endregion

        #region Set_Screen_Default_Information

        protected void Set_Screen_Default_Information()
        {
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varBudgetAccountDefinationID, int varReferenceID, bool varFromClearScreen, bool varGetDetail)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdBudgetDefinationInformation);
                if (Search_Detail_Information(varBudgetAccountDefinationID, varReferenceID,  varFromClearScreen, varGetDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdBudgetDefinationInformation.DataSource = (DataSet)Session["FI_MA_MBudgetDefination_Detail_DataSet"];
                    grdBudgetDefinationInformation.VirtualItemCount = (Session["FI_MA_MBudgetDefination_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdBudgetDefinationInformation.CurrentPageIndex = 0;
                    grdBudgetDefinationInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_OU_SSC_SaleType

        private void Set_Grid_Value_From_DataSet_CalendarDetail(int varCalendarID, int varBudgetAccountDefinationID)
        {
            try
            {
                if (Search_Detail_Information_CalendarDetail(varCalendarID, varBudgetAccountDefinationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdYearInformation.DataSource = (DataSet)Session["FI_MA_MBudgetDefination_Calendar_Detail_DataSet"];
                    grdYearInformation.DataBind();
                    ViewState["SetReadOnlyColumn_YearInformation"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varBudgetAccountDefinationID, int varReferenceID, bool varFromClearScreen, bool varGetDetail)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromClearScreen == true && varBudgetAccountDefinationID == 0 && varGetDetail == false)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdBudgetDefinationInformation);
                    Session["FI_MA_MBudgetDefination_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_MA_MBudgetDefination_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromClearScreen == false && varBudgetAccountDefinationID == 0 && varGetDetail == false)
                {
                    (Session["FI_MA_MBudgetDefination_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    Session["FI_MA_MBudgetDefination_Detail_DataSet_Original"] = (Session["FI_MA_MBudgetDefination_Detail_DataSet"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_MA_MBudgetDefination_Search_Detail_Information(
                    0, varReferenceID, varBudgetAccountDefinationID, varGetDetail, txtAccountfromcode.Text.Trim(), txtAccounttocode.Text.Trim(), txtCostcenterfrom.Text.Trim(),
                    txtCostcenterto.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToInt32(cmbAccountgroup.SelectedValue == "" ? "" : cmbAccountgroup.SelectedValue));

                    Session["FI_MA_MBudgetDefination_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_MA_MBudgetDefination_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_CalendarDetail(int varCalendarID, int varBudgetAccountDefinationID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                //Grid New MinimumQuantity
                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_Account.FI_MA_MBudgetDefination_Search_Detail_Information_CalendarDetail(varCalendarID, varBudgetAccountDefinationID);
                Session["FI_MA_MBudgetDefination_Calendar_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                Session["FI_MA_MBudgetDefination_Calendar_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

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

        #region Check_For_Change_Grid
        private bool Check_For_Change_Grid(DataRow DataSet_Row, GridCommandEventArgs e)
        {
            if (
               (Convert.ToString(DataSet_Row[pconst_grdBudgetDefinationInformation_GeneralLedgerAccount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdBudgetDefinationInformation_GeneralLedgerAccount]) != Convert.ToString((Session["FI_MA_MBudgetDefination_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail].Rows[(grdBudgetDefinationInformation.PageSize * grdBudgetDefinationInformation.CurrentPageIndex)+ e.Item.ItemIndex][pconst_grdBudgetDefinationInformation_GeneralLedgerAccount].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["FI_MA_MBudgetDefination_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail].Rows[(grdBudgetDefinationInformation.PageSize * grdBudgetDefinationInformation.CurrentPageIndex)+ e.Item.ItemIndex][pconst_grdBudgetDefinationInformation_GeneralLedgerAccount]))
                || (Convert.ToString(DataSet_Row[pconst_grdBudgetDefinationInformation_CostCenter].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdBudgetDefinationInformation_CostCenter]) != Convert.ToString((Session["FI_MA_MBudgetDefination_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail].Rows[(grdBudgetDefinationInformation.PageSize * grdBudgetDefinationInformation.CurrentPageIndex)+ e.Item.ItemIndex][pconst_grdBudgetDefinationInformation_CostCenter].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["FI_MA_MBudgetDefination_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail].Rows[(grdBudgetDefinationInformation.PageSize * grdBudgetDefinationInformation.CurrentPageIndex)+ e.Item.ItemIndex][pconst_grdBudgetDefinationInformation_CostCenter]))
                || (Convert.ToString(DataSet_Row[pconst_grdBudgetDefinationInformation_BudgetAmount.Remove(pconst_grdBudgetDefinationInformation_BudgetAmount.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdBudgetDefinationInformation_BudgetAmount.Remove(pconst_grdBudgetDefinationInformation_BudgetAmount.Length - 1)]) != Convert.ToString((Session["FI_MA_MBudgetDefination_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail].Rows[(grdBudgetDefinationInformation.PageSize * grdBudgetDefinationInformation.CurrentPageIndex)+ e.Item.ItemIndex][pconst_grdBudgetDefinationInformation_BudgetAmount.Remove(pconst_grdBudgetDefinationInformation_BudgetAmount.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["FI_MA_MBudgetDefination_Detail_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail].Rows[(grdBudgetDefinationInformation.PageSize * grdBudgetDefinationInformation.CurrentPageIndex)+ e.Item.ItemIndex][pconst_grdBudgetDefinationInformation_BudgetAmount.Remove(pconst_grdBudgetDefinationInformation_BudgetAmount.Length - 1)]))
               )
            {
                return true;
            }
            else
            {
                return false;
            }


        }
        #endregion

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_MA_MBudgetDefination_Detail_DataSet"];
                    Session["FI_MA_MBudgetDefination_Detail_DataSet_Compare"] = (Session["FI_MA_MBudgetDefination_Detail_DataSet"] as DataSet).Copy();
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail].Rows[(grdBudgetDefinationInformation.PageSize * grdBudgetDefinationInformation.CurrentPageIndex)+ e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, (grdBudgetDefinationInformation.PageSize * grdBudgetDefinationInformation.CurrentPageIndex)+ e.Item.ItemIndex);
                        SQL_MyDataSet_Detail_Information = null;
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                ViewState["Detail_Info_Changed"] = true;
                                DataSet_Row[pconst_grdBudgetDefinationInformation_Delete] = false;
                                DataSet_Row[pconst_grdBudgetDefinationInformation_BudgetAccountDefinationDetailID] = 0;
                                DataSet_Row[pconst_grdBudgetDefinationInformation_BudgetAccountDefinationID] = Convert.ToInt32(ViewState["BudgetAccountDefinationID"]);
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail].Rows.Add(DataSet_Row);

                                Session["FI_MA_MBudgetDefination_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;                                
                            }
                            else
                            {
                                if (Check_For_Change_Grid(DataSet_Row, e) == true)
                                {
                                    DataSet_Row[pconst_grdBudgetDefinationInformation_Edit] = true;
                                    DataSet_Row[pconst_grdBudgetDefinationInformation_AmmendTrue] = true;
                                    ViewState["Detail_Info_Changed"] = true;
                                }
                                else
                                {
                                    DataSet_Row[pconst_grdBudgetDefinationInformation_Edit] = false;
                                    DataSet_Row[pconst_grdBudgetDefinationInformation_AmmendTrue] = false;
                                    ViewState["Detail_Info_Changed"] = false;
                                }

                                Session["FI_MA_MBudgetDefination_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + (grdBudgetDefinationInformation.PageSize * grdBudgetDefinationInformation.CurrentPageIndex)+ e.Item.ItemIndex + ", " + grdBudgetDefinationInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_MA_MBudgetDefination_Detail_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdBudgetDefinationInformation.PageSize * grdBudgetDefinationInformation.CurrentPageIndex)+ e.Item.ItemIndex][pconst_grdBudgetDefinationInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdBudgetDefinationInformation.PageSize * grdBudgetDefinationInformation.CurrentPageIndex)+ e.Item.ItemIndex][pconst_grdBudgetDefinationInformation_Delete]);
                    Session["FI_MA_MBudgetDefination_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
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
                if (varColumnUniqueName == pconst_grdBudgetDefinationInformation_GeneralLedgerAccountID)
                {
                    ajxmngr.Alert((Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBudgetDefinationInformation, varItemIndex, pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode, false);
                }
                if (varColumnUniqueName == pconst_grdBudgetDefinationInformation_CurrencyID)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBudgetDefinationInformation, varItemIndex, pconst_grdBudgetDefinationInformation_Currency, false);
                    ajxmngr.Alert((Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                }
                if (varColumnUniqueName == pconst_grdBudgetDefinationInformation_BudgetAmount)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBudgetDefinationInformation, varItemIndex, pconst_grdBudgetDefinationInformation_BudgetAmount, false);
                    ajxmngr.Alert((Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
            }
        }

        //Search_Component
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, txtCode, txtCode.ID, imgbtnChartOfAccount.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtAccountfromcode, txtAccountfromcode.ID, imgbtnAccountfrom.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtAccounttocode, txtAccounttocode.ID, imgbtnAccounto.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostcenterfromcode, txtCostcenterfromcode.ID, imgbtnCostcenterfrom.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostcentertocode, txtCostcentertocode.ID, imgbtnCostcenterto.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtYearcode, txtYearcode.ID, imgbtnYear.ID, "", 0, "");
        }

        //Search_Component
        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MA_MBudgetDefination) + ",'" + ViewState["BudgetAccountDefinationID"].ToString() + "',0,0,true,'')");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MA_MBudgetDefination) + ",'" + ViewState["BudgetAccountDefinationID"].ToString() + "',0,0,true,'')", true);
        }

        protected void FillCombo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MA_MBudgetDefination), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbAccountgroup, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.FI_MA_MBudgetDefination, objLogin_Information.LoginCompanyChartOfAccountID, false,true);
        }

        private void ActivateRelatedButtons()
        {
            lnkbtnBudgetvsactuals.Attributes.Add("OnClick", "Open_BudgetVsActualsAccount(" + ViewState["BudgetAccountDefinationID"].ToString() + " ," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MA_MBudgetDefination) + ")");
        }

        #region set Link Button

        protected void set_Link_Button_Information()
        {
            if ((bool)ViewState["ScreenInEditMode"])
            {
                lnkbtnBudgetvsactuals.Enabled = true;
            }
            else
            {
                lnkbtnBudgetvsactuals.Enabled = true;
                //lnkbtnBudgetvsactuals.Attributes.Remove("OnClick");
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_MA_MBudgetDefination, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_MA_MBudgetDefination, hlnkHelp);
                    
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMBudgetDefination);
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmMBudgetDefination, 12101, 2, "", "Metacube", "Common_i18N",0);

                    ViewState["BudgetAccountDefinationID"] = 0;
                    ViewState["ReferenceID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Detail_Info_Changed"] = false;
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    hdfYearID.Value = Convert.ToString(objLogin_Information.LoginFinancialYearID);
                    txtYearcode.Text = objLogin_Information.LoginFinancialYearCode;
                    txtYear.Text = objLogin_Information.LoginFinancialYear;

                    hdfCompanyID.Value = Convert.ToString(objLogin_Information.LoginCompanyID);
                    txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                    txtCompany.Text = objLogin_Information.LoginCompany;

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["BudgetAccountDefinationID"]), Convert.ToInt32(ViewState["ReferenceID"]), true,false);
                    Set_Grid_Value_From_DataSet_CalendarDetail(Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value), Convert.ToInt32(ViewState["BudgetAccountDefinationID"]));
                    //Grid New Code

                    //multilanguage
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdBudgetDefinationInformation, null);

                    if ((objLogin_Information.MultiLanguageSupported == true))
                    {                        
                        grdBudgetDefinationInformation.Columns[pconst_grdBudgetDefinationInformation_ColIndex_CostCenter].HeaderStyle.Font.Italic = true;
                        grdBudgetDefinationInformation.Columns[pconst_grdBudgetDefinationInformation_ColIndex_CostCenterCode].Visible = true;
                    }
                    else
                    {                        
                        grdBudgetDefinationInformation.Columns[pconst_grdBudgetDefinationInformation_ColIndex_CostCenter].HeaderStyle.Font.Italic = false;
                        grdBudgetDefinationInformation.Columns[pconst_grdBudgetDefinationInformation_ColIndex_CostCenterCode].Visible = false;
                    }

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdBudgetDefinationInformation.Columns[pconst_grdBudgetDefinationInformation_ColIndex_Remark].Visible = true;
                    }
                    else
                    {
                        grdBudgetDefinationInformation.Columns[pconst_grdBudgetDefinationInformation_ColIndex_Remark1].Visible = false;
                    }
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdBudgetDefinationInformation, null);
                    FillCombo();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    ViewState["RecordWise_Max_AmendmentNo"] = 0;
                    //hdfParentBudgetAccountDefiantionID.Value = "";
                    Set_Operation_Button();
                    
                    Set_Screen_Default_Information();
                    set_Link_Button_Information();
                    ActivateRelatedButtons();
                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();                    

                    Set_Validator_Error_Message();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                }
                finally
                {
                    objWS_Account = null;
                    objLogin_Information = null;
                }
            }
        }        

        #region Update_Record

        private int Update_Record(object sender, bool varFromAuthorized)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["FI_MA_MBudgetDefination_DataSet"] as DataSet);
            try
            {
               varError_Number = objWS_Account.FI_MA_MBudgetDefination_Update(Convert.ToInt32(ViewState["BudgetAccountDefinationID"]),
               Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[pvarDataSet_RowCounter]["ReferenceID"]),
               txtCode.Text, txtDescription.Text, txtBudgetName.Text, false, false, chkActiveBudgetControl.Checked, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
               varFromAuthorized,
               (Session["FI_MA_MBudgetDefination_Detail_DataSet"] as DataSet),
               ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MA_MBudgetDefination)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MA_MBudgetDefination)] as DataSet).Copy()));

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        //Grid New Code
                        //$$$ If update suceesful then search for detail information again.
                        Set_Control_Value_From_DataSet((Session["FI_MA_MBudgetDefination_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        //Grid New Code
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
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
                    //$$$ If Other than Unique Key Violation 
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                if (varFromAuthorized == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndAuthorize);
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

        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized, out int varBudgetAccountDefinationID)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            varBudgetAccountDefinationID = 0;

            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["FI_MA_MBudgetDefination_DataSet"] as DataSet);

            try
            {

                //*** Screen wise changes for parameters
                if (varFromAmendment == false)
                {
                    varError_Number = objWS_Account.FI_MA_MBudgetDefination_Insert(0, objLogin_Information.LoginCompanyID,
                        Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value),
                        Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                        txtCode.Text, txtDescription.Text, txtBudgetName.Text, Convert.ToInt32(cmbNumberingSystem.SelectedValue),
                        false,false, chkActiveBudgetControl.Checked, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                        varFromAmendment, varFromAuthorized,
                        (Session["FI_MA_MBudgetDefination_Detail_DataSet"] as DataSet),
                        ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MA_MBudgetDefination)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MA_MBudgetDefination)] as DataSet).Copy()));
                    //$$$ If insert into database is sucessful
                }
                else
                {
                    varError_Number = objWS_Account.FI_MA_MBudgetDefination_Insert(Convert.ToInt32(ViewState["BudgetAccountDefinationID"]), objLogin_Information.LoginCompanyID,
                        Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value),
                        Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                        txtCode.Text, txtDescription.Text, txtBudgetName.Text, Convert.ToInt32(cmbNumberingSystem.SelectedValue),
                        false, false,chkActiveBudgetControl.Checked, false,
                        varFromAmendment, varFromAuthorized,
                        (Session["FI_MA_MBudgetDefination_Detail_DataSet"] as DataSet),
                        ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MA_MBudgetDefination)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MA_MBudgetDefination)] as DataSet).Copy()));
                }

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (varFromAmendment == false)
                    {
                        Clear_Page_Control();
                        Set_Screen_Default_Information();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                    }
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
                        if (varFromAmendment == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);

                }
            }
            catch (Exception ex)
            {
                
               
                varError_Number = -1;
                if (varFromAmendment == false)
                {
                    ajxmngr.Alert(ex.Message);
                    //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion

        #region Amend_Record

        protected int Amend_Record(object sender, bool varFromAuthorized)
        {
            int varBudgetAccountDefinationID = 0;
            int varError_Number = 0;

            try
            {
                if ((bool)ViewState["Detail_Info_Changed"] == true)
                {
                    varError_Number = Insert_Record(true, varFromAuthorized, out varBudgetAccountDefinationID);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["BudgetAccountDefinationID"] = varBudgetAccountDefinationID;
                        ViewState["RecordWise_Max_AmendmentNo"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]) + 1);
                        ViewState["StatusID"] = Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize);
                        if (Update_Into_DataSet() == true)
                        {
                            //Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
                            Set_Control_Value_From_DataSet((Session["FI_MA_MBudgetDefination_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                            if (varFromAuthorized)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Sucessful]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();
                            }
                            Set_Operation_Button();
                        }
                        //$$$ If update into dataset is not sucessful
                        else
                        {
                            Clear_Page_Control();
                            Set_Operation_Button();
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                        }
                    }
                    //$$$ If amend is not sucessful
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
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }

                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
            }
            catch(Exception ex)
            {
                varError_Number = -1;
                if (varFromAuthorized == true)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
                else
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }

            }
            finally
            {

            }
            return varError_Number;
        }

        #endregion

        #region Authorize_Record

        protected void Authorize_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MA_MBudgetDefination, Convert.ToInt32(ViewState["BudgetAccountDefinationID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, null, null) == 0)
            //if (BL_Common.Form_Common_Method.Update_Record_Status((short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget, Convert.ToInt32(ViewState["SalesTargetID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), (short)objLogin_Information.LoginUserID, 0, false, 0, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        #region Cancel_Record......

        protected void Cancel_Record()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MA_MBudgetDefination, Convert.ToInt32(ViewState["BudgetAccountDefinationID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #endregion

        #region Operation Button Events

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    int varBudgetAccountDefinationID = 0;
                    int varError_Number = 0;
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(sender, false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, false, out varBudgetAccountDefinationID);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                Authorize_Record();
                                //Update_Record(sender, true);
                            }
                            break;                        
                        case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                            {
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Amend)
                                {
                                    Update_Record(sender, false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());

                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                                    }
                                }
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                                {
                                    Amend_Record(sender, false);
                                }
                            }
                            break;
                    }
                }

            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            try
            {                
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["BudgetAccountDefinationID"]),Convert.ToInt32(ViewState["ReferenceID"]), true, true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBudgetDefinationInformation);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAccountgroup);
            }
            finally
            {
                objWS_Account = null;
            }
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize , sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varBudgetDefinationID = 0;
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(sender, true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(false, true, out varBudgetDefinationID);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                            if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activate)
                            {
                                Amend_Record(sender, true);
                            }
                            else
                            {
                                varError_Number = Update_Record(sender, true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                                }
                            }
                            break;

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
                //*** Screen wise changes for parameter
                //Search_Component
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Account.FI_MA_MBudgetDefination_Search(
                    objLogin_Information.LoginCompanyID, 0, 0, 0, false, true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    SearchResult = objWS_Account.FI_MA_MBudgetDefination_Search(objLogin_Information.LoginCompanyID,
                        Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                        Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value),
                        0,
                        false, false,  out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["FI_MA_MBudgetDefination_DataSet"] = Sql_MyDataSet;
                    Session["FI_MA_MBudgetDefination_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                    //Set_Version_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[pvarDataSet_RowCounter]["AmendmentNo"]));
                    Set_Operation_Button();
                    set_Link_Button_Information();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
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
                objWS_Account = new WS_DentaSoft.WS_Account();

                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    Sql_MyDataSet = (DataSet)Session["FI_MA_MBudgetDefination_DataSet"];


                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows.Count;

                    int varDeletedBudgetAccountDefinationID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[pvarDataSet_RowCounter]["BudgetAccountDefinationID"];
                    //$$$ If delete from dataset is successful
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_Account.FI_MA_MBudgetDefination_Delete(varDeletedBudgetAccountDefinationID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["FI_MA_MBudgetDefination_DataSet"] = Sql_MyDataSet;
                                //if (cmbAmendmentno.Items.Count == 0)
                                {
                                    //$$$ If only one record was present and that was deleted suceessfully.
                                    if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                                    {
                                        Clear_Page_Control();
                                        Set_Operation_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        //$$$ If last record was deleted and that was deleted suceessfully.
                                        if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                        {
                                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                        }
                                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                                        Set_Operation_Button();

                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                }
                                //else
                                //{
                                //    ViewState["RecordWise_Max_AmendmentNo"] = (Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]) - 1).ToString();
                                //    if (ViewState["RecordWise_Max_AmendmentNo"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                //    {
                                //        cmbAmendmentno.Items.Clear();
                                //        cmbAmendmentno.SelectedValue = "";
                                //    }
                                //    else
                                //    {
                                //        Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
                                //    }


                                //    DataSet Sql_MyDataSet_Temp = new DataSet();
                                //    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                                //    SearchResult = objWS_Account.FI_MA_MBudgetDefination_Search(
                                //    objLogin_Information.LoginCompanyID,
                                //    0, 0, Convert.ToInt32(txtYearcode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtYearcode.Text),
                                //    Convert.ToInt32(hdfPeriodID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPeriodID.Value),
                                //    Convert.ToByte(cmbAmendmentno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentno.SelectedValue), false, "",
                                //    out Sql_MyDataSet_Temp, out SQL_MyDataAdapter);

                                //    //$$$ If in search system found records
                                //    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                //    {
                                //        Set_Control_Value_From_DataSet(Sql_MyDataSet_Temp, BL_Common.Common.Const_On_First_Record, false);
                                //        Set_Operation_Button();
                                //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                //    }
                                //    //$$$ If in search system not found record
                                //    else
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                //    }
                                //}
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                            }
                        }
                        //$$$ If delete from dataset is not successful
                        else
                        {

                            Sql_MyDataSet.RejectChanges();
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                        }
                    }
                }
                catch (Exception ex)
                { 
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
                finally
                {
                    objWS_Account = null;
                    Sql_MyDataSet = null;
                    objLogin_Information = null;
                }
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_MA_MBudgetDefination_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_MA_MBudgetDefination_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Screen_Default_Information();
                    Set_Operation_Button();
                    set_Link_Button_Information();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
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
                Clear_Page_Control();
                Set_Operation_Button();
                set_Link_Button_Information();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        #endregion

        #region Navigation Button Events

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                //Set_Version_Combo(Convert.ToByte((Session["FI_MA_MBudgetDefination_DataSet"] as DataSet).Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                Set_Control_Value_From_DataSet((Session["FI_MA_MBudgetDefination_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                //Set_Version_Combo(Convert.ToByte((Session["FI_MA_MBudgetDefination_DataSet"] as DataSet).Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                Set_Control_Value_From_DataSet((Session["FI_MA_MBudgetDefination_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_MA_MBudgetDefination_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
            }
        }

        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MA_MBudgetDefination);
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar:
                                    {
                                        if (varSearchComponent[2].ToString() == txtYearcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfYearID);
                                            varControlArrayList.Add(txtYearcode);
                                            varControlArrayList.Add(txtYear);
                                            varControlArrayList.Add(ChkAccountclose);
                                            varControlArrayList.Add(ChkTruncated);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (ChkAccountclose.Checked == true && ChkTruncated.Checked == true)
                                            {
                                                hdfYearID.Value = "";
                                                txtYear.Text = "";
                                                txtYearcode.Text = "";
                                                ajxmngr.Alert((Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                            }
                                            Set_Grid_Value_From_DataSet_CalendarDetail(Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value), Convert.ToInt32(ViewState["BudgetAccountDefinationID"]));
                                            if (hdfYearID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
                                            }                                            
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                    {
                                        if (varSearchComponent[2].ToString() == txtAccountfromcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAccountfromID);
                                            varControlArrayList.Add(txtAccountfromcode);
                                            varControlArrayList.Add(txtAccountfrom);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);                                            
                                            if (hdfAccountfromID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccounttocode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountfromcode);
                                            }

                                        }
                                        if (varSearchComponent[2].ToString() == txtAccounttocode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAccounttoID);
                                            varControlArrayList.Add(txtAccounttocode);
                                            varControlArrayList.Add(txtAccountto);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfAccounttoID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostcenterfromcode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccounttocode);
                                            }
                                        }

                                        if (hdfSearchComponent.Value != "")
                                        {                                            
                                            if (varSearchComponent_Grid[2] == grdBudgetDefinationInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdBudgetDefinationInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_AccountGroupID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_AccountGroupCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_AccountGroup].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_CostCenterCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox));
                                                        }

                                                    }
                                                }
                                                Session["grdBudgetDefinationInformation_Row"] = null;
                                            }

                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCostcenterfromcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCostcenterfromID);
                                            varControlArrayList.Add(txtCostcenterfromcode);
                                            varControlArrayList.Add(txtCostcenterfrom);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCostcenterfromID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostcentertocode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostcenterfromcode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtCostcentertocode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCostcentertoID);
                                            varControlArrayList.Add(txtCostcentertocode);
                                            varControlArrayList.Add(txtCostcenterto);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCostcentertoID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostcentertocode);
                                            }
                                        }

                                        if (hdfSearchComponent.Value != "")
                                        {                                            
                                            if (varSearchComponent_Grid[2] == grdBudgetDefinationInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdBudgetDefinationInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdBudgetDefinationInformation_CostCenterID)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_CostCenterID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_CostCenterCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_CostCenter].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_CostCenterID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_CurrencyID].Controls[0] as RadComboBox));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_CostCenterCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_CostCenter].Controls[0] as TextBox));
                                                        }

                                                    }
                                                }
                                                Session["grdBudgetDefinationInformation_Row"] = null;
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

        protected void grdYearInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_YearInformation"] == true)
            {
                for (int i = 0; i < grdYearInformation.Items.Count; i++)
                {
                    grdYearInformation.Items[i].Edit = true;
                }
                grdYearInformation.Rebind();
                SetSelectColumn_grdYearInformation();
                ViewState["SetReadOnlyColumn_YearInformation"] = false;
            }
        }

        private void SetSelectColumn_grdYearInformation()
        {
            for (int i = 0; i < grdYearInformation.Items.Count; i++)
            {
                (grdYearInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean((Session["FI_MA_MBudgetDefination_Calendar_Detail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdYearInformation_Select]);
            }
            //CheckChanged();
        }
        protected void grdYearInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as CheckBox));
        }

        protected void grdYearInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdYearInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdYearInformation, e);
            }
        }

        protected void grdYearInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdYearInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdYearInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as CheckBox));
        }

        protected void grdYearInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdYearInformation.DataSource = (Session["FI_MA_MBudgetDefination_Calendar_Detail_DataSet"] as DataSet);
            }
        }

        protected void grdBudgetDefinationInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    //BL_Common.Grid_Common_Function.Set_Serial_Number((Session["FI_MA_MBudgetDefination_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail], pconst_grdBudgetDefinationInformation_Edit, pconst_grdBudgetDefinationInformation_Delete, pconst_grdBudgetDefinationInformation_SerialNo);
                }
                ViewState["Enable_Edit_Delete_Column"] = true;
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["FI_MA_MBudgetDefination_Detail_DataSet"] = null;
                Session["FI_MA_MBudgetDefination_Detail_DataSet"] = (Session["FI_MA_MBudgetDefination_Detail_DataSet_Original"] as DataSet).Copy();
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
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdBudgetDefinationInformation, true) == false)
                    {
                        e.Canceled = true;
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
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdBudgetDefinationInformation_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode.ToString()))
                        {
                            txtAccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode.ToString()))
                        {
                            txtAccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                        }
                    }

                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdBudgetDefinationInformation_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdBudgetDefinationInformation_CostCenterCode.ToString()))
                        {
                            txtCostCenterCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_CostCenterCode].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdBudgetDefinationInformation_CostCenter.ToString()))
                        {
                            txtCostCenterCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_CostCenter].Controls[0] as TextBox), e);
                        }
                    }
                }
            }
        }

        protected void grdBudgetDefinationInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    Session["grdBudgetDefinationInformation_Row"] = e;
                    ((e.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_CostCenterCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_CostCenterCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCostCenterCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, ((e.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_CostCenterCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdBudgetDefinationInformation_CostCenterCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, (grdBudgetDefinationInformation.PageSize * grdBudgetDefinationInformation.CurrentPageIndex)+ e.Item.ItemIndex, grdBudgetDefinationInformation.ID);
                }
                else
                {
                    Session["grdBudgetDefinationInformation_Row"] = e;
                    ((e.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_CostCenter].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_CostCenter].Controls[0] as TextBox).TextChanged += new EventHandler(txtCostCenterCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, ((e.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_CostCenter].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdBudgetDefinationInformation_CostCenter.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, (grdBudgetDefinationInformation.PageSize * grdBudgetDefinationInformation.CurrentPageIndex)+ e.Item.ItemIndex, grdBudgetDefinationInformation.ID);
                }
                ((e.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtAccount_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, (grdBudgetDefinationInformation.PageSize * grdBudgetDefinationInformation.CurrentPageIndex)+ e.Item.ItemIndex, grdBudgetDefinationInformation.ID);
            }
        }

        protected void txtAccount_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Six, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate, objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, BL_Common.Common.Enum_Acc_MAccountGroup.Expense, BL_Common.Common.Enum_Acc_MAccountGroup.Revenue,0,0,BL_Common.Common.Enum_SituationID.Six);
            (varGridEditableItem[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdBudgetDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "" && (varGridEditableItem[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Eight, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (varGridEditableItem[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text, false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow);
                (varGridEditableItem[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdBudgetDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                (varGridEditableItem[pconst_grdBudgetDefinationInformation_AccountGroupID].Controls[0] as RadNumericTextBox).Text = My_DataRow["AccountGroupID"].ToString();
                (varGridEditableItem[pconst_grdBudgetDefinationInformation_AccountGroupCode].Controls[0] as TextBox).Text = My_DataRow["AccountGroupCode"].ToString();
                (varGridEditableItem[pconst_grdBudgetDefinationInformation_AccountGroup].Controls[0] as TextBox).Text = My_DataRow["AccountGroup"].ToString();

                if (((varGridEditableItem[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdBudgetDefinationInformation_CostCenterCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
            }
            else
            {
                (varGridEditableItem[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdBudgetDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdBudgetDefinationInformation_AccountGroupID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdBudgetDefinationInformation_AccountGroupCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdBudgetDefinationInformation_AccountGroup].Controls[0] as TextBox).Text = "";
            }
            
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void txtCostCenterCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdBudgetDefinationInformation_CostCenterCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdBudgetDefinationInformation_CostCenterID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdBudgetDefinationInformation_CostCenterCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdBudgetDefinationInformation_CostCenter].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (((varGridEditableItem[pconst_grdBudgetDefinationInformation_CostCenterID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdBudgetDefinationInformation_CurrencyID].Controls[0] as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdBudgetDefinationInformation_CostCenterCode].Controls[0] as TextBox));
            }
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void grdBudgetDefinationInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdBudgetDefinationInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdBudgetDefinationInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdBudgetDefinationInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), (item[pconst_grdBudgetDefinationInformation_Remark].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdBudgetDefinationInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdBudgetDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox), (item[pconst_grdBudgetDefinationInformation_Remark1].Controls[0] as TextBox));
                }

                if (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Amend)
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdBudgetDefinationInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdBudgetDefinationInformation_BudgetAmount].Controls[0] as RadNumericTextBox), (item[pconst_grdBudgetDefinationInformation_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdBudgetDefinationInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdBudgetDefinationInformation_BudgetAmount].Controls[0] as RadNumericTextBox), (item[pconst_grdBudgetDefinationInformation_Remark1].Controls[0] as TextBox));
                    }
                }

                (item[pconst_grdBudgetDefinationInformation_BudgetAmount].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdBudgetDefinationInformation_BudgetAmount].Controls[0] as RadNumericTextBox).MaxValue = 922337203685477.5807;
                (item[pconst_grdBudgetDefinationInformation_BudgetAmount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdBudgetDefinationInformation_BudgetAmount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                if ((item[pconst_grdBudgetDefinationInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    (item[pconst_grdBudgetDefinationInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                }
                if ((objLogin_Information.MultiLanguageSupported == true))
                {
                    grdBudgetDefinationInformation.Columns[pconst_grdBudgetDefinationInformation_ColIndex_CostCenter].HeaderStyle.Font.Italic = true;
                    (item[pconst_grdBudgetDefinationInformation_CostCenter].Controls[0] as TextBox).ReadOnly = true;
                }
                else
                {                    
                    grdBudgetDefinationInformation.Columns[pconst_grdBudgetDefinationInformation_ColIndex_CostCenter].HeaderStyle.Font.Italic = false;
                    (item[pconst_grdBudgetDefinationInformation_CostCenter].Controls[0] as TextBox).ReadOnly = false;
                }
                
                (item[pconst_grdBudgetDefinationInformation_AccountGroupCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdBudgetDefinationInformation_AccountGroup].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdBudgetDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdBudgetDefinationInformation_AmendmentNo].Controls[0] as RadNumericTextBox).ReadOnly = true;

                if (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Amend)
                {
                    (item[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdBudgetDefinationInformation_CostCenterCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdBudgetDefinationInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = false;
                }
                else
                {
                    (item[pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdBudgetDefinationInformation_CostCenterCode].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdBudgetDefinationInformation_CurrencyID].Controls[0] as RadComboBox).Enabled = true;
                }
            }

            if (e.Item is GridCommandItem)
            {
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    hdfFixedColumnText1.Value = pconst_grdBudgetDefinationInformation_GeneralLedgerAccountCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
                else
                {
                    hdfFixedColumnText1.Value = pconst_grdBudgetDefinationInformation_GeneralLedgerAccount + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
            }
        }

        protected void grdBudgetDefinationInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdBudgetDefinationInformation.DataSource = (DataSet)Session["FI_MA_MBudgetDefination_Detail_DataSet"];
            }
        }
        

        protected void grdBudgetDefinationInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdBudgetDefinationInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdBudgetDefinationInformation, (Session["FI_MA_MBudgetDefination_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail], pconst_grdBudgetDefinationInformation_Edit, pconst_grdBudgetDefinationInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdBudgetDefinationInformation_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            if ((grdBudgetDefinationInformation.EditItems.Count != 0) || (grdBudgetDefinationInformation.MasterTableView.IsItemInserted == true))
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                e.Canceled = true;
                return;
            }

            ViewState["Set_Edit_Delete_Column"] = true;
            grdBudgetDefinationInformation.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBudgetDefinationInformation);
        }

        //protected void cmbAmendmentno_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    //if (cmbAmendmentno.SelectedValue == ViewState["RecordWise_Max_AmendmentNo"].ToString())
        //    //{
        //    //    Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
        //    //    Set_Control_Value_From_DataSet((Session["FI_MA_MBudgetDefination_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
        //    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkCarryforward);
        //    //    Set_Operation_Button();
        //    //}
        //    //else
        //    {
        //        objWS_Account = new WS_MetaCube.WS_Account();
        //        SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
        //        DataSet Sql_MyDataSet = new DataSet();
        //        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
        //        try
        //        {
        //            SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //            //*** Screen wise changes for parameter
        //            //Commentd By Vaibhav,...
        //            SearchResult = objWS_Account.FI_MA_MBudgetDefination_Search(objLogin_Information.LoginCompanyID, 0, 0, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);

        //            //$$$ If in search system found records
        //            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //            {
        //                Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
        //                Set_Operation_Button();
        //                lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BudgetDefinationAccount].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
        //                btnSave.Enabled = false;
        //                btnSaveAndAuthorize.Enabled = false;
        //            }
        //            //$$$ If in search system not found record
        //            else
        //            {
        //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //            }
        //        }
        //        catch
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        //        }
        //        finally
        //        {
        //            objWS_Account = null;
        //            Sql_MyDataSet = null;
        //            SQL_MyDataAdapter = null;
        //            objLogin_Information = null;
        //        }
        //    }
        //}

        //protected void lnkbtnBudgetvsactuals_OnClick(object sender, EventArgs e)
        //{
        //    Response.Redirect("../Account/pg_fi_ma_MBudgetVsActuals.aspx");
        //}

        protected void txtAccountfromcode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtAccountfromcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAccountfromcode.ID, out My_DataRow);
            hdfAccountfromID.Value = My_DataRow["ID"].ToString();
            txtAccountfromcode.Text = My_DataRow["Code"].ToString();
            txtAccountfrom.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccounttocode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountfromcode);
            }
        }

        protected void txtAccounttocode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtAccounttocode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAccounttocode.ID, out My_DataRow);
            hdfAccounttoID.Value = My_DataRow["ID"].ToString();
            txtAccounttocode.Text = My_DataRow["Code"].ToString();
            txtAccountto.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostcenterfromcode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccounttocode);
            }
        }

        protected void txtCostcenterfromcode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostcenterfromcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCostcenterfromcode.ID, out My_DataRow);
            hdfCostcenterfromID.Value = My_DataRow["ID"].ToString();
            txtCostcenterfromcode.Text = My_DataRow["Code"].ToString();
            txtCostcenterfrom.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostcentertocode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostcenterfromcode);
            }
        }

        protected void txtCostcentertocode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostcentertocode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCostcentertocode.ID, out My_DataRow);
            hdfCostcentertoID.Value = My_DataRow["ID"].ToString();
            txtCostcentertocode.Text = My_DataRow["Code"].ToString();
            txtCostcenterto.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostcentertocode);
            }
        }

        protected void imgbtnAccountfrom_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAccountfromcode_TextChanged(sender, e);
        }

        protected void imgbtnAccounto_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAccounttocode_TextChanged(sender, e);
        }

        protected void imgbtnCostcenterfrom_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCostcenterfromcode_TextChanged(sender, e);
        }

        protected void imgbtnCostcenterto_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCostcentertocode_TextChanged(sender, e);
        }

        protected void txtYearcode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtYearcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtYearcode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, txtYearcode.Text.Trim(), BL_Common.Common.Enum_Auto_Common_CalendarType.Finance, objLogin_Information.NullDate, BL_Common.Common.Enum_SituationID.Two);

            if (My_DataRow["AccountClose"].ToString() == "" || Convert.ToBoolean(My_DataRow["AccountClose"]) == false)
            {
                ChkAccountclose.Checked = false;
            }
            else
            {
                ChkAccountclose.Checked = true;
            }
            if (My_DataRow["Truncated"].ToString() == "" || Convert.ToBoolean(My_DataRow["Truncated"]) == false)
            {
                ChkTruncated.Checked = false;
            }
            else
            {
                ChkTruncated.Checked = true;
            }

            if (ChkAccountclose.Checked == true && ChkTruncated.Checked == true)
            {
                hdfYearID.Value = "";
                txtYearcode.Text = "";
                txtYear.Text = "";
                ajxmngr.Alert((Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
            }
            else
            {
                hdfYearID.Value = My_DataRow["ID"].ToString();
                txtYearcode.Text = My_DataRow["Code"].ToString();
                txtYear.Text = My_DataRow["Description"].ToString();
            }
            Set_Grid_Value_From_DataSet_CalendarDetail(Convert.ToInt32(hdfYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfYearID.Value), Convert.ToInt32(ViewState["BudgetAccountDefinationID"]));

            ViewState["ImageButtonClicked"] = false;

            if (hdfYearID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtYearcode);
            }
        }

        protected void imgbtnYear_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtYearcode_TextChanged(sender, e);
        }
        

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>
    }
}
