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
using System.Collections;

namespace DentaSoft.HR
{
    public partial class pg_HR_TBonus_and_LeaveSalary : System.Web.UI.Page
    {
        //*** Replace Admin_MUserDefinedType With the your table name
        //*** Replace WS_HR With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        WS_MetaCube.WS_HR objWS_HR;


        const byte pconstDataSet_Table_hr_MEmployeePerformanceBonus = 0;
        const string pconst_grdBlankSpace = "&nbsp;";
        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdEmployeeInformation_Edit = "Edit";
        const string pconst_grdEmployeeInformation_EmployeeID = "EmployeeID";
        const string pconst_grdEmployeeInformation_EmployeeCode = "EmployeeCode";
        const string pconst_grdEmployeeInformation_Employee = "Employee";
        const string pconst_grdEmployeeInformation_Month = "Month";
        const string pconst_grdEmployeeInformation_Year = "Year";
        const string pconst_grdEmployeeInformation_Rate = "Amount";
        const string pconst_grdEmployeeInformation_Remark = "Remark#";
        const string pconst_grdEmployeeInformation_StatusID = "StatusID";
        const string pconst_grdEmployeeInformation_Createdby = "Createdby";
        const string pconst_grdEmployeeInformation_CreationDate = "CreationDate";
        const string pconst_grdEmployeeInformation_Modificationby = "Modificationby";
        const string pconst_grdEmployeeInformation_ModificationDate = "ModificationDate";
        const string pconst_grdEmployeeInformation_IsSalaryProcess = "SalaryProcessed";

