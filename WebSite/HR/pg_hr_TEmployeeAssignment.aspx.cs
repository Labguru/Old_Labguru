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

namespace DentaSoft.HR
{
    public partial class pg_hr_TEmployeeAssignment : System.Web.UI.Page
    {
        //*** Replace HR_memployeeassignment With the your table name
        //*** Replace WS_HR With Your Module Name
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        WS_MetaCube.WS_HR objWS_HR;
        WS_DentaSoft.WS_Common objWS_Common;

        int pvarDataSet_RowCounter;

        const byte pconstDataSet_Table_HR_memployeeassignment = 0;
        const byte pconstDataSet_Table_HR_memployeeassignment_Detail = 0;
        //*** Changes required if module is different

        const string pconst_grdJobResponsibility_Edit = "Edit";
        const string pconst_grdJobResponsibility_Delete = "Delete";
        const string pconst_grdJobResponsibility_EmployeeResponsibilityID = "EmployeeResponsibilityID";
        const string pconst_grdJobResponsibility_EmployeeID = "EmployeeID";
        const string pconst_grdJobResponsibility_AmendmentNo = "AmendmentNo";
        const string pconst_grdJobResponsibility_JobResponsibilityID = "JobResponsibilityID#";
        const string pconst_grdJobResponsibility_JobResponsibilityCode = "JobResponsibilityCode@";
        const string pconst_grdJobResponsibility_JobResponsibility = "JobResponsibility$";
        const string pconst_grdJobResponsibility_JobResponsibility1 = "JobResponsibility1";
        const string pconst_grdJobResponsibility_DurationID = "DurationID#";
        const string pconst_grdJobResponsibility_Duration = "Duration";
        const string pconst_grdJobResponsibility_IsMandatory = "IsMandatory";
        const string pconst_grdJobResponsibility_Createdby = "Createdby";
        const string pconst_grdJobResponsibility_CreationDate = "CreationDate";
        const string pconst_grdJobResponsibility_ModifyBy = "ModifyBy";
        const string pconst_grdJobResponsibility_ModificationDate = "ModificationDate";

