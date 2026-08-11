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
using System.IO;

namespace DentaSoft.Finance
{
    public partial class pg_acc_MGeneralLedgerAccount : System.Web.UI.Page
    {
        //*** Replace Acc_MGeneralLedgerAccount With the your table name
        //*** Replace WS_Finance With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_MGeneralLedgerAccount = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Finance objWS_Finance;

        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvChartOfAccountCode.ErrorMessage = (Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvAccountGroupCode.ErrorMessage = (Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                //rqfvAutomaticPostingAccountType.ErrorMessage = (Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["Acc_MGeneralLedgerAccount_DataSet"] as DataSet) == null ? null : (Session["Acc_MGeneralLedgerAccount_DataSet"] as DataSet).Tables[pconstDataSet_Table_MGeneralLedgerAccount]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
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
            DataSet Sql_MyDataSet = new DataSet();
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            try
            {
                Sql_MyDataSet = (DataSet)Session["Acc_MGeneralLedgerAccount_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                hdfGeneralLedgerAccountID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"].ToString();
                txtCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["Description"].ToString();

                chkIsFixed.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["PreExist"]);

                txtLegacyCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["LegacyCode"].ToString();
                hdfChartofAccountID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["ChartofaccountID"].ToString();
                txtChartofAccountCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["ChartofaccountCode"].ToString();
                txtChartofAccount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["Chartofaccount"].ToString();

                if (objWS_Finance.FI_ACC_MGeneralLedgerAccount_Check_GeneralLedgerAccount_Mapped(Convert.ToInt32((Session["Acc_MGeneralLedgerAccount_DataSet"] as DataSet).Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["GeneralLedgerAccountID"])) == true)
                {
                    txtChartofAccountCode.ReadOnly = true;
                    imgbtnChartofAccountCode.Enabled = false;
                    // txtAccountGroupCode.ReadOnly = true;
                    // imgbtnAccountGroupCode.Enabled = false;
                    // cmbControlAccountType.Enabled = false;
                }
                else
                {
                    if (chkIsFixed.Checked == true)
                    {
                        txtChartofAccountCode.ReadOnly = true;
                        imgbtnChartofAccountCode.Enabled = false;
                        txtAccountGroupCode.ReadOnly = true;
                        imgbtnAccountGroupCode.Enabled = false;
                        //  cmbControlAccountType.Enabled = false;
                    }
                    else
                    {
                        txtChartofAccountCode.ReadOnly = false;
                        imgbtnChartofAccountCode.Enabled = true;
                        // txtAccountGroupCode.ReadOnly = false;
                        //  imgbtnAccountGroupCode.Enabled = true;
                        //  cmbControlAccountType.Enabled = true;
                    }
                }

                hdfAccountGroupID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["AccountGroupID"].ToString();
                txtAccountGroupCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["AccountGroupCode"].ToString();
                txtAccountGroup.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["AccountGroup"].ToString();

                hdfMISAccountGroupID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["MISAccountGroupID"].ToString();
                txtMISAccountGroupCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["MISAccountGroupCode"].ToString();
                txtMISAccountGroup.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["MISAccountGroup"].ToString();




                cmbControlAccountType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["ControlAccountTypeID"].ToString();

                //cmbAutomaticPostingAccountType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["PostingAccountTypeID"].ToString();
                txtParticulars.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["Particulars"].ToString();

                //*** Screen wise changes
                ActivateRelatedButtons();
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
                txtGSTNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["GSTNumber"].ToString();
                txtPANNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["PANNumber"].ToString();
                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows.Count.ToString();

                //if( )
                //{

                //}
                GetReportList();


                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount, txtChartofAccountCode, txtChartofAccountCode.ID, imgbtnChartofAccountCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup, txtAccountGroupCode, txtAccountGroupCode.ID, imgbtnAccountGroupCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup, txtMISAccountGroupCode, txtMISAccountGroupCode.ID, imgbtnMISAccountGroupCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, hlnkHelp);
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["Acc_MGeneralLedgerAccount_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"] = Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value);
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["LegacyCode"] = txtLegacyCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["ChartofaccountID"] = Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["ChartofaccountCode"] = txtChartofAccountCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["Chartofaccount"] = txtChartofAccount.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["AccountGroupID"] = Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["AccountGroupCode"] = txtAccountGroupCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["AccountGroup"] = txtAccountGroup.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["MISAccountGroupID"] = Convert.ToInt32(hdfMISAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfMISAccountGroupID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["MISAccountGroupCode"] = txtMISAccountGroupCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["MISAccountGroup"] = txtMISAccountGroup.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["ControlAccountTypeID"] = Convert.ToInt32(cmbControlAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbControlAccountType.SelectedValue);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["PostingAccountTypeID"] = Convert.ToInt32(cmbAutomaticPostingAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAutomaticPostingAccountType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["Particulars"] = txtParticulars.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["GSTNumber"] = txtGSTNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["PANNumber"] = txtPANNumber.Text.Trim();
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["Acc_MGeneralLedgerAccount_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter].Delete();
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

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                //*** Screen wise changes
                txtCode.Text = "";
                txtDescription.Text = "";
                hdfGeneralLedgerAccountID.Value = "";
                txtLegacyCode.Text = "";
                txtParticulars.Text = "";

                txtGSTNumber.Text = "";
                txtPANNumber.Text = "";

                chkIsFixed.Checked = false;

                hdfChartofAccountID.Value = "";
                txtChartofAccountCode.Text = "";
                txtChartofAccount.Text = "";
                cmbControlAccountType.Enabled = true;

                txtChartofAccountCode.ReadOnly = false;
                imgbtnChartofAccountCode.Enabled = true;

                hdfAccountGroupID.Value = "";
                txtAccountGroupCode.Text = "";
                txtAccountGroup.Text = "";

                txtAccountGroupCode.ReadOnly = false;
                imgbtnAccountGroupCode.Enabled = true;


                hdfMISAccountGroupID.Value = "";
                txtMISAccountGroupCode.Text = "";
                txtMISAccountGroup.Text = "";


                txtMISAccountGroupCode.ReadOnly = false;
                imgbtnMISAccountGroupCode.Enabled = true;

                for (int i = 0; i < cmbReportUsage.Items.Count; i++)
                {
                    (cmbReportUsage.Items[i].FindControl("chkReportName") as CheckBox).Checked = false;               
                    (cmbReportUsage.Items[i].FindControl("txtRemarks") as TextBox).Text = "";
                }
                
                //cmbAutomaticPostingAccountType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbControlAccountType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                ActivateRelatedButtons();

                Session["Acc_MGeneralLedgerAccount_DataAdapter"] = null;
                Session["Acc_MGeneralLedgerAccount_DataSet"] = null;

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Values_In_Controls();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button btn)
        {
            try
            {
                if (btn == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    objWS_Finance = new WS_DentaSoft.WS_Finance();
                    if (objWS_Finance.FI_ACC_MGeneralLedgerAccount_Check_GeneralLedgerAccount_Mapped(Convert.ToInt32((Session["Acc_MGeneralLedgerAccount_DataSet"] as DataSet).Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["GeneralLedgerAccountID"])) == true)
                    {
                        ajxmngr.Alert((Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else if (btn == BL_Common.Common.Enum_Operation_Button.Save)
                {
                    if (Convert.ToByte(cmbControlAccountType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Owners_Equity_Liability) ||
                        Convert.ToByte(cmbControlAccountType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Present_Year_Loss_Income) ||
                        Convert.ToByte(cmbControlAccountType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Present_Year_Loss_Liability) ||
                        Convert.ToByte(cmbControlAccountType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Present_Year_Profit_Liability) ||
                        Convert.ToByte(cmbControlAccountType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Present_Year_Income_Expenditure))
                    {
                        objWS_Finance = new WS_DentaSoft.WS_Finance();
                        if (objWS_Finance.Check_FI_ACC_ControlAccountType_GeneralLedger_Exists(Convert.ToByte(cmbControlAccountType.SelectedValue), Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value)) == true)
                        {
                            ajxmngr.Alert((Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            finally
            {
                objWS_Finance = null;
            }
        }

        #endregion

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnCompanyConfiguration.Enabled = true;
                lnkbtnCompanyConfiguration.Attributes.Add("OnClick", "Open_General_Ledger_Account_CompanyConfiguration(" + hdfGeneralLedgerAccountID.Value + " ,'" + Server.UrlEncode(txtCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text.Trim()).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount) + ",'" + hdfChartofAccountID.Value + "')");
            }
            else
            {
                lnkbtnCompanyConfiguration.Enabled = false;
                lnkbtnCompanyConfiguration.Attributes.Remove("OnClick");
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Finance.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    if (Convert.ToBoolean(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Authorize]["Hasprivilege"]) == false)
                    {
                        TRMISAccountGroup.Attributes.Add("style", "display:none");
                        TRReportUsage.Attributes.Add("style", "display:none");
                    }
                        ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;

                    ViewState["ConfirmationPostBack"] = false;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ActivateRelatedButtons();
                    Set_Default_Values_In_Controls();

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Operation_Button();
                    FillCombo();

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            ViewState["AutomaticNumberingSystem"] = true;
                            rqfvCode.Enabled = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }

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

        protected void FillCombo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbControlAccountType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_controlaccounttype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportUsage, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MIS_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAutomaticPostingAccountType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_postingaccounttype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        protected void Set_Default_Values_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            txtChartofAccountCode.Text = objLogin_Information.LoginCompanyChartOfAccountCode;
            txtChartofAccount.Text = objLogin_Information.LoginCompanyChartOfAccount;
            hdfChartofAccountID.Value = objLogin_Information.LoginCompanyChartOfAccountID.ToString();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_Finance = new WS_DentaSoft.WS_Finance();

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        string varSelectedReportNameList = "";
                        string varGeneralLedgerAccountCode = "";
                        int varGeneralLedgerAccountID;
                        int varError_Number = 0;

                        //$$$ If Screen is in insert mode then inseert record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {

                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["Acc_MGeneralLedgerAccount_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters

                            varSelectedReportNameList = GetSelectedReoprtNameList();

                            if (varSelectedReportNameList != "")
                            {
                                varSelectedReportNameList = varSelectedReportNameList.Substring(1);
                            }
                            else
                            {
                                varSelectedReportNameList = "";
                            }

                            if (chkIsFixed.Checked == true)
                            {
                                varError_Number = objWS_Finance.Acc_MGeneralLedgerAccount_Update((int)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"], Convert.ToInt32(hdfChartofAccountID.Value), Convert.ToInt32(hdfAccountGroupID.Value), txtCode.Text.Trim(), txtDescription.Text.Trim(), txtLegacyCode.Text.Trim(), Convert.ToByte(cmbControlAccountType.SelectedValue), Convert.ToByte(0), txtParticulars.Text.Trim(), objLogin_Information.LoginUserID, false, txtGSTNumber.Text.Trim(), txtPANNumber.Text.Trim()
                                   , Convert.ToInt32(hdfMISAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfMISAccountGroupID.Value), varSelectedReportNameList);
                                
                            }
                            else
                            {
                                varError_Number = objWS_Finance.Acc_MGeneralLedgerAccount_Update((int)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"], Convert.ToInt32(hdfChartofAccountID.Value), Convert.ToInt32(hdfAccountGroupID.Value), txtCode.Text.Trim(), txtDescription.Text.Trim(), txtLegacyCode.Text.Trim(), Convert.ToByte(cmbControlAccountType.SelectedValue), Convert.ToByte(0), txtParticulars.Text.Trim(), objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], txtGSTNumber.Text.Trim(), txtPANNumber.Text.Trim()
                                    , Convert.ToInt32(hdfMISAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfMISAccountGroupID.Value), varSelectedReportNameList);
                               
                            }
                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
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
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
                            }
                        }
                        //$$$ If Screen is in edit mode then update record
                        else
                        {
                            
                           varSelectedReportNameList = GetSelectedReoprtNameList();

                           if(varSelectedReportNameList != "")
                            {
                                varSelectedReportNameList = varSelectedReportNameList.Substring(1);
                            }
                           else
                            {
                                varSelectedReportNameList = "";
                            }

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Finance.Acc_MGeneralLedgerAccount_Insert(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfChartofAccountID.Value), Convert.ToInt32(hdfAccountGroupID.Value), txtCode.Text.Trim(), txtDescription.Text.Trim(), txtLegacyCode.Text.Trim(), Convert.ToByte(cmbControlAccountType.SelectedValue), Convert.ToByte(0), false, txtParticulars.Text.Trim(), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], out varGeneralLedgerAccountCode, out varGeneralLedgerAccountID,
                               txtGSTNumber.Text.Trim(), txtPANNumber.Text.Trim(),
                               Convert.ToInt32(hdfMISAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfMISAccountGroupID.Value)
                               , varSelectedReportNameList);
                                

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                BL_Common.Error_Message.ShowConfirm((Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                hdfGeneralLedgerAccountID.Value = varGeneralLedgerAccountID.ToString();
                                ViewState["GeneralLedgerAccountCode"] = varGeneralLedgerAccountCode;
                                ViewState["ConfirmationPostBack"] = true;
                               

                                return;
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //$$$ If Screen is in insert mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in edit mode
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        ajxmngr.Alert(ex.Message);
                        //
                        ViewState["ConfirmationPostBack"] = false;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
                    }
                    finally
                    {
                        objWS_Finance = null;
                    }
                }
            }
        }


        private string GetSelectedReoprtNameList()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            objWS_Finance = new WS_DentaSoft.WS_Finance();
 
            string varSelectedReport = "";
            int varReportID;
           
            for (int i = 0; i < cmbReportUsage.Items.Count; i++)
            {
                if ((cmbReportUsage.Items[i].FindControl("chkReportName") as CheckBox).Checked == true)
                {
                    varReportID = Convert.ToInt32((cmbReportUsage.Items[i].FindControl("lblReportID") as Label).Text);
                    string varRemarks = (cmbReportUsage.Items[i].FindControl("txtRemarks") as TextBox).Text;
                    if (varReportID != 0)
                    {
                        varSelectedReport = varSelectedReport + "|" + varReportID + "#" + varRemarks;
                    }
                    
                }
            }

            return varSelectedReport;
        }

 
        protected void btnSearch_Click(object sender, EventArgs e)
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
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Finance.Acc_MGeneralLedgerAccount_Search(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, txtCode.Text.Trim(), txtDescription.Text.Trim(), "", 0, 0, "", false, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Finance.Acc_MGeneralLedgerAccount_Search(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value), txtCode.Text.Trim(), txtDescription.Text.Trim(), txtLegacyCode.Text.Trim(), Convert.ToByte(cmbControlAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbControlAccountType.SelectedValue), Convert.ToByte(0), txtParticulars.Text.Trim(), false, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["Acc_MGeneralLedgerAccount_DataSet"] = Sql_MyDataSet;
                    Session["Acc_MGeneralLedgerAccount_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                 
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
            }
            finally
            {
                objWS_Finance = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        private void GetReportList()
        {
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            SearchResult = objWS_Finance.GetMapping_GenrealLedgerAccount(Convert.ToInt32(hdfGeneralLedgerAccountID.Value), out Sql_MyDataSet, out SQL_MyDataAdapter);
            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                DataSet ds = Sql_MyDataSet;

                string varReportID = "";

                for (int i = 0; i < cmbReportUsage.Items.Count; i++)
                {
                    (cmbReportUsage.Items[i].FindControl("chkReportName") as CheckBox).Checked = false;
                    (cmbReportUsage.Items[i].FindControl("txtRemarks") as TextBox).Text = "";
                }

               for (int i = 0; i < cmbReportUsage.Items.Count; i++)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        (cmbReportUsage.Items[i].FindControl("chkReportName") as CheckBox).Checked = false;
                        (cmbReportUsage.Items[i].FindControl("txtRemarks") as TextBox).Text = "";
                    }
                    else
                    {
                        varReportID = (cmbReportUsage.Items[i].FindControl("lblReportID") as Label).Text;

                       
                        for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                        {
                            if (ds.Tables[0].Rows[j]["ReportID"].ToString() == varReportID)
                            {
                                (cmbReportUsage.Items[i].FindControl("chkReportName") as CheckBox).Checked = true;
                                (cmbReportUsage.Items[i].FindControl("txtRemarks") as TextBox).Text = ds.Tables[0].Rows[j]["Remark"].ToString();

                            }
                          
                        }
                    }
                }
            }
            else
            {
                ajxmngr.Alert("Failed To Load Report Usage List");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportUsage);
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
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_Finance = new WS_DentaSoft.WS_Finance();
                    int varError_Number = 0;
                    DataSet Sql_MyDataSet = new DataSet();
                    try
                    {
                        Sql_MyDataSet = (DataSet)Session["Acc_MGeneralLedgerAccount_DataSet"];

                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows.Count;

                        int varDeletedGeneralLedgerAccountID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"]; ;

                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                          string   varSelectedReportNameList = GetSelectedReoprtNameList();

                            if (varSelectedReportNameList != "")
                            {
                                varSelectedReportNameList = varSelectedReportNameList.Substring(1);
                            }
                            else
                            {
                                varSelectedReportNameList = "";
                            }


                            varError_Number = objWS_Finance.Acc_MGeneralLedgerAccount_Delete(varDeletedGeneralLedgerAccountID, varSelectedReportNameList);
                         
                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["Acc_MGeneralLedgerAccount_DataSet"] = Sql_MyDataSet;

                                //$$$ If only one record was present and that was deleted suceessfully.
                                if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                }
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                else
                                {
                                    if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                    {
                                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                    }
                                    Set_Control_Value_From_DataSet();
                                    Set_Navigate_Button();

                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                }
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
                            }
                        }
                        //$$$ If delete from dataset is not successful
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
                        }
                    }
                    catch (Exception ex)
                    {
                        Sql_MyDataSet.RejectChanges();
                        ajxmngr.Alert(ex.Message);
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
                    }
                    finally
                    {
                        objWS_Finance = null;
                        Sql_MyDataSet = null;
                    }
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
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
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
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["Acc_MGeneralLedgerAccount_DataSet"];

                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
            }
            finally
            {
                Sql_MyDataSet = null;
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["Acc_MGeneralLedgerAccount_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["Acc_MGeneralLedgerAccount_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MGeneralLedgerAccount].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void imgbtnChartOfAccountCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtChartofAccountCode_TextChanged(sender, e);
        }

        protected void imgbtnAccountGroupCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAccountGroupCode_TextChanged(sender, e);
        }

        protected void cmbControlAccountType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value) != 0)
            {
                txtAccountGroupCode.Text = "";
                txtAccountGroup.Text = "";
                hdfAccountGroupID.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountGroupCode);
            }
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);

            if (My_DataRow["Code"].ToString() != "")
            {
                txtCode.Text = My_DataRow["Code"].ToString();
                txtDescription.Text = My_DataRow["Description"].ToString();
                hdfAccountGroupID.Value = My_DataRow["ID"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
            }
            ViewState["ImageButtonClicked"] = false;

        }

        protected void txtChartofAccountCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount, txtChartofAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtChartofAccountCode.ID, out My_DataRow);
            hdfChartofAccountID.Value = My_DataRow["ID"].ToString();
            txtChartofAccountCode.Text = My_DataRow["Code"].ToString();
            txtChartofAccount.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbControlAccountType);
            }
            txtAccountGroupCode.Text = "";
            txtAccountGroup.Text = "";
            hdfAccountGroupID.Value = "";
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtAccountGroupCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value) != 0)
            {
                //if (cmbControlAccountType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Bank_Cash_PTT_Account).ToString())
                //{
                //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, txtAccountGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAccountGroupCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtAccountGroupCode.Text.Trim(), Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.ASSET, BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.LIABILITIES, 0);
                //}
                //else if (cmbControlAccountType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Customer_Receivable_Account).ToString())
                //{
                //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, txtAccountGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAccountGroupCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtAccountGroupCode.Text.Trim(), Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.ASSET, 0, 0);
                //}
                //else if (cmbControlAccountType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Supplier_Payable_Account).ToString())
                //{
                //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, txtAccountGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAccountGroupCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtAccountGroupCode.Text.Trim(), Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.LIABILITIES, 0, 0);
                //}
                //else if (cmbControlAccountType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Payable).ToString())
                //{
                //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, txtAccountGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAccountGroupCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtAccountGroupCode.Text.Trim(), Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.LIABILITIES, 0, 0);
                //}
                //else if (cmbControlAccountType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.TCD_Receivable).ToString())
                //{
                //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, txtAccountGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAccountGroupCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtAccountGroupCode.Text.Trim(), Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.ASSET, 0, 0);
                //}
                //else if (cmbControlAccountType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Present_Year_Loss_Income).ToString())
                //{
                //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, txtAccountGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAccountGroupCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtAccountGroupCode.Text.Trim(), Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.REVENUE, 0, 0);
                //}
                //else if (cmbControlAccountType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Present_Year_Profit_Liability).ToString())
                //{
                //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, txtAccountGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAccountGroupCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtAccountGroupCode.Text.Trim(), Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.LIABILITIES, 0, 0);
                //}
                //else if (cmbControlAccountType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Owners_Equity_Liability).ToString())
                //{
                //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, txtAccountGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAccountGroupCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtAccountGroupCode.Text.Trim(), Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.LIABILITIES, 0, 0);
                //}
                //else if (cmbControlAccountType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Present_Year_Loss_Liability).ToString())
                //{
                //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, txtAccountGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAccountGroupCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtAccountGroupCode.Text.Trim(), Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.LIABILITIES, 0, 0);
                //}
                //else if (cmbControlAccountType.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Present_Year_Income_Expenditure).ToString())
                //{
                //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, txtAccountGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAccountGroupCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtAccountGroupCode.Text.Trim(), Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.EXPENSES, 0, 0);
                //}
                //else
                //{
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup, txtAccountGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAccountGroupCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", txtAccountGroupCode.Text.Trim(), Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), "", 0, "", false, true, false, true, 0);

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, txtAccountGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAccountGroupCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtAccountGroupCode.Text.Trim(), Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), 0, 0, 0);
                // }

                ViewState["ImageButtonClicked"] = false;
                hdfAccountGroupID.Value = My_DataRow["ID"].ToString();
                txtAccountGroupCode.Text = My_DataRow["Code"].ToString();
                txtAccountGroup.Text = My_DataRow["Description"].ToString();

                if (My_DataRow["Description"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountGroupCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
                }
            }
            else
            {
                ajxmngr.Alert((Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtCode.Text = ViewState["GeneralLedgerAccountCode"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["GeneralLedgerAccountCode"];
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["GeneralLedgerAccountCode"];
                            }
                            ViewState["GeneralLedgerAccountCode"] = "";
                            ViewState["ConfirmationPostBack"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount:
                                    {
                                        if (varSearchComponent[2].ToString() == txtChartofAccountCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfChartofAccountID);
                                            varControlArrayList.Add(txtChartofAccountCode);
                                            varControlArrayList.Add(txtChartofAccount);

                                            txtAccountGroupCode.Text = "";
                                            txtAccountGroup.Text = "";
                                            hdfAccountGroupID.Value = "";

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfChartofAccountID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbControlAccountType);
                                            }
                                        }
                                    }

                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtAccountGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAccountGroupID);
                                            varControlArrayList.Add(txtAccountGroupCode);
                                            varControlArrayList.Add(txtAccountGroup);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfAccountGroupID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountGroupCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtMISAccountGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfMISAccountGroupID);
                                            varControlArrayList.Add(txtMISAccountGroupCode);
                                            varControlArrayList.Add(txtMISAccountGroup);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfMISAccountGroupID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMISAccountGroupCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGSTNumber);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtAccountGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAccountGroupID);
                                            varControlArrayList.Add(txtAccountGroupCode);
                                            varControlArrayList.Add(txtAccountGroup);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfAccountGroupID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountGroupCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if ((txtCode.Text != "") && (txtDescription.Text != ""))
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
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void txtMISAccountGroup_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value) != 0)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, txtMISAccountGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtMISAccountGroupCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MAccountGroup_QuickSearch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtMISAccountGroupCode.Text.Trim(), Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), 0, 0, 0);

                ViewState["ImageButtonClicked"] = false;
                hdfMISAccountGroupID.Value = My_DataRow["ID"].ToString();
                txtMISAccountGroupCode.Text = My_DataRow["Code"].ToString();
                txtMISAccountGroup.Text = My_DataRow["Description"].ToString();

                if (My_DataRow["Description"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMISAccountGroupCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGSTNumber);
                }
            }
            else
            {
                ajxmngr.Alert((Session["Acc_MGeneralLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
            }
        }

        protected void imgbtnMISAccountGroupCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtMISAccountGroup_TextChanged(sender, e);
        }
    }
}
