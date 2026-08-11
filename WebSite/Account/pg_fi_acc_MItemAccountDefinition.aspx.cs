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
    public partial class pg_fi_acc_MItemAccountDefinition : System.Web.UI.Page
    {
        //*** Replace FI_acc_MItemAccountDefination With the your table name
        //*** Replace WS_Account With Your Module Name 
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_FI_acc_MItemAccountDefination = 0;
        const byte pconstDataSet_Table_ItemAccountDefinitionDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_Admin objWS_Admin;
        int pvarDataSet_RowCounter;
        //Grid New Code
        //*** Changes required grid column uniquename constants

        const string pconst_grdAccountDefinationInformation_Edit = "Edit";
        const string pconst_grdAccountDefinationInformation_Delete = "Delete";
        const string pconst_grdAccountDefinationInformation_ItemAccountDefinationDetailID = "ItemAccountDefinationDetailID";
        const string pconst_grdAccountDefinationInformation_ItemAccountDefinationID = "ItemAccountDefinationID";
        const string pconst_grdAccountDefinationInformation_ItemAccountDefinationCode = "ItemAccountDefinationCode";
        const string pconst_grdAccountDefinationInformation_ItemAccountDefination = "ItemAccountDefination";
        const string pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID = "AccountDefinationUsageTypeID#";
        const string pconst_grdAccountDefinationInformation_AccountDefinationUsageType = "AccountDefinationUsageType";
        const string pconst_grdAccountDefinationInformation_ChartOfAccountID = "ChartofaccountID#";
        const string pconst_grdAccountDefinationInformation_ChartOfAccountCode = "ChartofaccountCode@";
        const string pconst_grdAccountDefinationInformation_ChartOfAccount = "Chartofaccount$";
        const string pconst_grdAccountDefinationInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID#";
        const string pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdAccountDefinationInformation_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdAccountDefinationInformation_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdAccountDefinationInformation_EffectiveFrom_Old = "EffectiveFrom_Old";
        const string pconst_grdAccountDefinationInformation_EffectiveTo = "EffectiveTo";
        const string pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeID = "SaleTypeUserDefineTypeID";
        const string pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeCode = "SaleTypeUserDefineTypeCode@";
        const string pconst_grdAccountDefinationInformation_SaleTypeUserDefineType = "SaleTypeUserDefineType";
        const string pconst_grdAccountDefinationInformation_CustomerGroupID = "CustomerGroupID";
        const string pconst_grdAccountDefinationInformation_CustomerGroupCode = "CustomerGroupCode@";
        const string pconst_grdAccountDefinationInformation_CustomerGroup = "CustomerGroup";
        const string pconst_grdAccountDefinationInformation_Createdby = "Createdby";
        const string pconst_grdAccountDefinationInformation_CreationDate = "CreationDate";
        const string pconst_grdAccountDefinationInformation_ModifyBy = "ModifyBy";
        const string pconst_grdAccountDefinationInformation_ModificationDate = "ModificationDate";

        const string pconst_grdAccountDefinationInformation_EffectiveFrom_TextBoxID = "txtEffectiveFrom";
        const string pconst_grdAccountDefinationInformation_EffectiveFrom_CalendarID = "calEffectiveFrom";

        const string pconst_grdAccountDefinationInformation_EffectiveTo_TextBoxID = "txtEffectiveTo";
        const string pconst_grdAccountDefinationInformation_EffectiveTo_CalendarID = "calEffectiveTo";

        const int pconst_grdAccountDefinationInformation_ColIndex_Edit = 0;
        const int pconst_grdAccountDefinationInformation_ColIndex_Delete = 1;
        const int pconst_grdAccountDefinationInformation_ColIndex_ItemAccountDefinationDetailID = 2;
        const int pconst_grdAccountDefinationInformation_ColIndex_ItemAccountDefinationID = 3;
        const int pconst_grdAccountDefinationInformation_ColIndex_ItemAccountDefinationCode = 4;
        const int pconst_grdAccountDefinationInformation_ColIndex_ItemAccountDefination = 5;
        const int pconst_grdAccountDefinationInformation_ColIndex_AccountDefinationUsageTypeID = 6;
        const int pconst_grdAccountDefinationInformation_ColIndex_AccountDefinationUsageType = 7;
        const int pconst_grdAccountDefinationInformation_ColIndex_ChartofaccountID = 8;
        const int pconst_grdAccountDefinationInformation_ColIndex_ChartofaccountCode = 9;
        const int pconst_grdAccountDefinationInformation_ColIndex_Chartofaccount = 10;
        const int pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccountID = 11;
        const int pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccountCode = 12;
        const int pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccount = 13;
        const int pconst_grdAccountDefinationInformation_ColIndex_EffectiveFrom = 14;
        const int pconst_grdAccountDefinationInformation_ColIndex_EffectiveTo = 15;
        const int pconst_grdAccountDefinationInformation_ColIndex_SaleTypeUserDefineTypeID = 16;
        const int pconst_grdAccountDefinationInformation_ColIndex_SaleTypeUserDefineTypeCode = 17;
        const int pconst_grdAccountDefinationInformation_ColIndex_SaleTypeUserDefineType = 18;
        const int pconst_grdAccountDefinationInformation_ColIndex_CustomerGroupID = 19;
        const int pconst_grdAccountDefinationInformation_ColIndex_CustomerGroupCode = 20;
        const int pconst_grdAccountDefinationInformation_ColIndex_CustomerGroup = 21;
        const int pconst_grdAccountDefinationInformation_ColIndex_Createdby = 22;
        const int pconst_grdAccountDefinationInformation_ColIndex_CreationDate = 23;
        const int pconst_grdAccountDefinationInformation_ColIndex_ModifyBy = 24;
        const int pconst_grdAccountDefinationInformation_ColIndex_ModificationDate = 25;
        //Grid New Code

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["FI_acc_MItemAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["FI_acc_MItemAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
        }
        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["FI_acc_MItemAccountDefination_DataSet"] as DataSet) == null ? null : (Session["FI_acc_MItemAccountDefination_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_acc_MItemAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_acc_MItemAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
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

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varItemAccountDefinationID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAccountDefinationInformation);
                    Session["FI_acc_mitemaccountdefination_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_acc_mitemaccountdefination_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromPageLoad == false && varItemAccountDefinationID == 0)
                {
                    (Session["FI_acc_mitemaccountdefination_Detail"] as DataSet).Tables[pconstDataSet_Table_ItemAccountDefinitionDetail].Rows.Clear();
                    Session["FI_acc_mitemaccountdefination_Detail_Original"] = (Session["FI_acc_mitemaccountdefination_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_acc_MItemAccountDefination_Search_Detail_Information(0, varItemAccountDefinationID);
                    Session["FI_acc_mitemaccountdefination_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_acc_mitemaccountdefination_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(int varItemAccountDefinationID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varItemAccountDefinationID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdAccountDefinationInformation);
                    grdAccountDefinationInformation.DataSource = (DataSet)Session["FI_acc_mitemaccountdefination_Detail"];
                    grdAccountDefinationInformation.DataBind();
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
                Sql_MyDataSet = (DataSet)Session["FI_acc_MItemAccountDefination_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                ViewState["ItemAccountDefinationID"] = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination].Rows[pvarDataSet_RowCounter]["ItemAccountDefinationID"]);
                ViewState["Set_Edit_Delete_Column"] = true;

                Set_Grid_Value_From_DataSet((int)ViewState["ItemAccountDefinationID"], false);

                txtCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination].Rows[pvarDataSet_RowCounter]["Description"].ToString();

                chkOneTimeItem.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination].Rows[pvarDataSet_RowCounter]["AdhocItem"]);

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination)] = null;
                

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination].Rows.Count.ToString());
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

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_acc_MItemAccountDefination_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["FI_acc_MItemAccountDefination_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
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
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                chkOneTimeItem.Checked = false;

                lblRecord.Text = "";
                txtRecord.Text = "";

                ViewState["ItemAccountDefinationID"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["FI_acc_MItemAccountDefination_DataAdapter"] = null;
                Session["FI_acc_MItemAccountDefination_DataSet"] = null;

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination)] = null;
                

                Set_Grid_Value_From_DataSet((int)ViewState["ItemAccountDefinationID"], false);

                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {

            }
        }

        #endregion


        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination) + ",'" + ViewState["ItemAccountDefinationID"].ToString() + "',0,0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination) + ",'" + ViewState["ItemAccountDefinationID"].ToString() + "',0,0,true,0)", true);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination,objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_acc_MItemAccountDefination_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMItemAccountDefinition);

                    Set_Validator_Error_Message();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ItemAccountDefinationID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ItemAccountDefinationID"]), true);

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAccountDefinationInformation, null);
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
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
                objWS_Account = new WS_DentaSoft.WS_Account();

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAccountDefinationInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_acc_MItemAccountDefination_Detail"] as DataSet).Tables[pconstDataSet_Table_ItemAccountDefinitionDetail], pconst_grdAccountDefinationInformation_ChartOfAccountCode, pconst_grdAccountDefinationInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountDefinationInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Date_Information_With_Repeated_Column(Session, ajxmngr, grdAccountDefinationInformation, (Session["FI_acc_MItemAccountDefination_Detail"] as DataSet).Tables[pconstDataSet_Table_ItemAccountDefinitionDetail], pconst_grdAccountDefinationInformation_ColIndex_EffectiveFrom, grdAccountDefinationInformation.Columns[pconst_grdAccountDefinationInformation_ColIndex_EffectiveFrom].UniqueName, pconst_grdAccountDefinationInformation_ColIndex_EffectiveTo, grdAccountDefinationInformation.Columns[pconst_grdAccountDefinationInformation_ColIndex_EffectiveTo].UniqueName, pconst_grdAccountDefinationInformation_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAccountDefinationInformation_ColIndex_AccountDefinationUsageTypeID, pconst_grdAccountDefinationInformation_ColIndex_ChartofaccountID) == false)
                {
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountDefinationInformation);
                    BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAccountDefinationInformation, 0, pconst_grdAccountDefinationInformation_EffectiveFrom, "txtEffectiveFrom", true);
                    ViewState["Set_Edit_Delete_Column"] = true;
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (chkOneTimeItem.Checked == true)
                {
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        int varItemAccountDefinationID = Convert.ToInt32((Session["FI_acc_MItemAccountDefination_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["ItemAccountDefinationID"]);

                        // only 1 one time supplier
                        if (objWS_Account.FI_Acc_MItemGroupAccountDefination_One_Time_Item(varItemAccountDefinationID) == true)
                        {
                            ajxmngr.Alert((Session["FI_acc_MItemAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkOneTimeItem);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    else
                    {
                        if (objWS_Account.FI_Acc_MItemGroupAccountDefination_One_Time_Item(0) == true)
                        {
                            ajxmngr.Alert((Session["FI_acc_MItemAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkOneTimeItem);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                //if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination)] as DataSet), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination), Convert.ToInt32(ViewState["ItemAccountDefinationID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{

                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}


                //try
                //{
                //    DataSet Sql_MyDataSet = (Session["FI_acc_mitemaccountdefination_Detail"] as DataSet);
                //    int varChartOfAccountID;
                //    for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                //    {
                //        if (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformation_Delete]) == false)
                //        {
                //            varChartOfAccountID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformation_ChartOfAccountID.Remove(pconst_grdAccountDefinationInformation_ChartOfAccountID.Length - 1)]);

                //            if ((bool)ViewState["ScreenInEditMode"] == false)
                //            {
                //                if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformation_EffectiveFrom.Remove(pconst_grdAccountDefinationInformation_EffectiveFrom.IndexOf("#"))]) < BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).Date)
                //                {
                //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDefinationInformation, i, pconst_grdAccountDefinationInformation_EffectiveFrom, true);
                //                    ajxmngr.Alert((Session["FI_acc_MItemAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //                if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformation_EffectiveFrom.Remove(pconst_grdAccountDefinationInformation_EffectiveFrom.IndexOf("#"))]) <= objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformation_EffectiveFrom.Remove(pconst_grdAccountDefinationInformation_EffectiveFrom.IndexOf("#"))]) > objLogin_Information.LoginFinYearEndingDate.Date)
                //                {
                //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDefinationInformation, i, pconst_grdAccountDefinationInformation_EffectiveFrom, true);
                //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //            }
                //            else if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformation_EffectiveFrom.Remove(pconst_grdAccountDefinationInformation_EffectiveFrom.IndexOf("#"))]) != Convert.ToDateTime(Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformation_EffectiveFrom_Old]) ? objLogin_Information.NullDate : Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformation_EffectiveFrom_Old]))
                //            {
                //                if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformation_EffectiveFrom.Remove(pconst_grdAccountDefinationInformation_EffectiveFrom.IndexOf("#"))]) < BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).Date)
                //                {
                //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDefinationInformation, i, pconst_grdAccountDefinationInformation_EffectiveFrom, true);
                //                    ajxmngr.Alert((Session["FI_acc_MItemAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //                if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformation_EffectiveFrom.Remove(pconst_grdAccountDefinationInformation_EffectiveFrom.IndexOf("#"))]) <= objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformation_EffectiveFrom.Remove(pconst_grdAccountDefinationInformation_EffectiveFrom.IndexOf("#"))]) > objLogin_Information.LoginFinYearEndingDate.Date)
                //                {
                //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDefinationInformation, i, pconst_grdAccountDefinationInformation_EffectiveFrom, true);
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
                objWS_Account = null;
                objWS_Admin = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Saving_Validation_For_Multilanguage

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation_For_Multilanguage()
        {
            DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination)] as DataSet);
            if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination), Convert.ToInt32(ViewState["ItemAccountDefinationID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination)] = SQL_MyDataSet_MultiLanguage_Information;
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                //objWS_Account = new MetaCube.WebRef_Admin.WS_Account();
                objWS_Account = new WS_DentaSoft.WS_Account();


                string varItemAccountDefinationCode;
                int varError_Number = 0;

                try
                {
                    if (Saving_Validation_For_Multilanguage() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["FI_acc_MItemAccountDefination_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Account.FI_acc_MItemAccountDefination_Update((int)Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination].Rows[pvarDataSet_RowCounter]["ItemAccountDefinationID"], txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToBoolean(chkOneTimeItem.Checked), (bool)ViewState["AutomaticNumberingSystem"], Session["FI_acc_MItemAccountDefination_Detail"] as DataSet, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination)] as DataSet).Copy()));

                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet())
                                {
                                    //Grid New Code
                                    //$$$ If update suceesful then search for detail information again.
                                    Set_Grid_Value_From_DataSet((int)ViewState["ItemAccountDefinationID"], false);
                                    //Grid New Code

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

                            varError_Number = objWS_Account.FI_acc_MItemAccountDefination_Insert(txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToBoolean(chkOneTimeItem.Checked), (bool)ViewState["AutomaticNumberingSystem"], Session["FI_acc_MItemAccountDefination_Detail"] as DataSet, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination)] as DataSet).Copy()), out varItemAccountDefinationCode);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varItemAccountDefinationCode;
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

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {

                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Account.FI_acc_MItemAccountDefination_Search(txtCode.Text.Trim(), "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Account.FI_acc_MItemAccountDefination_Search(txtCode.Text.Trim(), txtDescription.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["FI_acc_MItemAccountDefination_DataSet"] = Sql_MyDataSet;
                    Session["FI_acc_MItemAccountDefination_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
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
                    Sql_MyDataSet = (DataSet)Session["FI_acc_MItemAccountDefination_DataSet"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination].Rows.Count;

                    int varDeletedItemAccountDefinationID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination].Rows[pvarDataSet_RowCounter]["ItemAccountDefinationID"]; ;

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.FI_acc_MItemAccountDefination_Delete(varDeletedItemAccountDefinationID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["FI_acc_MItemAccountDefination_DataSet"] = Sql_MyDataSet;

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
                    ajxmngr.Alert(ex.Message);
                     //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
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
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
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
                Sql_MyDataSet = (DataSet)Session["FI_acc_MItemAccountDefination_DataSet"];


                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_acc_MItemAccountDefination_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_acc_MItemAccountDefination_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MItemAccountDefination].Rows.Count)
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
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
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

        protected void grdAccountDefinationInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdAccountDefinationInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAccountDefinationInformation, (Session["FI_acc_mitemaccountdefination_Detail"] as DataSet).Tables[pconstDataSet_Table_ItemAccountDefinitionDetail], pconst_grdAccountDefinationInformation_Edit, pconst_grdAccountDefinationInformation_Delete, i);
                    //for (int j = 0; j < (grdAccountDefinationInformation.Items[i][grdAccountDefinationInformation.Columns[pconst_grdAccountDefinationInformation_ColIndex_EffectiveFrom].UniqueName].Controls.Count); j++)
                    //{
                    //    if ((grdAccountDefinationInformation.Items[i][grdAccountDefinationInformation.Columns[pconst_grdAccountDefinationInformation_ColIndex_EffectiveFrom].UniqueName].Controls[j] is TextBox))
                    //    {
                    //        if ((grdAccountDefinationInformation.Items[i][grdAccountDefinationInformation.Columns[pconst_grdAccountDefinationInformation_ColIndex_EffectiveFrom].UniqueName].Controls[j] as TextBox).Text != "")
                    //        {
                    //            (grdAccountDefinationInformation.Items[i][grdAccountDefinationInformation.Columns[pconst_grdAccountDefinationInformation_ColIndex_EffectiveFrom].UniqueName].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdAccountDefinationInformation.Items[i][grdAccountDefinationInformation.Columns[pconst_grdAccountDefinationInformation_ColIndex_EffectiveFrom].UniqueName].Controls[j] as TextBox).Text)).ToShortDateString());
                    //        }
                    //    }

                    //}
                    //for (int j = 0; j < (grdAccountDefinationInformation.Items[i][grdAccountDefinationInformation.Columns[pconst_grdAccountDefinationInformation_ColIndex_EffectiveTo].UniqueName].Controls.Count); j++)
                    //{
                    //    if ((grdAccountDefinationInformation.Items[i][grdAccountDefinationInformation.Columns[pconst_grdAccountDefinationInformation_ColIndex_EffectiveTo].UniqueName].Controls[j] is TextBox))
                    //    {
                    //        if ((grdAccountDefinationInformation.Items[i][grdAccountDefinationInformation.Columns[pconst_grdAccountDefinationInformation_ColIndex_EffectiveTo].UniqueName].Controls[j] as TextBox).Text != "")
                    //        {
                    //            (grdAccountDefinationInformation.Items[i][grdAccountDefinationInformation.Columns[pconst_grdAccountDefinationInformation_ColIndex_EffectiveTo].UniqueName].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdAccountDefinationInformation.Items[i][grdAccountDefinationInformation.Columns[pconst_grdAccountDefinationInformation_ColIndex_EffectiveTo].UniqueName].Controls[j] as TextBox).Text)).ToShortDateString());
                    //        }
                    //    }

                    //}
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, null, grdAccountDefinationInformation, pconst_grdAccountDefinationInformation_CreationDate, pconst_grdAccountDefinationInformation_ModificationDate);
        }


        //Grid New Code
        protected void grdAccountDefinationInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAccountDefinationInformation.DataSource = (DataSet)Session["FI_acc_mitemaccountdefination_Detail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdAccountDefinationInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAccountDefinationInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAccountDefinationInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                if ((item[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox).Text == "")
                {
                    (item[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginCompanyChartOfAccountID.ToString();
                    (item[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyChartOfAccountCode.ToString();
                    (item[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyChartOfAccount.ToString();
                }


                //(item[pconst_grdAccountDefinationInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdAccountDefinationInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdAccountDefinationInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdAccountDefinationInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, (e.Item as GridEditableItem), grdAccountDefinationInformation, pconst_grdAccountDefinationInformation_CreationDate, pconst_grdAccountDefinationInformation_ModificationDate);


                if (grdAccountDefinationInformation.MasterTableView.IsItemInserted == true)
                {
                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                    DataSet Sql_MyDataSet = new DataSet();
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                    SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //SearchResult = objWS_Admin.Admin_UserDefineCode_QuickSearch(0, BL_Common.Common.Enum_SoftwareSubComponent.UDT_Item_Account_Definition_Sales_Type, "", false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.One), out  SQL_MyDataAdapter, out Sql_MyDataSet);

                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        (item[pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_ItemAccountDefinitionDetail].Rows[pvarDataSet_RowCounter]["UserDefineTypeID"].ToString();
                        (item[pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeCode].Controls[0] as TextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_ItemAccountDefinitionDetail].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                        (item[pconst_grdAccountDefinationInformation_SaleTypeUserDefineType].Controls[0] as TextBox).Text = Sql_MyDataSet.Tables[pconstDataSet_Table_ItemAccountDefinitionDetail].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                    }
                    else
                    {
                        (item[pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = "";
                        (item[pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeCode].Controls[0] as TextBox).Text = "";
                        (item[pconst_grdAccountDefinationInformation_SaleTypeUserDefineType].Controls[0] as TextBox).Text = "";
                    }
                }

                (item[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    // CODE FOR ADDING PROPERTY IS COMMENTED BECAUSE LAST COLUMN HAS TEXT CHANGE EVENT...SO BEFORE OPENING WINDOW THE ROW WAS GETTING CONFIRMED.. 
                    //BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountDefinationInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox), (item[pconst_grdAccountDefinationInformation_CustomerGroupCode].Controls[0] as TextBox));

                    (item[pconst_grdAccountDefinationInformation_CustomerGroup].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdAccountDefinationInformation_CustomerGroup].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (item[pconst_grdAccountDefinationInformation_SaleTypeUserDefineType].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdAccountDefinationInformation_SaleTypeUserDefineType].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                }
                else
                {
                    //BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountDefinationInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox), (item[pconst_grdAccountDefinationInformation_CustomerGroup].Controls[0] as TextBox));

                    (item[pconst_grdAccountDefinationInformation_CustomerGroup].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdAccountDefinationInformation_CustomerGroup].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                    (item[pconst_grdAccountDefinationInformation_SaleTypeUserDefineType].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdAccountDefinationInformation_SaleTypeUserDefineType].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }

                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdAccountDefinationInformation, pconst_grdAccountDefinationInformation_EffectiveFrom, pconst_grdAccountDefinationInformation_EffectiveFrom_TextBoxID, pconst_grdAccountDefinationInformation_EffectiveFrom_CalendarID);
                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdAccountDefinationInformation, pconst_grdAccountDefinationInformation_EffectiveTo, pconst_grdAccountDefinationInformation_EffectiveTo_TextBoxID, pconst_grdAccountDefinationInformation_EffectiveTo_CalendarID);

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountDefinationInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox), (item[pconst_grdAccountDefinationInformation_CustomerGroupCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountDefinationInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox), (item[pconst_grdAccountDefinationInformation_CustomerGroup].Controls[0] as TextBox));
                }
            }
            //if (e.Item is GridCommandItem)
            //{
            //    //hdfFixedColumnText1.Value = pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //    hdfFixedColumnText1.Value = pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode + "," + pconst_grdAccountDefinationInformation_GeneralLedgerAccount + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //    BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["FI_acc_MItemAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            //}
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdAccountDefinationInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.MultiLanguageSupported == true)
            {
                grdAccountDefinationInformation.Columns[pconst_grdAccountDefinationInformation_ColIndex_CustomerGroup].HeaderStyle.Font.Italic = true;
                grdAccountDefinationInformation.Columns[pconst_grdAccountDefinationInformation_ColIndex_SaleTypeUserDefineType].HeaderStyle.Font.Italic = true;
            }
            else
            {
                grdAccountDefinationInformation.Columns[pconst_grdAccountDefinationInformation_ColIndex_CustomerGroup].HeaderStyle.Font.Italic = false;
                grdAccountDefinationInformation.Columns[pconst_grdAccountDefinationInformation_ColIndex_SaleTypeUserDefineType].HeaderStyle.Font.Italic = false;
            }

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["AccountDefinationInformationCommon"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {

                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtChartOfAccountCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_ChartOfAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CustomerGroupCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CustomerGroupCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerGroupCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerGroup, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CustomerGroupCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_CustomerGroupCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalesType_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New   ("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformation.ID);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox).TextChanged += new EventHandler(txtChartOfAccountCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_ChartOfAccount.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CustomerGroup].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CustomerGroup].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerGroupCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerGroup, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CustomerGroup].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_CustomerGroupCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_SaleTypeUserDefineType].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_SaleTypeUserDefineType].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalesType_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_SaleTypeUserDefineType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformation.ID);
                }

                ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralLedgerAccountCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdAccountDefinationInformation.Columns[pconst_grdAccountDefinationInformation_ColIndex_GeneralLedgerAccount].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbAccountDefinationUsageType_SelectedIndexChanged);
            }
        }

        //Grid New Code
        protected void grdAccountDefinationInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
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
                Session["FI_acc_mitemaccountdefination_Detail"] = null;
                Session["FI_acc_mitemaccountdefination_Detail"] = (Session["FI_acc_mitemaccountdefination_Detail_Original"] as DataSet).Copy();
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

                if ((e.CommandName == RadGrid.InitInsertCommandName))
                {
                    if (grdAccountDefinationInformation.EditItems.Count != 0 || (grdAccountDefinationInformation.MasterTableView.IsItemInserted == true))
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
                if (varColumnUniqueName == pconst_grdAccountDefinationInformation_ChartOfAccountID)
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_ChartOfAccountCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_ChartOfAccount, false);
                    }

                    ajxmngr.Alert((Session["FI_acc_mitemaccountdefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());

                }
                if (varColumnUniqueName == pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID, false);
                    ajxmngr.Alert((Session["FI_acc_mitemaccountdefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());

                }
                if (varColumnUniqueName == pconst_grdAccountDefinationInformation_GeneralLedgerAccountID)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode, false);
                    ajxmngr.Alert((Session["FI_acc_mitemaccountdefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                }
                if (varColumnUniqueName == pconst_grdAccountDefinationInformation_EffectiveFrom)
                {
                    //BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_EffectiveFrom, false);
                    ajxmngr.Alert((Session["FI_acc_mitemaccountdefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    //BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_EffectiveFrom, "txtEffectiveFrom", false);
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAccountDefinationInformation, varItemIndex, pconst_grdAccountDefinationInformation_EffectiveFrom);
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

        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_acc_mitemaccountdefination_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ItemAccountDefinitionDetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ItemAccountDefinitionDetail].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdAccountDefinationInformation_Delete] = false;
                                DataSet_Row[pconst_grdAccountDefinationInformation_ItemAccountDefinationDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ItemAccountDefinitionDetail].Rows.Add(DataSet_Row);

                                Session["FI_acc_mitemaccountdefination_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdAccountDefinationInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ItemAccountDefinitionDetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdAccountDefinationInformation_Edit] = true;
                                Session["FI_acc_mitemaccountdefination_Detail"] = SQL_MyDataSet_Detail_Information;
                            }

                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAccountDefinationInformation.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_acc_mitemaccountdefination_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ItemAccountDefinitionDetail].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ItemAccountDefinitionDetail].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_ItemAccountDefinitionDetail].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformation_Delete].ToString()));
                    Session["FI_acc_mitemaccountdefination_Detail"] = SQL_MyDataSet_Detail_Information;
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

        protected void cmbAccountDefinationUsageType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.MultiLanguageSupported == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox));
            }
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Code"].ToString() != "")
                {
                    hdfItemAccountID.Value = My_DataRow["ID"].ToString();
                    txtCode.Text = My_DataRow["Code"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                if (My_DataRow["Code"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
            }
        }
        protected void txtChartOfAccountCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_ChartOfAccountCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.ToString(), false, false, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox));
                }
            }

        }

        protected void txtGeneralLedgerAccountCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            int varChartOfAccountID = Convert.ToInt32((varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text);
            byte varAccountDefinitionUsageTypeID = Convert.ToByte((varGridEditableItem[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).SelectedValue);

            if (varChartOfAccountID != 0 && varAccountDefinitionUsageTypeID != 0)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Five, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text, objLogin_Information.NullDate, varChartOfAccountID, 0, 0, varAccountDefinitionUsageTypeID, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Five);
                (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                ViewState["SearchComponentButtonClicked"] = false;

                if ((varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[grdAccountDefinationInformation.Columns[pconst_grdAccountDefinationInformation_ColIndex_EffectiveFrom].UniqueName].FindControl("txtEffectiveFrom") as TextBox));
                    BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdAccountDefinationInformation, (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
            }
            else
            {
                if (varAccountDefinitionUsageTypeID == 0)
                {
                    ajxmngr.Alert((Session["FI_acc_mitemaccountdefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_AccountDefinationUsageTypeID].Controls[0] as RadComboBox));
                }
                else if (varChartOfAccountID == 0)
                {
                    ajxmngr.Alert((Session["FI_acc_mitemaccountdefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox));
                    }
                }
            }
        }

        protected void txtCustomerGroupCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerGroup, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_CustomerGroupCode.ToString()), out My_DataRow, (sender as TextBox).Text.ToString(), 0, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdAccountDefinationInformation_CustomerGroupID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAccountDefinationInformation_CustomerGroupCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAccountDefinationInformation_CustomerGroup].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdAccountDefinationInformation_CustomerGroupID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdAccountDefinationInformation_CustomerGroupCode].Controls[0] as TextBox);
                }
                else
                {

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdAccountDefinationInformation_CustomerGroup].Controls[0] as TextBox);
                }
            }
        }

        protected void txtSalesType_TextChanged(object sender, EventArgs e)
        {

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            //DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeCode.ToString()), out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.UDT_Item_Account_Definition_Sales_Type, (sender as TextBox).Text.ToString(), false, true, BL_Common.Common.Enum_SituationID.None);
            //(varGridEditableItem[pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            //(varGridEditableItem[pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            //(varGridEditableItem[pconst_grdAccountDefinationInformation_SaleTypeUserDefineType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();


            //if ((varGridEditableItem[pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text != "")
            //{
            //    if (objLogin_Information.MultiLanguageSupported == true)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_CustomerGroupCode].Controls[0] as TextBox));
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_CustomerGroup].Controls[0] as TextBox));
            //    }
            //}
            //else
            //{
            //    if (objLogin_Information.MultiLanguageSupported == true)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeCode].Controls[0] as TextBox));
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_SaleTypeUserDefineType].Controls[0] as TextBox));
            //    }
            //}
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void dsUsageType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsUsageType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_FI_accountdefinationusagetype, (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination, objLogin_Information.LoginLanguageID, true);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfItemAccountID);
                                                varControlArrayList.Add(txtCode);
                                                varControlArrayList.Add(txtDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfItemAccountID.Value != "")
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
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                               
                                                if (varSearchComponent_Grid[2] == grdAccountDefinationInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdAccountDefinationInformation_ChartOfAccountCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                        if (((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);

                                                            // to clear previous information if exists..
                                                            ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox);
                                                        }



                                                    }
                                                    hdfSearchComponent.Value = "";
                                                    Session["AccountDefinationInformationCommon"] = null;
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                
                                                if (varSearchComponent_Grid[2] == grdAccountDefinationInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                        if (((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[grdAccountDefinationInformation.Columns[pconst_grdAccountDefinationInformation_ColIndex_EffectiveFrom].UniqueName].FindControl("txtEffectiveFrom") as TextBox);
                                                            BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdAccountDefinationInformation, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text);
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                        }


                                                    }
                                                    hdfSearchComponent.Value = "";
                                                    Session["AccountDefinationInformationCommon"] = null;
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerGroup:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdAccountDefinationInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdAccountDefinationInformation_CustomerGroupCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CustomerGroupID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CustomerGroupCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CustomerGroup].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                        if (((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CustomerGroupID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CustomerGroupCode].Controls[0] as TextBox);
                                                            }
                                                            else
                                                            {

                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CustomerGroup].Controls[0] as TextBox);
                                                            }
                                                        }
                                                    }
                                                    Session["AccountDefinationInformationCommon"] = null;
                                                    hdfSearchComponent.Value = "";
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdAccountDefinationInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_SaleTypeUserDefineType].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                        if (((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeCode].Controls[0] as TextBox);
                                                            }
                                                            else
                                                            {

                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_SaleTypeUserDefineType].Controls[0] as TextBox);
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CustomerGroupCode].Controls[0] as TextBox);
                                                            }
                                                            else
                                                            {

                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CustomerGroup].Controls[0] as TextBox);
                                                            }
                                                        }
                                                    }
                                                    Session["AccountDefinationInformationCommon"] = null;
                                                    hdfSearchComponent.Value = "";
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
                        txtChartOfAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccountCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtChartOfAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_ChartOfAccount].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtGeneralLedgerAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtGeneralLedgerAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerGroup))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCustomerGroupCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CustomerGroupCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCustomerGroupCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_CustomerGroup].Controls[0] as TextBox), e);
                    }

                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtSalesType_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_SaleTypeUserDefineTypeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtSalesType_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_SaleTypeUserDefineType].Controls[0] as TextBox), e);
                    }
                }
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
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdAccountDefinationInformation_EffectiveTo].FindControl("txtEffectiveTo") as TextBox));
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
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdAccountDefinationInformation_EffectiveTo].FindControl("txtEffectiveTo") as TextBox));
        //            (itm[pconst_grdAccountDefinationInformation_EffectiveFrom].FindControl("calEffectiveFrom") as Calendar).SelectedDate = varSelectedDate;
        //            (itm[pconst_grdAccountDefinationInformation_EffectiveFrom].FindControl("calEffectiveFrom") as Calendar).VisibleDate = varSelectedDate;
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
        //    if (objLogin_Information.MultiLanguageSupported == true)
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdAccountDefinationInformation_CustomerGroupCode].Controls[0] as TextBox));
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdAccountDefinationInformation_CustomerGroup].Controls[0] as TextBox));

        //    }
               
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
        //            (itm[pconst_grdAccountDefinationInformation_EffectiveTo].FindControl("calEffectiveTo") as Calendar).SelectedDate = varSelectedDate;
        //            (itm[pconst_grdAccountDefinationInformation_EffectiveTo].FindControl("calEffectiveTo") as Calendar).VisibleDate = varSelectedDate;

        //            if (objLogin_Information.MultiLanguageSupported == true)
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdAccountDefinationInformation_CustomerGroupCode].Controls[0] as TextBox));
        //            }
        //            else
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdAccountDefinationInformation_CustomerGroup].Controls[0] as TextBox));
                    
        //            }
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
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdAccountDefinationInformation_EffectiveFrom].FindControl("txtEffectiveFrom") as TextBox));
        //}
        //protected void calEffectiveTo_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        //{
        //    Page page = HttpContext.Current.CurrentHandler as Page;
            
        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdAccountDefinationInformation_EffectiveTo].FindControl("txtEffectiveTo") as TextBox));
        
        //}
    }
}