        const int pconst_grdJobResponsibility_ColIndex_Edit = 0;
        const int pconst_grdJobResponsibility_ColIndex_Delete = 1;
        const int pconst_grdJobResponsibility_ColIndex_EmployeeResponsibilityID = 2;
        const int pconst_grdJobResponsibility_ColIndex_EmployeeID = 3;
        const int pconst_grdJobResponsibility_ColIndex_AmendmentNo = 4;
        const int pconst_grdJobResponsibility_ColIndex_JobResponsibilityID = 5;
        const int pconst_grdJobResponsibility_ColIndex_JobResponsibilityCode = 6;
        const int pconst_grdJobResponsibility_ColIndex_JobResponsibility = 7;
        const int pconst_grdJobResponsibility_ColIndex_DurationID = 8;
        const int pconst_grdJobResponsibility_ColIndex_Duration = 9;
        const int pconst_grdJobResponsibility_ColIndex_IsMandatory = 10;
        const int pconst_grdJobResponsibility_ColIndex_Createdby = 11;
        const int pconst_grdJobResponsibility_ColIndex_CreationDate = 12;
        const int pconst_grdJobResponsibility_ColIndex_ModifyBy = 13;
        const int pconst_grdJobResponsibility_ColIndex_ModificationDate = 14;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                //rqfvEmployeeCode.ErrorMessage = (Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvDepartmentCode.ErrorMessage = (Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                //rqfvGradeCode.ErrorMessage = (Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                //rqfvJobCode.ErrorMessage = (Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                //rqfvPositionCode.ErrorMessage = (Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                //rqfvRegulatoryRegin.ErrorMessage = (Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //rqfvSupervisorCode.ErrorMessage = (Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                //rqfvSupervisorAssignmentNo.ErrorMessage = (Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
            }

            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        public void Set_Focus_To_Contol_After_Department(object sender)
        {
            if (sender == txtDepartmentCode)
            {
                if (txtDepartmentCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                }
                else if (txtJobCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                }
                else if (txtGradeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
                }
                else if (txtPositionCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
                }
                else
                {
                    rdtabEmployeeAsignment.SelectedIndex = 2;
                    rdmulpageEmployeeAsignment.SelectedIndex = 2;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupervisorCode);

                }
            }
            else if (sender == txtJobCode)
            {
                if (txtJobCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                }
                else if (txtGradeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
                }
                else if (txtPositionCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
                }
                else
                {
                    rdtabEmployeeAsignment.SelectedIndex = 2;
                    rdmulpageEmployeeAsignment.SelectedIndex = 2;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupervisorCode);

                }
            }
            else if (sender == txtGradeCode)
            {
                 if (txtGradeCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
                }
                else if (txtPositionCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
                }
                else
                {
                    rdtabEmployeeAsignment.SelectedIndex = 2;
                    rdmulpageEmployeeAsignment.SelectedIndex = 2;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupervisorCode);

                }
            }
            else if (sender == txtPositionCode)
            {
                 if (txtPositionCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
                }
                else
                {
                    rdtabEmployeeAsignment.SelectedIndex = 2;
                    rdmulpageEmployeeAsignment.SelectedIndex = 2;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupervisorCode);

                }
            }
        }

      
        
        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);

                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (bool)ViewState["ScreenInEditMode"], cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool varIsRecordWise_Max_Amendno)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                hdfEmployeeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();
                txtEmployeeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["EmployeeCode"].ToString();
                txtEmployeeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Employee"].ToString();
                cmbAssignmentNo.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["AmendmentNo"].ToString();
                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                cmbEmployeetype.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["EmployeeTypeID"].ToString();
                txtDateofJoining.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["DateOfJoining"]).ToShortDateString());
               // txtEffectiveFrom.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]).ToShortDateString());
               // Set_Calendar_Property(txtEffectiveFrom, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]));

                chkIsMemberOfSalesTeam.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["IsSalesMan"]);

                hdfPositionID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["PositionID"].ToString();
                txtPositionCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["PositionCode"].ToString();
                txtPositionDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Position"].ToString();
                ViewState["PositionID"] = hdfPositionID.Value;
                ViewState["PositionCode"] = txtPositionCode.Text;
                ViewState["PositionDescription"] = txtPositionDescription.Text;

                ViewState["Detail_Info_Changed"] = false;

                hdfDepartmentID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["DepartmentID"].ToString();
                txtDepartmentCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["DepartmentCode"].ToString();
                txtDepartmentDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Department"].ToString();
                ViewState["DepartmentID"] = hdfDepartmentID.Value;
                ViewState["DepartmentCode"] = txtDepartmentCode.Text;
                ViewState["DepartmentDescription"] = txtDepartmentDescription.Text;

                hdfJobID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["JobID"].ToString();
                txtJobCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["JobCode"].ToString();
                txtJobDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Job"].ToString();
                ViewState["JobID"] = hdfJobID.Value;
                ViewState["JobCode"] = txtJobCode.Text;
                ViewState["JobDescription"] = txtJobDescription.Text;

                hdfGradeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["GradeID"].ToString();
                txtGradeCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["GradeCode"].ToString();
                txtGradeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Grade"].ToString();
                ViewState["GradeID"] = hdfGradeID.Value;
                ViewState["GradeCode"] = txtGradeCode.Text;
                ViewState["GradeDescription"] = txtGradeDescription.Text;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, 0, true, true);

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["CostCenterHierarchyChange_NumberingsystemID"].ToString() == "")
                {
                    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                }
                else
                {
                    cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["CostCenterHierarchyChange_NumberingsystemID"].ToString();
                    txtNumberingTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["CostCenterHierarchyChange_Numberingsystem"].ToString();

                    Set_Numbering_System_ViewState();
                }
                cmbRegulatoryRegin.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["CountryID"].ToString();
                hdfCompanyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCompanyCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompanyDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Company"].ToString();
                hdfOUID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOUCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOUDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfWarehouseID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["WarehouseID"].ToString();
                txtWarehouseCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["WarehouseCode"].ToString();
                txtWarehouseDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Warehouse"].ToString();

                hdfSupervisorID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorEmployeeID"].ToString();
                txtSupervisorCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorEmployeeCode"].ToString();
                txtSupervisorDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorEmployee"].ToString();
                txtSupervisorAssignmentNo.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorAmendmentNo"].ToString());

                hdfPosition1ID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorPositionID"].ToString();
                txtPosition1Code.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorPositionCode"].ToString();
                txtPosition1Description.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorPosition"].ToString();
                hdfDepartment1ID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorDepartmentID"].ToString();
                txtDepartment1Code.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorDepartmentCode"].ToString();
                txtDepartment1Description.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorDepartment"].ToString();

                hdfJob1ID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorJobID"].ToString();
                txtJob1Code.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorJobCode"].ToString();
                txtJob1Description.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorJob"].ToString();

                hdfCostCenterID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["ParentCostCenterID"].ToString();
                txtCostCenterCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["ParentCostCenterCode"].ToString();
                txtCostCenter.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["ParentCostCenter"].ToString();

                hdfGeneralLedgerAccountID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"].ToString();
                txtGeneralLedgerAccountCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountCode"].ToString();
                txtGeneralLedgerAccount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccount"].ToString();

                hdfReasonForChangeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["ReasonForChangeUserDefineTypeID"].ToString();
                txtReasonForChange.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["ReasonForChangeUserDefineTypeCode"].ToString();
                txtReasonForChangeDesc.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["ReasonForChangeUserDefineType"].ToString();

                //*** Screen wise changes

                rdtabEmployeeAsignment.SelectedIndex = 0;
                rdmulpageEmployeeAsignment.SelectedIndex = 0;
                //Grid New Code

                if (varIsRecordWise_Max_Amendno == true)
                {
                    ViewState["RecordWise_Max_Amendno"] = cmbAssignmentNo.SelectedValue;
                }

                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfEmployeeID.Value), false, false);

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Assignment)] = null;


                if (hdfOUID.Value != "" && (hdfWarehouseID.Value == "" || hdfWarehouseID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    txtWarehouseCode.ReadOnly = true;
                    imgbtnWarehouse.Enabled = false;

                    txtOUCode.ReadOnly = false;
                    imgbtnOU.Enabled = true;
                }
                else if (hdfWarehouseID.Value != "" && (hdfOUID.Value == "" || hdfOUID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    txtWarehouseCode.ReadOnly = false;
                    imgbtnWarehouse.Enabled = true;

                    txtOUCode.ReadOnly = true;
                    imgbtnOU.Enabled = false;
                }

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                Sql_MyDataSet = (Session["HR_memployeeassignment_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["EmployeeID"] = Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["EmployeeCode"] = txtEmployeeCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Employee"] = txtEmployeeDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["AmendmentNo"] = Convert.ToByte(ViewState["RecordWise_Max_Amendno"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["EmployeeTypeID"] = Convert.ToByte(cmbEmployeetype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbEmployeetype.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["DateOfJoining"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDateofJoining.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["EffectiveFrom"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["IsSalesMan"] = chkIsMemberOfSalesTeam.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["PositionID"] = Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["PositionCode"] = txtPositionCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Position"] = txtPositionDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["DepartmentID"] = Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["DepartmentCode"] = txtDepartmentCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Department"] = txtDepartmentDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["JobID"] = Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["JobCode"].ToString();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Job"] = txtJobDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["GradeID"] = Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["GradeCode"] = txtGradeCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Grade"] = txtGradeDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["CountryID"] = Convert.ToByte(cmbRegulatoryRegin.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRegulatoryRegin.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["CompanyID"] = Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["CompanyCode"] = txtCompanyCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Company"] = txtCompanyDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOUCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOUDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["WarehouseID"] = Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["WarehouseCode"] = txtWarehouseCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Warehouse"] = txtWarehouseDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["CostCenterHierarchyChange_NumberingsystemID"] = Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["CostCenterHierarchyChange_Numberingsystem"] = txtNumberingTypeDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["ParentCostCenterID"] = Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["ParentCostCenterCode"] = txtCostCenterCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["ParentCostCenter"] = txtCostCenter.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"] = Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountCode"] = txtGeneralLedgerAccountCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccount"] = txtGeneralLedgerAccount.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorEmployeeID"] = Convert.ToInt32(hdfSupervisorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupervisorID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorEmployeeCode"] = txtSupervisorCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorEmployee"] = txtSupervisorDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorAmendmentNo"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSupervisorAssignmentNo.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorPositionID"] = Convert.ToInt32(hdfPosition1ID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPosition1ID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorPositionCode"] = txtPosition1Code.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorPosition"] = txtPosition1Description.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorDepartmentID"] = Convert.ToInt32(hdfDepartment1ID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartment1ID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorDepartmentCode"] = txtDepartment1Code.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorDepartment"] = txtDepartment1Description.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorJobID"] = Convert.ToInt32(hdfJob1ID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJob1ID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorJobCode"] = txtJob1Code.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorJob"] = txtJob1Description.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["ReasonForChangeUserDefineTypeID"] = Convert.ToInt32(hdfReasonForChangeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonForChangeID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["ReasonForChangeUserDefineTypeCode"] = txtReasonForChange.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["ReasonForChangeUserDefineType"] = txtReasonForChangeDesc.Text;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["HR_memployeeassignment_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString();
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        //private void ActivateDeactivateLinkButton()
        //{
        //    if (chkIsMemberOfSalesTeam.Checked == true)
        //    {
        //        lnkSalesComm_HierarchyConfirgationdetail.Enabled = true;
        //        lnkSalesComm_HierarchyConfirgationdetail.Attributes.Add("OnClick", "Open_Employee_SalesComm_HierarchyConfirgation('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + txtEmployeeDescription.Text + "','" + Convert.ToByte(ViewState["RecordWise_Max_Amendno"]) + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Assignment) + "')");
        //    }
        //    else
        //    {
        //        lnkSalesComm_HierarchyConfirgationdetail.Enabled = false;
        //        lnkSalesComm_HierarchyConfirgationdetail.Attributes.Remove("OnClick");
        //    }
        //}

        #region Set_Grid_Value_From_DataSet //Grid New Code

        private void Set_Grid_Value_From_DataSet(int varEmployeeID, bool varFromPageLoad, bool varFromPosition)
        {
            BL_Common.Grid_Common_Function.Clear_Grid(grdJobResponsibility);

            try
            {
                if (Search_Detail_Information(varEmployeeID, varFromPageLoad, varFromPosition) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdJobResponsibility.DataSource = (DataSet)Session["HR_memployeeassignment_Detail"];
                    grdJobResponsibility.VirtualItemCount = (Session["HR_memployeeassignment_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment_Detail].Rows.Count;
                    grdJobResponsibility.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            if ((cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (cmbNumberingSystem.SelectedValue == ""))
            {
                txtNumberingTypeDescription.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
            }
            else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = false;
            }
            else
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varEmployeeID, bool varFromPageLoad, bool varFromPosition)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true && varEmployeeID == 0 && varFromPosition == false)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobResponsibility);
                    Session["HR_memployeeassignment_Detail"] = SQL_MyDataSet_Detail_Information;
                }                
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();

                    if (varFromPosition == false)
                    {
                        SQL_MyDataSet_Detail_Information = objWS_HR.Search_Detail_Information_JobResponsibility(varEmployeeID, Convert.ToInt16(cmbAssignmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAssignmentNo.SelectedValue), 0, 0);
                    }
                    else
                    {
                        SQL_MyDataSet_Detail_Information = objWS_HR.Search_Detail_Information_JobResponsibility(0, Convert.ToInt16(cmbAssignmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAssignmentNo.SelectedValue), 0, Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value));
                    }
                    Session["HR_memployeeassignment_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["HR_memployeeassignment_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                hdfEmployeeID.Value = "";
                hdfEmployeeCostCenterID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployeeDescription.Text = "";
                cmbAssignmentNo.Items.Clear();
                cmbAssignmentNo.SelectedValue = "";
                dtpNewEffectiveFrom.SelectedDate = null;
                cmbEmployeetype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                chkIsMemberOfSalesTeam.Checked = false;
                txtDateofJoining.Text = "";
                hdfPositionID.Value = "";
                txtPositionCode.Text = "";
                txtPositionDescription.Text = "";
                ViewState["Detail_Info_Changed"] = false;
                hdfDepartmentID.Value = "";
                txtDepartmentCode.Text = "";
                txtDepartmentDescription.Text = "";
                hdfJobID.Value = "";
                txtJobCode.Text = "";
                txtJobDescription.Text = "";
                hdfGradeID.Value = "";
                txtGradeCode.Text = "";
                txtGradeDescription.Text = "";
                cmbRegulatoryRegin.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                cmbNumberingSystem.Items.Clear();
                cmbNumberingSystem.Enabled = false;
                txtNumberingTypeDescription.Text = "";

                hdfOUID.Value = "";
                txtOUCode.Text = "";
                txtOUCode.ReadOnly = false;
                txtOUDescription.Text = "";

                hdfWarehouseID.Value = "";
                txtWarehouseCode.Text = "";
                txtWarehouseCode.ReadOnly = false;
                txtWarehouseDescription.Text = "";

                hdfSupervisorID.Value = "";
                txtSupervisorCode.Text = "";
                txtSupervisorDescription.Text = "";
                txtSupervisorAssignmentNo.Text = "";

                hdfCostCenterID.Value = "";
                txtCostCenterCode.Text = "";
                txtCostCenter.Text = "";

                hdfGeneralLedgerAccountID.Value = "";
                txtGeneralLedgerAccountCode.Text = "";
                txtGeneralLedgerAccount.Text = "";

                hdfPosition1ID.Value = "";
                txtPosition1Code.Text = "";
                txtPosition1Description.Text = "";
                hdfDepartment1ID.Value = "";
                txtDepartment1Code.Text = "";
                txtDepartment1Description.Text = "";
                hdfJob1ID.Value = "";
                txtJob1Code.Text = "";
                txtJob1Description.Text = "";
                hdfReasonForChangeID.Value = "";
                txtReasonForChange.Text = "";
                txtReasonForChangeDesc.Text = "";

                //Set_Calendar_Property(txtEffectiveFrom, objLogin_Information.ServerDate);
                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";

                ViewState["UpdateReferenceData"] = false;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["Detail_Info_Changed"] = false;
                ViewState["RecordWise_Max_Amendno"] = 0;
                ViewState["Search_From_TextChange"] = false;
                ViewState["SearchComponentButtonClicked"] = false;
                ViewState["ImageButtonClicked"] = false;
                ViewState["EmployeeID"] = 0;
                Session["HR_memployeeassignment_DataAdapter"] = null;
                Session["HR_memployeeassignment_DataSet"] = null;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
                    ViewState["StatusID"] = cmbStatus.SelectedValue;

                    //txtEffectiveFrom.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
                    dtpNewEffectiveFrom.SelectedDate = objLogin_Information.NullDate;
                    //Set_Calendar_Property(txtEffectiveFrom, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
                    hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                    txtCompanyCode.Text = objLogin_Information.LoginCompanyCode.ToString();
                    txtCompanyDescription.Text = objLogin_Information.LoginCompany.ToString();
                }
                else
                {
                    cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    ViewState["StatusID"] = 0;
                    //txtEffectiveFrom.Text = "";
                    //Set_Calendar_Property(txtEffectiveFrom, objLogin_Information.ServerDate);
                    hdfCompanyID.Value = "";
                    txtCompanyCode.Text = "";
                    txtCompanyDescription.Text = "";
                }

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), true, false);

                //ActivateDeactivateLinkButton();

                //*** Screen wise changes set focus on first control of page.
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());

                throw ex;
            }
        }

        #endregion

        #region Set_Amend_Combo

        private void Set_Amend_Combo(byte varAmendno)
        {
            cmbAssignmentNo.Items.Clear();
            for (int i = Convert.ToByte(varAmendno); i >= 0; i--)
            {
                if (varAmendno == 0)
                {
                    cmbAssignmentNo.Items.Clear();
                }
                else if (i == 0)
                {
                    cmbAssignmentNo.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Zero_Value_In_String_DataType), BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    cmbAssignmentNo.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, i.ToString()), "" + i));
                }
            }
            cmbAssignmentNo.SelectedValue = varAmendno.ToString();
            ViewState["RecordWise_Max_Amendno"] = cmbAssignmentNo.SelectedValue;
        }

        #endregion

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Assignment), objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRegulatoryRegin, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_country, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbEmployeetype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_EmployeeType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
        }

        #region Set_MultiLanguage_Attribute

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Assignment) + ",'" + ViewState["EmployeeID"].ToString() + "',0,0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Assignment) + ",'" + ViewState["EmployeeID"].ToString() + "',0,0,true,0)", true);
        }

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Component_Search_Attribute()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployeeCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartmentCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, txtGradeCode, txtGradeCode.ID, imgbtnGradeCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob, txtJobCode, txtJobCode.ID, imgbtnJobCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompanyCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit, txtOUCode, txtOUCode.ID, imgbtnOU.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition, txtPositionCode, txtPositionCode.ID, imgbtnPositionCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSupervisorCode, txtSupervisorCode.ID, imgbtnSupervisorCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCode, txtWarehouseCode.ID, imgbtnWarehouse.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonForChange, txtReasonForChange.ID, imgbtnEmployeereason.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeAssignment_ReasonForChange));

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtGeneralLedgerAccountCode, txtGeneralLedgerAccountCode.ID, imgbtnGeneralLedgerAccount.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode, txtCostCenterCode.ID, imgbtnCostCenter.ID, "", 0, "");
        }

        #endregion

        protected void imgbtnEmployeeCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployee_TextChanged(sender, e);
        }

        protected void imgbtnDepartmentCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDepartmentCode_TextChanged(sender, e);
        }

        protected void imgbtnGradeCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGradeCode_OnTextChanged(sender, e);
        }

        protected void imgbtnJobCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobCode_TextChanged(sender, e);
        }

        protected void imgbtnPositionCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPositionCode_OnTextChanged(sender, e);
        }

        protected void imgbtnCompanyCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
           // txtCompanyCode_TextChanged(sender, e);
        }

        protected void imgbtnOU_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
          txtOUCode_TextChanged(sender, e);
        }

        protected void imgbtnWarehouse_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWarehouseCode_TextChanged(sender, e);
        }

        protected void imgbtnSupervisorCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupervisorCode_OnTextChanged(sender, e);
        }

        protected void imgbtnEmployeereason_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReasonForChange_TextChanged(sender, e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Assignment, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    //SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Assignment);
                    Session["HR_memployeeassignment_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;


                   // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTEmployeeAssignment);

                    Fill_Combo();

                    cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);

                    //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    //txtEffectiveFrom.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());

                    //hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                    //txtCompanyCode.Text = objLogin_Information.LoginCompanyCode.ToString();
                    //txtCompanyDescription.Text = objLogin_Information.LoginCompany.ToString();
                   // txtOUCode.Text = objLogin_Information.LoginOrganizationUnitCode.ToString();//MyDataRow["Code"].ToString();
                   // txtOUDescription.Text = objLogin_Information.LoginOrganizationUnit.ToString(); // MyDataRow["Description"].ToString();
                   // hdfOUID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                    SetLoginOrganizationUnitDetail();
                    //cmbRegulatoryRegin.SelectedValue = objLogin_Information.LoginCompanyCountryID.ToString();
                    cmbNumberingSystem.Enabled = false;
                    Set_Validator_Error_Message();

                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Detail_Info_Changed"] = false;
                    ViewState["UpdateReferenceData"] = false;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["Search_From_TextChange"] = false;
                    ViewState["ImageButtonClicked"] = false;

                    ViewState["RecordWise_Max_Amendno"] = 0;
                    ViewState["EmployeeID"] = 0;

                    ViewState["ConfirmationPostBack_Department"] = false;
                    ViewState["ConfirmationPostBack_Grade"] = false;
                    ViewState["ConfirmationPostBack_Job"] = false;
                    ViewState["ConfirmationPostBack_Position"] = false;


                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), true, false);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdJobResponsibility, null);

                    Set_Component_Search_Attribute();

                    Set_Operation_Button();
                    //ActivateDeactivateLinkButton();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);

                    //txtEffectiveFrom.Text = Convert.ToDateTime(txtEffectiveFrom.Text).AddDays(Convert.ToDateTime(txtEffectiveFrom.Text).Day - (Convert.ToDateTime(txtEffectiveFrom.Text).Day - 1));

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }


        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
           // hdfEmployeeID.Value=txtEmployeeCode.Text.ToString();
            try
            {
                varError_Number = objWS_HR.HR_MEmployeeAssignment_Insert(
                    Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                    Convert.ToInt16(cmbAssignmentNo.SelectedValue == "" ? Convert.ToInt16(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToInt16(cmbAssignmentNo.SelectedValue) + 1),
                    Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                    Convert.ToDateTime( dtpNewEffectiveFrom.SelectedDate.ToString()  == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString()  ))),
                    objLogin_Information.NullDate,
                    Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value),
                    Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                    Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                    Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value),
                    Convert.ToByte(cmbRegulatoryRegin.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRegulatoryRegin.SelectedValue),
                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                    Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value),
                    Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                    Convert.ToInt32(hdfSupervisorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupervisorID.Value),
                    Convert.ToInt16(txtSupervisorAssignmentNo.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSupervisorAssignmentNo.Text)),
                    Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                    Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value),
                    Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value),
                    Convert.ToInt32(hdfReasonForChangeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonForChangeID.Value),
                    chkIsMemberOfSalesTeam.Checked,
                    varFromAuthorized, varFromAmendment,
                    (Session["HR_memployeeassignment_Detail"] as DataSet),
                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Assignment)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Assignment)] as DataSet).Copy()));

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }

                    if (varFromAmendment == false)
                    {
                        Clear_Page_Control(true);
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                    }
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    else
                    {
                        if (varFromAmendment == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAmendment == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            finally
            {
                objWS_HR = null;
            }
            return varError_Number;
        }

        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_HR.HR_MEmployeeAssignment_Update(
                        Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                        Convert.ToInt16(cmbAssignmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAssignmentNo.SelectedValue),
                        Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                        Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString()))),
                        Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value),
                        Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                        Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                        Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value),
                        Convert.ToByte(cmbRegulatoryRegin.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRegulatoryRegin.SelectedValue),
                        Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                        Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value),
                        Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                        Convert.ToInt32(hdfSupervisorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupervisorID.Value),
                        Convert.ToInt16(txtSupervisorAssignmentNo.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtSupervisorAssignmentNo.Text)),
                    Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                        Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value),
                        Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value),
                        Convert.ToInt32(hdfReasonForChangeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonForChangeID.Value),
                        chkIsMemberOfSalesTeam.Checked, varFromAuthorized,
                        (bool)ViewState["UpdateReferenceData"],
                        (Session["HR_memployeeassignment_Detail"] as DataSet),
                        ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Assignment)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Assignment)] as DataSet).Copy())
                        );

                //$$$ If update into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet() == true)
                    {
                        Set_Amend_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendno"]));
                        Set_Control_Value_From_DataSet((Session["HR_memployeeassignment_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();

                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                    Set_Operation_Button();
                }
                //$$$ If update into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
            }
            catch
            {
                varError_Number = -1;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            finally
            {
                objWS_HR = null;
            }
            return varError_Number;
        }

        #endregion

        #region Code_For_Amendment

        #region Check_For_Change

        protected bool Check_For_Change()
        {
            try
            {
                if (
                    (hdfEmployeeID.Value != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString()) ||
                    (txtEmployeeCode.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["EmployeeCode"].ToString()) ||
                    (txtEmployeeDescription.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Employee"].ToString()) ||
                    (cmbEmployeetype.SelectedValue != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["EmployeeTypeID"].ToString()) ||
                    (txtDateofJoining.Text != BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["DateOfJoining"]).ToShortDateString())) ||
                    (hdfPositionID.Value != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["PositionID"].ToString()) ||
                    (txtPositionCode.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["PositionCode"].ToString()) ||
                    (txtPositionDescription.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Position"].ToString()) ||
                    (hdfDepartmentID.Value != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["DepartmentID"].ToString()) ||
                    (txtDepartmentCode.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["DepartmentCode"].ToString()) ||
                    (txtDepartmentDescription.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Department"].ToString()) ||
                    (hdfJobID.Value != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["JobID"].ToString()) ||
                    (txtJobCode.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["JobCode"].ToString()) ||
                    (txtJobDescription.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Job"].ToString()) ||
                    (hdfGradeID.Value != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["GradeID"].ToString()) ||
                    (txtGradeCode.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["GradeCode"].ToString()) ||
                    (txtGradeDescription.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Grade"].ToString()) ||
                    (cmbRegulatoryRegin.SelectedValue != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["CountryID"].ToString()) ||
                    (hdfCompanyID.Value != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString()) ||
                    (txtCompanyCode.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString()) ||
                    (txtCompanyDescription.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Company"].ToString()) ||
                    (hdfOUID.Value != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString()) ||
                    (txtOUCode.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString()) ||
                    (txtOUDescription.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString()) ||
                    (hdfWarehouseID.Value != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["WarehouseID"].ToString()) ||
                    (txtWarehouseCode.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["WarehouseCode"].ToString()) ||
                    (txtWarehouseDescription.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Warehouse"].ToString()) ||
                    (hdfSupervisorID.Value != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorEmployeeID"].ToString()) ||
                    (txtSupervisorCode.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorEmployeeCode"].ToString()) ||
                    (txtSupervisorDescription.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorEmployee"].ToString()) ||
                    (txtSupervisorAssignmentNo.Text != BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorAmendmentNo"].ToString())) ||
                    (hdfPosition1ID.Value != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorPositionID"].ToString()) ||
                    (txtPosition1Code.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorPositionCode"].ToString()) ||
                    (txtPosition1Description.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorPosition"].ToString()) ||
                    (hdfDepartment1ID.Value != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorDepartmentID"].ToString()) ||
                    (txtDepartment1Code.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorDepartmentCode"].ToString()) ||
                    (txtDepartment1Description.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorDepartment"].ToString()) ||
                    (hdfJob1ID.Value != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorJobID"].ToString()) ||
                    (txtJob1Code.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorJobCode"].ToString()) ||
                    (txtJob1Description.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["SupervisorJob"].ToString()) ||
                    //(hdfReasonForChangeID.Value != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["ReasonForChangeUserDefineTypeID"].ToString()) ||
                    //(txtReasonForChange.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["ReasonForChangeUserDefineTypeCode"].ToString()) ||
                    //(txtReasonForChangeDesc.Text != (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["ReasonForChangeUserDefineType"].ToString()) ||
                    (chkIsMemberOfSalesTeam.Checked != Convert.ToBoolean((Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["IsSalesMan"].ToString()))

                   )
                {
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (Session["HR_memployeeassignment_Detail"] as DataSet);

            try
            {
                if (txtEmployeeCode.Text == "")
                {
                    ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ( dtpNewEffectiveFrom.SelectedDate.ToString() == "")
                {
                    ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtCompanyCode.Text == "")
                {
                    ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    rdtabEmployeeAsignment.SelectedIndex = 0;
                    rdmulpageEmployeeAsignment.SelectedIndex = 0;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtDepartmentCode.Text == "")
                {
                    ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    rdtabEmployeeAsignment.SelectedIndex = 1;
                    rdmulpageEmployeeAsignment.SelectedIndex = 1;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                }
                if (txtGradeCode.Text == "")
                {
                    ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    rdtabEmployeeAsignment.SelectedIndex = 1;
                    rdmulpageEmployeeAsignment.SelectedIndex = 1;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (txtJobCode.Text == "")
                {
                    ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    rdtabEmployeeAsignment.SelectedIndex = 1;
                    rdmulpageEmployeeAsignment.SelectedIndex = 1;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (txtPositionCode.Text == "")
                {
                    ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    rdtabEmployeeAsignment.SelectedIndex = 1;
                    rdmulpageEmployeeAsignment.SelectedIndex = 1;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                //if (cmbRegulatoryRegin.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                //    rdtabEmployeeAsignment.SelectedIndex = 0;
                //    rdmulpageEmployeeAsignment.SelectedIndex = 0;
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRegulatoryRegin);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if ((txtCompanyCode.Text == "") && (txtOUCode.Text == "") && (txtWarehouseCode.Text == ""))
                //{
                //    ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                //    rdtabEmployeeAsignment.SelectedIndex = 0;
                //    rdmulpageEmployeeAsignment.SelectedIndex = 0;
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}




                //if (txtGeneralLedgerAccountCode.Text == "")
                //{
                //    ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                //    rdtabEmployeeAsignment.SelectedIndex = 0;
                //    rdmulpageEmployeeAsignment.SelectedIndex = 0;
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (Convert.ToByte(cmbEmployeetype.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_HR_employeeType.President))
                {
                    if (txtSupervisorCode.Text == "")
                    {
                        ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        rdtabEmployeeAsignment.SelectedIndex = 2;
                        rdmulpageEmployeeAsignment.SelectedIndex = 2;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupervisorCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }


                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Assignment)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Assignment)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.HR), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Assignment), Convert.ToInt32(ViewState["EmployeeID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Assignment)] = SQL_MyDataSet_MultiLanguage_Information;

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdJobResponsibility, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["HR_memployeeassignment_Detail"] as DataSet).Tables[0], pconst_grdJobResponsibility_JobResponsibilityCode, pconst_grdJobResponsibility_Delete, false) == false)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobResponsibility);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if (bl_common.grid_common_function.check_for_grid_repeated_row_information(grdjobresponsibility, (session["hr_memployeeassignment_detail"] as dataset).tables[0], bl_common.common.enum_column_datatype.string, pconst_grdjobresponsibility_colindex_delete, false, false, ajxmngr, (session[bl_common.common.const_application_initial_information] as dataset).tables[bl_common.common.const_dataset_table_commonerrormessages], pconst_grdjobresponsibility_colindex_jobresponsibilityid) == false)
                //{
                //    //ajxmngr.alert((session[bl_common.common.const_application_initial_information] as dataset).tables[bl_common.common.const_dataset_table_commonerrormessages].rows[(byte)bl_common.error_message.enum_common_errormessage.common_err_msg_repeatedrowexists]["description"].tostring());
                //    bl_common.form_common_method.set_focus_control(ajxmngr, grdjobresponsibility);
                //    return bl_common.common.enum_proceduresuccessfulunsuccessful.procedure_unsuccessful;
                //}

                if (SQL_MyDataSet_Detail_Information != null)
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJobResponsibility_Delete]) == true &&
                            Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJobResponsibility_IsMandatory]) == true)
                        {
                            ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobResponsibility, i, pconst_grdJobResponsibility_Delete);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                {
                    int varReturnValue = 0;


                    //if (Convert.ToDateTime(txtEffectiveFrom.Text).Day != 1)
                    //{
                    //    ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEffectiveFrom);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    if (txtSupervisorCode.Text == txtEmployeeCode.Text)
                    {
                        ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobResponsibility);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value) != 0)
                    {

                        objWS_Common = new WS_DentaSoft.WS_Common();

                        varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value), 0, 0, 0, 0, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,dtpNewEffectiveFrom.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                        }
                    }
                    
                    if (cmbAssignmentNo.Items.Count == 0)
                    {
                        if (Convert.ToInt32(hdfSupervisorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupervisorID.Value) != 0)
                        {

                            objWS_Common = new WS_DentaSoft.WS_Common();

                            varReturnValue = objWS_Common.Saving_Validation_For_Employee(Convert.ToInt32(hdfSupervisorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupervisorID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID), Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value), 0, 0, 0, 0, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString())), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated:
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_Seperated]["Description"].ToString());
                                        rdtabEmployeeAsignment.SelectedIndex = 2;
                                        rdmulpageEmployeeAsignment.SelectedIndex = 2;
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupervisorCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Employee_NotAssigned:
                                    {
                                        ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                                        rdtabEmployeeAsignment.SelectedIndex = 2;
                                        rdmulpageEmployeeAsignment.SelectedIndex = 2;
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupervisorCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }
                        }



                    }

                    objWS_HR = new WS_MetaCube.WS_HR();
                    varReturnValue = 0;
                    varReturnValue = objWS_HR.HR_MEmployee_Assignment_SavingValidations(
                            Convert.ToInt32(hdfCompanyID.Value),
                            Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value),
                            Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                            Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                            Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value),
                            Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value),
                            Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value),
                            Convert.ToByte(objLogin_Information.LocalCurrencyID),
                            Convert.ToInt32(objLogin_Information.LoginReferenceID),
                            Convert.ToInt32(objLogin_Information.LoginFinancialYearID),
                            Convert.ToInt32(hdfEmployeeID.Value),
                            Convert.ToInt32(hdfSupervisorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupervisorID.Value),
                            Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                            Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value),
                            Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString())),
                            Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString()))
                            );

                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOUCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Job:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Job]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Grade:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Grade]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Position:
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Job]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne:
                            {
                                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                                rdtabEmployeeAsignment.SelectedIndex = 2;
                                rdmulpageEmployeeAsignment.SelectedIndex = 2;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupervisorCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo:
                            {
                                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree:
                            {
                                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpNewEffectiveFrom);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine:
                            {
                                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty:
                            {
                                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne:
                            {
                                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo:
                            {
                                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree:
                            {
                                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour:
                            {
                                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive:
                            {
                                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix:
                            {
                                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven:
                            {
                                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight:
                            {
                                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine:
                            {
                                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty:
                            {
                                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forty]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne:
                            {
                                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyOne]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo:
                            {
                                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_FortyTwo]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }



                    }
                    // when cost center information exist on master.. then we are giving alert so that if user wants he can make 
                    // necesary chnages in cost center hierarchy....
                    //Comment By Gokul Cost Center Option Current System 
                    //objWS_HR = new WS_MetaCube.WS_HR();
                    //if (objWS_HR.Check_MEmployee_CostCenter_Exists(Convert.ToInt32(hdfEmployeeID.Value)) == true)
                    //{
                    //    ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                    //}
                }


            }
            catch  
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected int Amend_Record(bool varFromAuthorized)
        {
            int varEmployeeID = 0;
            int varError_Number = 0;

            try
            {
                if (Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true)
                {


                    varError_Number = Insert_Record(true, varFromAuthorized);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["EmployeeID"] = varEmployeeID;
                        ViewState["RecordWise_Max_Amendno"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Amendno"]) + 1);
                        ViewState["StatusID"] = varFromAuthorized ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                        if (Update_Into_DataSet() == true)
                        {
                            //Grid New Code

                            Set_Amend_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendno"]));
                            Set_Control_Value_From_DataSet((Session["HR_memployeeassignment_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                            if (varFromAuthorized)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Sucessful]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();
                            }
                        }
                        //$$$ If update into dataset is not sucessful
                        else
                        {
                            Clear_Page_Control();
                            if (varFromAuthorized)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                        }
                        Set_Operation_Button();
                    }
                    //$$$ If amend is not sucessful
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
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAuthorized == true)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                }
            }
            finally
            {
                objWS_HR = null;
            }
            return varError_Number;
        }

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
        }

        protected void cmbAssignmentNo_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbAssignmentNo.SelectedValue == ViewState["RecordWise_Max_Amendno"].ToString())
            {
                Set_Amend_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendno"]));
                Set_Control_Value_From_DataSet((Session["HR_memployeeassignment_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
            }
            else
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_HR.HR_MEmployee_Assignment_Search(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), Convert.ToByte(cmbAssignmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAssignmentNo.SelectedValue), true, out SQL_MyDataAdapter, out Sql_MyDataSet);

                    //$$$ If in search system found records
                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        Set_Operation_Button();

                        btnSave.Enabled = false;
                        btnSaveAndAuthorize.Enabled = false;

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    }
                    //$$$ If in search system not found record
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAssignmentNo);
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAssignmentNo);
                }
                finally
                {
                    objWS_HR = null;
                    Sql_MyDataSet = null;
                    SQL_MyDataAdapter = null;
                }
            }
        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    //int varEmployeeID = 0;
                    int varError_Number = 0;
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, false);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                            {
                                varError_Number = Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                                    Set_Operation_Button();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                            {
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                                {
                                    Amend_Record(false);
                                }
                            }
                            break;
                    }
                }
            }
        }


        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(false, true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                            if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                            {
                                Amend_Record(true);
                            }
                            else
                            {
                                varError_Number = Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                }
                            }
                            break;
                    }
                }
            }
        }
        //#region Authorize_Record

        //protected void Authorize_Record()
        //{
        //    if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Assignment, Convert.ToInt32(ViewState["EmployeeID"]), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), (short)objLogin_Information.LoginUserID, 0, false, 0, null) == 0)
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
        //        ViewState["StatusID"] = cmbStatus.SelectedValue;
        //        Set_Operation_Button();
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
        //    }
        //}

        //#endregion

        private void SearchEmployeeAssignment()
        {
            objWS_HR = new WS_MetaCube.WS_HR();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            //*** Screen wise changes for parameter
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                if ((bool)ViewState["Search_From_TextChange"] == true)
                {
                    SearchResult = objWS_HR.HR_MEmployee_Assignment_Search(
                       Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                       Convert.ToByte(cmbAssignmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAssignmentNo.SelectedValue), false,
                       out SQL_MyDataAdapter, out Sql_MyDataSet);
                    ViewState["Search_From_TextChange"] = false;
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["HR_memployeeassignment_DataSet"] = Sql_MyDataSet;
                    Session["HR_memployeeassignment_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Amend_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["AmendmentNo"]));
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();
                    //ActivateDeactivateLinkButton();
                    //cmbReceiptFrom.Enabled = true;
                }
                //$$$ If in search system not found record
                else
                {
                    cmbAssignmentNo.Items.Clear();
                    chkIsMemberOfSalesTeam.Checked = false;
                    ViewState["StatusID"] = 0;
                    hdfPositionID.Value = "";
                    txtPositionCode.Text = "";
                    txtPositionDescription.Text = "";
                    ViewState["Detail_Info_Changed"] = false;
                    hdfDepartmentID.Value = "";
                    txtDepartmentCode.Text = "";
                    txtDepartmentDescription.Text = "";
                    hdfJobID.Value = "";
                    txtJobCode.Text = "";
                    txtJobDescription.Text = "";
                    hdfGradeID.Value = "";
                    txtGradeCode.Text = "";
                    txtGradeDescription.Text = "";
                    cmbRegulatoryRegin.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                    hdfOUID.Value = "";
                    txtOUCode.Text = "";
                    txtOUDescription.Text = "";
                    hdfWarehouseID.Value = "";
                    txtWarehouseCode.Text = "";
                    txtWarehouseDescription.Text = "";
                    hdfSupervisorID.Value = "";
                    txtSupervisorCode.Text = "";
                    txtSupervisorDescription.Text = "";
                    txtSupervisorAssignmentNo.Text = "";
                    hdfPosition1ID.Value = "";
                    txtPosition1Code.Text = "";
                    txtPosition1Description.Text = "";
                    hdfDepartment1ID.Value = "";
                    txtDepartment1Code.Text = "";
                    txtDepartment1Description.Text = "";
                    hdfJob1ID.Value = "";
                    txtJob1Code.Text = "";
                    txtJob1Description.Text = "";
                    hdfReasonForChangeID.Value = "";
                    txtReasonForChange.Text = "";
                    txtReasonForChangeDesc.Text = "";


                    lblCreatedBy.Text = "";
                    lblCreationDate.Text = "";
                    lblModifyBy.Text = "";
                    lblModificationDate.Text = "";

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Detail_Info_Changed"] = false;
                    ViewState["RecordWise_Max_Amendno"] = 0;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["SearchComponentButtonClicked"] = false;
                    ViewState["ImageButtonClicked"] = false;
                    ViewState["EmployeeID"] = 0;
                    Session["HR_memployeeassignment_DataAdapter"] = null;
                    Session["HR_memployeeassignment_DataSet"] = null;

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), true, false);


                    //*** Screen wise changes set focus on first control of page.
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);

                    Set_Operation_Button();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            finally
            {
                objWS_HR = null;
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
                objWS_HR = new WS_MetaCube.WS_HR();

                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    try
                    {
                        Sql_MyDataSet = (DataSet)Session["HR_memployeeassignment_DataSet"];
                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                        int varTotalCount = (Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows.Count;
                        int varDeletedEmployeeAssignmentID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[(int)ViewState["DataSet_RowCounter"]]["EmployeeID"]);

                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_HR.HR_MEmployeeAssignment_Delete(varDeletedEmployeeAssignmentID, Convert.ToInt16(cmbAssignmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAssignmentNo.SelectedValue));

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["HR_memployeeassignment_DataSet"] = Sql_MyDataSet;

                                //$$$ If only one record was present and that was deleted suceessfully.

                                if (cmbAssignmentNo.Items.Count == 0)
                                {
                                    if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                                    {
                                        Clear_Page_Control();
                                        Set_Operation_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        //$$$ If last record was deleted and that was deleted suceessfully.
                                        if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                        {
                                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                        }
                                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                    }
                                }
                                else
                                {
                                    ViewState["RecordWise_Max_Amendno"] = (Convert.ToByte(ViewState["RecordWise_Max_Amendno"]) - 1).ToString();
                                    if (ViewState["RecordWise_Max_Amendno"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                    {
                                        cmbAssignmentNo.Items.Clear();
                                        cmbAssignmentNo.SelectedValue = "";
                                    }
                                    else
                                    {
                                        Set_Amend_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendno"]));
                                    }
                                    DataSet Sql_MyDataSet_Temp = new DataSet();
                                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                                    SearchResult = objWS_HR.HR_MEmployee_Assignment_Search(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), Convert.ToByte(cmbAssignmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAssignmentNo.SelectedValue), true, out SQL_MyDataAdapter, out Sql_MyDataSet_Temp);//$$$ If in search system found records
                                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                    {
                                        Set_Control_Value_From_DataSet(Sql_MyDataSet_Temp, BL_Common.Common.Const_On_First_Record, false);
                                        Set_Operation_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                    //$$$ If in search system not found record
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                    }
                                }
                            }
                            //$$$ If delete from database is not successful
                            else
                            {
                                if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                                {
                                    Sql_MyDataSet.RejectChanges();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                                }
                                else
                                {
                                    Sql_MyDataSet.RejectChanges();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                                }
                            }
                        }
                        //$$$ If delete from dataset is not successful
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                        }

                    }
                    catch
                    {
                        Sql_MyDataSet.RejectChanges();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    }
                    finally
                    {
                        objWS_HR = null;
                        Sql_MyDataSet = null;
                    }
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_memployeeassignment_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["HR_memployeeassignment_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Amend_Combo(Convert.ToByte((Session["HR_memployeeassignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString();
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void chkIsMemberOfSalesTeam_CheckedChanged(object sender, EventArgs e)
        {
            //ActivateDeactivateLinkButton();

            rdtabEmployeeAsignment.SelectedIndex = 0;
            rdmulpageEmployeeAsignment.SelectedIndex = 0;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
        }

        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            DataRow SQL_MyDataRow = null;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

          Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seven, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out SQL_MyDataRow, objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, 0, txtEmployeeCode.Text.Trim(), 0, 0, objLogin_Information.NullDate, BL_Common.Common.Enum_SituationID.Seven);
          //  Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out SQL_MyDataRow);
            hdfEmployeeID.Value = SQL_MyDataRow["ID"].ToString();
            txtEmployeeCode.Text = SQL_MyDataRow["Code"].ToString();
            txtEmployeeDescription.Text = SQL_MyDataRow["Description"].ToString();
           // cmbEmployeetype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            txtDateofJoining.Text = "";

            ViewState["ImageButtonClicked"] = false;
            if (SQL_MyDataRow["ID"].ToString() != "")
            {
                hdfEmployeeCostCenterID.Value = SQL_MyDataRow["CostCenterID"].ToString();

                if (hdfEmployeeCostCenterID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType || hdfEmployeeCostCenterID.Value == "")
                {
                    hdfCostCenterID.Value = "";
                    txtCostCenterCode.Text = "";
                    txtCostCenter.Text = "";

                    cmbNumberingSystem.Items.Clear();
                    txtNumberingTypeDescription.Text = "";
                    cmbNumberingSystem.Enabled = false;
                    
                    imgbtnCostCenter.Enabled = false;
                    txtCostCenterCode.ReadOnly = true;
                }
                else
                {
                    cmbNumberingSystem.Enabled = true;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, 0, true, true);

                    Set_Numbering_System_ViewState();

                    imgbtnCostCenter.Enabled = true;
                    txtCostCenterCode.ReadOnly = false;
                }
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, "", false, true, txtEmployeeCode.ID, out SQL_MyDataRow, objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, SQL_MyDataRow["ID"].ToString(), "", 0, 0, objLogin_Information.NullDate, BL_Common.Common.Enum_SituationID.Two);

                cmbEmployeetype.SelectedValue = SQL_MyDataRow["EmployeeTypeID"].ToString();
                if (SQL_MyDataRow["JoiningDate"].ToString() != "")
                {
                    txtDateofJoining.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(SQL_MyDataRow["JoiningDate"].ToString()).ToShortDateString());
                }
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                cmbNumberingSystem.Enabled = false;
                Set_Numbering_System_ViewState();

                imgbtnCostCenter.Enabled = true;
                txtCostCenterCode.ReadOnly = false;
            }

            if (hdfEmployeeID.Value != "")
            {
                ViewState["Search_From_TextChange"] = true;
                SearchEmployeeAssignment();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            }
            else
            {
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Assignment)] = null;

                Clear_Page_Control();

            }
            ////ActivateDeactivateLinkButton();
            ViewState["ImageButtonClicked"] = false;
        }


        protected void txtSupervisorCode_OnTextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbEmployeetype.SelectedValue != Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_HR_employeeType.President)))
            {
                DataRow SQL_MyDataRow = null;
                DataSet My_DataSet = new DataSet();
                 Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Nine, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtSupervisorCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupervisorCode.ID, out SQL_MyDataRow, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfCompanyID.Value == "" ? Convert.ToString(objLogin_Information.LoginCompanyID) : hdfCompanyID.Value), Convert.ToInt32(hdfOUID.Value == "" ? Convert.ToString(objLogin_Information.LoginOrganizationUnitID) : hdfOUID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? Convert.ToString(objLogin_Information.LoginWarehouseID) : hdfWarehouseID.Value), 0, txtSupervisorCode.Text.Trim(), 0, Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), objLogin_Information.NullDate, BL_Common.Common.Enum_SituationID.Nine);

                hdfSupervisorID.Value = SQL_MyDataRow["ID"].ToString();
                txtSupervisorCode.Text = SQL_MyDataRow["Code"].ToString();
                txtSupervisorDescription.Text = SQL_MyDataRow["Description"].ToString();

                if (hdfSupervisorID.Value != "")
                {
                    objWS_HR = new WS_MetaCube.WS_HR();

                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                    DataSet Sql_MyDataSet = new DataSet();
                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                    SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

                    SearchResult = objWS_HR.HR_MEmployee_Assignment_Search(
                       Convert.ToInt32(hdfSupervisorID.Value),
                       0, true,
                       out SQL_MyDataAdapter, out Sql_MyDataSet);

                    //$$$ If in search system found records
                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        pvarDataSet_RowCounter = 0;

                        //*** Screen wise changes
                        hdfSupervisorID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();
                        txtSupervisorCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["EmployeeCode"].ToString();
                        txtSupervisorDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Employee"].ToString();
                        txtSupervisorAssignmentNo.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["AmendmentNo"].ToString());
                        hdfPosition1ID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["PositionID"].ToString();
                        txtPosition1Code.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["PositionCode"].ToString();
                        txtPosition1Description.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Position"].ToString();
                        hdfDepartment1ID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["DepartmentID"].ToString();
                        txtDepartment1Code.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["DepartmentCode"].ToString();
                        txtDepartment1Description.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Department"].ToString();
                        hdfJob1ID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["JobID"].ToString();
                        txtJob1Code.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["JobCode"].ToString();
                        txtJob1Description.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Job"].ToString();

                        rdtabEmployeeAsignment.SelectedIndex = 3;
                        //rdmulpageEmployeeAsignment.SelectedIndex = 3;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonForChange);
                    }
                }
                else
                {
                    hdfSupervisorID.Value = "";
                    txtSupervisorCode.Text = "";
                    txtSupervisorDescription.Text = "";
                    txtSupervisorAssignmentNo.Text = "";
                    hdfPosition1ID.Value = "";
                    txtPosition1Code.Text = "";
                    txtPosition1Description.Text = "";
                    hdfDepartment1ID.Value = "";
                    txtDepartment1Code.Text = "";
                    txtDepartment1Description.Text = "";
                    hdfJob1ID.Value = "";
                    txtJob1Code.Text = "";
                    txtJob1Description.Text = "";

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupervisorCode);
                }

            }
            else
            {
                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupervisorCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtDepartmentCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((grdJobResponsibility.Items.Count != 0) || (hdfPositionID.Value != ""))
            {
                BL_Common.Error_Message.ShowConfirm((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Department"] = true;
                return;
            }

            DataRow MyDataRow;
            DataSet My_DataSet = new DataSet();

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment, txtDepartmentCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepartmentCode.ID, out MyDataRow, 0, txtDepartmentCode.Text, 0, BL_Common.Common.Enum_SituationID.None);

            hdfDepartmentID.Value = MyDataRow["ID"].ToString();
            txtDepartmentCode.Text = MyDataRow["Code"].ToString();
            txtDepartmentDescription.Text = MyDataRow["Description"].ToString();

            ViewState["DepartmentID"] = hdfDepartmentID.Value;
            ViewState["DepartmentCode"] = txtDepartmentCode.Text;
            ViewState["DepartmentDescription"] = txtDepartmentDescription.Text;


            if (txtDepartmentCode.Text != "")
            {
                Set_Focus_To_Contol_After_Department(txtDepartmentCode);
            }
            else
            {
                hdfDepartmentID.Value = "";
                txtDepartmentCode.Text = "";
                txtDepartmentDescription.Text = "";

                hdfPositionID.Value = "";
                txtPositionCode.Text = "";
                txtPositionDescription.Text = "";
                Set_Grid_Value_From_DataSet(0, true, false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtGradeCode_OnTextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if ((grdJobResponsibility.Items.Count != 0) || (hdfJobID.Value != "") || (hdfPositionID.Value != ""))
            //{
            //    BL_Common.Error_Message.ShowConfirm((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_Grade"] = true;
            //    return;
            //}

            if (txtJobCode.Text != "")
            {
                DataRow MyDataRow;
                DataSet My_DataSet = new DataSet();

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, txtGradeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGradeCode.ID, out MyDataRow, 0,
                    0, txtGradeCode.Text.Trim(), Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString()))), Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value), false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                hdfGradeID.Value = MyDataRow["ID"].ToString();
                txtGradeCode.Text = MyDataRow["Code"].ToString();
                txtGradeDescription.Text = MyDataRow["Description"].ToString();

                ViewState["GradeID"] = hdfGradeID.Value;
                ViewState["GradeCode"] = txtGradeCode.Text;
                ViewState["GradeDescription"] = txtGradeDescription.Text;

                if (hdfGradeID.Value != "")
                {
                    Set_Focus_To_Contol_After_Department(txtGradeCode);
                }
                else
                {
                    hdfGradeID.Value = "";
                    txtGradeCode.Text = "";
                    txtGradeDescription.Text = "";

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
                }
            }
            else
            {
                hdfGradeID.Value = "";
                txtGradeCode.Text = "";
                txtGradeDescription.Text = "";

                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtJobCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((grdJobResponsibility.Items.Count != 0) || (hdfPositionID.Value != ""))
            {
                BL_Common.Error_Message.ShowConfirm((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Job"] = true;
                return;
            }

            DataRow MyDataRow;
            DataSet My_DataSet = new DataSet();

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob, txtJobCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobCode.ID, out MyDataRow,
                0, 0, txtJobCode.Text.Trim(), 0, 0, 0, false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

            hdfJobID.Value = MyDataRow["ID"].ToString();
            txtJobCode.Text = MyDataRow["Code"].ToString();
            txtJobDescription.Text = MyDataRow["Description"].ToString();

            ViewState["JobID"] = hdfJobID.Value;
            ViewState["JobCode"] = txtJobCode.Text;
            ViewState["JobDescription"] = txtJobDescription.Text;

            if (hdfJobID.Value != "")
            {
                Set_Focus_To_Contol_After_Department(txtJobCode);
            
            }
            else
            {
                hdfJobID.Value = "";
                txtJobCode.Text = "";
                txtJobDescription.Text = "";

                hdfGradeID.Value = "";
                txtGradeCode.Text = "";
                txtGradeDescription.Text = "";

                hdfPositionID.Value = "";
                txtPositionCode.Text = "";
                txtPositionDescription.Text = "";

                Set_Grid_Value_From_DataSet(0, true, false);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
            }

            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtPositionCode_OnTextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((grdJobResponsibility.Items.Count != 0))
            {
                BL_Common.Error_Message.ShowConfirm((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Position"] = true;
                return;
            }

            if (txtDepartmentCode.Text != "")
            {
                if (txtJobCode.Text != "")
                {
                    DataRow MyDataRow;
                    DataSet My_DataSet = new DataSet();

                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR,
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition, txtPositionCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPositionCode.ID, out MyDataRow, 0, 0, txtPositionCode.Text.Trim(), Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate.ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpNewEffectiveFrom.SelectedDate.ToString()))),
                        Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), 0, Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                        0, false, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                    hdfPositionID.Value = MyDataRow["ID"].ToString();
                    txtPositionCode.Text = MyDataRow["Code"].ToString();
                    txtPositionDescription.Text = MyDataRow["Description"].ToString();

                    ViewState["PositionID"] = hdfPositionID.Value;
                    ViewState["PositionCode"] = txtPositionCode.Text;
                    ViewState["PositionDescription"] = txtPositionDescription.Text;

                    if (hdfPositionID.Value != "")
                    {
                        Set_Grid_Value_From_DataSet(0, false, true);

                        rdtabEmployeeAsignment.SelectedIndex = 2;
                        rdmulpageEmployeeAsignment.SelectedIndex = 2;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupervisorCode);
                    }
                    else
                    {
                        hdfPositionID.Value = "";
                        txtPositionCode.Text = "";
                        txtPositionDescription.Text = "";
                        Set_Grid_Value_From_DataSet(0, true, false);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
                    }
                }
                else
                {
                    hdfPositionID.Value = "";
                    txtPositionCode.Text = "";
                    txtPositionDescription.Text = "";
                    Set_Grid_Value_From_DataSet(0, true, false);

                    ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                }
            }
            else
            {
                hdfPositionID.Value = "";
                txtPositionCode.Text = "";
                txtPositionDescription.Text = "";
                Set_Grid_Value_From_DataSet(0, true, false);

                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            hdfOUID.Value = "";
            txtOUCode.Text = "";
            txtOUDescription.Text = "";

            hdfWarehouseID.Value = "";
            txtWarehouseCode.Text = "";
            txtWarehouseDescription.Text = "";

            DataRow MyDataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out MyDataRow,
                0, 0, txtCompanyCode.Text.Trim(), true, true, 0, 0, BL_Common.Common.Enum_SituationID.None);

            hdfCompanyID.Value = MyDataRow["ID"].ToString();
            txtCompanyCode.Text = MyDataRow["Code"].ToString();
            txtCompanyDescription.Text = MyDataRow["Description"].ToString();
            cmbRegulatoryRegin.SelectedValue = MyDataRow["CountryID"].ToString();

            if (hdfCompanyID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRegulatoryRegin);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
            ViewState["ImageButtonClicked"] = false;

        }

        protected void imgbtnCostCenter_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCostCenterCode_TextChanged(sender, e);
        }

        protected void txtCostCenterCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfEmployeeID.Value != "" && hdfEmployeeID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCostCenterCode.ID, out My_DataRow,
                    txtCostCenterCode.Text.Trim(), Convert.ToInt32(hdfEmployeeCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeCostCenterID.Value), 0, objLogin_Information.LoginCompanyID, 0, BL_Common.Common.Enum_SituationID.None);

                hdfCostCenterID.Value = My_DataRow["ID"].ToString();
                txtCostCenterCode.Text = My_DataRow["Code"].ToString();
                txtCostCenter.Text = My_DataRow["Description"].ToString();
            }
            else
            {
                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                txtCostCenterCode.Text = "";
            }

            ViewState["ImageButtonClicked"] = false;

            if (hdfCostCenterID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
            }
            else
            {
                rdtabEmployeeAsignment.SelectedIndex = 1;
                rdmulpageEmployeeAsignment.SelectedIndex = 1;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
        }

        protected void txtOUCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOUCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOUCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOUCode.Text.Trim());
             hdfOUID.Value = My_DataRow["ID"].ToString();
             txtOUCode.Text = My_DataRow["Code"].ToString();
            txtOUDescription.Text = My_DataRow["Description"].ToString();
            //.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value), true);
                //if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //{
                //    Set_Numbering_System_ViewState();
                //}
                //else
                //{
                //    cmbNumberingSystem.Items.Clear();
                //    txtNumberingTypeDescription.Text = "";
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                //}
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOUCode);
            }  
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if (hdfCompanyID.Value != "" && hdfCompanyID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{

            //    DataRow MyDataRow;
            //    DataSet My_DataSet = new DataSet();

            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Logistic, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit, txtOUCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOUCode.ID, out MyDataRow, Convert.ToInt32(hdfCompanyID.Value), 0, txtOUCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            //    hdfOUID.Value = MyDataRow["ID"].ToString();
            //    txtOUCode.Text = MyDataRow["Code"].ToString();
            //    txtOUDescription.Text = MyDataRow["Description"].ToString();

            //    if (hdfOUID.Value != "")
            //    {
            //        rdtabEmployeeAsignment.SelectedIndex = 1;
            //        rdmulpageEmployeeAsignment.SelectedIndex = 1;
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);

            //        txtWarehouseCode.ReadOnly = true;
            //        imgbtnWarehouse.Enabled = false;
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOUCode);

            //        txtWarehouseCode.ReadOnly = false;
            //        imgbtnWarehouse.Enabled = true;
            //    }
            //}
            //else
            //{
            //    ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            //}
            //ViewState["ImageButtonClicked"] = false;

        }

        protected void txtWarehouseCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfCompanyID.Value != "" && hdfCompanyID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                DataRow MyDataRow;
                DataSet My_DataSet = new DataSet();

                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtWarehouseCode.ID, out MyDataRow,
                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, txtWarehouseCode.Text, 0, false, true, false, true, BL_Common.Common.Enum_SituationID.None);

                hdfWarehouseID.Value = MyDataRow["ID"].ToString();
                txtWarehouseCode.Text = MyDataRow["Code"].ToString();
                txtWarehouseDescription.Text = MyDataRow["Description"].ToString();

                if (hdfWarehouseID.Value != "")
                {
                    txtOUCode.ReadOnly = true;
                    imgbtnOU.Enabled = false;
                    rdtabEmployeeAsignment.SelectedIndex = 1;
                    rdmulpageEmployeeAsignment.SelectedIndex = 1;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);

                    txtOUCode.ReadOnly = false;
                    imgbtnOU.Enabled = true;
                }
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
        }

        protected void imgbtnGeneralLedgerAccount_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGeneralLedgerAccountCode_TextChanged(sender, e);
        }

        protected void txtGeneralLedgerAccountCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            if (hdfCompanyID.Value != "")
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Six, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, txtGeneralLedgerAccountCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGeneralLedgerAccountCode.ID, out My_DataRow,
                    hdfCompanyID.Value, txtGeneralLedgerAccountCode.Text.ToString(), Convert.ToDateTime(objLogin_Information.NullDate), objLogin_Information.LoginCompanyChartOfAccountID, 0, 0, 0, BL_Common.Common.Enum_Acc_MAccountGroup.Expense, 0, 0, 0, BL_Common.Common.Enum_SituationID.Six);

                hdfGeneralLedgerAccountID.Value = My_DataRow["ID"].ToString();
                txtGeneralLedgerAccountCode.Text = My_DataRow["Code"].ToString();
                txtGeneralLedgerAccount.Text = My_DataRow["Description"].ToString();

                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
            if (hdfGeneralLedgerAccountID.Value != "")
            {
                rdtabEmployeeAsignment.SelectedIndex = 0;
                rdmulpageEmployeeAsignment.SelectedIndex = 1;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
            }
        }

        protected void txtReasonForChange_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonForChange.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReasonForChange.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeAssignment_ReasonForChange, txtReasonForChange.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;
            hdfReasonForChangeID.Value = My_DataRow["ID"].ToString();
            txtReasonForChange.Text = My_DataRow["Code"].ToString();
            txtReasonForChangeDesc.Text = My_DataRow["Description"].ToString();

            if (hdfReasonForChangeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonForChange);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtJobResponsibilityCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJobResponsibility, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobResponsibility_JobResponsibilityCode.ToString()), out My_DataRow);

            if (My_DataRow["Code"].ToString() != "")
            {
                (varGridEditableItem[pconst_grdJobResponsibility_JobResponsibilityID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdJobResponsibility_JobResponsibilityCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdJobResponsibility_JobResponsibility].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                ViewState["SearchComponentButtonClicked"] = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobResponsibility_JobResponsibilityCode].Controls[0] as TextBox));
            }
        }

        #region grdJobResponsibility

        protected void grdJobResponsibility_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdJobResponsibility.DataSource = (DataSet)Session["HR_memployeeassignment_Detail"];
            }
        }


        protected void grdJobResponsibility_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdJobResponsibility.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column( grdJobResponsibility, (Session["HR_memployeeassignment_Detail"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment_Detail], pconst_grdJobResponsibility_Edit, pconst_grdJobResponsibility_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            
            }

            //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdJobResponsibility,
            //       pconst_grdJobResponsibility_CreationDate,
            //       pconst_grdJobResponsibility_ModificationDate);

        }

        protected void grdJobResponsibility_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdJobResponsibility, e, BL_Common.Common.Enum_SoftwareComponent.HR);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdJobResponsibility, e);

                //(item[pconst_grdJobResponsibility_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdJobResponsibility_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdJobResponsibility_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdJobResponsibility_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (Convert.ToBoolean((item[pconst_grdJobResponsibility_IsMandatory].Controls[0] as CheckBox).Checked) == true)
                {
                    (item[pconst_grdJobResponsibility_JobResponsibilityCode].Controls[0] as TextBox).ReadOnly = true;
                }
                else
                {
                    (item[pconst_grdJobResponsibility_JobResponsibilityCode].Controls[0] as TextBox).ReadOnly = false;
                }


                //(item[pconst_grdJobResponsibility_JobResponsibility].Controls[0] as TextBox).ReadOnly = true;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, item[pconst_grdJobResponsibility_JobResponsibilityCode].Controls[0] as TextBox);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, item[pconst_grdJobResponsibility_JobResponsibility].Controls[0] as TextBox);
                }

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdJobResponsibility,
                   pconst_grdJobResponsibility_CreationDate,
                   pconst_grdJobResponsibility_ModificationDate);
            }

            if (e.Item is GridCommandItem)
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    hdfFixedColumnText1.Value = pconst_grdJobResponsibility_JobResponsibilityCode + "," + pconst_grdJobResponsibility_JobResponsibility + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
                else
                {
                    hdfFixedColumnText1.Value = pconst_grdJobResponsibility_JobResponsibility + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }

              //  BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            }
        }

        protected void grdJobResponsibility_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdJobResponsibility"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdJobResponsibility_JobResponsibilityCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobResponsibility_JobResponsibilityCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobResponsibilityCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MJobResponsibility, ((e.Item as GridEditableItem)[pconst_grdJobResponsibility_JobResponsibilityCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobResponsibility_JobResponsibilityCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobResponsibility.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdJobResponsibility_JobResponsibility].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobResponsibility_JobResponsibility].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobResponsibilityCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MJobResponsibility, ((e.Item as GridEditableItem)[pconst_grdJobResponsibility_JobResponsibility].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobResponsibility_JobResponsibility.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobResponsibility.ID);
                }
            }

        }


        protected void dsDuration_Init(object sender, EventArgs e)
            {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration_MM, (short)BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_JobFrequency, objLogin_Information.LoginLanguageID, true);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
            }
        }


        protected void grdJobResponsibility_ItemCommand(object source, GridCommandEventArgs e)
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

                Session["HR_memployeeassignment_Detail"] = (Session["HR_memployeeassignment_Detail_Original"] as DataSet).Copy();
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
                    else
                    {
                        ViewState["Set_Edit_Delete_Column"] = true;
                        grdJobResponsibility.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdJobResponsibility, true) == false)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdJobResponsibility.Rebind();
                    }
                }
            }
        }


        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            Session["HR_memployeeassignment_Compare"] = (Session["HR_memployeeassignment_Detail"] as DataSet).Copy();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_memployeeassignment_Detail"];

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
                                ViewState["Detail_Info_Changed"] = true;
                                DataSet_Row[pconst_grdJobResponsibility_Delete] = false;
                                DataSet_Row[pconst_grdJobResponsibility_EmployeeResponsibilityID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["HR_memployeeassignment_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdJobResponsibility.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                {

                                    if (Check_For_Change_Grid(DataSet_Row, e) == true)
                                    {
                                        ViewState["Detail_Info_Changed"] = true;
                                    }
                                    else
                                    {
                                        ViewState["Detail_Info_Changed"] = false;
                                    }

                                    DataSet_Row[pconst_grdJobResponsibility_Edit] = true;
                                    Session["HR_memployeeassignment_Detail"] = SQL_MyDataSet_Detail_Information;
                                }

                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdJobResponsibility.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_memployeeassignment_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdJobResponsibility_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdJobResponsibility_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdJobResponsibility_Delete].ToString()));
                    Session["HR_memployeeassignment_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }


        #endregion

        #region Check_For_Change_Grid
        private bool Check_For_Change_Grid(DataRow DataSet_Row, GridCommandEventArgs e)
        {
            if (
            (Convert.ToInt32(DataSet_Row[pconst_grdJobResponsibility_JobResponsibilityID.Remove(pconst_grdJobResponsibility_JobResponsibilityID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdJobResponsibility_JobResponsibilityID.Remove(pconst_grdJobResponsibility_JobResponsibilityID.Length - 1)]) != Convert.ToInt32((Session["HR_memployeeassignment_Compare"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment_Detail].Rows[e.Item.ItemIndex][pconst_grdJobResponsibility_JobResponsibilityID.Remove(pconst_grdJobResponsibility_JobResponsibilityID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["HR_memployeeassignment_Compare"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment_Detail].Rows[e.Item.ItemIndex][pconst_grdJobResponsibility_JobResponsibilityID.Remove(pconst_grdJobResponsibility_JobResponsibilityID.Length - 1)])) ||
            (Convert.ToByte(DataSet_Row[pconst_grdJobResponsibility_DurationID.Remove(pconst_grdJobResponsibility_DurationID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdJobResponsibility_DurationID.Remove(pconst_grdJobResponsibility_DurationID.Length - 1)]) != Convert.ToByte((Session["HR_memployeeassignment_Compare"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment_Detail].Rows[e.Item.ItemIndex][pconst_grdJobResponsibility_DurationID.Remove(pconst_grdJobResponsibility_DurationID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["HR_memployeeassignment_Compare"] as DataSet).Tables[pconstDataSet_Table_HR_memployeeassignment_Detail].Rows[e.Item.ItemIndex][pconst_grdJobResponsibility_DurationID.Remove(pconst_grdJobResponsibility_DurationID.Length - 1)]))
            )
            {
                return true;
            }
            else
            {
                return false;
            }


        }
        #endregion

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdJobResponsibility_JobResponsibilityID)
                {
                    ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobResponsibility, varItemIndex, pconst_grdJobResponsibility_JobResponsibilityCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdJobResponsibility, varItemIndex, pconst_grdJobResponsibility_JobResponsibility);
                    }
                }
                if (varColumnUniqueName == pconst_grdJobResponsibility_DurationID)
                {
                    ajxmngr.Alert((Session["HR_memployeeassignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobResponsibility, varItemIndex, pconst_grdJobResponsibility_JobResponsibilityCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MJobResponsibility))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobResponsibility"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtJobResponsibilityCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobResponsibility_JobResponsibilityCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtJobResponsibilityCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobResponsibility_JobResponsibility].Controls[0] as TextBox), e);
                    }
                }
            }

        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
            txtCompanyCode.Text = objLogin_Information.LoginCompanyCode.ToString();
            //txtcompanydescription.text = objlogin_information.logincompany.tostring();
            //txtoucode.text = objlogin_information.loginorganizationunitcode.tostring();//mydatarow["code"].tostring();
            //txtoudescription.text = objlogin_information.loginorganizationunit.tostring(); // mydatarow["description"].tostring();
            //hdfouid.value = objlogin_information.loginorganizationunitid.tostring();
            hdfEmployeeID.Value = txtEmployeeCode.Text.ToString();
            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Department"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                hdfDepartmentID.Value = "";
                                txtDepartmentCode.Text = "";
                                txtDepartmentDescription.Text = "";

                                hdfPositionID.Value = "";
                                txtPositionCode.Text = "";
                                txtPositionDescription.Text = "";

                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["UpdateReferenceData"] = true;
                                }

                                Set_Grid_Value_From_DataSet(0, true, false);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,txtDepartmentCode);
                            }
                            else
                            {
                                hdfDepartmentID.Value = ViewState["DepartmentID"].ToString();
                                txtDepartmentCode.Text = ViewState["DepartmentCode"].ToString();
                                txtDepartmentDescription.Text = ViewState["DepartmentDescription"].ToString();
                            }
                            ViewState["ConfirmationPostBack_Department"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtDepartmentCode.ID.ToString(), false);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                        }


                        //if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Grade"]) == true)
                        //{
                        //    if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                        //    {
                        //        hdfJobID.Value = "";
                        //        txtJobCode.Text = "";
                        //        txtJobDescription.Text = "";

                        //        hdfPositionID.Value = "";
                        //        txtPositionCode.Text = "";
                        //        txtPositionDescription.Text = "";
                        //        Set_Grid_Value_From_DataSet(0, false, false);
                        //    }
                        //    else
                        //    {
                        //        hdfGradeID.Value = ViewState["GradeID"].ToString();
                        //        txtGradeCode.Text = ViewState["GradeCode"].ToString();
                        //        txtGradeDescription.Text = ViewState["GradeDescription"].ToString();
                        //    }

                        //    ViewState["ConfirmationPostBack_Grade"] = false;
                        //    hdfSoftwareSubComponentID.Value = "";
                        //}

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Job"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                hdfGradeID.Value = "";
                                txtGradeCode.Text = "";
                                txtGradeDescription.Text = "";

                                hdfPositionID.Value = "";
                                txtPositionCode.Text = "";
                                txtPositionDescription.Text = "";

                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["UpdateReferenceData"] = true;
                                }

                                Set_Grid_Value_From_DataSet(0, true, false);
                            }
                            else
                            {
                                hdfJobID.Value = ViewState["JobID"].ToString();
                                txtJobCode.Text = ViewState["JobCode"].ToString();
                                txtJobDescription.Text = ViewState["JobDescription"].ToString();
                            }

                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtJobCode.ID.ToString(), false);
                            ViewState["ConfirmationPostBack_Job"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Position"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                hdfPositionID.Value = "";
                                txtPositionCode.Text = "";
                                txtPositionDescription.Text = "";

                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    ViewState["UpdateReferenceData"] = true;
                                }

                                Set_Grid_Value_From_DataSet(0, true, false);
                            }
                            else
                            {
                                hdfPositionID.Value = ViewState["PositionID"].ToString();
                                txtPositionCode.Text = ViewState["PositionCode"].ToString();
                                txtPositionDescription.Text = ViewState["PositionDescription"].ToString();
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtPositionCode.ID.ToString(), false);

                            ViewState["ConfirmationPostBack_Position"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Assignment);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCostCenterCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCostCenterID);
                                            varControlArrayList.Add(txtCostCenterCode);
                                            varControlArrayList.Add(txtCostCenter);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCostCenterID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                                            }
                                            else
                                            {
                                                rdtabEmployeeAsignment.SelectedIndex = 1;
                                                rdmulpageEmployeeAsignment.SelectedIndex = 1;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                            }
                                        }
                                    }
                                    break;

                                    //New AddEd
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOUCode.ID.ToString())
                                        {
                                            varControlArrayList.Add( hdfOUID );
                                            varControlArrayList.Add(txtOUCode );
                                            varControlArrayList.Add(txtOUDescription );
                                            //varControlArrayList.Add(hdfOUCalendarStartingDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfOUID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value), true);
                                                //if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                //{
                                                //    Set_Numbering_System_ViewState();
                                                //}
                                                //else
                                                //{
                                                //    cmbNumberingSystem.Items.Clear();
                                                //    txtNumberingTypeDescription.Text = "";
                                                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                //}
                                            }
                                            else
                                            {
                                                cmbNumberingSystem.Items.Clear();
                                                txtNumberingTypeDescription.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOUCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployeeDescription);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New (Session, Convert.ToByte(varSearchComponent[2]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[2]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfCostCenterID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                                            }
                                            else
                                            {
                                                rdtabEmployeeAsignment.SelectedIndex = 1;
                                                rdmulpageEmployeeAsignment.SelectedIndex = 1;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                    {
                                        if (varSearchComponent[2].ToString() == txtGeneralLedgerAccountCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGeneralLedgerAccountID);
                                            varControlArrayList.Add(txtGeneralLedgerAccountCode);
                                            varControlArrayList.Add(txtGeneralLedgerAccount);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfGeneralLedgerAccountID.Value != "")
                                            {
                                                rdtabEmployeeAsignment.SelectedIndex = 1;
                                                rdmulpageEmployeeAsignment.SelectedIndex = 1;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployeeDescription);
                                            //varControlArrayList.Add(hdfEmployeeCostCenterID);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfEmployeeID.Value != "")
                                            {
                                                if (hdfEmployeeCostCenterID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType || hdfEmployeeCostCenterID.Value == "")
                                                {
                                                    hdfCostCenterID.Value = "";
                                                    txtCostCenterCode.Text = "";
                                                    txtCostCenter.Text = "";

                                                    cmbNumberingSystem.Enabled = false;
                                                    txtNumberingTypeDescription.Text = "";

                                                    imgbtnCostCenter.Enabled = false;
                                                    txtCostCenterCode.ReadOnly = true;
                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Enabled = true;
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_TChangeCostCenterHierarchy, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, 0, true, true);

                                                    Set_Numbering_System_ViewState();

                                                    imgbtnCostCenter.Enabled = true;
                                                    txtCostCenterCode.ReadOnly = false;
                                                }

                                                DataRow SQL_MyDataRow = null;
                                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, "", false, true, txtEmployeeCode.ID, out SQL_MyDataRow, objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, hdfEmployeeID.Value, "", 0, 0, objLogin_Information.NullDate, BL_Common.Common.Enum_SituationID.Two);

                                                //hdfEmployeeID.Value = SQL_MyDataRow["ID"].ToString();
                                                cmbEmployeetype.SelectedValue = SQL_MyDataRow["EmployeeTypeID"].ToString();
                                                if (SQL_MyDataRow["JoiningDate"].ToString() != "")
                                                {
                                                    txtDateofJoining.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(SQL_MyDataRow["JoiningDate"]).ToShortDateString());
                                                }
                                                ViewState["Search_From_TextChange"] = true;
                                                SearchEmployeeAssignment();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                            }
                                            else
                                            {
                                                cmbNumberingSystem.Items.Clear();
                                                cmbNumberingSystem.Enabled = false;

                                                imgbtnCostCenter.Enabled = true;
                                                txtCostCenterCode.ReadOnly = false;
                                                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Assignment)] = null;
                                                Clear_Page_Control();
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtSupervisorCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupervisorID);
                                            varControlArrayList.Add(txtSupervisorCode);
                                            varControlArrayList.Add(txtSupervisorDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfSupervisorID.Value != "")
                                            {
                                                objWS_HR = new WS_MetaCube.WS_HR();

                                                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                                                DataSet Sql_MyDataSet = new DataSet();
                                                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                                                SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

                                                SearchResult = objWS_HR.HR_MEmployee_Assignment_Search(
                                                   Convert.ToInt32(hdfSupervisorID.Value),
                                                   0, true,
                                                   out SQL_MyDataAdapter, out Sql_MyDataSet);

                                                //$$$ If in search system found records
                                                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    pvarDataSet_RowCounter = 0;

                                                    //*** Screen wise changes
                                                    hdfSupervisorID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();
                                                    txtSupervisorCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["EmployeeCode"].ToString();
                                                    txtSupervisorDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Employee"].ToString();
                                                    txtSupervisorAssignmentNo.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["AmendmentNo"].ToString());
                                                    hdfPosition1ID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["PositionID"].ToString();
                                                    txtPosition1Code.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["PositionCode"].ToString();
                                                    txtPosition1Description.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Position"].ToString();
                                                    hdfDepartment1ID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["DepartmentID"].ToString();
                                                    txtDepartment1Code.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["DepartmentCode"].ToString();
                                                    txtDepartment1Description.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Department"].ToString();
                                                    hdfJob1ID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["JobID"].ToString();
                                                    txtJob1Code.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["JobCode"].ToString();
                                                    txtJob1Description.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployeeassignment].Rows[pvarDataSet_RowCounter]["Job"].ToString();

                                                    rdtabEmployeeAsignment.SelectedIndex = 3;
                                                    rdmulpageEmployeeAsignment.SelectedIndex = 3;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonForChange);
                                                }
                                            }
                                            else
                                            {
                                                hdfSupervisorID.Value = "";
                                                txtSupervisorCode.Text = "";
                                                txtSupervisorDescription.Text = "";
                                                txtSupervisorAssignmentNo.Text = "";
                                                hdfPosition1ID.Value = "";
                                                txtPosition1Code.Text = "";
                                                txtPosition1Description.Text = "";
                                                hdfDepartment1ID.Value = "";
                                                txtDepartment1Code.Text = "";
                                                txtDepartment1Description.Text = "";
                                                hdfJob1ID.Value = "";
                                                txtJob1Code.Text = "";
                                                txtJob1Description.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupervisorCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDepartmentCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDepartmentID);
                                            varControlArrayList.Add(txtDepartmentCode);
                                            varControlArrayList.Add(txtDepartmentDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtDepartmentCode.Text != "")
                                            {
                                                Set_Focus_To_Contol_After_Department(txtDepartmentCode);
            
                                            }
                                            else
                                            {
                                                hdfDepartmentID.Value = "";
                                                txtDepartmentCode.Text = "";
                                                txtDepartmentDescription.Text = "";

                                                hdfPositionID.Value = "";
                                                txtPositionCode.Text = "";
                                                txtPositionDescription.Text = "";
                                                Set_Grid_Value_From_DataSet(0, true, false);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                            }

                                            if (hdfCompanyID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRegulatoryRegin);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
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
                                            varControlArrayList.Add(txtGradeDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                            if (hdfGradeID.Value != "")
                                            {
                                                Set_Focus_To_Contol_After_Department(txtGradeCode);
            
                                            }
                                            else
                                            {
                                                hdfGradeID.Value = "";
                                                txtGradeCode.Text = "";
                                                txtGradeDescription.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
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
                                            varControlArrayList.Add(txtJobDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);


                                            if (hdfJobID.Value != "")
                                            {
                                                Set_Focus_To_Contol_After_Department(txtJobCode);
                                            }
                                            else
                                            {
                                                hdfJobID.Value = "";
                                                txtJobCode.Text = "";
                                                txtJobDescription.Text = "";

                                                hdfGradeID.Value = "";
                                                txtGradeCode.Text = "";
                                                txtGradeDescription.Text = "";

                                                hdfPositionID.Value = "";
                                                txtPositionCode.Text = "";
                                                txtPositionDescription.Text = "";

                                                Set_Grid_Value_From_DataSet(0, true, false);

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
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
                                            varControlArrayList.Add(txtPositionDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);

                                            if (hdfPositionID.Value != "")
                                            {
                                                Set_Grid_Value_From_DataSet(0, false, true);

                                                rdtabEmployeeAsignment.SelectedIndex = 2;
                                                rdmulpageEmployeeAsignment.SelectedIndex = 2;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupervisorCode);
                                            }
                                            else
                                            {
                                                hdfPositionID.Value = "";
                                                txtPositionCode.Text = "";
                                                txtPositionDescription.Text = "";
                                                Set_Grid_Value_From_DataSet(0, true, false);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
                                            }

                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanyCode);
                                            varControlArrayList.Add(txtCompanyDescription);
                                            varControlArrayList.Add(cmbRegulatoryRegin);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            if (hdfCompanyID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRegulatoryRegin);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOUCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOUID);
                                            varControlArrayList.Add(txtOUCode);
                                            varControlArrayList.Add(txtOUDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOUID.Value != "")
                                            {
                                                rdtabEmployeeAsignment.SelectedIndex = 1;
                                                rdmulpageEmployeeAsignment.SelectedIndex = 1;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);

                                                txtWarehouseCode.ReadOnly = true;
                                                imgbtnWarehouse.Enabled = false;
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOUCode);

                                                txtWarehouseCode.ReadOnly = false;
                                                imgbtnWarehouse.Enabled = true;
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
                                            varControlArrayList.Add(txtWarehouseDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfWarehouseID.Value != "")
                                            {
                                                txtOUCode.ReadOnly = true;
                                                imgbtnOU.Enabled = false;
                                                rdtabEmployeeAsignment.SelectedIndex = 1;
                                                rdmulpageEmployeeAsignment.SelectedIndex = 1;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);

                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);

                                                txtOUCode.ReadOnly = false;
                                                imgbtnOU.Enabled = true;
                                            }

                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        if (varSearchComponent[2].ToString() == txtReasonForChange.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfReasonForChangeID);
                                            varControlArrayList.Add(txtReasonForChange);
                                            varControlArrayList.Add(txtReasonForChangeDesc);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfReasonForChangeID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonForChange);
                                            }
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJobResponsibility:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                            if (varSearchComponent_Grid[2] == grdJobResponsibility.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobResponsibility"];
                                                if (varSearchComponent[2].ToString() == pconst_grdJobResponsibility_JobResponsibilityCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobResponsibility_JobResponsibilityID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobResponsibility_JobResponsibilityCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobResponsibility_JobResponsibility].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobResponsibility_JobResponsibilityCode].Controls[0] as TextBox));
                                                }
                                                Session["grdJobResponsibility"] = null;
                                                hdfSearchComponent.Value = "";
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
            //txtOUCode.Text = objLogin_Information.LoginOrganizationUnitCode.ToString();//MyDataRow["Code"].ToString();
           // txtOUDescription.Text = objLogin_Information.LoginOrganizationUnit.ToString(); // MyDataRow["Description"].ToString();
            //hdfOUID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();

        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == txtEffectiveFrom.ID)
        //    {
        //        calEffectiveFrom.VisibleDate = varDate;
        //        calEffectiveFrom.SelectedDate = varDate;
        //    }
        //}

        //protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";
        //            //Set_Focus_To_Next_Control(sender);

        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            Set_Calendar_Property(sender, varSelectedDate);
        //            //Set_Focus_To_Next_Control((sender as TextBox));

        //            rdtabEmployeeAsignment.SelectedIndex = 0;
        //            rdmulpageEmployeeAsignment.SelectedIndex = 0;

        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}

        //protected void calEffectiveFrom_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceEffectiveFrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calEffectiveFrom.SelectedDate.ToShortDateString()));
        //    rdtabEmployeeAsignment.SelectedIndex = 0;
        //    rdmulpageEmployeeAsignment.SelectedIndex = 0;

        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
        //}
        #region Gokul
        private void SetLoginOrganizationUnitDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOUCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOUDescription.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOUID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode.ToString();
                txtCompanyDescription.Text = objLogin_Information.LoginCompany.ToString();
                txtOUCode.ReadOnly = true;
                 imgbtnOU.Enabled = false;
                // BL_Common.Form_Common_Method.Set_Focus_Control (ajxmngr, cmb cmbJobTypeSoftwareSubComponent);
                 BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUID.Value), true);
                //if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //{
                //    Set_Numbering_System_ViewState();
                //}
            }
            else
            {
                
                txtOUCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOUCode);
                txtOUDescription.Text = "";
                hdfOUID.Value = "";
                txtOUCode.ReadOnly = false;
                imgbtnOU.Enabled = true;
            }
        }
        #endregion

    }
}
