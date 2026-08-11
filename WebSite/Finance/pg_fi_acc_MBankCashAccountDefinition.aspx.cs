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

namespace DentaSoft.Finance
{
    public partial class pg_fi_acc_MBankCashAccountDefinition : System.Web.UI.Page
    {
        //*** Replace FI_ACC_MBankCashAccountDefinition With the your table name
        //*** Replace WS_Finance With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_BankCashAccountDefinition = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Finance objWS_Finance;

        int pvarDataSet_RowCounter;

        /// Grid New Code
        //*** Changes required grid column uniquename constants
        //const string pconst_grdAccountDefinationInformation_Edit = "Edit";
        //const string pconst_grdAccountDefinationInformation_Delete = "Delete";
        //const string pconst_grdAccountDefinationInformation_BankCashAccountDefinitionDetailID = "BankCashAccountDefinitionDetailID";
        //const string pconst_grdAccountDefinationInformation_BankCashAccountDefinitionID = "BankCashAccountDefinitionID";
        //const string pconst_grdAccountDefinationInformation_BankChargeTypeUserDefineTypeID = "BankChargeTypeUserDefineTypeID#";
        //const string pconst_grdAccountDefinationInformation_BankChargeTypeUserDefineTypeCode = "BankChargeTypeUserDefineTypeCode@";
        //const string pconst_grdAccountDefinationInformation_BankChargeTypeUserDefineType = "BankChargeTypeUserDefineType$";
        //const string pconst_grdAccountDefinationInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID#";
        //const string pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode = "GeneralLedgerAccountCode@";
        //const string pconst_grdAccountDefinationInformation_GeneralLedgerAccount = "GeneralLedgerAccount$";
        //const string pconst_grdAccountDefinationInformation_EffectiveFrom = "EffectiveFrom#";
        //const string pconst_grdAccountDefinationInformation_EffectiveTo = "EffectiveTo";
        //const string pconst_grdAccountDefinationInformation_Createdby = "Createdby";
        //const string pconst_grdAccountDefinationInformation_CreationDate = "CreationDate";
        //const string pconst_grdAccountDefinationInformation_ModifyBy = "ModifyBy";
        //const string pconst_grdAccountDefinationInformation_ModificationDate = "ModificationDate";

        ////*** Changes required grid column index constants

        //const int pconst_grdAccountDefinationInformation_ColIndex_Edit = 0;
        //const int pconst_grdAccountDefinationInformation_ColIndex_Delete = 1;
        //const int pconst_grdAccountDefinationInformation_ColIndex_BankCashAccountDefinitionDetailID = 2;
        //const int pconst_grdAccountDefinationInformation_ColIndex_BankCashAccountDefinitionID = 3;
        //const int pconst_grdAccountDefinationInformation_ColIndex_BankChargeTypeUserDefineTypeID = 4;
        //const int pconst_grdAccountDefinationInformation_ColIndex_BankChargeTypeUserDefineTypeCode = 5;
        //const int pconst_grdAccountDefinationInformation_ColIndex_BankChargeTypeUserDefineType = 6;
        //const int pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccountID = 7;
        //const int pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccountCode = 8;
        //const int pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccount = 9;
        //const int pconst_grdAccountDefinationInformation_ColIndex_EffectiveFrom = 10;
        //const int pconst_grdAccountDefinationInformation_ColIndex_EffectiveTo = 11;
        //const int pconst_grdAccountDefinationInformation_ColIndex_Createdby = 12;
        //const int pconst_grdAccountDefinationInformation_ColIndex_CreationDate = 13;
        //const int pconst_grdAccountDefinationInformation_ColIndex_ModifyBy = 14;
        //const int pconst_grdAccountDefinationInformation_ColIndex_ModificationDate = 15;

        ///Grid New Code

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvChartOfAccount.ErrorMessage = (Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvBankCashAccountCode.ErrorMessage = (Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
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

                //*** Screen wise changes

                //Grid New Code
                ViewState["BankCashAccountDefinitionID"] = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankCashAccountDefinitionID"];
                //Grid New Code
                txtCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["Description"].ToString();

                cmbCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();

                hdfChartofAccountID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["ChartOfAccountID"].ToString();
                txtChartofAccountCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["ChartOfAccountCode"].ToString();
                txtChartofAccount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["ChartOfAccount"].ToString();

                txtChartofAccountCode.ReadOnly = true;
                imgbtnChartofAccountCode.Enabled = false;

                hdfBankCashAccountID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankCashAccountID"].ToString();
                txtBankCashAccountCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankCashAccountCode"].ToString();
                txtBankCashAccount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankCashAccount"].ToString();

                chkIsCashAccount.Checked = (bool)(Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["IsCashAccount"]);
                //*** Screen wise changes

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows.Count.ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_ACC_MBankCashAccountDefinition_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["CurrencyID"] = Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["ChartOfAccountID"] = Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["ChartOfAccountCode"] = txtChartofAccountCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["ChartOfAccount"] = txtChartofAccount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankCashAccountID"] = Convert.ToInt32(hdfBankCashAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashAccountID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankCashAccountCode"] = txtBankCashAccountCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankCashAccount"] = txtBankCashAccount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["IsCashAccount"] = chkIsCashAccount.Checked;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["FI_ACC_MBankCashAccountDefinition_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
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
                cmbCurrency.Text = "";

                hdfChartofAccountID.Value = "";
                txtChartofAccountCode.Text = "";
                txtChartofAccount.Text = "";

                txtChartofAccountCode.ReadOnly = false;
                imgbtnChartofAccountCode.Enabled = true;

                hdfBankCashAccountID.Value = "";
                txtBankCashAccountCode.Text = "";
                txtBankCashAccount.Text = "";

                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                chkIsCashAccount.Checked = false;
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

                Session["FI_ACC_MBankCashAccountDefinition_DataAdapter"] = null;
                Session["FI_ACC_MBankCashAccountDefinition_DataSet"] = null;

                //Grid New Code
                ViewState["BankCashAccountDefinitionID"] = 0;
                //Grid New Code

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

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount, txtChartofAccountCode, txtChartofAccountCode.ID, imgbtnChartofAccountCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtBankCashAccountCode, txtBankCashAccountCode.ID, imgbtnBankCashAccountCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, hlnkHelp);
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    objWS_Finance = new WS_DentaSoft.WS_Finance();
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Finance.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.

