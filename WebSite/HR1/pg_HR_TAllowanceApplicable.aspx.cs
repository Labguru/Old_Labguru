using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;

namespace DentaSoft.HR
{
    public partial class pg_HR_TAllowanceApplicable : System.Web.UI.Page
    {

        WS_MetaCube.WS_HR objWS_HR;
        const string pconst_grdBlankSpace = "&nbsp;"; //test
      
        const string pconst_grdAllowanceApplicable_AllowanceApplicableID = "AllowanceApplicableID";
        const string pconst_grdAllowanceApplicable_EmployeeID = "EmployeeID#";
        const string pconst_grdAllowanceApplicable_Code = "Code";
        const string pconst_grdAllowanceApplicable_Employee = "Employee";
        const string pconst_grdAllowanceApplicable_AttendanceDate = "AttendanceDate";
        //const string pconst_grdAllowanceApplicable_ForYear = "ForYear";
        const string pconst_grdAllowanceApplicable_ForMonth = "ForMonth";
        const string pconst_grdAllowanceApplicable_AllowanceType = "AllowanceType";
        //const string pconst_grdAllowanceApplicable_Remark = "Remark";
        const string pconst_grdAllowanceApplicable_Isapproved = "Isapproved";
        const string pconst_grdAllowanceApplicable_IsProcessed = "IsProcessed";
        const string pconst_grdAllowanceApplicable_CreatedBy = "CreatedBy";
        const string pconst_grdAllowanceApplicable_CreationDate = "CreationDate";
        const string pconst_grdAllowanceApplicable_ModifyByID = "ModifyBy";
        const string pconst_grdAllowanceApplicable_ModificationDate = "ModificationDate";

        
        //const int pconst_grdAllowanceApplicable_ColIndex_AllowanceApplicableID = 0;
        //const int pconst_grdAllowanceApplicable_ColIndex_EmployeeID = 1;
        //const int pconst_grdAllowanceApplicable_ColIndex_Code = 2;
        //const int pconst_grdAllowanceApplicable_ColIndex_Employee = 3;
        //const int pconst_grdAllowanceApplicable_ColIndex_AttendanceDate = 4;
        //const int pconst_grdAllowanceApplicable_ColIndex_ForYear = 5;
        //const int pconst_grdAllowanceApplicable_ColIndex_ForMonth = 6;
        //const int pconst_grdAllowanceApplicable_ColIndex_AllowanceType = 7;
        //const int pconst_grdAllowanceApplicable_ColIndex_Remark = 8;
        //const int pconst_grdAllowanceApplicable_ColIndex_Isapproved = 9;
        //const int pconst_grdAllowanceApplicable_ColIndex_IsProcessed = 10;
        //const int pconst_grdAllowanceApplicable_ColIndex_CreatedBy = 11;
        //const int pconst_grdAllowanceApplicable_ColIndex_CreationDate = 12;
        //const int pconst_grdAllowanceApplicable_ColIndex_ModifyByID = 13;
        //const int pconst_grdAllowanceApplicable_ColIndex_ModificationDate = 14;
        

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["pg_HR_TAllowanceApplicable"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["pg_HR_TAllowanceApplicable"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }


        private void Clear_Page_Control()
        {
            try
            {
                hdfEmployeeID.Value = "";
                txtEmployee.Text = "";
                txtEmployeeDescription.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnit.Text = "";
                txtOrganizationUnitCode.Text = "";
                cmbMonth.SelectedValue = "0";
                dtpDate.SelectedDate = null;
                Set_Grid_Value_From_DataSet(true, "", 0);
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["DataSet_RowCounter"] = -1;
                BL_Common.Grid_Common_Function.Clear_Grid(grdAllowanceApplicable);
                (ViewState["HR_AllowanceApplicable"] as DataSet).Tables[0].Rows.Clear();
                grdAllowanceApplicable.DataSource = ViewState["HR_AllowanceApplicable"] as DataSet;
                grdAllowanceApplicable.DataBind();
                hdfSoftwareSubComponentID.Value = "";
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TAttendanceAdjustment)] = null;
                BL_Common.Grid_Common_Function.Clear_Grid(grdAllowanceApplicable);
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Set_Default_Value_In_Controls();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
            finally
            {

            }
        }
        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TAllowanceApplicable, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["pg_HR_TAllowanceApplicable"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    dtpDate.SelectedDate = System.DateTime.Now;
                    Set_Default_Value_In_Controls();
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAllowanceApplicable);
                    ViewState["HR_AllowanceApplicable"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdAllowanceApplicable.DataSource = SQL_MyDataSet_Detail_Information;
                    grdAllowanceApplicable.DataBind();
                    
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_CurrentYear, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    cmbMonth.SelectedValue = System.DateTime.Now.Month.ToString();
                    cmbYear.SelectedValue = System.DateTime.Now.Year.ToString();
                   
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_HR = null;
                }
            }

        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployee, txtEmployee.ID, imgbtnEmployee.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad, string varEmployeeCode_Split, int varSituationID )

        {

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet ds = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();

            try
            {
                if (varFromPageLoad == true)
                {

                    //ds = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAllowanceApplicable);
                    //Session["HR_AllowanceApplicable_Detail"] = ds.Copy();
                    //Session["HR_HR_AllowanceApplicable_Original"] = ds.Copy();
                }
                
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                    DataSet Sql_MyDataSet = new DataSet();
                    ds = objWS_HR.Search_Allownace_Applicable(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),(Convert.ToString((cmbMonth.Text == "" ? "" : cmbMonth.Text))),
                        Convert.ToInt32(cmbYear.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbYear.SelectedValue),
                         Convert.ToDateTime(dtpDate.SelectedDate == null ? objLogin_Information.NullDate : dtpDate.SelectedDate),
                        Convert.ToInt32(cmbStatus.SelectedValue == "" ? "0" : cmbStatus.SelectedValue),false
                        , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
                       );
                    ViewState["HR_AllowanceApplicable"] = ds;
                   
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert("No Record Found !!!");
                        grdAllowanceApplicable.DataSource = (DataSet)ViewState["HR_AllowanceApplicable"];
                        grdAllowanceApplicable.VirtualItemCount = (ViewState["HR_AllowanceApplicable"] as DataSet).Tables[0].Rows.Count;
                        grdAllowanceApplicable.DataBind();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnit);
                    }
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }
            finally
            {
                ds = null;
            }
            return returnVal;
        }
        
        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad, string varEmployeeCode, int varSituationID )
        {
            try
            {
                if (Search_Detail_Information(varFromPageLoad, varEmployeeCode, varSituationID ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAllowanceApplicable.DataSource = (DataSet)ViewState["HR_AllowanceApplicable"];
                    grdAllowanceApplicable.VirtualItemCount = (ViewState["HR_AllowanceApplicable"] as DataSet).Tables[0].Rows.Count;
                    grdAllowanceApplicable.DataBind();

                    Session["HR_AllowanceApplicable"] = (DataSet)ViewState["HR_AllowanceApplicable"];
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDate);
                throw ex;
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(bool varbtn)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
           
            try
            {
                if (varbtn)
                {


                    if (Convert.ToInt32(cmbMonth.SelectedValue) == 0)
                    {
                        ajxmngr.Alert("Please select Month");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    //if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["HR_AllowanceApplicable"] as DataSet).Tables[0], "Select") == false)
                    //{
                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAllowanceApplicable);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    for (int i = 0; i < (ViewState["HR_AllowanceApplicable"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(Convert.ToString((ViewState["HR_AllowanceApplicable"] as DataSet).Tables[0].Rows[i]["IsProcessed"]) == "" ? "false" : Convert.ToString((ViewState["HR_AllowanceApplicable"] as DataSet).Tables[0].Rows[i]["IsProcessed"])) == true)
                        {
                            ajxmngr.Alert("Grid Attendance Date cannot be edit, Attendance has been processed.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAllowanceApplicable);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    objWS_HR = new WS_MetaCube.WS_HR();
                    bool varIsAllowanceApplicable = objWS_HR.Check_IsAllowanceApplicableInAttendanceRule(
                        Convert.ToInt32(cmbYear.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbYear.SelectedValue),
                    Convert.ToString((cmbMonth.Text == "" ? "0" : cmbMonth.Text)));

                    if (varIsAllowanceApplicable == false)
                    {
                        ajxmngr.Alert("Cannot be save the record, need to allow the IsAllowanceApplicableFromPage in Attendane Rule Master. Kindly Contact to Administrator.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                }
                else
                {
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            DataSet My_DataSet_HR_AllowanceApplicable = (ViewState["HR_AllowanceApplicable"] as DataSet);
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["HR_AllowanceApplicable"] != null))
                {
                    if (Saving_Validation(true) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                        int varID = 0;
                        WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                        objWS_HR = new WS_MetaCube.WS_HR();
                        DataSet Sql_MyDataSet = new DataSet();
                        try
                        {
                            varID = objWS_HR.Save_AllowanceApplicable_Insert(Session, objLogin_Information.LoginUserID, (ViewState["HR_AllowanceApplicable"] as DataSet));
                            if (varID == 0)
                            {
                                My_DataSet_HR_AllowanceApplicable = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAllowanceApplicable);
                                ViewState["HR_AllowanceApplicable"] = My_DataSet_HR_AllowanceApplicable.Copy();
                                ViewState["HR_AllowanceApplicable_Original"] = My_DataSet_HR_AllowanceApplicable.Copy();
                                Set_Grid_Value_From_DataSet(true, "", 0);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
                            }
                            else
                            {
                                ajxmngr.Alert("Failed !");
                            }
                        }
                        catch (Exception ex)
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                        finally
                        {
                            objWS_HR = null;
                        }
                       
                    }
                }
            }
        }
        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployee_TextChanged(sender, e);
        }

        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow,
               (byte)BL_Common.Common.Enum_SituationID.One, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
               );
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployee.Text = My_DataRow["Code"].ToString();
            txtEmployeeDescription.Text = My_DataRow["Description"].ToString();
            hdfIsNightShift.Value = My_DataRow["IsNightShift"].ToString();
            if (hdfEmployeeID.Value != "0" && hdfEmployeeID.Value != "")
            {
                //btnGetDetails_Click(null, null);
            }
            else
            {
                (ViewState["HR_AllowanceApplicable"] as DataSet).Tables[0].Rows.Clear();
                grdAllowanceApplicable.DataSource = ViewState["HR_AllowanceApplicable"] as DataSet;
                grdAllowanceApplicable.DataBind();
            }
            ViewState["ImageButtonClicked"] = false;
        }
        
        protected void grdAllowanceApplicable_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAllowanceApplicable.DataSource = (ViewState["HR_AllowanceApplicable"] as DataSet);
            }
        }
        protected void grdAllowanceApplicable_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAllowanceApplicable, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdAllowanceApplicable);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdAllowanceApplicable_Employee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAllowanceApplicable_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdAllowanceApplicable_IsProcessed].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAllowanceApplicable_IsProcessed].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if ((item[pconst_grdAllowanceApplicable_AllowanceApplicableID].Controls[0] as RadNumericTextBox).Text != null && (item[pconst_grdAllowanceApplicable_AllowanceApplicableID].Controls[0] as RadNumericTextBox).Text != "0" && (item[pconst_grdAllowanceApplicable_AllowanceApplicableID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    ((e.Item as GridEditableItem)[pconst_grdAllowanceApplicable_ForMonth].Controls[0] as TextBox).Enabled = false;
                    ((e.Item as GridEditableItem)[pconst_grdAllowanceApplicable_Code].Controls[0] as TextBox).Enabled = false;
                    ((e.Item as GridEditableItem)[pconst_grdAllowanceApplicable_AttendanceDate].Controls[0] as RadDatePicker).Enabled = false;
                }
                (item[pconst_grdAllowanceApplicable_AttendanceDate].Controls[0] as RadDatePicker).DateInput.DateFormat = "dd-MM-yyyy";
                (item[pconst_grdAllowanceApplicable_AttendanceDate].Controls[0] as RadDatePicker).DateInput.DisplayDateFormat = "dd-MM-yyyy";

                if ((item[pconst_grdAllowanceApplicable_AttendanceDate].Controls[0] as RadDatePicker).SelectedDate == null)
                {
                    (item[pconst_grdAllowanceApplicable_AttendanceDate].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now.Date;
                }
                //BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAllowanceApplicable, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdAllowanceApplicable_Code].Controls[0] as TextBox), (item[pconst_grdAllowanceApplicable_Remark].Controls[0] as TextBox));
            }
        }
        
        protected void grdAllowanceApplicable_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }
        
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
       
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            try
            {
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                {
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                        {
                            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        break;
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                        {
                            
                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Customer"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    (ViewState["HR_AllowanceApplicable"] as DataSet).Tables[0].Rows.Clear();
                                    grdAllowanceApplicable.Rebind();
                                    txtEmployee_TextChanged(sender, e);
                                }
                                else
                                {
                                    txtEmployee.Text = ViewState["Code"].ToString();

                                }
                                ViewState["ConfirmationPostBack_Customer"] = false;
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtEmployee.ID.ToString(), false);
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdAllowanceApplicable.ID.ToString(), false);
                            }
                        }
                        break;
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                        {
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TAttendanceAdjustment);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (varSearchComponent[2].ToString() == txtEmployee.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeID);
                                                varControlArrayList.Add(txtEmployee);
                                                varControlArrayList.Add(txtEmployeeDescription);
                                                varControlArrayList.Add(hdfIsNightShift);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value != "0" && hdfEmployeeID.Value != "")
                                                {
                                                    //btnGetDetails_Click(null, null);
                                                }
                                                else
                                                {
                                                    (ViewState["HR_AllowanceApplicable"] as DataSet).Tables[0].Rows.Clear();
                                                    grdAllowanceApplicable.DataSource = ViewState["HR_AllowanceApplicable"] as DataSet;
                                                    grdAllowanceApplicable.DataBind();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                                                }
                                            }
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdAllowanceApplicable.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAllowanceApplicable_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdAllowanceApplicable_Code)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAllowanceApplicable_EmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAllowanceApplicable_Code].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAllowanceApplicable_Employee].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                        Session["grdAllowanceApplicable_Row"] = null;

                                                        hdfSearchComponent.Value = "";
                                                       
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAllowanceApplicable_Code].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAllowanceApplicable_Employee].Controls[0] as TextBox));
                                                            }
                                                     
                                                    }
                                                    Session["grdAllowanceApplicable_Row"] = null;
                                                }

                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationUnit);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfOrganizationUnitID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }
                                            }
                                        }
                                        break;

                                }
                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                hdfSoftwareSubComponentID.Value = "";
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }
        }
        
       
        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;
           
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAllowanceApplicable_Code.ToString()), out My_DataRow,
                     (byte)BL_Common.Common.Enum_SituationID.One, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
                   );
           

            (varGridEditableItem[pconst_grdAllowanceApplicable_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAllowanceApplicable_Code].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAllowanceApplicable_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdAllowanceApplicable_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAllowanceApplicable_Code].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAllowanceApplicable_AttendanceDate].Controls[0] as RadNumericTextBox));
            }
        }
        
        protected void btnSearchComponent_Click1(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAllowanceApplicable_Row"];
            ViewState["ImageButtonClicked"] = true;

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    txtEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAllowanceApplicable_Code].Controls[0] as TextBox), e);
                }
            }
        }
        protected void imgbtnOrganizationUnitCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }
        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, 0, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void grdAllowanceApplicable_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            Update_Into_Detail_DataSet();
        }
        protected void grdAllowanceApplicable_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                if (ViewState["HR_AllowanceApplicable"] != null)
                {
                    foreach (DataRow row in (ViewState["HR_AllowanceApplicable"] as DataSet).Tables[0].Rows)
                    {
                        row["Select"] = true;
                    }
                }
                foreach (GridDataItem dataItem in grdAllowanceApplicable.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                if (ViewState["HR_AllowanceApplicable"] != null)
                {
                    foreach (DataRow row in (ViewState["HR_AllowanceApplicable"] as DataSet).Tables[0].Rows)
                    {
                        row["Select"] = false;
                    }
                }

                foreach (GridDataItem dataItem in grdAllowanceApplicable.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
            Update_Into_Detail_DataSet();
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                SQL_MyDataSet_Detail_Information = (ViewState["HR_AllowanceApplicable"] as DataSet);
                for (int i = 0; i < grdAllowanceApplicable.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdAllowanceApplicable.PageSize * grdAllowanceApplicable.CurrentPageIndex) + i]["Select"] = (grdAllowanceApplicable.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                ViewState["HR_AllowanceApplicable"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        
        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if(Convert.ToInt32(cmbMonth.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please select Month");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                return;
            }

            
            Set_Grid_Value_From_DataSet(false, "", 0);
        }

        protected void grdAllowanceApplicable_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet();
            grdAllowanceApplicable.Rebind();
            ViewState["Set_Edit_Delete_Column"] = true;
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (Session["HR_AllowanceApplicable"] != null)
            {
                if ((Session["HR_AllowanceApplicable"] as DataSet).Tables[0].Rows.Count > 0)
                {
                    DataTable dt = new DataTable();
                    dt = (Session["HR_AllowanceApplicable"] as DataSet).Tables[0].Copy();
                    //dt.Columns.Remove("Edit");
                    //dt.Columns.Remove("Delete");
                    //dt.Columns.Remove("Select");
                    dt.Columns.Remove("Select");
                    dt.Columns.Remove("AllowanceApplicableID");
                    dt.Columns.Remove("EmployeeID");
                    dt.Columns.Remove("AllowanceTypeID");
                    
                    string FileName = "AllowanceApplicable";

                    string attachment = "attachment; filename=" + FileName + ".xls";
                    HttpContext.Current.Response.Clear();
                    HttpContext.Current.Response.AddHeader("content-disposition", attachment);
                    HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                    string sTab = "";
                    foreach (DataColumn dc in dt.Columns)
                    {
                        HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                        sTab = "\t";
                    }
                    HttpContext.Current.Response.Write("\n");
                    int i;
                    foreach (DataRow dr in dt.Rows)
                    {
                        sTab = "";
                        string varValue = "";
                        for (i = 0; i < dt.Columns.Count; i++)
                        {
                            if (dt.Columns[i].ColumnName == "AttendanceDate")
                            {
                                varValue = Convert.ToDateTime(dr[i]).ToShortDateString();
                            }
                            else
                            {
                                varValue = dr[i].ToString();
                            }
                            

                            HttpContext.Current.Response.Write(sTab + varValue);
                            sTab = "\t";
                        }
                        HttpContext.Current.Response.Write("\n");
                    }
                    HttpContext.Current.Response.End();
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                    ajxmngr.Alert("Data Not found");
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                ajxmngr.Alert("Data Not found");
            }
        }

        protected void btnExportSummary_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32(cmbMonth.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please select Month");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                return;
            }

            DataSet ds = new DataSet();
            objWS_HR = new WS_MetaCube.WS_HR();


            objWS_HR = new WS_MetaCube.WS_HR();
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            ds = objWS_HR.Search_Allownace_Applicable(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (Convert.ToString((cmbMonth.Text == "" ? "" : cmbMonth.Text))),
                Convert.ToInt32(cmbYear.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbYear.SelectedValue),
                 Convert.ToDateTime(dtpDate.SelectedDate == null ? objLogin_Information.NullDate : dtpDate.SelectedDate),
                Convert.ToInt32(cmbStatus.SelectedValue == "" ? "0" : cmbStatus.SelectedValue),true
                , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
               );

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataTable dt = new DataTable();

                dt = ds.Tables[0].Copy();
                string FileName = "AllowanceApplicableSummary";

                string attachment = "attachment; filename=" + FileName + ".xls";
                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.AddHeader("content-disposition", attachment);
                HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                string sTab = "";
                foreach (DataColumn dc in dt.Columns)
                {
                    HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                    sTab = "\t";
                }
                HttpContext.Current.Response.Write("\n");
                int i;
                foreach (DataRow dr in dt.Rows)
                {
                    sTab = "";
                    string varValue = "";
                    for (i = 0; i < dt.Columns.Count; i++)
                    {
                        varValue = dr[i].ToString();
                        HttpContext.Current.Response.Write(sTab + varValue);
                        sTab = "\t";
                    }


                    HttpContext.Current.Response.Write("\n");
                }
                HttpContext.Current.Response.End();

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnExportSummary);
                ajxmngr.Alert("Data Not found");
            }
        }
    }
}
