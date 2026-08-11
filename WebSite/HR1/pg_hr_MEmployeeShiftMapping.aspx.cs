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
using System.Globalization;

namespace DentaSoft.HR
{
    public partial class pg_hr_MEmployeeShiftMapping : System.Web.UI.Page
    {
        //*** Replace Admin_MUserDefinedType With the your table name
        //*** Replace WS_HR With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        WS_MetaCube.WS_HR objWS_HR;


        const byte pconstDataSet_Table_HR_memployeeshiftmapping = 0;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdEmployeeInformation_Edit = "Edit";
        const string pconst_grdEmployeeInformation_Delete = "Delete";
        const string pconst_grdEmployeeInformation_EmployeeShiftMappingID = "EmployeeShiftMappingID";

        const string pconst_grdEmployeeInformation_EmployeeID = "EmployeeID#";
        const string pconst_grdEmployeeInformation_EmployeeCode = "EmployeeCode@";
        const string pconst_grdEmployeeInformation_Employee = "Employee$";
        const string pconst_grdEmployeeInformation_EmployeeShiftID = "EmployeeShiftID#";
        const string pconst_grdEmployeeInformation_EmployeeShiftCode = "EmployeeShiftCode@";
        const string pconst_grdEmployeeInformation_EmployeeShift = "EmployeeShift$";
        const string pconst_grdEmployeeInformation_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdEmployeeInformation_EffectiveTo = "EffectiveTo";
        const string pconst_grdEmployeeInformation_NewEffectiveFrom = "NewEffectiveFrom";

        const string pconst_grdEmployeeInformation_Createdby = "Createdby";
        const string pconst_grdEmployeeInformation_CreationDate = "CreationDate";
        const string pconst_grdEmployeeInformation_Modificationby = "Modificationby";
        const string pconst_grdEmployeeInformation_ModificationDate = "ModificationDate";
        const string pconst_grdEmployeeInformation_EmployeeWorkingHours = "EmployeeWorkingHours";

        const string pconst_grdEmployeeInformation_EmployeeID1 = "EmployeeID";
        const string pconst_grdEmployeeInformation_EmployeeCode1 = "EmployeeCode";
        const string pconst_grdEmployeeInformation_Employee1 = "Employee";
        const string pconst_grdEmployeeInformation_EmployeeShiftID1 = "EmployeeShiftID";
        const string pconst_grdEmployeeInformation_EmployeeShiftCode1 = "EmployeeShiftCode";
        const string pconst_grdEmployeeInformation_EmployeeShift1 = "EmployeeShift";
        const string pconst_grdEmployeeInformation_NewEffectiveFrom1 = "NewEffectiveFrom";
        const string pconst_grdEmployeeInformation_Remarks = "Remarks";


