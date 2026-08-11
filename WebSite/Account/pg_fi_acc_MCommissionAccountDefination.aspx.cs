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
using MetaCube;
using System.Collections;
using AjaxControlToolkit;

namespace DentaSoft.Account
{
    public partial class pg_fi_acc_MCommissionAccountDefination : System.Web.UI.Page
    {
        //*** Replace FI_ACC_MCommissionAccountDefination With the your table name
        //*** Replace WS_Account With Your Module Name 
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_FI_ACC_MCommissionAccountDefination = 0;
        const byte pconstDataSet_Table_FI_Acc_MCommissionAccountDefinationdetail = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;

        //int pvarDataSet_RowCounter;

        const string pconst_grdCommissionAccountDefination_Edit = "Edit";
        const string pconst_grdCommissionAccountDefination_Delete = "Delete";
        const string pconst_grdCommissionAccountDefination_CommissionAccountDefinationID = "CommissionAccountDefinationID";
        const string pconst_grdCommissionAccountDefination_ParentCommissionGroupID = "ParentCommissionGroupID";
        const string pconst_grdCommissionAccountDefination_CommissionGroupCode = "CommissionGroupCode";
        const string pconst_grdCommissionAccountDefination_CommissionGroup = "CommissionGroup";
        const string pconst_grdCommissionAccountDefination_AccountDefinationUsageTypeID = "AccountDefinationUsageTypeID#";
        const string pconst_grdCommissionAccountDefination_AccountDefinationUsageType = "AccountDefinationUsageType";
        const string pconst_grdCommissionAccountDefination_ChartOfAccountID = "ChartOfAccountID#";
        const string pconst_grdCommissionAccountDefination_ChartOfAccountCode = "ChartOfAccountCode@";
        const string pconst_grdCommissionAccountDefination_CreditDebitID = "CreditDebitID#";
        const string pconst_grdCommissionAccountDefination_CreditDebit = "CreditDebit";
        const string pconst_grdCommissionAccountDefination_ChartOfAccount = "ChartOfAccount$";
        const string pconst_grdCommissionAccountDefination_CurrencyID = "CurrencyID#";
        const string pconst_grdCommissionAccountDefination_Currency = "Currency";
        const string pconst_grdCommissionAccountDefination_GeneralLedgerAccountID = "GeneralLedgerAccountID#";
        const string pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdCommissionAccountDefination_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdCommissionAccountDefination_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdCommissionAccountDefination_EffectiveFrom_Old = "EffectiveFrom_Old";
        const string pconst_grdCommissionAccountDefination_EffectiveTo = "EffectiveTo";
        const string pconst_grdCommissionAccountDefination_Createdby = "Createdby";
        const string pconst_grdCommissionAccountDefination_CreationDate = "CreationDate";
        const string pconst_grdCommissionAccountDefination_ModifyBy = "ModifyBy";
        const string pconst_grdCommissionAccountDefination_ModificationDate = "ModificationDate";

        const string pconst_grdCommissionAccountDefination_EffectiveFrom_TextBoxID = "txtEffectiveFrom";
        const string pconst_grdCommissionAccountDefination_EffectiveFrom_CalendarID = "calEffectiveFrom";

        const string pconst_grdCommissionAccountDefination_EffectiveTo_TextBoxID = "txtEffectiveTo";
        const string pconst_grdCommissionAccountDefination_EffectiveTo_CalendarID = "calEffectiveTo";

