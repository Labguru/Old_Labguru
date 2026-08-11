using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using Telerik.Web.UI.Grid;
using System.Data.OleDb;
using System.IO;
using System.Collections;
using AjaxControlToolkit;

namespace DentaSoft.SalesDistribution
{
    public partial class pg_pp_MCustomer_SalesManMapping : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_MSalesmanMapping_Detail_DataSet = 0;

        //*** Changes required if module is different
        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;
        int pvarDataSet_RowCounter;

        const string pconst_grdSalemanMappingInformation_Edit = "Edit";
        const string pconst_grdSalemanMappingInformation_Delete = "Delete";
        const string pconst_grdSalemanMappingInformation_CustomerSalesManMappingID = "CustomerSalesManMappingID";
        const string pconst_grdSalemanMappingInformation_CustomerID = "CustomerID";
        //const string pconst_grdSalemanMappingInformation_CompanyID = "CompanyID#";
        //const string pconst_grdSalemanMappingInformation_CompanyCode = "CompanyCode@";
        //const string pconst_grdSalemanMappingInformation_Company = "Company$";
        const string pconst_grdSalemanMappingInformation_CustomerBranchID = "CustomerBranchID";
        const string pconst_grdSalemanMappingInformation_CustomerBranchCode = "CustomerBranchCode@";
        const string pconst_grdSalemanMappingInformation_CustomerBranch = "CustomerBranch$";
        const string pconst_grdSalemanMappingInformation_SalesOrganizationID = "SalesOrganizationID";
        const string pconst_grdSalemanMappingInformation_SalesOrganizationCode = "SalesOrganizationCode@";
        const string pconst_grdSalemanMappingInformation_SalesOrganization = "SalesOrganization$";
        const string pconst_grdSalemanMappingInformation_SalesManEmployeeID = "SalesManEmployeeID#";
        const string pconst_grdSalemanMappingInformation_SalesManEmployeeCode = "SalesManEmployeeCode@";
        const string pconst_grdSalemanMappingInformation_SalesManEmployee = "SalesManEmployee$";
        const string pconst_grdSalemanMappingInformation_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdSalemanMappingInformation_EffectiveTo = "EffectiveTo";
        const string pconst_grdSalemanMappingInformation_Createdby = "Createdby";
        const string pconst_grdSalemanMappingInformation_CreationDate = "CreationDate";
        const string pconst_grdSalemanMappingInformation_ModifyBy = "ModifyBy";
        const string pconst_grdSalemanMappingInformation_ModificationDate = "ModificationDate";

        const string pconst_grdSalemanMappingInformation_EffectiveFrom_TextBoxID = "txtEffectiveFrom";
        const string pconst_grdSalemanMappingInformation_EffectiveFrom_CalenderID = "calEffectiveFrom";
        const string pconst_grdSalemanMappingInformation_EffectiveTo_TextBoxID = "txtEffectiveTo";
        const string pconst_grdSalemanMappingInformation_EffectiveTo_CalenderID = "calEffectiveTo";

        const int pconst_grdSalemanMappingInformation_ColIndex_Edit = 0;
        const int pconst_grdSalemanMappingInformation_ColIndex_Delete = 1;
        const int pconst_grdSalemanMappingInformation_ColIndex_CustomerSalesManMappingID = 2;
        const int pconst_grdSalemanMappingInformation_ColIndex_CustomerID = 3;
        //const int pconst_grdSalemanMappingInformation_ColIndex_CompanyID = 4;
        //const int pconst_grdSalemanMappingInformation_ColIndex_CompanyCode = 5;
        //const int pconst_grdSalemanMappingInformation_ColIndex_Company = 6;
        const int pconst_grdSalemanMappingInformation_ColIndex_CustomerBranchID = 4;
        const int pconst_grdSalemanMappingInformation_ColIndex_CustomerBranchCode = 5;
        const int pconst_grdSalemanMappingInformation_ColIndex_CustomerBranch = 6;
        const int pconst_grdSalemanMappingInformation_ColIndex_SalesOrganizationID = 7;
        const int pconst_grdSalemanMappingInformation_ColIndex_SalesOrganizationCode = 8;
        const int pconst_grdSalemanMappingInformation_ColIndex_SalesOrganization = 9;
        const int pconst_grdSalemanMappingInformation_ColIndex_SalesManEmployeeID = 10;
        const int pconst_grdSalemanMappingInformation_ColIndex_SalesManEmployeeCode = 11;
        const int pconst_grdSalemanMappingInformation_ColIndex_SalesManEmployee = 12;
        const int pconst_grdSalemanMappingInformation_ColIndex_EffectiveFrom = 13;
        const int pconst_grdSalemanMappingInformation_ColIndex_EffectiveTo = 14;
        const int pconst_grdSalemanMappingInformation_ColIndex_Createdby = 15;
        const int pconst_grdSalemanMappingInformation_ColIndex_CreationDate = 16;
        const int pconst_grdSalemanMappingInformation_ColIndex_ModifyBy = 17;
        const int pconst_grdSalemanMappingInformation_ColIndex_ModificationDate = 18;

