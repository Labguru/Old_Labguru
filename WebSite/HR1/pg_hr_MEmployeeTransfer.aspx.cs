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
using BL_Common;

namespace DentaSoft.HR
{
    public partial class pg_hr_MEmployeeTransfer : System.Web.UI.Page
    {
        //*** Replace Admin_MUserDefinedType With the your table name
        //*** Replace WS_HR With Your Module Name 
        //*** Add Form related Message In Table.

        WS_MetaCube.WS_HR objWS_HR;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        const byte pconstDataSet_Table_HR_mEmployeeDepartmentmapping = 0;


        int CompanyID = 0;
        int ChartOfAccountID = 0;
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
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_MEmployeeDepartmentMapping"];

            DataSet SQL_MyDataSet_Detail_EmployeeTransfer_Information;
            SQL_MyDataSet_Detail_EmployeeTransfer_Information = (ViewState["EmployeeTransfer_Dataset_MySQLDataSet"] as DataSet);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();
            try
            {
                string Message = string.Empty;
                Message = Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]);
                //if (Convert.ToString(ConfigurationManager.AppSettings["Company"]) == "Illusion")
                //{
                //    Message = "Laxmi";
                //}
                //else if (Convert.ToString(ConfigurationManager.AppSettings["Company"]) == "Laxmi")
                //{
                //    Message = "Illusion";
                //}