        const int pconst_grdCommissionAccountDefination_ColIndex_Edit = 0;
        const int pconst_grdCommissionAccountDefination_ColIndex_Delete = 1;
        const int pconst_grdCommissionAccountDefination_ColIndex_CommissionAccountDefinationID = 2;
        const int pconst_grdCommissionAccountDefination_ColIndex_ParentCommissionGroupID = 3;
        const int pconst_grdCommissionAccountDefination_ColIndex_CommissionGroupCode = 4;
        const int pconst_grdCommissionAccountDefination_ColIndex_CommissionGroup = 5;
        const int pconst_grdCommissionAccountDefination_ColIndex_AccountDefinationUsageTypeID = 6;
        const int pconst_grdCommissionAccountDefination_ColIndex_AccountDefinationUsageType = 7;
        const int pconst_grdCommissionAccountDefination_ColIndex_ChartOfAccountID = 8;
        const int pconst_grdCommissionAccountDefination_ColIndex_ChartOfAccountCode = 9;
        const int pconst_grdCommissionAccountDefination_ColIndex_ChartOfAccount = 10;
        const int pconst_grdCommissionAccountDefination_ColIndex_CreditDebitID = 11;
        const int pconst_grdCommissionAccountDefination_ColIndex_CreditDebit = 12;
        const int pconst_grdCommissionAccountDefination_ColIndex_GeneralLedgerAccountID = 13;
        const int pconst_grdCommissionAccountDefination_ColIndex_GeneralLedgerAccountCode = 14;
        const int pconst_grdCommissionAccountDefination_ColIndex_GeneralLedgerAccount = 15;
        const int pconst_grdCommissionAccountDefination_ColIndex_CurrencyID = 16;
        const int pconst_grdCommissionAccountDefination_ColIndex_Currency = 17;
        const int pconst_grdCommissionAccountDefination_ColIndex_EffectiveFrom = 18;
        const int pconst_grdCommissionAccountDefination_ColIndex_EffectiveTo = 19;
        const int pconst_grdCommissionAccountDefination_ColIndex_Createdby = 20;
        const int pconst_grdCommissionAccountDefination_ColIndex_CreationDate = 21;
        const int pconst_grdCommissionAccountDefination_ColIndex_ModifyBy = 22;
        const int pconst_grdCommissionAccountDefination_ColIndex_ModificationDate = 23;

        #endregion