        const int pconst_grdEmployeeInformation_ColIndex_Edit = 0;
        const int pconst_grdEmployeeInformation_ColIndex_EmployeeID = 1;
        const int pconst_grdEmployeeInformation_ColIndex_EmployeeCode = 2;
        const int pconst_grdEmployeeInformation_ColIndex_Employee = 3;
        const int pconst_grdEmployeeInformation_ColIndex_Month = 4;
        const int pconst_grdEmployeeInformation_ColIndex_Year = 5;
        const int pconst_grdEmployeeInformation_ColIndex_Rate = 6;
        const int pconst_grdEmployeeInformation_ColIndex_Remark = 7;
        const int pconst_grdEmployeeInformation_ColIndex_Createdby = 8;
        const int pconst_grdEmployeeInformation_ColIndex_CreationDate = 9;
        const int pconst_grdEmployeeInformation_ColIndex_Modificationby = 10;
        const int pconst_grdEmployeeInformation_ColIndex_ModificationDate = 11;
        const int pconst_grdEmployeeInformation_ColIndex_IsSalaryProcess = 12;
        const int pconst_grdEmployeeInformation_ColIndex_StatusID = 13;
        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");

        }
        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_TBonus_and_LeaveSalary"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();
            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdEmployeeInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (grdEmployeeInformation.Items.Count <= 0)
                {
                    ajxmngr.Alert("Nothing to save");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void cmbReportType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            if (cmbReportType.SelectedValue != "0")
            {
                ViewState["ExportToExcel"] = 0;
                bool ExportToExcel = BL_Common.Form_Common_Method.Check_For_Security(Convert.ToInt16(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel_SP);
                ViewState["ExportToExcel"] = ExportToExcel;
            }
            grdEmployeeInformation.DataSource = "";
            grdEmployeeInformation.DataBind();
        }

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_TBonus_and_LeaveSalary_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_TBonus_and_LeaveSalary_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                //Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdEmployeeInformation);
                    ViewState["HR_TBonus_and_LeaveSalary"] = SQL_MyDataSet_Detail_Information;
                    Session["hr_MEmployeePerformanceBonus_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromClearScreen == true)
                {
                    (ViewState["HR_TBonus_and_LeaveSalary"] as DataSet).Tables[0].Rows.Clear();
                    Session["hr_MEmployeePerformanceBonus_Original"] = (ViewState["HR_TBonus_and_LeaveSalary"] as DataSet).Copy();
                }
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    SQL_MyDataSet_Detail_Information = objWS_HR.Get_Bonus(
                        Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                        Convert.ToInt32(cmbCalendar.SelectedValue),
                        Convert.ToInt32(cmbReportType.SelectedValue),
                        (cmbMonth.Text == "" ? "" : cmbMonth.Text),
                        Convert.ToInt32(cmbYear.SelectedValue == "" ? "0" : cmbYear.SelectedValue)
                        , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID,objLogin_Information.LoginOrganizationUnitID
                        );

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                    {
                        ViewState["HR_TBonus_and_LeaveSalary"] = SQL_MyDataSet_Detail_Information;
                        Session["hr_MEmployeePerformanceBonus_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
                    else
                    {
                        ViewState["HR_TBonus_and_LeaveSalary"] = SQL_MyDataSet_Detail_Information;
                        Session["hr_MEmployeePerformanceBonus_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                        ajxmngr.Alert("No Record Found.");
                    }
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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad, bool varFromClearScreen)
        {
            try
            {

                if (Search_Detail_Information(varFromPageLoad, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdEmployeeInformation);
                    grdEmployeeInformation.DataSource = (DataSet)ViewState["HR_TBonus_and_LeaveSalary"];
                    grdEmployeeInformation.DataBind();

                    if (((DataSet)ViewState["HR_TBonus_and_LeaveSalary"] != null) && ((ViewState["HR_TBonus_and_LeaveSalary"] as DataSet).Tables[0].Rows.Count != 0) && (((DataSet)ViewState["HR_TBonus_and_LeaveSalary"]).IsInitialized != false))
                    {
                        ViewState["ScreenInEditMode"] = true;
                        Set_Operation_Button();
                    }
                    else
                    {
                        ViewState["ScreenInEditMode"] = false;
                        Set_Operation_Button();
                    }

                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion


        #region Clear_Page_Control

        private void Clear_Page_Control()
        {

            try
            {
                //*** Screen wise changes
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                hdfEmployeeID.Value = "";
                txtEmployee.Text = "";
                txtEmployeeCode.Text = "";
                cmbCalendar.SelectedValue = objLogin_Information.LoginFinancialYearID.ToString();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();


                ViewState["ScreenInEditMode"] = false;
                ViewState["Set_Edit_Delete_Column"] = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                BL_Common.Grid_Common_Function.Clear_Grid(grdEmployeeInformation);
                Set_Grid_Value_From_DataSet(false, true);
                lnkbtnViewErrorDetails.Visible = false;
            }
            catch (Exception ex)
            {

                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {

            }
        }

        #endregion


        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCodeHeader_TextChanged(sender, e);
        }
        protected void txtEmployeeCodeHeader_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
              (byte)BL_Common.Common.Enum_SituationID.One, 0, 0, objLogin_Information.LoginOrganizationUnitID
              , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);

            ViewState["ImageButtonClicked"] = false;

            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();

            if (hdfEmployeeID.Value != "")
            {
                //Set_Grid_Value_From_DataSet(false, true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            else
            {
                Set_Grid_Value_From_DataSet(false, true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }



        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    ViewState["ExportToExcel"] = false;
                    ViewState["EmployeeID"] = 0;
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TBonus_and_LeaveSalary, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["HR_TBonus_and_LeaveSalary_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_LabTechnicianPerformance_Report, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_TBonus_and_LeaveSalary), objLogin_Information.LoginRoleID, 0);


                    cmbReportType.Items.Insert(0, new RadComboBoxItem("", BL_Common.Common.Const_Zero_Value_In_String_DataType));
                    cmbReportType.SelectedValue = "0";

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCalendar, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToByte(3), Convert.ToInt32(objLogin_Information.LoginCompanyID), false);
                    cmbCalendar.SelectedValue = objLogin_Information.LoginFinancialYearID.ToString();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_CurrentYear, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    cmbMonth.SelectedValue = System.DateTime.Now.Month.ToString();
                    cmbYear.SelectedValue = System.DateTime.Now.Year.ToString();

                    Set_Grid_Value_From_DataSet(true, false);
                    lnkbtnViewErrorDetails.Visible = false;
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdEmployeeInformation, null);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch(Exception ex)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_HR = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                int Type = 0;
                //string varUOMGroupCode;
                int varError_Number = 0;

                try
                {
                    if (cmbReportType.SelectedValue == "14020")
                    {
                        Type = 1;
                    }
                    else if (cmbReportType.SelectedValue == "14019")
                    {
                        Type = 2;
                    }
                    else if (cmbReportType.SelectedValue == "14021")
                    {
                        Type = 3;
                    }
                    //*** Screen wise changes for parameters
                    varError_Number = objWS_HR.Bonus_salary_Update((ViewState["HR_TBonus_and_LeaveSalary"] as DataSet), Type);

                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
                        ajxmngr.Alert("Record saved successfully.");
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        Set_Grid_Value_From_DataSet(false, false);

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
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_HR = null;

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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please select Type..");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
                return;
            }
            ViewState["ExportToExcel"] = 0;
            bool ExportToExcel = BL_Common.Form_Common_Method.Check_For_Security(Convert.ToInt16(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel_SP);
            ViewState["ExportToExcel"] = ExportToExcel;

            if (cmbMonth.Text.Trim() != "" && Convert.ToInt32(cmbYear.SelectedValue == "" ? "0" : cmbYear.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please select Year");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbYear);
                return;
            }

            if (cmbMonth.Text.Trim() == "" && Convert.ToInt32(cmbYear.SelectedValue == "" ? "0" : cmbYear.SelectedValue) != 0)
            {
                ajxmngr.Alert("Please select Month");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                return;
            }
            Set_Grid_Value_From_DataSet(false, false);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdEmployeeInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdEmployeeInformation.Items.Count; i++)
                {
                    //BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdEmployeeInformation, (ViewState["HR_TBonus_and_LeaveSalary"] as DataSet).Tables[pconstDataSet_Table_hr_MEmployeePerformanceBonus], pconst_grdEmployeeInformation_Edit, pconst_grdEmployeeInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        //Grid New Code
        protected void grdEmployeeInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdEmployeeInformation.DataSource = (DataSet)ViewState["HR_TBonus_and_LeaveSalary"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdEmployeeInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdEmployeeInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdEmployeeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdEmployeeInformation);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;


                //(item[pconst_grdEmployeeInformation_Rate].Controls[0] as RadNumericTextBox).MinValue = 1;
                //(item[pconst_grdEmployeeInformation_Rate].Controls[0] as RadNumericTextBox).MaxValue = 100000;
                (item[pconst_grdEmployeeInformation_Rate].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 4;
                (item[pconst_grdEmployeeInformation_Rate].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                //(item[pconst_grdEmployeeInformation_Rate].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 4;
                (item[pconst_grdEmployeeInformation_Month].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdEmployeeInformation_Month].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdEmployeeInformation_Year].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdEmployeeInformation_Year].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                (item[pconst_grdEmployeeInformation_Employee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdEmployeeInformation_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdEmployeeInformation, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdEmployeeInformation_EmployeeCode].Controls[0] as TextBox), (item[pconst_grdEmployeeInformation_Month].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdEmployeeInformation, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdEmployeeInformation_Rate].Controls[0] as RadNumericTextBox), (item[pconst_grdEmployeeInformation_Month].Controls[0] as TextBox));
                }
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdEmployeeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdEmployeeInformation_Rate].Controls[0] as RadNumericTextBox), (item[pconst_grdEmployeeInformation_Remark].Controls[0] as TextBox));
            }


        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdEmployeeInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                if ((bool)ViewState["ExportToExcel"] == false)
                {
                    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                    BtnExceltoExcel.Visible = false;
                }
            }//End
        }

