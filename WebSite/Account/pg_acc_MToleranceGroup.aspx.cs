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


namespace DentaSoft.Account
{
    public partial class pg_acc_MToleranceGroup : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_Acc_mtolerancegroup = 0;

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
                rqfvCode.ErrorMessage = (Session["Acc_mtolerancegroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["Acc_mtolerancegroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["Acc_mtolerancegroup_DataSet"] == null ? null : (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr,(Session["Acc_mtolerancegroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Acc_mtolerancegroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                ViewState["ToleranceGroupID"] = 0;
                ViewState["Code"] = 0;
                txtCode.Text = "";
                txtDescription.Text = "";                
                txtExpen.Text = "";
                txtExpensePercent.Text = "";
                txtGainAdjust.Text="";
                txtGainAmt.Text="";
                txtGainPer.Text="";
                txtLossAdjust.Text="";
                txtLossAmt.Text="";
                txtLossPer.Text="";
                txtReven.Text="";
                txtRevenuePer.Text="";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
               
                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup)] = null;
                                


                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["Acc_mtolerancegroup_DataAdapter"] = null;
                Session["Acc_mtolerancegroup_DataSet"] = null;

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (Session["Acc_mtolerancegroup_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["GainAmount"] = Convert.ToDecimal(txtGainAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGainAmt.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["GainPercentage"] = Convert.ToDecimal(txtGainPer.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGainPer.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["GainAdjustmentDiscount"] = Convert.ToDecimal(txtGainAdjust.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGainAdjust.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["LossAmount"] = Convert.ToDecimal(txtLossAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLossAmt.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["LossPercentage"] = Convert.ToDecimal(txtLossPer.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLossPer.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["LossAdjustmentDiscount"] = Convert.ToDecimal(txtLossAdjust.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLossAdjust.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["RevenueAmount"] = Convert.ToDecimal(txtReven.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtReven.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["RevenuePercentage"] = Convert.ToDecimal(txtRevenuePer.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRevenuePer.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["ExpenseAmount"] = Convert.ToDecimal(txtExpen.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExpen.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["ExpensePercentage"] = Convert.ToDecimal(txtExpensePercent.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExpensePercent.Text);

                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text;
                }

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["Acc_mtolerancegroup_DataSet"] = Sql_MyDataSet;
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

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["ToleranceGroupID"] = (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["ToleranceGroupID"].ToString();
                ViewState["CompanyID"] = (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCode.Text = (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                txtGainAmt.Text = (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["GainAmount"].ToString();
                txtGainPer.Text = (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["GainPercentage"].ToString();
                txtGainAdjust.Text = (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["GainAdjustmentDiscount"].ToString();
                txtLossAmt.Text = (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["LossAmount"].ToString();
                txtLossPer.Text = (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["LossPercentage"].ToString();
                txtLossAdjust.Text = (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["LossAdjustmentDiscount"].ToString();
                txtReven.Text = (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["RevenueAmount"].ToString();
                txtRevenuePer.Text = (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["RevenuePercentage"].ToString();
                txtExpen.Text = (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["ExpenseAmount"].ToString();
                txtExpensePercent.Text = (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["ExpensePercentage"].ToString();                
                //*** Screen wise changes

                lblCreatedBy.Text = (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();                

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows.Count.ToString();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup)] = null;
                
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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

        #region Saving_Validation
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(int varToleranceGroupID, int varCompantID, String callingbtnID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup), Convert.ToInt32(ViewState["ToleranceGroupID"]), Convert.ToInt32(ViewState["CompanyID"]), 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup)] = SQL_MyDataSet_MultiLanguage_Information;

                if (callingbtnID == btnDelete.ID)
                {
                    bool varRetValue;
                    SqlCommand SQL_MyCommand = new SqlCommand();
           
                    SQL_MyCommand.CommandType = CommandType.Text;
                    SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand.Connection.Open();
                    }

                    SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".fn_check_Acc_mtolerancegroup_mapped(" + varToleranceGroupID + "," + varCompantID + ")";
                    varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
                    if (varRetValue)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (((txtGainAmt.Text.Trim() == "" || txtGainAmt.Text.Trim() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    && (txtGainPer.Text.Trim() == "" || txtGainPer.Text.Trim() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    && (txtGainAdjust.Text.Trim() == "" || txtGainAdjust.Text.Trim() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    && (txtLossAmt.Text.Trim() == "" || txtLossAmt.Text.Trim() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    && (txtLossPer.Text.Trim() == "" || txtLossPer.Text.Trim() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    && (txtLossAdjust.Text.Trim() == "" || txtLossAdjust.Text.Trim() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    && (txtReven.Text.Trim() == "" || txtReven.Text.Trim() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    && (txtRevenuePer.Text.Trim() == "" || txtRevenuePer.Text.Trim() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    && (txtExpen.Text.Trim() == "" || txtExpen.Text.Trim() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    && (txtExpensePercent.Text.Trim() == "" || txtExpensePercent.Text.Trim() == BL_Common.Common.Const_Zero_Value_In_String_DataType)))
                {
                        ajxmngr.Alert((Session["Acc_mtolerancegroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                        if (txtGainAmt.Text.Trim() == "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGainAmt);
                        }
                        else if (txtGainPer.Text.Trim() == "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGainPer);
                        }
                        else if (txtGainAdjust.Text.Trim() == "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGainAdjust);
                        }
                        else if (txtLossAmt.Text.Trim() == "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLossAmt);
                        }
                        else if (txtLossPer.Text.Trim() == "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLossPer);
                        }
                        else if (txtLossAdjust.Text.Trim() == "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLossAdjust);
                        }
                        else if (txtReven.Text.Trim() == "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReven);
                        }
                        else if (txtRevenuePer.Text.Trim() == "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRevenuePer);
                        }
                        else if (txtExpen.Text.Trim() == "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExpen);
                        }
                        else if (txtExpensePercent.Text.Trim() == "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtExpensePercent);
                        }
                                                                                                         
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup) + ",'" + ViewState["ToleranceGroupID"].ToString() + "','" + ViewState["CompanyID"].ToString() + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup) + ",'" + ViewState["ToleranceGroupID"].ToString() + "','" + ViewState["CompanyID"].ToString() + "',0,true,0)", true);
        }

        protected void Page_Load(object sender, EventArgs e)
        {                            
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {   
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Acc_mtolerancegroup_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup, HyperLinkScreen_Help);
                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.
                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvCode.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }

                    
                    {
                        //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTolerancegroup);
                    }

                    ViewState["ToleranceGroupID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    ViewState["CompanyID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    txtCompany.Text = objLogin_Information.LoginCompany;
                    txtCompanycode.Text = objLogin_Information.LoginCompanyCode;
                    txtCurrency.Text = objLogin_Information.LocalCurrencyID.ToString();
                    Set_Validator_Error_Message();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    Set_Operation_Button();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Account = null;
                }
            }
        }

        protected void imgbtnSearchCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Code"].ToString() != "")
                {
                    txtCode.Text = My_DataRow["Code"].ToString();
                    txtDescription.Text = My_DataRow["Description"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                string varToleranceGroupCode;
                int varError_Number = 0;

                if (Saving_Validation(Convert.ToInt32(ViewState["ToleranceGroupID"]), Convert.ToInt32(ViewState["CompanyID"]), btnSave.ID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["Acc_mtolerancegroup_DataSet"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Account.Acc_MToleranceGroup_Update(
                            (int)Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[pvarDataSet_RowCounter]["ToleranceGroupID"],
                            txtCode.Text.Trim(),
                            txtDescription.Text.Trim(),
                            Convert.ToDecimal(txtGainAmt.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGainAmt.Text.Trim()),
                            Convert.ToDecimal(txtGainPer.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGainPer.Text.Trim()),
                            Convert.ToDecimal(txtGainAdjust.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGainAdjust.Text.Trim()),
                            Convert.ToDecimal(txtLossAmt.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLossAmt.Text.Trim()),
                            Convert.ToDecimal(txtLossPer.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLossPer.Text.Trim()),
                            Convert.ToDecimal(txtLossAdjust.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLossAdjust.Text.Trim()),
                            Convert.ToDecimal(txtReven.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtReven.Text.Trim()),
                            Convert.ToDecimal(txtRevenuePer.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRevenuePer.Text.Trim()),
                            Convert.ToDecimal(txtExpen.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExpen.Text.Trim()),
                            Convert.ToDecimal(txtExpensePercent.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExpensePercent.Text.Trim()),
                            (bool)ViewState["AutomaticNumberingSystem"],
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup)] as DataSet).Copy()));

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
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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

                        //$$$ If Screen is in insert mode then insert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Account.Acc_MToleranceGroup_Insert(txtCode.Text.Trim(), txtDescription.Text.Trim(),
                            Convert.ToDecimal(txtGainAmt.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGainAmt.Text.Trim()),
                            Convert.ToDecimal(txtGainPer.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGainPer.Text.Trim()),
                            Convert.ToDecimal(txtGainAdjust.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGainAdjust.Text.Trim()),
                            Convert.ToDecimal(txtLossAmt.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLossAmt.Text.Trim()),
                            Convert.ToDecimal(txtLossPer.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLossPer.Text.Trim()),
                            Convert.ToDecimal(txtLossAdjust.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLossAdjust.Text.Trim()),
                            Convert.ToDecimal(txtReven.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtReven.Text.Trim()),
                            Convert.ToDecimal(txtRevenuePer.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRevenuePer.Text.Trim()),
                            Convert.ToDecimal(txtExpen.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExpen.Text.Trim()),
                            Convert.ToDecimal(txtExpensePercent.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtExpensePercent.Text.Trim()),
                            (bool)ViewState["AutomaticNumberingSystem"],
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup)] as DataSet).Copy()),
                            out varToleranceGroupCode);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varToleranceGroupCode;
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                      
                        
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert(ex.Message);
                            //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert(ex.Message);
                            // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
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
                //*** Screen wise changes for parameter
                SearchResult = objWS_Account.Acc_MToleranceGroup_Search(0, txtCode.Text.Trim(), txtDescription.Text.Trim(), out Sql_MyDataSet,
                out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["Acc_mtolerancegroup_DataSet"] = Sql_MyDataSet;
                    Session["Acc_mtolerancegroup_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup, txtCode, txtCode.ID, imgbtnSearchCode.ID, "", 0, "");
        }

        #endregion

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
                if (Saving_Validation(Convert.ToInt32(ViewState["ToleranceGroupID"]), Convert.ToInt32(ViewState["CompanyID"]), btnDelete.ID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    objWS_Account = new WS_DentaSoft.WS_Account();
                    int varError_Number = 0;

                    DataSet Sql_MyDataSet = new DataSet();

                    try
                    {
                        Sql_MyDataSet = (Session["Acc_mtolerancegroup_DataSet"] as DataSet);
                        int varTotalCount = (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows.Count;
                        int varDeletedToleranceGroupID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[(int)ViewState["DataSet_RowCounter"]]["ToleranceGroupID"]);
                        int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows[(int)ViewState["DataSet_RowCounter"]]["CompanyID"]);

                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_Account.Acc_MToleranceGroup_Delete(varDeletedToleranceGroupID);
                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["Acc_mtolerancegroup_DataSet"] = Sql_MyDataSet;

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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                        //$$$ If delete from dataset is not successful
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    }
                    finally
                    {
                        objWS_Account = null;
                        Sql_MyDataSet = null;
                    }
                }
            }
        }
       
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["Acc_mtolerancegroup_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["Acc_mtolerancegroup_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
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
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    txtCompany.Text = objLogin_Information.LoginCompany;
                    txtCompanycode.Text = objLogin_Information.LoginCompanyCode;
                    txtCurrency.Text = objLogin_Information.LocalCurrencyID.ToString();
                    Set_Operation_Button();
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
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["Acc_mtolerancegroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_Acc_mtolerancegroup].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //Exit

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MToleranceGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if ((txtCode.Text != ""))
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanycode.ID.ToString())
                                        {
                                            //varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanycode);
                                            varControlArrayList.Add(txtCompany);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            ViewState["Search_From_TextChange"] = true;
                                        }
                                    }
                                    break;
                            }
                            Session[BL_Common.Common.Const_Search_Component_Result_Session] = null;
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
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
    }
}
