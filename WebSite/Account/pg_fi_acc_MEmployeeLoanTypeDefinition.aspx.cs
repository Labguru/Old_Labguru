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

namespace DentaSoft.Account
{
    public partial class pg_fi_acc_MEmployeeLoanTypeDefinition : System.Web.UI.Page
    {
        //*** Replace FI_acc_MEmployeeLoanTypeDefinition With the your table name
        //*** Replace WS_Account With Your Module Name 
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_FI_acc_MEmployeeLoanTypeDefinition = 0;
        const byte pconstDataSet_Table_EmployeeLoanTypeDefinitionDetail = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;

        int pvarDataSet_RowCounter;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdEmployeeLoanTypeDefinition_Edit = "Edit";
        const string pconst_grdEmployeeLoanTypeDefinition_Delete = "Delete";
        const string pconst_grdEmployeeLoanTypeDefinition_EmployeeLoanAdvanceDefinitionDetailID = "EmployeeLoanAdvanceDefinitionDetailID";
        const string pconst_grdEmployeeLoanTypeDefinition_EmployeeLoanAdvanceDefinitionID = "EmployeeLoanAdvanceDefinitionID";
        const string pconst_grdEmployeeLoanTypeDefinition_AccountDefinationUsageTypeID = "AccountDefinationUsageTypeID#";
        const string pconst_grdEmployeeLoanTypeDefinition_AccountDefinationUsageType = "AccountDefinationUsageType@";
        const string pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountID = "ChartOfAccountID#";
        const string pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountCode = "ChartOfAccountCode@";
        const string pconst_grdEmployeeLoanTypeDefinition_ChartOfAccount = "ChartOfAccount$";
        const string pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountID = "GeneralLedgerAccountID#";
        const string pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom_Old = "EffectiveFrom_Old";
        const string pconst_grdEmployeeLoanTypeDefinition_EffectiveTo = "EffectiveTo";
        const string pconst_grdEmployeeLoanTypeDefinition_Createdby = "Createdby";
        const string pconst_grdEmployeeLoanTypeDefinition_CreationDate = "CreationDate";
        const string pconst_grdEmployeeLoanTypeDefinition_ModifyBy = "ModifyBy";
        const string pconst_grdEmployeeLoanTypeDefinition_ModificationDate = "ModificationDate";




        const int pconst_grdEmployeeLoanTypeDefinition_ColIndex_Edit = 0;
        const int pconst_grdEmployeeLoanTypeDefinition_ColIndex_Delete = 1;
        const int pconst_grdEmployeeLoanTypeDefinition_ColIndex_EmployeeLoanAdvanceDefinitionDetailID = 2;
        const int pconst_grdEmployeeLoanTypeDefinition_ColIndex_EmployeeLoanAdvanceDefinitionID = 3;
        const int pconst_grdEmployeeLoanTypeDefinition_ColIndex_AccountDefinationUsageTypeID = 4;
        const int pconst_grdEmployeeLoanTypeDefinition_ColIndex_AccountDefinationUsageType = 5;
        const int pconst_grdEmployeeLoanTypeDefinition_ColIndex_ChartOfAccountID = 6;
        const int pconst_grdEmployeeLoanTypeDefinition_ColIndex_ChartOfAccountCode = 7;
        const int pconst_grdEmployeeLoanTypeDefinition_ColIndex_ChartOfAccount = 8;
        const int pconst_grdEmployeeLoanTypeDefinition_ColIndex_GeneralLedgerAccountID = 9;
        const int pconst_grdEmployeeLoanTypeDefinition_ColIndex_GeneralLedgerAccountCode = 10;
        const int pconst_grdEmployeeLoanTypeDefinition_ColIndex_GeneralLedgerAccount = 11;
        const int pconst_grdEmployeeLoanTypeDefinition_ColIndex_EffectiveFrom = 12;
        const int pconst_grdEmployeeLoanTypeDefinition_ColIndex_EffectiveTo = 13;
        const int pconst_grdEmployeeLoanTypeDefinition_ColIndex_Createdby = 14;
        const int pconst_grdEmployeeLoanTypeDefinition_ColIndex_CreationDate = 15;
        const int pconst_grdEmployeeLoanTypeDefinition_ColIndex_ModifyBy = 16;
        const int pconst_grdEmployeeLoanTypeDefinition_ColIndex_ModificationDate = 17;


