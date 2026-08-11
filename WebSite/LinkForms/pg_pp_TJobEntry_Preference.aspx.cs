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


namespace DentaSoft.LinkForms
{
    public partial class pg_pp_TJobEntry_Preference : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_MSalesOrganization = 0;
        public List<BL_Common.PP_TJobEntry_Preference1> ViewStateOtherInfo
        {
            get
            {
                return ViewState["ViewStateOtherInfo"] as List<BL_Common.PP_TJobEntry_Preference1>;
            }
            set
            {
                ViewState["ViewStateOtherInfo"] = value;
            }
        }

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grd_Select = "Select";
        const string pconst_grd_TaxID = "TaxID";
        const string pconst_grd_Code = "Code";
        const string pconst_grd_Percentage = "Percentage";
        const string pconst_grd_ModuleID = "ModuleID";
        const string pconst_grd_Createdby = "Createdby";
        const string pconst_grd_CreationDate = "CreationDate";

        
        const int pconst_grd_grdMapCustomerTax_ColIndex_Select = 0;
        const int pconst_grd_grdMapCustomerTax_ColIndex_Code = 1;
        const int pconst_grd_grdMapCustomerTax_ColIndex_TaxID = 2;
        const int pconst_grd_grdMapCustomerTax_ColIndex_Percentage = 3;
        const int pconst_grd_grdMapCustomerTax_ColIndex_ModuleId = 4;
        const int pconst_grd_grdMapCustomerTax_ColIndex_Createdby = 5;
        const int pconst_grd_grdMapCustomerTax_ColIndex_CreationDate = 6;
        


        //New Added Code

        //*** Changes required if module is different
        //WS_DentaSoft.WS_General objWS_ProductionPlanning;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;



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

