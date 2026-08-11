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


namespace DentaSoft.Admin
{
    public partial class pg_Admin_MUserSalesAreaMapping : System.Web.UI.Page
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
        const string pconst_grd_Createdby = "Createdby";
        const string pconst_grd_CreationDate = "CreationDate";


        const int pconst_grd_grdSalesAreaMapping_ColIndex_OrganizationUnit1 = 3;
        const int pconst_grd_grdSalesAreaMapping_ColIndex_Company1 = 7;

        const int pconst_grd_grdSalesAreaMapping_ColIndex_Select = 0;
        const int pconst_grd_grdSalesAreaMapping_ColIndex_OrganizationUnitCode = 1;
        const int pconst_grd_grdSalesAreaMapping_ColIndex_OrganizationUnit = 2;
        const int pconst_grd_grdSalesAreaMapping_ColIndex_OrganizationUnitID = 4;
        const int pconst_grd_grdSalesAreaMapping_ColIndex_CompanyCode = 5;
        const int pconst_grd_grdSalesAreaMapping_ColIndex_Company = 6;
        const int pconst_grd_grdSalesAreaMapping_ColIndex_ModuleId = 9;
        const int pconst_grd_grdSalesAreaMapping_ColIndex_Createdby = 10;
        const int pconst_grd_grdSalesAreaMapping_ColIndex_CreationDate = 11;
        const int pconst_grd_grdSalesAreaMapping_ColIndex_CompanyID = 8;


        //New Added Code