                    Set_Validator_Error_Message();
                    Fill_Combo();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;
                    //Grid New Code
                    ViewState["BankCashAccountDefinitionID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    Set_Default_Value_In_Controls();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    //multilanguage

                    Set_Operation_Button();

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
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Finance = null;

                }
            }
        }

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            cmbCurrency.SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
            txtChartofAccountCode.Text = objLogin_Information.LoginCompanyChartOfAccountCode;
            txtChartofAccount.Text = objLogin_Information.LoginCompanyChartOfAccount;
            hdfChartofAccountID.Value = objLogin_Information.LoginCompanyChartOfAccountID.ToString();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                string varBankCashAccountDefinitionCode;
                int varBankCashAccountDefinitionID;
                int varError_Number = 0;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //$$$ If Screen is in edit mode then update record
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = (DataSet)Session["FI_ACC_MBankCashAccountDefinition_DataSet"];

                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                        //*** Screen wise changes for parameters
                        varError_Number = objWS_Finance.FI_ACC_MBankCashAccountDefinition_Update(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, (int)Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows[pvarDataSet_RowCounter]["BankCashAccountDefinitionID"], txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), Convert.ToInt32(hdfBankCashAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashAccountID.Value), chkIsCashAccount.Checked, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"]);

                        Sql_MyDataSet = null;

                        //$$$ If update into database is sucessful
                        if (varError_Number == 0)
                        {
                            //$$$ If insert into dataset is sucessful
                            if (Update_Into_DataSet())
                            {
                                //Grid New Code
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
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    //$$$ If Screen is in insert mode then inseert record
                    else
                    {
                        //*** Screen wise changes for parameters
                        varError_Number = objWS_Finance.FI_ACC_MBankCashAccountDefinition_Insert(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), Convert.ToInt32(hdfBankCashAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashAccountID.Value), chkIsCashAccount.Checked, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], out varBankCashAccountDefinitionCode, out varBankCashAccountDefinitionID);

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            Clear_Page_Control(true);
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varBankCashAccountDefinitionCode;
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
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                }
                catch
                {
                    //$$$ If Screen is in edit mode
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    //$$$ If Screen is in insert mode
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_Finance = null;
                }
            }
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
                    SearchResult = objWS_Finance.FI_ACC_MBankCashAccountDefinition_Search(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), 0, 0, 0, false, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Finance.FI_ACC_MBankCashAccountDefinition_Search(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), Convert.ToInt32(hdfBankCashAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankCashAccountID.Value), chkIsCashAccount.Checked, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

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

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_Finance = null;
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
                objWS_Finance = new WS_DentaSoft.WS_Finance();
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
                        varError_Number = objWS_Finance.FI_ACC_MBankCashAccountDefinition_Delete(varDeletedBankCashAccountDefinitionID);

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
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_Finance = null;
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_ACC_MBankCashAccountDefinition_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_BankCashAccountDefinition].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void imgbtnChartofAccountCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtChartofAccountCode_TextChanged(sender, e);
        }

        protected void imgbtnBankCashAccountCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBankCashAccountCode_TextChanged(sender, e);
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
            }
        }

        protected void txtChartofAccountCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount, txtChartofAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtChartofAccountCode.ID, out My_DataRow);
            hdfChartofAccountID.Value = My_DataRow["ID"].ToString();
            txtChartofAccountCode.Text = My_DataRow["Code"].ToString();
            txtChartofAccount.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            hdfBankCashAccountID.Value = "";
            txtBankCashAccountCode.Text = "";
            txtBankCashAccount.Text = "";

            if (hdfChartofAccountID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashAccountCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
            }
        }

        protected void txtBankCashAccountCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfChartofAccountID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtBankCashAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashAccountCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfChartofAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartofAccountID.Value), 0, "", txtBankCashAccountCode.Text.ToString(), "", (byte)BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Bank_Cash_PTT_Account, 0, "", true, 0);
                hdfBankCashAccountID.Value = My_DataRow["ID"].ToString();
                txtBankCashAccountCode.Text = My_DataRow["Code"].ToString();
                txtBankCashAccount.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
                if (hdfBankCashAccountID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashAccountCode);
                }
            }
            else
            {
                txtBankCashAccountCode.Text = "";
                ajxmngr.Alert((Session["FI_ACC_MBankCashAccountDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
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
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition:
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MChartOfAccount:
                                    {
                                        if (varSearchComponent[2].ToString() == txtChartofAccountCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfChartofAccountID);
                                            varControlArrayList.Add(txtChartofAccountCode);
                                            varControlArrayList.Add(txtChartofAccount);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            hdfBankCashAccountID.Value = "";
                                            txtBankCashAccountCode.Text = "";
                                            txtBankCashAccount.Text = "";

                                            if (hdfChartofAccountID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashAccountCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChartofAccountCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount:
                                    {
                                        if (varSearchComponent[2].ToString() == txtBankCashAccountCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfBankCashAccountID);
                                            varControlArrayList.Add(txtBankCashAccountCode);
                                            varControlArrayList.Add(txtBankCashAccount);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfBankCashAccountID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashAccountCode);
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
    }
}
