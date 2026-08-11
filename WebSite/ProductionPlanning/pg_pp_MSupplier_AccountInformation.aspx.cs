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
    public partial class pg_pp_MSupplier_AccountInformation : System.Web.UI.Page
    {


        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MSupplier_AccountInformation = 0;


        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_Admin objWS_Admin;
        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCompany.ErrorMessage = (ViewState["PP_MSupplier_AccountInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvSupplier.ErrorMessage = (ViewState["PP_MSupplier_AccountInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvGeneralLedgerAccount.ErrorMessage = (ViewState["PP_MSupplier_AccountInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                //BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet) == null ? null : (Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MSupplier_AccountInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MSupplier_AccountInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, false);
                //Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            if ((Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value) == 0) && chkBillingBlock.Checked == false && chkDeliveryBlock.Checked == false && chkOrderBlock.Checked == false && chkSalesSupport.Checked == false)
            {
                ajxmngr.Alert(((ViewState["PP_MSupplier_AccountInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"]).ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion

        #region SearchDetailInformation

        protected void SearchDetailInformation(int varCompanyID, int varSupplierID, int varGeneralLedgerAccountID)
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
                SearchResult = objWS_ProductionPlanning.PP_MSupplier_AccountInformation_Search(
                    BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Account_Information,
                    objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID,
                    varSupplierID,
                    varCompanyID, out Sql_MyDataSet,
                    out SQL_MyDataAdapter);


                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_MSupplier_AccountInformation_DataSet"] = Sql_MyDataSet;
                    Session["PP_MSupplier_AccountInformation_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ViewState["ScreenInEditMode"] = false;
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    Set_Operation_Button();
                }
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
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
                //ViewState["Supplier_AccountInformationID"] = (Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["SupplierAccountInformationID"].ToString();
                //ViewState["ReferenceID"] = (Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();




                hdfCompanyID.Value = (Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCompanyCode.Text = (Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompany.Text = (Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["Company"].ToString();
                ////////hdfChartOfAccountID.Value = (Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["ChartOfAccountID"].ToString();

                hdfSupplierID.Value = (Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["SupplierID"].ToString();
                txtSupplierCode.Text = (Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["SupplierCode"].ToString();
                txtSupplier.Text = (Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["Supplier"].ToString();

                hdfGeneralLedgerAccountID.Value = (Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"].ToString();
                txtGeneralLedgerAccountCode.Text = (Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountCode"].ToString();
                txtGeneralLedgerAccount.Text = (Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccount"].ToString();

                chkOrderBlock.Checked = Convert.ToBoolean((Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["OrderBlock"]);
                chkDeliveryBlock.Checked = Convert.ToBoolean((Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["DeliveryBlock"]);
                chkBillingBlock.Checked = Convert.ToBoolean((Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["BillingBlock"]);
                chkSalesSupport.Checked = Convert.ToBoolean((Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["BlockSalesSupport"]);


                lblCreatedBy.Text = (Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["PP_MSupplier_AccountInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                //lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)Session["PP_MSupplier_AccountInformation_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["CompanyCode"] = txtCompanyCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["Company"] = txtCompany.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["CompanyID"] = Convert.ToInt32(hdfCompanyID.Value == "" ? 0 : Convert.ToInt32(hdfCompanyID.Value));
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["ChartOfAccountID"] = Convert.ToInt32(hdfChartOfAccountID.Value == "" ? 0 : Convert.ToInt32(hdfChartOfAccountID.Value));                

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["SupplierCode"] = txtSupplierCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["Supplier"] = txtSupplier.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["SupplierID"] = Convert.ToInt32(hdfSupplierID.Value == "" ? 0 : Convert.ToInt32(hdfSupplierID.Value));

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountCode"] = txtGeneralLedgerAccountCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccount"] = txtGeneralLedgerAccount.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"] = Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? 0 : Convert.ToInt32(hdfGeneralLedgerAccountID.Value));


                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["OrderBlock"] = chkOrderBlock.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["DeliveryBlock"] = chkDeliveryBlock.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["BillingBlock"] = chkBillingBlock.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["BlockSalesSupport"] = chkSalesSupport.Checked;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["PP_MSupplier_AccountInformation_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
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
                txtCompany.Text = "";
                txtCompanyCode.Text = "";
                hdfCompanyID.Value = "";
                hdfChartOfAccountID.Value = "";

                txtSupplierCode.Text = "";
                txtSupplier.Text = "";
                hdfSupplierID.Value = "";

                txtGeneralLedgerAccountCode.Text = "";
                txtGeneralLedgerAccount.Text = "";
                hdfGeneralLedgerAccountID.Value = "";

                chkDeliveryBlock.Checked = false;
                chkOrderBlock.Checked = false;
                chkSalesSupport.Checked = false;
                chkBillingBlock.Checked = false;

                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_MSupplier_AccountInformation_DataAdapter"] = null;
                Session["PP_MSupplier_AccountInformation_DataSet"] = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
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
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgbtnSupplier.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtGeneralLedgerAccountCode, txtGeneralLedgerAccount.ID, imgbtnGeneralLedgerAccount.ID, "", 0, "");

            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Account_Information, hlnkHelp);
        }
        #endregion

        #region Get Company based on Supplier
        protected void Get_Company_based_on_Supplier(int varSupplierID)
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet SQL_CompanyDataSet = new DataSet();
            //SQL_CompanyDataSet = objWS_Admin.Admin_Company_Information_Detail(objLogin_Information.OrganizationLanguageID, varSupplierID, false, false);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            SQL_CompanyDataSet = objWS_Admin.Admin_MCompany_Supplier_Search(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, varSupplierID, "", out SQL_MyDataAdapter);
            if (SQL_CompanyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows.Count == 1)
            {
                hdfCompanyID.Value = SQL_CompanyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[0]["CompanyID"].ToString();
                ViewState["CompanyID"] = SQL_CompanyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[0]["CompanyID"].ToString();
                txtCompanyCode.Text = SQL_CompanyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[0]["CompanyCode"].ToString();
                txtCompany.Text = SQL_CompanyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[0]["Company"].ToString();
                hdfChartOfAccountID.Value = SQL_CompanyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[0]["ChartOfAccountID"].ToString();
            }
            else
            {
                hdfCompanyID.Value = "";
                ViewState["CompanyID"] = 0;
                txtCompanyCode.Text = "";
                txtCompany.Text = "";
                hdfChartOfAccountID.Value = "";
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                ViewState["SupplierID"] = Convert.ToInt32(Request.QueryString["SupplierID"]);
                ViewState["CompanyID"] = Request.QueryString["CompanyID"];
                hdfSupplierID.Value = Request.QueryString["SupplierID"];
                txtSupplierCode.Text = Request.QueryString["Code"].ToString();
                txtSupplier.Text = Request.QueryString["Description"].ToString();

                Get_Company_based_on_Supplier(Convert.ToInt32(hdfSupplierID.Value));
                //hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                //hdfChartOfAccountID.Value = objLogin_Information.LoginCompanyChartOfAccountID.ToString();
                //txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                //txtCompany.Text = objLogin_Information.LoginCompany;


                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Account_Information, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MSupplier_AccountInformation_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["Supplier_AccountInformationID"] = 0;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    SearchDetailInformation(Convert.ToInt32(ViewState["CompanyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CompanyID"].ToString()), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToInt32((hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value)));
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid == true)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                int varError_Number = 0;


                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["PP_MSupplier_AccountInformation_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_MSupplier_AccountInformation_Update(
                                Convert.ToInt32(hdfSupplierID.Value),
                                Convert.ToInt32(hdfCompanyID.Value),
                                Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value),
                                chkOrderBlock.Checked,
                                chkDeliveryBlock.Checked,
                                chkBillingBlock.Checked,
                                chkSalesSupport.Checked,
                                objLogin_Information.LoginUserID);

                            Sql_MyDataSet = null;

                            if (varError_Number == 0)
                            {
                                if (Update_Into_DataSet())
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                            }
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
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

                            varError_Number = objWS_ProductionPlanning.PP_MSupplier_AccountInformation_Insert(
                                BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Account_Information,
                                Convert.ToInt32(hdfSupplierID.Value),
                                Convert.ToInt16(hdfCompanyID.Value),
                                Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value),
                                chkOrderBlock.Checked,
                                chkDeliveryBlock.Checked,
                                chkBillingBlock.Checked,
                                chkSalesSupport.Checked,
                                objLogin_Information.LoginUserID,
                                objLogin_Information.LoginUserID);

                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString() + " ";
                            }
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
                                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }
                                }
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
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;

                    }
                }

            }



        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                SearchDetailInformation(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToInt32((hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value)));
                Set_Operation_Button();
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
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
                    Sql_MyDataSet = (DataSet)Session["PP_MSupplier_AccountInformation_DataSet"];


                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows.Count;

                    int varDeletedSupplierID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows[pvarDataSet_RowCounter]["SupplierID"];

                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        varError_Number = objWS_ProductionPlanning.PP_MSupplier_AccountInformation_Delete(varDeletedSupplierID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value));

                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["PP_MSupplier_AccountInformation_DataSet"] = Sql_MyDataSet;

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
                catch
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MSupplier_AccountInformation_DataAdapter"];

                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_MSupplier_AccountInformation_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier_AccountInformation].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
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
            if (hdfSupplierID.Value != "")
            {
                try
                {
                    Clear_GeneralLedgerAccount();
                    DataRow My_DataRow;
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow);
                    //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany_Supplier, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, (hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtCompanyCode.Text.Trim());

                    hdfCompanyID.Value = My_DataRow["ID"].ToString();
                    ViewState["CompanyID"] = My_DataRow["ID"].ToString();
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
                        SearchDetailInformation(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToInt32((hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value)));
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
            else
            {
                ajxmngr.Alert((ViewState["PP_MSupplier_AccountInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
        }

        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            try
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, txtSupplierCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow);
                hdfSupplierID.Value = My_DataRow["ID"].ToString();
                ViewState["SupplierID"] = My_DataRow["ID"].ToString();
                txtSupplierCode.Text = My_DataRow["Code"].ToString();
                txtSupplier.Text = My_DataRow["Description"].ToString();

                if (My_DataRow["Description"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            catch
            {
                hdfSupplierID.Value = "";
                ViewState["SupplierID"] = "";
                txtSupplierCode.Text = "";
                txtSupplier.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
        }

        protected void txtGeneralLedgerAccountCode_TextChanged(object sender, EventArgs e)
        {
            if (hdfCompanyID.Value != "")
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataRow My_DataRow;
                    int varChartOfAccountID = Convert.ToInt32(hdfChartOfAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfChartOfAccountID.Value);
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch, txtGeneralLedgerAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGeneralLedgerAccountCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, (hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtGeneralLedgerAccountCode.Text.ToString(), varChartOfAccountID, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Supplier_Payable_Account, false, 0, 0, 0);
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
            else
            {
                ajxmngr.Alert((ViewState["PP_MSupplier_AccountInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
        }


        #endregion

        #region Component Search => Image buttons
        protected void imgbtnCompany_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCode_TextChanged(sender, e);
        }

        protected void imgbtnSupplier_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }

        protected void imgbtnGeneralLedgerAccount_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGeneralLedgerAccountCode_TextChanged(sender, e);
        }
        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            try
            {
                ArrayList varControlArrayList = new ArrayList();

                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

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
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier_Account_Information);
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
                                    #region TextChangeCases_cases

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCompanyID);
                                                varControlArrayList.Add(txtCompanyCode);
                                                varControlArrayList.Add(txtCompany);
                                                varControlArrayList.Add(hdfChartOfAccountID);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                if ((hdfCompanyID.Value != "") && (hdfSupplierID.Value != ""))
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    SearchDetailInformation(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToInt32((hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value)));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                                }
                                            }
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSupplierCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSupplierID);
                                                varControlArrayList.Add(txtSupplierCode);
                                                varControlArrayList.Add(txtSupplier);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfSupplierID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                                }
                                            }

                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtGeneralLedgerAccountCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfGeneralLedgerAccountID);
                                                varControlArrayList.Add(txtGeneralLedgerAccountCode);
                                                varControlArrayList.Add(txtGeneralLedgerAccount);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfGeneralLedgerAccountID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkOrderBlock);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                                                }
                                            }
                                        }
                                        break;
                                    #endregion
                                }
                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                hdfSoftwareSubComponentID.Value = "";
                            }
                        }
                        break;
                }
                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                hdfSoftwareSubComponentID.Value = "";
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

    }
}