        //Grid New Code
        protected void grdEmployeeInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            if ((e.CommandName == RadGrid.EditCommandName))
            {
                if (grdEmployeeInformation.Items[e.Item.ItemIndex][pconst_grdEmployeeInformation_StatusID].Text == "2" && ((e.CommandName == RadGrid.EditCommandName)))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit not allowed as Ledger entry posted for selected Benefit , month and year.");
                    return;
                }
            }


            if ((e.CommandName == RadGrid.EditCommandName))
            {
                if ((grdEmployeeInformation.Items[e.Item.ItemIndex][pconst_grdEmployeeInformation_IsSalaryProcess].Text) == "1"
                         && ((e.CommandName == RadGrid.EditCommandName)))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit not allowed salary process has been done for selected Month and Year.");
                    return;
                }
            }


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
                ViewState["HR_TBonus_and_LeaveSalary"] = null;
                ViewState["HR_TBonus_and_LeaveSalary"] = (Session["hr_MEmployeePerformanceBonus_Original"] as DataSet).Copy();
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
                    if (grdEmployeeInformation.EditItems.Count != 0 || grdEmployeeInformation.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }

            if (e.CommandName == RadGrid.CancelCommandName)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_TBonus_and_LeaveSalary"];
                ViewState["HR_TBonus_and_LeaveSalary"] = SQL_MyDataSet_Detail_Information;
            }

        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdEmployeeInformation_Remark)
                {
                    ajxmngr.Alert("Please Provide Remark");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, varItemIndex, pconst_grdEmployeeInformation_Remark, false);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_TBonus_and_LeaveSalary"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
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
                                //DataSet_Row[pconst_grdEmployeeInformation_Delete] = false;
                                DataSet_Row[pconst_grdEmployeeInformation_EmployeeID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                ViewState["HR_TBonus_and_LeaveSalary"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdEmployeeInformation_Edit] = true;
                                ViewState["HR_TBonus_and_LeaveSalary"] = SQL_MyDataSet_Detail_Information;
                            }

                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdEmployeeInformation.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_TBonus_and_LeaveSalary"];
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdEmployeeInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdEmployeeInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdEmployeeInformation_Delete].ToString()));
                    ViewState["HR_TBonus_and_LeaveSalary"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception aa)
            {
                ajxmngr.Alert(aa.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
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
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TBonus_and_LeaveSalary);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeID);
                                                varControlArrayList.Add(txtEmployeeCode);
                                                varControlArrayList.Add(txtEmployee);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value != "")
                                                {

                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {

                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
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

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });


            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>
        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataTable)ViewState["UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }
        protected void btnAttached_Click(object sender, EventArgs e)
        {

            objWS_HR = new WS_MetaCube.WS_HR();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet ds_result = new DataSet();

            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_TBonus_and_LeaveSalary"];

            if (cmbReportType.SelectedValue != "14021")
            {
                ajxmngr.Alert(" Report Type Should be Gratuity.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
                return;
            }
            if (fuBtnUpload.HasFile == true)
            {
                string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                if (varFileExt.ToLower() == ".xls" || varFileExt.ToLower() == ".xlsx")
                {
                    string strFileName = fuBtnUpload.FileName;
                    string strFileType = varFileExt;
                    string strNewPath = string.Empty;

                    if (varFileExt.ToLower() == ".xls")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 4) != "Gratuity")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xlsx")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "Gratuity")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xls")
                    {
                        strFileType = ".xls";//".xlsx";
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xls";// ".xlsx";
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    else if (varFileExt.ToLower() == ".xlsx")
                    {
                        strFileType = ".xlsx";//".xlsx";
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xlsx";// ".xlsx";
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    else
                    {
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    ViewState["strFileType"] = strFileType;
                    ViewState["strNewPath"] = strNewPath;

                    ds_result = objWS_HR.Gratuity_Import
                                (ViewState["strFileType"].ToString(), ViewState["strNewPath"].ToString(), Convert.ToInt32(cmbCalendar.SelectedValue),
                                objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationID);

                    if (ds_result != null && ds_result.Tables[0].Rows.Count > 0)
                    {
                        if (ds_result == null || ds_result.Tables[1].Rows.Count == 0)
                        {
                            ViewState["HR_TBonus_and_LeaveSalary"] = ds_result;
                            grdEmployeeInformation.DataSource = (DataSet)ViewState["HR_TBonus_and_LeaveSalary"]; ;
                            grdEmployeeInformation.DataBind();
                            SQL_MyDataSet_Detail_Information = ds_result;
                            ViewState["UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                            ViewState["Set_Edit_Delete_Column"] = true;

                        }
                        else
                        {
                            ds_result.Tables[0].Rows.Clear();
                            SQL_MyDataSet_Detail_Information = ds_result;
                            ViewState["Detail_Original"] = ds_result.Copy();
                            grdEmployeeInformation.DataSource = ds_result;
                            grdEmployeeInformation.DataBind();
                            ViewState["UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                    }
                    else
                    {
                        ds_result.Tables[0].Rows.Clear();
                        SQL_MyDataSet_Detail_Information = ds_result;
                        ViewState["Detail_Original"] = ds_result.Copy();
                        grdEmployeeInformation.DataSource = ds_result;
                        grdEmployeeInformation.DataBind();

                        if (ds_result == null || ds_result.Tables[1].Rows.Count > 0)
                        {
                            ViewState["UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                        else
                        {
                            ds_result.Tables[1].Rows.Clear();
                            ViewState["UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                            ajxmngr.Alert("No Records Found.");
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert("File type should be .xls or .xslx");
                }
            }

            else
            {
                ajxmngr.Alert("File not found");
            }
            objWS_HR.Dispose();

        }
    }
}