        const int pconst_grdEmployeeInformation_ColIndex_Edit = 0;
        const int pconst_grdEmployeeInformation_ColIndex_Delete = 1;
        const int pconst_grdEmployeeInformation_ColIndex_EmployeeShiftMappingID = 2;
        const int pconst_grdEmployeeInformation_ColIndex_EmployeeID = 3;
        const int pconst_grdEmployeeInformation_ColIndex_EmployeeCode = 4;
        const int pconst_grdEmployeeInformation_ColIndex_Employee = 5;
        const int pconst_grdEmployeeInformation_ColIndex_EmployeeShiftID = 6;
        const int pconst_grdEmployeeInformation_ColIndex_EmployeeShiftCode = 7;
        const int pconst_grdEmployeeInformation_ColIndex_EmployeeShift = 8;
        const int pconst_grdEmployeeInformation_ColIndex_EffectiveFrom = 9;
        const int pconst_grdEmployeeInformation_ColIndex_EffectiveTo = 10;
        const int pconst_grdEmployeeInformation_ColIndex_NewEffectiveFrom = 11;
        const int pconst_grdEmployeeInformation_ColIndex_Createdby = 12;
        const int pconst_grdEmployeeInformation_ColIndex_CreationDate = 13;
        const int pconst_grdEmployeeInformation_ColIndex_Modificationby = 14;
        const int pconst_grdEmployeeInformation_ColIndex_ModificationDate = 15;
        const int pconst_grdEmployeeInformation_ColIndex_EmployeeWorkingHours = 16;
        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition, txtPositionCode, txtPositionCode.ID, imgbtnPosition.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob, txtJobCode, txtJobCode.ID, imgbtnJob.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartment.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCode, txtWarehouseCode.ID, imgbtnWarehouse.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrgunitCode, txtOrgunitCode.ID, imgbtnOrgunit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, txtGradeCode, txtGradeCode.ID, imgbtnGrade.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode, txtCompanycode.ID, imgCompany.ID, "", 0, "");

        }
        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_MEmployeeShiftMapping"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();
            try
            {

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdEmployeeInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["HR_MEmployeeShiftMapping"] as DataSet).Tables[0], pconst_grdEmployeeInformation_EmployeeShiftCode, pconst_grdEmployeeInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdEmployeeInformation, (ViewState["HR_MEmployeeShiftMapping"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdEmployeeInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdEmployeeInformation_ColIndex_EmployeeID, pconst_grdEmployeeInformation_ColIndex_EffectiveFrom) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Date_Information_With_Repeated_Column(Session, ajxmngr, grdEmployeeInformation, (ViewState["HR_MEmployeeShiftMapping"] as DataSet).Tables[0], pconst_grdEmployeeInformation_ColIndex_EffectiveFrom, grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_EffectiveFrom].UniqueName, pconst_grdEmployeeInformation_ColIndex_EffectiveTo, grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_EffectiveTo].UniqueName, pconst_grdEmployeeInformation_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdEmployeeInformation_ColIndex_EmployeeID) == false)
                //{
                //    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdExpenseTypeAccountDefination);
                //    BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdEmployeeInformation, 0, pconst_grdEmployeeInformation_EffectiveFrom, "txtEffectiveFrom", true);
                //    ViewState["Set_Edit_Delete_Column"] = true;
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                DateTime varOldEffectiveFrom = objLogin_Information.NullDate;
                DateTime varEffectiveFrom = objLogin_Information.NullDate; ;
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {


                    varOldEffectiveFrom = varEffectiveFrom;
                    varEffectiveFrom = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString());
                    DateTime varLastProcessedDate;
                    string varErrorMsg = "";



                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString() != "")
                    {
                        varLastProcessedDate = new BL_Common.Form_Common_Method().Get_EmployeeLastSalaryProcessedDate(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), out varErrorMsg);

                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeShiftMappingID"].ToString() == "0" && varEffectiveFrom.Date < varLastProcessedDate.Date)
                        {
                            ajxmngr.Alert("Effective From Date Cannot be less than Last Salary Processed Date:" + CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(varLastProcessedDate.Month) + " " + Convert.ToString(varLastProcessedDate.Year));
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, i, pconst_grdEmployeeInformation_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeShiftMappingID"].ToString() != "0" && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true
                            && varEffectiveFrom.Date < varLastProcessedDate.Date
                            && Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"].ToString()) == "")
                        {
                            ajxmngr.Alert("Effective From Date Cannot be less than Last Salary Processed Date:" + CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(varLastProcessedDate.Month) + " " + Convert.ToString(varLastProcessedDate.Year));
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, i, pconst_grdEmployeeInformation_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                    else
                    {
                        ajxmngr.Alert("Please Provide Effective From Date");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, i, pconst_grdEmployeeInformation_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeShiftMappingID"]) == 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEmployeeInformation_Delete].ToString()) == false)
                    {
                        // DateTime varEffectiveFrom = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString());

                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("EmployeeShiftMappingID <> 0  and  EffectiveFrom > '" + varEffectiveFrom.ToShortDateString() + "'");
                        // BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_RequestDate, true);
                        if (dr != null && dr.Length > 0)
                        {
                            ajxmngr.Alert("Cannot provide EffectiveFrom Date Less than Previous EffectiveFrom Date records.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, i, pconst_grdEmployeeInformation_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeShiftMappingID"]) != 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEmployeeInformation_Edit].ToString()) == true)
                    {
                        //DateTime varEffectiveFrom = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString());

                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("Edit = 'false'  and  EffectiveTo > '" + varEffectiveFrom.ToShortDateString() + "'");
                        // BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_RequestDate, true);
                        if (dr != null && dr.Length > 0)
                        {
                            ajxmngr.Alert("Cannot provide EffectiveFrom Date Less than Previous EffectiveFrom Date records.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, i, pconst_grdEmployeeInformation_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) != System.DBNull.Value && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEmployeeInformation_Delete].ToString()) == true)
                    {
                        ajxmngr.Alert("Cannot Delete Previous Record.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, i, pconst_grdEmployeeInformation_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (i != 0 && varEffectiveFrom.Date < varOldEffectiveFrom.Date)
                    {

                        ajxmngr.Alert("Effective FromDate Sequence in a grid is not proper.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, i, pconst_grdEmployeeInformation_EffectiveFrom, true);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_MEmployeeShiftMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MEmployeeShiftMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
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
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdEmployeeInformation);
                    ViewState["HR_MEmployeeShiftMapping"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_MEmployeeShiftMapping_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromClearScreen == true)
                {
                    (ViewState["HR_MEmployeeShiftMapping"] as DataSet).Tables[0].Rows.Clear();
                    Session["HR_MEmployeeShiftMapping_Original"] = (ViewState["HR_MEmployeeShiftMapping"] as DataSet).Copy();
                }
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    SQL_MyDataSet_Detail_Information = objWS_HR.HR_MEmployeeShiftMapping_Search_Detail_Information(
                        Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                        Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                        Convert.ToInt32(hdfOrgunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrgunitID.Value),
                        Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                        Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                        Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                        Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value),
                        Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value), 0
                        );
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                    {
                        ViewState["HR_MEmployeeShiftMapping"] = SQL_MyDataSet_Detail_Information;
                        Session["HR_MEmployeeShiftMapping_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
                    else
                    {
                        ViewState["HR_MEmployeeShiftMapping"] = SQL_MyDataSet_Detail_Information;
                        Session["HR_MEmployeeShiftMapping_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
                    grdEmployeeInformation.DataSource = (DataSet)ViewState["HR_MEmployeeShiftMapping"];
                    grdEmployeeInformation.DataBind();

                    if (((DataSet)ViewState["HR_MEmployeeShiftMapping"] != null) && ((ViewState["HR_MEmployeeShiftMapping"] as DataSet).Tables[0].Rows.Count != 0) && (((DataSet)ViewState["HR_MEmployeeShiftMapping"]).IsInitialized != false))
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

                hdfCompanyID.Value = "";
                hdfDepartmentID.Value = "";
                hdfEmployeeID.Value = "";
                hdfGradeID.Value = "";
                hdfJobID.Value = "";
                hdfOrgunitID.Value = "";
                hdfPositionID.Value = "";
                hdfWarehouseID.Value = "";

                txtCompanycode.Text = "";
                txtCompany.Text = "";

                txtDepartment.Text = "";
                txtDepartmentCode.Text = "";

                txtEmployee.Text = "";
                txtEmployeeCode.Text = "";

                txtGrade.Text = "";
                txtGradeCode.Text = "";

                txtJob.Text = "";
                txtJobCode.Text = "";

                txtOrgunit.Text = "";
                txtOrgunitCode.Text = "";

                txtPosition.Text = "";
                txtPositionCode.Text = "";

                txtWarehouse.Text = "";
                txtWarehouseCode.Text = "";

                dtpFromDate.SelectedDate = null;
                dtpToDate.SelectedDate = null;

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                lnkbtnViewErrorDetails.Visible = false;
                ViewState["ScreenInEditMode"] = false;
                ViewState["Set_Edit_Delete_Column"] = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                BL_Common.Grid_Common_Function.Clear_Grid(grdEmployeeInformation);
                Set_Grid_Value_From_DataSet(false, true);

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

        protected void imgCompany_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanycode_TextChanged(sender, e);
        }
        protected void txtCompanycode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow MyDataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany,
                txtCompanycode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanycode.ID, out MyDataRow);


            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
            //   ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false,
            //   (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany,
            //   txtCompanycode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanycode.ID, out MyDataRow,
            //   0, 0, txtCompanycode.Text.Trim(), false, true, 0, 0, BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;
            hdfCompanyID.Value = MyDataRow["ID"].ToString();
            txtCompanycode.Text = MyDataRow["Code"].ToString();
            txtCompany.Text = MyDataRow["Description"].ToString();

            if (hdfCompanyID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrgunitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            }
        }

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
                (byte)BL_Common.Common.Enum_SituationID.One, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value), 0
                , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                );

            ViewState["ImageButtonClicked"] = false;

            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();

            if (hdfEmployeeID.Value != "")
            {
                Set_Grid_Value_From_DataSet(false, false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            }
            else
            {
                Clear_Page_Control();
                Set_Operation_Button();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

        protected void txtGradeCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, txtGradeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGradeCode.ID, out My_DataRow);
            hdfGradeID.Value = My_DataRow["ID"].ToString();
            txtGradeCode.Text = My_DataRow["Code"].ToString();
            txtGrade.Text = My_DataRow["Description"].ToString();
            if (hdfGradeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
            }
        }

        protected void imgbtnGrade_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGradeCode_TextChanged(sender, e);
        }

        protected void imgbtnWarehouse_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWarehouseCode_TextChanged(sender, e);
        }

        protected void txtWarehouseCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCode.Text.Trim(), false, (bool)ViewState["ImageButtonClicked"], txtWarehouseCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfWarehouseID.Value = My_DataRow["ID"].ToString();
            txtWarehouseCode.Text = My_DataRow["Code"].ToString();
            txtWarehouse.Text = My_DataRow["Description"].ToString();
            if (hdfWarehouseID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
            }
        }

        protected void imgbtnDepartment_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDepartmentCode_TextChanged(sender, e);
        }
        protected void txtDepartmentCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepartmentCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfDepartmentID.Value = My_DataRow["ID"].ToString();
            txtDepartmentCode.Text = My_DataRow["Code"].ToString();
            txtDepartment.Text = My_DataRow["Description"].ToString();
            if (hdfDepartmentID.Value != "")
            {
                Clear_Page_Control();
                Set_Operation_Button();
                hdfEmployeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            else
            {
                Clear_Page_Control();
                Set_Operation_Button();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
        }
        protected void imgbtnJob_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobCode_TextChanged(sender, e);
        }
        protected void txtJobCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob, txtJobCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;


            hdfJobID.Value = My_DataRow["ID"].ToString();
            txtJobCode.Text = My_DataRow["Code"].ToString();
            txtJob.Text = My_DataRow["Description"].ToString();
            if (hdfJobID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
            }
        }
        protected void imgbtnPosition_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPositionCode_TextChanged(sender, e);
        }
        protected void txtPositionCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition, txtPositionCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPositionCode.ID, out My_DataRow);

            hdfPositionID.Value = My_DataRow["ID"].ToString();
            txtPositionCode.Text = My_DataRow["Code"].ToString();
            txtPosition.Text = My_DataRow["Description"].ToString();
            if (hdfPositionID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
            }

        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrgunitCode_TextChanged(sender, e);
        }

        protected void txtOrgunitCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
            {
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrgunitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrgunitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value)
                    , objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrgunitCode.Text.Trim());
                ViewState["ImageButtonClicked"] = false;

                hdfOrgunitID.Value = My_DataRow["ID"].ToString();
                txtOrgunitCode.Text = My_DataRow["Code"].ToString();
                txtOrgunit.Text = My_DataRow["Description"].ToString();

                if (hdfOrgunitID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrgunitCode);
                }
            }
            else
            {
                ajxmngr.Alert((Session["HR_MEmployeeShiftMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeShiftMapping, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["HR_MEmployeeShiftMapping_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    if (Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["EmployeeID"] = Request.QueryString["ModuleID"];
                        hdfEmployeeID.Value = Request.QueryString["ModuleID"];
                        txtEmployeeCode.Text = Server.UrlDecode(Request.QueryString["Code"]);
                        txtEmployee.Text = Server.UrlDecode(Request.QueryString["Description"]);
                        Set_Grid_Value_From_DataSet(false, false);
                    }
                    else
                    {
                        Set_Grid_Value_From_DataSet(true, false);
                    }
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdEmployeeInformation, null);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lnkbtnViewErrorDetails.Visible = false;
                }
                catch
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);



            //Grid New Code
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_HR = new WS_MetaCube.WS_HR();

                //string varUOMGroupCode;
                int varError_Number = 0;

                try
                {

                    //*** Screen wise changes for parameters
                    varError_Number = objWS_HR.HR_MEmployeeShiftMapping_Save_Detail_Information((ViewState["HR_MEmployeeShiftMapping"] as DataSet));

                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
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
            Set_Grid_Value_From_DataSet(false, false);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdEmployeeInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdEmployeeInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdEmployeeInformation, (ViewState["HR_MEmployeeShiftMapping"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeshiftmapping], pconst_grdEmployeeInformation_Edit, pconst_grdEmployeeInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        //Grid New Code
        protected void grdEmployeeInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdEmployeeInformation.DataSource = (DataSet)ViewState["HR_MEmployeeShiftMapping"];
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
                //(item[pconst_grdEmployeeInformation_EmployeeShift].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdEmployeeInformation_EmployeeShift].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdEmployeeInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text = hdfEmployeeID.Value;
                (item[pconst_grdEmployeeInformation_EmployeeCode].Controls[0] as TextBox).Text = txtEmployeeCode.Text;
                (item[pconst_grdEmployeeInformation_Employee].Controls[0] as TextBox).Text = txtEmployee.Text;
                if ((item[pconst_grdEmployeeInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text != "" && (item[pconst_grdEmployeeInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text != "0")
                {
                    (item[pconst_grdEmployeeInformation_EmployeeCode].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdEmployeeInformation_Employee].Controls[0] as TextBox).Enabled = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdEmployeeInformation_EmployeeShift].Controls[0] as TextBox));
                }

                (item[pconst_grdEmployeeInformation_EffectiveTo].Controls[0] as RadDatePicker).Enabled = false;
                if ((item[pconst_grdEmployeeInformation_EffectiveTo].Controls[0] as RadDatePicker).SelectedDate != null && (item[pconst_grdEmployeeInformation_EmployeeShiftMappingID].Controls[0] as RadNumericTextBox).Text != "0")
                {
                    (item[pconst_grdEmployeeInformation_EmployeeShiftCode].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdEmployeeInformation_EmployeeShift].Controls[0] as TextBox).Enabled = false;

                    (item[pconst_grdEmployeeInformation_EffectiveFrom].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdEmployeeInformation_Remarks].Controls[0] as TextBox).Enabled = false;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdEmployeeInformation_EmployeeShift].Controls[0] as TextBox));
                }
                else
                {
                    (item[pconst_grdEmployeeInformation_EmployeeShiftCode].Controls[0] as TextBox).Enabled = true;
                    (item[pconst_grdEmployeeInformation_EmployeeShift].Controls[0] as TextBox).Enabled = true;

                    (item[pconst_grdEmployeeInformation_EffectiveFrom].Controls[0] as RadDatePicker).Enabled = true;
                    (item[pconst_grdEmployeeInformation_Remarks].Controls[0] as TextBox).Enabled = true;
                }

                (item[pconst_grdEmployeeInformation_EmployeeWorkingHours].Controls[0] as RadTimePicker).DateInput.DateFormat = "HH:mm";
                (item[pconst_grdEmployeeInformation_EmployeeWorkingHours].Controls[0] as RadTimePicker).DateInput.DisplayDateFormat = "HH:mm";
                (item[pconst_grdEmployeeInformation_EmployeeWorkingHours].Controls[0] as RadTimePicker).Enabled = false;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdEmployeeInformation, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdEmployeeInformation_EmployeeCode].Controls[0] as TextBox), (item[pconst_grdEmployeeInformation_Remarks].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdEmployeeInformation, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdEmployeeInformation_Employee].Controls[0] as TextBox), (item[pconst_grdEmployeeInformation_Remarks].Controls[0] as TextBox));
                }
            }
            if (e.Item is GridCommandItem)
            {
                hdfFixedColumnText1.Value = grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_EmployeeCode].UniqueName + "," + grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_Employee].UniqueName + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdEmployeeInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["EmployeeInformation"] = e;

                //((e.Item as GridEditableItem)[pconst_grdEmployeeInformation_EffectiveFrom].Controls[0] as RadDatePicker).Enabled = false;


                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployeeCode_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeInformation_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeInformation.ID);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_EmployeeCode].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeInformation_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShiftCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShiftCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployeeShift_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift, ((e.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShiftCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeInformation_EmployeeShiftCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeInformation.ID);                    
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift, ((e.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShiftCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeInformation_EmployeeShiftCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeInformation.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdEmployeeInformation_Employee].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdEmployeeInformation_Employee].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployeeCode_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeInformation_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeInformation.ID);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_Employee].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdEmployeeInformation_Employee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeInformation_Employee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShift].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShift].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployeeShift_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift, ((e.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShift].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeInformation_EmployeeShift.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeInformation.ID);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift, ((e.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShift].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeInformation_EmployeeShift.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeInformation.ID);
                }
            }
        }

        //Grid New Code
        protected void grdEmployeeInformation_ItemCommand(object source, GridCommandEventArgs e)
        {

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
                ViewState["HR_MEmployeeShiftMapping"] = null;
                ViewState["HR_MEmployeeShiftMapping"] = (Session["HR_MEmployeeShiftMapping_Original"] as DataSet).Copy();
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
                    if (Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value) == 0)
                    {
                        ajxmngr.Alert("Please Provide Employee.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                        e.Canceled = true;
                        return;
                    }
                }
            }

            if (e.CommandName == RadGrid.CancelCommandName)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_MEmployeeShiftMapping"];
                ViewState["HR_MEmployeeShiftMapping"] = SQL_MyDataSet_Detail_Information;
            }

        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdEmployeeInformation_EmployeeID)
                {
                    ajxmngr.Alert((Session["HR_MEmployeeShiftMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, varItemIndex, pconst_grdEmployeeInformation_EmployeeCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, varItemIndex, pconst_grdEmployeeInformation_Employee, false);
                    }

                }
                if (varColumnUniqueName == pconst_grdEmployeeInformation_EmployeeShiftID)
                {
                    ajxmngr.Alert("Please Provide Shift");
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, varItemIndex, pconst_grdEmployeeInformation_EmployeeShiftCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, varItemIndex, pconst_grdEmployeeInformation_EmployeeShift, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdEmployeeInformation_EffectiveFrom)
                {
                    ajxmngr.Alert("Please Provide Effective From Date");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, varItemIndex, pconst_grdEmployeeInformation_EffectiveFrom, false);
                }
                //if (varColumnUniqueName == pconst_grdEmployeeInformation_EffectiveTo)
                //{
                //    ajxmngr.Alert("Please Provide Effective To Date");
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, varItemIndex, pconst_grdEmployeeInformation_EffectiveTo, false);
                //}
                //if (varColumnUniqueName == pconst_grdEmployeeInformation_NewEffectiveFrom)
                //{
                //    ajxmngr.Alert((Session["HR_MEmployeeShiftMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, varItemIndex, pconst_grdEmployeeInformation_NewEffectiveFrom, false);
                //}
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_MEmployeeShiftMapping"];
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
                                DataSet_Row[pconst_grdEmployeeInformation_Delete] = false;
                                DataSet_Row[pconst_grdEmployeeInformation_EmployeeShiftMappingID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                ViewState["HR_MEmployeeShiftMapping"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdEmployeeInformation_Edit] = true;
                                ViewState["HR_MEmployeeShiftMapping"] = SQL_MyDataSet_Detail_Information;
                            }

                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdEmployeeInformation.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_MEmployeeShiftMapping"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdEmployeeInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdEmployeeInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdEmployeeInformation_Delete].ToString()));
                    ViewState["HR_MEmployeeShiftMapping"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Set_Employee_Row(GridEditableItem varGridEditableItem)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32((varGridEditableItem[pconst_grdEmployeeInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text) != 0)
            {
                DataSet SQL_MyDataSet_For_Employee = new DataSet();
                objWS_HR = new WS_MetaCube.WS_HR();

                SQL_MyDataSet_For_Employee = objWS_HR.HR_MEmployeeShiftMapping_Search_Detail_Information(
                    Convert.ToInt32((varGridEditableItem[pconst_grdEmployeeInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text),
                    0, 0, 0, 0, 0, 0, 0, 0);

                if (SQL_MyDataSet_For_Employee.Tables[0].Rows.Count == 1)
                {
                    (varGridEditableItem[pconst_grdEmployeeInformation_EffectiveFrom].Controls[0] as RadDatePicker).SelectedDate = Convert.ToDateTime((SQL_MyDataSet_For_Employee.Tables[0].Rows[0]["EffectiveFrom"]).ToString() == "" ? Convert.ToString(objLogin_Information.NullDate) : (SQL_MyDataSet_For_Employee.Tables[0].Rows[0]["EffectiveFrom"]).ToString());
                    (varGridEditableItem[pconst_grdEmployeeInformation_EffectiveTo].Controls[0] as RadDatePicker).SelectedDate = Convert.ToDateTime((SQL_MyDataSet_For_Employee.Tables[0].Rows[0]["EffectiveTo"]).ToString() == "" ? Convert.ToString(objLogin_Information.NullDate) : (SQL_MyDataSet_For_Employee.Tables[0].Rows[0]["EffectiveTo"]).ToString());
                    //(varGridEditableItem[pconst_grdEmployeeInformation_NewEffectiveFrom].Controls[0] as RadDatePicker).SelectedDate = Convert.ToDateTime((SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_NewEffectiveFrom1]).ToString() == "" ? null : (SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_NewEffectiveFrom1]).ToString());
                    (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeShiftID].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_EmployeeShiftID1].ToString();
                    (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeShiftCode].Controls[0] as TextBox).Text = SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_EmployeeShiftCode1].ToString();
                    (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeShift].Controls[0] as TextBox).Text = SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_EmployeeShift1].ToString();
                    (varGridEditableItem[pconst_grdEmployeeInformation_Createdby].Controls[0] as TextBox).Text = SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_Createdby].ToString();
                    (varGridEditableItem[pconst_grdEmployeeInformation_CreationDate].Controls[0] as TextBox).Text = (SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_CreationDate]).ToString() == "" ? Convert.ToString(objLogin_Information.NullDate) : (SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_CreationDate]).ToString();
                    (varGridEditableItem[pconst_grdEmployeeInformation_Modificationby].Controls[0] as TextBox).Text = SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_Modificationby].ToString();
                    (varGridEditableItem[pconst_grdEmployeeInformation_ModificationDate].Controls[0] as TextBox).Text = (SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_ModificationDate]).ToString() == "" ? Convert.ToString(objLogin_Information.NullDate) : (SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_ModificationDate]).ToString();
                    (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeWorkingHours].Controls[0] as RadTimePicker).SelectedDate = Convert.ToDateTime((SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_EmployeeWorkingHours]).ToString() == "" ? Convert.ToString(objLogin_Information.NullDate) : (SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_EmployeeWorkingHours]).ToString());
                }
                else
                {
                    (varGridEditableItem[pconst_grdEmployeeInformation_EffectiveFrom].Controls[0] as RadDatePicker).SelectedDate = null;
                    (varGridEditableItem[pconst_grdEmployeeInformation_EffectiveTo].Controls[0] as RadDatePicker).SelectedDate = null;
                    (varGridEditableItem[pconst_grdEmployeeInformation_NewEffectiveFrom].Controls[0] as RadDatePicker).SelectedDate = null;
                }
            }
        }

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdEmployeeInformation_EmployeeCode.ToString()), out My_DataRow,
            //            objLogin_Information.LoginReferenceID,
            //            Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
            //            Convert.ToInt32(hdfOrgunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrgunitID.Value),
            //            Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
            //            0, (sender as TextBox).Text.ToString(), 0, 0, objLogin_Information.NullDate,
            //            BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false,
                Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdEmployeeInformation_EmployeeCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdEmployeeInformation_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            Set_Employee_Row(varGridEditableItem);

            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdEmployeeInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeShift].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdEmployeeInformation, (varGridEditableItem[grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_EmployeeCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_Employee].UniqueName].Controls[0] as TextBox).Text);
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeInformation_Employee].Controls[0] as TextBox));
                }
            }
        }

        protected void txtEmployeeShift_TextChanged(object sender, EventArgs e)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift, (sender as TextBox).Text.ToString(), false,
                Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdEmployeeInformation_EmployeeShiftCode.ToString()), out My_DataRow);



            (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeShiftID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeShiftCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeShift].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdEmployeeInformation_EmployeeShiftID].Controls[0] as RadNumericTextBox).Text != "")
            {
                string varErrorMsg = "";

                varErrorMsg = objWS_HR.Validation_HR_MEmployeeShiftMapping(hdfEmployeeID.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID.Value),
                                                                           Convert.ToInt32((varGridEditableItem[pconst_grdEmployeeInformation_EmployeeShiftID].Controls[0] as RadNumericTextBox).Text),
                                                                           0);
                if (varErrorMsg == "")
                {
                    DateTime varTimeIn = Convert.ToDateTime(My_DataRow["TimeIn"].ToString());
                    DateTime varTimeOut = Convert.ToDateTime(My_DataRow["TimeOut"].ToString());

                    (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeWorkingHours].Controls[0] as RadTimePicker).SelectedDate = Convert.ToDateTime((objLogin_Information.NullDate.Date.ToString("yyyy-MM-dd").ToString() + " " + (varTimeOut - varTimeIn).ToString()));
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeInformation_EffectiveFrom].Controls[0] as RadDatePicker));
                }
                else
                {
                    (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeShiftID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeShiftCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeShift].Controls[0] as TextBox).Text = "";


                    ajxmngr.Alert(varErrorMsg);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeShiftCode].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeShiftCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeShift].Controls[0] as TextBox));
                }
            }


        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            objWS_HR = new WS_MetaCube.WS_HR();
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeShiftMapping);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOrgunitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrgunitID);
                                                varControlArrayList.Add(txtOrgunitCode);
                                                varControlArrayList.Add(txtOrgunit);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfOrgunitID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrgunitCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                        {
                                            if (varSearchComponent[2].ToString() == txtWarehouseCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfWarehouseID);
                                                varControlArrayList.Add(txtWarehouseCode);
                                                varControlArrayList.Add(txtWarehouse);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.Two);
                                                if (hdfWarehouseID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition:
                                        {
                                            if (varSearchComponent[2].ToString() == txtPositionCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPositionID);
                                                varControlArrayList.Add(txtPositionCode);
                                                varControlArrayList.Add(txtPosition);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                                if (hdfPositionID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob:
                                        {
                                            if (varSearchComponent[2].ToString() == txtJobCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfJobID);
                                                varControlArrayList.Add(txtJobCode);
                                                varControlArrayList.Add(txtJob);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.Two);
                                                if (hdfJobID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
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
                                                varControlArrayList.Add(txtCompany);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfCompanyID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrgunitCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDepartmentCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfDepartmentID);
                                                varControlArrayList.Add(txtDepartmentCode);
                                                varControlArrayList.Add(txtDepartment);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfDepartmentID.Value != "")
                                                {
                                                    hdfEmployeeID.Value = "";
                                                    txtEmployeeCode.Text = "";
                                                    txtEmployee.Text = "";
                                                    Clear_Page_Control();
                                                    Set_Operation_Button();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                }
                                                else
                                                {
                                                    Clear_Page_Control();
                                                    Set_Operation_Button();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade:
                                        {
                                            if (varSearchComponent[2].ToString() == txtGradeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfGradeID);
                                                varControlArrayList.Add(txtGradeCode);
                                                varControlArrayList.Add(txtGrade);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (txtGradeCode.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
                                                }
                                            }
                                        }
                                        break;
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
                                                    Set_Grid_Value_From_DataSet(false, false);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                                                }
                                                else
                                                {
                                                    Clear_Page_Control();
                                                    Set_Operation_Button();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                }

                                            }
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdEmployeeInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["EmployeeInformation"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdEmployeeInformation_EmployeeCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_Employee].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        Session["EmployeeInformation"] = null;
                                                        hdfSearchComponent.Value = "";

                                                        Set_Employee_Row((e1.Item as GridEditableItem));

                                                        if (((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShiftCode].Controls[0] as TextBox));
                                                            BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdEmployeeInformation, ((e1.Item as GridEditableItem)[grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_EmployeeCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_Employee].UniqueName].Controls[0] as TextBox).Text);
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_Employee].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    Session["EmployeeInformation"] = null;
                                                }

                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdEmployeeInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["EmployeeInformation"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdEmployeeInformation_EmployeeShiftCode)
                                                    {


                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShiftID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShiftCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShift].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                        Session["EmployeeInformation"] = null;
                                                        hdfSearchComponent.Value = "";



                                                        if (((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShiftID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            string varErrorMsg = "";

                                                            varErrorMsg = objWS_HR.Validation_HR_MEmployeeShiftMapping(hdfEmployeeID.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID.Value),
                                                                                                                        Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShiftID].Controls[0] as RadNumericTextBox).Text),
                                                                                                                       0);

                                                            DataTable dt = (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0].Select("Select = 1").CopyToDataTable();
                                                            if (varErrorMsg == "")
                                                            {
                                                                DateTime varTimeIn = Convert.ToDateTime(dt.Rows[0]["TimeIn"].ToString());
                                                                DateTime varTimeOut = Convert.ToDateTime(dt.Rows[0]["TimeOut"].ToString());

                                                                ((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeWorkingHours].Controls[0] as RadTimePicker).SelectedDate = Convert.ToDateTime((objLogin_Information.NullDate.Date.ToString("yyyy-MM-dd").ToString() + " " + (varTimeOut - varTimeIn).ToString()));
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_EffectiveFrom].Controls[0] as RadDatePicker));
                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShiftID].Controls[0] as RadNumericTextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShiftCode].Controls[0] as TextBox).Text = "";
                                                                ((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShift].Controls[0] as TextBox).Text = "";

                                                                ajxmngr.Alert(varErrorMsg);
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShiftCode].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShiftCode].Controls[0] as TextBox));
                                                        }

                                                    }
                                                    Session["EmployeeInformation"] = null;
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
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_Employee].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["EmployeeInformation"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtEmployeeShift_TextChanged(((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShiftCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtEmployeeShift_TextChanged(((e1.Item as GridEditableItem)[pconst_grdEmployeeInformation_EmployeeShift].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataSet)ViewState["HR_TEmployeeShiftMapping_UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();


        }

        protected void btnSyncDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_HR = new WS_MetaCube.WS_HR();


            if (txtEmployeeCode.Text == "")
            {
                ajxmngr.Alert("Please Provide Employee");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                return;
            }

            if (dtpFromDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please provide From Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                return;
            }
            if (dtpToDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please provide To Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpToDate);
                return;
            }
            if (dtpToDate.SelectedDate < dtpFromDate.SelectedDate)
            {
                ajxmngr.Alert("To Date cannot be less than From Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpToDate);
                return;
            }

            if (dtpToDate.SelectedDate > objLogin_Information.ServerDate.Date)
            {
                ajxmngr.Alert("To Date cannot be greater than server Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpToDate);
                return;
            }

            DateTime varFromDate = Convert.ToDateTime(dtpFromDate.SelectedDate);
            DateTime varToDate = Convert.ToDateTime(dtpToDate.SelectedDate);

            if (txtEmployeeCode.Text != "" && (varToDate - varFromDate).TotalDays > 30)
            {
                ajxmngr.Alert("Cannot be Re-Sync attendance for more than 30 days.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpToDate);
                return;
            }

            string varErrorMsg = "";
            DateTime varLastProcessedDate;
            varLastProcessedDate = new BL_Common.Form_Common_Method().Get_EmployeeLastSalaryProcessedDate(Convert.ToInt32(hdfEmployeeID.Value), out varErrorMsg);

            if (varErrorMsg == "" && (dtpFromDate.SelectedDate < varLastProcessedDate.Date))
            {
                ajxmngr.Alert("From Date Cannot be less than Last Salary Processed Date:" + CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(varLastProcessedDate.Month) + " " + Convert.ToString(varLastProcessedDate.Year));
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                return;
            }
            if (varErrorMsg != "")
            {
                ajxmngr.Alert(varErrorMsg);
                return;
            }
            bool varIsExist = false;
            varIsExist = objWS_HR.fn_check_AttendenceProcess
                (
                Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate),
                Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate)
                );
            if (varIsExist)
            {
                ajxmngr.Alert("Attendance has been processed. can not be Sync !!!");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSyncDetails);
                return;
            }

            int varError_Number = 0;
            DataSet dsErrorDetails;

            dsErrorDetails = objWS_HR.HR_SyncAttendance_Check_Detail_Information(Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate), txtEmployeeCode.Text);

            if (dsErrorDetails != null && dsErrorDetails.Tables[0].Rows.Count > 0)
            {
                ViewState["HR_TEmployeeShiftMapping_UploadErrorDetails"] = dsErrorDetails;

                lnkbtnViewErrorDetails.Visible = true;
                ajxmngr.Alert("Incorrect data found in file.");
                return;

            }
            else if (dsErrorDetails != null)
            {
                varError_Number = objWS_HR.HR_SyncAttendance_Save_Detail_Information(Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate), txtEmployeeCode.Text);

                if (varError_Number == 0)
                {
                    lnkbtnViewErrorDetails.Visible = false;
                    ajxmngr.Alert("Re-Sync Attendance according to Shift Mapping completed successfully.");
                    lblMessage.Text = "Re-Sync Attendance according to Shift Mapping completed successfully.";
                }
                else
                {
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    else
                    {
                        ajxmngr.Alert("Re-Sync Attendance according to Shift Mapping Failed.");
                    }

                    lblMessage.Text = "Re-Sync Attendance according to Shift Mapping Failed.";

                }
            }
            else
            {
                ajxmngr.Alert("Re-Sync Attendance according to Shift Mapping Failed.");
                lblMessage.Text = "Re-Sync Attendance according to Shift Mapping Failed.";
            }

        }

    }
}