        //*** Changes required if module is different
        WS_DentaSoft.WS_Admin objWS_Admin;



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
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["User_SalesAreaMapping"] as DataSet).Tables[0], pconst_grd_Select) == true)
                {
                    ViewState["ScreenInEditMode"] = true;
                }
                else
                {
                    ViewState["ScreenInEditMode"] = false;
                }
                //Set_Operation_Button();
                //for delete button satatus
                if ((Session["User_SalesAreaMapping"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    DataRow[] dr = (Session["User_SalesAreaMapping"] as DataSet).Tables[0].Select("Select=true");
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        //#region Set_Operation_Button

        //private void Set_Operation_Button()
        //{
        //    try
        //    {
        //        BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Common_AvailiblityRule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Common_AvailiblityRule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);

        //        //Set_Navigate_Button();
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
        //        throw ex;
        //    }
        //}

        //#endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                // BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_MCustomer_DataSet"] as DataSet) == null ? null : (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        //#region Set_Validator_Message

        //private void Set_Validator_Error_Message()
        //{
        //    try
        //    {
        //        //*** Screen wise changes
        //        rqfvCode.ErrorMessage = (Session["Common_AvailiblityRule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
        //        //rqfvDescription.ErrorMessage = (Session["Common_AvailiblityRule_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();

        //        //$$$ If code generation setting is automatic.
        //        //if ((bool)ViewState["AutomaticNumberingSystem"] == true)
        //        //{
        //        //    rqfvCode.Enabled = false;
        //        //}
        //        //*** Screen wise changes
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
        //        throw ex;
        //    }
        //}

      //  #endregion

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

        private void Set_Grid_Value_From_DataSet(short varSoftwareSubComponentID, int varUserID, byte varLoginLanguageID)
        {
            try
            {
                if (Search_Detail_Information(varSoftwareSubComponentID, varUserID, varLoginLanguageID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdSalesAreaMapping.VirtualItemCount = (Session["User_SalesAreaMapping"] as DataSet).Tables[0].Rows.Count;
                    grdSalesAreaMapping.DataSource = (DataSet)Session["User_SalesAreaMapping"];
                    grdSalesAreaMapping.DataBind();

                    ViewState["OrganizationMapping_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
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
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    txtCode.Text = Request.QueryString["Code"].ToString();
                    txtDescription.Text = Request.QueryString["Description"].ToString();

                   // SQL_MyScreenInitialInformation_DataSet = objWS_Admin.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCommon_AvailiblityRule, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                   // Session["Common_AvailiblityRule_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                  //  BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCommon_AvailiblityRule, hlnkHelp);
                    ViewState["DataSet_RowCounter"] = -1;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                 //   Set_Validator_Error_Message();

                    ViewState["OrganizationMapping_Edit_Row"] = true;
                    Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["SSCID"]), Convert.ToInt32(ViewState["ID"]), objLogin_Information.LoginLanguageID);
                  
                    //if (Request.QueryString["SSCID"] != null && Request.QueryString["ModuleID"] != null)
                    //{
                    //    ViewState["SSCID"] = Request.QueryString["SSCID"];
                    //    ViewState["ID"] = Request.QueryString["ModuleID"];
                    //    hdfSupplierID.Value = Request.QueryString["ModuleID"].ToString();
                    //    hdfSSCID.Value = Request.QueryString["SSCID"].ToString();
                    //    Set_Control_Value_From_DataSet();
                    //    //Set_Grid_Value_From_DataSet(Convert.ToInt16(ViewState["SSCID"]), Convert.ToInt32(ViewState["ID"]), objLogin_Information.LoginLanguageID);
                    //}
                    //Set_Atribute_For_Search_Component_And_Link_Window();
                    //Set_Operation_Button();

                    //if (objLogin_Information.MultiLanguageSupported == false || objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    //{
                    //    grdSalesAreaMapping.Columns[pconst_grd_grdSalesAreaMapping_ColIndex_OrganizationUnit1].Visible = false;
                    //    grdSalesAreaMapping.Columns[pconst_grd_grdSalesAreaMapping_ColIndex_Company1].Visible = false;
                    //    grdSalesAreaMapping.Columns[pconst_grd_grdSalesAreaMapping_ColIndex_OrganizationUnitCode].Visible = false;
                    //    grdSalesAreaMapping.Columns[pconst_grd_grdSalesAreaMapping_ColIndex_CompanyCode].Visible = false;

                    //}
                    //else
                    //{
                    //    grdSalesAreaMapping.Columns[pconst_grd_grdSalesAreaMapping_ColIndex_OrganizationUnit1].Visible = true;
                    //    grdSalesAreaMapping.Columns[pconst_grd_grdSalesAreaMapping_ColIndex_Company1].Visible = true;
                    //    grdSalesAreaMapping.Columns[pconst_grd_grdSalesAreaMapping_ColIndex_OrganizationUnitCode].Visible = true;
                    //    grdSalesAreaMapping.Columns[pconst_grd_grdSalesAreaMapping_ColIndex_CompanyCode].Visible = true;
                    //}


                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Admin = null;

                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["User_SalesAreaMapping"] != null))
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_Admin = new WS_DentaSoft.WS_Admin();

                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                        string varSalesOrganizationIDCode = "";
                        int varError_Number = 0;
                        try
                        {


                            varError_Number = objWS_Admin.Save_SalesArea_Detail_Information(Convert.ToInt16(hdfSupplierID.Value), objLogin_Information.LoginUserID, (DataSet)Session["User_SalesAreaMapping"]);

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
                        catch
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        finally
                        {
                            objWS_Admin = null;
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

                objWS_Admin = new WS_DentaSoft.WS_Admin();
                for (int i = 0; i < (Session["User_SalesAreaMapping"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    (Session["User_SalesAreaMapping"] as DataSet).Tables[0].Rows[i][pconst_grd_Select] = false;
                }
                //int varError_Number = objWS_Admin.Common_AvailiblityRule_Insert(Convert.ToInt16(hdfSSCID.Value), Convert.ToInt32(hdfSupplierID.Value), objLogin_Information.LoginLanguageID, (DataSet)Session["User_SalesAreaMapping"]);

                //if (varError_Number == 0)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString());
                //    Set_Control_Value_From_DataSet();
                //}
            }
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(short varSoftwareSubComponentID, int varUserID, byte varLoginLanguageID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_Admin.Search_User_SalesAreaDetail_Information(varSoftwareSubComponentID, varUserID);
                Session["User_SalesAreaMapping"] = SQL_MyDataSet_Detail_Information;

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
                SQL_MyDataSet_Detail_Information = (DataSet)Session["User_SalesAreaMapping"];

                for (int i = 0; i < grdSalesAreaMapping.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select] = (grdSalesAreaMapping.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                }

                Session["User_SalesAreaMapping"] = SQL_MyDataSet_Detail_Information;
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
            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["User_SalesAreaMapping"] as DataSet).Tables[0], pconst_grd_Select) == false)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                grdSalesAreaMapping.Focus();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdSalesAreaMapping_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSalesAreaMapping, e);

            if (Convert.ToInt16(hdfSSCID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSSCID.Value) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer)
                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSalesAreaMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);


            //if (Convert.ToInt16(hdfSSCID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSSCID.Value) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)
            //    BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSalesAreaMapping, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdSalesAreaMapping);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //multilanguage
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    (item[pconst_grdSalesAreaMapping_EmployeeCode].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ",'" + HttpUtility.UrlEncode(pconst_grdSalesAreaMapping_EmployeeCode.ToString()) + "')");
                //    //string varReason = "" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_AvailiblityRule_LeaveReason + "," + (byte)objLogin_Information.OrganizationLanguageID + "," + (byte)objLogin_Information.LoginLanguageID + ", 0," + (item[pconst_grdSalesAreaMapping_LeaveReasonUserDefineTypeCode].Controls[0] as TextBox).Text.Trim() + "," + (item[pconst_grdSalesAreaMapping_LeaveReasonUserDefineTypeCode].Controls[0] as TextBox).Text.Trim() + " , false, false";
                //    //(item[pconst_grdSalesAreaMapping_LeaveReasonUserDefineTypeCode].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window_ElsePart(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Administrator) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype) + ",'" + HttpUtility.UrlEncode(pconst_grdSalesAreaMapping_LeaveReasonUserDefineTypeCode.ToString()) + "', '" + varReason + "')");
                //}
                //else
                //{
                //    (item[pconst_grdSalesAreaMapping_Employee].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ",'" + HttpUtility.UrlEncode(pconst_grdSalesAreaMapping_EmployeeCode.ToString()) + "')");
                //    //(item[pconst_grdReferenceDocItemDetails_Employee].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ",'" + HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_EmployeeCode.ToString()) + "')");
                //    //string varReason = "" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_AvailiblityRule_LeaveReason + "," + (byte)objLogin_Information.OrganizationLanguageID + "," + (byte)objLogin_Information.LoginLanguageID + ", 0," + (item[pconst_grdSalesAreaMapping_LeaveReasonUserDefineTypeCode].Controls[0] as TextBox).Text.Trim() + "," + (item[pconst_grdSalesAreaMapping_LeaveReasonUserDefineTypeCode].Controls[0] as TextBox).Text.Trim() + ",false,false";
                //    //(item[pconst_grdSalesAreaMapping_LeaveReasonUserDefineType].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window_ElsePart(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Administrator) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype) + ",'" + HttpUtility.UrlEncode(pconst_grdSalesAreaMapping_LeaveReasonUserDefineTypeCode.ToString()) + "', '" + varReason + "')");
                //}

            }
        }

        //New Added Code
        protected void grdSalesAreaMapping_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["OrganizationMapping_Edit_Row"] == true)
            {
                for (int i = 0; i < grdSalesAreaMapping.Items.Count; i++)
                {
                    grdSalesAreaMapping.Items[i].Edit = true;
                }
                grdSalesAreaMapping.Rebind();
                SetSelectColumn();
                ViewState["OrganizationMapping_Edit_Row"] = false;
            }
        }

        private void SetSelectColumn()
        {
            // for applicable to 
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["User_SalesAreaMapping"] as DataSet;
            for (int i = 0; i < grdSalesAreaMapping.MasterTableView.Items.Count; i++)
            {
                (grdSalesAreaMapping.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select]);

            }
        }

        protected void grdSalesAreaMapping_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdSalesAreaMapping_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdSalesAreaMapping.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdSalesAreaMapping.MasterTableView.Items)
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
                        }
                        ViewState["ID"] = hdfSupplierID.Value;
                        if (ViewState["ID"] != null && hdfSupplierID.Value != "")
                        {
                            Set_Control_Value_From_DataSet();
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
    }
}
