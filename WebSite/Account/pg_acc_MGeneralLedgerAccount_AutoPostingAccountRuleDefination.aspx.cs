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
using AjaxControlToolkit;
namespace DentaSoft.Account
{
    public partial class pg_acc_MGeneralLedgerAccount_AutoPostingAccountRuleDefination : System.Web.UI.Page
    {
        //*** Replace Autoposting_Account_Rule_Defination With the your table name
        //*** Replace WS_Account With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration
        const byte pconstDataSet_Table_Acc_MPostingAccountRuleDefinationl = 0;
        int pvarDataSet_RowCounter;
        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdAccountDetailInformation_Edit = "Edit";
        const string pconst_grdAccountDetailInformation_Delete = "Delete";
        const string pconst_grdAccountDetailInformation_PostingAccountDefinationID = "PostingAccountDefinationID";
        const string pconst_grdAccountDetailInformation_ChartOfAccountID = "ChartOfAccountID#";
        const string pconst_grdAccountDetailInformation_ChartOfAccountCode = "ChartOfAccountCode@";
        const string pconst_grdAccountDetailInformation_ChartOfAccount = "ChartOfAccount$";
        const string pconst_grdAccountDetailInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID#";
        const string pconst_grdAccountDetailInformation_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdAccountDetailInformation_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdAccountDetailInformation_AccountGroupID = "AccountGroupID";
        const string pconst_grdAccountDetailInformation_AccountGroupCode = "AccountGroupCode";
        const string pconst_grdAccountDetailInformation_AccountGroup = "AccountGroup";
        const string pconst_grdAccountDetailInformation_CurrencyID = "CurrencyID#";
        const string pconst_grdAccountDetailInformation_Currency = "Currency";
        const string pconst_grdAccountDetailInformation_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdAccountDetailInformation_EffectiveTo = "EffectiveTo";
        const string pconst_grdAccountDetailInformation_EffectiveFrom_Old = "EffectiveFrom_Old";
        const string pconst_grdAccountDetailInformation_CreatedBy = "CreatedBy";
        const string pconst_grdAccountDetailInformation_CreationDate = "CreationDate";
        const string pconst_grdAccountDetailInformation_ModifyBy = "ModifyBy";
        const string pconst_grdAccountDetailInformation_ModifyDate = "ModificationDate";

        const string pconst_grdAccountDetailInformation_EffectiveFrom_TextBoxID = "txtEffectiveFrom";
        const string pconst_grdAccountDetailInformation_EffectiveFrom_CalendarID = "calEffectiveFrom";

        const string pconst_grdAccountDetailInformation_EffectiveTo_TextBoxID = "txtEffectiveTo";
        const string pconst_grdAccountDetailInformation_EffectiveTo_CalendarID = "calEffectiveTo";

        //const string pconst_grdAccountDetailInformation_IsLock = "IsLock";
        //*** Changes required grid column index constants