        # region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["FI_ACC_MCommissionAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //  rqfvDescription.ErrorMessage = (Session["FI_ACC_MCommissionAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_ACC_MCommissionAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_ACC_MCommissionAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion
        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
        }
        #endregion

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination) + ",'" + ViewState["CommissionAccountDefinationID"].ToString() + "',0,0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination) + ",'" + ViewState["CommissionAccountDefinationID"].ToString() + "',0,0,true,0)", true);
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varParentCommissionGroupID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromClearScreen == true)
                {
                    (Session["FI_ACC_MCommissionAccountDefination_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_Acc_MCommissionAccountDefinationdetail].Rows.Clear();
                    Session["FI_ACC_MCommissionAccountDefination_Detail_Original"] = (Session["FI_ACC_MCommissionAccountDefination_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_ACC_MCommissionAccountDefination_Search_Detail_Information(0, Convert.ToInt32(hdfParentCommissionGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCommissionGroupID.Value));

                    Session["FI_ACC_MCommissionAccountDefination_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_ACC_MCommissionAccountDefination_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Set_Grid_Value_From_DataSet_FirstTime()
        {
            DataSet SQL_My_DataSet;
            try
            {
                SQL_My_DataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCommissionAccountDefination);
                Session["FI_ACC_MCommissionAccountDefination_Detail"] = SQL_My_DataSet;
                grdCommissionAccountDefination.DataSource = (DataSet)Session["FI_ACC_MCommissionAccountDefination_Detail"];
                grdCommissionAccountDefination.DataBind();
            }
            catch 
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_My_DataSet = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #region Set_Grid_Value_From_DataSet
        //Grid New Code

        private void Set_Grid_Value_From_DataSet(int varParentCommissionGroupIDID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varParentCommissionGroupIDID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdCommissionAccountDefination.DataSource = (DataSet)Session["FI_ACC_MCommissionAccountDefination_Detail"];
                    grdCommissionAccountDefination.VirtualItemCount = (Session["FI_ACC_MCommissionAccountDefination_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_Acc_MCommissionAccountDefinationdetail].Rows.Count;

                    grdCommissionAccountDefination.CurrentPageIndex = 0;
                    grdCommissionAccountDefination.DataBind();


                    if (((DataSet)Session["FI_ACC_MCommissionAccountDefination_Detail"] != null) && ((Session["FI_ACC_MCommissionAccountDefination_Detail"] as DataSet).Tables[0].Rows.Count != 0) && (((DataSet)Session["FI_ACC_MCommissionAccountDefination_Detail"]).IsInitialized != false))
                    {
                        ViewState["ScreenInEditMode"] = true;
                        Set_Operation_Button();
                    }
                    else
                    {
                        ViewState["ScreenInEditMode"] = false;
                        Set_Operation_Button();
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());

            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {

            try
            {
                //*** Screen wise changes
                hdfParentCommissionGroupID.Value = "";
                txtCode.Text = "";
                txtDescription.Text = "";

                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";


                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination)] = null;



                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["FI_ACC_MCommissionAccountDefination_DataAdapter"] = null;
                Session["FI_ACC_MCommissionAccountDefination_DataSet"] = null;


                //Grid New Code
                ViewState["CommissionAccountDefinationID"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;
                hdfSearchComponent.Value = "";
                BL_Common.Grid_Common_Function.Clear_Grid(grdCommissionAccountDefination);
                Set_Grid_Value_From_DataSet((int)ViewState["CommissionAccountDefinationID"], true);
                //Grid New Code

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {

            }
        }

        #endregion

        protected void dsCreditDebit_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCreditDebit, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_creditdebit);
        }

        protected void dsCurrency_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency);
        }

        protected void dsUsageType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsUsageType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_FI_accountdefinationusagetype, (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination, objLogin_Information.LoginLanguageID, true);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                //objWS_Account = new MetaCube.WebRef_Admin.WS_Account();
                objWS_Account = new WS_DentaSoft.WS_Account();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent

                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_ACC_MCommissionAccountDefination_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination, hlnkHelp);

                    {
                        //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmCommissionAccountDefination);
                    }

                    Set_Validator_Error_Message();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    //Grid New Code
                    ViewState["CommissionAccountDefinationID"] = 0;
                    hdfParentCommissionGroupID.Value = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Grid_Value_From_DataSet_FirstTime();

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCommissionAccountDefination, null);

                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Set_Operation_Button();

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);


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
                    objLogin_Information = null;
                }
            }
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdCommissionAccountDefination, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_ACC_MCommissionAccountDefination_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_Acc_MCommissionAccountDefinationdetail], pconst_grdCommissionAccountDefination_ChartOfAccountCode, pconst_grdCommissionAccountDefination_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCommissionAccountDefination);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Date_Information_With_Repeated_Column(Session, ajxmngr, grdCommissionAccountDefination, (Session["FI_ACC_MCommissionAccountDefination_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_Acc_MCommissionAccountDefinationdetail], pconst_grdCommissionAccountDefination_ColIndex_EffectiveFrom, grdCommissionAccountDefination.Columns[pconst_grdCommissionAccountDefination_ColIndex_EffectiveFrom].UniqueName, pconst_grdCommissionAccountDefination_ColIndex_EffectiveTo, grdCommissionAccountDefination.Columns[pconst_grdCommissionAccountDefination_ColIndex_EffectiveTo].UniqueName, pconst_grdCommissionAccountDefination_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCommissionAccountDefination_ColIndex_AccountDefinationUsageTypeID, pconst_grdCommissionAccountDefination_ColIndex_ChartOfAccountID, pconst_grdCommissionAccountDefination_ColIndex_CreditDebitID, pconst_grdCommissionAccountDefination_ColIndex_CurrencyID) == false)
                {
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCommissionAccountDefination);
                    BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdCommissionAccountDefination, 0, pconst_grdCommissionAccountDefination_EffectiveFrom, "txtEffectiveFrom", true);
                    ViewState["Set_Edit_Delete_Column"] = true;
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //try
                //{
                //    DataSet Sql_MyDataSet = (Session["FI_ACC_MCommissionAccountDefination_Detail"] as DataSet);
                //    for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                //    {
                //        if (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdCommissionAccountDefination_Delete]) == false)
                //        {
                //            if ((bool)ViewState["ScreenInEditMode"] == false)
                //            {
                //                if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdCommissionAccountDefination_EffectiveFrom.Remove(pconst_grdCommissionAccountDefination_EffectiveFrom.IndexOf("#"))]) < BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).Date)
                //                {
                //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdCommissionAccountDefination, i, pconst_grdCommissionAccountDefination_EffectiveFrom, true);
                //                    ajxmngr.Alert((Session["FI_ACC_MCommissionAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //                if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdCommissionAccountDefination_EffectiveFrom.Remove(pconst_grdCommissionAccountDefination_EffectiveFrom.IndexOf("#"))]) <= objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdCommissionAccountDefination_EffectiveFrom.Remove(pconst_grdCommissionAccountDefination_EffectiveFrom.IndexOf("#"))]) > objLogin_Information.LoginFinYearEndingDate.Date)
                //                {
                //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdCommissionAccountDefination, i, pconst_grdCommissionAccountDefination_EffectiveFrom, true);
                //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //            }
                //            else if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdCommissionAccountDefination_EffectiveFrom.Remove(pconst_grdCommissionAccountDefination_EffectiveFrom.IndexOf("#"))]) != Convert.ToDateTime(Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdCommissionAccountDefination_EffectiveFrom_Old]) ? objLogin_Information.NullDate : Sql_MyDataSet.Tables[0].Rows[i][pconst_grdCommissionAccountDefination_EffectiveFrom_Old]))
                //            {
                //                if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdCommissionAccountDefination_EffectiveFrom.Remove(pconst_grdCommissionAccountDefination_EffectiveFrom.IndexOf("#"))]) < BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).Date)
                //                {
                //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdCommissionAccountDefination, i, pconst_grdCommissionAccountDefination_EffectiveFrom, true);
                //                    ajxmngr.Alert((Session["FI_ACC_MCommissionAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //                if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdCommissionAccountDefination_EffectiveFrom.Remove(pconst_grdCommissionAccountDefination_EffectiveFrom.IndexOf("#"))]) <= objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdCommissionAccountDefination_EffectiveFrom.Remove(pconst_grdCommissionAccountDefination_EffectiveFrom.IndexOf("#"))]) > objLogin_Information.LoginFinYearEndingDate.Date)
                //                {
                //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdCommissionAccountDefination, i, pconst_grdCommissionAccountDefination_EffectiveFrom, true);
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion



        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                //objWS_Account = new MetaCube.WebRef_Admin.WS_Account();
                objWS_Account = new WS_DentaSoft.WS_Account();


                //string varCommissionAccountDefinationIDCode;
                int varError_Number = 0;

                try
                {


                    //*** Screen wise changes for parameters
                    varError_Number = objWS_Account.FI_ACC_MCommissionAccountDefination_Save_Detail_Information(
                        Convert.ToInt32(hdfParentCommissionGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCommissionGroupID.Value),
                        Session["FI_ACC_MCommissionAccountDefination_Detail"] as DataSet);

                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {

                        Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfParentCommissionGroupID.Value), false);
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
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        }
                    }

                }

                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_Account = null;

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
                //objWS_Account = new MetaCube.WebRef_Admin.WS_Account();
                objWS_Account = new WS_DentaSoft.WS_Account();

                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                try
                {
                    Sql_MyDataSet = (DataSet)Session["FI_ACC_MCommissionAccountDefination_Detail"];


                    varError_Number = objWS_Account.FI_ACC_MCommissionAccountDefination_Delete(Convert.ToInt32(hdfParentCommissionGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCommissionGroupID.Value), (DataSet)Session["FI_ACC_MCommissionAccountDefination_Detail"]);

                    //$$$ If delete from database is successful
                    if (varError_Number == 0)
                    {
                        //$$$ If only one record was present and that was deleted suceessfully.

                        Clear_Page_Control();
                        Set_Operation_Button();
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
                catch (Exception ex)
                {
                    
                    
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                   // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_Account = null;
                    Sql_MyDataSet = null;

                }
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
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
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtChartOfAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_ChartOfAccountCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtChartOfAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_ChartOfAccount].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];

                    txtGeneralLedgerAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox), e);

                }

            }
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
                    Sql_MyDataSet = (DataSet)Session["FI_ACC_MCommissionAccountDefination_Detail"];

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_FI_ACC_MCommissionAccountDefination].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfParentCommissionGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCommissionGroupID.Value), false);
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
            //$$$ If Screen in insert mode
            else
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
        }


        protected void grdCommissionAccountDefination_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdCommissionAccountDefination.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCommissionAccountDefination, (Session["FI_ACC_MCommissionAccountDefination_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_Acc_MCommissionAccountDefinationdetail], pconst_grdCommissionAccountDefination_Edit, pconst_grdCommissionAccountDefination_Delete, i);

                    //for (int j = 0; j < (grdCommissionAccountDefination.Items[i][grdCommissionAccountDefination.Columns[pconst_grdCommissionAccountDefination_ColIndex_EffectiveFrom].UniqueName].Controls.Count); j++)
                    //{
                    //    if ((grdCommissionAccountDefination.Items[i][grdCommissionAccountDefination.Columns[pconst_grdCommissionAccountDefination_ColIndex_EffectiveFrom].UniqueName].Controls[j] is TextBox))
                    //    {
                    //        if ((grdCommissionAccountDefination.Items[i][grdCommissionAccountDefination.Columns[pconst_grdCommissionAccountDefination_ColIndex_EffectiveFrom].UniqueName].Controls[j] as TextBox).Text != "")
                    //        {
                    //            (grdCommissionAccountDefination.Items[i][grdCommissionAccountDefination.Columns[pconst_grdCommissionAccountDefination_ColIndex_EffectiveFrom].UniqueName].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdCommissionAccountDefination.Items[i][grdCommissionAccountDefination.Columns[pconst_grdCommissionAccountDefination_ColIndex_EffectiveFrom].UniqueName].Controls[j] as TextBox).Text)).ToShortDateString());
                    //        }
                    //    }

                    //}
                    //for (int j = 0; j < (grdCommissionAccountDefination.Items[i][grdCommissionAccountDefination.Columns[pconst_grdCommissionAccountDefination_ColIndex_EffectiveTo].UniqueName].Controls.Count); j++)
                    //{
                    //    if ((grdCommissionAccountDefination.Items[i][grdCommissionAccountDefination.Columns[pconst_grdCommissionAccountDefination_ColIndex_EffectiveTo].UniqueName].Controls[j] is TextBox))
                    //    {
                    //        if ((grdCommissionAccountDefination.Items[i][grdCommissionAccountDefination.Columns[pconst_grdCommissionAccountDefination_ColIndex_EffectiveTo].UniqueName].Controls[j] as TextBox).Text != "")
                    //        {
                    //            (grdCommissionAccountDefination.Items[i][grdCommissionAccountDefination.Columns[pconst_grdCommissionAccountDefination_ColIndex_EffectiveTo].UniqueName].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdCommissionAccountDefination.Items[i][grdCommissionAccountDefination.Columns[pconst_grdCommissionAccountDefination_ColIndex_EffectiveTo].UniqueName].Controls[j] as TextBox).Text)).ToShortDateString());
                    //        }
                    //    }

                    //}
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, null, grdCommissionAccountDefination, pconst_grdCommissionAccountDefination_CreationDate, pconst_grdCommissionAccountDefination_ModificationDate);
        }

        //Grid New Code
        protected void grdCommissionAccountDefination_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCommissionAccountDefination.DataSource = (DataSet)Session["FI_ACC_MCommissionAccountDefination_Detail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdCommissionAccountDefination_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCommissionAccountDefination, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCommissionAccountDefination, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdCommissionAccountDefination);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdCommissionAccountDefination_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCommissionAccountDefination_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdCommissionAccountDefination_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdCommissionAccountDefination_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdCommissionAccountDefination_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdCommissionAccountDefination_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, (e.Item as GridEditableItem), grdCommissionAccountDefination, pconst_grdCommissionAccountDefination_CreationDate, pconst_grdCommissionAccountDefination_ModificationDate);

                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdCommissionAccountDefination, pconst_grdCommissionAccountDefination_EffectiveFrom, pconst_grdCommissionAccountDefination_EffectiveFrom_TextBoxID, pconst_grdCommissionAccountDefination_EffectiveFrom_CalendarID);
                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdCommissionAccountDefination, pconst_grdCommissionAccountDefination_EffectiveTo, pconst_grdCommissionAccountDefination_EffectiveTo_TextBoxID, pconst_grdCommissionAccountDefination_EffectiveTo_CalendarID);

                if ((item[pconst_grdCommissionAccountDefination_ChartOfAccountCode].Controls[0] as TextBox).Text == "")
                {
                    (item[pconst_grdCommissionAccountDefination_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginCompanyChartOfAccountID.ToString();
                    (item[pconst_grdCommissionAccountDefination_ChartOfAccountCode].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyChartOfAccountCode.ToString();
                    (item[pconst_grdCommissionAccountDefination_ChartOfAccount].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyChartOfAccount.ToString();
                }


                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCommissionAccountDefination, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdCommissionAccountDefination_AccountDefinationUsageTypeID].Controls[0] as RadComboBox), (item[pconst_grdCommissionAccountDefination_EffectiveTo].FindControl("txtEffectiveTo") as TextBox));

            }
            //if (e.Item is GridCommandItem)
            //{
            //    hdfFixedColumnText1.Value = pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode + "," + pconst_grdCommissionAccountDefination_GeneralLedgerAccount + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //    BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["FI_ACC_MCommissionAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);

            //}
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdCommissionAccountDefination_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["AccountDefinationInformationCommon"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_ChartOfAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_ChartOfAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtChartOfAccountCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, ((e.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_ChartOfAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCommissionAccountDefination_ChartOfAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCommissionAccountDefination.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_ChartOfAccount].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_ChartOfAccount].Controls[0] as TextBox).TextChanged += new EventHandler(txtChartOfAccountCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, ((e.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_ChartOfAccount].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCommissionAccountDefination_ChartOfAccount.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCommissionAccountDefination.ID);
                }

                ((e.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralLedgerAccountCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdCommissionAccountDefination.Columns[pconst_grdCommissionAccountDefination_ColIndex_GeneralLedgerAccount].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCommissionAccountDefination.ID);

                ((e.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_CreditDebitID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_CreditDebitID].Controls[0] as RadComboBox).TextChanged += new EventHandler(cmbCreditDebit_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbAccountDefinationUsageType_SelectedIndexChanged);
           

            }
        }

        //Grid New Code
        protected void grdCommissionAccountDefination_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            hdfSearchComponent.Value = "";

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
                Session["FI_ACC_MCommissionAccountDefination_Detail"] = null;
                Session["FI_ACC_MCommissionAccountDefination_Detail"] = (Session["FI_ACC_MCommissionAccountDefination_Detail_Original"] as DataSet).Copy();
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
                    if (grdCommissionAccountDefination.EditItems.Count != 0 || (grdCommissionAccountDefination.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varRowIndex)
        {
            try
            {

                if (varColumnUniqueName == pconst_grdCommissionAccountDefination_ChartOfAccountID)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCommissionAccountDefination, varRowIndex, pconst_grdCommissionAccountDefination_ChartOfAccountCode, false);
                    ajxmngr.Alert((Session["FI_ACC_MCommissionAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                }
                if (varColumnUniqueName == pconst_grdCommissionAccountDefination_GeneralLedgerAccountID)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCommissionAccountDefination, varRowIndex, pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode, false);
                    ajxmngr.Alert((Session["FI_ACC_MCommissionAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());

                }
                if (varColumnUniqueName == pconst_grdCommissionAccountDefination_EffectiveFrom)
                {
                    //BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdCommissionAccountDefination, varRowIndex, pconst_grdCommissionAccountDefination_EffectiveFrom, false);
                    ajxmngr.Alert((Session["FI_ACC_MCommissionAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    //BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdCommissionAccountDefination, varRowIndex, pconst_grdCommissionAccountDefination_EffectiveFrom, "txtEffectiveFrom", false);
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCommissionAccountDefination, varRowIndex, pconst_grdCommissionAccountDefination_EffectiveFrom);
                }

                if (varColumnUniqueName == pconst_grdCommissionAccountDefination_CurrencyID)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCommissionAccountDefination, varRowIndex, pconst_grdCommissionAccountDefination_EffectiveFrom, false);
                    ajxmngr.Alert((Session["FI_ACC_MCommissionAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                }

                if (varColumnUniqueName == pconst_grdCommissionAccountDefination_AccountDefinationUsageTypeID)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCommissionAccountDefination, varRowIndex, pconst_grdCommissionAccountDefination_AccountDefinationUsageTypeID, false);
                    ajxmngr.Alert((Session["FI_ACC_MCommissionAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());

                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());

            }
        }

        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_MCommissionAccountDefination_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_Acc_MCommissionAccountDefinationdetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_Acc_MCommissionAccountDefinationdetail].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdCommissionAccountDefination_Delete] = false;
                                DataSet_Row[pconst_grdCommissionAccountDefination_CommissionAccountDefinationID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_Acc_MCommissionAccountDefinationdetail].Rows.Add(DataSet_Row);

                                Session["FI_ACC_MCommissionAccountDefination_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdCommissionAccountDefination.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_Acc_MCommissionAccountDefinationdetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdCommissionAccountDefination_Edit] = true;
                                Session["FI_ACC_MCommissionAccountDefination_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdCommissionAccountDefination.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_MCommissionAccountDefination_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_Acc_MCommissionAccountDefinationdetail].Rows[e.Item.ItemIndex][pconst_grdCommissionAccountDefination_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_Acc_MCommissionAccountDefinationdetail].Rows[e.Item.ItemIndex][pconst_grdCommissionAccountDefination_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_Acc_MCommissionAccountDefinationdetail].Rows[e.Item.ItemIndex][pconst_grdCommissionAccountDefination_Delete].ToString()));
                    Session["FI_ACC_MCommissionAccountDefination_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        //protected void cmbControlAccountType_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

        //    (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
        //    (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
        //    (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
        //}

        protected void cmbAccountDefinationUsageType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.MultiLanguageSupported == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCommissionAccountDefination_ChartOfAccountCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCommissionAccountDefination_ChartOfAccount].Controls[0] as TextBox));
            }
        }

        protected void txtChartOfAccountCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCommissionAccountDefination_ChartOfAccountCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.ToString(), false, false, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdCommissionAccountDefination_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdCommissionAccountDefination_ChartOfAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdCommissionAccountDefination_ChartOfAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            // hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdCommissionAccountDefination_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox));

                (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCommissionAccountDefination_ChartOfAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCommissionAccountDefination_ChartOfAccount].Controls[0] as TextBox));
                }
            }

        }

        protected void cmbCreditDebit_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox));
        }


        protected void txtGeneralLedgerAccountCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            int varChartOfAccountID = Convert.ToInt32((varGridEditableItem[pconst_grdCommissionAccountDefination_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdCommissionAccountDefination_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text);
            byte varAccountDefinitionUsageTypeID = Convert.ToByte((varGridEditableItem[pconst_grdCommissionAccountDefination_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).SelectedValue);

            DataRow My_DataRow;
            //sudhir 
            if (varChartOfAccountID != 0 && varAccountDefinitionUsageTypeID != 0)
            {
                if (varAccountDefinitionUsageTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.commission_sale))
                {
                    if ((varGridEditableItem[pconst_grdCommissionAccountDefination_CreditDebitID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Six, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text, objLogin_Information.NullDate, varChartOfAccountID, 0, 0, varAccountDefinitionUsageTypeID, BL_Common.Common.Enum_Acc_MAccountGroup.Expense, 0, 0, 0, BL_Common.Common.Enum_SituationID.Six);

                        (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                        (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                        (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                        ViewState["SearchComponentButtonClicked"] = false;
                    }
                    else
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Six, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text, objLogin_Information.NullDate, varChartOfAccountID, 0, 0, varAccountDefinitionUsageTypeID, BL_Common.Common.Enum_Acc_MAccountGroup.Liabilities, 0, 0, 0, BL_Common.Common.Enum_SituationID.Six);

                        (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                        (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                        (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                        ViewState["SearchComponentButtonClicked"] = false;
                    }
                }
                else
                {
                    // hdfSearchComponent.Value = "";
                    if ((varGridEditableItem[pconst_grdCommissionAccountDefination_CreditDebitID].Controls[0] as RadComboBox).SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit)))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Six, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text, objLogin_Information.NullDate, varChartOfAccountID, 0, 0, varAccountDefinitionUsageTypeID, BL_Common.Common.Enum_Acc_MAccountGroup.Liabilities, 0, 0, 0, BL_Common.Common.Enum_SituationID.Six);

                        (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                        (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                        (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                        ViewState["SearchComponentButtonClicked"] = false;
                    }
                    else
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Six, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text, objLogin_Information.NullDate, varChartOfAccountID, 0, 0, varAccountDefinitionUsageTypeID, BL_Common.Common.Enum_Acc_MAccountGroup.Expense, 0, 0, 0, BL_Common.Common.Enum_SituationID.Six);

                        (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                        (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                        (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                        ViewState["SearchComponentButtonClicked"] = false;
                    }
                }
                if ((varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCommissionAccountDefination_CurrencyID].Controls[0] as RadComboBox));
                    BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdCommissionAccountDefination, (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccount].Controls[0] as TextBox).Text);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox));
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
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfParentCommissionGroupID);
                                                varControlArrayList.Add(txtCode);
                                                varControlArrayList.Add(txtDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfParentCommissionGroupID.Value != "")
                                                {
                                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfParentCommissionGroupID.Value), false);
                                                    ViewState["Set_Edit_Delete_Column"] = true;
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdCommissionAccountDefination.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdCommissionAccountDefination_ChartOfAccountCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_ChartOfAccountID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_ChartOfAccountCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_ChartOfAccount].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        Session["AccountDefinationInformationCommon"] = null;
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox));

                                                            ((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                                                            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_ChartOfAccountCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_ChartOfAccount].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    Session["AccountDefinationInformationCommon"] = null;
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdCommissionAccountDefination.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_GeneralLedgerAccount].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        Session["AccountDefinationInformationCommon"] = null;
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_CurrencyID].Controls[0] as RadComboBox));
                                                            BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdCommissionAccountDefination, ((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_GeneralLedgerAccount].Controls[0] as TextBox).Text);
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCommissionAccountDefination_GeneralLedgerAccountCode].Controls[0] as TextBox));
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
                            hdfSearchComponent.Value = "";
                        }
                    }
                    break;
            }
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCommissionAccountDefination, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup, txtCode.Text.Trim(), true, true, txtCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;


            hdfParentCommissionGroupID.Value = My_DataRow["ID"].ToString();
            txtCode.Text = My_DataRow["Code"].ToString();
            txtDescription.Text = My_DataRow["Description"].ToString();
            ViewState["Search_From_TextChange"] = true;
            if (hdfParentCommissionGroupID.Value != "")
            {
                
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfParentCommissionGroupID.Value), false);
                ViewState["Set_Edit_Delete_Column"] = true;
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                //  Set_Grid_Value_From_DataSet(0, false);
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