                if (objWS_HR.Check_Employee_Exists(txtEmployeeCode.Text, txtEmployee.Text))
                {
                    ajxmngr.Alert("Employee Already Exists in " + Message + " ..!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (SQL_MyDataSet_Detail_EmployeeTransfer_Information != null && SQL_MyDataSet_Detail_EmployeeTransfer_Information.Tables[0].Rows.Count != 0)
                {
                    int varCount = SQL_MyDataSet_Detail_EmployeeTransfer_Information.Tables[0].Rows.Count;
                    for (int i = 0; i < SQL_MyDataSet_Detail_EmployeeTransfer_Information.Tables[0].Rows.Count; i++)
                    {
                        if ((SQL_MyDataSet_Detail_EmployeeTransfer_Information.Tables[0].Rows[i]["TargetShiftID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_EmployeeTransfer_Information.Tables[0].Rows[i]["TargetShiftID"].ToString()) == "0")
                        {
                            ajxmngr.Alert("Please Select Target Shift ...!");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeTransferDetails, i, "TargetShiftID", true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    if ((SQL_MyDataSet_Detail_EmployeeTransfer_Information.Tables[0].Rows[varCount - 1]["TargetShiftID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_EmployeeTransfer_Information.Tables[0].Rows[varCount - 1]["TargetShiftID"].ToString()) != cmbShift.SelectedValue)
                    {
                        ajxmngr.Alert("Target shift in grid of last row should be same as current shift ...!");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeTransferDetails, (varCount - 1), "TargetShiftID", true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            catch (Exception)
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


        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_MEmployeeDepartmentMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MEmployeeDepartmentMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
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
                if (varFromPageLoad == true)
                {
                    ViewState["HR_MEmployeeDepartmentMapping"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MEmployeeDepartmentMapping_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromClearScreen == true)
                {
                    (ViewState["HR_MEmployeeDepartmentMapping"] as DataSet).Tables[0].Rows.Clear();
                    Session["HR_MEmployeeDepartmentMapping_Original"] = (ViewState["HR_MEmployeeDepartmentMapping"] as DataSet).Copy();
                }
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    SQL_MyDataSet_Detail_Information = objWS_HR.HR_MEmployeeDepartmentMapping_Search_Detail_Information(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value));
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                    {
                        ViewState["HR_MEmployeeDepartmentMapping"] = SQL_MyDataSet_Detail_Information;
                        Session["HR_MEmployeeDepartmentMapping_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
                    else
                    {
                        ViewState["HR_MEmployeeDepartmentMapping"] = SQL_MyDataSet_Detail_Information;
                        Session["HR_MEmployeeDepartmentMapping_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                SearchResult = objWS_ProductionPlanning.PP_MEmployee_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee,
                       objLogin_Information.OrganizationLanguageID,
                       objLogin_Information.LoginLanguageID,
                       0,
                       txtEmployeeCode.Text.Trim(),
                       "",
                       0, objLogin_Information.NullDate, 0, 0, 0, objLogin_Information.NullDate,
                       "", 0, objLogin_Information.NullDate, 0, objLogin_Information.NullDate,
                       "", "", 0, objLogin_Information.NullDate, 0, 0, false, 0, out Sql_MyDataSet,
                       out SQL_MyDataAdapter, 0);

                ViewState["HR_memployee_Transfer_DataSet"] = Sql_MyDataSet;
                Session["HR_memployee_Transfer_DataAdapter"] = SQL_MyDataAdapter;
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
                //cmbDatabase.SelectedValue = "0";.

               // cmbDatabase.Items.Clear();
                cmbOrganizationUnitCode.Items.Clear(); 
                cmbDepartment.Items.Clear();
                cmbCurrentProcess.Items.Clear();
                cmbShift.Items.Clear();
                cmbDesignation.Items.Clear();
                cmbEmployeetype.Items.Clear();
                cmblocation.Items.Clear();
                cmbAdvanceACGroup.Items.Clear();
                cmbLoanACGroup.Items.Clear();
                cmbState.Items.Clear();
                cmbCity.Items.Clear();
                cmbCostCenter.Items.Clear();
                cmbCostCenter.SelectedValue = "0";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                ViewState["ScreenInEditMode"] = false;
                ViewState["Set_Edit_Delete_Column"] = true;


                if ((ViewState["EmployeeTransfer_Dataset_MySQLDataSet"]) != null)
                {
                    (ViewState["EmployeeTransfer_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows.Clear();
                    grdEmployeeTransferDetails.DataSource = (ViewState["EmployeeTransfer_Dataset_MySQLDataSet"] as DataSet);
                }
                else
                {
                    grdEmployeeTransferDetails.DataSource = null;
                }
                grdEmployeeTransferDetails.DataBind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);

                //Set_Grid_Value_From_DataSet(false, true);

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

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false,
            //        Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
                //1, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value)
                (byte)BL_Common.Common.Enum_SituationID.One, 0, 0, 0
                , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                );

            ViewState["ImageButtonClicked"] = false;

            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();

            if (hdfEmployeeID.Value != "")
            {
                Set_Grid_Value_From_DataSet(false, false);
                btnUpdatelotnumber_Click(null, null);
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            }
            else
            {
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
                    ViewState["EmployeeID"] = 0;
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeTransfer, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["HR_MEmployeeDepartmentMapping_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    if (Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["EmployeeID"] = Request.QueryString["ModuleID"];
                        hdfEmployeeID.Value = Request.QueryString["ModuleID"];
                        txtEmployeeCode.Text = Server.UrlDecode(Request.QueryString["Code"]);
                        txtEmployee.Text = Server.UrlDecode(Request.QueryString["Description"]);
                        txtEmployeeCode.Enabled = false;
                        txtEmployee.Enabled = false;
                        Set_Grid_Value_From_DataSet(false, false);
                        //btnUpdatelotnumber_Click(null, null);
                    }
                    else
                    {
                        txtEmployeeCode.Enabled = true;
                        txtEmployee.Enabled = true;
                        Set_Grid_Value_From_DataSet(true, false);
                        //btnUpdatelotnumber_Click(null, null);
                    }
                    var dbName = Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]).ToString().ToUpper();
                    lblScreenInformation.Text = "TRANSFER EMPLOYEE FROM " + dbName + " TO OTHER COMPANY";
                                        
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDatabase, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.DatabaseConfiguration, BL_Common.Common.Enum_ComboListType.Clt_Boundid,dbName,"EmployeeTransfer");
                    //Fill_Combo();
                    Set_Operation_Button();
                    //Check_Employee_Exists();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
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
            if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
            {
                //Grid New Code
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    var DatabaseName = cmbDatabase.SelectedItem.Text;
                    var CompanName = Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]).ToString();

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


                    //if (Convert.ToString(ConfigurationManager.AppSettings["Company"]) == "Illusion")
                    //{
                    //    CompanyID = 2;
                    //    ChartOfAccountID = 2;
                    //}
                    //else if (Convert.ToString(ConfigurationManager.AppSettings["Company"]) == "Laxmi")
                    //{
                    //    CompanyID = 1;
                    //    ChartOfAccountID = 1;
                    //}
                    ChartOfAccountID = Convert.ToInt32(ViewState["ChartOfAccountID"]);
                    CompanyID = Convert.ToInt32(ViewState["CompanyID"]);

                    string FullName = txtEmployee.Text.Trim();
                    string[] EmpName = FullName.Split(' ');
                    string FirstName = EmpName[0];

                    //string varUOMGroupCode;
                    int varError_Number = 0;
                    string varEmployeeCode = "";
                    int varEmployeeID = 0;
                    try
                    {
                        EmployeeOtherInfo EmployeeOtherInfo = new EmployeeOtherInfo();
                        EmployeeOtherInfo.MiddelName = (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["MiddelName"].ToString().Trim();
                        EmployeeOtherInfo.LastName = (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["LastName"].ToString().Trim();
                        EmployeeOtherInfo.Address1 = (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Address1"].ToString().Trim();
                        EmployeeOtherInfo.Address2 = (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Address2"].ToString().Trim();
                        EmployeeOtherInfo.City = Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CityId"].ToString());//Convert.ToInt32(cmbCity.SelectedValue);
                        EmployeeOtherInfo.CityCode = Convert.ToString((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CityCode"].ToString());
                        //EmployeeOtherInfo.stat = Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CityId"].ToString());//Convert.ToInt32(cmbCity.SelectedValue);
                        EmployeeOtherInfo.Pincode = (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Pincode"].ToString();
                        
                        EmployeeOtherInfo.Parm_Address1 = (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Parm_Address1"].ToString().Trim();
                        EmployeeOtherInfo.Parm_Address2 = (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Parm_Address2"].ToString().Trim();
                        EmployeeOtherInfo.Parm_StateID = Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Parm_StateID"].ToString());
                        EmployeeOtherInfo.Parm_StateCode = Convert.ToString((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Parm_State"].ToString());
                        EmployeeOtherInfo.Parm_CityID = Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Parm_CityID"].ToString());
                        EmployeeOtherInfo.Parm_CityCode = Convert.ToString((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Parm_City"].ToString());
                        EmployeeOtherInfo.Parm_Pincode = Convert.ToString((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Parm_Pincode"].ToString());
                        //EmployeeOtherInfo.WorkStateID = Convert.ToInt32(cmbState.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbState.SelectedValue);
                        //EmployeeOtherInfo.WorkCityID = Convert.ToInt32(cmbCity.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCity.SelectedValue);
                        EmployeeOtherInfo.QualificationID = Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["QualificationID"].ToString());
                        EmployeeOtherInfo.ProcessID = Convert.ToInt32(cmbCurrentProcess.SelectedValue); //Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ProcessID"].ToString());
                        EmployeeOtherInfo.WorkStateID = Convert.ToInt32(cmbState.SelectedValue); //Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["WorkStateID"].ToString());
                        EmployeeOtherInfo.WorkCityID = Convert.ToInt32(cmbCity.SelectedValue); //Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["WorkCityID"].ToString());

                        EmployeeOtherInfo.MobileNo1 = Convert.ToString((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["MobileNo1"].ToString());
                        EmployeeOtherInfo.MobileNo2 = Convert.ToString((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["MobileNo2"].ToString());
                        EmployeeOtherInfo.LandlineNumber = Convert.ToString((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["LandlineNumber"].ToString());
                        EmployeeOtherInfo.ConsiderForSalary = Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ConsiderForSalary"].ToString());
                        EmployeeOtherInfo.NumberingsystemDetailID = -1;//Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["NumberingSystemDetailID"].ToString());
                        EmployeeOtherInfo.IsTransfer = false;
                        EmployeeOtherInfo.IsTransferred = true;
                        EmployeeOtherInfo.Applicable_For = Convert.ToString((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Applicable_For"].ToString());
                        EmployeeOtherInfo.CategoryID = Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CategoryID"].ToString());

                        EmployeeOtherInfo.PerformanceBonusApplicable = Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["PerformanceBonusApplicable"].ToString());
                        EmployeeOtherInfo.PerformanceBonusAmt = Convert.ToDecimal((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["PerformanceBonusRate"].ToString());
                        EmployeeOtherInfo.SubcategoryID = Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["SubCategoryID"].ToString());
                        EmployeeOtherInfo.TransferFrom = CompanName; 
                        EmployeeOtherInfo.Subcategory1ID = Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Subcategory1ID"].ToString());

                        EmployeeOtherInfo.Months = Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Month"].ToString());
                        EmployeeOtherInfo.Year = Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Month"].ToString());
                        EmployeeOtherInfo.Brief = Convert.ToString((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Brief"].ToString().Trim());
                        EmployeeOtherInfo.ActivityInterest = Convert.ToString((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ActivityInterest"].ToString().Trim());
                        EmployeeOtherInfo.IsHRManager = false;
                        EmployeeOtherInfo.IsHRManagerID = 0;
                        EmployeeOtherInfo.HasRejoin = Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["HasRejoin"].ToString());
                        EmployeeOtherInfo.IsTargetBased = Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["IsTargetBased"].ToString());
                        EmployeeOtherInfo.DiwaliBonusApplicable = Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["DiwaliBonusApplicable"].ToString());
                        EmployeeOtherInfo.LeaveEncashmentApplicable = Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["LeaveEncashmentApplicable"].ToString());
                        EmployeeOtherInfo.IsLeaveApplicable = Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["IsLeaveApplicable"].ToString());
                        EmployeeOtherInfo.AadhaarCard_Name = Convert.ToString((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Name_AadhaarCard"].ToString().Trim());
                        EmployeeOtherInfo.IsTransferFlag = true;
                        EmployeeOtherInfo.Qualification = Convert.ToString((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Qualification"].ToString().Trim());




                        //*** Screen wise changes for parameters
                        varError_Number = objWS_ProductionPlanning.PP_MEmployee_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee,
                                                    objLogin_Information.LoginLanguageID,
                                                    objLogin_Information.LoginReferenceID,
                                                    txtEmployeeCode.Text.Trim(),
                                                    FirstName,
                                                    //txtEmployee.Text.Trim(), 
                                                    Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["HandlesDelResponsibility"].ToString()),
                                                    Convert.ToByte((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["GenderID"].ToString()),
                                                    Convert.ToDateTime((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["DateOfBirth"].ToString() == "" ? objLogin_Information.NullDate.ToString() : (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["DateOfBirth"].ToString()),
                                                    Convert.ToByte((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["MaritalStatusID"].ToString()),
                                                    Convert.ToByte((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["NationalityCountryID"].ToString()),
                                                    Convert.ToByte((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ReligionID"].ToString()),
                                                    Convert.ToDateTime((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["DateOfJoining"].ToString() == "" ? objLogin_Information.NullDate.ToString() : (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["DateOfJoining"].ToString()),
                                                    (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ReferenceEntryNumber"].ToString().Trim(),
                                                    Convert.ToInt16((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ProbationPeriodUnit"].ToString() == "" ? "0": (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ProbationPeriodUnit"].ToString()),
                                                    Convert.ToByte((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ProbationPeriodDurationID"].ToString()),
                                                    Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["EmployeeTypeUserdefineTypeID"].ToString()),
                                                    Convert.ToDateTime((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ConfirmationDate"].ToString() == "" ? objLogin_Information.NullDate.ToString() : (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ConfirmationDate"].ToString()),
                                                    Convert.ToInt32(cmbDesignation.SelectedValue == "" ? "0" : cmbDesignation.SelectedValue),
                                                    Convert.ToDateTime((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ActualConfirmationDate"].ToString() == "" ? objLogin_Information.NullDate.ToString() : (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ActualConfirmationDate"].ToString()),
                                                    (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["OfficialEmailID"].ToString(),
                                                    (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["PersonalEmailID"].ToString(),
                                                    Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["PurchasingGroupMember"].ToString()),
                                                    false,

                                                    0,
                                                    Convert.ToDateTime((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["DateOfSeparation"].ToString() == "" ? objLogin_Information.NullDate.ToString() : (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["DateOfSeparation"].ToString()),
                                                    Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ReasonOfSeparationUserdefineTypeID"].ToString()),
                                                    1,
                                                    1,
                                                    Session["ScanImage"] as byte[],
                                                    false,
                                                     Convert.ToInt32(cmbShift.SelectedValue == "" ? "0" : cmbShift.SelectedValue),
                                                     Convert.ToInt32(cmblocation.SelectedValue == "" ? "0" : cmblocation.SelectedValue),
                                                     //---New Added--//
                                                     Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["AirTicketID"].ToString()),
                                                     Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["BonusTypeID"].ToString()),
                                                     0,//Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Bonus"].ToString()),
                                                     Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["AssetLocationID"].ToString()),
                                                     Convert.ToDateTime((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["VacationStartDate"].ToString() == "" ? objLogin_Information.NullDate.ToString() : (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["VacationStartDate"].ToString()),
                                                     Convert.ToDateTime((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["VacationReentryDate"].ToString() == "" ? objLogin_Information.NullDate.ToString() : (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["VacationReentryDate"].ToString()),
                                                     Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["EmployeeIsManager"].ToString()),
                                                     Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["EmployeeIsPartner"].ToString()),
                                                     Convert.ToInt32(cmbCostCenter.SelectedValue == "" ? "0" : cmbCostCenter.SelectedValue),
                                                     Convert.ToByte((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Agreementfor"].ToString()),
                                                     Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["EOSCalculationTemplateID"].ToString()),
                                                     Convert.ToByte((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["BloodGroupID"].ToString()),
                                                     Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["TicketMoneyApplicable"].ToString()),
                                                     Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["SalaryDoesNotDependOnAttendance"].ToString()),
                                                     Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["RaiseEmployeeDocumentExpiryAlert"].ToString()),

                                                     Convert.ToString((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ContactPerson"].ToString()),
                                                     Convert.ToString((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ContactNumber"].ToString()),
                                                     Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["RelationUserdefineTypeID"].ToString()),
                                                     Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["VacationAllowAfterDays1"].ToString()),
                                                     Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["VacationAllowAfterDays2"].ToString()),
                                                     Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["VacationAllowAfterDays3"].ToString()),
                                                     Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["VacationAllowAfterDays4"].ToString()),
                                                     Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["TotalServiceDays1"].ToString()),
                                                     Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["TotalServiceDays2"].ToString()),
                                                     Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["TotalServiceDays3"].ToString()),
                                                     Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["TotalServiceDays4"].ToString()),
                                                     Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["TotalServiceDays4"].ToString()),
                                                     Convert.ToByte(cmbEmployeetype.SelectedValue == "" ? "0" : cmbEmployeetype.SelectedValue),
                                                     //Convert.ToByte((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["EmployeeTypeID"].ToString()),
                                                     //--New Added--//
                                                     Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["AuthorizeRedoProcess"].ToString()),
                                                     Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["AuthorizeRequery"].ToString()),
                                                     Convert.ToString((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["PFno"].ToString()),
                                                     Convert.ToString((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["UANno"].ToString()),
                                                     Convert.ToByte(cmblocation.SelectedValue == "" ? "0" : cmblocation.SelectedValue),
                                                     Convert.ToDecimal((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["GrossSalary"].ToString()),
                                                     Convert.ToByte((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["SalaryType"].ToString()),
                                                     Convert.ToDateTime((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["WorkingHours"].ToString()),
                                                     Convert.ToString((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["BankName"].ToString()),
                                                     Convert.ToString((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["AccountNo"].ToString()),
                                                     Convert.ToByte((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["SalaryBasedOn"].ToString()),
                                                     Convert.ToString((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["PANno"].ToString()),
                                                     Convert.ToString((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ESICno"].ToString()),
                                                     Convert.ToDateTime((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["BankAccountActivationDate"].ToString() == "" ? objLogin_Information.NullDate.ToString() : (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["BankAccountActivationDate"].ToString()),
                                                     Convert.ToByte((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["HolidayMasterID"].ToString()),
                                                     false,
                                                     0,
                                                     Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ISPhysicallydisable"].ToString()),
                                                     Convert.ToByte(cmbDepartment.SelectedValue == "" ? "0" : cmbDepartment.SelectedValue),
                                                     null, null,
                                                     (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)] as DataSet),
                                                     ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)] as DataSet).Copy()),
                                                     null, out varEmployeeCode, out varEmployeeID,
                                                     Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["IsLeft"].ToString()),
                                                     Convert.ToInt32(cmbState.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbState.SelectedValue),
                                                     (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Adharcardno"].ToString(),
                                                     (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["IFSCcode"].ToString(),
                                                     Convert.ToInt32((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["GeneralLedgerAccountID"].ToString()),
                                                     Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["OptforPF"].ToString()),
                                                     Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["OptforESIC"].ToString()),
                                                     Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["SmeAsCurrAdd"].ToString()),
                                                     Convert.ToInt32(cmbOrganizationUnitCode.SelectedValue == "" ? "0" : cmbOrganizationUnitCode.SelectedValue),
                                                     Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["AttendanceBasedonShift"].ToString()),
                                                     Convert.ToBoolean((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["TDSApplicable"].ToString()),
                                                     Convert.ToByte((ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["AadharcarInfo"].ToString() == "True" ? 1 : 0),
                                                     Convert.ToInt32(cmbAdvanceACGroup.SelectedValue == "" ? "0" : cmbAdvanceACGroup.SelectedValue),
                                                     Convert.ToInt32(cmbLoanACGroup.SelectedValue == "" ? "0" : cmbLoanACGroup.SelectedValue),
                                                     ChartOfAccountID, CompanyID, objLogin_Information.LocalCurrencyID,
                                                     EmployeeOtherInfo, true, (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["MiddelName"].ToString().Trim(), 
                                                     (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["LastName"].ToString().Trim(),
                                                     (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["LocationCode"].ToString(),
                                                     (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["StateCode"].ToString()
                                                     );

                        if (varError_Number == 0)
                        {
                            varError_Number = objWS_HR.Save_Detail_Information_Transfer(varEmployeeID, (ViewState["EmployeeTransfer_Dataset_MySQLDataSet"] as DataSet));
                        }
                        if (varError_Number == 0)
                        {
                            varError_Number = objWS_HR.HR_EmployeeTransfer_AttendanceTransfer(txtEmployeeCode.Text.Trim(), CompanName, objLogin_Information.LoginUserID);
                        }
                        if (varError_Number == 0)
                        {
                            varError_Number = objWS_HR.PP_MEmployeeTransferDetail_Insert(
                            Convert.ToInt32(cmbOrganizationUnitCode.SelectedValue == "" ? "0" : cmbOrganizationUnitCode.SelectedValue),
                            Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value), Convert.ToInt32(cmbDepartment.SelectedValue == "" ? "0" : cmbDepartment.SelectedValue), Convert.ToInt32(cmbShift.SelectedValue == "" ? "0" : cmbShift.SelectedValue), Convert.ToInt32(cmbDesignation.SelectedValue == "" ? "0" : cmbDesignation.SelectedValue), Convert.ToInt32(cmbEmployeetype.SelectedValue == "" ? "0" : cmbEmployeetype.SelectedValue),
                            Convert.ToInt32(cmblocation.SelectedValue == "" ? "0" : cmblocation.SelectedValue), Convert.ToInt32(cmbAdvanceACGroup.SelectedValue == "" ? "0" : cmbAdvanceACGroup.SelectedValue),
                            Convert.ToInt32(cmbLoanACGroup.SelectedValue == "" ? "0" : cmbLoanACGroup.SelectedValue), Convert.ToInt32(cmbState.SelectedValue == "" ? "0" : cmbState.SelectedValue), Convert.ToInt32(cmbCity.SelectedValue == "" ? "0" : cmbCity.SelectedValue),
                            Convert.ToInt32(cmbCostCenter.SelectedValue == "" ? "0" : cmbCostCenter.SelectedValue),DatabaseName);
                        }
                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            Clear_Page_Control();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                            ajxmngr.Alert("Employee Transfer Successfully.");
                            //Set_Grid_Value_From_DataSet(false, false);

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
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_HR = null;

                    }
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                cmbDatabase.SelectedValue = "0";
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
            Set_Grid_Value_From_DataSet(false, false);
            btnUpdatelotnumber_Click(null, null);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeDepartmentMapping);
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
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value != "")
                                                {
                                                    Set_Grid_Value_From_DataSet(false, false);
                                                    btnUpdatelotnumber_Click(null, null);
                                                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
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

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["EmployeeInformation"];
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["EmployeeInformation"];
                }
            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>      
        protected void cmbState_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbState.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCity, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbState.SelectedValue, 3,ChartOfAccountID,CompanyID);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCity);
            }
            else
            {
                cmbState.SelectedValue = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbState);
            }
        }
        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbEmployeetype, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 1, ChartOfAccountID, CompanyID);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbState, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 2, ChartOfAccountID, CompanyID);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAdvanceACGroup, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 4,ChartOfAccountID,CompanyID);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLoanACGroup, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 4, ChartOfAccountID, CompanyID);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDepartment, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 5, ChartOfAccountID, CompanyID);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDesignation, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 6, ChartOfAccountID, CompanyID);
            
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbShift, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 8, ChartOfAccountID, CompanyID);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmblocation, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 9, ChartOfAccountID, CompanyID);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCostCenter, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 10, ChartOfAccountID, CompanyID);
        }

        protected void Check_Employee_Exists()
        {
            string Message = string.Empty;

            //if (Convert.ToString(ConfigurationManager.AppSettings["Company"]) == "Illusion")
            //{
            //    Message = "Laxmi";
            //}
            //else if (Convert.ToString(ConfigurationManager.AppSettings["Company"]) == "Laxmi")
            //{
            //    Message = "Illusion";
            //}
            Message = cmbDatabase.SelectedItem.Text;

            if (objWS_HR.Check_Employee_Exists(txtEmployeeCode.Text, txtEmployee.Text))
            {
                ajxmngr.Alert("Employee Already Exists in " + Message + " ..!");
                btnSave.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDatabase);
                return;
            }
            else
            {
                btnSave.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDatabase);
            }
        }


        protected void grdEmployeeTransferDetails_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_grdEmployeeTransferDetails"]) == true)
            {
                for (int i = 0; i < grdEmployeeTransferDetails.Items.Count; i++)
                {
                    grdEmployeeTransferDetails.Items[i].Edit = true;
                }
                ViewState["Set_Edit_grdEmployeeTransferDetails"] = false;
                grdEmployeeTransferDetails.Rebind();
            }
        }
        protected void grdEmployeeTransferDetails_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdEmployeeTransferDetails, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdEmployeeTransferDetails, e, BL_Common.Common.Enum_SoftwareComponent.Account);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                ((e.Item as GridEditableItem)["EmployeeShiftCode"].Controls[0] as TextBox).Enabled = false;
                ((e.Item as GridEditableItem)["EmployeeShiftCode"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["EmployeeShift"].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)["EmployeeShift"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["EffectiveFrom"].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)["EffectiveFrom"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["EffectiveTo"].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)["EffectiveTo"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["Remarks"].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)["Remarks"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["Createdby"].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)["Createdby"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["CreationDate"].Controls[0] as TextBox).Enabled = false;
                ((e.Item as GridEditableItem)["CreationDate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["Modificationby"].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)["Modificationby"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)["ModificationDate"].Controls[0] as TextBox).Enabled = false;
                ((e.Item as GridEditableItem)["ModificationDate"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdEmployeeTransferDetails, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item["RefDocDate"].Controls[0] as RadDatePicker), (item["Remark"].Controls[0] as TextBox));
            }
        }

        protected void grdEmployeeTransferDetails_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdEmployeeTransferDetails.DataSource = (ViewState["EmployeeTransfer_Dataset_MySQLDataSet"] as DataSet).Tables[0];
            }
        }
        protected void btnUpdatelotnumber_Click(object sender, EventArgs e)
        {
            try
            {
                
                ViewState["Set_Edit_grdEmployeeTransferDetails"] = true;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet Dataset_MySQL_DataSet = new DataSet();

                Dataset_MySQL_DataSet = objWS_HR.Search_Detail_Information_Tranfer(
                        Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value));
                grdEmployeeTransferDetails.DataSource = Dataset_MySQL_DataSet;
                grdEmployeeTransferDetails.DataBind();
                ViewState["EmployeeTransfer_Dataset_MySQLDataSet"] = Dataset_MySQL_DataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_ProductionPlanning.Dispose();
            }
        }
        protected void dsTargetShift_Init(object sender, EventArgs e)
        {
            

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsTargetShift, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_MEmployeeTransfer, objLogin_Information.LoginCompanyID);
        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (ViewState["EmployeeTransfer_Dataset_MySQLDataSet"] as DataSet);
                for (int i = 0; i < grdEmployeeTransferDetails.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdEmployeeTransferDetails.PageSize * grdEmployeeTransferDetails.CurrentPageIndex) + i]["TargetShiftID"] = (grdEmployeeTransferDetails.Items[i]["TargetShiftID"].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdEmployeeTransferDetails.Items[i]["TargetShiftID"].Controls[0] as RadComboBox).SelectedValue;
                }
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                ViewState["EmployeeTransfer_Dataset_MySQLDataSet"] = SQL_MyDataSet_Detail_Information;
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

        protected void cmbDatabase_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //if (cmbDatabase.SelectedValue == "" || cmbDatabase.SelectedValue == "0")
            //{
            //    ajxmngr.Alert("Please select Company");
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDatabase);
            //    return;
            //}
            //else
            {
                //Check_Employee_Transfer();
               
                var DatabaseName = cmbDatabase.SelectedItem.Text.ToUpper();
                if (DatabaseName == "")
                {
                    Clear_Page_Control();
                }
                else
                {
                    var connectionSting = "DentaSoftConnectionStringTransfer" + cmbDatabase.SelectedItem.Text;
                   
                    BL_Common.Login_Information.varConnectionStringTransfer = ConfigurationManager.ConnectionStrings["" + connectionSting + ""].ToString();
                    //Check_Employee_Exists();
                    bool result = objWS_HR.Check_Employee_Exists(txtEmployeeCode.Text, txtEmployee.Text);
                    if (result == true)
                    {
                        Clear_Page_Control();
                        ajxmngr.Alert("Employee Already Exists in " + DatabaseName + " ..!");
                        btnSave.Enabled = false;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDatabase);
                        return;
                    }
                    else
                    {
                        Clear_Page_Control();
                        dsTargetShift_Init(null, null);
                        
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnitCode, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 7, ChartOfAccountID, CompanyID);
                        btnUpdatelotnumber_Click(null, null);
                    }
                   
                }
            }

            
            //lblScreenInformation.Text = "TRANSFER EMPLOYEE FROM " + CompanyName + " TO " + DatabaseName + " COMPANY";

        }

        protected void cmbOrganizationUnitCode_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            if (cmbOrganizationUnitCode.SelectedValue == "")
            {
                ajxmngr.Alert("Please select Organization Unit");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrganizationUnitCode);
                return;
            }
            else
            {

                DataSet Dataset_MySQL_DataSet = new DataSet();
                Dataset_MySQL_DataSet = objWS_HR.GetChartOfAccountIdAndCompanyId(Convert.ToInt32(cmbOrganizationUnitCode.SelectedValue));
                if (Dataset_MySQL_DataSet != null)
                {
                    ChartOfAccountID = Convert.ToInt32(Dataset_MySQL_DataSet.Tables[0].Rows[0]["ChartOfAccountID"]);
                    CompanyID = Convert.ToInt32(Dataset_MySQL_DataSet.Tables[0].Rows[0]["CompanyID"]);
                    ViewState["ChartOfAccountID"] = Convert.ToInt32(Dataset_MySQL_DataSet.Tables[0].Rows[0]["ChartOfAccountID"]);
                    ViewState["CompanyID"] = Convert.ToInt32(Dataset_MySQL_DataSet.Tables[0].Rows[0]["CompanyID"]);
                    Fill_Combo();
                    //Check_Employee_Exists();
                    
                }
                
            }
        }

        protected void cmbDepartment_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbDepartment.SelectedValue != "0")
            {
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDepartment, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 5, ChartOfAccountID, CompanyID);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrentProcess, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbDepartment.SelectedValue, 11, ChartOfAccountID,CompanyID);//rupesh
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrentProcess);
            }
            else
            {
                cmbCurrentProcess.SelectedValue = "0";
                cmbCurrentProcess.Items.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
            }
        }

        
    }
}