        const int pconst_grdAccountDetailInformation_ColIndex_Update = 0;
        const int pconst_grdAccountDetailInformation_ColIndex_Delete = 1;
        const int pconst_grdAccountDetailInformation_ColIndex_PostingAccountDefinationID = 2;
        const int pconst_grdAccountDetailInformation_ColIndex_ChartOfAccountID = 3;
        const int pconst_grdAccountDetailInformation_ColIndex_ChartOfAccountCode = 4;
        const int pconst_grdAccountDetailInformation_ColIndex_ChartOfAccount = 5;
        const int pconst_grdAccountDetailInformation_ColIndex_GeneralLedgerAccountID = 6;
        const int pconst_grdAccountDetailInformation_ColIndex_GeneralLedgerAccountCode = 7;
        const int pconst_grdAccountDetailInformation_ColIndex_GeneralLedgerAccount = 8;
        const int pconst_grdAccountDetailInformation_ColIndex_AccountGroupID = 9;
        const int pconst_grdAccountDetailInformation_ColIndex_AccountGroupCode = 10;
        const int pconst_grdAccountDetailInformation_ColIndex_AccountGroup =11;
        const int pconst_grdAccountDetailInformation_ColIndex_CurrencyID = 12;
        const int pconst_grdAccountDetailInformation_ColIndex_Currency = 13;
        const int pconst_grdAccountDetailInformation_ColIndex_EffectiveFrom = 14;
        const int pconst_grdAccountDetailInformation_ColIndex_EffectiveTo = 15;
        const int pconst_grdAccountDetailInformation_ColIndex_EffectiveFrom_Old = 16;
        const int pconst_grdAccountDetailInformation_ColIndex_CreatedBy = 17;
        const int pconst_grdAccountDetailInformation_ColIndex_CreatedDate = 18;
        const int pconst_grdAccountDetailInformation_ColIndex_ModifyBy = 19;
        const int pconst_grdAccountDetailInformation_ColIndex_ModifyDate = 20;
        //Grid New Code

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Autoposting_Account_Rule_Defination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Autoposting_Account_Rule_Defination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToBoolean(ViewState["ScreenInEditMode"]), false, pnlOperationButton, false);
                Set_Navigate_Button();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["Autoposting_Account_Rule_Defination"] as DataSet) == null ? null : (Session["Autoposting_Account_Rule_Defination"] as DataSet).Tables[pconstDataSet_Table_Acc_MPostingAccountRuleDefinationl]), Convert.ToInt32(ViewState["DataSet_RowCounter"]), pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion
        
        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["PostingAccountDefinationID"] = (Session["Autoposting_Account_Rule_Defination"] as DataSet).Tables[pconstDataSet_Table_Acc_MPostingAccountRuleDefinationl].Rows[pvarDataSet_RowCounter]["PostingAccountDefinationID"].ToString();
                cmbControlaccounttype.SelectedValue = (Session["Autoposting_Account_Rule_Defination"] as DataSet).Tables[pconstDataSet_Table_Acc_MPostingAccountRuleDefinationl].Rows[pvarDataSet_RowCounter]["ControlAccountTypeID"].ToString();
                cmbAutopostingaccounttype.SelectedValue = (Session["Autoposting_Account_Rule_Defination"] as DataSet).Tables[pconstDataSet_Table_Acc_MPostingAccountRuleDefinationl].Rows[pvarDataSet_RowCounter]["PostingAccountTypeID"].ToString();                
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)Session["Autoposting_Account_Rule_Defination"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes

                Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_MPostingAccountRuleDefinationl].Rows[pvarDataSet_RowCounter]["ControlAccountTypeID"] = Convert.ToByte(cmbControlaccounttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbControlaccounttype.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_MPostingAccountRuleDefinationl].Rows[pvarDataSet_RowCounter]["PostingAccountTypeID"] = Convert.ToByte(cmbAutopostingaccounttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAutopostingaccounttype.SelectedValue);
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["Autoposting_Account_Rule_Defination"] = Sql_MyDataSet;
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
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_MPostingAccountRuleDefinationl].Rows[pvarDataSet_RowCounter].Delete();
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

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvControlaccounttype.ErrorMessage = (Session["Autoposting_Account_Rule_Defination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvAutopostingaccounttype.ErrorMessage = (Session["Autoposting_Account_Rule_Defination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet
           (
               bool varFromClearScreen
           )
        {
            try
            {
                if (Search_Detail_Information(varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdAccountDetailInformation);
                    grdAccountDetailInformation.DataSource = (DataSet)Session["Autoposting_Account_Rule_Defination"];
                    grdAccountDetailInformation.DataBind();

                    ViewState["Item_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                bool varFromClearScreen
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAccountDetailInformation);                    
                    Session["Autoposting_Account_Rule_Defination"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["Autoposting_Account_Rule_Defination_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_Account.FI_Acc_MPostingAccountDefination_Search_Detail_Information(0, Convert.ToByte(cmbControlaccounttype.SelectedValue == "" ? "" : cmbControlaccounttype.SelectedValue), Convert.ToByte(cmbAutopostingaccounttype.SelectedValue == "" ? "" : cmbAutopostingaccounttype.SelectedValue), out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);
                    Session["Autoposting_Account_Rule_Defination"] = SQL_MyDataSet_Detail_Information;
                    Session["Autoposting_Account_Rule_Defination_DataAdapter"] = SQL_MyDataAdapter;
                    Session["Autoposting_Account_Rule_Defination_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                optAutopostingaccounttype.Checked = true;
                optControlaccounttype.Checked = false;
                cmbAutopostingaccounttype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                OptionChanged();

                ViewState["ScreenInEditMode"] = false;
                ViewState["Set_Edit_Delete_Column"] = false;
                Set_Grid_Value_From_DataSet(true);
                ViewState["DataSet_RowCounter"] = -1;

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Set_Operation_Button();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbControlaccounttype);
                //*** Screen wise changes set focus on first control of page.                
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Autoposting_Account_Rule_Defination"];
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
                                DataSet_Row[pconst_grdAccountDetailInformation_Delete] = false;
                                DataSet_Row[pconst_grdAccountDetailInformation_PostingAccountDefinationID] = 0;
                                //ViewState["pconst_grdAccountDetailInformation_DetailSerialNo"] = grdAccountDetailInformation.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["Autoposting_Account_Rule_Defination"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdAccountDetailInformation_Edit] = true;
                                Session["Autoposting_Account_Rule_Defination"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAccountDetailInformation.Items.Count + " );", true);
                            ViewState["Detail_Info_Changed"] = true;
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Autoposting_Account_Rule_Defination"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountDetailInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountDetailInformation_Delete]);
                    Session["Autoposting_Account_Rule_Defination"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
                
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdAccountDetailInformation_ChartOfAccountID)
                {
                    ajxmngr.Alert((Session["Autoposting_Account_Rule_Defination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDetailInformation, varItemIndex, pconst_grdAccountDetailInformation_ChartOfAccountCode, false);
                }
                if (varColumnUniqueName == pconst_grdAccountDetailInformation_GeneralLedgerAccountID)
                {
                    ajxmngr.Alert((Session["Autoposting_Account_Rule_Defination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDetailInformation, varItemIndex, pconst_grdAccountDetailInformation_GeneralLedgerAccountCode, false);
                }
                if (varColumnUniqueName == pconst_grdAccountDetailInformation_CurrencyID)
                {
                    ajxmngr.Alert((Session["Autoposting_Account_Rule_Defination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDetailInformation, varItemIndex, pconst_grdAccountDetailInformation_CurrencyID, false);
                }
                if (varColumnUniqueName == pconst_grdAccountDetailInformation_EffectiveFrom)
                {
                    ajxmngr.Alert((Session["Autoposting_Account_Rule_Defination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    //BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAccountDetailInformation, varItemIndex, pconst_grdAccountDetailInformation_EffectiveFrom, "txtEffectiveFrom", false);
                    //BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDetailInformation, varItemIndex, pconst_grdAccountDetailInformation_EffectiveFrom, false);
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountDetailInformation, varItemIndex, pconst_grdAccountDetailInformation_EffectiveFrom);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                objLogin_Information = null;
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
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Autoposting_Account_Rule_Defination_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MPostingAccountDefination, hlnkHelp);

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmPostingaccountdefination);
                    Set_Operation_Button();
                    Set_Validator_Error_Message();
                    rqfvControlaccounttype.Enabled = true;
                    lblControlaccounttype.Font.Bold = true;
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAccountDetailInformation, null);

                    if ((objLogin_Information.MultiLanguageSupported == false))
                    {                        
                        grdAccountDetailInformation.Columns[pconst_grdAccountDetailInformation_ColIndex_AccountGroup].HeaderStyle.Font.Bold = false;
                    }
                    
                    Fill_Combo();
                    Set_Grid_Value_From_DataSet(true);
                    grdAccountDetailInformation.Columns[pconst_grdAccountDetailInformation_ColIndex_GeneralLedgerAccount].HeaderStyle.Font.Italic = true;
                    optOption_CheckedChanged(sender, e);
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Set_Edit_Delete_Column"] = false;
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbControlaccounttype);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbControlaccounttype);
                }
                finally
                {
                    objWS_Account = null;
                }
            }
        }        

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbControlaccounttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_controlaccounttype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount,true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAutopostingaccounttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_postingaccounttype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        #endregion

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Page_Control();
            Set_Operation_Button();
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["Autoposting_Account_Rule_Defination_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_MPostingAccountRuleDefinationl].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["Autoposting_Account_Rule_Defination"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_MPostingAccountRuleDefinationl].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbControlaccounttype);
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                int varError_Number = 0;

                try
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["Autoposting_Account_Rule_Defination"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Account.FI_Acc_MPostingAccountDefination_Save(Convert.ToByte(cmbControlaccounttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbControlaccounttype.SelectedValue), Convert.ToByte(cmbAutopostingaccounttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAutopostingaccounttype.SelectedValue), false,
                            Sql_MyDataSet);

                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful && varRequiredFieldError == 0
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet())
                                {
                                    Set_Control_Value_From_DataSet();
                                    Set_Grid_Value_From_DataSet(false);
                                    ViewState["ScreenInEditMode"] = true;
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierAccountGroupCode);
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();

                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierAccountGroupCode);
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
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Account.FI_Acc_MPostingAccountDefination_Save(
                            Convert.ToByte(cmbControlaccounttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbControlaccounttype.SelectedValue), Convert.ToByte(cmbAutopostingaccounttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAutopostingaccounttype.SelectedValue), false,
                            Session["Autoposting_Account_Rule_Defination"] as DataSet);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                //Clear_Page_Control();
                                Set_Grid_Value_From_DataSet(false);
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)Session["Autoposting_Account_Rule_Defination"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAccountDetailInformation, false) == false)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["Autoposting_Account_Rule_Defination"] as DataSet).Tables[0], pconst_grdAccountDetailInformation_PostingAccountDefinationID, pconst_grdAccountDetailInformation_Delete, false) == false)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountDetailInformation);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (BL_Common.Grid_Common_Function.Check_For_Grid_Date_Information_With_Repeated_Column(Session, ajxmngr, grdAccountDetailInformation, (Session["Autoposting_Account_Rule_Defination"] as DataSet).Tables[pconstDataSet_Table_Acc_MPostingAccountRuleDefinationl], pconst_grdAccountDetailInformation_ColIndex_EffectiveFrom, grdAccountDetailInformation.Columns[pconst_grdAccountDetailInformation_ColIndex_EffectiveFrom].UniqueName, pconst_grdAccountDetailInformation_ColIndex_EffectiveTo, grdAccountDetailInformation.Columns[pconst_grdAccountDetailInformation_ColIndex_EffectiveTo].UniqueName, pconst_grdAccountDetailInformation_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAccountDetailInformation_ColIndex_ChartOfAccountID, pconst_grdAccountDetailInformation_ColIndex_CurrencyID) == false)
            {
               // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountDetailInformation);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAccountDetailInformation, 0, pconst_grdAccountDetailInformation_EffectiveFrom, "txtEffectiveFrom", true);
                ViewState["Set_Edit_Delete_Column"] = true;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            //{
            //    if (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountDetailInformation_EffectiveFrom.Remove(pconst_grdAccountDetailInformation_EffectiveFrom.Length - 1)]) <= objLogin_Information.LoginFinYearStartingDate || Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountDetailInformation_EffectiveFrom.Remove(pconst_grdAccountDetailInformation_EffectiveFrom.Length - 1)]) > objLogin_Information.LoginFinYearEndingDate)
            //    {
            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
            //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDetailInformation, i, pconst_grdAccountDetailInformation_EffectiveFrom, true);
            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //    }
            //    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountDetailInformation_EffectiveTo] != DBNull.Value)
            //    {
            //        if (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountDetailInformation_EffectiveTo]) <= objLogin_Information.LoginFinYearStartingDate || Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountDetailInformation_EffectiveTo]) > objLogin_Information.LoginFinYearEndingDate)
            //        {
            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
            //            BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDetailInformation, i, pconst_grdAccountDetailInformation_EffectiveTo, true);
            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //        }
            //    }
            //}

            //try
            //{
            //    DataSet Sql_MyDataSet = (Session["Autoposting_Account_Rule_Defination"] as DataSet);
            //    for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
            //    {
            //        if (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDetailInformation_Delete]) == false)
            //        {
            //            if (Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDetailInformation_EffectiveFrom_Old] == DBNull.Value)
            //            {
            //                if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDetailInformation_EffectiveFrom.Remove(pconst_grdAccountDetailInformation_EffectiveFrom.IndexOf("#"))]) < BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).Date)
            //                {
            //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDetailInformation, i, pconst_grdAccountDetailInformation_EffectiveFrom, true);
            //                    ajxmngr.Alert((Session["Autoposting_Account_Rule_Defination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
            //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                }
            //                if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDetailInformation_EffectiveFrom.Remove(pconst_grdAccountDetailInformation_EffectiveFrom.IndexOf("#"))]) <= objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDetailInformation_EffectiveFrom.Remove(pconst_grdAccountDetailInformation_EffectiveFrom.IndexOf("#"))]) > objLogin_Information.LoginFinYearEndingDate.Date)
            //                {
            //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDetailInformation, i, pconst_grdAccountDetailInformation_EffectiveFrom, true);
            //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
            //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                }
            //            }
            //            else if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDetailInformation_EffectiveFrom.Remove(pconst_grdAccountDetailInformation_EffectiveFrom.IndexOf("#"))]) != Convert.ToDateTime(Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDetailInformation_EffectiveFrom_Old]) ? objLogin_Information.NullDate : Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDetailInformation_EffectiveFrom_Old]))
            //            {
            //                if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDetailInformation_EffectiveFrom.Remove(pconst_grdAccountDetailInformation_EffectiveFrom.IndexOf("#"))]) < BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).Date)
            //                {
            //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDetailInformation, i, pconst_grdAccountDetailInformation_EffectiveFrom, true);
            //                    ajxmngr.Alert((Session["Autoposting_Account_Rule_Defination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
            //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                }
            //                if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDetailInformation_EffectiveFrom.Remove(pconst_grdAccountDetailInformation_EffectiveFrom.IndexOf("#"))]) <= objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDetailInformation_EffectiveFrom.Remove(pconst_grdAccountDetailInformation_EffectiveFrom.IndexOf("#"))]) > objLogin_Information.LoginFinYearEndingDate.Date)
            //                {
            //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDetailInformation, i, pconst_grdAccountDetailInformation_EffectiveFrom, true);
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

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }        

        protected void optOption_CheckedChanged(object sender, EventArgs e)
        {
            OptionChanged();
        }

        protected void OptionChanged()
        {
            if (optControlaccounttype.Checked == true)
            {
                cmbControlaccounttype.Enabled = true;
                cmbAutopostingaccounttype.Enabled = false;
                cmbAutopostingaccounttype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                rqfvControlaccounttype.Enabled = true;
                rqfvAutopostingaccounttype.Enabled = false;
                lblControlaccounttype.Font.Bold = true;
                lblAutopostingaccounttype.Font.Bold = false;
                Set_Grid_Value_From_DataSet(true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbControlaccounttype);
            }
            else if (optAutopostingaccounttype.Checked == true)
            {
                cmbControlaccounttype.Enabled = false;
                cmbAutopostingaccounttype.Enabled = true;
                cmbControlaccounttype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                rqfvControlaccounttype.Enabled = false;
                rqfvAutopostingaccounttype.Enabled = true;
                lblControlaccounttype.Font.Bold = false;
                lblAutopostingaccounttype.Font.Bold = true;
                Set_Grid_Value_From_DataSet(true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAutopostingaccounttype);
            }
        }

        protected void grdAccountDetailInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdAccountDetailInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAccountDetailInformation, (Session["Autoposting_Account_Rule_Defination"] as DataSet).Tables[pconstDataSet_Table_Acc_MPostingAccountRuleDefinationl], pconst_grdAccountDetailInformation_Edit, pconst_grdAccountDetailInformation_Delete, i);

                    //for (int j = 0; j < (grdAccountDetailInformation.Items[i][grdAccountDetailInformation.Columns[pconst_grdAccountDetailInformation_ColIndex_EffectiveFrom].UniqueName].Controls.Count); j++)
                    //{
                    //    if ((grdAccountDetailInformation.Items[i][grdAccountDetailInformation.Columns[pconst_grdAccountDetailInformation_ColIndex_EffectiveFrom].UniqueName].Controls[j] is TextBox))
                    //    {
                    //        if ((grdAccountDetailInformation.Items[i][grdAccountDetailInformation.Columns[pconst_grdAccountDetailInformation_ColIndex_EffectiveFrom].UniqueName].Controls[j] as TextBox).Text != "")
                    //        {
                    //            (grdAccountDetailInformation.Items[i][grdAccountDetailInformation.Columns[pconst_grdAccountDetailInformation_ColIndex_EffectiveFrom].UniqueName].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdAccountDetailInformation.Items[i][grdAccountDetailInformation.Columns[pconst_grdAccountDetailInformation_ColIndex_EffectiveFrom].UniqueName].Controls[j] as TextBox).Text)).ToShortDateString());
                    //        }
                    //    }

                    //}
                    //for (int j = 0; j < (grdAccountDetailInformation.Items[i][grdAccountDetailInformation.Columns[pconst_grdAccountDetailInformation_ColIndex_EffectiveTo].UniqueName].Controls.Count); j++)
                    //{
                    //    if ((grdAccountDetailInformation.Items[i][grdAccountDetailInformation.Columns[pconst_grdAccountDetailInformation_ColIndex_EffectiveTo].UniqueName].Controls[j] is TextBox))
                    //    {
                    //        if ((grdAccountDetailInformation.Items[i][grdAccountDetailInformation.Columns[pconst_grdAccountDetailInformation_ColIndex_EffectiveTo].UniqueName].Controls[j] as TextBox).Text != "")
                    //        {
                    //            (grdAccountDetailInformation.Items[i][grdAccountDetailInformation.Columns[pconst_grdAccountDetailInformation_ColIndex_EffectiveTo].UniqueName].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdAccountDetailInformation.Items[i][grdAccountDetailInformation.Columns[pconst_grdAccountDetailInformation_ColIndex_EffectiveTo].UniqueName].Controls[j] as TextBox).Text)).ToShortDateString());
                    //        }
                    //    }

                    //}
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, null, grdAccountDetailInformation, pconst_grdAccountDetailInformation_CreationDate, pconst_grdAccountDetailInformation_ModifyDate);
        }

        protected void grdAccountDetailInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAccountDetailInformation.DataSource = (DataSet)Session["Autoposting_Account_Rule_Defination"];
            }
        }

        protected void grdAccountDetailInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdAccountDetailInformation_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtAccountCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdAccountDetailInformation.Columns[pconst_grdAccountDetailInformation_ColIndex_GeneralLedgerAccount].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.Two, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDetailInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDetailInformation.ID);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    Session["grdAccountDetailInformation_Row"] = e;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDetailInformation_ChartOfAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDetailInformation_ChartOfAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtChartOfAccountCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDetailInformation_ChartOfAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDetailInformation_ChartOfAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDetailInformation.ID);
                }
                else
                {
                    Session["grdAccountDetailInformation_Row"] = e;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDetailInformation_ChartOfAccount].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDetailInformation_ChartOfAccount].Controls[0] as TextBox).TextChanged += new EventHandler(txtChartOfAccountCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDetailInformation_ChartOfAccount].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDetailInformation_ChartOfAccount.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDetailInformation.ID);
                }
            }            
        }

        protected void txtChartOfAccountCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDetailInformation_ChartOfAccountCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.ToString(), false, false, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdAccountDetailInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAccountDetailInformation_ChartOfAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAccountDetailInformation_ChartOfAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            
            hdfSearchComponent.Value = "";
            
            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdAccountDetailInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));

                (varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDetailInformation_ChartOfAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDetailInformation_ChartOfAccount].Controls[0] as TextBox));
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
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountDetailInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtChartOfAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_ChartOfAccountCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtChartOfAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_ChartOfAccount].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountDetailInformation_Row"];
                    if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdAccountDetailInformation_GeneralLedgerAccountCode.ToString()))
                    {
                        txtAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void txtAccountCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            int varChartOfAccountID = Convert.ToInt32((varGridEditableItem[pconst_grdAccountDetailInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdAccountDetailInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text);


            DataRow My_DataRow;
            //DataSet My_DataSet = new DataSet();

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow);
            //(varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            //(varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            //(varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (varChartOfAccountID != 0)
            {
                //DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text, objLogin_Information.NullDate, varChartOfAccountID, Convert.ToByte(cmbControlaccounttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbControlaccounttype.SelectedValue), Convert.ToByte(cmbAutopostingaccounttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAutopostingaccounttype.SelectedValue), 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.None);

                (varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                hdfSearchComponent.Value = "";

                ViewState["SearchComponentButtonClicked"] = false;

                if (((varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "")
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Eight, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate, objLogin_Information.LoginCompanyChartOfAccountID, Convert.ToByte(cmbControlaccounttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbControlaccounttype.SelectedValue), Convert.ToByte(cmbAutopostingaccounttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAutopostingaccounttype.SelectedValue), 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                    (varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                    (varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                    (varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                    (varGridEditableItem[pconst_grdAccountDetailInformation_AccountGroupID].Controls[0] as RadNumericTextBox).Text = My_DataRow["AccountGroupID"].ToString();
                    (varGridEditableItem[pconst_grdAccountDetailInformation_AccountGroupCode].Controls[0] as TextBox).Text = My_DataRow["AccountGroupCode"].ToString();
                    (varGridEditableItem[pconst_grdAccountDetailInformation_AccountGroup].Controls[0] as TextBox).Text = My_DataRow["AccountGroup"].ToString();
                }
                else
                {
                    (varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdAccountDetailInformation_AccountGroupID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdAccountDetailInformation_AccountGroupCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdAccountDetailInformation_AccountGroup].Controls[0] as TextBox).Text = "";
                }
                ViewState["SearchComponentButtonClicked"] = false;

                if (((varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDetailInformation_CurrencyID].Controls[0] as RadComboBox));
                    BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdAccountDetailInformation, (varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text);

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }


                if ((varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDetailInformation_CurrencyID].Controls[0] as RadComboBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
            }
            else
            {
                ajxmngr.Alert((Session["Autoposting_Account_Rule_Defination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDetailInformation_ChartOfAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDetailInformation_ChartOfAccount].Controls[0] as TextBox));
                }
            }
        }

        protected void grdAccountDetailInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAccountDetailInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAccountDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                //multilanguage
                GridEditableItem item = (GridEditableItem)e.Item;
                ((e.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountDetailInformation_AccountGroupCode].Controls[0] as TextBox).ReadOnly = true;
                grdAccountDetailInformation.Columns[pconst_grdAccountDetailInformation_ColIndex_GeneralLedgerAccount].HeaderStyle.Font.Italic = true;


                //(item[pconst_grdAccountDetailInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdAccountDetailInformation_ModifyDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdAccountDetailInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdAccountDetailInformation_ModifyDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, (e.Item as GridEditableItem), grdAccountDetailInformation, pconst_grdAccountDetailInformation_CreationDate, pconst_grdAccountDetailInformation_ModifyDate);


                if (objLogin_Information.MultiLanguageSupported == false)
                {
                    ((e.Item as GridEditableItem)[pconst_grdAccountDetailInformation_AccountGroup].Controls[0] as TextBox).ReadOnly = true;                    
                }

                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdAccountDetailInformation, pconst_grdAccountDetailInformation_EffectiveFrom, pconst_grdAccountDetailInformation_EffectiveFrom_TextBoxID, pconst_grdAccountDetailInformation_EffectiveFrom_CalendarID);
                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdAccountDetailInformation, pconst_grdAccountDetailInformation_EffectiveTo, pconst_grdAccountDetailInformation_EffectiveTo_TextBoxID, pconst_grdAccountDetailInformation_EffectiveTo_CalendarID);

                if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAccountDetailInformation_ChartOfAccountCode].Controls[0] as TextBox), (item[pconst_grdAccountDetailInformation_EffectiveTo].FindControl("txtEffectiveTo") as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAccountDetailInformation_ChartOfAccount].Controls[0] as TextBox), (item[pconst_grdAccountDetailInformation_EffectiveTo].FindControl("txtEffectiveTo") as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountDetailInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAccountDetailInformation_ChartOfAccount].Controls[0] as TextBox), (item[pconst_grdAccountDetailInformation_EffectiveTo].Controls[0] as RadDatePicker));
                }
                if (((e.Item as GridEditableItem)[pconst_grdAccountDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == "" ||
                    ((e.Item as GridEditableItem)[pconst_grdAccountDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ((e.Item as GridEditableItem)[pconst_grdAccountDetailInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                }

                if (((e.Item as GridEditableItem)[pconst_grdAccountDetailInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text == "" ||
                    ((e.Item as GridEditableItem)[pconst_grdAccountDetailInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType )
                {
                    ((e.Item as GridEditableItem)[pconst_grdAccountDetailInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginCompanyChartOfAccountID.ToString();
                    ((e.Item as GridEditableItem)[pconst_grdAccountDetailInformation_ChartOfAccountCode].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyChartOfAccountCode.ToString();
                    ((e.Item as GridEditableItem)[pconst_grdAccountDetailInformation_ChartOfAccount].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyChartOfAccount.ToString();
                }

            }
            if (e.Item is GridCommandItem)
            {
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    hdfFixedColumnText1.Value = pconst_grdAccountDetailInformation_ChartOfAccountCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //}
                //else
                //{
                //    hdfFixedColumnText1.Value = pconst_grdAccountDetailInformation_ChartOfAccount + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //}

                hdfFixedColumnText1.Value = pconst_grdAccountDetailInformation_GeneralLedgerAccountCode + "," + pconst_grdAccountDetailInformation_GeneralLedgerAccount+ "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["Autoposting_Account_Rule_Defination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            }
        }

        protected void grdAccountDetailInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            //ViewState["pconst_grdAccountDetailInformation_DetailSerialNo"] = grdAccountDetailInformation.Items[e.Item.ItemIndex][pconst_grdAccountDetailInformation_SerialNo].Text;

            if (
                   (e.CommandName == RadGrid.PerformInsertCommandName)
                   || (e.CommandName == RadGrid.UpdateCommandName)
                   || (e.CommandName == RadGrid.DeleteCommandName)
                  )
            {
                Update_Single_Row_In_Dataset(e);
                //ViewState["Enable_Edit_Delete_Column"] = true;
                ViewState["Set_Edit_Delete_Column_Scheduling"] = true;
                ViewState["Set_Edit_Delete_Column_CostCenter"] = true;
                ViewState["Set_Edit_Delete_Column_GroupTCD"] = true;
                
                if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Enable_Edit_Delete_Column"] = false;
                }
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["Autoposting_Account_Rule_Defination"] = null;
                Session["Autoposting_Account_Rule_Defination"] = (Session["Autoposting_Account_Rule_Defination_Original"] as DataSet).Copy();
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
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["Autoposting_Account_Rule_Defination"];
                
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdAccountDetailInformation.EditItems.Count != 0) || (grdAccountDetailInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
            if ((e.CommandName == RadGrid.CancelCommandName) || (e.CommandName == RadGrid.InitInsertCommandName))
            {
                ViewState["pconst_grdAccountDetailInformation_DetailSerialNo"] = 0;
            }
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == "RowClick"))
            {
                ViewState["Enable_Edit_Delete_Column"] = true;
                ViewState["Set_Edit_Delete_Column_Scheduling"] = true;
                ViewState["Set_Edit_Delete_Column_CostCenter"] = true;
                ViewState["Set_Edit_Delete_Column_GroupTCD"] = true;
            }
        }        
       
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdAccountDetailInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountDetailInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAccountDetailInformation_GeneralLedgerAccountCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    if ((((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "")
                                                    {
                                                        DataRow My_DataRow;
                                                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Eight, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDetailInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text.ToString(), objLogin_Information.NullDate, objLogin_Information.LoginCompanyChartOfAccountID, Convert.ToByte(cmbControlaccounttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbControlaccounttype.SelectedValue), Convert.ToByte(cmbAutopostingaccounttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAutopostingaccounttype.SelectedValue), 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Eight);
                                                        ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                                                        ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                                                        ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                                                        ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_AccountGroupID].Controls[0] as RadNumericTextBox).Text = My_DataRow["AccountGroupID"].ToString();
                                                        ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_AccountGroupCode].Controls[0] as TextBox).Text = My_DataRow["AccountGroupCode"].ToString();
                                                        ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_AccountGroup].Controls[0] as TextBox).Text = My_DataRow["AccountGroup"].ToString();
                                                    }
                                                    else
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_AccountGroupID].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_AccountGroupCode].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_AccountGroup].Controls[0] as TextBox).Text = "";
                                                    }

                                                    hdfSearchComponent.Value = "";

                                                    if ((((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text) != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_CurrencyID].Controls[0] as RadComboBox));
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdAccountDetailInformation, ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                    }
                                                }
                                                Session["grdAccountDetailInformation_Row"] = null;
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                           
                                            if (varSearchComponent_Grid[2] == grdAccountDetailInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountDetailInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAccountDetailInformation_ChartOfAccountCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_ChartOfAccountCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_ChartOfAccount].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    Session["grdAccountDetailInformation_Row"] = null;
                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));

                                                        ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
                                                    }
                                                    else
                                                    {                                                        
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_ChartOfAccountCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDetailInformation_ChartOfAccount].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdAccountDetailInformation_Row"] = null;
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

        protected void cmbControlaccounttype_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbControlaccounttype.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                SearchResult = objWS_Account.FI_Acc_MPostingAccountDefination_Search_Detail_Information(0, Convert.ToByte(cmbControlaccounttype.SelectedValue == "" ? "" : cmbControlaccounttype.SelectedValue), Convert.ToByte(cmbAutopostingaccounttype.SelectedValue == "" ? "" : cmbAutopostingaccounttype.SelectedValue), out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);
                Session["Autoposting_Account_Rule_Defination"] = SQL_MyDataSet_Detail_Information;
                Session["Autoposting_Account_Rule_Defination_DataAdapter"] = SQL_MyDataAdapter;
                Session["Autoposting_Account_Rule_Defination_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Grid_Value_From_DataSet(false);
                    ViewState["ScreenInEditMode"] = true;
                    Set_Operation_Button();
                    Set_Navigate_Button();
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                }
                else
                {
                    Set_Grid_Value_From_DataSet(true);
                    ViewState["ScreenInEditMode"] = false;
                    Set_Operation_Button();
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbControlaccounttype);
            }
        }

        protected void cmbAutopostingaccounttype_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAutopostingaccounttype.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                SearchResult = objWS_Account.FI_Acc_MPostingAccountDefination_Search_Detail_Information(0, Convert.ToByte(cmbControlaccounttype.SelectedValue == "" ? "" : cmbControlaccounttype.SelectedValue), Convert.ToByte(cmbAutopostingaccounttype.SelectedValue == "" ? "" : cmbAutopostingaccounttype.SelectedValue), out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);
                Session["Autoposting_Account_Rule_Defination"] = SQL_MyDataSet_Detail_Information;
                Session["Autoposting_Account_Rule_Defination_DataAdapter"] = SQL_MyDataAdapter;
                Session["Autoposting_Account_Rule_Defination_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Grid_Value_From_DataSet(false);
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ScreenInEditMode"] = true;
                    Set_Navigate_Button();
                    Set_Operation_Button();
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                }
                else
                {
                    Set_Grid_Value_From_DataSet(true);
                    ViewState["ScreenInEditMode"] = false;
                    Set_Operation_Button();
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAutopostingaccounttype);
            }
        }

        protected void dsCurrency_Init(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency);
            }
            catch
            {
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

                try
                {
                    Sql_MyDataSet = (DataSet)Session["Autoposting_Account_Rule_Defination"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_Acc_MPostingAccountRuleDefinationl].Rows.Count;

                    //$$$ If delete from dataset is successful
                    //if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.FI_Acc_MPostingAccountDefination_Save(Convert.ToByte(cmbControlaccounttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbControlaccounttype.SelectedValue), Convert.ToByte(cmbAutopostingaccounttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAutopostingaccounttype.SelectedValue), true, Session["Autoposting_Account_Rule_Defination"] as DataSet);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Set_Grid_Value_From_DataSet(false);
                            Session["Autoposting_Account_Rule_Defination"] = Sql_MyDataSet;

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
                                Set_Operation_Button();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbControlaccounttype);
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
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    Sql_MyDataSet.RejectChanges();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_Account = null;
                    Sql_MyDataSet = null;

                }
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
