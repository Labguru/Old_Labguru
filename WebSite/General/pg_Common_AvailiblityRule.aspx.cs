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
using System.Collections;


namespace DentaSoft.General
{
    public partial class pg_Common_AvailiblityRule : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_MSalesOrganization = 0;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grd_Select = "Select";
        const string pconst_grd_OrganizationUnit = "OrganizationUnit";
        const string pconst_grd_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grd_OrganizationUnit1 = "OrganizationUnit1";
        const string pconst_grd_OrganizationUnitCode = "OrganizationUnitCode";

        const string pconst_grd_Company = "Company";
        const string pconst_grd_CompanyID = "CompanyID";
        const string pconst_grd_Company1 = "Company1";
        const string pconst_grd_CompanyCode = "CompanyCode";

        const string pconst_grd_ModuleID = "ModuleID";

        const string pconst_grd_SaleType = "SaleType";
        const string pconst_grd_SaleTypeID = "SaleTypeID";


        const string pconst_grd_Createdby = "Createdby";
        const string pconst_grd_CreationDate = "CreationDate";

        const string pconst_grd_SaleTypeGroup = "SaleTypeGroup";
        const string pconst_grd_SaleTypeGroupID = "SaleTypeGroupID";

        const string pconst_grd_CostCenter = "CostCenter";
        const string pconst_grd_CostCenterID = "CostCenterID";
        const string pconst_grd_IsDefaultOU = "IsDefaultOU";

        const int pconst_grd_grdOrganizationMapping_ColIndex_OrganizationUnit1 = 3;
        const int pconst_grd_grdOrganizationMapping_ColIndex_Company1 = 7;

        const int pconst_grd_grdOrganizationMapping_ColIndex_Select = 0;
        const int pconst_grd_grdOrganizationMapping_ColIndex_OrganizationUnitCode = 1;
        const int pconst_grd_grdOrganizationMapping_ColIndex_OrganizationUnit = 2;
        const int pconst_grd_grdOrganizationMapping_ColIndex_OrganizationUnitID = 4;
        const int pconst_grd_grdOrganizationMapping_ColIndex_CompanyCode = 5;
        const int pconst_grd_grdOrganizationMapping_ColIndex_Company = 6;
        const int pconst_grd_grdOrganizationMapping_ColIndex_ModuleId = 9;
        const int pconst_grd_grdOrganizationMapping_ColIndex_SaleType = 10;
        const int pconst_grd_grdOrganizationMapping_ColIndex_SaleTypeID = 11;

        const int pconst_grd_grdOrganizationMapping_ColIndex_Createdby = 12;
        const int pconst_grd_grdOrganizationMapping_ColIndex_CreationDate = 13;
        const int pconst_grd_grdOrganizationMapping_ColIndex_CompanyID = 14;

        const int pconst_grd_grdOrganizationMapping_ColIndex_SaleTypeGroup = 15;
        const int pconst_grd_grdOrganizationMapping_ColIndex_SaleTypeGroupID = 16;

        const int pconst_grd_grdOrganizationMapping_ColIndex_CostCenter = 17;
        const int pconst_grd_grdOrganizationMapping_ColIndex_CostCenterCode = 18;
        const int pconst_grd_grdOrganizationMapping_ColIndex_IsDefaultOU = 19;
        const int pconst_grd_grdOrganizationMapping_ColIndex_CostCenterID = 20;
        


        //New Added Code