        //*** Organization Unit Grid

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCustomercode.ErrorMessage = (ViewState["SD_MSalesManMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvCompanycode.ErrorMessage = (ViewState["SD_MSalesManMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SD_MSalesManMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_MSalesManMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                throw ex;
            }
        }
        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                DataSet Sql_MyDataSet = new DataSet();
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["CustomerID"] = (Session["SD_MSalesManMapping_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MSalesmanMapping_Detail_DataSet].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString(); //Grid New Code
                hdfCustomerID.Value = ViewState["CustomerID"].ToString();
                hdfCompanyID.Value = (Session["SD_MSalesManMapping_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MSalesmanMapping_Detail_DataSet].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCompanycode.Text = (Session["SD_MSalesManMapping_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MSalesmanMapping_Detail_DataSet].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompanydescription.Text = (Session["SD_MSalesManMapping_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MSalesmanMapping_Detail_DataSet].Rows[pvarDataSet_RowCounter]["Company"].ToString();
                chkstrictly.Checked = Convert.ToBoolean((Session["SD_MSalesManMapping_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MSalesmanMapping_Detail_DataSet].Rows[pvarDataSet_RowCounter]["StrictlyCustSalesManMappingRule"]);
                lblCreatedBy.Text = (Session["SD_MSalesManMapping_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MSalesmanMapping_Detail_DataSet].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (Session["SD_MSalesManMapping_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MSalesmanMapping_Detail_DataSet].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (Session["SD_MSalesManMapping_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MSalesmanMapping_Detail_DataSet].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (Session["SD_MSalesManMapping_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MSalesmanMapping_Detail_DataSet].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                Sql_MyDataSet = (DataSet)Session["SD_MSalesManMapping_Detail_DataSet"];
                (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_SalesManMapping)]) = null;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                //Set_MultiLanguage_Attribute();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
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
                for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MSalesmanMapping_Detail_DataSet].Rows[i].Delete();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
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
                ViewState["CustomerID"] = 0;
                txtCustomercode.Text = "";
                txtCustomerdescription.Text = "";
                hdfCustomerID.Value = "";

                hdfCompanyID.Value = "";
                txtCompanycode.Text = "";
                txtCompanydescription.Text = "";

                chkstrictly.Checked = false;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));

                (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_SalesManMapping)]) = null;
                //Set_MultiLanguage_Attribute();
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                if ((Session["MM_TOpeningBalanceDocument"] as DataSet) != null)
                {
                    (Session["MM_TOpeningBalanceDocument"] as DataSet).Tables[0].Rows.Clear();
                    grdSalemanMappingInformation.DataSource = (DataSet)Session["SD_MSalesManMapping_Detail_DataSet"];
                    grdSalemanMappingInformation.DataBind();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomercode, txtCustomercode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomercode, txtCustomercode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode, txtCompanycode.ID, imgbtnCompany.ID, "", 0, "");
        }

        #endregion

        #region Set_MultiLanguage_Attribute

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_SalesManMapping) + ",'" + ViewState["CustomerID"].ToString() + "',0,0,true,0)");
        //}

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varCustomerID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {

                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                SearchResult = objWS_SalesDistribution.SD_MCustomer_SalesManMapping_Search_Detail_Information(0, Convert.ToInt32(varCustomerID), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);

                Session["SD_MSalesManMapping_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                Session["SD_MSalesManMapping_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varCustomerID)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdSalemanMappingInformation);
                if (Search_Detail_Information(varCustomerID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdSalemanMappingInformation.DataSource = (DataSet)Session["SD_MSalesManMapping_Detail_DataSet"];
                    grdSalemanMappingInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
            }
        }

        #endregion

