using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient; 

namespace DentaSoft.Account
{
    public partial class pg_Acc_MSublLedgerAccount : System.Web.UI.Page  
    {
        //*** Replace Acc_MSubLedgerAccount With the your table name
        //*** Replace WS_Account With Your Module Name 
        //*** Add Form related Message In Table.
        #region Varibles_Declaration
            
            const byte pconstDataSet_Table_MsubLedgerAccount = 0;
            
            //*** Changes required if module is different
            WS_DentaSoft.WS_Account objWS_Account;

            int pvarDataSet_RowCounter;
            //bool pvarScreenInEditMode;
            //bool pvarAutomaticNumberingSystem;
            
        #endregion

        #region Set_Validator_Message
            
            private void Set_Validator_Error_Message()
            {
                try
                {
                    //*** Screen wise changes
                    rqfvCode.ErrorMessage = (Session["Acc_MSubLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                    rqfvDescription.ErrorMessage = (Session["Acc_MSubLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                    rqfvChartOfAccount.ErrorMessage = (Session["Acc_MSubLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                    rqfvAccountGroup.ErrorMessage = (Session["Acc_MSubLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                    rqfvControlAccountType.ErrorMessage = (Session["Acc_MSubLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                    rqfvAutomaticPostingAccountType.ErrorMessage = (Session["Acc_MSubLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                    
                    //$$$ If code generation setting is automatic.
                    if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                    {
                        rqfvCode.Enabled = false;
                    }
                    //*** Screen wise changes
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                    
                    throw ex;
                }
            }

        #endregion

        #region Set_Navigate_Button

            protected void Set_Navigate_Button()
            {
                try
                {
                    BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["Acc_MSubLedgerAccount_DataSet"] as DataSet) == null?null:(Session["Acc_MSubLedgerAccount_DataSet"] as DataSet).Tables[pconstDataSet_Table_MsubLedgerAccount]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();

                    
                    throw ex;
                }
            }

        #endregion

        #region Set_Operation_Button

            private void Set_Operation_Button()
            {
                try
                {
                    BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr,(Session["Acc_MSubLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Acc_MSubLedgerAccount_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                    Set_Navigate_Button();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();

                    
                    throw ex;
                }
            }

        #endregion

        #region Set_Control_Value_From_DataSet
            
            private void Set_Control_Value_From_DataSet()
            {
                DataSet Sql_MyDataSet = new DataSet();
                try
                {
                    Sql_MyDataSet = (DataSet)Session["Acc_MSubLedgerAccount_DataSet"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                    //*** Screen wise changes
                    txtCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                    txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                    txtLegacyCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["LegacyCode"].ToString();
                    hdfChartofAccountID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["ChartofaccountID"].ToString();
                    txtChartofAccountCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["ChartofaccountCode"].ToString();
                    txtChartofAccountDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["Chartofaccount"].ToString();
                    hdfAccountGroupID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["AccountGroupID"].ToString();
                    txtAccountGroupCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["AccountGroupCode"].ToString();
                    txtAccountGroupDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["AccountGroup"].ToString();
                    cmbControlAccountType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["ControlAccountTypeID"].ToString();
                    cmbAutomaticPostingAccountType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["PostingAccountTypeID"].ToString();
                    txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                    //*** Screen wise changes

                    lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                    lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                    lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                    lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                    txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                    lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows.Count.ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString();

                    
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
                try
                {
                    Sql_MyDataSet = (DataSet)Session["Acc_MSubLedgerAccount_DataSet"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                    //*** Screen wise changes
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["LegacyCode"] = txtLegacyCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["ChartofaccountID"] = Convert.ToInt32(hdfChartofAccountID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["ChartofaccountCode"] = txtChartofAccountCode.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["Chartofaccount"] = txtChartofAccountDescription.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["AccountGroupID"] = Convert.ToInt32(hdfAccountGroupID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["AccountGroupCode"] = txtAccountGroupCode.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["AccountGroup"] = txtAccountGroupDescription.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["ControlAccountTypeID"] = Convert.ToInt32(cmbControlAccountType.SelectedValue);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["PostingAccountTypeID"] = Convert.ToInt32(cmbAutomaticPostingAccountType.SelectedValue);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                    //*** Screen wise changes

                    Sql_MyDataSet.AcceptChanges();
                    Session["Acc_MSubLedgerAccount_DataSet"] = Sql_MyDataSet;
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString();
                    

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
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter].Delete();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();

                    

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
                    txtCode.Text = "";
                    txtDescription.Text = "";
                    txtLegacyCode.Text = "";
                    txtRemark.Text = "";
                    cmbAutomaticPostingAccountType.Text = "";
                    hdfChartofAccountID.Value = "";
                    txtChartofAccountCode.Text = "";
                    txtChartofAccountDescription.Text = "";
                    hdfAccountGroupID.Value = "";
                    txtAccountGroupCode.Text = "";
                    txtAccountGroupDescription.Text = "";
                    cmbControlAccountType.Text = "";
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

                    Session["Acc_MSubLedgerAccount_DataAdapter"] = null;
                    Session["Acc_MSubLedgerAccount_DataSet"] = null;

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.
                    if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                    {
                        txtCode.ReadOnly = true;
                        txtDescription.Focus();
                    }
                    else
                    {
                        txtCode.Focus();
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
                    throw ex;
                }
                finally 
                {
                    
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MSubledgerAccount, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Acc_MSubLedgerAccount_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Validator_Error_Message();

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MSubledgerAccount, hlnkHelp);
                    txtCompanyDescription.Text = objLogin_Information.LoginCompany;
                    FillCombo();
                    ViewState["ScreenInEditMode"] = false;

                    pvarDataSet_RowCounter = -1;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    Set_Operation_Button();

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.
                    if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                    {
                        ViewState["AutomaticNumberingSystem"] = true;
                        txtCode.ReadOnly = true;
                        txtDescription.Focus();
                    }
                    else
                    {
                        ViewState["AutomaticNumberingSystem"] = false;
                        txtCode.Focus();
                    }

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                }
                finally
                {
                    objWS_Account = null;
                    
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //objWS_Account = new MetaCube.WebRef_Admin.WS_Account();
            objWS_Account = new WS_DentaSoft.WS_Account();

            
            string varMsubLedgerAccountCode;
            int varError_Number = 0;

            try
            {
                //$$$ If Screen is in insert mode then inseert record
                if ((bool)ViewState["ScreenInEditMode"] == false)
                {
                    //*** Screen wise changes for parameters
                    varError_Number = objWS_Account.Acc_MSubledgerAccount_Insert(Convert.ToInt32(hdfChartofAccountID.Value), Convert.ToInt32(hdfAccountGroupID.Value), txtCode.Text.Trim(), txtDescription.Text.Trim(), txtLegacyCode.Text.Trim(), Convert.ToByte(cmbControlAccountType.SelectedValue), Convert.ToByte(cmbAutomaticPostingAccountType.SelectedValue), txtRemark.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"], out varMsubLedgerAccountCode);

                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
                        Clear_Page_Control();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varMsubLedgerAccountCode;
                    }
                    //$$$ If insert into database is not sucessful
                    else
                    {
                        //$$$ If Unique Key Violation 
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                        }
                        //$$$ If Other than Unique Key Violation 
                        else
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
                        }
                    }
                }
                //$$$ If Screen is in edit mode then update record
                else
                {
                    DataSet Sql_MyDataSet = new DataSet();
                    Sql_MyDataSet = (DataSet)Session["Acc_MSubLedgerAccount_DataSet"];

                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                    //*** Screen wise changes for parameters
                    varError_Number = objWS_Account.Acc_MSubledgerAccount_Update((int)Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["subLedgerAccountID"], Convert.ToInt32(hdfChartofAccountID.Value), Convert.ToInt32(hdfAccountGroupID.Value), txtCode.Text.Trim(), txtDescription.Text.Trim(), txtLegacyCode.Text.Trim(), Convert.ToByte(cmbControlAccountType.SelectedValue), Convert.ToByte(cmbAutomaticPostingAccountType.SelectedValue), txtRemark.Text.Trim(), (bool)ViewState["AutomaticNumberingSystem"]);

                    Sql_MyDataSet = null;

                    //$$$ If update into database is sucessful
                    if (varError_Number == 0)
                    {
                        //$$$ If insert into dataset is sucessful
                        if (Update_Into_DataSet())
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                        }
                        //$$$ If update into dataset is not sucessful
                        else
                        {
                            Clear_Page_Control();
                            Set_Operation_Button();

                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                        }
                    }
                    //$$$ If update into database is not sucessful
                    else
                    {
                        //$$$ If Unique Key Violation 
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                        }
                        //$$$ If Other than Unique Key Violation 
                        else
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                
                //$$$ If Screen is in insert mode
                if ((bool)ViewState["ScreenInEditMode"] == false)
                {
                    ajxmngr.Alert(ex.Message);
                
                    // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
                }
                //$$$ If Screen is in edit mode
                else
                {
                    ajxmngr.Alert(ex.Message);
                
                    // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                }
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
            }
            finally
            {
                objWS_Account = null;
                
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
                //*** Screen wise changes for parameter

                SearchResult = objWS_Account.Acc_MSubledgerAccount_Search(Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), Convert.ToInt32(hdfAccountGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAccountGroupID.Value), txtCode.Text.Trim(), txtDescription.Text.Trim(), txtLegacyCode.Text.Trim(), Convert.ToByte(cmbControlAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbControlAccountType.SelectedValue), Convert.ToByte(cmbAutomaticPostingAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAutomaticPostingAccountType.SelectedValue), txtRemark.Text.Trim(), false,out Sql_MyDataSet, out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["Acc_MSubLedgerAccount_DataSet"] = Sql_MyDataSet;
                    Session["Acc_MSubLedgerAccount_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows.Count.ToString() + " " +  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString();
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
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["Delete_Confirmation"] = true;
            //    return;
            //}
            //if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            //{
            //    ViewState["Delete_Confirmation"] = false;
            //    if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
            //    {
            //        hdfSoftwareSubComponentID.Value = "";
            //        return;
            //    }
            //    //objWS_Account = new MetaCube.WebRef_Admin.WS_Account();
            //    hdfSoftwareSubComponentID.Value = "";
            //    objWS_Account = new WS_MetaCube.WS_Account();

            //    int varError_Number = 0;

            //    DataSet Sql_MyDataSet = new DataSet();


            //    try
            //    {
            //        Sql_MyDataSet = (DataSet)Session["Acc_MSubLedgerAccount_DataSet"];


            //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            //        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows.Count;

            //        int varDeletedsubLedgerAccountID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows[pvarDataSet_RowCounter]["subLedgerAccountID"]; ;

            //        //$$$ If delete from dataset is successful
            //        if (Delete_From_DataSet(Sql_MyDataSet))
            //        {
            //            //*** Screen wise changes for parameter
            //            varError_Number = objWS_Account.Acc_MSubledgerAccount_Delete(varDeletedsubLedgerAccountID);

            //            //$$$ If delete from database is successful
            //            if (varError_Number == 0)
            //            {
            //                Sql_MyDataSet.AcceptChanges();
            //                Session["Acc_MSubLedgerAccount_DataSet"] = Sql_MyDataSet;

            //                //$$$ If only one record was present and that was deleted suceessfully.
            //                if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
            //                {
            //                    Clear_Page_Control();
            //                    Set_Operation_Button();
            //                }
            //                //$$$ If last record was deleted and that was deleted suceessfully.
            //                else
            //                {
            //                    if (varTotalCount == (pvarDataSet_RowCounter + 1))
            //                    {
            //                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
            //                    }
            //                    Set_Control_Value_From_DataSet();
            //                    Set_Navigate_Button();

            //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
            //                }
            //            }
            //            //$$$ If delete from database is not successful
            //            else
            //            {
            //                Sql_MyDataSet.RejectChanges();
            //                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
            //            }
            //        }
            //        //$$$ If delete from dataset is not successful
            //        else
            //        {
            //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
            //        }
            //    }
            //    catch
            //    {
            //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
            //    }
            //    finally
            //    {
            //        objWS_Account = null;
            //        Sql_MyDataSet = null;

            //    }
            //}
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
                // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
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
                ajxmngr.Alert(ex.Message);
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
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
                Sql_MyDataSet = (DataSet)Session["Acc_MSubLedgerAccount_DataSet"];
                

                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else 
                {
                    
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString();
                }
                object obj = "obj";
                int a = (int)(obj);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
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

        protected void btnExit_Click(object sender, EventArgs e)
        {
            Response.Redirect("pg_Exit.aspx");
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
                    
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["Acc_MSubLedgerAccount_DataAdapter"];

                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["Acc_MSubLedgerAccount_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MsubLedgerAccount].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString();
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

        protected void imgbtnSearchCode_Click(object sender, ImageClickEventArgs e)
        {
            string sSearchText = string.Empty;
            string windowsize = string.Empty;
            //if (this.ddlHospitals.SelectedValue != subConstants.SELECT)
            //{
            //    sSearchText = this.ddlHospitals.SelectedItem.Text;
            //}

            windowsize = "width=632,height=386";
            //BL_Common.Common.PopUpWindow(this, txtCode.Text, "1", sSearchText, windowsize, "YES", "NO");
        }

        protected void btnAddCompanywiseInformation_Click(object sender, EventArgs e)
        {
            Response.Redirect("pg_Acc_MSubLedgerAccount_CompanyInfo.aspx");
        }

        protected void FillCombo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbControlAccountType,BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_controlaccounttype,BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MSubledgerAccount);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbAutomaticPostingAccountType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_postingaccounttype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        protected void txtChartofAccount_TextChanged(object sender, EventArgs e)
        {
            if (!txtChartofAccountCode.Text.Equals(""))
            {
                //DataRow My_DataRow; DataSet My_DataSet = new DataSet();SqlDataAdapter My_SqlDataAdapter;
                //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, txtChartofAccountCode.Text.Trim(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter);
                //hdfChartofAccountID.Value = My_DataRow["ID"].ToString();
                //txtChartofAccountCode.Text = My_DataRow["Code"].ToString();
                //txtChartofAccountDescription.Text = My_DataRow["Description"].ToString();
            }
            else
            {
                txtChartofAccountDescription.Text = "";
                hdfChartofAccountID.Value = "";
            }
        }


        protected void txtAccountGroup_TextChanged(object sender, EventArgs e)
        {
            if (!txtAccountGroupCode.Text.Equals(""))
            {
                //DataRow My_DataRow; DataSet My_DataSet = new DataSet();SqlDataAdapter My_SqlDataAdapter;
                //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup, txtAccountGroupCode.Text.Trim(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", txtAccountGroupCode.Text.Trim(), hdfChartofAccountID.Value, true);
                //hdfAccountGroupID.Value = My_DataRow["ID"].ToString();
                //txtAccountGroupCode.Text = My_DataRow["Code"].ToString();
                //txtAccountGroupDescription.Text = My_DataRow["Description"].ToString();
            }
            else
            {
                txtAccountGroupDescription.Text = "";
                hdfAccountGroupID.Value = "";
            }
        }


        protected void txtCompany_TextChanged(object sender, EventArgs e)
        {
            //if (!txtCompanyCode.Text.Equals(""))
            //{
            //    DataRow My_DataRow; DataSet My_DataSet = new DataSet();SqlDataAdapter My_SqlDataAdapter;
            //    Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtCompanyCode.Text.Trim(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter, BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", txtCompanyCode.Text.Trim(), 0, 0, 0, 0, 0, 0, 0, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, true);
            //    hdfCompanyID.Value = My_DataRow["ID"].ToString();
            //    txtCompanyCode.Text = My_DataRow["Code"].ToString();
            //    txtCompanyDescription.Text = My_DataRow["Description"].ToString();
            //}
            //else
            //{
            //    txtCompanyDescription.Text = "";
            //    hdfCompanyID.Value = "";
            //}
        }
    }
}