        //*** Changes required if module is different
        WS_DentaSoft.WS_General objWS_General;



        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                //Grid New Code

                Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["SSCID"]), Convert.ToInt32(ViewState["ID"]), objLogin_Information.LoginLanguageID);
                //Grid New Code
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["Common_AvailiblityRule"] as DataSet).Tables[0], pconst_grd_Select) == true)
                {
                    ViewState["ScreenInEditMode"] = true;
                }
                else
                {
                    ViewState["ScreenInEditMode"] = false;
                }
                Set_Operation_Button();
                //for delete button satatus
                if ((ViewState["Common_AvailiblityRule"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    DataRow[] dr = (ViewState["Common_AvailiblityRule"] as DataSet).Tables[0].Select("Select=true");
                    if (dr.Length != 0)
                    {
                        btnDelete.Enabled = true;
                    }
                    else
                    {
                        btnDelete.Enabled = false;
                    }
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Common_AvailiblityRule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Common_AvailiblityRule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);

                //Set_Navigate_Button();
            }
            catch(Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                // BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_MCustomer_DataSet"] as DataSet) == null ? null : (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["Common_AvailiblityRule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvDescription.ErrorMessage = (Session["Common_AvailiblityRule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();

                //$$$ If code generation setting is automatic.
                //if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                //{
                //    rqfvCode.Enabled = false;
                //}
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            if (Convert.ToInt16(hdfSSCID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSSCID.Value) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer)
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCode, txtCode.ID, imgbtnSearchCode.ID, "", 0, "");
            }
            if (Convert.ToInt16(hdfSSCID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSSCID.Value) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier)
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, txtCode, txtCode.ID, imgbtnSearchCode.ID, "", 0, "");
            }
        }

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(short varSoftwareSubComponentID, int varModuleID, byte varLoginLanguageID)
        {
            try
            {
                if (Search_Detail_Information(varSoftwareSubComponentID, varModuleID, varLoginLanguageID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdOrganizationMapping.VirtualItemCount = (ViewState["Common_AvailiblityRule"] as DataSet).Tables[0].Rows.Count;
                    grdOrganizationMapping.DataSource = (DataSet)ViewState["Common_AvailiblityRule"];
                    grdOrganizationMapping.DataBind();

                    ViewState["OrganizationMapping_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_General = new WS_DentaSoft.WS_General();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    txtCode.Text = Request.QueryString["Code"].ToString();
                    txtDescription.Text = Request.QueryString["Description"].ToString();

                    SQL_MyScreenInitialInformation_DataSet = objWS_General.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCommon_AvailiblityRule, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Common_AvailiblityRule_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCommon_AvailiblityRule, hlnkHelp);
                    ViewState["DataSet_RowCounter"] = -1;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    Set_Validator_Error_Message();

                    ViewState["OrganizationMapping_Edit_Row"] = true;
                    if (Request.QueryString["SSCID"] != null && Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["SSCID"] = Request.QueryString["SSCID"];
                        ViewState["ID"] = Request.QueryString["ModuleID"];
                        hdfSupplierID.Value = Request.QueryString["ModuleID"].ToString();
                        hdfSSCID.Value = Request.QueryString["SSCID"].ToString();
                        Set_Control_Value_From_DataSet();
                        //Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["SSCID"]), Convert.ToInt32(ViewState["ID"]), objLogin_Information.LoginLanguageID);
                    }
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    //Set_Operation_Button();
                    if (hdfSSCID.Value == "3008")
                    {
                        grdOrganizationMapping.Columns[pconst_grd_grdOrganizationMapping_ColIndex_SaleTypeGroup].Visible = true;
                    }
                    else
                    {
                        grdOrganizationMapping.Columns[pconst_grd_grdOrganizationMapping_ColIndex_SaleTypeGroup].Visible = false;
                    }

                    if (objLogin_Information.MultiLanguageSupported == false || objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {
                        grdOrganizationMapping.Columns[pconst_grd_grdOrganizationMapping_ColIndex_OrganizationUnit1].Visible = false;
                        grdOrganizationMapping.Columns[pconst_grd_grdOrganizationMapping_ColIndex_Company1].Visible = false;
                        grdOrganizationMapping.Columns[pconst_grd_grdOrganizationMapping_ColIndex_OrganizationUnitCode].Visible = false;
                        grdOrganizationMapping.Columns[pconst_grd_grdOrganizationMapping_ColIndex_CompanyCode].Visible = false;
                    }
                    else
                    {
                        grdOrganizationMapping.Columns[pconst_grd_grdOrganizationMapping_ColIndex_OrganizationUnit1].Visible = true;
                        grdOrganizationMapping.Columns[pconst_grd_grdOrganizationMapping_ColIndex_Company1].Visible = true;
                        grdOrganizationMapping.Columns[pconst_grd_grdOrganizationMapping_ColIndex_OrganizationUnitCode].Visible = true;
                        grdOrganizationMapping.Columns[pconst_grd_grdOrganizationMapping_ColIndex_CompanyCode].Visible = true;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_General = null;

                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["Common_AvailiblityRule"] != null))
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_General = new WS_DentaSoft.WS_General();

                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                        string varSalesOrganizationIDCode = "";
                        int varError_Number = 0;
                        try
                        {


                            varError_Number = objWS_General.Common_AvailiblityRule_Insert(Convert.ToInt16(hdfSSCID.Value), Convert.ToInt32(hdfSupplierID.Value), objLogin_Information.LoginUserID, (DataSet)ViewState["Common_AvailiblityRule"]);

                            if (varError_Number == 0)
                            {
                                Search_Detail_Information(Convert.ToInt16(hdfSSCID.Value), Convert.ToInt32(hdfSupplierID.Value), objLogin_Information.LoginLanguageID);
                                Set_Control_Value_From_DataSet();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString() + " " + varSalesOrganizationIDCode;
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
                        }
                        finally
                        {
                            objWS_General = null;
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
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
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                objWS_General = new WS_DentaSoft.WS_General();
                for (int i = 0; i < (ViewState["Common_AvailiblityRule"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    (ViewState["Common_AvailiblityRule"] as DataSet).Tables[0].Rows[i][pconst_grd_Select] = false;
                }
                int varError_Number = objWS_General.Common_AvailiblityRule_Insert(Convert.ToInt16(hdfSSCID.Value), Convert.ToInt32(hdfSupplierID.Value), objLogin_Information.LoginLanguageID, (DataSet)ViewState["Common_AvailiblityRule"]);

                if (varError_Number == 0)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString());
                    Set_Control_Value_From_DataSet();
                }
            }
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(short varSoftwareSubComponentID, int varModuleID, byte varLoginLanguageID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_General = new WS_DentaSoft.WS_General();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_General.Common_AvailiblityRule_Search(varSoftwareSubComponentID, varModuleID, varLoginLanguageID);
                ViewState["Common_AvailiblityRule"] = SQL_MyDataSet_Detail_Information;

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    ViewState["Search_From_TextChange"] = false;
                }


                //Search_Component                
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

        #region Update_Into_Detail_DataSet
        //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();


            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_AvailiblityRule"];

                for (int i = 0; i < grdOrganizationMapping.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select] = (grdOrganizationMapping.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_IsDefaultOU] = (grdOrganizationMapping.Items[i]["CheckBoxTemplateColumnOU"].FindControl("chkSelectAllOU") as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdOrganizationMapping.PageSize * grdOrganizationMapping.CurrentPageIndex) + i][pconst_grd_SaleTypeID] = (grdOrganizationMapping.Items[i][pconst_grd_SaleTypeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdOrganizationMapping.Items[i][pconst_grd_SaleTypeID].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdOrganizationMapping.PageSize * grdOrganizationMapping.CurrentPageIndex) + i][pconst_grd_SaleType] = (grdOrganizationMapping.Items[i][pconst_grd_SaleType].Controls[0] as TextBox).Text;


                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdOrganizationMapping.PageSize * grdOrganizationMapping.CurrentPageIndex) + i][pconst_grd_SaleTypeGroupID] = (grdOrganizationMapping.Items[i][pconst_grd_SaleTypeGroupID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdOrganizationMapping.Items[i][pconst_grd_SaleTypeGroupID].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdOrganizationMapping.PageSize * grdOrganizationMapping.CurrentPageIndex) + i][pconst_grd_SaleTypeGroup] = (grdOrganizationMapping.Items[i][pconst_grd_SaleTypeGroup].Controls[0] as TextBox).Text;

                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdOrganizationMapping.PageSize * grdOrganizationMapping.CurrentPageIndex) + i][pconst_grd_CostCenterID] = (grdOrganizationMapping.Items[i][pconst_grd_CostCenterID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdOrganizationMapping.Items[i][pconst_grd_CostCenterID].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdOrganizationMapping.PageSize * grdOrganizationMapping.CurrentPageIndex) + i][pconst_grd_CostCenter] = (grdOrganizationMapping.Items[i][pconst_grd_CostCenter].Controls[0] as TextBox).Text;
                }
                ViewState["Common_AvailiblityRule"] = SQL_MyDataSet_Detail_Information;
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet DataSet_Common_AvailiblityRule = new DataSet();

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["Common_AvailiblityRule"] as DataSet).Tables[0], pconst_grd_Select) == false)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                grdOrganizationMapping.Focus();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            DataSet_Common_AvailiblityRule = (ViewState["Common_AvailiblityRule"] as DataSet);
            int isdefaultCount = 0;
            for (int i = 0; i < DataSet_Common_AvailiblityRule.Tables[0].Rows.Count; i++)
            {

                
                if (DataSet_Common_AvailiblityRule.Tables[0].Rows[i][pconst_grd_IsDefaultOU].ToString() == "True")
                {
                    isdefaultCount++;
                }
               
               
                if (Convert.ToInt16(hdfSSCID.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) && Convert.ToBoolean(DataSet_Common_AvailiblityRule.Tables[0].Rows[i][pconst_grd_Select]) == true)
                {
                    if (DataSet_Common_AvailiblityRule.Tables[0].Rows[i][pconst_grd_SaleTypeGroup].ToString() == "")
                    {
                        ajxmngr.Alert("Please Provide Selected OU Sale Type Group.");
                        //grdOrganizationMapping.Focus();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdOrganizationMapping.Items[i][pconst_grd_SaleType].Controls[0] as TextBox));
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (DataSet_Common_AvailiblityRule.Tables[0].Rows[i][pconst_grd_CostCenter].ToString() == "")
                    {
                        ajxmngr.Alert("Please Provide Cost Center.");
                        //grdOrganizationMapping.Focus();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdOrganizationMapping.Items[i][pconst_grd_CostCenter].Controls[0] as TextBox));
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }

            if (Convert.ToInt16(hdfSSCID.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
            {
                if (isdefaultCount > 1)
                {
                    ajxmngr.Alert("You Can Select Only One Default OU.");
                    grdOrganizationMapping.Focus();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (isdefaultCount == 0)
                {
                    ajxmngr.Alert("Please Select One Default OU");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdOrganizationMapping_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdOrganizationMapping, e);

            if (Convert.ToInt16(hdfSSCID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSSCID.Value) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer)
                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdOrganizationMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);


            //if (Convert.ToInt16(hdfSSCID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSSCID.Value) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)
            //    BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdOrganizationMapping, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdOrganizationMapping);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //multilanguage
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    (item[pconst_grdOrganizationMapping_EmployeeCode].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ",'" + HttpUtility.UrlEncode(pconst_grdOrganizationMapping_EmployeeCode.ToString()) + "')");
                //    //string varReason = "" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_AvailiblityRule_LeaveReason + "," + (byte)objLogin_Information.OrganizationLanguageID + "," + (byte)objLogin_Information.LoginLanguageID + ", 0," + (item[pconst_grdOrganizationMapping_LeaveReasonUserDefineTypeCode].Controls[0] as TextBox).Text.Trim() + "," + (item[pconst_grdOrganizationMapping_LeaveReasonUserDefineTypeCode].Controls[0] as TextBox).Text.Trim() + " , false, false";
                //    //(item[pconst_grdOrganizationMapping_LeaveReasonUserDefineTypeCode].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window_ElsePart(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Administrator) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype) + ",'" + HttpUtility.UrlEncode(pconst_grdOrganizationMapping_LeaveReasonUserDefineTypeCode.ToString()) + "', '" + varReason + "')");
                //}
                //else
                //{
                //    (item[pconst_grdOrganizationMapping_Employee].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ",'" + HttpUtility.UrlEncode(pconst_grdOrganizationMapping_EmployeeCode.ToString()) + "')");
                //    //(item[pconst_grdReferenceDocItemDetails_Employee].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ",'" + HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_EmployeeCode.ToString()) + "')");
                //    //string varReason = "" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_AvailiblityRule_LeaveReason + "," + (byte)objLogin_Information.OrganizationLanguageID + "," + (byte)objLogin_Information.LoginLanguageID + ", 0," + (item[pconst_grdOrganizationMapping_LeaveReasonUserDefineTypeCode].Controls[0] as TextBox).Text.Trim() + "," + (item[pconst_grdOrganizationMapping_LeaveReasonUserDefineTypeCode].Controls[0] as TextBox).Text.Trim() + ",false,false";
                //    //(item[pconst_grdOrganizationMapping_LeaveReasonUserDefineType].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window_ElsePart(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Administrator) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype) + ",'" + HttpUtility.UrlEncode(pconst_grdOrganizationMapping_LeaveReasonUserDefineTypeCode.ToString()) + "', '" + varReason + "')");
                //}
                //for (int i = 0; i < grdOrganizationMapping.Items.Count;i++)
                //{
                //    if ((item[pconst_grd_SaleType].Controls[0] as TextBox).Text == "")
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOrganizationMapping, i, pconst_grd_SaleType);
                //    }
                //}

            }
        }

        protected void grdOrganizationMapping_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["OrganizationMapping_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grd_SaleType].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grd_SaleType].Controls[0] as TextBox).TextChanged += new EventHandler(txtSaleTypeCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, ((e.Item as GridEditableItem)[pconst_grd_SaleType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grd_SaleType.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOrganizationMapping.ID);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, ((e.Item as GridEditableItem)[pconst_grd_SaleType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grd_SaleType.ToString()), hdfSearchComponent.ID, "", 0, "");

                ((e.Item as GridEditableItem)[pconst_grd_SaleTypeGroup].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grd_SaleTypeGroup].Controls[0] as TextBox).TextChanged += new EventHandler(txtSaleTypeGroupCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup, ((e.Item as GridEditableItem)[pconst_grd_SaleTypeGroup].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grd_SaleTypeGroup.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOrganizationMapping.ID);

                ((e.Item as GridEditableItem)[pconst_grd_SaleTypeGroup].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grd_SaleTypeGroup].Controls[0] as TextBox).TextChanged += new EventHandler(txtSaleTypeGroupCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup, ((e.Item as GridEditableItem)[pconst_grd_SaleTypeGroup].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grd_SaleTypeGroup.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOrganizationMapping.ID);


                //((e.Item as GridEditableItem)[pconst_grd_CostCenter].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grd_CostCenter].Controls[0] as TextBox).TextChanged += new EventHandler(txtCostCenter_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, ((e.Item as GridEditableItem)[pconst_grd_CostCenter].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grd_CostCenter.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOrganizationMapping.ID);

                ((e.Item as GridEditableItem)[pconst_grd_CostCenter].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grd_CostCenter].Controls[0] as TextBox).TextChanged += new EventHandler(txtCostCenter_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, ((e.Item as GridEditableItem)[pconst_grd_CostCenter].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grd_CostCenter.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOrganizationMapping.ID);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, ((e.Item as GridEditableItem)[pconst_grd_CostCenter].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grd_CostCenter.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdOrganizationMapping.ID);
            }
        }


        //New Added Code
        protected void grdOrganizationMapping_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["OrganizationMapping_Edit_Row"] == true)
            {
                for (int i = 0; i < grdOrganizationMapping.Items.Count; i++)
                {
                    grdOrganizationMapping.Items[i].Edit = true;
                }
                grdOrganizationMapping.Rebind();
                SetSelectColumn();
                ViewState["OrganizationMapping_Edit_Row"] = false;
            }
        }

        private void SetSelectColumn()
        {
            // for applicable to 
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = ViewState["Common_AvailiblityRule"] as DataSet;
            for (int i = 0; i < grdOrganizationMapping.MasterTableView.Items.Count; i++)
            {
                (grdOrganizationMapping.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select]);
                (grdOrganizationMapping.Items[i]["CheckBoxTemplateColumnOU"].FindControl("chkSelectAllOU") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_IsDefaultOU].ToString()==""?"False": SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_IsDefaultOU]);
                
            }
        }

        protected void grdOrganizationMapping_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdISDefaultOU_ToggleSelectedRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }
        protected void grdOrganizationMapping_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdOrganizationMapping.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAllOU") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdOrganizationMapping.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAllOU") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdISDefaultOU_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdOrganizationMapping.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdOrganizationMapping.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }
        
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCommon_AvailiblityRule);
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
                                #region cases

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierID);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            ViewState["Search_From_TextChange"] = true;
                                        }
                                        break;
                                    }

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierID);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            ViewState["Search_From_TextChange"] = true;
                                        }
                                        break;
                                    }
                                    #endregion
                            }
                            if (hdfSearchComponent.Value != "")
                            {
                                GridItemEventArgs e1 = (GridItemEventArgs)Session["OrganizationMapping_Row"];
                                if (varSearchComponent_Grid[2] == grdOrganizationMapping.ID)
                                {
                                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdOrganizationMapping.ID.ToString(), false);
                                    switch (Convert.ToInt16(varSearchComponent[1]))
                                    {

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType:
                                            {

                                                varControlArrayList.Add(grdOrganizationMapping.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_SaleTypeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add(grdOrganizationMapping.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_SaleType].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_23, varSearchComponent.Length);

                                                Session["OrganizationMapping_Row"] = null;
                                                hdfSearchComponent.Value = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdOrganizationMapping.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_SaleType].Controls[0] as TextBox));

                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup:
                                            {

                                                varControlArrayList.Add(grdOrganizationMapping.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_SaleTypeGroupID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add(grdOrganizationMapping.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_SaleTypeGroup].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_23, varSearchComponent.Length);
                                                
                                                Session["OrganizationMapping_Row"] = null;
                                                hdfSearchComponent.Value = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdOrganizationMapping.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_SaleTypeGroup].Controls[0] as TextBox));

                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter:
                                            {

                                                varControlArrayList.Add(grdOrganizationMapping.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_CostCenterID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add(grdOrganizationMapping.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_CostCenter].Controls[0] as TextBox);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_23, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_17, varSearchComponent.Length);
                                                Session["OrganizationMapping_Row"] = null;
                                                hdfSearchComponent.Value = "";
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_17, varSearchComponent.Length);

                                            }
                                            break;


                                    }

                                }
                            }
                        }
                        ViewState["ID"] = hdfSupplierID.Value;
                        if (ViewState["ID"] != null && hdfSupplierID.Value != "")
                        {
                            //Set_Control_Value_From_DataSet();
                        }
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }

        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow; //DataSet My_DataSet = new DataSet(); SqlDataAdapter My_SqlDataAdapter;


            if ((hdfSSCID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSSCID.Value) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                switch ((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(hdfSSCID.Value))
                {
                    case BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                        {
                            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
                            hdfSupplierID.Value = My_DataRow["ID"].ToString();
                            txtCode.Text = My_DataRow["Code"].ToString();
                            txtDescription.Text = My_DataRow["Description"].ToString();
                            ViewState["ID"] = My_DataRow["ID"].ToString();
                            if (My_DataRow["Description"].ToString() == "")
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                            }
                            ViewState["ImageButtonClicked"] = false;
                            break;
                        }

                    case BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier:
                        {
                            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, txtCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
                            hdfSupplierID.Value = My_DataRow["ID"].ToString();
                            txtCode.Text = My_DataRow["Code"].ToString();
                            txtDescription.Text = My_DataRow["Description"].ToString();
                            ViewState["ID"] = My_DataRow["ID"].ToString();
                            if (My_DataRow["Description"].ToString() == "")
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                            }
                            ViewState["ImageButtonClicked"] = false;
                            break;
                        }
                        //break;
                }
            }

            if (hdfSupplierID.Value != "")
            {
                ViewState["ID"] = hdfSupplierID.Value;
                Set_Control_Value_From_DataSet();
            }
            else
            {
                ViewState["ID"] = 0;
                Set_Control_Value_From_DataSet();
            }
        }

        protected void imgbtnSearchCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        protected void txtSaleTypeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            int varOrganizationUnitID = Convert.ToInt32((grdOrganizationMapping.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text);
            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grd_SaleType.ToString()), out My_DataRow, varOrganizationUnitID);

            (grdOrganizationMapping.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_SaleTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (grdOrganizationMapping.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_SaleType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdOrganizationMapping.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_SaleType].Controls[0] as TextBox));

        }

        protected void txtSaleTypeGroupCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            int varOrganizationUnitID = Convert.ToInt32((grdOrganizationMapping.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text);
            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grd_SaleTypeGroup.ToString()), out My_DataRow, varOrganizationUnitID);

            (grdOrganizationMapping.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_SaleTypeGroupID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (grdOrganizationMapping.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_SaleTypeGroup].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdOrganizationMapping.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_SaleTypeGroup].Controls[0] as TextBox));

        }
        protected void txtCostCenter_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grd_CostCenter.ToString()), out My_DataRow);
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grd_SaleTypeGroup.ToString()), out My_DataRow);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grd_CostCenter.ToString()), out My_DataRow);
            (grdOrganizationMapping.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_CostCenterID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (grdOrganizationMapping.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_CostCenter].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdOrganizationMapping.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grd_CostCenter].Controls[0] as TextBox));

        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridItemEventArgs e1 = (GridItemEventArgs)Session["OrganizationMapping_Row"];
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["ImageButtonClicked"] = true;
                e1 = (GridItemEventArgs)Session["OrganizationMapping_Row"];

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType))
                {
                    txtSaleTypeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grd_SaleType].Controls[0] as TextBox), e);

                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleTypeGroup))
                {
                    txtSaleTypeGroupCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grd_SaleTypeGroup].Controls[0] as TextBox), e);

                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter))
                {
                    txtCostCenter_TextChanged(((e1.Item as GridEditableItem)[pconst_grd_SaleTypeGroup].Controls[0] as TextBox), e);

                }
            }
        }
        protected void grdOrganizationMapping_ItemCommand(object source, GridCommandEventArgs e)
        {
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
                ViewState["Common_AvailiblityRule"] = null;
                ViewState["Common_AvailiblityRule"] = (Session["Common_AvailiblityRule_Original"] as DataSet).Copy();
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
                ViewState["OrganizationMapping_Edit_Row"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["OrganizationMapping_Edit_Row"] = true;
                        grdOrganizationMapping.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdOrganizationMapping.EditItems.Count != 0 || grdOrganizationMapping.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_AvailiblityRule"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_AvailiblityRule"];
                ViewState["Common_AvailiblityRule"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_AvailiblityRule"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdOrganizationMapping.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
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
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdOrganizationMapping.ID)
                                {
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                }
                                ViewState["Common_AvailiblityRule"] = SQL_MyDataSet_Detail_Information;
                                grdOrganizationMapping.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdOrganizationMapping.ID)
                                {
                                    //DataSet_Row[pconst_grd_Select] = true;
                                }
                                ViewState["Common_AvailiblityRule"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdOrganizationMapping.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Common_AvailiblityRule"];
                    if (e.Item.OwnerGridID == grdOrganizationMapping.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grd_Select] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grd_Select].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grd_Select].ToString()));
                    }
                    ViewState["Common_AvailiblityRule"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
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
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (varColumnUniqueName == pconst_grd_SaleType)
                {
                    ajxmngr.Alert((ViewState["PP_TJobDispatch_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdOrganizationMapping, varItemIndex, pconst_grd_SaleType);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOrganizationMapping);
            }
        }

    }
}