        //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CompanyID"] = (hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value);
        //        Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CompanyCode"] = txtCompanycode.Text;
        //        Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["Company"] = txtCompany.Text;

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }


        #region Page_Load

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);

            if (!Page.IsPostBack)
            {
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_SalesDistribution.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_SalesManMapping, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["SD_MSalesManMapping_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    {
                        //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMCustomerSalesManMapping);
                    }

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_SalesManMapping, hlnkHelp);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    hdfCustomerID.Value = Request.QueryString["ModuleID"];
                    txtCustomercode.Text = Server.UrlDecode(Request.QueryString["Code"].ToString());
                    txtCustomerdescription.Text = Server.UrlDecode(Request.QueryString["Description"].ToString());

                    hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                    txtCompanycode.Text = objLogin_Information.LoginCompanyCode.ToString();
                    txtCompanydescription.Text = objLogin_Information.LoginCompany.ToString();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["CustomerID"] = Request.QueryString["ModuleID"];

                    ViewState["ModuleReferenceID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;


                    //Set_MultiLanguage_Attribute();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Set_Validator_Error_Message();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerID"]));
                    Set_Operation_Button();

                    btnSearch_Click(sender, e);

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                    //if (objLogin_Information.MultiLanguageSupported == true)
                    //{
                    //    grdSalemanMappingInformation.Columns[pconst_grdSalemanMappingInformation_ColIndex_CustomerBranch].HeaderStyle.Font.Italic = true;                        
                    //    grdSalemanMappingInformation.Columns[pconst_grdSalemanMappingInformation_ColIndex_SalesOrganization].HeaderStyle.Font.Italic = true;
                    //}
                    //else
                    //{
                    //    grdSalemanMappingInformation.Columns[pconst_grdSalemanMappingInformation_ColIndex_CustomerBranch].HeaderStyle.Font.Italic = false;
                    //    grdSalemanMappingInformation.Columns[pconst_grdSalemanMappingInformation_ColIndex_SalesOrganization].HeaderStyle.Font.Italic = false;
                    //}

                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_SalesDistribution = null;
                    objLogin_Information = null;
                }
            }
        }

        #endregion

        #region Operation Button Events

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                    int varError_Number = 0;

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["SD_MSalesManMapping_Detail_DataSet"];
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];


                            varError_Number = objWS_SalesDistribution.SD_MCustomer_SalesManMapping_Save_Detail_Information(
                                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                chkstrictly.Checked,
                                (DataSet)Session["SD_MSalesManMapping_Detail_DataSet"]);
                            Sql_MyDataSet = null;


                            if (varError_Number == 0)
                            {
                                Set_Control_Value_From_DataSet();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                            }
                            //$$$ If update into database is not sucessful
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                            }
                        }
                        else
                        {

                            varError_Number = objWS_SalesDistribution.SD_MCustomer_SalesManMapping_Save_Detail_Information(
                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                            Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                            chkstrictly.Checked,
                            (Session["SD_MSalesManMapping_Detail_DataSet"] as DataSet));

                            if (varError_Number == 0)
                            {
                                ViewState["ScreenInEditMode"] = true;
                                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerID"]));
                                lblMessage.Text = ((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString());
                            }
                            else
                            {
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                            }
                        }
                    }
                    catch
                    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                    }
                    finally
                    {
                        objWS_SalesDistribution = null;
                    }
                }

            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {

                SearchResult = objWS_SalesDistribution.SD_MCustomer_SalesManMapping_Search_Detail_Information(0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), out Sql_MyDataSet, out SQL_MyDataAdapter);

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["SD_MSalesManMapping_Detail_DataSet"] = Sql_MyDataSet;
                    Session["SD_TSalesManMapping_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;
                    ViewState["CheckForUpdate_Address"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MSalesmanMapping_Detail_DataSet].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                }
                else
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    ViewState["ScreenInEditMode"] = false;
                    Set_Operation_Button();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
            }
            finally
            {
                objWS_SalesDistribution = null;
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
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    //if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Sql_MyDataSet = (DataSet)Session["SD_MSalesManMapping_Detail_DataSet"];

                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MSalesmanMapping_Detail_DataSet].Rows.Count;

                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {

                            varError_Number = objWS_SalesDistribution.SD_MCustomer_SalesManMapping_Delete(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));

                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["SD_MSalesManMapping_Detail_DataSet"] = Sql_MyDataSet;

                                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerID"]));

                                ViewState["ScreenInEditMode"] = false;
                                Set_Operation_Button();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                            }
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                        }
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                    Sql_MyDataSet.RejectChanges();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                }
                finally
                {
                    objWS_SalesDistribution = null;
                    Sql_MyDataSet = null;
                }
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_MSalesManMapping_Detail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MSalesmanMapping_Detail_DataSet].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MSalesmanMapping_Detail_DataSet].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdSalemanMappingInformation_Delete] = false;
                                DataSet_Row[pconst_grdSalemanMappingInformation_CustomerSalesManMappingID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MSalesmanMapping_Detail_DataSet].Rows.Add(DataSet_Row);

                                Session["SD_MSalesManMapping_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdSalemanMappingInformation_Edit] = true;
                                Session["SD_MSalesManMapping_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdSalemanMappingInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_MSalesManMapping_Detail_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdSalemanMappingInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdSalemanMappingInformation_Delete]);
                    Session["SD_MSalesManMapping_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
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
                //if (varColumnUniqueName == pconst_grdSalemanMappingInformation_CompanyID)
                //{
                //    ajxmngr.Alert((ViewState["SD_MSalesManMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdSalemanMappingInformation, varItemIndex, pconst_grdSalemanMappingInformation_CompanyCode, false);
                //}
                if (varColumnUniqueName == pconst_grdSalemanMappingInformation_SalesManEmployeeID)
                {
                    ajxmngr.Alert((ViewState["SD_MSalesManMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSalemanMappingInformation, varItemIndex, pconst_grdSalemanMappingInformation_SalesManEmployeeCode, false);
                }
                if (varColumnUniqueName == pconst_grdSalemanMappingInformation_EffectiveFrom)
                {
                    ajxmngr.Alert((ViewState["SD_MSalesManMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSalemanMappingInformation, varItemIndex, pconst_grdSalemanMappingInformation_EffectiveFrom, false);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["SD_TSalesManMapping_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MSalesmanMapping_Detail_DataSet].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["SD_MSalesManMapping_Detail_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MSalesmanMapping_Detail_DataSet].Rows.Count)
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
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerID"]));
                        Set_Operation_Button();
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    hdfCustomerID.Value = Request.QueryString["ModuleID"];
                    txtCustomercode.Text = Server.UrlDecode(Request.QueryString["Code"].ToString());
                    txtCustomerdescription.Text = Server.UrlDecode(Request.QueryString["Description"].ToString());
                    txtCustomercode_TextChanged(sender, e);
                    Set_Operation_Button();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button btn)
        {

            if (btn == BL_Common.Common.Enum_Operation_Button.Save)
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdSalemanMappingInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["SD_MSalesManMapping_Detail_DataSet"] as DataSet).Tables[0], pconst_grdSalemanMappingInformation_SalesManEmployeeCode, pconst_grdSalemanMappingInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSalemanMappingInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Date_Information_With_Repeated_Column(Session, ajxmngr, grdSalemanMappingInformation, (Session["SD_MSalesManMapping_Detail_DataSet"] as DataSet).Tables[0], pconst_grdSalemanMappingInformation_ColIndex_EffectiveFrom, pconst_grdSalemanMappingInformation_EffectiveFrom, pconst_grdSalemanMappingInformation_ColIndex_EffectiveTo, pconst_grdSalemanMappingInformation_EffectiveTo, pconst_grdSalemanMappingInformation_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdSalemanMappingInformation_ColIndex_Delete, pconst_grdSalemanMappingInformation_ColIndex_CustomerBranchID, pconst_grdSalemanMappingInformation_ColIndex_SalesOrganizationID, pconst_grdSalemanMappingInformation_ColIndex_SalesManEmployeeID, pconst_grdSalemanMappingInformation_ColIndex_EffectiveFrom) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSalemanMappingInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_SalesManMapping)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_SalesManMapping)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_SalesManMapping), Convert.ToInt32(ViewState["CustomerSalesManMappingID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_SalesManMapping)] = SQL_MyDataSet_MultiLanguage_Information;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_SalesManMapping);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomercode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomercode);
                                            varControlArrayList.Add(txtCustomerdescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            ViewState["Search_From_TextChange"] = true;
                                            if (hdfCustomerID.Value != "")
                                            {
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                                            }
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanycode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanycode);
                                            varControlArrayList.Add(txtCompanydescription);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            
                                            ViewState["Search_From_TextChange"] = true;
                                            if (hdfCompanyID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                                            }
                                        }
                                        //if (hdfSearchComponent.Value != "")
                                        //{
                                        //    string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                        //    if (varSearchComponent_Grid[2] == grdSalemanMappingInformation.ID)
                                        //    {
                                        //        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalemanMappingInformation_Row"];
                                        //        if (varSearchComponent[2].ToString() == pconst_grdSalemanMappingInformation_CompanyCode)
                                        //        {
                                        //            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_CompanyID].Controls[0] as RadNumericTextBox);
                                        //            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_CompanyCode].Controls[0] as TextBox);
                                        //            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_Company].Controls[0] as TextBox);
                                        //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        //            hdfSearchComponent.Value = "";
                                        //            if (((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_CompanyID].Controls[0] as RadNumericTextBox).Text != "")
                                        //            {
                                        //                if (objLogin_Information.MultiLanguageSupported == true)
                                        //                {
                                        //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_CustomerBranchCode].Controls[0] as TextBox));
                                        //                }
                                        //                else
                                        //                {
                                        //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_CustomerBranch].Controls[0] as TextBox));
                                        //                }
                                        //            }
                                        //            else
                                        //            {
                                        //                if (objLogin_Information.MultiLanguageSupported == true)
                                        //                {
                                        //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_CompanyCode].Controls[0] as TextBox));
                                        //                }
                                        //                else
                                        //                {
                                        //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_Company].Controls[0] as TextBox));
                                        //                }
                                        //            }
                                        //        }
                                        //        Session["grdSalemanMappingInformation_Row"] = null;
                                        //    }

                                        //}

                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdSalemanMappingInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalemanMappingInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdSalemanMappingInformation_CustomerBranchCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_CustomerBranchID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_CustomerBranchCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_CustomerBranch].Controls[0] as TextBox);
                                                    //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdSalemanMappingInformation, ((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_CustomerBranchCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_CustomerBranch].Controls[0] as TextBox).Text);
                                                        
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesOrganizationCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesOrganization].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_CustomerBranchCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_CustomerBranch].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdSalemanMappingInformation_Row"] = null;
                                            }
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization:
                                {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdSalemanMappingInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalemanMappingInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdSalemanMappingInformation_SalesOrganizationCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesOrganizationID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesOrganizationCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesOrganization].Controls[0] as TextBox);
                                                    //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesManEmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesManEmployee].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesOrganization].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesOrganizationCode].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdSalemanMappingInformation_Row"] = null;
                                            }

                                        }

                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdSalemanMappingInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalemanMappingInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdSalemanMappingInformation_SalesManEmployeeCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesManEmployeeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesManEmployeeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesManEmployee].Controls[0] as TextBox);
                                                    //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesManEmployeeID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_EffectiveFrom].Controls[0] as RadDatePicker));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesManEmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesManEmployee].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdSalemanMappingInformation_Row"] = null;
                                            }

                                        }

                                    }
                                    break;


                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        break;
                    }


            }
        }

        protected void grdSalemanMappingInformation_ItemCommand(object source, GridCommandEventArgs e)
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
                    //BL_Common.Grid_Common_Function.Set_Serial_Number((Session["SD_MSalesManMapping_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MSalesmanMapping_Detail_DataSet], pconst_grdSalemanMappingInformation_Edit, pconst_grdSalemanMappingInformation_Delete, pconst_grdSalemanMappingInformation_SerialNo);
                }
                ViewState["Enable_Edit_Delete_Column"] = true;
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["SD_MSalesManMapping_Detail_DataSet"] = null;
                Session["SD_MSalesManMapping_Detail_DataSet"] = (Session["SD_MSalesManMapping_Detail_DataSet_Original"] as DataSet).Copy();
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
                    if (hdfCustomerID.Value == "")
                    {
                        ajxmngr.Alert((ViewState["SD_MSalesManMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                        e.Canceled = true;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdSalemanMappingInformation, true) == false)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        protected void grdSalemanMappingInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSalemanMappingInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSalemanMappingInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdSalemanMappingInformation);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSalemanMappingInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdSalemanMappingInformation_CustomerBranchCode].Controls[0] as TextBox), (item[pconst_grdSalemanMappingInformation_EffectiveTo].Controls[0] as RadDatePicker));

                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSalemanMappingInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdSalemanMappingInformation_CustomerBranch].Controls[0] as TextBox), (item[pconst_grdSalemanMappingInformation_EffectiveTo].Controls[0] as RadDatePicker));

                }
                //(item[pconst_grdSalemanMappingInformation_CompanyID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginCompanyID.ToString();
                //(item[pconst_grdSalemanMappingInformation_CompanyCode].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyCode;
                //(item[pconst_grdSalemanMappingInformation_Company].Controls[0] as TextBox).Text = objLogin_Information.LoginCompany;

                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    grdSalemanMappingInformation.Columns[pconst_grdSalemanMappingInformation_ColIndex_CustomerBranch].HeaderStyle.Font.Italic = true;
                //    (item[pconst_grdSalemanMappingInformation_CustomerBranch].Controls[0] as TextBox).ReadOnly = true;
                //    grdSalemanMappingInformation.Columns[pconst_grdSalemanMappingInformation_ColIndex_SalesOrganization].HeaderStyle.Font.Italic = true;
                //    (item[pconst_grdSalemanMappingInformation_SalesOrganization].Controls[0] as TextBox).ReadOnly = true;
                //}
                //else
                //{
                //    grdSalemanMappingInformation.Columns[pconst_grdSalemanMappingInformation_ColIndex_CustomerBranch].HeaderStyle.Font.Italic = false;
                //    grdSalemanMappingInformation.Columns[pconst_grdSalemanMappingInformation_ColIndex_SalesOrganization].HeaderStyle.Font.Italic = false;
                //}

                (item[pconst_grdSalemanMappingInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdSalemanMappingInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdSalemanMappingInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdSalemanMappingInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdSalemanMappingInformation, pconst_grdSalemanMappingInformation_EffectiveFrom, pconst_grdSalemanMappingInformation_EffectiveFrom_TextBoxID, pconst_grdSalemanMappingInformation_EffectiveFrom_CalenderID);
                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdSalemanMappingInformation, pconst_grdSalemanMappingInformation_EffectiveTo, pconst_grdSalemanMappingInformation_EffectiveTo_TextBoxID, pconst_grdSalemanMappingInformation_EffectiveTo_CalenderID);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdSalemanMappingInformation, pconst_grdSalemanMappingInformation_CreationDate, pconst_grdSalemanMappingInformation_ModificationDate);

            }

            if (e.Item is GridCommandItem)
            {
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    hdfFixedColumnText1.Value = pconst_grdSalemanMappingInformation_CustomerBranchCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //}
                //else

                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["SD_MSalesManMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
                {
                    //hdfFixedColumnText1.Value = pconst_grdSalemanMappingInformation_CustomerBranch + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                    hdfFixedColumnText1.Value = pconst_grdSalemanMappingInformation_CustomerBranchCode + "," + pconst_grdSalemanMappingInformation_CustomerBranch + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
            }
        }

        protected void grdSalemanMappingInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdSalemanMappingInformation_Row"] = e;

                
                    ((e.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_CustomerBranch].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_CustomerBranch].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerBranch_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, ((e.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_CustomerBranch].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSalemanMappingInformation_CustomerBranch.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSalemanMappingInformation.ID);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, ((e.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_CustomerBranch].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSalemanMappingInformation_CustomerBranch.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSalemanMappingInformation.ID);                 
                
                    ((e.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesOrganization].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesOrganization].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalesOrganizationCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, ((e.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesOrganization].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSalemanMappingInformation_SalesOrganization.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSalemanMappingInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesManEmployee].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesManEmployee].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalesManEmployeeCode_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, ((e.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesManEmployee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSalemanMappingInformation_SalesManEmployee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSalemanMappingInformation.ID);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesManEmployee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSalemanMappingInformation_SalesManEmployee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSalemanMappingInformation.ID);
              
            }
        }

        protected void grdSalemanMappingInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSalemanMappingInformation.DataSource = (DataSet)Session["SD_MSalesManMapping_Detail_DataSet"];
            }
        }

        protected void grdSalemanMappingInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdSalemanMappingInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdSalemanMappingInformation, (Session["SD_MSalesManMapping_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MSalesmanMapping_Detail_DataSet], pconst_grdSalemanMappingInformation_Edit, pconst_grdSalemanMappingInformation_Delete, i);
                    //for (int j = 0; j < (grdSalemanMappingInformation.Items[i][grdSalemanMappingInformation.Columns[pconst_grdSalemanMappingInformation_ColIndex_EffectiveFrom].UniqueName].Controls.Count); j++)
                    //{
                    //    if ((grdSalemanMappingInformation.Items[i][grdSalemanMappingInformation.Columns[pconst_grdSalemanMappingInformation_ColIndex_EffectiveFrom].UniqueName].Controls[j] is TextBox))
                    //    {
                    //        if ((grdSalemanMappingInformation.Items[i][grdSalemanMappingInformation.Columns[pconst_grdSalemanMappingInformation_ColIndex_EffectiveFrom].UniqueName].Controls[j] as TextBox).Text != "")
                    //        {
                    //            (grdSalemanMappingInformation.Items[i][grdSalemanMappingInformation.Columns[pconst_grdSalemanMappingInformation_ColIndex_EffectiveFrom].UniqueName].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, (grdSalemanMappingInformation.Items[i][grdSalemanMappingInformation.Columns[pconst_grdSalemanMappingInformation_ColIndex_EffectiveFrom].UniqueName].Controls[j] as TextBox).Text)).ToShortDateString());
                    //        }
                    //    }

                    //}
                    //for (int j = 0; j < (grdSalemanMappingInformation.Items[i][grdSalemanMappingInformation.Columns[pconst_grdSalemanMappingInformation_ColIndex_EffectiveTo].UniqueName].Controls.Count); j++)
                    //{
                    //    if ((grdSalemanMappingInformation.Items[i][grdSalemanMappingInformation.Columns[pconst_grdSalemanMappingInformation_ColIndex_EffectiveTo].UniqueName].Controls[j] is TextBox))
                    //    {
                    //        if ((grdSalemanMappingInformation.Items[i][grdSalemanMappingInformation.Columns[pconst_grdSalemanMappingInformation_ColIndex_EffectiveTo].UniqueName].Controls[j] as TextBox).Text != "")
                    //        {
                    //            (grdSalemanMappingInformation.Items[i][grdSalemanMappingInformation.Columns[pconst_grdSalemanMappingInformation_ColIndex_EffectiveTo].UniqueName].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, (grdSalemanMappingInformation.Items[i][grdSalemanMappingInformation.Columns[pconst_grdSalemanMappingInformation_ColIndex_EffectiveTo].UniqueName].Controls[j] as TextBox).Text)).ToShortDateString());
                    //        }
                    //    }

                    //}
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdSalemanMappingInformation, pconst_grdSalemanMappingInformation_CreationDate, pconst_grdSalemanMappingInformation_ModificationDate);
        }

        protected void txtCustomerBranch_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            DataSet My_DataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSalemanMappingInformation_CustomerBranchCode.ToString()), out My_DataRow,
              //  Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSalemanMappingInformation_CustomerBranchCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", (sender as TextBox).Text.Trim(), 0, false, 0, true);
            (varGridEditableItem[pconst_grdSalemanMappingInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSalemanMappingInformation_CustomerBranchCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdSalemanMappingInformation_CustomerBranch].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
          //  hdfSearchComponent.Value = "";

            if (((varGridEditableItem[pconst_grdSalemanMappingInformation_CustomerBranchID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdSalemanMappingInformation, (varGridEditableItem[pconst_grdSalemanMappingInformation_CustomerBranchCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdSalemanMappingInformation_CustomerBranch].Controls[0] as TextBox).Text);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalemanMappingInformation_SalesOrganizationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalemanMappingInformation_SalesOrganization].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalemanMappingInformation_CustomerBranchCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalemanMappingInformation_CustomerBranch].Controls[0] as TextBox));
                }
            }
        }

        protected void txtCompany_TextChanged(object sender, EventArgs e)
        {
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            //DataRow My_DataRow;


            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSalemanMappingInformation_CompanyCode.ToString()), out My_DataRow);
            //(varGridEditableItem[pconst_grdSalemanMappingInformation_CompanyID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            //(varGridEditableItem[pconst_grdSalemanMappingInformation_CompanyCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            //(varGridEditableItem[pconst_grdSalemanMappingInformation_Company].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            //ViewState["SearchComponentButtonClicked"] = false;
            //hdfSearchComponent.Value = "";

            //if (((varGridEditableItem[pconst_grdSalemanMappingInformation_CompanyID].Controls[0] as RadNumericTextBox).Text) != "")
            //{
            //    if (objLogin_Information.MultiLanguageSupported == true)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalemanMappingInformation_CustomerBranchCode].Controls[0] as TextBox));
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalemanMappingInformation_CustomerBranchCode].Controls[0] as TextBox));
            //    }
            //}
            //else
            //{
            //    if (objLogin_Information.MultiLanguageSupported == true)
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalemanMappingInformation_CompanyCode].Controls[0] as TextBox));
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalemanMappingInformation_CompanyCode].Controls[0] as TextBox));
            //    }
            //}
        }

        protected void txtSalesOrganizationCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), pconst_grdSalemanMappingInformation_SalesOrganizationCode.ToString(), out My_DataRow,
                Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), objLogin_Information.LoginOrganizationUnitID, 0, (sender as TextBox).Text.ToString(), false, true, BL_Common.Common.Enum_SituationID.None);
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSalemanMappingInformation_SalesOrganizationCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdSalemanMappingInformation_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSalemanMappingInformation_SalesOrganizationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdSalemanMappingInformation_SalesOrganization].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
         //   hdfSearchComponent.Value = "";

            if (((varGridEditableItem[pconst_grdSalemanMappingInformation_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalemanMappingInformation_SalesManEmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalemanMappingInformation_SalesManEmployee].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalemanMappingInformation_SalesOrganizationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalemanMappingInformation_SalesOrganization].Controls[0] as TextBox));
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
                
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalemanMappingInformation_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdSalemanMappingInformation_CustomerBranchCode.ToString()))
                        {
                            txtCustomerBranch_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_CustomerBranchCode].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdSalemanMappingInformation_CustomerBranch.ToString()))
                        {
                            txtCustomerBranch_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_CustomerBranch].Controls[0] as TextBox), e);
                        }
                    }

                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalemanMappingInformation_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdSalemanMappingInformation_SalesOrganizationCode.ToString()))
                        {
                            txtSalesOrganizationCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesOrganizationCode].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdSalemanMappingInformation_SalesOrganization.ToString()))
                        {
                            txtSalesOrganizationCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesOrganization].Controls[0] as TextBox), e);
                        }
                    }

                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalemanMappingInformation_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdSalemanMappingInformation_SalesManEmployeeCode.ToString()))
                        {
                            txtSalesManEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesManEmployeeCode].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdSalemanMappingInformation_SalesManEmployee.ToString()))
                        {
                            txtSalesManEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSalemanMappingInformation_SalesManEmployee].Controls[0] as TextBox), e);
                        }
                    }

                }
            }
        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomercode_TextChanged(sender, e);
        }

        protected void imgbtnCompany_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanycode_TextChanged(sender, e);
        }

        protected void txtCustomercode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomercode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomercode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomercode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomercode.ID, out My_DataRow);
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomercode.Text = My_DataRow["Code"].ToString();
            txtCustomerdescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            ViewState["CustomerID"] = hdfCustomerID.Value;
            if (hdfCustomerID.Value != "")
            {
                btnSearch_Click(sender, e);
            }
            else
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
            }
        }

        protected void txtCompanycode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanycode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanycode.ID, out My_DataRow);

            hdfCompanyID.Value = My_DataRow["ID"].ToString();
            txtCompanycode.Text = My_DataRow["Code"].ToString();
            txtCompanydescription.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (hdfCompanyID.Value != "")
            {
                if (hdfCustomerID.Value != "")
                {
                    btnSearch_Click(sender, e);
                }
                else
                {
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomercode);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            }

            
        }

        protected void txtSalesManEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSalemanMappingInformation_SalesManEmployeeCode.ToString()), out My_DataRow);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSalemanMappingInformation_SalesManEmployeeCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdSalemanMappingInformation_SalesManEmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSalemanMappingInformation_SalesManEmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdSalemanMappingInformation_SalesManEmployee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
          //  hdfSearchComponent.Value = "";

            if (((varGridEditableItem[pconst_grdSalemanMappingInformation_SalesManEmployeeID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalemanMappingInformation_EffectiveFrom].Controls[0] as RadDatePicker));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalemanMappingInformation_SalesManEmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalemanMappingInformation_SalesManEmployee].Controls[0] as TextBox));
                }
            }
        }


        //protected void calEffectiveFrom_SelectionChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    PopupControlExtender pceEffectiveFrom = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceEffectiveFrom");
        //    pceEffectiveFrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (sender as Calendar).SelectedDate.ToShortDateString()));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdSalemanMappingInformation_EffectiveTo].FindControl("txtEffectiveTo") as TextBox));
        //}

        //protected void txtEffectiveFrom_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";

        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdSalemanMappingInformation_EffectiveTo].FindControl("txtEffectiveTo") as TextBox));
        //            (itm[pconst_grdSalemanMappingInformation_EffectiveFrom].FindControl("calEffectiveFrom") as Calendar).SelectedDate = varSelectedDate;
        //            (itm[pconst_grdSalemanMappingInformation_EffectiveFrom].FindControl("calEffectiveFrom") as Calendar).VisibleDate = varSelectedDate;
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
        //    pceEffectiveTo.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (sender as Calendar).SelectedDate.ToShortDateString()));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdSalemanMappingInformation_EffectiveTo].FindControl("txtEffectiveTo") as TextBox));

        //}

        //protected void txtEffectiveTo_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    try
        //    {
        //        GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";

        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdSalemanMappingInformation_EffectiveTo].FindControl("txtEffectiveTo") as TextBox));
        //            (itm[pconst_grdSalemanMappingInformation_EffectiveTo].FindControl("calEffectiveTo") as Calendar).SelectedDate = varSelectedDate;
        //            (itm[pconst_grdSalemanMappingInformation_EffectiveTo].FindControl("calEffectiveTo") as Calendar).VisibleDate = varSelectedDate;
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
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdSalemanMappingInformation_EffectiveFrom].FindControl("txtEffectiveFrom") as TextBox));
        //}
        //protected void calEffectiveTo_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        //{
        //    Page page = HttpContext.Current.CurrentHandler as Page;

        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdSalemanMappingInformation_EffectiveTo].FindControl("txtEffectiveTo") as TextBox));

        //}
    }
}