        //Grid New Code

        #endregion

        # region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["FI_acc_MEmployeeLoanTypeDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["FI_acc_MEmployeeLoanTypeDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["FI_acc_MEmployeeLoanTypeDefinition_DataSet"] as DataSet) == null ? null : (Session["FI_acc_MEmployeeLoanTypeDefinition_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_acc_MEmployeeLoanTypeDefinition]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_acc_MEmployeeLoanTypeDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_acc_MEmployeeLoanTypeDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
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
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition, txtCode, txtCode.ID, imgbtnSearchCode.ID, "", 0, "");
        }
        #endregion

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition) + ",'" + ViewState["EmployeeLoanAdvanceDefinitionID"].ToString() + "',0,0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition) + ",'" + ViewState["EmployeeLoanAdvanceDefinitionID"].ToString() + "',0,0,true,0)", true);
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varEmployeeLoanAdvanceDefinitionID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromClearScreen == true)
                {
                    (Session["FI_acc_MEmployeeLoanTypeDefinition_Detail"] as DataSet).Tables[pconstDataSet_Table_EmployeeLoanTypeDefinitionDetail].Rows.Clear();
                    Session["FI_acc_MEmployeeLoanTypeDefinition_Detail_Original"] = (Session["FI_acc_MEmployeeLoanTypeDefinition_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_ACC_MEmployeeLoanTypeDefinition_Search_Detail_Information(0, varEmployeeLoanAdvanceDefinitionID);

                    Session["FI_acc_MEmployeeLoanTypeDefinition_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_acc_MEmployeeLoanTypeDefinition_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
                SQL_My_DataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdEmployeeLoanTypeDefinition);
                Session["FI_acc_MEmployeeLoanTypeDefinition_Detail"] = SQL_My_DataSet;
                grdEmployeeLoanTypeDefinition.DataSource = (DataSet)Session["FI_acc_MEmployeeLoanTypeDefinition_Detail"];
                grdEmployeeLoanTypeDefinition.DataBind();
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

        private void Set_Grid_Value_From_DataSet(int varEmployeeLoanAdvanceDefinitionID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varEmployeeLoanAdvanceDefinitionID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdEmployeeLoanTypeDefinition.DataSource = (DataSet)Session["FI_acc_MEmployeeLoanTypeDefinition_Detail"];
                    grdEmployeeLoanTypeDefinition.DataBind();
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
                Sql_MyDataSet = (DataSet)Session["FI_acc_MEmployeeLoanTypeDefinition_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                ViewState["EmployeeLoanAdvanceDefinitionID"] = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MEmployeeLoanTypeDefinition].Rows[pvarDataSet_RowCounter]["EmployeeLoanAdvanceDefinitionID"];
                ViewState["Set_Edit_Delete_Column"] = true;

                BL_Common.Grid_Common_Function.Clear_Grid(grdEmployeeLoanTypeDefinition);
                Set_Grid_Value_From_DataSet((int)ViewState["EmployeeLoanAdvanceDefinitionID"], false);

                
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition)] = null;


                txtCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MEmployeeLoanTypeDefinition].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MEmployeeLoanTypeDefinition].Rows[pvarDataSet_RowCounter]["Description"].ToString();

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MEmployeeLoanTypeDefinition].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MEmployeeLoanTypeDefinition].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MEmployeeLoanTypeDefinition].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MEmployeeLoanTypeDefinition].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MEmployeeLoanTypeDefinition].Rows.Count.ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)Session["FI_acc_MEmployeeLoanTypeDefinition_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MEmployeeLoanTypeDefinition].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MEmployeeLoanTypeDefinition].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["FI_acc_MEmployeeLoanTypeDefinition_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MEmployeeLoanTypeDefinition].Rows[pvarDataSet_RowCounter].Delete();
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
                txtCode.Text = "";
                txtDescription.Text = "";

                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition)] = null;
                


                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["FI_acc_MEmployeeLoanTypeDefinition_DataAdapter"] = null;
                Session["FI_acc_MEmployeeLoanTypeDefinition_DataSet"] = null;


                //Grid New Code
                ViewState["EmployeeLoanAdvanceDefinitionID"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;

                BL_Common.Grid_Common_Function.Clear_Grid(grdEmployeeLoanTypeDefinition);
                Set_Grid_Value_From_DataSet((int)ViewState["EmployeeLoanAdvanceDefinitionID"], true);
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






        protected void Page_Load(object sender, EventArgs e)
        {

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

                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_acc_MEmployeeLoanTypeDefinition_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition, hlnkHelp);

                    {
                        //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmEmployeeLoanTypeDefinition);
                    }

                    Set_Validator_Error_Message();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    //Grid New Code
                    ViewState["EmployeeLoanAdvanceDefinitionID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Grid_Value_From_DataSet_FirstTime();

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdEmployeeLoanTypeDefinition, null);

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    
                    Set_Operation_Button();

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.
                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            ViewState["AutomaticNumberingSystem"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                            rqfvCode.Enabled = false;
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
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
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
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdEmployeeLoanTypeDefinition, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_acc_MEmployeeLoanTypeDefinition_Detail"] as DataSet).Tables[pconstDataSet_Table_EmployeeLoanTypeDefinitionDetail], pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountCode, pconst_grdEmployeeLoanTypeDefinition_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeLoanTypeDefinition);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Date_Information_With_Repeated_Column(Session, ajxmngr, grdEmployeeLoanTypeDefinition, (Session["FI_acc_MEmployeeLoanTypeDefinition_Detail"] as DataSet).Tables[pconstDataSet_Table_EmployeeLoanTypeDefinitionDetail], pconst_grdEmployeeLoanTypeDefinition_ColIndex_EffectiveFrom, pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom, pconst_grdEmployeeLoanTypeDefinition_ColIndex_EffectiveTo, pconst_grdEmployeeLoanTypeDefinition_EffectiveTo, pconst_grdEmployeeLoanTypeDefinition_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdEmployeeLoanTypeDefinition_ColIndex_AccountDefinationUsageTypeID, pconst_grdEmployeeLoanTypeDefinition_ColIndex_ChartOfAccountID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeLoanTypeDefinition);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //try
                //{
                //    DataSet Sql_MyDataSet = (Session["FI_acc_MEmployeeLoanTypeDefinition_Detail"] as DataSet);
                //    for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                //    {
                //        if (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdEmployeeLoanTypeDefinition_Delete]) == false)
                //        {
                //            if ((bool)ViewState["ScreenInEditMode"] == false)
                //            {
                //                if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom.Remove(pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom.IndexOf("#"))]) < BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).Date)
                //                {
                //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdEmployeeLoanTypeDefinition, i, pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom, true);
                //                    ajxmngr.Alert((Session["FI_acc_MEmployeeLoanTypeDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //                if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom.Remove(pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom.IndexOf("#"))]) <= objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom.Remove(pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom.IndexOf("#"))]) > objLogin_Information.LoginFinYearEndingDate.Date)
                //                {
                //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdEmployeeLoanTypeDefinition, i, pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom, true);
                //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //            }
                //            else if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom.Remove(pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom.IndexOf("#"))]) != Convert.ToDateTime(Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom_Old]) ? objLogin_Information.NullDate : Sql_MyDataSet.Tables[0].Rows[i][pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom_Old]))
                //            {
                //                if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom.Remove(pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom.IndexOf("#"))]) < BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).Date)
                //                {
                //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdEmployeeLoanTypeDefinition, i, pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom, true);
                //                    ajxmngr.Alert((Session["FI_acc_MEmployeeLoanTypeDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //                }
                //                if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom.Remove(pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom.IndexOf("#"))]) <= objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom.Remove(pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom.IndexOf("#"))]) > objLogin_Information.LoginFinYearEndingDate.Date)
                //                {
                //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdEmployeeLoanTypeDefinition, i, pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom, true);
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

        #region Saving_Validation_For_Multilanguage

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation_For_Multilanguage()
        {
            DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition)] as DataSet);
            if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition), Convert.ToInt32(ViewState["EmployeeLoanAdvanceDefinitionID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition)] = SQL_MyDataSet_MultiLanguage_Information;
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                //objWS_Account = new MetaCube.WebRef_Admin.WS_Account();
                objWS_Account = new WS_DentaSoft.WS_Account();


                string varEmployeeLoanAdvanceDefinitionIDCode;
                int varError_Number = 0;

                try
                {
                    if (Saving_Validation_For_Multilanguage() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {

                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["FI_acc_MEmployeeLoanTypeDefinition_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Account.FI_ACC_MEmployeeLoanTypeDefinition_Update(
                                (int)Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MEmployeeLoanTypeDefinition].Rows[pvarDataSet_RowCounter]["EmployeeLoanAdvanceDefinitionID"],
                                txtCode.Text.Trim(), txtDescription.Text.Trim(),
                                (bool)ViewState["AutomaticNumberingSystem"],
                                Session["FI_acc_MEmployeeLoanTypeDefinition_Detail"] as DataSet,
                                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition)] as DataSet).Copy()));

                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet())
                                {
                                    Set_Control_Value_From_DataSet();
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
                            varError_Number = objWS_Account.FI_ACC_MEmployeeLoanTypeDefinition_Insert(
                                txtCode.Text.Trim(), txtDescription.Text.Trim(),
                                (bool)ViewState["AutomaticNumberingSystem"],
                                Session["FI_acc_MEmployeeLoanTypeDefinition_Detail"] as DataSet,
                                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition)] as DataSet).Copy()),
                                out varEmployeeLoanAdvanceDefinitionIDCode);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varEmployeeLoanAdvanceDefinitionIDCode;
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
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    //$$$ If Screen is in insert mode
                    else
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

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Account.FI_ACC_MEmployeeLoanTypeDefinition_Search(txtCode.Text.Trim(), "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Account.FI_ACC_MEmployeeLoanTypeDefinition_Search(txtCode.Text.Trim(), txtDescription.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["FI_acc_MEmployeeLoanTypeDefinition_DataSet"] = Sql_MyDataSet;
                    Session["FI_acc_MEmployeeLoanTypeDefinition_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MEmployeeLoanTypeDefinition].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                    Sql_MyDataSet = (DataSet)Session["FI_acc_MEmployeeLoanTypeDefinition_DataSet"];


                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MEmployeeLoanTypeDefinition].Rows.Count;

                    int varDeletedEmployeeLoanAdvanceDefinitionID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MEmployeeLoanTypeDefinition].Rows[pvarDataSet_RowCounter]["EmployeeLoanAdvanceDefinitionID"]; ;

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.FI_ACC_MEmployeeLoanTypeDefinition_Delete(varDeletedEmployeeLoanAdvanceDefinitionID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["FI_acc_MEmployeeLoanTypeDefinition_DataSet"] = Sql_MyDataSet;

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
                Sql_MyDataSet = (DataSet)Session["FI_acc_MEmployeeLoanTypeDefinition_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MEmployeeLoanTypeDefinition].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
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
                        txtChartOfAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtChartOfAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccount].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtGeneralLedgerAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtGeneralLedgerAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccount].Controls[0] as TextBox), e);
                    }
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

                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_acc_MEmployeeLoanTypeDefinition_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MEmployeeLoanTypeDefinition].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_acc_MEmployeeLoanTypeDefinition_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_MEmployeeLoanTypeDefinition].Rows.Count)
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
                    //jxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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


        protected void grdEmployeeLoanTypeDefinition_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdEmployeeLoanTypeDefinition.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdEmployeeLoanTypeDefinition, (Session["FI_acc_MEmployeeLoanTypeDefinition_Detail"] as DataSet).Tables[pconstDataSet_Table_EmployeeLoanTypeDefinitionDetail], pconst_grdEmployeeLoanTypeDefinition_Edit, pconst_grdEmployeeLoanTypeDefinition_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        //Grid New Code
        protected void grdEmployeeLoanTypeDefinition_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdEmployeeLoanTypeDefinition.DataSource = (DataSet)Session["FI_acc_MEmployeeLoanTypeDefinition_Detail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdEmployeeLoanTypeDefinition_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdEmployeeLoanTypeDefinition, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdEmployeeLoanTypeDefinition, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdEmployeeLoanTypeDefinition);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if ((item[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountCode].Controls[0] as TextBox).Text == "")
                {
                    (item[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginCompanyChartOfAccountID.ToString();
                    (item[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountCode].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyChartOfAccountCode.ToString();
                    (item[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccount].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyChartOfAccount.ToString();
                }

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdEmployeeLoanTypeDefinition, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdEmployeeLoanTypeDefinition_AccountDefinationUsageTypeID].Controls[0] as RadComboBox), (item[pconst_grdEmployeeLoanTypeDefinition_EffectiveTo].Controls[0] as RadDatePicker));
            }
            if (e.Item is GridCommandItem)
            {
                hdfFixedColumnText1.Value = pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdEmployeeLoanTypeDefinition_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["AccountDefinationInformationCommon"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtChartOfAccountCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, ((e.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeLoanTypeDefinition.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccount].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccount].Controls[0] as TextBox).TextChanged += new EventHandler(txtChartOfAccountCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, ((e.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccount].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeLoanTypeDefinition_ChartOfAccount.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeLoanTypeDefinition.ID);
                }

                ((e.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralLedgerAccountCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeLoanTypeDefinition.ID);

                ((e.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbAccountDefinationUsageType_SelectedIndexChanged);
            }
        }

        //Grid New Code
        protected void grdEmployeeLoanTypeDefinition_ItemCommand(object source, GridCommandEventArgs e)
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
                Session["FI_acc_MEmployeeLoanTypeDefinition_Detail"] = null;
                Session["FI_acc_MEmployeeLoanTypeDefinition_Detail"] = (Session["FI_acc_MEmployeeLoanTypeDefinition_Detail_Original"] as DataSet).Copy();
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
                    if (grdEmployeeLoanTypeDefinition.EditItems.Count != 0 || (grdEmployeeLoanTypeDefinition.MasterTableView.IsItemInserted == true))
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

                if (varColumnUniqueName == pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountID)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeLoanTypeDefinition, varRowIndex, pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountCode, false);
                    ajxmngr.Alert((Session["FI_acc_MEmployeeLoanTypeDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                }
                if (varColumnUniqueName == pconst_grdEmployeeLoanTypeDefinition_AccountDefinationUsageTypeID)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeLoanTypeDefinition, varRowIndex, pconst_grdEmployeeLoanTypeDefinition_AccountDefinationUsageTypeID, false);
                    ajxmngr.Alert((Session["FI_acc_MEmployeeLoanTypeDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());

                }
                if (varColumnUniqueName == pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountID)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeLoanTypeDefinition, varRowIndex, pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountCode, false);
                    ajxmngr.Alert((Session["FI_acc_MEmployeeLoanTypeDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());

                }
                if (varColumnUniqueName == pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeLoanTypeDefinition, varRowIndex, pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom, false);
                    ajxmngr.Alert((Session["FI_acc_MEmployeeLoanTypeDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());

                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());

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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_acc_MEmployeeLoanTypeDefinition_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_EmployeeLoanTypeDefinitionDetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_EmployeeLoanTypeDefinitionDetail].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row( e, DataSet_Row, out varCompulsary_Column_UniqueName);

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
                                DataSet_Row[pconst_grdEmployeeLoanTypeDefinition_Delete] = false;
                                DataSet_Row[pconst_grdEmployeeLoanTypeDefinition_EmployeeLoanAdvanceDefinitionDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_EmployeeLoanTypeDefinitionDetail].Rows.Add(DataSet_Row);

                                Session["FI_acc_MEmployeeLoanTypeDefinition_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdEmployeeLoanTypeDefinition.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_EmployeeLoanTypeDefinitionDetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdEmployeeLoanTypeDefinition_Edit] = true;
                                Session["FI_acc_MEmployeeLoanTypeDefinition_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdEmployeeLoanTypeDefinition.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_acc_MEmployeeLoanTypeDefinition_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_EmployeeLoanTypeDefinitionDetail].Rows[e.Item.ItemIndex][pconst_grdEmployeeLoanTypeDefinition_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_EmployeeLoanTypeDefinitionDetail].Rows[e.Item.ItemIndex][pconst_grdEmployeeLoanTypeDefinition_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_EmployeeLoanTypeDefinitionDetail].Rows[e.Item.ItemIndex][pconst_grdEmployeeLoanTypeDefinition_Delete].ToString()));
                    Session["FI_acc_MEmployeeLoanTypeDefinition_Detail"] = SQL_MyDataSet_Detail_Information;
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

        protected void cmbAccountDefinationUsageType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
            (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
            (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.MultiLanguageSupported == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccount].Controls[0] as TextBox));
            }
        }

        protected void txtChartOfAccountCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.ToString(), false, false, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountCode].Controls[0] as TextBox));

                (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccount].Controls[0] as TextBox));
                }
            }

        }

        protected void txtGeneralLedgerAccountCode_TextChanged(object sender, EventArgs e)
        {

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            int varChartOfAccountID = Convert.ToInt32((varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text);
            byte varAccountDefinitionUsageTypeID = Convert.ToByte((varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_AccountDefinationUsageTypeID].Controls[0] as RadComboBox).SelectedValue);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varChartOfAccountID != 0 && varAccountDefinitionUsageTypeID != 0)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text, objLogin_Information.NullDate, varChartOfAccountID, 0, 0, varAccountDefinitionUsageTypeID, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Five);

                (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                
                hdfSearchComponent.Value = "";
                ViewState["SearchComponentButtonClicked"] = false;

                if ((varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom].Controls[0] as RadDatePicker));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
            }
            else
            {
                if (varAccountDefinitionUsageTypeID == 0)
                {
                    ajxmngr.Alert((Session["FI_acc_MEmployeeLoanTypeDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_AccountDefinationUsageTypeID].Controls[0] as RadComboBox));
                }
                else if (varChartOfAccountID == 0)
                {
                    ajxmngr.Alert((Session["FI_acc_MEmployeeLoanTypeDefinition_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccount].Controls[0] as TextBox));
                    }
                }
            }
        }

        protected void dsAccountDefinationUsageType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsAccountDefinationUsageType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_FI_accountdefinationusagetype, (int)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition, objLogin_Information.LoginLanguageID, true);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeLoanAdvanceDefinitionID);
                                                varControlArrayList.Add(txtCode);
                                                varControlArrayList.Add(txtDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfEmployeeLoanAdvanceDefinitionID.Value != "")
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
                                                if (varSearchComponent_Grid[2] == grdEmployeeLoanTypeDefinition.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccount].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        Session["AccountDefinationInformationCommon"] = null;
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountCode].Controls[0] as TextBox));

                                                            ((e1.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                                                            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccountCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_ChartOfAccount].Controls[0] as TextBox));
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
                                                if (varSearchComponent_Grid[2] == grdEmployeeLoanTypeDefinition.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccount].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.None);
                                                        Session["AccountDefinationInformationCommon"] = null;
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_EffectiveFrom].Controls[0] as RadDatePicker));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeLoanTypeDefinition_GeneralLedgerAccountCode].Controls[0] as TextBox));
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
                        }
                    }
                    break;
            }
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {

                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Code"].ToString() != "")
                {
                    hdfEmployeeLoanAdvanceDefinitionID.Value = My_DataRow["ID"].ToString();
                    txtCode.Text = My_DataRow["Code"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                if (hdfEmployeeLoanAdvanceDefinitionID.Value != "")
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

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>
    }
}





