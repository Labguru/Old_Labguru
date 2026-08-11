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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MCustomer_AccountInformation : System.Web.UI.Page
    {
        //test

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomer_AccountInformation = 0;


        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_Admin objWS_Admin;
        int pvarDataSet_RowCounter;

        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdCustomerAccountInformation_Edit = "Edit";
        const string pconst_grdCustomerAccountInformation_Delete = "Delete";
        const string pconst_grdCustomerAccountInformation_AccountInformationID = "AccountInformationID";
        const string pconst_grdCustomerAccountInformation_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdCustomerAccountInformation_OUCode = "OUCode#";
        const string pconst_grdCustomerAccountInformation_OU = "OU";
        const string pconst_grdCustomerAccountInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID";
        const string pconst_grdCustomerAccountInformation_GLCode = "GLCode#";
        const string pconst_grdCustomerAccountInformation_GeneralLedger = "GeneralLedger";
        const string pconst_grdCustomerAccountInformation_Remark = "Remark";
        const string pconst_grdCustomerAccountInformation_Createdby = "Createdby";
        const string pconst_grdCustomerAccountInformation_CreationDate = "CreationDate";
        const string pconst_grdCustomerAccountInformation_ModifyBy = "ModifyBy";
        const string pconst_grdCustomerAccountInformation_ModificationDate = "ModificationDate";




        const int pconst_grdCustomerAccountInformation_ColIndex_Edit = 0;
        const int pconst_grdCustomerAccountInformation_ColIndex_Delete = 1;
        const int pconst_grdCustomerAccountInformation_ColIndex_AccountInformationID = 2;
        const int pconst_grdCustomerAccountInformation_ColIndex_OrganizationUnitID = 3;
        const int pconst_grdCustomerAccountInformation_ColIndex_OUCode = 4;
        const int pconst_grdCustomerAccountInformation_ColIndex_OU = 5;
        const int pconst_grdCustomerAccountInformation_ColIndex_GeneralLedgerAccountID = 6;
        const int pconst_grdCustomerAccountInformation_ColIndex_GLCode = 7;
        const int pconst_grdCustomerAccountInformation_ColIndex_GeneralLedger = 8;
        const int pconst_grdCustomerAccountInformation_ColIndex_Remark = 9;
        const int pconst_grdCustomerAccountInformation_ColIndex_CreatedBy = 10;
        const int pconst_grdCustomerAccountInformation_ColIndex_CreationDate = 11;
        const int pconst_grdCustomerAccountInformation_ColIndex_ModifyBy = 12;
        const int pconst_grdCustomerAccountInformation_ColIndex_ModificationDate = 13;
   
  




        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCompany.ErrorMessage = (ViewState["PP_MCustomer_AccountInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvCustomer.ErrorMessage = (ViewState["PP_MCustomer_AccountInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvGeneralLedgerAccount.ErrorMessage = (ViewState["PP_MCustomer_AccountInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MCustomer_AccountInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MCustomer_AccountInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                throw ex;
            }
        }

        #endregion

        #region SearchDetailInformation

        protected void SearchDetailInformation(int varCompanyID, int varCustomerID)
        {

            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                //*** Screen wise changes for parameter
                SearchResult = objWS_ProductionPlanning.PP_MCustomer_AccountInformation_Search(
                    BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Account_Information,
                    objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID,
                    varCustomerID,
                    varCompanyID, out Sql_MyDataSet,
                    out SQL_MyDataAdapter);


                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PP_MCustomer_AccountInformation_DataSet"] = Sql_MyDataSet;
                    Session["PP_MCustomer_AccountInformation_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ViewState["ScreenInEditMode"] = false;
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }

        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                //ViewState["Customer_AccountInformationID"] = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["CustomerAccountInformationID"].ToString();
                //ViewState["ReferenceID"] = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();




                hdfCompanyID.Value = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCompanyCode.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompany.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["Company"].ToString();
                hdfChartOfAccountID.Value = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["ChartOfAccountID"].ToString();

                hdfCustomerID.Value = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                txtCustomer.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["Customer"].ToString();

                hdfGeneralLedgerAccountID.Value = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"].ToString();
                txtGeneralLedgerAccountCode.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountCode"].ToString();
                txtGeneralLedgerAccount.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccount"].ToString();

                txtReferenceCode.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["ReferenceCode"].ToString();

                hdfCreditProfileID.Value = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["CreditProfileID"].ToString();
                txtCreditProfileCode.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["CreditProfileCode"].ToString();
                txtCreditProfile.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["CreditProfile"].ToString();

                chkExternalBlock.Checked = Convert.ToBoolean((ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["ExternalBlock"]);
                chkOrderBlock.Checked = Convert.ToBoolean((ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["OrderBlock"]);
                chkDeliveryBlock.Checked = Convert.ToBoolean((ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["DeliveryBlock"]);
                chkBillingBlock.Checked = Convert.ToBoolean((ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["BillingBlock"]);
                chkSalesSupport.Checked = Convert.ToBoolean((ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["BlockSalesSupport"]);

                txtCurrent.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["CurrentOutstanding"]
.ToString();
                txtPhase1.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["Phase1Outstanding"]
.ToString();
                txtPhase2.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["Phase2Outstanding"]
.ToString();
                txtPhase3.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["Phase3Outstanding"]
.ToString();
                txtPhase4.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["Phase4Outstanding"]
.ToString();
                txtPhase5.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["Phase5Outstanding"]
.ToString();
                txtPhase6.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["Phase6Outstanding"]
.ToString();
                txtPhase7.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["Phase7Outstanding"]
.ToString();
                lblCreatedBy.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (ViewState["PP_MCustomer_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                //lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                Sql_MyDataSet = (DataSet)ViewState["PP_MCustomer_AccountInformation_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["CompanyCode"] = txtCompanyCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["Company"] = txtCompany.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["CompanyID"] = Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["ChartOfAccountID"] = Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value);

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomer.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["CustomerID"] = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountCode"] = txtGeneralLedgerAccountCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccount"] = txtGeneralLedgerAccount.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"] = Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value);

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["ReferenceCode"] = txtReferenceCode.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["CreditProfileCode"] = txtCreditProfileCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["CreditProfile"] = txtCreditProfile.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["CreditProfileID"] = Convert.ToInt32(hdfCreditProfileID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCreditProfileID.Value);

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["ExternalBlock"] = chkExternalBlock.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["OrderBlock"] = chkOrderBlock.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["DeliveryBlock"] = chkDeliveryBlock.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["BillingBlock"] = chkBillingBlock.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["BlockSalesSupport"] = chkSalesSupport.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["CurrentOutstanding"] = txtCurrent.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["Phase1Outstanding"] = txtPhase1.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["Phase2Outstanding"] = txtPhase2.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["Phase3Outstanding"] = txtPhase3.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["Phase4Outstanding"] = txtPhase4.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["Phase5Outstanding"] = txtPhase5.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["Phase6Outstanding"] = txtPhase6.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["Phase7Outstanding"] = txtPhase7.Text.Trim();

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["PP_MCustomer_AccountInformation_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                ajxmngr.Alert(ex.Message);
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                ajxmngr.Alert(ex.Message);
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
                //txtCompany.Text = "";
                //txtCompanyCode.Text = "";
                //hdfCompanyID.Value = "";
                //hdfChartOfAccountID.Value = "";

                //txtCustomerCode.Text = "";
                //txtCustomer.Text = "";
                //hdfCustomerID.Value = "";

                txtGeneralLedgerAccountCode.Text = "";
                txtGeneralLedgerAccount.Text = "";
                hdfGeneralLedgerAccountID.Value = "";

                txtReferenceCode.Text = "";

                txtCreditProfileCode.Text = "";
                txtCreditProfile.Text = "";
                hdfCreditProfileID.Value = "";

                chkExternalBlock.Checked = false;
                chkDeliveryBlock.Checked = false;
                chkOrderBlock.Checked = false;
                chkSalesSupport.Checked = false;
                chkBillingBlock.Checked = false;

                txtCurrent.Text = "";
                txtPhase1.Text = "";
                txtPhase2.Text = "";
                txtPhase3.Text = "";
                txtPhase4.Text = "";
                txtPhase5.Text = "";
                txtPhase6.Text = "";
                txtPhase7.Text = "";

                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_MCustomer_AccountInformation_DataAdapter"] = null;
                ViewState["PP_MCustomer_AccountInformation_DataSet"] = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                ajxmngr.Alert(ex.Message);
            }
            finally
            {

            }
        }

        #endregion

        #region Clear_GeneralLedgerAccount
        protected void Clear_GeneralLedgerAccount()
        {
            hdfGeneralLedgerAccountID.Value = "";
            txtGeneralLedgerAccountCode.Text = "";
            txtGeneralLedgerAccount.Text = "";
            chkBillingBlock.Checked = false;
            chkDeliveryBlock.Checked = false;
            chkOrderBlock.Checked = false;
            chkSalesSupport.Checked = false;
        }
        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window   //Search_Component
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompany.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCreditProfile, txtCreditProfileCode, txtCreditProfileCode.ID, imgbtnCreditProfile.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtGeneralLedgerAccountCode, txtGeneralLedgerAccountCode.ID, imgbtnGeneralLedgerAccount.ID, "", 0, "");

            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Account_Information, hlnkHelp);
        }
        #endregion

        #region Get Company based on Customer
        protected void Get_Company_based_on_Customer(int varCustomerID)
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet SQL_CompanyDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //SQL_CompanyDataSet = objWS_Admin.Admin_Company_Information_Detail(objLogin_Information.OrganizationLanguageID, varCustomerID, false, false);

            SQL_CompanyDataSet = objWS_Admin.Admin_MCompany_Customer_Search(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, varCustomerID, 0, "", out SQL_MyDataAdapter,
                objLogin_Information.LoginCompanyID);
            if (SQL_CompanyDataSet != null)
            {
                if (SQL_CompanyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows.Count == 1)
                {
                    hdfCompanyID.Value = SQL_CompanyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[0]["CompanyID"].ToString();
                    txtCompanyCode.Text = SQL_CompanyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[0]["CompanyCode"].ToString();
                    txtCompany.Text = SQL_CompanyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[0]["Company"].ToString();
                    hdfChartOfAccountID.Value = SQL_CompanyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[0]["ChartOfAccountID"].ToString();
                }
                else if(SQL_CompanyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows.Count == 0)
                {
                    hdfCompanyID.Value = "";
                    txtCompanyCode.Text = "";
                    txtCompany.Text = "";
                    hdfChartOfAccountID.Value = "";
                    ajxmngr.Alert("Availability rule not mapped for login company");
                }
                else
                {
                    hdfCompanyID.Value = "";
                    txtCompanyCode.Text = "";
                    txtCompany.Text = "";
                    hdfChartOfAccountID.Value = "";
                }
            }
            else
            {

                hdfCompanyID.Value = "";
                txtCompanyCode.Text = "";
                txtCompany.Text = "";
                hdfChartOfAccountID.Value = "";
                ajxmngr.Alert("Availability rule not mapped for login company");
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                hdfCustomerID.Value = Request.QueryString["ModuleID"];
                txtCustomerCode.Text = Request.QueryString["Code"].ToString();
                txtCustomer.Text = Request.QueryString["Description"].ToString();
                ViewState["Edit_Delete_Column"] = true;

                Get_Company_based_on_Customer(Convert.ToInt32(hdfCustomerID.Value));

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Account_Information, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MCustomer_AccountInformation_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["Customer_AccountInformationID"] = 0;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                    {
                        SearchDetailInformation(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                    }

                    txtCustomerCode.Enabled = false;
                    imgbtnCustomer.Enabled = false;
                    txtCustomer.Enabled = false;
                    txtCompanyCode.Enabled = false;
                    imgbtnCompany.Enabled = false;
                    txtCompany.Enabled = false;
                    SetGrid();

                  
                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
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
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();


                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["PP_MCustomer_AccountInformation_DataSet"];


                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows.Count;

                    int varDeletedCustomerID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows[pvarDataSet_RowCounter]["CustomerID"];

                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        varError_Number = objWS_ProductionPlanning.PP_MCustomer_AccountInformation_Delete(varDeletedCustomerID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value));

                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["PP_MCustomer_AccountInformation_DataSet"] = Sql_MyDataSet;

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
                                //Set_Navigate_Button();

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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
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
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MCustomer_AccountInformation_DataAdapter"];

                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PP_MCustomer_AccountInformation_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_AccountInformation].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        //Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        ViewState["ScreenInEditMode"] = false;
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }

        }

        #region Text Change

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                Clear_GeneralLedgerAccount();
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany_QuickSearch, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, txtCompanyCode.Text.Trim(),0);
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany_QuickSearch, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, (hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCompanyCode.Text.Trim());

                hdfCompanyID.Value = My_DataRow["ID"].ToString();
                txtCompanyCode.Text = My_DataRow["Code"].ToString();
                txtCompany.Text = My_DataRow["Description"].ToString();
                hdfChartOfAccountID.Value = My_DataRow["ChartOfAccountID"].ToString();

                if (My_DataRow["Description"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
                else
                {
                    ViewState["Search_From_TextChange"] = true;
                    SearchDetailInformation(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                }
                ViewState["ImageButtonClicked"] = false;

            }
            catch
            {
                hdfCompanyID.Value = "";
                ViewState["CompanyID"] = 0;
                txtCompany.Text = "";
                txtCompany.Text = "";
                hdfChartOfAccountID.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
        }

        protected void txtCreditProfileCode_TextChanged(object sender, EventArgs e)
        {
            try
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCreditProfile, txtCreditProfileCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCreditProfileCode.ID, out My_DataRow);
                hdfCreditProfileID.Value = My_DataRow["ID"].ToString();
                txtCreditProfileCode.Text = My_DataRow["Code"].ToString();
                txtCreditProfile.Text = My_DataRow["Description"].ToString();

                if (My_DataRow["Description"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditProfileCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            catch
            {
                hdfCreditProfileID.Value = "";
                txtCreditProfileCode.Text = "";
                txtCreditProfile.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditProfileCode);
            }
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            try
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow);
                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomer.Text = My_DataRow["Description"].ToString();

                if (My_DataRow["Description"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            catch
            {
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void txtGeneralLedgerAccountCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                DataRow My_DataRow;
                int varChartOfAccountID = Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, txtGeneralLedgerAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGeneralLedgerAccountCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, (hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtGeneralLedgerAccountCode.Text.ToString(), varChartOfAccountID, 0, true, BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.ASSET, 0, 0);
                hdfGeneralLedgerAccountID.Value = My_DataRow["ID"].ToString();
                txtGeneralLedgerAccountCode.Text = My_DataRow["Code"].ToString();
                txtGeneralLedgerAccount.Text = My_DataRow["Description"].ToString();

                if (My_DataRow["Description"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkOrderBlock);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            catch
            {
                hdfGeneralLedgerAccountID.Value = "";
                txtGeneralLedgerAccountCode.Text = "";
                txtGeneralLedgerAccount.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
            }

        }


        #endregion

        #region Component Search => Image buttons
        protected void imgbtnCompany_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomer_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnGeneralLedgerAccount_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGeneralLedgerAccountCode_TextChanged(sender, e);
        }

        protected void imgbtnCreditProfile_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCreditProfileCode_TextChanged(sender, e);
        }
        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Account_Information);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanyCode);
                                            varControlArrayList.Add(txtCompany);
                                            varControlArrayList.Add(hdfChartOfAccountID);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if ((hdfCompanyID.Value != "") && (hdfCustomerID.Value != ""))
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                SearchDetailInformation(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                            }
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomer);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfCustomerID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCreditProfile:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCreditProfileCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCreditProfileID);
                                            varControlArrayList.Add(txtCreditProfileCode);
                                            varControlArrayList.Add(txtCreditProfile);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfCreditProfileID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditProfileCode);
                                            }
                                        }

                                    }
                                    break;

                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtGeneralLedgerAccountCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfGeneralLedgerAccountID);
                                //            varControlArrayList.Add(txtGeneralLedgerAccountCode);
                                //            varControlArrayList.Add(txtGeneralLedgerAccount);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            if (hdfGeneralLedgerAccountID.Value != "")
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkOrderBlock);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                                //            }
                                //        }
                                //    }
                                //    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdCustomerAccountInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCustomerAccountInformation_Row"];


                                                if (varSearchComponent[2].ToString() == pconst_grdCustomerAccountInformation_GLCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerAccountInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerAccountInformation_GLCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerAccountInformation_GeneralLedger].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSoftwareSubComponentID.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdCustomerAccountInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerAccountInformation_GLCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                       BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerAccountInformation_Remark].Controls[0] as RadDatePicker));
                                                    }
                                                }

                                             

                                            }

                                           
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdCustomerAccountInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCustomerAccountInformation_Row"];

                                                if (varSearchComponent[2].ToString() == pconst_grdCustomerAccountInformation_OUCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerAccountInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerAccountInformation_OUCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerAccountInformation_OU].Controls[0] as TextBox);
                                                    //  BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[1]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList,
                                                        (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0],
                                                        BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    hdfSoftwareSubComponentID.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdCustomerAccountInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                         BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerAccountInformation_OUCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                          BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerAccountInformation_GLCode].Controls[0] as RadDatePicker));
                                                    }
                                                }




                                            }


                                        }

                                    }
                                    break;




                            }

                            Session["grdCustomerAccountInformation"] = null;
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }



        private void SetGrid()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Search_Detail_Information_CustomerAccountInformation(
                Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 
                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 
                objLogin_Information.LoginOrganizationUnitID);

            

            if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables.Count > 0)
            {

                ViewState["CustomerAccountInformation_DataSet"] = SQL_MyDataSet_Detail_Information;
                ViewState["CustomerAccountInformation_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                grdCustomerAccountInformation.DataSource = (DataSet)ViewState["CustomerAccountInformation_DataSet"];
                grdCustomerAccountInformation.DataBind();
            }
            else
            {
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCustomerAccountInformation);
                ViewState["CustomerAccountInformation_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                grdCustomerAccountInformation.DataSource = SQL_MyDataSet_Detail_Information;
                grdCustomerAccountInformation.DataBind();

            }

            btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    int varError = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        varError = objWS_ProductionPlanning.Save_Detail_Information_CustomerAccountInformation(Session, Convert.ToInt32(hdfCustomerID.Value), Convert.ToInt32(hdfCompanyID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (ViewState["CustomerAccountInformation_DataSet"] as DataSet));
                            if (varError == 0)
                            {
                               
                                ajxmngr.Alert("Record Saved Successfully");
                                SetGrid();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                            else
                            {
                                ajxmngr.Alert("Failed !");
                            }
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                }
                else
                {
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                }
            }

        }

        //------------------------------------------------------------------grdCustomerAccountInformation  code  start----------------------------//
        protected void grdCustomerAccountInformation_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdCustomerAccountInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCustomerAccountInformation, (ViewState["CustomerAccountInformation_DataSet"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["Edit_Delete_Column"] = false;
            }
        }

        protected void grdCustomerAccountInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCustomerAccountInformation.DataSource = (ViewState["CustomerAccountInformation_DataSet"] as DataSet);
            }
        }

        protected void grdCustomerAccountInformation_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCustomerAccountInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCustomerAccountInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdCustomerAccountInformation_OU].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCustomerAccountInformation_OU].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

              
                if ((item[pconst_grdCustomerAccountInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != "" && (item[pconst_grdCustomerAccountInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != "0")
                {
                    (item[pconst_grdCustomerAccountInformation_OUCode].Controls[0] as TextBox).Enabled = true;
                    (item[pconst_grdCustomerAccountInformation_OU].Controls[0] as TextBox).Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdCustomerAccountInformation_OU].Controls[0] as TextBox));
                }

                (item[pconst_grdCustomerAccountInformation_GeneralLedger].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCustomerAccountInformation_GeneralLedger].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                if ((item[pconst_grdCustomerAccountInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "" && (item[pconst_grdCustomerAccountInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "0")
                {
                    (item[pconst_grdCustomerAccountInformation_GLCode].Controls[0] as TextBox).Enabled = true;
                    (item[pconst_grdCustomerAccountInformation_GeneralLedger].Controls[0] as TextBox).Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdCustomerAccountInformation_GeneralLedger].Controls[0] as TextBox));
                }

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCustomerAccountInformation, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdCustomerAccountInformation_OUCode].Controls[0] as TextBox), (item[pconst_grdCustomerAccountInformation_Remark].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCustomerAccountInformation, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdCustomerAccountInformation_OUCode].Controls[0] as TextBox), (item[pconst_grdCustomerAccountInformation_Remark].Controls[0] as TextBox));
                }

            }
        }

        protected void grdCustomerAccountInformation_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
        {
            //if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            //{
            //    if ((grdCustomerAccountInformation.Items[e.Item.ItemIndex][pconst_grdCustomerAccountInformation_AccountInformationID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdCustomerAccountInformation.Items[e.Item.ItemIndex][pconst_grdCustomerAccountInformation_AccountInformationID].Text != pconst_grdBlankSpace)
            //             && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
            //    {
            //        e.Canceled = true;
            //        ajxmngr.Alert("Edit/Delete Not Allowed.");
            //        return;
            //    }
            //}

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
                ViewState["CustomerAccountInformation_DataSet"] = null;
                ViewState["CustomerAccountInformation_DataSet"] = (ViewState["CustomerAccountInformation_DataSet"] as DataSet).Copy();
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
                ViewState["Edit_Delete_Column"] = true;


                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["Edit_Delete_Column"] = true;
                        grdCustomerAccountInformation.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["CustomerAccountInformation_DataSet"];
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {

                    if (grdCustomerAccountInformation.EditItems.Count != 0 || grdCustomerAccountInformation.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdCustomerAccountInformation.Rebind();
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["CustomerAccountInformation_DataSet"];
                ViewState["CustomerAccountInformation_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }

       

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["CustomerAccountInformation_DataSet"];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdCustomerAccountInformation.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdCustomerAccountInformation.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                        }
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
                                if (e.Item.OwnerGridID == grdCustomerAccountInformation.ID)
                                {
                                    DataSet_Row["Delete"] = false;
                                    DataSet_Row["Edit"] = false;
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                }
                                ViewState["CustomerAccountInformation_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdCustomerAccountInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdCustomerAccountInformation.ID)
                                {
                                    DataSet_Row["Edit"] = true;
                                }
                                ViewState["CustomerAccountInformation_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            // ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdCustomerAccountInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["CustomerAccountInformation_DataSet"];
                    if (e.Item.OwnerGridID == grdCustomerAccountInformation.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                    ViewState["CustomerAccountInformation_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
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

                if (varColumnUniqueName == pconst_grdCustomerAccountInformation_OUCode)
                {
                    ajxmngr.Alert("Please Provide OU Code.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerAccountInformation, varItemIndex, pconst_grdCustomerAccountInformation_OUCode, false);
                }
                if (varColumnUniqueName == pconst_grdCustomerAccountInformation_GLCode)
                {
                    ajxmngr.Alert("Please Provide GL Code.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomerAccountInformation, varItemIndex, pconst_grdCustomerAccountInformation_GLCode, false);

                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerAccountInformation);
            }
        }

        protected void grdCustomerAccountInformation_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdCustomerAccountInformation_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdCustomerAccountInformation_GLCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomerAccountInformation_GLCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdGLCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdCustomerAccountInformation_GLCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerAccountInformation_GLCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerAccountInformation.ID);


                ((e.Item as GridEditableItem)[pconst_grdCustomerAccountInformation_OUCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomerAccountInformation_OUCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdOUCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdCustomerAccountInformation_OUCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerAccountInformation_OUCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerAccountInformation.ID);
            }
        }


        void txtgrdOUCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerAccountInformation_OUCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, 
                2,// objLogin_Information.OrganizationLanguageID, to filter according to availability rule
                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), //  objLogin_Information.LoginLanguageID, to filter according to availability rule
                objLogin_Information.LoginCompanyID,
                objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, (sender as TextBox).Text.ToString());

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerAccountInformation_OUCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
            //0, objLogin_Information.LoginUserID, (sender as TextBox).Text.ToString());

            (varGridEditableItem[pconst_grdCustomerAccountInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdCustomerAccountInformation_OUCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdCustomerAccountInformation_OU].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdCustomerAccountInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != "")
            {
                 BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerAccountInformation_GLCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerAccountInformation_OUCode].Controls[0] as TextBox));

            }
        }


        void txtgrdGLCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            int varChartOfAccountID = Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value);
           
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, 
                (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerAccountInformation_GLCode.ToString()), out My_DataRow,
                BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, (hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                (sender as TextBox).Text.ToString(), varChartOfAccountID, 0, true, BL_Common.Common.Enum_Auto_fi_acc_ParentAccountGroup.ASSET, 0, 0);

            (varGridEditableItem[pconst_grdCustomerAccountInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdCustomerAccountInformation_GLCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdCustomerAccountInformation_GeneralLedger].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdCustomerAccountInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerAccountInformation_Remark].Controls[0] as RadDatePicker));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerAccountInformation_GLCode].Controls[0] as TextBox));

            }
        }


        //------------------------------------------------------------------grdCustomerAccountInformation  code  end----------------------------//

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
          
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCustomerAccountInformation_Row"];
         
            ViewState["ImageButtonClicked"] = true;
            string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

            if (e1 != null && varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdCustomerAccountInformation_GLCode))
            {
                txtgrdGLCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerAccountInformation_GLCode].Controls[0] as TextBox), e);
            }
            if (e1 != null && varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdCustomerAccountInformation_OUCode))
            {
                txtgrdOUCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerAccountInformation_OUCode].Controls[0] as TextBox), e);
            }

        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["CustomerAccountInformation_DataSet"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdCustomerAccountInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["CustomerAccountInformation_DataSet"] as DataSet).Tables[0], "Remark", "Delete", false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerAccountInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdCustomerAccountInformation, (ViewState["CustomerAccountInformation_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.Integer, pconst_grdCustomerAccountInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdCustomerAccountInformation_ColIndex_OrganizationUnitID) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //

             
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }



        //protected void btnSave_Click(object sender, EventArgs e)
        //{
        //    if (Page.IsValid == true)
        //    {
        //        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

        //        int varError_Number = 0;

        //        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

        //        try
        //        {
        //            //$$$ If Screen is in edit mode then update record
        //            if ((bool)ViewState["ScreenInEditMode"] == true)
        //            {
        //                DataSet Sql_MyDataSet = new DataSet();
        //                Sql_MyDataSet = (DataSet)ViewState["PP_MCustomer_AccountInformation_DataSet"];

        //                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

        //                //*** Screen wise changes for parameters
        //                varError_Number = objWS_ProductionPlanning.PP_MCustomer_AccountInformation_Update(
        //                    Convert.ToInt32(hdfCustomerID.Value),
        //                    Convert.ToInt32(hdfCompanyID.Value),
        //                    Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value),
        //                    txtReferenceCode.Text.Trim(),
        //                    Convert.ToInt32(hdfCreditProfileID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCreditProfileID.Value),
        //                    chkExternalBlock.Checked,
        //                    chkOrderBlock.Checked,
        //                    chkDeliveryBlock.Checked,
        //                    chkBillingBlock.Checked,
        //                    chkSalesSupport.Checked,
        //                    objLogin_Information.LoginUserID);

        //                Sql_MyDataSet = null;

        //                if (varError_Number == 0)
        //                {
        //                    if (Update_Into_DataSet())
        //                    {
        //                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
        //                    }
        //                    else
        //                    {
        //                        Clear_Page_Control();
        //                        Set_Operation_Button();
        //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
        //                    }
        //                }
        //                else
        //                {
        //                    //$$$ If Unique Key Violation 
        //                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
        //                    {
        //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
        //                    }
        //                    else
        //                    {
        //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
        //                    }
        //                }
        //            }
        //            //$$$ If Screen is in insert mode then inseert record
        //            else
        //            {
        //                //*** Screen wise changes for parameters

        //                varError_Number = objWS_ProductionPlanning.PP_MCustomer_AccountInformation_Insert(
        //                    BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Account_Information,
        //                    Convert.ToInt32(hdfCustomerID.Value),
        //                    Convert.ToInt16(hdfCompanyID.Value),
        //                    Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value),
        //                    txtReferenceCode.Text.Trim(),
        //                    Convert.ToInt32(hdfCreditProfileID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCreditProfileID.Value),
        //                    chkExternalBlock.Checked,
        //                    chkOrderBlock.Checked,
        //                    chkDeliveryBlock.Checked,
        //                    chkBillingBlock.Checked,
        //                    chkSalesSupport.Checked,
        //                    objLogin_Information.LoginUserID,
        //                    objLogin_Information.LoginUserID);

        //                if (varError_Number == 0)
        //                {
        //                    Clear_Page_Control();
        //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString() + " ";
        //                }
        //                else
        //                {
        //                    //$$$ If Unique Key Violation 
        //                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
        //                    {
        //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
        //                    }
        //                    //$$$ If Other than Unique Key Violation 
        //                    else
        //                    {
        //                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
        //                        }
        //                        else
        //                        {
        //                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            //$$$ If Screen is in edit mode
        //            if ((bool)ViewState["ScreenInEditMode"] == true)
        //            {
        //                ajxmngr.Alert(ex.Message);
        //            }
        //            else
        //            {
        //                ajxmngr.Alert(ex.Message);
        //            }
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
        //        }
        //        finally
        //        {
        //            objWS_ProductionPlanning = null;

        //        }
        //    }

        //}

    }
}
