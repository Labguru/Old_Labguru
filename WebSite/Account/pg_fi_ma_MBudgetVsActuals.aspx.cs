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
    public partial class pg_fi_ma_MBudgetVsActuals : System.Web.UI.Page
    {
        //*** Replace FI_MChartOfAccount With the your table name
        //*** Replace WS_Account With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_ChartOfAccounts = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;

        const byte pconstDataSet_Table_FI_MA_MBudgetDefination_Detail_DataSet = 0;

        const string pconst_grdBudgetVsActualInformation_Edit = "Edit";
        const string pconst_grdBudgetVsActualInformation_Delete = "Delete";
        const string pconst_grdBudgetVsActualInformation_BudgetDefinationID = "BudgetDefinationID";
        const string pconst_grdBudgetVsActualInformation_AccountID = "AccountID";
        const string pconst_grdBudgetVsActualInformation_AccountCode = "AccountCode@";
        const string pconst_grdBudgetVsActualInformation_Account = "Account$";
        const string pconst_grdBudgetVsActualInformation_CostCenterID = "CostCenterID";
        const string pconst_grdBudgetVsActualInformation_CostCenterCode = "CostCenterCode@";
        const string pconst_grdBudgetVsActualInformation_CostCenter = "CostCenter$";
        const string pconst_grdBudgetVsActualInformation_BudgetAmount = "BudgetAmount";
        const string pconst_grdBudgetVsActualInformation_CurrencyID = "CurrencyID";
        const string pconst_grdBudgetVsActualInformation_AccountGroupID = "AccountGroupID";
        const string pconst_grdBudgetVsActualInformation_Remark = "Remark";
        const string pconst_grdBudgetVsActualInformation_Createdby = "Createdby";
        const string pconst_grdBudgetVsActualInformation_CreationDate = "CreationDate";
        const string pconst_grdBudgetVsActualInformation_ModifyBy = "ModifyBy";
        const string pconst_grdBudgetVsActualInformation_ModificationDate = "ModificationDate";



        const int pconst_grdBudgetVsActualInformation_ColIndex_Edit = 0;
        const int pconst_grdBudgetVsActualInformation_ColIndex_Delete = 1;
        const int pconst_grdBudgetVsActualInformation_ColIndex_BudgetDefinationID = 2;
        const int pconst_grdBudgetVsActualInformation_ColIndex_AccountID = 3;
        const int pconst_grdBudgetVsActualInformation_ColIndex_AccountCode = 4;
        const int pconst_grdBudgetVsActualInformation_ColIndex_Account = 5;
        const int pconst_grdBudgetVsActualInformation_ColIndex_CostCenterID = 6;
        const int pconst_grdBudgetVsActualInformation_ColIndex_CostCenterCode = 7;
        const int pconst_grdBudgetVsActualInformation_ColIndex_CostCenter = 8;
        const int pconst_grdBudgetVsActualInformation_ColIndex_BudgetAmount = 9;
        const int pconst_grdBudgetVsActualInformation_ColIndex_CurrencyID = 10;
        const int pconst_grdBudgetVsActualInformation_ColIndex_AccountGroupID = 11;
        const int pconst_grdBudgetVsActualInformation_ColIndex_Remark = 12;        
        const int pconst_grdBudgetVsActualInformation_ColIndex_Createdby = 13;
        const int pconst_grdBudgetVsActualInformation_ColIndex_CreationDate = 14;
        const int pconst_grdBudgetVsActualInformation_ColIndex_ModifyBy = 15;
        const int pconst_grdBudgetVsActualInformation_ColIndex_ModificationDate = 16;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                //rqfvCode.ErrorMessage = (Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvDescription.ErrorMessage = (Session["FI_MA_MBudgetDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["FI_MChartOfAccount_DataSet"] == null ? null : (Session["FI_MChartOfAccount_DataSet"] as DataSet).Tables[pconstDataSet_Table_ChartOfAccounts]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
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
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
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
                ViewState["BudgetDefinationID"] = (Session["FI_MChartOfAccount_DataSet"] as DataSet).Tables[pconstDataSet_Table_ChartOfAccounts].Rows[pvarDataSet_RowCounter]["BudgetDefinationID"].ToString();
                ////txtCode.Text = (Session["FI_MChartOfAccount_DataSet"] as DataSet).Tables[pconstDataSet_Table_ChartOfAccounts].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                ////txtDescription.Text = (Session["FI_MChartOfAccount_DataSet"] as DataSet).Tables[pconstDataSet_Table_ChartOfAccounts].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                //*** Screen wise changes

                lblCreatedBy.Text = (Session["FI_MChartOfAccount_DataSet"] as DataSet).Tables[pconstDataSet_Table_ChartOfAccounts].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (Session["FI_MChartOfAccount_DataSet"] as DataSet).Tables[pconstDataSet_Table_ChartOfAccounts].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (Session["FI_MChartOfAccount_DataSet"] as DataSet).Tables[pconstDataSet_Table_ChartOfAccounts].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (Session["FI_MChartOfAccount_DataSet"] as DataSet).Tables[pconstDataSet_Table_ChartOfAccounts].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["FI_MChartOfAccount_DataSet"] as DataSet).Tables[pconstDataSet_Table_ChartOfAccounts].Rows.Count.ToString();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount)] = null;
                Set_MultiLanguage_Attribute();

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.

                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount)] as DataSet);
            if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount), Convert.ToInt32(ViewState["BudgetDefinationID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount)] = SQL_MyDataSet_MultiLanguage_Information;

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
                Sql_MyDataSet = (DataSet)Session["FI_MChartOfAccount_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    //Sql_MyDataSet.Tables[pconstDataSet_Table_ChartOfAccounts].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                //Sql_MyDataSet.Tables[pconstDataSet_Table_ChartOfAccounts].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["FI_MChartOfAccount_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_ChartOfAccounts].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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
                //*** Screen wise changes
                //////txtCode.Text = "";
                //////txtDescription.Text = "";

                Session["FI_MChartOfAccount_DataAdapter"] = null;
                Session["FI_MChartOfAccount_DataSet"] = null;
                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                ViewState["BudgetDefinationID"] = 0;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount)] = null;
                Set_Atribute_For_Search_Component_And_Link_Window();
                Set_MultiLanguage_Attribute();
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                   // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                   // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion


        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varRequestID, int varReferenceID, bool varFromClearScreen)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdBudgetVsActualInformation);
                if (Search_Detail_Information(varRequestID, varReferenceID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdBudgetVsActualInformation.DataSource = (DataSet)Session["FI_MA_MBudgetDefination_Detail_DataSet"];
                    grdBudgetVsActualInformation.VirtualItemCount = (Session["FI_MA_MBudgetDefination_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;

                    grdBudgetVsActualInformation.CurrentPageIndex = 0;
                    grdBudgetVsActualInformation.DataBind();
                }
            }
            catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                   //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varRequestID, int varReferenceID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromClearScreen == true && varRequestID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdBudgetVsActualInformation);
                    Session["FI_MA_MBudgetDefination_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_MA_MBudgetDefination_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromClearScreen == false && varRequestID == 0)
                {
                    (Session["FI_MA_MBudgetDefination_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    Session["FI_MA_MBudgetDefination_Detail_DataSet_Original"] = (Session["FI_MA_MBudgetDefination_Detail_DataSet"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    //SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TRequest_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequest, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.RoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, varReferenceID, varRequestID);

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


        protected void txtYearcode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtYearcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtYearcode.ID, out My_DataRow);
            hdfYearID.Value = My_DataRow["ID"].ToString();
            txtYearcode.Text = My_DataRow["Code"].ToString();
            txtYear.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPeriod);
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

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_MA_MBudgetDefination_Detail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail_DataSet].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail_DataSet].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdBudgetVsActualInformation_Delete] = false;
                                DataSet_Row[pconst_grdBudgetVsActualInformation_BudgetDefinationID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail_DataSet].Rows.Add(DataSet_Row);

                                Session["FI_MA_MBudgetDefination_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdBudgetVsActualInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail_DataSet].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdBudgetVsActualInformation_Edit] = true;
                                Session["FI_MA_MBudgetDefination_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdBudgetVsActualInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_MA_MBudgetDefination_Detail_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdBudgetVsActualInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdBudgetVsActualInformation_Delete]);
                    Session["FI_MA_MBudgetDefination_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            //try
            //{
            //    if (varColumnUniqueName == pconst_grdBudgetVsActualInformation_ItemID)
            //    {
            //        ajxmngr.Alert((Session["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
            //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdBudgetVsActualInformation, varItemIndex, pconst_grdBudgetVsActualInformation_ItemCode);
            //    }
            //    if (varColumnUniqueName == pconst_grdBudgetVsActualInformation_ItemComp)
            //    {
            //        ajxmngr.Alert((Session["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
            //        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
            //        {
            //            BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdBudgetVsActualInformation, varItemIndex, pconst_grdBudgetVsActualInformation_Item1);
            //        }
            //        else
            //        {
            //            BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdBudgetVsActualInformation, varItemIndex, pconst_grdBudgetVsActualInformation_ItemComp);
            //        }
            //    }
            //    if (varColumnUniqueName == pconst_grdBudgetVsActualInformation_ItemTypeID)
            //    {
            //        ajxmngr.Alert((Session["MM_TRequest_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
            //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdBudgetVsActualInformation, varItemIndex, pconst_grdBudgetVsActualInformation_ItemTypeID);
            //    }
            //}
            //catch
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            //}
        }


        protected void grdBudgetVsActualInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            if (grdBudgetVsActualInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex].Edit == true)
            {
                ViewState["CheckListUserDefineTypeID"] = (grdBudgetVsActualInformation.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdBudgetVsActualInformation_AccountID].Controls[0] as RadNumericTextBox).Text;
            }
            else
            {
                ViewState["CheckListUserDefineTypeID"] = grdBudgetVsActualInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdBudgetVsActualInformation_AccountID].Text;
            }


            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdBudgetVsActualInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdBudgetVsActualInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdBudgetVsActualInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;

                }
                ViewState["EmployeeSeprationDetail_Edit_Row"] = true;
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
        protected void Set_MultiLanguage_Attribute()
        {
            btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount) + ",'" + ViewState["BudgetDefinationID"].ToString() + "',0,0,true,0)");
        }

        protected void FillCombo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbPeriod, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_month, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MA_MBudgetDefination), objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_mcompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.RoleTypeID,objLogin_Information.LoginCompanyID, objLogin_Information.LoginLanguageID,true);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid,true);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbAccountgroup, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.FI_MA_MBudgetDefination, objLogin_Information.LoginCompanyChartOfAccountID, false,true);
        }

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

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    
                    {
                        //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMBudgetVsActuals);
                    }

                    ViewState["BudgetDefinationID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    Set_Atribute_For_Search_Component_And_Link_Window();


                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["BudgetDefinationID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), true);
                    //Grid New Code

                    //multilanguage
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdBudgetVsActualInformation, null);

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_Remark].Visible = true;
                    }
                    else
                    {
                        //grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_Remark1].Visible = false;
                    }
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdBudgetVsActualInformation, null);
                    FillCombo();
                    Set_Operation_Button();
                    Set_MultiLanguage_Attribute();

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            //rqfvCode.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }

                    Set_Validator_Error_Message();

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
                    objLogin_Information = null;
                }
            }
        }

        #region Operation Button Events

        protected void btnSave_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            //string varChartofaccountCode;
            int varError_Number = 0;

            if (Page.IsValid)
            {
                try
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {

                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["FI_MChartOfAccount_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            //varError_Number = objWS_Account.FI_MChartOfAccount_Update(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["BudgetDefinationID"]), txtCode.Text.Trim(), txtDescription.Text.Trim(), objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount)] as DataSet).Copy()));

                            Sql_MyDataSet = null;
                            
                            if (varError_Number == 0)
                            {                                
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString());
                                }                                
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
                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            //varError_Number = objWS_Account.FI_MChartOfAccount_Insert(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount)] as DataSet)), out varChartofaccountCode);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() ;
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
                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                   
                    // //$$$ If Screen is in edit mode
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        ajxmngr.Alert(ex.Message);
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    //$$$ If Screen is in insert mode
                    else
                    {
                        ajxmngr.Alert(ex.Message);
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_Account = null;
                }
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                //*** Screen wise changes for parameter
                //Search_Component
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    //SearchResult = objWS_Account.FI_MChartOfAccount_Search(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, Convert.ToByte(objLogin_Information.OrganizationLanguageID), Convert.ToByte(objLogin_Information.LoginLanguageID), "", "", false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    //SearchResult = objWS_Account.FI_MChartOfAccount_Search(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", "", false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                ////if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                ////{
                ////    Session["FI_MChartOfAccount_DataSet"] = Sql_MyDataSet;
                ////    Session["FI_MChartOfAccount_DataAdapter"] = SQL_MyDataAdapter;

                ////    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                ////    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                ////    ViewState["ScreenInEditMode"] = true;

                ////    Set_Control_Value_From_DataSet();
                ////    Set_Operation_Button();

                ////    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_ChartOfAccounts].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                ////}
                //////$$$ If in search system not found record
                ////else
                ////{
                ////    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                ////    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                ////}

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
                objWS_Account = new WS_DentaSoft.WS_Account();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)Session["FI_MChartOfAccount_DataSet"];

                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_ChartOfAccounts].Rows.Count;

                    int varDeletedBudgetDefinationID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_ChartOfAccounts].Rows[pvarDataSet_RowCounter]["BudgetDefinationID"];

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet) == true)
                    {
                        //*** Screen wise changes for parameter
                        // varError_Number = objWS_Account.FI_MChartOfAccount_Delete(varDeletedBudgetDefinationID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["FI_MChartOfAccount_DataSet"] = Sql_MyDataSet;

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
                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                }
                catch (Exception ex)
                {
                    Sql_MyDataSet.RejectChanges();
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

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_MChartOfAccount_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_ChartOfAccounts].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_MChartOfAccount_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_ChartOfAccounts].Rows.Count)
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
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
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

        #endregion

        #region Navigation Button Events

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
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_MChartOfAccount_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_ChartOfAccounts].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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

        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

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

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfYearID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPeriod);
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

        
        protected void grdBudgetVsActualInformation_ItemCommand(object source, GridCommandEventArgs e)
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
                    //BL_Common.Grid_Common_Function.Set_Serial_Number((Session["FI_MA_MBudgetDefination_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail_DataSet], pconst_grdBudgetVsActualInformation_Edit, pconst_grdBudgetVsActualInformation_Delete, pconst_grdBudgetVsActualInformation_SerialNo);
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
                    if ((grdBudgetVsActualInformation.EditItems.Count != 0) || (grdBudgetVsActualInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        protected void grdBudgetVsActualInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    Session["grdBudgetVsActualInformation_Row"] = e;

                    ((e.Item as GridEditableItem)[pconst_grdBudgetVsActualInformation_AccountCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdBudgetVsActualInformation_AccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtAccount_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdBudgetVsActualInformation_AccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdBudgetVsActualInformation_AccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdBudgetVsActualInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdBudgetVsActualInformation_CostCenterCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdBudgetVsActualInformation_CostCenterCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCostCenterCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenterGroup, ((e.Item as GridEditableItem)[pconst_grdBudgetVsActualInformation_CostCenterCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdBudgetVsActualInformation_CostCenterCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdBudgetVsActualInformation.ID);                    

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdBudgetVsActualInformation_Account].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdBudgetVsActualInformation_Account].Controls[0] as TextBox).TextChanged += new EventHandler(txtAccount_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequest, ((e.Item as GridEditableItem)[pconst_grdBudgetVsActualInformation_AccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdBudgetVsActualInformation_AccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdBudgetVsActualInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdBudgetVsActualInformation_CostCenter].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdBudgetVsActualInformation_CostCenter].Controls[0] as TextBox).TextChanged += new EventHandler(txtCostCenterCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequest, ((e.Item as GridEditableItem)[pconst_grdBudgetVsActualInformation_CostCenterCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdBudgetVsActualInformation_CostCenterCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdBudgetVsActualInformation.ID);                    
                }
            }
        }

        protected void txtAccount_TextChanged(object sender, EventArgs e)
        {

        }

        protected void txtCostCenterCode_TextChanged(object sender, EventArgs e)
        {
            
        }

        protected void grdBudgetVsActualInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdBudgetVsActualInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdBudgetVsActualInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdBudgetVsActualInformation);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                int varModuleDetailID; //varModuleReferenceID, varClassManagementID;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdBudgetVsActualInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdBudgetVsActualInformation_AccountCode].Controls[0] as TextBox), (item[pconst_grdBudgetVsActualInformation_Remark].Controls[0] as TextBox));

                }
                else
                {
                    //BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdBudgetVsActualInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdBudgetVsActualInformation_Account].Controls[0] as TextBox), (item[pconst_grdBudgetVsActualInformation_Remark1].Controls[0] as TextBox));
                }

                //(item[pconst_grdBudgetVsActualInformation_UOMCode].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdBudgetVsActualInformation_UOMCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdBudgetVsActualInformation_UOM].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdBudgetVsActualInformation_UOM].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdBudgetVsActualInformation_RequestQuantity].Controls[0] as RadNumericTextBox).MinValue = -922337203685477.5808;
                //(item[pconst_grdBudgetVsActualInformation_RequestQuantity].Controls[0] as RadNumericTextBox).MaxValue = 922337203685477.5807;
                //(item[pconst_grdBudgetVsActualInformation_ItemTypeID].Controls[0] as RadComboBox).SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC).ToString();

                //(item[pconst_grdBudgetVsActualInformation_Rate].Controls[0] as RadNumericTextBox).MinValue = -922337203685477.5808;

                //(item[pconst_grdBudgetVsActualInformation_Rate].Controls[0] as RadNumericTextBox).MaxValue = 922337203685477.5807;


                //ViewState["pconst_grdBudgetVsActualInformation_DetailSerialNo"] = grdBudgetVsActualInformation.Items.Count + 1;
                varModuleDetailID = Convert.ToInt32((item[pconst_grdBudgetVsActualInformation_BudgetDefinationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdBudgetVsActualInformation_BudgetDefinationID].Controls[0] as RadNumericTextBox).Text);
                //varModuleReferenceID = Convert.ToInt32((item[pconst_grdBudgetVsActualInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdBudgetVsActualInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text);

                //grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_ItemID].UniqueName = pconst_grdBudgetVsActualInformation_ItemID;
                //grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_Item].UniqueName = pconst_grdBudgetVsActualInformation_Item;

                //if ((item[pconst_grdBudgetVsActualInformation_ItemTypeID].Controls[0] as RadComboBox).SelectedValue != "" && (item[pconst_grdBudgetVsActualInformation_ItemTypeID].Controls[0] as RadComboBox).SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType.ToString())
                //{
                //    if (Convert.ToByte((item[pconst_grdBudgetVsActualInformation_ItemTypeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC))
                //    {
                //        //string txtModuleID, txtModuleReferenceID;
                //        //txtModuleID = (item[pconst_grdBudgetVsActualInformation_RequestDetailID].Controls[0] as RadNumericTextBox).Text;
                //        //txtModuleReferenceID = (item[pconst_grdBudgetVsActualInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text;
                //        (item[pconst_grdBudgetVsActualInformation_ItemTypeID].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.ADHOC).ToString();
                //        grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_ItemID].UniqueName = pconst_grdBudgetVsActualInformation_ItemID;
                //        grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_Item].UniqueName = pconst_grdBudgetVsActualInformation_Item;

                //        (item[pconst_grdBudgetVsActualInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                //        (item[pconst_grdBudgetVsActualInformation_Item].Controls[0] as TextBox).ReadOnly = false;
                //        (item[pconst_grdBudgetVsActualInformation_Item].Controls[0] as TextBox).Text = "";
                //        grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_ItemCode].HeaderStyle.Font.Bold = false;
                //        grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_Item].HeaderStyle.Font.Bold = true;
                //        grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_ItemCode].HeaderStyle.Font.Bold = false;
                //        grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_Item].HeaderStyle.Font.Italic = false;
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdBudgetVsActualInformation_Item].Controls[0] as TextBox));
                //        //(item[pconst_grdBudgetVsActualInformation_ItemCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdBudgetVsActualInformation_ItemCode].Controls[0] as TextBox));
                //    }
                //    else if (Convert.ToByte((item[pconst_grdBudgetVsActualInformation_ItemTypeID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular))
                //    {
                //        (item[pconst_grdBudgetVsActualInformation_ItemTypeID].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_mm_Itemtype.Regular).ToString();

                //        grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_ItemID].UniqueName = pconst_grdBudgetVsActualInformation_ItemIDComp;
                //        grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_Item].UniqueName = pconst_grdBudgetVsActualInformation_ItemComp;
                //        (item[pconst_grdBudgetVsActualInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";

                //        (item[pconst_grdBudgetVsActualInformation_ItemCode].Controls[0] as TextBox).Text = "";
                //        (item[pconst_grdBudgetVsActualInformation_ItemComp].Controls[0] as TextBox).Text = "";
                //        (item[pconst_grdBudgetVsActualInformation_ItemIDComp].Controls[0] as RadNumericTextBox).Text = "";

                //        (item[pconst_grdBudgetVsActualInformation_ItemCode].Controls[0] as TextBox).ReadOnly = true;
                //        (item[pconst_grdBudgetVsActualInformation_ItemComp].Controls[0] as TextBox).ReadOnly = false;
                //        (item[pconst_grdBudgetVsActualInformation_ItemComp].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                //        grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_ItemCode].HeaderStyle.Font.Bold = false;
                //        grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_Item].HeaderStyle.Font.Bold = true;
                //        grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_Item].HeaderStyle.Font.Italic = false;
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdBudgetVsActualInformation_ItemComp].Controls[0] as TextBox));
                //    }
                //}
                //(item[pconst_grdBudgetVsActualInformation_ItemCode].Controls[0] as TextBox).ReadOnly = false;
                //(item[pconst_grdBudgetVsActualInformation_Item].Controls[0] as TextBox).ReadOnly = true;

                //grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_ItemID].UniqueName = pconst_grdBudgetVsActualInformation_ItemID;
                //grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_Item].UniqueName = pconst_grdBudgetVsActualInformation_Item;

                //grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_ItemCode].HeaderStyle.Font.Bold = true;
                //grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_Item].HeaderStyle.Font.Bold = false;
                //grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_ItemCode].HeaderStyle.Font.Bold = true;
                //grdBudgetVsActualInformation.Columns[pconst_grdBudgetVsActualInformation_ColIndex_Item].HeaderStyle.Font.Italic = true;

            }            


            if (e.Item is GridCommandItem)
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    //hdfFixedColumnText1.Value = pconst_grdBudgetVsActualInformation_ItemCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
                else
                {
                    //hdfFixedColumnText1.Value = pconst_grdBudgetVsActualInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
            }
        }

        protected void grdBudgetVsActualInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdBudgetVsActualInformation.DataSource = (DataSet)Session["FI_MA_MBudgetDefination_Detail_DataSet"];
            }
        }
        
        protected void grdBudgetVsActualInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdBudgetVsActualInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdBudgetVsActualInformation, (Session["FI_MA_MBudgetDefination_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_MA_MBudgetDefination_Detail_DataSet], pconst_grdBudgetVsActualInformation_Edit, pconst_grdBudgetVsActualInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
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
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdBudgetVsActualInformation_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdBudgetVsActualInformation_AccountCode.ToString()))
                        {
                            txtAccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdBudgetVsActualInformation_AccountCode].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdBudgetVsActualInformation_Account.ToString()))
                        {
                            txtAccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdBudgetVsActualInformation_Account].Controls[0] as TextBox), e);
                        }
                    }

                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdBudgetVsActualInformation_Row"];

                    if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdBudgetVsActualInformation_CostCenterCode.ToString()))
                    {
                        txtCostCenterCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdBudgetVsActualInformation_CostCenterCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdBudgetVsActualInformation_CostCenter.ToString()))
                        {
                            txtCostCenterCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdBudgetVsActualInformation_CostCenter].Controls[0] as TextBox), e);
                        }
                    }
                }
            }
        }

        protected void cmbAmendmentno_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {

        }
        

    }
}