                //Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value));
                //Grid New Code
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["PP_TJobEntry_Preference"] as DataSet).Tables[0], pconst_grd_Select) == true)
                {
                    ViewState["ScreenInEditMode"] = true;
                }
                else
                {
                    ViewState["ScreenInEditMode"] = false;
                }
                Set_Operation_Button();
                //for delete button satatus
                if ((Session["PP_TJobEntry_Preference"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    DataRow[] dr = (Session["PP_TJobEntry_Preference"] as DataSet).Tables[0].Select("Select=true");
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

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["PP_TJobEntry_Preference_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["PP_TJobEntry_Preference_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);

                //Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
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
                //rqfvCode.ErrorMessage = (Session["PP_TJobEntry_Preference_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvDescription.ErrorMessage = (Session["PP_TJobEntry_Preference_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();

                //$$$ If code generation setting is automatic.
                //if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                //{
                //    rqfvCode.Enabled = false;
                //}
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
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

        private void Set_Grid_Value_From_DataSet(int varCustomerID, int varCustomerCustomer,int varDoctorID)
        {
            try
            {
                if (Search_Detail_Information(varCustomerID, varCustomerCustomer, varDoctorID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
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
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    hdfCustomerID.Value = Request.QueryString["CustomerID"].ToString();
                    hdfBranchCustomerID.Value = Request.QueryString["CustomerBranchID"].ToString();
                    hdfDoctorID.Value = Request.QueryString["DoctorID"].ToString();

                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Preference, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["PP_TJobEntry_Preference_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Preference, hlnkHelp);
                    ViewState["DataSet_RowCounter"] = -1;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    Set_Validator_Error_Message();

                    ViewState["OrganizationMapping_Edit_Row"] = true;

                    if (Request.QueryString["CustomerID"] != null && Request.QueryString["DoctorID"] != null)
                    {
                        //Set_Control_Value_From_DataSet();
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value), Convert.ToInt32(hdfBranchCustomerID.Value), Convert.ToInt32(hdfDoctorID.Value));
                    }
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    
                    //Set_Operation_Button();

                    if (objLogin_Information.MultiLanguageSupported == false || objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {
                        //grdMapCustomerTax.Columns[pconst_grd_grdMapCustomerTax_ColIndex_OrganizationUnit1].Visible = false;
                        //grdMapCustomerTax.Columns[pconst_grd_grdMapCustomerTax_ColIndex_Company1].Visible = false;
                        //grdMapCustomerTax.Columns[pconst_grd_grdMapCustomerTax_ColIndex_OrganizationUnitCode].Visible = false;
                        //grdMapCustomerTax.Columns[pconst_grd_grdMapCustomerTax_ColIndex_CompanyCode].Visible = false;

                    }
                    else
                    {
                        //grdMapCustomerTax.Columns[pconst_grd_grdMapCustomerTax_ColIndex_OrganizationUnit1].Visible = true;
                        //grdMapCustomerTax.Columns[pconst_grd_grdMapCustomerTax_ColIndex_Company1].Visible = true;
                        //grdMapCustomerTax.Columns[pconst_grd_grdMapCustomerTax_ColIndex_OrganizationUnitCode].Visible = true;
                        //grdMapCustomerTax.Columns[pconst_grd_grdMapCustomerTax_ColIndex_CompanyCode].Visible = true;
                    }


                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;

                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string varSalesOrganizationIDCode = "";
            int varError_Number = 0;
            Update_OtherDetail_Dataset();
            try
            {

                varError_Number = objWS_ProductionPlanning.Common_EntryPref_Insert(Convert.ToInt32(hdfCustomerID.Value), Convert.ToInt32(hdfBranchCustomerID.Value), Convert.ToInt32(hdfDoctorID.Value), objLogin_Information.LoginUserID, ViewStateOtherInfo);

                if (varError_Number == 0)
                {
                    Search_Detail_Information(Convert.ToInt32(hdfCustomerID.Value), Convert.ToInt32(hdfBranchCustomerID.Value), Convert.ToInt32(hdfDoctorID.Value));
                   // Set_Control_Value_From_DataSet();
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
                objWS_ProductionPlanning = null;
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

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                for (int i = 0; i < (Session["PP_TJobEntry_Preference"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    (Session["PP_TJobEntry_Preference"] as DataSet).Tables[0].Rows[i][pconst_grd_Select] = false;
                }
                int varError_Number = objWS_ProductionPlanning.Common_AvailiblityRule_Insert(Convert.ToInt32(hdfCustomerID.Value), objLogin_Information.LoginLanguageID, (DataSet)Session["PP_TJobEntry_Preference"]);

                if (varError_Number == 0)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString());
                    Set_Control_Value_From_DataSet();
                }
            }
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varCustomerID ,int varCustomerCustomer,int varDoctorID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataTable dt = new DataTable();
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                
                //*** Screen wise changes for parameter
                ViewStateOtherInfo = objWS_ProductionPlanning.Common_EntryPref_Search(varCustomerID, varCustomerCustomer, varDoctorID);
                Session["PP_TJobEntry_Preference"] = SQL_MyDataSet_Detail_Information;

                //List<BL_Common.PP_TJobEntry_Preference> ViewStateOtherInfo = BL_Common.Helper.DataTableToList<BL_Common.PP_TJobEntry_Preference>(dt);

                Set_OtherDetail_Dataset();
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
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TJobEntry_Preference"];

                //for (int i = 0; i < grdMapCustomerTax.Items.Count; i++)
                //{
                //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select] = (grdMapCustomerTax.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                //}

                Session["PP_TJobEntry_Preference"] = SQL_MyDataSet_Detail_Information;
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
            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["PP_TJobEntry_Preference"] as DataSet).Tables[0], pconst_grd_Select) == false)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //grdMapCustomerTax.Focus();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        //protected void grdMapCustomerTax_ItemDataBound(object sender, GridItemEventArgs e)
        //{
        //    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdMapCustomerTax, e);

        //    if (Convert.ToInt16(hdfSSCID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSSCID.Value) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer)
        //        BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdMapCustomerTax, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);


        //    //if (Convert.ToInt16(hdfSSCID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSSCID.Value) == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier)
        //    //    BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdMapCustomerTax, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

        //    BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdMapCustomerTax);
        //    if (e.Item is GridEditableItem && e.Item.IsInEditMode)
        //    {
        //        GridEditableItem item = (GridEditableItem)e.Item;
        //        //multilanguage
        //        //if (objLogin_Information.MultiLanguageSupported == true)
        //        //{
        //        //    (item[pconst_grdMapCustomerTax_EmployeeCode].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ",'" + HttpUtility.UrlEncode(pconst_grdMapCustomerTax_EmployeeCode.ToString()) + "')");
        //        //    //string varReason = "" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_AvailiblityRule_LeaveReason + "," + (byte)objLogin_Information.OrganizationLanguageID + "," + (byte)objLogin_Information.LoginLanguageID + ", 0," + (item[pconst_grdMapCustomerTax_LeaveReasonUserDefineTypeCode].Controls[0] as TextBox).Text.Trim() + "," + (item[pconst_grdMapCustomerTax_LeaveReasonUserDefineTypeCode].Controls[0] as TextBox).Text.Trim() + " , false, false";
        //        //    //(item[pconst_grdMapCustomerTax_LeaveReasonUserDefineTypeCode].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window_ElsePart(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Administrator) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype) + ",'" + HttpUtility.UrlEncode(pconst_grdMapCustomerTax_LeaveReasonUserDefineTypeCode.ToString()) + "', '" + varReason + "')");
        //        //}
        //        //else
        //        //{
        //        //    (item[pconst_grdMapCustomerTax_Employee].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ",'" + HttpUtility.UrlEncode(pconst_grdMapCustomerTax_EmployeeCode.ToString()) + "')");
        //        //    //(item[pconst_grdReferenceDocItemDetails_Employee].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.HR) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee) + ",'" + HttpUtility.UrlEncode(pconst_grdReferenceDocItemDetails_EmployeeCode.ToString()) + "')");
        //        //    //string varReason = "" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_AvailiblityRule_LeaveReason + "," + (byte)objLogin_Information.OrganizationLanguageID + "," + (byte)objLogin_Information.LoginLanguageID + ", 0," + (item[pconst_grdMapCustomerTax_LeaveReasonUserDefineTypeCode].Controls[0] as TextBox).Text.Trim() + "," + (item[pconst_grdMapCustomerTax_LeaveReasonUserDefineTypeCode].Controls[0] as TextBox).Text.Trim() + ",false,false";
        //        //    //(item[pconst_grdMapCustomerTax_LeaveReasonUserDefineType].Controls[0] as TextBox).Attributes.Add("onkeydown", "Open_Search_Component_Window_ElsePart(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Administrator) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype) + ",'" + HttpUtility.UrlEncode(pconst_grdMapCustomerTax_LeaveReasonUserDefineTypeCode.ToString()) + "', '" + varReason + "')");
        //        //}

        //    }
        //}

        //New Added Code
        //protected void grdMapCustomerTax_PreRender(object source, EventArgs e)
        //{
        //    if ((bool)ViewState["OrganizationMapping_Edit_Row"] == true)
        //    {
        //        for (int i = 0; i < grdMapCustomerTax.Items.Count; i++)
        //        {
        //            grdMapCustomerTax.Items[i].Edit = true;
        //        }
        //        grdMapCustomerTax.Rebind();
        //        SetSelectColumn();
        //        ViewState["OrganizationMapping_Edit_Row"] = false;
        //    }
        //}

        //private void SetSelectColumn()
        //{
        //    // for applicable to 
        //    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        //    SQL_MyDataSet_Detail_Information = Session["PP_TJobEntry_Preference"] as DataSet;
        //    for (int i = 0; i < grdMapCustomerTax.MasterTableView.Items.Count; i++)
        //    {
        //        (grdMapCustomerTax.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select]);

        //    }
        //}

        protected void grdMapCustomerTax_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        //protected void grdMapCustomerTax_ToggleSelectedState(object sender, EventArgs e)
        //{
        //    if ((sender as CheckBox).Checked)
        //    {
        //        foreach (GridDataItem dataItem in grdMapCustomerTax.MasterTableView.Items)
        //        {
        //            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
        //            dataItem.Selected = true;
        //        }
        //    }
        //    else
        //    {
        //        foreach (GridDataItem dataItem in grdMapCustomerTax.MasterTableView.Items)
        //        {
        //            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
        //            dataItem.Selected = false;
        //        }
        //    }
        //}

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Preference);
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
                                            varControlArrayList.Add(hdfCustomerID);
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
                                            varControlArrayList.Add(hdfCustomerID);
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
                        ViewState["ID"] = hdfCustomerID.Value;
                        if (ViewState["ID"] != null && hdfCustomerID.Value != "")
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
                            hdfCustomerID.Value = My_DataRow["ID"].ToString();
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
                            hdfCustomerID.Value = My_DataRow["ID"].ToString();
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
                      ///break;
                }
            }

            if (hdfCustomerID.Value != "")
            {
                ViewState["ID"] = hdfCustomerID.Value;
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
        protected void chkOther_CheckChanged(object sender, EventArgs e)
        {
            if (chkOther.Checked)
            {
                txtOther_1.Visible = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOther_1);
            }
            else
            {
                txtOther_1.Text = "";
                txtOther_1.Visible = false;
            }

        }
        protected void chkOthers_CheckChanged(object sender, EventArgs e)
        {
            if (chkOthers.Checked)
            {
                //  txtOther_2.Enabled = true;
                txtOther_2.Visible = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOther_2);
            }
            else
            {
                txtOther_2.Text = "";
                //   txtOther_2.Enabled = false;
                txtOther_2.Visible = false;
            }
        }
        protected void chkOtherOC_CheckChanged(object sender, EventArgs e)
        {
            if (chkOtherOC.Checked)
            {
                txtOtherOC.Visible = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOtherOC);
            }
            else
            {
                txtOtherOC.Text = "";
                txtOtherOC.Visible = false;
            }

        }
        protected void chkJig_CheckedChanged(object sender, EventArgs e)
        {
            if (chkJig.Checked)
            {
                txtJig.Visible = true;
            }
            else
            {
                txtJig.Visible = false;
                txtJig.Text = "";
            }
        }
        protected void chkTripleTray_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTripleTray.Checked)
            {
                //  cpTT.Visible = true;
            }
            else
            {
                cpTT.Visible = false;
            }
        }
        protected void chkBallTop_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBallTop.Checked)
            {
                txtBallTop.Visible = true;
            }
            else
            {
                txtBallTop.Visible = false;
                txtBallTop.Text = "";
            }
        }

        protected void chkImpressionPostScrew_CheckedChanged(object sender, EventArgs e)
        {
            if (chkImpressionPostScrew.Checked)
            {
                txtImpPostScrew.Visible = true;
            }
            else
            {
                txtImpPostScrew.Visible = false;
                txtImpPostScrew.Text = "";
            }

        }

        protected void chkAnalog_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAnalog.Checked)
            {
                txtAnalog.Visible = true;
            }
            else
            {
                txtAnalog.Visible = false;
                txtAnalog.Text = "";
            }

        }

        protected void chkGingivalMask_CheckedChanged(object sender, EventArgs e)
        {
            if (chkGingivalMask.Checked)
            {
                txtGingivalMask.Visible = true;
            }
            else
            {
                txtGingivalMask.Visible = false;
                txtGingivalMask.Text = "";
            }

        }

        protected void chkAbutment_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAbutment.Checked)
            {
                txtAbutment.Visible = true;
            }
            else
            {
                txtAbutment.Visible = false;
                txtAbutment.Text = "";
            }
        }

        protected void chkSmallScrew_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSmallScrew.Checked)
            {
                txtSmallScrew.Visible = true;
            }
            else
            {
                txtSmallScrew.Visible = false;
                txtSmallScrew.Text = "";
            }

        }
        private void Update_OtherDetail_Dataset()
        {

            if (ViewStateOtherInfo == null)
                ViewStateOtherInfo = new List<BL_Common.PP_TJobEntry_Preference1>();

            BL_Common.PP_TJobEntry_Preference1 objOtherInfo = new BL_Common.PP_TJobEntry_Preference1();

            objOtherInfo.CustomerID = Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value);
            objOtherInfo.CustomerBranchID = Convert.ToInt32(hdfBranchCustomerID.Value == "" ? "0" : hdfBranchCustomerID.Value);
            objOtherInfo.DoctorID = Convert.ToInt32(hdfDoctorID.Value == "" ? "0" : hdfDoctorID.Value);
            objOtherInfo.JobEntryNo = "";
            objOtherInfo.Shoulder = chkShoulder.Checked;
            objOtherInfo.DeepChamper = chkDeepChamfer.Checked;
            objOtherInfo.LightChamfer = chkLightChamfer.Checked;
            objOtherInfo.Chamfer = chkChamfer.Checked;
            objOtherInfo.ShoulderWithBevel = chkSWBevel.Checked;
            objOtherInfo.FeatherEdge = chkFeather.Checked;
            objOtherInfo.TrayIn = chkTrayIn.Checked;
            objOtherInfo.BisqueBake = chkBisqueBake.Checked;
            objOtherInfo.CopingTryIn = chkCopingTryIn.Checked;
            objOtherInfo.PMMATryIn = chkPMMATryIn.Checked;
            objOtherInfo.Final = chkFinal.Checked;
            objOtherInfo.TrayIn_Other = chkOther.Checked;
            objOtherInfo.TrayIn_Remarks = txtOther_1.Text;
            objOtherInfo.ImpressionUL = chkImpressionUL.Checked;
            objOtherInfo.Bite = chkBite.Checked;
            objOtherInfo.ModuleUL = chkModelsUL.Checked;
            objOtherInfo.Photos = chkPhotos.Checked;
            objOtherInfo.Enclosed_Other = chkOthers.Checked;
            objOtherInfo.Enclosed_Remarks = txtOther_2.Text;
            objOtherInfo.Light = chkLight.Checked;
            objOtherInfo.Medium = chkMedium.Checked;
            objOtherInfo.Heavy = chkHeavy.Checked;
            objOtherInfo.FollRelief = chkFollRelief.Checked;
            objOtherInfo.PositiveContact = chkPositiveContact.Checked;
            objOtherInfo.MetalOcculusal = chkMetalOcculusal.Checked;
            objOtherInfo.ReductionCoping = chkReductionCoping.Checked;
            objOtherInfo.AdjustOpposite = chkAdjustOpposing.Checked;
            objOtherInfo.Broad_CE = chkBroad.Checked;
            objOtherInfo.Light_CE = chkLight_CE.Checked;
            objOtherInfo.Tight_CE = chkTight.Checked;
            objOtherInfo.Facial180 = chkFacial.Checked;
            objOtherInfo.AllAround360 = chkAllAround.Checked;
            objOtherInfo.ModifiedRidge = chkModifiedRidge.Checked;
            objOtherInfo.FullRidge = chkFullRidge.Checked;
            objOtherInfo.Sanitary = chkSanitary.Checked;
            objOtherInfo.Ovate = chkOvate.Checked;
            objOtherInfo.NoMetalCollar = chkNoMetalCollar.Checked;
            objOtherInfo.MetalLingualCollar = chkMetalLingualCollar.Checked;
            objOtherInfo.MetalCollar360 = chkMetalCollar.Checked;
            objOtherInfo.MetalOccusal_Lingual = chkMetalocclusalLingual.Checked;
            objOtherInfo.MetalIsland = chkMetalIsland.Checked;
            objOtherInfo.ImpressionLower = chkImpressionLower.Checked;
            objOtherInfo.ModelsLower = chkModelsLower.Checked;

            //New Options Added - May 4, 2015 --Vikash
            objOtherInfo.Photos_Email = chkPhotos_Email.Checked;
            objOtherInfo.Photos_Case = chkPhotos_Case.Checked;
            objOtherInfo.Photos_Rx = chkPhotos_Rx.Checked;
            objOtherInfo.Dark = chkDark.Checked;
            objOtherInfo.Staining_Pan = chkStainingPan.Checked;
            objOtherInfo.Tobacco = chkTobacco.Checked;
            objOtherInfo.Florocis = chkFlorocis.Checked;
            objOtherInfo.Occlusal_Others = chkOtherOC.Checked;
            objOtherInfo.Occlusal_Remarks = txtOtherOC.Text;
            objOtherInfo.CloseEmbrasures = chkCloseEmbrasure.Checked;
            objOtherInfo.DiastemaCloseMesial = chkDiastema.Checked;
            objOtherInfo.CloseDistal = chkCloseDistal.Checked;
            objOtherInfo.Bullet = chkBullet.Checked;
            objOtherInfo.MetalCollar180 = chk180MetalCollar.Checked;
            objOtherInfo.pointMetalColor = chkPointMetalCollar.Checked;
            objOtherInfo.GumsMargin = chkGumsMargin.Checked;
            objOtherInfo.DeepMargin = chkDeepMargin.Checked;
            objOtherInfo.StudyModel = chkStudyModel.Checked;
            objOtherInfo.PD = chkPD.Checked;
            objOtherInfo.ShoulderPorcelain = chkShoulderPorcelain.Checked;
            objOtherInfo.PinkPorcelain = chkPinkPorcelain.Checked;
            objOtherInfo.BiteRaise5mm = chkBiteRase5MM.Checked;
            objOtherInfo.BiteRaise6mm = chkBiteRase6MM.Checked;
            objOtherInfo.BiteRaise7mm = chkBiteRase7MM.Checked;
            objOtherInfo.Jig = chkJig.Checked;
            objOtherInfo.BallTop = chkBallTop.Checked;
            objOtherInfo.ImpressionPostScrew = chkImpressionPostScrew.Checked;
            objOtherInfo.Analog = chkAnalog.Checked;
            objOtherInfo.GingivalMask = chkGingivalMask.Checked;
            objOtherInfo.Abutment = chkAbutment.Checked;
            objOtherInfo.CementRetained = chkCementRetained.Checked;
            objOtherInfo.ScrewRetained = chkScrewRetained.Checked;
            objOtherInfo.CRWithScrewAccessHole = chkCRWithScrewAccessHole.Checked;
            objOtherInfo.AbutmentFinishLine = chkAbutmentFinishLine.Checked;
            objOtherInfo.GingivalFinishLine = chkGingivalFinishLine.Checked;
            objOtherInfo.Supragingival = chkSupragingival.Checked;
            objOtherInfo.Dot5mm_Subgingival = chkdot5mmSubgingival.Checked;
            objOtherInfo.Equigingival = chkEquigingival.Checked;
            objOtherInfo.OnemmSubgingival = chk1mmSubgingival.Checked;

            objOtherInfo.OtherInstructions = txtOtherInstructions.Text;
            objOtherInfo.TripleTray = chkTripleTray.Checked;
            objOtherInfo.TripleTray_Color = "";// cpTT.SelectedColor.Name;//chkTripleTray.ForeColor.Name;
            objOtherInfo.NoHighPoint = chkNoHighPoint.Checked;
            objOtherInfo.SmallScrew = chkSmallScrew.Checked;

            objOtherInfo.SmallScrew_Qty = txtSmallScrew.Text.Trim();
            objOtherInfo.Abutment_Qty = txtAbutment.Text.Trim();
            objOtherInfo.GingivalMask_Qty = txtGingivalMask.Text.Trim();
            objOtherInfo.Analog_Qty = txtAnalog.Text.Trim();
            objOtherInfo.ImpPostScrew_Qty = txtImpPostScrew.Text.Trim();
            objOtherInfo.BallTop_Qty = txtBallTop.Text.Trim();
            objOtherInfo.Jig_Qty = txtJig.Text.Trim();

            bool isAlreadyExist = ViewStateOtherInfo.Exists(x => x.CustomerID == Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value) && x.CustomerBranchID == Convert.ToInt32(hdfBranchCustomerID.Value == "" ? "0" : hdfBranchCustomerID.Value) && x.DoctorID == Convert.ToInt32(hdfDoctorID.Value == "" ? "0" : hdfDoctorID.Value));
            if (isAlreadyExist)
            {
                objOtherInfo.JobEntryPrefID = ViewStateOtherInfo.Where(x => x.CustomerID == Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value) && x.CustomerBranchID == Convert.ToInt32(hdfBranchCustomerID.Value == "" ? "0" : hdfBranchCustomerID.Value) && x.DoctorID == Convert.ToInt32(hdfDoctorID.Value == "" ? "0" : hdfDoctorID.Value)).ToList().FirstOrDefault().JobEntryPrefID;
                objOtherInfo.ReferenceID = ViewStateOtherInfo.Where(x => x.CustomerID == Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value) && x.CustomerBranchID == Convert.ToInt32(hdfBranchCustomerID.Value == "" ? "0" : hdfBranchCustomerID.Value) && x.DoctorID == Convert.ToInt32(hdfDoctorID.Value == "" ? "0" : hdfDoctorID.Value)).ToList().FirstOrDefault().ReferenceID;
                objOtherInfo.edit = true;
                objOtherInfo.delete = false;
                ViewStateOtherInfo.RemoveAll(x => x.CustomerID == Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value) && x.CustomerBranchID == Convert.ToInt32(hdfBranchCustomerID.Value == "" ? "0" : hdfBranchCustomerID.Value) && x.DoctorID == Convert.ToInt32(hdfDoctorID.Value == "" ? "0" : hdfDoctorID.Value));
                //ViewStateOtherInfo.Add(objOtherInfo);
            }
            ViewStateOtherInfo.Add(objOtherInfo);
            int NoOfPrefsSelected = BL_Common.Helper.CheckForPreferences(ViewStateOtherInfo);

            if (NoOfPrefsSelected > 12)
            {
                ViewStateOtherInfo.RemoveAll(x => x.CustomerID == Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value) && x.CustomerBranchID == Convert.ToInt32(hdfBranchCustomerID.Value == "" ? "0" : hdfBranchCustomerID.Value) && x.DoctorID == Convert.ToInt32(hdfDoctorID.Value == "" ? "0" : hdfDoctorID.Value));                     
                ajxmngr.Alert("Maximum 12 Preferences Are Allowed.");
            }

        }

        private void Set_OtherDetail_Dataset()
        {
            if (ViewStateOtherInfo != null)
            {
                BL_Common.PP_TJobEntry_Preference1 objOtherInfo = new BL_Common.PP_TJobEntry_Preference1();
                objOtherInfo = ViewStateOtherInfo.Where(x => x.CustomerID == Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value) && x.CustomerBranchID == Convert.ToInt32(hdfBranchCustomerID.Value == "" ? "0" : hdfBranchCustomerID.Value) && x.DoctorID == Convert.ToInt32(hdfDoctorID.Value == "" ? "0" : hdfDoctorID.Value)).FirstOrDefault();
                if (objOtherInfo != null)
                {

                    chkShoulder.Checked = objOtherInfo.Shoulder;
                    chkDeepChamfer.Checked = objOtherInfo.DeepChamper;
                    chkLightChamfer.Checked = objOtherInfo.LightChamfer;
                    chkChamfer.Checked = objOtherInfo.Chamfer;
                    chkSWBevel.Checked = objOtherInfo.ShoulderWithBevel;
                    chkFeather.Checked = objOtherInfo.FeatherEdge;
                    chkTrayIn.Checked = objOtherInfo.TrayIn;
                    chkBisqueBake.Checked = objOtherInfo.BisqueBake;
                    chkCopingTryIn.Checked = objOtherInfo.CopingTryIn;
                    chkPMMATryIn.Checked = objOtherInfo.PMMATryIn;
                    chkFinal.Checked = objOtherInfo.Final;
                    chkOther.Checked = objOtherInfo.TrayIn_Other;
                    txtOther_1.Text = objOtherInfo.TrayIn_Remarks;
                    chkImpressionUL.Checked = objOtherInfo.ImpressionUL;
                    chkBite.Checked = objOtherInfo.Bite;
                    chkModelsUL.Checked = objOtherInfo.ModuleUL;
                    chkPhotos.Checked = objOtherInfo.Photos;
                    chkOthers.Checked = objOtherInfo.Enclosed_Other;
                    txtOther_2.Text = objOtherInfo.Enclosed_Remarks;
                    chkLight.Checked = objOtherInfo.Light;
                    chkMedium.Checked = objOtherInfo.Medium;
                    chkHeavy.Checked = objOtherInfo.Heavy;
                    chkFollRelief.Checked = objOtherInfo.FollRelief;
                    chkPositiveContact.Checked = objOtherInfo.PositiveContact;
                    chkMetalOcculusal.Checked = objOtherInfo.MetalOcculusal;
                    chkReductionCoping.Checked = objOtherInfo.ReductionCoping;
                    chkAdjustOpposing.Checked = objOtherInfo.AdjustOpposite;
                    chkBroad.Checked = objOtherInfo.Broad_CE;
                    chkLight_CE.Checked = objOtherInfo.Light_CE;
                    chkTight.Checked = objOtherInfo.Tight_CE;
                    chkFacial.Checked = objOtherInfo.Facial180;
                    chkAllAround.Checked = objOtherInfo.AllAround360;
                    chkModifiedRidge.Checked = objOtherInfo.ModifiedRidge;
                    chkFullRidge.Checked = objOtherInfo.FullRidge;
                    chkSanitary.Checked = objOtherInfo.Sanitary;
                    chkOvate.Checked = objOtherInfo.Ovate;
                    chkNoMetalCollar.Checked = objOtherInfo.NoMetalCollar;
                    chkMetalLingualCollar.Checked = objOtherInfo.MetalLingualCollar;
                    chkMetalCollar.Checked = objOtherInfo.MetalCollar360;
                    chkMetalocclusalLingual.Checked = objOtherInfo.MetalOccusal_Lingual;
                    chkMetalIsland.Checked = objOtherInfo.MetalIsland;
                    chkImpressionLower.Checked = objOtherInfo.ImpressionLower;
                    chkModelsLower.Checked = objOtherInfo.ModelsLower;

                    txtOtherInstructions.Text = objOtherInfo.OtherInstructions;
                    chkPhotos_Email.Checked = objOtherInfo.Photos_Email;
                    chkPhotos_Case.Checked = objOtherInfo.Photos_Case;
                    chkPhotos_Rx.Checked = objOtherInfo.Photos_Rx;
                    chkDark.Checked = objOtherInfo.Dark;
                    chkStainingPan.Checked = objOtherInfo.Staining_Pan;
                    chkTobacco.Checked = objOtherInfo.Tobacco;
                    chkFlorocis.Checked = objOtherInfo.Florocis;
                    chkOtherOC.Checked = objOtherInfo.Occlusal_Others;
                    txtOtherOC.Text = objOtherInfo.Occlusal_Remarks;
                    chkCloseEmbrasure.Checked = objOtherInfo.CloseEmbrasures;
                    chkDiastema.Checked = objOtherInfo.DiastemaCloseMesial;
                    chkCloseDistal.Checked = objOtherInfo.CloseDistal;
                    chkBullet.Checked = objOtherInfo.Bullet;
                    chk180MetalCollar.Checked = objOtherInfo.MetalCollar180;
                    chkPointMetalCollar.Checked = objOtherInfo.pointMetalColor;
                    chkGumsMargin.Checked = objOtherInfo.GumsMargin;
                    chkDeepMargin.Checked = objOtherInfo.DeepMargin;
                    chkStudyModel.Checked = objOtherInfo.StudyModel;
                    chkPD.Checked = objOtherInfo.PD;
                    chkShoulderPorcelain.Checked = objOtherInfo.ShoulderPorcelain;
                    chkPinkPorcelain.Checked = objOtherInfo.PinkPorcelain;
                    chkBiteRase5MM.Checked = objOtherInfo.BiteRaise5mm;
                    chkBiteRase6MM.Checked = objOtherInfo.BiteRaise6mm;
                    chkBiteRase7MM.Checked = objOtherInfo.BiteRaise7mm;
                    chkJig.Checked = objOtherInfo.Jig;
                    chkBallTop.Checked = objOtherInfo.BallTop;
                    chkImpressionPostScrew.Checked = objOtherInfo.ImpressionPostScrew;
                    chkAnalog.Checked = objOtherInfo.Analog;
                    chkGingivalMask.Checked = objOtherInfo.GingivalMask;
                    chkAbutment.Checked = objOtherInfo.Abutment;
                    chkCementRetained.Checked = objOtherInfo.CementRetained;
                    chkScrewRetained.Checked = objOtherInfo.ScrewRetained;
                    chkCRWithScrewAccessHole.Checked = objOtherInfo.CRWithScrewAccessHole;
                    chkAbutmentFinishLine.Checked = objOtherInfo.AbutmentFinishLine;
                    chkGingivalFinishLine.Checked = objOtherInfo.GingivalFinishLine;
                    chkSupragingival.Checked = objOtherInfo.Supragingival;
                    chkdot5mmSubgingival.Checked = objOtherInfo.Dot5mm_Subgingival;
                    chkEquigingival.Checked = objOtherInfo.Equigingival;
                    chk1mmSubgingival.Checked = objOtherInfo.OnemmSubgingival;

                    chkTripleTray.Checked = objOtherInfo.TripleTray;
                    chkTripleTray_CheckedChanged(null, null);
                    chkNoHighPoint.Checked = objOtherInfo.NoHighPoint;
                    chkSmallScrew.Checked = objOtherInfo.SmallScrew;
                    txtSmallScrew.Text = objOtherInfo.SmallScrew_Qty;
                    txtAbutment.Text = objOtherInfo.Abutment_Qty;
                    txtGingivalMask.Text = objOtherInfo.GingivalMask_Qty;
                    txtAnalog.Text = objOtherInfo.Analog_Qty;
                    txtImpPostScrew.Text = objOtherInfo.ImpPostScrew_Qty;
                    txtBallTop.Text = objOtherInfo.BallTop_Qty;
                    txtJig.Text = objOtherInfo.Jig_Qty;

                    chkJig_CheckedChanged(null, null);
                    chkBallTop_CheckedChanged(null, null);
                    chkImpressionPostScrew_CheckedChanged(null, null);
                    chkAnalog_CheckedChanged(null, null);
                    chkGingivalMask_CheckedChanged(null, null);
                    chkAbutment_CheckedChanged(null, null);
                    chkSmallScrew_CheckedChanged(null, null);

                    //New Options Ends here

                    if (chkOther.Checked)
                    {
                        txtOther_1.Visible = true;
                    }
                    if (chkOthers.Checked)
                    {
                        txtOther_2.Visible = true;
                    }
                    
                    if (chkOtherOC.Checked)
                    {
                        txtOtherOC.Visible = true;
                    }
                }
                else
                {
                    //ClearOtherDetails();
                }
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            chkShoulder.Checked = false;
            chkDeepChamfer.Checked = false;
            chkLightChamfer.Checked = false;
            chkChamfer.Checked = false;
            chkSWBevel.Checked = false;
            chkFeather.Checked = false;
            chkTrayIn.Checked = false;
            chkBisqueBake.Checked = false;
            chkCopingTryIn.Checked = false;
            chkPMMATryIn.Checked = false;
            chkFinal.Checked = false;
            chkOther.Checked = false;
            chkImpressionUL.Checked = false;
            chkBite.Checked = false;
            chkModelsUL.Checked = false;
            chkPhotos.Checked = false;
            chkOthers.Checked = false;
            chkLight.Checked = false;
            chkMedium.Checked = false;
            chkHeavy.Checked = false;
            chkFollRelief.Checked = false;
            chkPositiveContact.Checked = false;
            chkMetalOcculusal.Checked = false;
            chkReductionCoping.Checked = false;
            chkAdjustOpposing.Checked = false;
            chkBroad.Checked = false;
            chkLight_CE.Checked = false;
            chkTight.Checked = false;
            chkFacial.Checked = false;
            chkAllAround.Checked = false;
            chkModifiedRidge.Checked = false;
            chkFullRidge.Checked = false;
            chkSanitary.Checked = false;
            chkOvate.Checked = false;
            chkNoMetalCollar.Checked = false;
            chkMetalLingualCollar.Checked = false;
            chkMetalCollar.Checked = false;
            chkMetalocclusalLingual.Checked = false;
            chkMetalIsland.Checked = false;
            chkImpressionLower.Checked = false;
            chkModelsLower.Checked = false;
            chkPhotos_Email.Checked = false;
            chkPhotos_Case.Checked = false;
            chkPhotos_Rx.Checked = false;
            chkDark.Checked = false;
            chkStainingPan.Checked = false;
            chkTobacco.Checked = false;
            chkFlorocis.Checked = false;
            chkOtherOC.Checked = false;
            chkCloseEmbrasure.Checked = false;
            chkDiastema.Checked = false;
            chkCloseDistal.Checked = false;
            chkBullet.Checked = false;
            chk180MetalCollar.Checked = false;
            chkPointMetalCollar.Checked = false;
            chkGumsMargin.Checked = false;
            chkDeepMargin.Checked = false;
            chkStudyModel.Checked = false;
            chkPD.Checked = false;
            chkShoulderPorcelain.Checked = false;
            chkPinkPorcelain.Checked = false;
            chkBiteRase5MM.Checked = false;
            chkBiteRase6MM.Checked = false;
            chkBiteRase7MM.Checked = false;
            chkJig.Checked = false;
            chkBallTop.Checked = false;
            chkImpressionPostScrew.Checked = false;
            chkAnalog.Checked = false;
            chkGingivalMask.Checked = false;
            chkAbutment.Checked = false;
            chkCementRetained.Checked = false;
            chkScrewRetained.Checked = false;
            chkCRWithScrewAccessHole.Checked = false;
            chkAbutmentFinishLine.Checked = false;
            chkGingivalFinishLine.Checked = false;
            chkSupragingival.Checked = false;
            chkdot5mmSubgingival.Checked = false;
            chkEquigingival.Checked = false;
            chk1mmSubgingival.Checked = false;
            chkTripleTray.Checked = false;
            chkNoHighPoint.Checked = false;
            chkSmallScrew.Checked = false;
            txtOther_1.Text = "";
            txtOther_2.Text = "";
            txtOtherOC.Text = "";
            txtSmallScrew.Text = "";
            txtAbutment.Text = "";
            txtGingivalMask.Text = "";
            txtAnalog.Text = "";
            txtImpPostScrew.Text = "";
            txtBallTop.Text = "";
            txtJig.Text = "";
            txtOtherInstructions.Text = ""; 
            if (chkOther.Checked == false)
            {
                txtOther_1.Visible = false;
            }
            if (chkOthers.Checked == false)
            {
                txtOther_2.Visible = false;
            }
            if (chkOtherOC.Checked == false)
            {
                txtOtherOC.Visible = false;
            }
        }
    }
}
