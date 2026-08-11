using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Collections;
using System.Configuration;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using BL_Common;
using System.Drawing;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;
using System.Text.RegularExpressions;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MEmployee : System.Web.UI.Page
    {
        //*** Replace HR_memployee With the your table name 
        //*** Replace WS_ProductionPlanning With Your Module Name
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_HR_memployee = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        //*** Address Contact Grid
        const string pconst_grd_Code = "Code";
        const string pconst_grd_Attribute = "Attribute";
        const string pconst_grd_Description = "Description";
        const string pconst_grd_OtherLanguage = "Language";
        const string pconst_grd_Description1 = "Description1";
        const string pconst_grd_AttributeID = "AttributeID";
        const string pconst_grd_ValidRange = "ValidRange";
        const string pconst_grd_AttributeFormatTypeID = "AttributeFormatTypeID";
        const string pconst_grd_InfoTypeID = "InfoTypeID";
        const string pconst_grd_Compulsory = "Compulsory";
        const string pconst_grd_AttributeValidRangeID = "AttributeValidRangeID";
        const string pconst_grd_ClassManagementID = "ClassManagementID";
        const string pconst_grd_ClassAttributeID = "ClassAttributeID";
        const int pconst_grd_ColIndex_Description = 2;
        const int pconst_grd_ColIndex_OtherLanguage = 3;
        const int pconst_grd_ColIndex_Description1 = 4;
        //*** Address Contact Grid

        //*** department mapping Grid //
        const string pconst_grdDepartment_Select = "Select";
        const string pconst_grdDepartment_EmployeeID = "EmployeeID";
        const string pconst_grdDepartment_DepartmentID = "DepartmentID#";
        const string pconst_grdDepartment_DepartmentCode = "DepartmentCode@";
        const string pconst_grdDepartment_Department = "Department";
        const string pconst_grdDepartment_Createdby = "Createdby";
        const string pconst_grdDepartment_CreationDate = "CreationDate";

        const int pconst_grdDepartment_ColIndex_Select = 0;
        const int pconst_grdDepartment_ColIndex_EmployeeID = 1;
        const int pconst_grdDepartment_ColIndex_DepartmentID = 2;
        const int pconst_grdDepartment_ColIndex_DepartmentCode = 3;
        const int pconst_grdDepartment_ColIndex_Department = 4;
        const int pconst_grdDepartment_ColIndex_Createdby = 6;
        const int pconst_grdDepartment_ColIndex_CreationDate = 7;


        //*** EmployeeGroup mapping Grid //
        const string pconst_grdEmployeeGroup_Select = "Select";
        const string pconst_grdEmployeeGroup_EmployeeID = "EmployeeID";
        const string pconst_grdEmployeeGroup_GroupID = "GroupID#";
        const string pconst_grdEmployeeGroup_GroupCode = "GroupCode@";
        const string pconst_grdEmployeeGroup_Group = "Group";
        const string pconst_grdEmployeeGroup_Createdby = "Createdby";
        const string pconst_grdEmployeeGroup_CreationDate = "CreationDate";

        const int pconst_grdEmployeeGroup_ColIndex_Select = 0;
        const int pconst_grdEmployeeGroup_ColIndex_EmployeeID = 1;
        const int pconst_grdEmployeeGroup_ColIndex_GroupID = 2;
        const int pconst_grdEmployeeGroup_ColIndex_GroupCode = 3;
        const int pconst_grdEmployeeGroup_ColIndex_Group = 4;
        const int pconst_grdEmployeeGroup_ColIndex_Createdby = 6;
        const int pconst_grdEmployeeGroup_ColIndex_CreationDate = 7;


        #endregion

        #region Set_Validator_Message
        //Sudhir 
        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                //rqfvEmployeeCode.ErrorMessage = (ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                // rqfvEmployeeName.ErrorMessage = (ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                //rqfvDOB.ErrorMessage = (ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                //rqfvgender.ErrorMessage = (ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                // rqfvMaritalStatus.ErrorMessage = (ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                // rqfvnationality.ErrorMessage = (ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                // rqfvReligion.ErrorMessage = (ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                // rqfvDOJ.ErrorMessage = (ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                //rqfvDepartmentCode.ErrorMessage = (ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString();
                rqfvDesignation.ErrorMessage = (ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();

                revOfficialemailid.ErrorMessage = (ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString();
                revPersonalemailid.ErrorMessage = (ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString();
                //rqfvUser.ErrorMessage = (ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
            }
            catch (Exception ex)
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_memployee_DataSet"] == null ? null : (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["HR_memployee_DataSet"] == null ? null : (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (DataTable)(ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (DataTable)(ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (DataTable)(ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (DataTable)(ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_top, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information  //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(byte varOrganizationLanguageID, byte varLoginLanguageID, int varEmployeeID, int varDepartmentID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MEmployee_Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageID, varEmployeeID, varDepartmentID);
                ViewState["HR_MEmployee_Detail"] = SQL_MyDataSet_Detail_Information;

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


        #region Search_Detail_Information_EmployeeGroup  //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_EmployeeGroup(byte varOrganizationLanguageID, byte varLoginLanguageID, int varEmployeeID, int varGroupID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MEmployee_Search_Detail_Information_EmployeeGroup(varOrganizationLanguageID, varLoginLanguageID, varEmployeeID, varGroupID);
                ViewState["PP_MEmployeeGroup_Detail"] = SQL_MyDataSet_Detail_Information;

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

        private void Set_Grid_Value_From_DataSet(byte varOrganizationLanguageID, byte varLoginLanguageID, int varEmployeeID, int varDepartmentID, int varGroupID)
        {
            try
            {
                if (Search_Detail_Information(varOrganizationLanguageID, varLoginLanguageID, varEmployeeID, varDepartmentID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdDepartment.DataSource = (DataSet)ViewState["HR_MEmployee_Detail"];
                    grdDepartment.VirtualItemCount = (ViewState["HR_MEmployee_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdDepartment.DataBind();
                    ViewState["DepartmentDetail_Edit_Row"] = true;
                }

                if (Search_Detail_Information_EmployeeGroup(varOrganizationLanguageID, varLoginLanguageID, varEmployeeID, varGroupID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdEmployeeGroup.DataSource = (DataSet)ViewState["PP_MEmployeeGroup_Detail"];
                    grdEmployeeGroup.VirtualItemCount = (ViewState["PP_MEmployeeGroup_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdEmployeeGroup.DataBind();
                    ViewState["EmployeeGroupDetail_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                for (int i = 0; i < grdDepartment.Items.Count; i++)
                {
                    (ViewState["HR_MEmployee_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdDepartment_Select] = (grdDepartment.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                ViewState["HR_MEmployee_Detail"] = (ViewState["HR_MEmployee_Detail"] as DataSet);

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


        #region Update_Into_Detail_DataSet_EmployeeGroup //Grid New Code
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_EmployeeGroup()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                for (int i = 0; i < grdEmployeeGroup.Items.Count; i++)
                {
                    (ViewState["PP_MEmployeeGroup_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdEmployeeGroup_Select] = (grdEmployeeGroup.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                ViewState["PP_MEmployeeGroup_Detail"] = (ViewState["PP_MEmployeeGroup_Detail"] as DataSet);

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

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //dtpDateOfSeparation.Enabled = true;
                //txtReasonForSeparation.ReadOnly = false;
                //imgbtnReasonForSeparation.Enabled = true;

                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                ViewState["Update_Employee_Image"] = false;
                //*** Screen wise changes
                ViewState["EmployeeID"] = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();
                hdfEmployeeID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();
                ViewState["FullName"] = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["FullName"].ToString();
                txtEmployeeCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtContactPerson.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ContactPerson"].ToString();
                txtEmployeeName.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                chkHandlesDeliveryResponsibility.Checked = (bool)(Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["HandlesDelResponsibility"];
                txtRefEntryNumber.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                txtProbationPeriodUnit.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ProbationPeriodUnit"].ToString();
                cmbDurationTypeID.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ProbationPeriodDurationID"].ToString();
                hdfDesignationID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DesignationUserdefineTypeID"].ToString();
                chkAuthorizeRedoProcess.Checked = (bool)(Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AuthorizeRedoProcess"];
                chkAuthorizeRequery.Checked = (bool)(Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AuthorizeRequery"];
                chkSmeAsCurrAdd.Checked = (bool)(Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["SmeAsCurrAdd"];
                if ((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DateOfJoining"] == DBNull.Value)
                {
                    dtpDateOfJoin.SelectedDate = null;
                }
                else
                {
                    dtpDateOfJoin.SelectedDate = Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DateOfJoining"]);
                }

                if ((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DateOfBirth"] == DBNull.Value)
                {
                    dtpDateOfBirth.SelectedDate = null;
                }
                else
                {
                    dtpDateOfBirth.SelectedDate = Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DateOfBirth"]);
                }

                //dtpDateOfJoin.SelectedDate = Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DateOfJoining"]);
                //dtpDateOfBirth.SelectedDate = Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DateOfBirth"]);

                //txtDepartmentCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DepartmentCode"].ToString();
                //txtDepartment.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Department"].ToString();
                //hdfDepartmentID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DepartmentID"].ToString();

                txtEmployeetype.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeTypeUserdefineTypeCode"].ToString();
                txtEmployeetypedescription.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeTypeUserdefineType"].ToString();
                hdfEmployeetypeID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeTypeUserdefineTypeID"].ToString();

                cmbNumberingType.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["NumberingSystemDetailID"].ToString();
                cmbNumberingType.Enabled = false;

                txtDesignation.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DesignationUserdefineTypeCode"].ToString();
                txtDesignationdescription.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DesignationUserdefineType"].ToString();
                hdfDesignationID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DesignationUserdefineTypeID"].ToString();

                txtReasonForSeparation.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ReasonOfSeparationUserdefineTypeCode"].ToString();
                txtReasonForSeparationdescription.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ReasonOfSeparationUserdefineType"].ToString();
                hdfReasonForSeparationID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ReasonOfSeparationUserdefineTypeID"].ToString();

                txtOfficialemailid.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["OfficialEmailID"].ToString();
                txtPersonalemailid.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PersonalEmailID"].ToString();

                chkPurchasingGroupMember.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PurchasingGroupMember"]);
                if (chkPurchasingGroupMember.Checked)
                {
                    lnkbtnAssignPurchGrpMember.Enabled = true;
                    lnkbtnAssignPurchGrpMember.Attributes.Add("OnClick", "Open_AssignEmployee_To_PurchasingGroup('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + txtEmployeeName.Text + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                }
                else
                {
                    lnkbtnAssignPurchGrpMember.Enabled = false;
                    lnkbtnAssignPurchGrpMember.Attributes.Remove("onclick");
                }
                chkAllowSystemLoginAsUser.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AllowSystemLogin"]);
                chkAllowsystemUser();
                txtUserCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["UserCode"].ToString();
                txtUserDescription.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["User"].ToString();

                cmbGender.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["GenderID"].ToString();
                cmbMaritalStatus.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["MaritalStatusID"].ToString();
                cmbnationality.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["NationalityCountryID"].ToString();
                cmbReligion.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ReligionID"].ToString();
                cmbShift.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ShiftID"].ToString();

                //hdfShiftID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ShiftID"].ToString();
                //txtShiftCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ShiftCode"].ToString();
                //txtShift.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Shift"].ToString();

                //if (hdfShiftID.Value != "0")
                //{
                //    txtShiftCode.Enabled = false;
                //    imgbtnShiftCode.Enabled = false;
                //}
                //else
                //{
                //    txtShiftCode.Enabled = true;
                //    imgbtnShiftCode.Enabled = true;
                //}
                //if (cmbShift.SelectedValue != "0")
                //{
                //    cmbShift.Enabled = false;                
                //}
                //else
                //{
                //    cmbShift.Enabled = true;                   
                //}
                txtLocationCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["LocationCode"].ToString();
                txtLocation.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Location"].ToString();
                //hdfLocationID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["LocationID"].ToString();
                cmbProcessLocation.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["LocationID"].ToString();


                //Sudhir
                txtPFno.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PFNo"].ToString();
                txtUANno.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["UANNo"].ToString();
                cmblocation.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["WorkLocationID"].ToString();
                txtGrossSalary.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["GrossSalary"].ToString();
                //txtGrossSalary.Text = "1";

                txtGrossSalary.Text = System.Text.Encoding.ASCII.GetString(new byte[] { 42, 42, 42, 42, 42, 42 });

                txtGrossSalary.Enabled = false;
                cmbSalaryType.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["SalaryType"].ToString();
                dtpEmployeeWorkinghr.SelectedDate = Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["WorkingHours"].ToString());

                string varBank = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["BankName"].ToString();
                cmbBank.Items.FindItemByText(varBank).Selected = true;


                cmbYear.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Year"].ToString();
                cmbMonths.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Month"].ToString();
                txtBrief.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Brief"].ToString();
                txtActivityInterest.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ActivityInterest"].ToString();

                string strGender = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AadharcarInfo"].ToString();

                chkPerformanceBonusApplicable.Checked = (bool)(Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PerformanceBonusApplicable"];
                //chkPerformanceBonusApplicable.Checked = Convert.IsDBNull((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PerformanceBonusApplicable"]);
                ViewState["PerformanceBonusAmout"] = 0;
                ViewState["PerformanceBonusAmout"] = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PerformanceBonusRate"].ToString();
                txtPerformanceBonusAmt.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PerformanceBonusRate"].ToString();



                chkPerformanceBonusApplicable.Enabled = false;

                if (chkPerformanceBonusApplicable.Checked)
                {
                    lblPerformanceBonusAmt.Font.Bold = true;
                    txtPerformanceBonusAmt.Enabled = true;
                }
                else
                {
                    lblPerformanceBonusAmt.Font.Bold = false;
                    txtPerformanceBonusAmt.Enabled = false;
                }
                txtPerformanceBonusAmt.Text = System.Text.Encoding.ASCII.GetString(new byte[] { 42, 42, 42, 42, 42, 42 });
                txtPerformanceBonusAmt.Enabled = false;


                if (Convert.ToBoolean(strGender) == false)
                    rblistAadhar.SelectedIndex = 0;
                else if (Convert.ToBoolean(strGender) == true)
                    rblistAadhar.SelectedIndex = 1;
                else
                    rblistAadhar.SelectedIndex = -1;
                cmbAdvanceACGroup.Enabled = false;
                cmbLoanACGroup.Enabled = false;
                lblAdvanceACGroup.Font.Bold = false;
                lblLoanAdvanceGroup.Font.Bold = false;
                txtAccountNo.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AccountNo"].ToString();
                cmbSalaryBaseOn.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["SalaryBasedOn"].ToString();
                txtPANno.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PANNo"].ToString();
                txtESICno.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ESICNo"].ToString();
                //Added by Sudhir
                chkISReportMang.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ISReportMang"]);
                chkIsHRManager.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["IsHRManager"]);
                chkIsLeft.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["IsLeft"]);
                chkISPhysicallydisable.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ISPhysicallydisable"]);

                chkISTransfer.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ISTransfer"]);
                chkISTransfer.Enabled = false;


                chkISTransferred.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ISTransferred"]);
                chkISTransferred.Enabled = false;
                lblIsTransfer.Text = "";
                var TranferFrom = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TransferFrom"].ToString();
                var TransferTo = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TransferTo"].ToString();
                if ((chkISTransfer.Checked && TransferTo != null) || (chkISTransfer.Checked && TransferTo != ""))
                {
                    lblIsTransfer.Text = "Employee transferred to " + TransferTo;
                }
                if ((chkISTransferred.Checked && TranferFrom != null) || (chkISTransferred.Checked && TranferFrom != ""))
                {
                    lblIsTransfer.Text = "Employee transferred from " + TranferFrom;
                }
                //if (chkIsDeactivate.Checked)
                //{
                //    lnkbtnEmpTransfer.Text = "Transfer from " + Convert.ToString(ConfigurationManager.AppSettings["Company"]) + " to other Company";
                //    lnkbtnEmpTransfer.Enabled = true;
                //    ajxmngr.Alert("Deactivate employee cannot be transfer.");
                //}
                //else
                //{
                //    lnkbtnEmpTransfer.Text = "Transfer from " + Convert.ToString(ConfigurationManager.AppSettings["Company"]) + " to other Company";
                //    lnkbtnEmpTransfer.Enabled = true;
                //    lnkbtnEmpTransfer.Attributes.Add("OnClick", "Open_EmployeeTransfer('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + ViewState["FullName"] + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                //}



                cmbDepartment.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DepartmentID"].ToString();

                hdfRptngMangEMPID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RptngMangEMPID"].ToString();
                txtRptngMangEMPCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RptngMangEMPCode"].ToString();
                txtRptngMangEMP.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RptngMangEMP"].ToString();
                //End Sudhir
                //V!Vek Start
                cmbState.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["StateID"].ToString();
                cmbState_SelectedIndexChanged(null, null);
                cmbStatePerm_SelectedIndexChanged(null, null);
                txtAdharcardno.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AdharCardNo"].ToString();
                txtIFSCcode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["IFSCcode"].ToString();

                txtGeneralLedgerAccountCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountCode"].ToString();
                txtGeneralLedgerAccount.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccount"].ToString();
                hdfGeneralLedgerAccountID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"].ToString();

                ChkOptforPF.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["OptForPF"]);
                ChkOptforESIC.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["OptforESIC"]);
                chkIsDeactivate.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["IsDeactivate"]);
                chkAttendanceBasedonShift.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AttendanceBasedonShift"]);
                ChkTDSApplicable.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TDSApplicable"]);

                chkconsiderforsalary.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ConsiderForSalary"]);
                cmbExtraWorkApplicablefor.SelectedValue = cmbExtraWorkApplicablefor.Items.FindItemByText(Convert.ToString((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Applicable_For"])).Value;
                cmbShift.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ShiftID"].ToString();

                //if (Convert.ToString((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Applicable_For"]) == "Not Applicable")
                //{
                //    cmbExtraWorkApplicablefor.SelectedValue = "1";
                //}
                //if (Convert.ToString((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Applicable_For"]) == "OT")
                //{
                //    cmbExtraWorkApplicablefor.SelectedValue = "2";
                //}
                //if (Convert.ToString((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Applicable_For"]) == "Comp off")
                //{
                //    cmbExtraWorkApplicablefor.SelectedValue = "3";
                //}
                //cmbExtraWorkApplicablefor.SelectedItem.Text= Convert.ToString((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Applicable_For"]);



                if ((bool)ViewState["ScreenInEditMode"] && chkHasRejoin.Checked == true)
                {
                    if (chkIsLeft.Checked == true)
                    {
                        txtReasonForSeparation.ReadOnly = false;
                        imgbtnReasonForSeparation.Enabled = true;
                        lblReasonForSeparation.Font.Bold = true;
                        lblDateOfSeparation.Font.Bold = true;
                        dtpDateOfSeparation.Enabled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDateOfSeparation);
                    }
                    else
                    {
                        txtReasonForSeparation.ReadOnly = true;
                        imgbtnReasonForSeparation.Enabled = false;
                        lblReasonForSeparation.Font.Bold = false;
                        lblDateOfSeparation.Font.Bold = false;
                        dtpDateOfSeparation.Enabled = false;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDateOfSeparation);
                    }

                }
                else
                {
                    if (chkIsLeft.Checked == false)
                    {
                        txtReasonForSeparation.ReadOnly = true;
                        imgbtnReasonForSeparation.Enabled = false;
                        lblReasonForSeparation.Font.Bold = false;
                        lblDateOfSeparation.Font.Bold = false;
                        dtpDateOfSeparation.Enabled = false;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDateOfSeparation);
                    }

                    else if (chkIsLeft.Checked == true)
                    {
                        txtReasonForSeparation.ReadOnly = false;
                        imgbtnReasonForSeparation.Enabled = true;
                        lblReasonForSeparation.Font.Bold = true;
                        lblDateOfSeparation.Font.Bold = true;
                        dtpDateOfSeparation.Enabled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDateOfSeparation);
                    }


                }



                //***
                if (ChkOptforPF.Checked == true)
                {
                    txtPFno.ReadOnly = false;
                }
                else
                {
                    txtPFno.ReadOnly = true;
                }
                if (ChkOptforESIC.Checked == true)
                {
                    txtESICno.ReadOnly = false;
                }
                else
                {
                    txtESICno.ReadOnly = true;
                }
                if ((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["BankAccountActivationDate"] == DBNull.Value)
                {
                    dtpBankAccActDate.SelectedDate = null;
                }
                else
                {
                    dtpBankAccActDate.SelectedDate = Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["BankAccountActivationDate"].ToString());
                }
                cmbHolidayMaster.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["HolidayMasterID"].ToString();
                //Sudhir
                if ((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ConfirmationDate"] == DBNull.Value)
                {
                    dtpConfirmationDate.SelectedDate = null;
                }
                else
                {

                    dtpConfirmationDate.SelectedDate = Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ConfirmationDate"]);
                }

                if ((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ActualConfirmationDate"] == DBNull.Value)
                {
                    dtpActualConfirmationDate.SelectedDate = null;
                }
                else
                {
                    dtpActualConfirmationDate.SelectedDate = Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ActualConfirmationDate"]);
                }

                if ((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DateOfSeparation"] == DBNull.Value)
                {
                    dtpDateOfSeparation.SelectedDate = null;
                }
                else
                {
                    dtpDateOfSeparation.SelectedDate = Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DateOfSeparation"]);
                }
                cmbDepartment.Enabled = false;
                cmbCurrentProcess.Enabled = false;
                cmbShift.Enabled = false;
                cmbSalaryBaseOn.Enabled = false;
                hdfOrganizationUnitID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                if (hdfOrganizationUnitID.Value != "0")
                {
                    txtOrganizationUnitCode.Enabled = false;
                    imgbtnOrganizationUnitCode.Enabled = false;
                }
                else
                {
                    txtOrganizationUnitCode.Enabled = true;
                    imgbtnOrganizationUnitCode.Enabled = true;
                }

                //cost center rupesh

                hdfCostCenterID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CostCenterID"].ToString();
                txtCostCenterCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CostCenterCode"].ToString();
                txtCostCenter.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CostCenter"].ToString();
                if (hdfCostCenterID.Value != "0")
                {
                    txtCostCenterCode.Enabled = false;
                    imgbtnCostCenter.Enabled = false;
                }
                else
                {
                    txtCostCenterCode.Enabled = true;
                    imgbtnCostCenter.Enabled = true;
                }



                if (hdfDesignationID.Value != "0")
                {
                    txtDesignation.Enabled = false;
                    imgbtnDesignation.Enabled = false;
                }
                else
                {
                    txtDesignation.Enabled = true;
                    imgbtnDesignation.Enabled = true;
                }

                hdfReasonForSeparationID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ReasonOfSeparationUserdefineTypeID"].ToString();

                //byte[] varEmployee_Image;

                //varEmployee_Image = objWS_ProductionPlanning.PP_Common_ImageDetail_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee,
                //    Convert.ToInt32(hdfEmployeeID.Value), objLogin_Information.LoginReferenceID, out varEmployee_Image);

                //rbiShowImage.DataValue = varEmployee_Image;
                //rbiShowImage.DataBind();


                //if (varEmployee_Image != null)
                //{
                //    ViewState["Update_Employee_Image"] = true;  // This will be used for checking whether the image is to be inserted OR updated
                //    rbiShowImage.Visible = true;
                //    rbiShowImage.AlternateText = rbiShowImage.SavedImageName;
                //}
                //else
                //{
                //    ViewState["Update_Employee_Image"] = false;
                //    rbiShowImage.Visible = false;
                //    rbiShowImage.AlternateText = rbiShowImage.SavedImageName;
                //}


                txtAddressClassDescription.Text = "";
                txtContactClassDescription.Text = "";
                Set_Grid_Value_From_DataSet(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["EmployeeID"]), 0, 0);
                ViewState["DepartmentSelected"] = false;
                ViewState["GroupSelected"] = false;
                //*** Address Contact Grid
                Fill_Combo();
                Set_Grid_Value_From_DataSet_For_ClassInformation();

                BL_Common.Common_Admin_ClassDetailInformation.Deselect_For_Repeated_Infosubtype(cmbAddress);
                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)] = null;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                //Session["ScanImage"] = null;
                //if ((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeePhoto"] as byte[] == null)
                //{
                //    rbimgEmployeePhoto.DataValue = null;
                //    rbimgEmployeePhoto.DataBind();
                //    rbimgEmployeePhoto.Visible = false;
                //}
                //else
                //{
                //    rbimgEmployeePhoto.Visible = true;
                //    rbimgEmployeePhoto.DataValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeePhoto"] as byte[];
                //    rbimgEmployeePhoto.DataBind();
                //}



                //string Imagepath = Server.MapPath(Convert.ToString(ViewState["PhysicalFilePath"]));
                //System.Drawing.Image image = System.Drawing.Image.FromFile(Imagepath);
                //System.Drawing.Imaging.ImageFormat format = System.Drawing.Imaging.ImageFormat.Png;
                //using (var stream = new System.IO.MemoryStream())
                //{
                //    image.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
                //    rbiScanDocument1.DataValue = stream.ToArray();
                //}

                ActiveReletedButtons();
                //*** Address Contact Grid
                //Start Gokul

                // chkTicketMoneyApllicable.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TicketMoneyApplicable"]);
                chkTicketMoneyApllicable_check();
                hdfAirticket.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AirTicketID"].ToString();
                txtAirticketCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AirTicketCode"].ToString();
                txtAirticket.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AirTicket"].ToString();
                cmbbonustype.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["BonusTypeID"].ToString();
                txtbonus.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Bonus"].ToString();
                txtAgreementfor.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Agreementfor"]).ToString());
                hdfAssetLocationID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AssetLocationID"].ToString();
                txtAssetLocationCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AssetLocationCode"].ToString();
                txtAssetLocation.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AssetLocation"].ToString();
                chkEmployeeIsPartner.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeIsPartner"]);
                chkTicketMoneyApllicable.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TicketMoneyApplicable"]);
                //hdfCostCenterID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CostCenterID"].ToString();
                //txtCostCenterCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CostCenterCode"].ToString();
                //txtCostCenter.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CostCenter"].ToString();
                cmbEmployeetype.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeTypeID"].ToString();
                //txtReasonForSeparation.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmpSepReasonUserDefineTypeCode"].ToString();
                //  txtReasonForSeparationdescription.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmpSepReasonUserDefineType"].ToString();
                // hdfReasonForSeparationID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmpSepReasonUserDefineTypeID"].ToString();

                txtOfficialemailid.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["OfficialEmailID"].ToString();
                txtPersonalemailid.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PersonalEmailID"].ToString();

                chkPurchasingGroupMember.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PurchasingGroupMember"]);
                //checkPurchasingGroupMember();
                if (chkPurchasingGroupMember.Checked)
                {
                    lnkbtnAssignPurchGrpMember.Enabled = true;
                    lnkbtnAssignPurchGrpMember.Attributes.Add("OnClick", "Open_AssignEmployee_To_PurchasingGroup('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + txtEmployeeName.Text + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                }
                else
                {
                    lnkbtnAssignPurchGrpMember.Enabled = false;
                    lnkbtnAssignPurchGrpMember.Attributes.Remove("onclick");
                }
                chkRaiseEmployeeDocumentExpiryAlert.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RaiseEmployeeDocumentExpiryAlert"]);
                Check_chkRaiseEmployeeDocumentExpiryAlert();

                chkSalaryDoesNotDependOnAttendance.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["SalaryDoesNotDependOnAttendance"]);
                chkEmployeeIsPartner.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeIsPartner"]);
                chkEmployeeIsManager.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeIsManager"]);

                chkTicketMoneyApllicable.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TicketMoneyApplicable"]);
                chkTicketMoneyApllicable_check();
                txtAgreementfor.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, ((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Agreementfor"]).ToString());

                hdfAirticket.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AirTicketID"].ToString();
                txtAirticketCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AirTicketCode"].ToString();
                txtAirticket.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AirTicket"].ToString();

                cmbbonustype.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["BonusTypeID"].ToString();
                txtbonus.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Bonus"].ToString());
                txtUserCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["UserCode"].ToString();
                txtUserDescription.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["User"].ToString();
                hdfUserID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["UserID"].ToString();

                cmbGender.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["GenderID"].ToString();
                cmbMaritalStatus.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["MaritalStatusID"].ToString();
                cmbBloodGroup.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["BloodGroupID"].ToString();
                cmbnationality.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["NationalityCountryID"].ToString();
                cmbReligion.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ReligionID"].ToString();

                hdfAssetLocationID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AssetLocationID"].ToString();
                txtAssetLocationCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AssetLocationCode"].ToString();
                txtAssetLocation.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AssetLocation"].ToString();
                //  txtAssetLocation.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AssetLocationID"].ToString();

                hdfCostCenterID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CostCenterID"].ToString();
                txtCostCenterCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CostCenterCode"].ToString();
                txtCostCenter.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CostCenter"].ToString();



                hdfEOSCalTemplateID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EOSCalculationTemplateID"].ToString();
                txtEOSCalTemplateCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EOSCalculationTemplateCode"].ToString();
                txtEOSCalTemplate.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EOSCalculationTemplate"].ToString();


                hdfIsHRManagerID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["HRManagerID"].ToString();
                txtIsHRManagerCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["HRManagerCode"].ToString();
                txtIsHRManager.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["HRManager"].ToString();

                if ((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationStartDate"] == DBNull.Value ||
                    Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationStartDate"]) == objLogin_Information.NullDate)
                {
                    txtVacationStartDate.Text = "";
                }
                else
                {
                    txtVacationStartDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationStartDate"]).ToShortDateString());
                }

                if (txtVacationStartDate.Text == "")
                {
                    dtpVacationReentryDate.SelectedDate = null;
                    dtpVacationReentryDate.Enabled = false;
                }
                else
                {
                    dtpVacationReentryDate.Enabled = true;
                }

                if ((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationReentryDate"] == DBNull.Value ||
                    Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationReentryDate"]) == objLogin_Information.NullDate)
                {
                    dtpVacationReentryDate.SelectedDate = null;
                }
                else
                {

                    dtpVacationReentryDate.SelectedDate = Convert.ToDateTime((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationReentryDate"]);
                }

                txtContactPerson.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ContactPerson"].ToString();
                txtContactNo.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ContactNumber"].ToString();

                txtRelation.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RelationUserdefineTypeCode"].ToString();
                txtRelationdescription.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RelationUserdefineType"].ToString();
                hdfRelationID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RelationUserdefineTypeID"].ToString();
                //*** Screen wise changes

                txtAddressClassDescription.Text = "";
                txtContactClassDescription.Text = "";

                //*** Address Contact Grid
                Fill_Combo();
                Set_Grid_Value_From_DataSet_For_ClassInformation();

                BL_Common.Common_Admin_ClassDetailInformation.Deselect_For_Repeated_Infosubtype(cmbAddress);
                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)] = null;

                //*** Address Contact Grid
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)] = null;

                txtVacationAllowForDays1.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowForDays1"].ToString());
                txtVacationAllowForDays2.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowForDays2"].ToString());
                txtVacationAllowForDays3.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowForDays3"].ToString());
                txtVacationAllowForDays4.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowForDays4"].ToString());

                txtVacationAllowAfterDays1.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowAfterDays1"].ToString());
                txtVacationAllowAfterDays2.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowAfterDays2"].ToString());
                txtVacationAllowAfterDays3.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowAfterDays3"].ToString());
                txtVacationAllowAfterDays4.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowAfterDays4"].ToString());

                txtTotalServiceDays1.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TotalServiceDays1"].ToString());
                txtTotalServiceDays2.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TotalServiceDays2"].ToString());
                txtTotalServiceDays3.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TotalServiceDays3"].ToString());
                txtTotalServiceDays4.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TotalServiceDays4"].ToString());

                ViewState["PhysicalFilePath"] = Convert.ToString((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PhysicalFilePath"]);
                ViewState["PhysicalFilePath_Other"] = Convert.ToString((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PhysicalFilePath_Other"]);
                ViewState["virtualpath"] = Convert.ToString((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["virtualpath"]);
                ViewState["virtualpath_Other"] = Convert.ToString((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["virtualpath_Other"]);


                if ((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PhysicalFilePath"].ToString() == "")
                {
                    rbiScanDocument.DataValue = null;
                    rbiScanDocument.DataBind();
                    rbiScanDocument.Visible = false;
                }
                else
                {
                    byte[] imgSearch;
                    imgSearch = new BL_Common.AzureStorage().GetBytesFromFilePath((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PhysicalFilePath"].ToString());
                    rbiScanDocument.Visible = true;
                    rbiScanDocument.DataValue = imgSearch;
                    rbiScanDocument.DataBind();
                }
                if ((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PhysicalFilePath_Other"].ToString() == "")
                {
                    rbiScanDocument1.DataValue = null;
                    rbiScanDocument1.DataBind();
                    rbiScanDocument1.Visible = false;
                }
                else
                {
                    byte[] imgSearch1;
                    imgSearch1 = new BL_Common.AzureStorage().GetBytesFromFilePath((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PhysicalFilePath_Other"].ToString());
                    rbiScanDocument1.Visible = true;
                    rbiScanDocument1.DataValue = imgSearch1;
                    rbiScanDocument1.DataBind();
                }

                byte aa = Convert.ToByte((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["IsMailSent"]);

                if (Convert.ToBoolean(aa) == true)
                {
                    btnsendmail.Enabled = false;
                    btnsendmail_top.Enabled = false;
                }
                else
                {
                    btnsendmail.Enabled = true;
                    btnsendmail_top.Enabled = true;
                }

                byte bb = Convert.ToByte((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["IsWelcomeMessageSend"]);

                if (Convert.ToBoolean(bb) == true)
                {
                    btnsendwelcome_msg.Enabled = false;
                    btnsendwelcome_msg_top.Enabled = false;
                }
                else
                {
                    btnsendwelcome_msg.Enabled = true;
                    btnsendwelcome_msg_top.Enabled = true;
                }

                txtMiddleName.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["MiddelName"].ToString();
                txtLastName.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["LastName"].ToString();

                txtPresentAddress1.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Address1"].ToString();
                txtPresentAddress2.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Address2"].ToString();
                cmbCity.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CityID"].ToString();
                txtPinCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Pincode"].ToString();
                txtPerm_Address1.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Parm_Address1"].ToString();
                txtPerm_Address2.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Parm_Address2"].ToString();

                cmb_PermState.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Parm_StateID"].ToString();


                string strParm_CityID=(Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Parm_CityID"].ToString();
                cmbPerm_City.Items.Clear();
                cmbPerm_City.SelectedValue = strParm_CityID;

                txtPerm_PinCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Parm_Pincode"].ToString();

                txtMobileNo1.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["MobileNo1"].ToString();
                txtMobileNo2.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["MobileNo2"].ToString();
                txtLandlineNumber.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["LandlineNumber"].ToString();
                chkHasRejoin.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["HasRejoin"]);
                chkIsTargetBased.Checked = Convert.ToBoolean((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["IsTargetBased"]);
                cmbQualification.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["QualificationID"].ToString();
                txtAadhaarCardName.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Name_AadhaarCard"].ToString();
                //End Gokul
                lblCreatedBy.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
                lblLastactivity.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["LastActivityRemark"].ToString();
                cmbWorkState.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["WorkStateID"].ToString();
                cmbWorkState_SelectedIndexChanged(null, null);
                cmbWorkCity.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["WorkCityID"].ToString();
                cmbDepartment_SelectedIndexChanged(null, null);
                cmbCategory.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CategoryID"].ToString();
                //cmbCategory_SelectedIndexChanged(null, null);
                cmbSubCategory.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["SubcategoryID"].ToString();
                //cmbSubCategory_SelectedIndexChanged(null, null);
                cmbSubCategory1.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Subcategory1ID"].ToString();
                cmbCurrentProcess.SelectedValue = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ProcessID"].ToString();
                set_Link_Button_Information();
                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows.Count.ToString();
                txtRecord_top.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord_top.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows.Count.ToString();
                chkDiwaliBonusApplicable.Checked = (bool)(Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DiwaliBonusApplicable"];
                chkIsLeaveApplicable.Checked= (bool)(Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["IsLeaveApplicable"];

                chkLeaveEncashmentApplicable.Checked = (bool)(Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["LeaveEncashmentApplicable"];


                hdfRegionalHeadID.Value = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RegionalHeadID"].ToString();
                txtRegionalHeadCode.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RegionalHeadCode"].ToString();
                txtRegionalHeadDescription.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RegionalHeadDescription"].ToString();

                if (cmbSubCategory1.SelectedValue == "13")
                {
                    txtRegionalHeadCode.Enabled = true;
                    txtRegionalHeadDescription.Enabled = true;
                    imglnkRegionalHeadCode.Enabled = true;
                }
                else
                {
                    txtRegionalHeadCode.Enabled = false;
                    txtRegionalHeadDescription.Enabled = false;
                    imglnkRegionalHeadCode.Enabled = false;
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
            finally
            {
                objWS_ProductionPlanning = null;
            }

        }

        //private byte[] GetBytesFromImage(string Path)
        //{
        //    byte[] photo = { 1, 2, 3 }; ;
        //    //string path = HttpContext.Current.Server.MapPath("~/image/noimage.jpg");
        //    FileInfo myfile = new FileInfo(Path);
        //    if (myfile.Exists)
        //    {
        //        photo = File.ReadAllBytes(Path);
        //        return photo;
        //    }
        //    return photo;
        //}

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (Session["HR_memployee_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeID"] = hdfEmployeeID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Code"] = txtEmployeeCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Description"] = txtEmployeeName.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["HandlesDelResponsibility"] = chkHandlesDeliveryResponsibility.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtRefEntryNumber.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ProbationPeriodUnit"] = (Convert.ToInt16(txtProbationPeriodUnit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtProbationPeriodUnit.Text));
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ProbationPeriodDurationID"] = cmbDurationTypeID.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DesignationUserdefineTypeID"] = Convert.ToInt32(hdfDesignationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDesignationID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeePhoto"] = Session["ScanImage"] as byte[];
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AuthorizeRedoProcess"] = chkAuthorizeRedoProcess.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AuthorizeRequery"] = chkAuthorizeRequery.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["SmeAsCurrAdd"] = chkSmeAsCurrAdd.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeTypeID"] = Convert.ToByte(cmbEmployeetype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbEmployeetype.SelectedValue);
                if (dtpDateOfJoin.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DateOfJoining"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DateOfJoining"] = dtpDateOfJoin.SelectedDate;
                }

                if (dtpDateOfBirth.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DateOfBirth"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DateOfBirth"] = dtpDateOfBirth.SelectedDate;
                }

                //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DateOfJoining"] = dtpDateOfJoin.SelectedDate;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DateOfBirth"] = dtpDateOfBirth.SelectedDate;


                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["GenderID"] = Convert.ToInt32(cmbGender.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGender.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["MaritalStatusID"] = Convert.ToInt32(cmbMaritalStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMaritalStatus.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["NationalityCountryID"] = Convert.ToInt32(cmbnationality.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbnationality.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ReligionID"] = Convert.ToInt32(cmbReligion.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReligion.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeTypeUserdefineTypeCode"] = txtEmployeetype.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeTypeUserdefineType"] = txtEmployeetypedescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeTypeUserdefineTypeID"] = Convert.ToInt32(hdfEmployeetypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeetypeID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DesignationUserdefineTypeCode"] = txtDesignation.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DesignationUserdefineType"] = txtDesignationdescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DesignationUserdefineTypeID"] = Convert.ToInt32(hdfDesignationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDesignationID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ReasonOfSeparationUserdefineTypeCode"] = txtReasonForSeparation.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ReasonOfSeparationUserdefineType"] = txtReasonForSeparationdescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ReasonOfSeparationUserdefineTypeID"] = Convert.ToInt32(hdfReasonForSeparationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonForSeparationID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["OfficialEmailID"] = txtOfficialemailid.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PersonalEmailID"] = txtPersonalemailid.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PurchasingGroupMember"] = Convert.ToBoolean(chkPurchasingGroupMember.Checked);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AllowSystemLogin"] = Convert.ToBoolean(chkAllowSystemLoginAsUser.Checked);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ShiftID"] = Convert.ToInt32(cmbShift.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbShift.SelectedValue);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ShiftCode"] = txtShiftCode.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Shift"] = txtShift.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["IsDeactivate"] = chkIsDeactivate.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TDSApplicable"] = ChkTDSApplicable.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ConsiderForSalary"] = chkconsiderforsalary.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Applicable_For"] = cmbExtraWorkApplicablefor.SelectedItem.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CategoryID"] = Convert.ToInt32(cmbCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCategory.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["SubcategoryID"] = Convert.ToInt32(cmbSubCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSubCategory.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Subcategory1ID"] = Convert.ToInt32(cmbSubCategory1.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSubCategory1.SelectedValue);


                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AttendanceBasedonShift"] = chkAttendanceBasedonShift.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PhysicalFilePath"] = ViewState["PhysicalFilePath"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["virtualpath"] = ViewState["virtualpath"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PhysicalFilePath_Other"] = ViewState["PhysicalFilePath_Other"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["virtualpath_Other"] = ViewState["VirtualPath_Other"];


                //if (hdfShiftID.Value != "0")
                //{
                //    txtShiftCode.Enabled = false;
                //    imgbtnShiftCode.Enabled = false;
                //}
                //else
                //{
                //    txtShiftCode.Enabled = true;
                //    imgbtnShiftCode.Enabled = true;
                //}

                //if (cmbShift.SelectedValue != "0")
                //{
                //    cmbShift.Enabled = false;
                //}
                //else
                //{
                //    cmbShift.Enabled = true;
                //}



                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Location"] = txtLocationCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["LocationCode"] = txtLocation.Text;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["LocationID"] = Convert.ToInt32(hdfLocationID.Value == "" ? "0" : hdfLocationID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["LocationID"] = Convert.ToInt32(cmbProcessLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbProcessLocation.SelectedValue);

                //Added by Sudhir
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ISReportMang"] = chkISReportMang.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["IsLeft"] = chkIsLeft.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ISPhysicallydisable"] = chkISPhysicallydisable.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ISTransfer"] = chkISTransfer.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ISTransferred"] = chkISTransferred.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DepartmentID"] = Convert.ToInt32(cmbDepartment.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDepartment.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RptngMangEMP"] = txtRptngMangEMP.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RptngMangEMPCode"] = txtRptngMangEMPCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RptngMangEMPID"] = Convert.ToInt32(hdfRptngMangEMPID.Value == "" ? "0" : hdfRptngMangEMPID.Value);
                //End
                //V!Vek Start
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["StateID"] = Convert.ToInt32(cmbState.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbState.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AdharCardNo"] = txtAdharcardno.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["IFSCcode"] = txtIFSCcode.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["IsHRManager"] = chkIsHRManager.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["HRManager"] = txtIsHRManager.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["HRManagerCode"] = txtIsHRManagerCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["HRManagerID"] = Convert.ToInt32(hdfIsHRManagerID.Value == "" ? "0" : hdfIsHRManagerID.Value);

                //end

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountCode"] = txtGeneralLedgerAccountCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccount"] = txtGeneralLedgerAccount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["GeneralLedgerAccountID"] = Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value);

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["OptForPF"] = ChkOptforPF.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["OptforESIC"] = ChkOptforESIC.Checked;

                if (dtpConfirmationDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ConfirmationDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ConfirmationDate"] = dtpConfirmationDate.SelectedDate;
                }
                if (dtpActualConfirmationDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ActualConfirmationDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ActualConfirmationDate"] = dtpActualConfirmationDate.SelectedDate;
                }
                if (dtpDateOfSeparation.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DateOfSeparation"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DateOfSeparation"] = dtpDateOfSeparation.SelectedDate;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ReasonOfSeparationUserdefineTypeID"] = Convert.ToInt32(hdfReasonForSeparationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonForSeparationID.Value);


                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RaiseEmployeeDocumentExpiryAlert"] = Convert.ToBoolean(chkRaiseEmployeeDocumentExpiryAlert.Checked);

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["SalaryDoesNotDependOnAttendance"] = Convert.ToBoolean(chkSalaryDoesNotDependOnAttendance.Checked);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeIsPartner"] = Convert.ToBoolean(chkEmployeeIsPartner.Checked);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeIsManager"] = Convert.ToBoolean(chkEmployeeIsManager.Checked);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TicketMoneyApplicable"] = Convert.ToBoolean(chkTicketMoneyApllicable.Checked);

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AirticketCode"] = txtAirticketCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Airticket"] = txtAirticket.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AirticketID"] = Convert.ToInt32(hdfAirticket.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAirticket.Value);

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Agreementfor"] = Convert.ToByte(txtAgreementfor.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtAgreementfor.Text.Trim()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["BonusTypeID"] = Convert.ToByte(cmbbonustype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbbonustype.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Bonus"] = Convert.ToDecimal(txtbonus.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtbonus.Text.Trim()));


                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["UserCode"] = txtUserCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["User"] = txtUserDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["UserID"] = Convert.ToInt32(hdfUserID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUserID.Value);

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AssetLocationID"] = Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AssetLocationCode"] = txtAssetLocationCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AssetLocation"] = txtAssetLocation.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CostCenterID"] = Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CostCenterCode"] = txtCostCenterCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CostCenter"] = txtCostCenter.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["MiddelName"] = txtMiddleName.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["LastName"] = txtLastName.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Address1"] = txtPresentAddress1.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Address2"] = txtPresentAddress2.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CityID"] = Convert.ToInt32(cmbCity.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCity.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Pincode"] = txtPinCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Parm_Address1"] = txtPerm_Address1.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Parm_StateID"] = Convert.ToInt32(cmb_PermState.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmb_PermState.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Parm_Address2"] = txtPerm_Address2.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Parm_CityID"] = Convert.ToInt32(cmbPerm_City.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPerm_City.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["MobileNo1"] = txtMobileNo1.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["MobileNo2"] = txtMobileNo2.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Parm_Pincode"] = txtPerm_PinCode.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["LandlineNumber"] = txtLandlineNumber.Text.Trim();

                if (hdfOrganizationUnitID.Value != "0")
                {
                    txtOrganizationUnitCode.Enabled = false;
                    imgbtnOrganizationUnitCode.Enabled = false;
                }
                else
                {
                    txtOrganizationUnitCode.Enabled = true;
                    //imgbtnShiftCode.Enabled = true;
                }
                if (hdfDesignationID.Value != "0")
                {
                    txtDesignation.Enabled = false;
                    imgbtnDesignation.Enabled = false;
                }
                else
                {
                    txtDesignation.Enabled = true;
                    imgbtnDesignation.Enabled = true;
                }

                //if (txtVacationStartDate.Text == "")
                //{
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationStartDate"] = DBNull.Value;
                //}
                //else
                //{
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationStartDate"] = Convert.ToDateTime(txtVacationStartDate.Text == "" ? objLogin_Information.NullDate : txtVacationStartDate.Text) ;
                //}

                if (dtpVacationReentryDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationReentryDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationReentryDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpVacationReentryDate.SelectedDate.ToString());
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PFNo"] = txtPFno.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["UANNo"] = txtUANno.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["WorkLocationID"] = Convert.ToByte(cmblocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmblocation.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["SalaryType"] = Convert.ToByte(cmbSalaryType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSalaryType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["WorkingHours"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpEmployeeWorkinghr.SelectedDate.ToString());
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["BankName"] = cmbBank.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AccountNo"] = txtAccountNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["SalaryBasedOn"] = Convert.ToByte(cmbSalaryBaseOn.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSalaryBaseOn.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PANNo"] = txtPANno.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ESICNo"] = txtESICno.Text.Trim();
                //SUDHIR

                //txtGrossSalary.Text = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["GrossSalary"].ToString();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["GrossSalary"] = txtGrossSalary.Text.Trim();
                if (dtpBankAccActDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["BankAccountActivationDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["BankAccountActivationDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpBankAccActDate.SelectedDate.ToString());
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["HolidayMasterID"] = Convert.ToByte(cmbHolidayMaster.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbHolidayMaster.SelectedValue);

                //SUDHIR
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EOSCalculationTemplateID"] = Convert.ToInt32(hdfEOSCalTemplateID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEOSCalTemplateID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EOSCalculationTemplateCode"] = txtEOSCalTemplateCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EOSCalculationTemplate"] = txtEOSCalTemplate.Text.Trim();



                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ContactPerson"] = txtContactPerson.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ContactNumber"] = txtContactNo.Text;

                if (txtVacationAllowForDays1.Text != "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowForDays1"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowForDays1.Text);
                }
                if (txtVacationAllowForDays2.Text != "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowForDays2"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowForDays2.Text);
                }
                if (txtVacationAllowForDays3.Text != "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowForDays3"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowForDays3.Text);
                }
                if (txtVacationAllowForDays4.Text != "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowForDays4"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowForDays4.Text);
                }

                if (txtVacationAllowAfterDays1.Text != "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowAfterDays1"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowAfterDays1.Text);
                }
                if (txtVacationAllowAfterDays2.Text != "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowAfterDays2"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowAfterDays2.Text);
                }
                if (txtVacationAllowAfterDays3.Text != "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowAfterDays3"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowAfterDays3.Text);
                }
                if (txtVacationAllowAfterDays4.Text != "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["VacationAllowAfterDays4"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtVacationAllowAfterDays4.Text);
                }

                if (txtTotalServiceDays1.Text != "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TotalServiceDays1"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays1.Text);
                }
                if (txtTotalServiceDays2.Text != "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TotalServiceDays2"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays2.Text);
                }
                if (txtTotalServiceDays3.Text != "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TotalServiceDays3"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays3.Text);
                }
                if (txtTotalServiceDays4.Text != "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["TotalServiceDays4"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtTotalServiceDays4.Text);
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["BloodGroupID"] = Convert.ToInt32(cmbBloodGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBloodGroup.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RelationUserdefineTypeCode"] = txtRelation.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RelationUserdefineType"] = txtRelationdescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RelationUserdefineTypeID"] = Convert.ToInt32(hdfRelationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRelationID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["AadharcarInfo"] = Convert.ToByte(rblistAadhar.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Applicable_For"] = Convert.ToString(cmbExtraWorkApplicablefor.SelectedItem.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["CategoryID"] = Convert.ToInt32(cmbCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCategory.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["SubcategoryID"] = Convert.ToInt32(cmbSubCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSubCategory.SelectedValue);

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Year"] = Convert.ToInt32(cmbYear.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbYear.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Month"] = Convert.ToInt32(cmbMonths.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMonths.SelectedValue);

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Brief"] = Convert.ToString(txtBrief.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtBrief.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ActivityInterest"] = Convert.ToString(txtActivityInterest.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtActivityInterest.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["WorkStateID"] = Convert.ToInt32(cmbWorkState.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbWorkState.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["WorkCityID"] = Convert.ToInt32(cmbWorkCity.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbWorkCity.SelectedValue);

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PerformanceBonusApplicable"] = chkPerformanceBonusApplicable.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["QualificationID"] = Convert.ToInt32(cmbQualification.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbQualification.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["HasRejoin"] = chkHasRejoin.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["IsTargetBased"] = chkIsTargetBased.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Name_AadhaarCard"] = Convert.ToString(txtAadhaarCardName.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAadhaarCardName.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["ProcessID"] = Convert.ToInt32(cmbCurrentProcess.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrentProcess.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["Subcategory1ID"] = Convert.ToInt32(cmbSubCategory1.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSubCategory1.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["DiwaliBonusApplicable"] = chkDiwaliBonusApplicable.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["IsLeaveApplicable"] = chkIsLeaveApplicable.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["LeaveEncashmentApplicable"] = chkLeaveEncashmentApplicable.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RegionalHeadID"] = Convert.ToInt32(hdfRegionalHeadID.Value == "" ? "0" : hdfRegionalHeadID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RegionalHeadCode"] = txtRegionalHeadCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["RegionalHeadDescription"] = txtRegionalHeadDescription.Text.Trim();


                //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["PerformanceBonusRate"] = Convert.ToInt32(txtPerformanceBonusAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPerformanceBonusAmt.Text);

                //if (Convert.ToBoolean(strGender) == false)
                //    rblistAadhar.SelectedIndex = 0;
                //else if (Convert.ToBoolean(strGender) == true)
                //    rblistAadhar.SelectedIndex = 1;
                //else
                //    rblistAadhar.SelectedIndex = -1;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["HR_memployee_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                cmbExtraWorkApplicablefor.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                dtpDateOfSeparation.Enabled = false;
                txtReasonForSeparation.ReadOnly = true;
                imgbtnReasonForSeparation.Enabled = false;
                lblReasonForSeparation.Font.Bold = false;
                lblDateOfSeparation.Font.Bold = false;
                cmbNumberingType.Enabled = true;
                ViewState["EmployeeID"] = 0;
                ViewState["DepartmentID"] = 0;

                chkSmeAsCurrAdd.Checked = false;
                dtpVacationReentryDate.SelectedDate = null;
                txtVacationStartDate.Text = "";
                txtEmployeeCode.Text = "";
                txtEmployeeName.Text = "";
                chkHandlesDeliveryResponsibility.Checked = false;
                txtRefEntryNumber.Text = "";
                txtProbationPeriodUnit.Text = "";
                cmbDurationTypeID.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfDesignationID.Value = ""; ;
                dtpDateOfJoin.SelectedDate = null;
                dtpDateOfBirth.SelectedDate = null;
                cmbGender.SelectedValue = "";
                cmbMaritalStatus.SelectedValue = "";
                cmbnationality.SelectedValue = "";
                cmbReligion.SelectedValue = "";
                //txtDepartment.Text = "";
                //txtDepartmentCode.Text = "";
                //hdfDepartmentID.Value = "";
                dtpConfirmationDate.SelectedDate = null;
                dtpActualConfirmationDate.SelectedDate = null;
                dtpDateOfSeparation.SelectedDate = null;
                hdfReasonForSeparationID.Value = "";
                txtPersonalemailid.Text = "";
                txtOfficialemailid.Text = "";
                txtEmployeetype.Text = "";
                txtReasonForSeparation.Text = "";
                chkPurchasingGroupMember.Checked = false;
                chkAllowSystemLoginAsUser.Checked = false;
                txtUserCode.Text = "";
                txtUserDescription.Text = "";
                txtUserCode.Enabled = false;
                //txtUserCode.Enabled = true;
                txtUserDescription.Enabled = false;
                imgbtnUser.Enabled = false;
                txtReasonForSeparationdescription.Text = "";
                hdfReasonForSeparationID.Value = "";
                txtEmployeetypedescription.Text = "";
                hdfEmployeetypeID.Value = "";
                txtDesignation.Text = "";
                txtDesignationdescription.Text = "";
                hdfDesignationID.Value = "";
                chkAuthorizeRedoProcess.Checked = false;
                chkAuthorizeRequery.Checked = false;
                //*** Screen wise changes
                cmbDepartment.Enabled = true;
                cmbCurrentProcess.Enabled = true;
                cmbShift.Enabled = true;
                txtAddressClassDescription.Text = "";
                ViewState["PerformanceBonusAmout"] = 0;
                //txtAddressClassCode.Text = "";
                //txtContactClassCode.Text = "";
                txtContactClassDescription.Text = "";
                lblIsTransfer.Text = "";
                lblMessage.Text = "";
                //hdfContactClassID.Value = "";
                txtGrossSalary.Enabled = true;
                Session["ScanImage"] = null;
                rbimgEmployeePhoto.ImageUrl = DBNull.Value.ToString();
                rbimgEmployeePhoto.DataValue = Session["ScanImage"] as byte[];
                rbimgEmployeePhoto.DataBind();
                rbimgEmployeePhoto.Visible = false;

                ViewState["PhysicalFilePath"] = null;
                ViewState["VirtualPath"] = null;
                rbiScanDocument.ImageUrl = DBNull.Value.ToString();
                rbiScanDocument.DataValue = ViewState["PhysicalFilePath"] as byte[];
                rbiScanDocument.DataBind();
                rbiScanDocument.Visible = false;
                // cmbCategory

                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["PhysicalFilePath_Other"] = null;
                ViewState["VirtualPath_Other"] = null;
                rbiScanDocument1.ImageUrl = DBNull.Value.ToString();
                rbiScanDocument1.DataValue = ViewState["PhysicalFilePath_Other"] as byte[];
                rbiScanDocument1.DataBind();
                rbiScanDocument1.Visible = false;

                ViewState["Update_Employee_Image"] = false;
                Fill_Combo();
                Set_Grid_Value_From_DataSet(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["DepartmentID"]), Convert.ToInt32(ViewState["GroupID"]));
                Set_Grid_Value_From_DataSet_For_ClassInformation();

                //*** Address Contact Grid
                // adress contact grid code------------------------------- 
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblLastactivity.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_top.Text = "";
                txtRecord_top.Text = "";
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                set_Link_Button_Information();
                ActivateRelatedButtons();
                //hdfShiftID.Value = "";
                //txtShiftCode.Text = "";
                // txtShift.Text = "";
                // txtShiftCode.Enabled = true;
                // imgbtnShiftCode.Enabled = true;

                txtLocationCode.Text = "";
                txtLocation.Text = "";
                hdfLocationID.Value = "";
                cmbProcessLocation.SelectedValue = "";
                txtContactPerson.Text = "";
                txtContactNo.Text = "";
                chkISReportMang.Checked = false;
                chkIsHRManager.Checked = false;
                chkIsLeft.Checked = false;
                ChkOptforPF.Checked = false;
                ChkOptforESIC.Checked = false;
                chkISPhysicallydisable.Checked = false;
                chkISTransfer.Checked = false;
                chkISTransferred.Checked = false;
                cmbDepartment.SelectedValue = "";
                cmbCategory.SelectedValue = "0";
                cmbSubCategory.SelectedValue = "0";
                cmbSubCategory1.SelectedValue = "0";
                cmbShift.SelectedValue = "0";
                txtRptngMangEMP.Text = "";
                txtRptngMangEMPCode.Text = "";
                hdfRptngMangEMPID.Value = "";

                txtIsHRManager.Text = "";
                txtIsHRManagerCode.Text = "";
                hdfIsHRManagerID.Value = "";

                cmbState.SelectedValue = "";
                cmbWorkState.SelectedValue = "";
                cmbSearchEmployees.SelectedIndex = 0;
                txtAdharcardno.Text = "";
                txtIFSCcode.Text = "";
                txtGeneralLedgerAccountCode.Text = "";
                txtGeneralLedgerAccount.Text = "";
                hdfGeneralLedgerAccountID.Value = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)] = null;

                Session["HR_memployee_DataAdapter"] = null;
                Session["HR_memployee_DataSet"] = null;
                chkPerformanceBonusApplicable.Enabled = true;


                //sudhir
                txtPFno.Text = "";
                txtUANno.Text = "";
                cmblocation.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType; ;
                txtGrossSalary.Text = "";
                cmbSalaryType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType; ;
                dtpEmployeeWorkinghr.SelectedDate = null;
                cmbBank.SelectedValue = "0";
                txtAccountNo.Text = "";
                cmbSalaryBaseOn.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtPANno.Text = "";
                txtESICno.Text = "";
                dtpBankAccActDate.SelectedDate = null;
                cmbHolidayMaster.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                chkOptforPF_CheckedChanged(null, null);
                ChkOptforESIC_CheckedChanged(null, null);
                //sudhir
                //Start Gokul

                chkPerformanceBonusApplicable.Checked = false;
                chkPerformanceBonusApplicable_CheckedChanged(null, null);

                chkTicketMoneyApllicable.Checked = false;
                hdfAirticket.Value = "";
                txtAirticketCode.Text = "";
                txtAirticket.Text = "";
                cmbbonustype.SelectedValue = "0";
                txtbonus.Text = "";
                txtAgreementfor.Text = "";
                hdfAssetLocationID.Value = "";
                txtAssetLocationCode.Text = "";
                txtAssetLocation.Text = "";
                chkEmployeeIsPartner.Checked = false;
                hdfCostCenterID.Value = "";
                txtCostCenterCode.Text = "";
                txtCostCenter.Text = "";
                cmbEmployeetype.SelectedValue = "0";
                txtReasonForSeparation.Text = "";
                txtReasonForSeparationdescription.Text = "";
                hdfReasonForSeparationID.Value = "";
                txtOfficialemailid.Text = "";
                txtPersonalemailid.Text = "";
                chkPurchasingGroupMember.Checked = false;
                chkRaiseEmployeeDocumentExpiryAlert.Checked = false;
                chkSalaryDoesNotDependOnAttendance.Checked = false;
                chkEmployeeIsPartner.Checked = false;
                chkEmployeeIsManager.Checked = false;
                chkTicketMoneyApllicable.Checked = false;
                txtAgreementfor.Text = "";
                hdfAirticket.Value = "";
                txtAirticketCode.Text = "";
                txtAirticket.Text = "";
                cmbbonustype.SelectedValue = "0";
                txtbonus.Text = "";
                txtUserCode.Text = "";
                txtUserDescription.Text = "";
                hdfUserID.Value = "";
                cmbGender.SelectedValue = "0";
                cmbMaritalStatus.SelectedValue = "0";
                cmbBloodGroup.SelectedValue = "0";
                cmbnationality.SelectedValue = "0";
                cmbReligion.SelectedValue = "0";

                hdfAssetLocationID.Value = "";
                txtAssetLocationCode.Text = "";
                txtAssetLocation.Text = "";
                hdfCostCenterID.Value = "";
                txtCostCenterCode.Text = "";
                txtCostCenter.Text = "";
                hdfEOSCalTemplateID.Value = "";
                txtEOSCalTemplateCode.Text = "";
                txtEOSCalTemplate.Text = "";
                txtContactPerson.Text = "";
                txtContactNo.Text = "";
                txtRelation.Text = "";
                txtRelationdescription.Text = "";
                hdfRelationID.Value = "";
                txtAddressClassDescription.Text = "";
                txtContactClassDescription.Text = "";
                txtVacationAllowForDays1.Text = "";
                txtVacationAllowForDays2.Text = "";
                txtVacationAllowForDays3.Text = "";
                txtVacationAllowForDays4.Text = "";
                txtVacationAllowAfterDays1.Text = "";
                txtVacationAllowAfterDays2.Text = "";
                txtVacationAllowAfterDays3.Text = "";
                txtVacationAllowAfterDays4.Text = "";
                txtTotalServiceDays1.Text = "";
                txtTotalServiceDays2.Text = "";
                txtTotalServiceDays3.Text = "";
                txtTotalServiceDays4.Text = "";

                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                txtOrganizationUnitCode.Enabled = true;
                imgbtnOrganizationUnitCode.Enabled = true;
                txtDesignation.Enabled = true;
                imgbtnDesignation.Enabled = true;

                txtCostCenterCode.Enabled = true;
                imgbtnCostCenter.Enabled = true;

                //hdfOUCalendarStartingDate.Value = "";
                //chkAttendanceBasedonShift.Checked = false;
                chkIsDeactivate.Checked = false;
                ChkTDSApplicable.Checked = false;
                //????????
                rblistAadhar.SelectedIndex = -1;
                cmbAdvanceACGroup.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbLoanACGroup.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbAdvanceACGroup.Enabled = true;
                cmbLoanACGroup.Enabled = true;
                lblAdvanceACGroup.Font.Bold = true;
                lblLoanAdvanceGroup.Font.Bold = true;


                txtMiddleName.Text = "";
                txtLastName.Text = "";
                txtPresentAddress1.Text = "";
                txtPresentAddress2.Text = "";
                cmbCity.SelectedValue = "0";
                cmbWorkCity.SelectedValue = "0";
                cmbSubCategory.SelectedValue = "0";
                cmbSubCategory.Items.Clear();
                cmbSubCategory1.SelectedValue = "0";
                cmbSubCategory1.Items.Clear();
                cmbCurrentProcess.SelectedValue = "0";
                cmbCurrentProcess.Items.Clear();

                txtPinCode.Text = "";
                txtPerm_Address1.Text = "";
                cmb_PermState.SelectedValue = "0";
                txtPerm_Address2.Text = "";
                cmbPerm_City.SelectedValue = "0";
                txtPerm_PinCode.Text = "";
                txtMobileNo1.Text = "";
                txtMobileNo2.Text = "";
                txtLandlineNumber.Text = "";
                cmbYear.SelectedValue = "";
                cmbMonths.SelectedValue = "";
                ViewState["FullName"] = "";
                txtBrief.Text = "";
                txtActivityInterest.Text = "";
                cmbQualification.SelectedValue = " ";
                txtAadhaarCardName.Text = "";
                chkIsTargetBased.Checked = false;
                chkHasRejoin.Checked = false;
                btnsendmail.Enabled = true;
                btnsendmail_top.Enabled = true;
                btnsendwelcome_msg.Enabled = true;
                btnsendwelcome_msg_top.Enabled = true;
                chkDiwaliBonusApplicable.Checked = false;
                chkIsLeaveApplicable.Checked = false;
                chkLeaveEncashmentApplicable.Checked = false;



                hdfRegionalHeadID.Value = "";
                txtRegionalHeadCode.Text = "";
                txtRegionalHeadDescription.Text = "";

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeName);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region fill combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["EmployeeID"]), 0, false, true, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["EmployeeID"]), 0, false, true, false, true);
            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbHolidayMaster, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_MHoliday, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmblocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_LocationTypeID.Payroll);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProcessLocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_LocationTypeID.Production);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSalaryType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMaritalStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_MaritalStatus, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbnationality, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Country, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReligion, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Religion, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbGender, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Gender, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDurationTypeID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, objLogin_Information.LoginLanguageID, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbEmployeetype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_EmployeeType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReasonForSeparation, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_SeparationReason, objLogin_Information.LoginLanguageID, true, true);
                // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbEmployeetype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_EmployeeType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDesignation, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Designation, objLogin_Information.LoginLanguageID, true, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbbonustype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Bonus_Type, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbBloodGroup, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_BloodGroup, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, objLogin_Information.LoginLanguageID, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, objLogin_Information.LoginLanguageID, 0, 0, false, false, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, objLogin_Information.LoginLanguageID, 0, 0, false, false, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDepartment, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 1, 0, 0);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSubCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSubCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 2, 1, 0);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSubCategory1, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_EmployeeSubcategory1, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 3, 0, 0);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbShift, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 2);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSalaryBaseOn, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_SalaryBasedOn, BL_Common.Common.Enum_ComboListType.Clt_Boundid);//V!Vek 
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbState, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_State, BL_Common.Common.Enum_ComboListType.Clt_Boundid);//V!Vek 
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbState, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 0);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbWorkState, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 6);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmb_PermState, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 0);
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmb_PermState, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_State, BL_Common.Common.Enum_ComboListType.Clt_Boundid);//V!Vek 
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAdvanceACGroup, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true, objLogin_Information.LoginCompanyID);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLoanACGroup, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true, objLogin_Information.LoginCompanyID);

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Hours, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 1);
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonths, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Hours, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 2);

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbBank, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSearchEmployees, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Attendance, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID), 3,objLogin_Information.LoginUserID,objLogin_Information.LoginCompanyID);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbQualification, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_MQualification, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrentProcess, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 0);//rupesh

            }
        }

        #endregion

        #region set Link Button

        protected void set_Link_Button_Information()
        {
            if ((bool)ViewState["ScreenInEditMode"])
            {
                //lnkFamilyspecialdetail.Enabled = true;
                //lnkIdentificationknownlanguagedetail.Enabled = true;
                //lnkQualificationexperiencedetail.Enabled = true;
                lnkbtnUploadDocuments.Enabled = true;
                if (chkPurchasingGroupMember.Checked == true)
                {
                    lnkbtnAssignPurchGrpMember.Enabled = true;
                }
                ActivateRelatedButtons();
            }
            else
            {
                //lnkFamilyspecialdetail.Enabled = false;
                //lnkIdentificationknownlanguagedetail.Enabled = false;
                //lnkQualificationexperiencedetail.Enabled = false;
                lnkbtnUploadDocuments.Enabled = false;
                if (chkPurchasingGroupMember.Checked == false)
                {
                    lnkbtnAssignPurchGrpMember.Enabled = false;
                }
                DeactivateRelatedButtons();
            }
        }

        #endregion


        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployeeCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtDesignation, txtDesignation.ID, imgbtnDesignation.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser, txtUserCode, txtUserCode.ID, imgbtnUser.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonForSeparation, txtReasonForSeparation.ID, imgbtnReasonForSeparation.ID, "", 0, "");
            // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartmentCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtEmployeetype, txtEmployeetype.ID, imgbtnEmployeetype.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, hlnkHelp);
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift, txtShiftCode, txtShiftCode.ID, imgbtnShiftCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift, txtShiftCode, txtShiftCode.ID, imgbtnShiftCode.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift));

            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation, txtLocationCode, txtLocationCode.ID, imgbtnLocation.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation, txtLocationCode, txtLocationCode.ID, imgbtnLocation.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtRptngMangEMPCode, txtRptngMangEMPCode.ID, imgbtnRptngMangEMP.ID, "", 0, "");

            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtIsHRManagerCode, txtIsHRManagerCode.ID, imgbtnIsHRManager.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtIsHRManagerCode, txtIsHRManagerCode.ID, imgbtnIsHRManager.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankName, txtBankName.ID, imgbtnBankCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtDesignation, txtDesignation.ID, imgbtnDesignation.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Designation));
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonForSeparation, txtReasonForSeparation.ID, imgbtnReasonForSeparation.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_SeprationReason));
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtEmployeetype, txtEmployeetype.ID, imgbtnEmployeetype.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Type));

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtGeneralLedgerAccountCode, txtGeneralLedgerAccountCode.ID, imgbtnGeneralLedgerAccount.ID, "", 0, "");
            // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, txtGeneralLedgerAccountCode, txtGeneralLedgerAccountCode.ID, imgbtnGeneralLedgerAccount.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode, txtCostCenterCode.ID, imgbtnCostCenter.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtRegionalHeadCode, txtRegionalHeadCode.ID, imglnkRegionalHeadCode.ID, "", 0, "");

        }


        protected void imgbtnEmployeeCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }

        //protected void imgbtnDepartmentCode_click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtDepartmentCode_TextChanged(sender, e);
        //}
        protected void chkTicketMoneyApllicable_CheckedChanged(object sender, EventArgs e)
        {
            chkTicketMoneyApllicable_check();
        }
        private void chkTicketMoneyApllicable_check()
        {
            if (chkTicketMoneyApllicable.Checked)
            {
                txtAirticketCode.Enabled = true;
                imgbtnAirticket.Enabled = true;
                lblAirticket.Font.Bold = true;
                //rdtabPersonalInfomation.SelectedIndex = 0;
                // rdmulpagePersonalInfomation.SelectedIndex = 0;
                //rdtabPersonalInfomation.SelectedIndex = 0;
                // rdmulpagePersonalInfomation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MAirTicket, txtAirticketCode, txtAirticketCode.ID, imgbtnAirticket.ID, "", 0, "");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAirticketCode);
                // rqfvUser.Enabled = true;
            }
            else
            {
                txtAirticketCode.Enabled = false;
                imgbtnAirticket.Enabled = false;
                lblAirticket.Font.Bold = false;

                txtAirticketCode.Text = "";
                txtAirticket.Text = "";
                hdfAirticket.Value = "";

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkTicketMoneyApllicable);

                // rqfvUser.Enabled = false;
            }
        }
        protected void imgbtnAirticket_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAirticketCode_TextChanged(sender, e);
        }

        protected void txtAirticketCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAirTicket, txtAirticketCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAirticketCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfAirticket.Value = My_DataRow["ID"].ToString();
            txtAirticketCode.Text = My_DataRow["Code"].ToString();
            txtAirticket.Text = My_DataRow["Description"].ToString();
            if (hdfAirticket.Value != "")
            {
                rdtabPersonalInfomation.SelectedIndex = 0;
                rdmulpagePersonalInfomation.SelectedIndex = 0;

                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                rdtabPersonalInfomation.SelectedIndex = 0;
                rdmulpagePersonalInfomation.SelectedIndex = 0;
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAirticketCode);
            }
            Set_Focus_To_Contol_AfterAirTicket(sender as Control);
        }
        protected void imgbtnUser_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtUserCode_TextChanged(sender, e);
        }

        //protected void imgbtnBankCode_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtBankName_TextChanged(sender, e);
        //}


        //protected void txtBankName_TextChanged(object sender, EventArgs e)
        //{

        //    DataRow My_DataRow;

        //    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCode.ID, out My_DataRow,0, 0, txtBankCode.Text.Trim(), false, false, Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), BL_Common.Common.Enum_SituationID.None);
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankName.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankName.ID, out My_DataRow, 0, 0, txtBankName.Text, false, false, 0, BL_Common.Common.Enum_SituationID.None);
        //    hdfBankID.Value = My_DataRow["ID"].ToString();
        //    txtBankName.Text = My_DataRow["Code"].ToString();
        //    //txtBank.Text = My_DataRow["Description"].ToString();
        //    ViewState["ImageButtonClicked"] = false;

        //    if (hdfBankID.Value == "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankName);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountNo);
        //    }
        //}
        public void Set_Focus_To_Contol_AfterAirTicket(object sender)
        {
            if (sender == txtAirticketCode)
            {
                if (txtAirticketCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAirticketCode);
                }
                //else if (txtDateOfJoin.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDateOfJoin);
                //}
                //else if (chkRaiseEmployeeDocumentExpiryAlert.Checked == true && txtUserCode.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);

                //}
                //else if (cmbbonustype.SelectedValue == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbbonustype);
                //}
                //else if (txtbonus.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtbonus);

                //}

                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }
            else if (sender == txtUserCode)
            {
                //if (chkRaiseEmployeeDocumentExpiryAlert.Checked == true && txtUserCode.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);

                //}
                //else if (Convert.ToByte(cmbbonustype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbbonustype.SelectedValue) == 0)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbbonustype);
                //}
                //else if (txtbonus.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtbonus);

                //}
                //else
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                //}
            }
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

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCostCenterCode.ID, out My_DataRow,
                    txtCostCenterCode.Text.Trim(), 0, 0, objLogin_Information.LoginCompanyID, 0, BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;

            hdfCostCenterID.Value = My_DataRow["ID"].ToString();
            txtCostCenterCode.Text = My_DataRow["Code"].ToString();
            txtCostCenter.Text = My_DataRow["Description"].ToString();

            if (hdfCostCenterID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbEmployeetype);
            }
        }
        protected void imgbtnAssetLocation_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAssetLocationCode_TextChanged(sender, e);
        }
        //protected void calVacationReentryDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceVacationReentryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calVacationReentryDate.SelectedDate.ToShortDateString()));
        //    //Set_Focus_To_Next_Control(txtEstablishmentDate);

        //}
        protected void imgbtnEOSCalTemplate_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEOSCalTemplateCode_TextChanged(sender, e);
        }
        protected void txtEOSCalTemplateCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEOSCalculationTemplate, txtEOSCalTemplateCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEOSCalTemplateCode.ID, out My_DataRow,
                    txtEOSCalTemplateCode.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;

            hdfEOSCalTemplateID.Value = My_DataRow["ID"].ToString();
            txtEOSCalTemplateCode.Text = My_DataRow["Code"].ToString();
            txtEOSCalTemplate.Text = My_DataRow["Description"].ToString();

            if (hdfEOSCalTemplateID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEOSCalTemplateCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }
        protected void imgbtnRelation_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRelation_TextChanged(sender, e);
        }
        protected void txtRelation_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtRelation.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRelation.ID, out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.HRInformation_Relation, txtRelation.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfRelationID.Value = My_DataRow["ID"].ToString();
            txtRelation.Text = My_DataRow["Code"].ToString();
            txtRelationdescription.Text = My_DataRow["Description"].ToString();
            if (hdfRelationID.Value != "")
            {
                rdtabPersonalInfomation.SelectedIndex = 1;
                rdmulpagePersonalInfomation.SelectedIndex = 1;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAddress);
            }
            else
            {
                rdtabPersonalInfomation.SelectedIndex = 0;
                rdmulpagePersonalInfomation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRelation);
            }
        }
        protected void chkRaiseEmployeeDocumentExpiryAlert_CheckedChanged(object sender, EventArgs e)
        {
            Check_chkRaiseEmployeeDocumentExpiryAlert();
        }
        private void Check_chkRaiseEmployeeDocumentExpiryAlert()
        {
            if (chkRaiseEmployeeDocumentExpiryAlert.Checked)
            {
                //txtUserCode.Enabled = true;
                //imgbtnUser.Enabled = true;
                //txtUserDescription.Enabled = true;
                lblUsercode.Font.Bold = true;
                rdtabPersonalInfomation.SelectedIndex = 0;
                rdmulpagePersonalInfomation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                // rqfvUser.Enabled = true;
            }
            else
            {
                //txtUserCode.Enabled = false;
                //imgbtnUser.Enabled = false;
                lblUsercode.Font.Bold = false;
                //txtUserDescription.Enabled = false;
                txtUserCode.Text = "";
                txtUserDescription.Text = "";
                hdfUserID.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkRaiseEmployeeDocumentExpiryAlert);
                // rqfvUser.Enabled = false;
            }
        }
        protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    //Set_Calendar_Property(sender, varSelectedDate);
                    //Set_Focus_To_Next_Control(sender as TextBox);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }
        protected void txtAssetLocationCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, txtAssetLocationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAssetLocationCode.ID, out My_DataRow,
                    txtAssetLocationCode.Text.Trim(), 0, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;

            hdfAssetLocationID.Value = My_DataRow["ID"].ToString();
            txtAssetLocationCode.Text = My_DataRow["Code"].ToString();
            txtAssetLocation.Text = My_DataRow["Description"].ToString();

            if (hdfAssetLocationID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }
        protected void imgbtnEmployeetype_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeetype_TextChanged(sender, e);
        }

        protected void imgbtnReasonForSeparation_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReasonForSeparation_TextChanged(sender, e);
        }

        protected void imgbtnDesignation_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDesignation_TextChanged(sender, e);
        }


        protected void imgbtnLocation_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtLocationCode_TextChanged(sender, e);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromLinkPage:
                    {
                        if (Convert.ToInt16(varSearchComponent[1]) == 0)
                        {
                            if (Session["ScanImage"] != null)
                            {
                                rbimgEmployeePhoto.Visible = true;
                                rbimgEmployeePhoto.ImageUrl = DBNull.Value.ToString();
                                rbimgEmployeePhoto.DataValue = Session["ScanImage"] as byte[];
                                rbimgEmployeePhoto.DataBind();
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, rbimgEmployeePhoto.ID, false);
                                hdfSoftwareSubComponentID.Value = "";

                            }
                            else
                            {
                                rbimgEmployeePhoto.Visible = false;
                            }
                        }
                        else if (Convert.ToInt16(varSearchComponent[1]) == 1)
                        {
                            Session["ScanImage"] = null;
                            rbimgEmployeePhoto.ImageUrl = DBNull.Value.ToString();
                            rbimgEmployeePhoto.DataValue = null;
                            rbimgEmployeePhoto.DataBind();
                            rbimgEmployeePhoto.Visible = false;
                        }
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
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtShiftCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfShiftID);
                                //            varControlArrayList.Add(txtShiftCode);
                                //            varControlArrayList.Add(txtShift);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                //            if (txtShiftCode.Text != "")
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShiftCode);
                                //            }
                                //        }
                                //    }
                                //    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCostCenterCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCostCenterID);
                                            varControlArrayList.Add(txtCostCenterCode);
                                            varControlArrayList.Add(txtCostCenter);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtCostCenterCode.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbEmployeetype);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                                            }
                                        }
                                    }
                                    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtBankName.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfBankID);
                                //            varControlArrayList.Add(txtBankName);
                                //            varControlArrayList.Add(null);
                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                //            if (hdfBankID.Value != "")
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAccountNo);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankName);
                                //            }
                                //        }
                                //    }
                                //    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployeeName);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtEmployeeCode.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }
                                            else
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRptngMangEMPCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRptngMangEMPID);
                                            varControlArrayList.Add(txtRptngMangEMPCode);
                                            varControlArrayList.Add(txtRptngMangEMP);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            if (txtRptngMangEMPCode.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRptngMangEMPCode);
                                            }
                                            else
                                            {

                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtIsHRManagerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfIsHRManagerID);
                                            varControlArrayList.Add(txtIsHRManagerCode);
                                            varControlArrayList.Add(txtIsHRManager);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            if (txtIsHRManagerCode.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIsHRManagerCode);
                                            }
                                            else
                                            {

                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtRegionalHeadCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRegionalHeadID);
                                            varControlArrayList.Add(txtRegionalHeadCode);
                                            varControlArrayList.Add(txtRegionalHeadDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);

                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRegionalHeadCode);
                                        }
                                    }
                                    break;


                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtDepartmentCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfDepartmentID);
                                //            varControlArrayList.Add(txtDepartmentCode);
                                //            varControlArrayList.Add(txtDepartment);
                                //            //varControlArrayList.Add(cmbCurrency);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            if (hdfDepartmentID.Value == "")
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartment);
                                //            }
                                //        }
                                //    }
                                //    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtUserCode.ID.ToString())
                                        {
                                            string varMessage = string.Empty;
                                            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                                            varControlArrayList.Add(hdfUserID);
                                            varControlArrayList.Add(txtUserCode);
                                            varControlArrayList.Add(txtUserDescription);
                                            //varControlArrayList.Add(cmbCurrency);

                                            // BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfUserID.Value != "")
                                            {
                                                int varErrorNo = objWS_ProductionPlanning.PP_MEmployee_Validate(txtUserCode.Text, Convert.ToInt32(hdfUserID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUserID.Value), out varMessage);
                                                if (varMessage != "")
                                                {
                                                    ajxmngr.Alert(varMessage);
                                                    hdfUserID.Value = "";
                                                    txtUserCode.Text = "";
                                                    txtUserDescription.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                                                }
                                            }

                                            if (hdfUserID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserDescription);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDesignation.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDesignationID);
                                            varControlArrayList.Add(txtDesignation);
                                            varControlArrayList.Add(txtDesignationdescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfDesignationID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDesignation);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpActualConfirmationDate);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtEmployeetype.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeetypeID);
                                            varControlArrayList.Add(txtEmployeetype);
                                            varControlArrayList.Add(txtEmployeetypedescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfEmployeetypeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeetype);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpConfirmationDate);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtReasonForSeparation.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfReasonForSeparationID);
                                            varControlArrayList.Add(txtReasonForSeparation);
                                            varControlArrayList.Add(txtReasonForSeparationdescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfReasonForSeparationID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonForSeparation);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContactPerson);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation:
                                    {
                                        if (varSearchComponent[2].ToString() == txtLocationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfLocationID);
                                            varControlArrayList.Add(txtLocationCode);
                                            varControlArrayList.Add(txtLocation);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtLocationCode.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbShift);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLocationCode);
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
                                            if (txtGeneralLedgerAccountCode.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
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
                                            //varControlArrayList.Add(hdfOUCalendarStartingDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDesignation);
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

        protected void dtpDateOfSeparation_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            if (dtpDateOfSeparation.SelectedDate != null)
            {
                //rqfvSeparationReason.Enabled = true;
            }
        }

        private void ActivateRelatedButtons()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            string EmpnametoSendOtherPage = "";
            if (ViewState["FullName"] != null && !ViewState["FullName"].Equals("-1"))
            {
                var EmpName = (ViewState["FullName"]).ToString().Trim();
                 EmpnametoSendOtherPage = Regex.Replace(EmpName, "[^a-zA-Z0-9_]+", " ");
            }
            else
            {
                EmpnametoSendOtherPage = "";
            }
           

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkFamilyspecialdetail.Enabled = true;
                lnkbtnAddAdditionalInformation.Enabled = true;
                lnkIdentificationknownlanguagedetail.Enabled = true;
                lnkQualificationexperiencedetail.Enabled = true;
                lnkemployeereplacementdetail.Enabled = true;

                lnkbtnEmployeeConfiguration.Enabled = true;
                lnkbtnEmployeeLeaves.Enabled = true;
                lnkEmployeeRejoin.Enabled = true;
                lnkEmployeeShiftMapping.Enabled = true;

                lnkDepartmentMapping.Enabled = true;
                lnkEmployee_SalaryDetail.Enabled = true;
                lnkAssetInformation.Enabled = true;

                lnkbtnEmployeeIncentiveMapping.Enabled = true;

                string varUrl = "";

                short varSoftwareSubComponent = (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeIncrement;
                BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponent, ref varUrl);

                if (varUrl != "")
                {
                    lnkEmployee_Increment.Enabled = true;
                    lnkEmployee_Increment.Attributes.Add("OnClick", "Open_Employee_Increment('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                }
                else
                {
                    lnkEmployee_Increment.Enabled = false;
                    lnkEmployee_Increment.Attributes.Remove("OnClick");
                }

                varUrl = "";

                varSoftwareSubComponent = (short)BL_Common.Common.Enum_SoftwareSubComponent.hr_MEmployeePerformanceBonus;
                BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponent, ref varUrl);

                if (varUrl != "")
                {
                    lnkbtnPerformanceBonus.Enabled = true;
                    lnkbtnPerformanceBonus.Attributes.Add("OnClick", "Open_Employee_PerformanceBonus('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "','" + ViewState["PerformanceBonusAmout"] + "')");
                }
                else
                {
                    lnkbtnPerformanceBonus.Enabled = false;
                    lnkbtnPerformanceBonus.Attributes.Remove("OnClick");
                }


                lnkbtnEmployeeAccountRoleDefinition.Enabled = true;
                lnkEmployeeOrganizationUnit.Enabled = true;
                lnkbtnEmployeeDesignationMapping.Enabled = true;
                lnkEmployeeCostCenter.Enabled = true;
                lnkFamilyspecialdetail.Attributes.Add("OnClick", "Open_Employee_Family_SpDate('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                lnkbtnAddAdditionalInformation.Attributes.Add("OnClick", "Open_Common_AddAdditionalInformationUser('" + Convert.ToInt32(ViewState["EmployeeID"]) + "' ,'" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                lnkIdentificationknownlanguagedetail.Attributes.Add("OnClick", "Open_Employee_ID_Lang('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                lnkQualificationexperiencedetail.Attributes.Add("OnClick", "Open_Employee_Qual_Exp_Training('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                lnkemployeereplacementdetail.Attributes.Add("OnClick", "Open_Employee_Replacement('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                lnkbtnEmployeeConfiguration.Attributes.Add("OnClick", "pg_PP_MEmployee_Configuration('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                lnkbtnEmployeeIncentiveMapping.Attributes.Add("OnClick", "pg_PP_MEmployee_IncentiveMapping('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
              //  lnkbtnEmployeeLeaves.Attributes.Add("OnClick", "pg_PP_MEmployee_Leave('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + chkIsLeaveApplicable.Checked + "','" + ViewState["FullName"] + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");


                varUrl = "";

                varSoftwareSubComponent = (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeShiftMapping;
                BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponent, ref varUrl);

                if (varUrl != "")
                {
                    lnkEmployeeShiftMapping.Enabled = true;
                    lnkEmployeeShiftMapping.Attributes.Add("OnClick", "Open_Employee_ShiftMpping('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                }
                else
                {
                    lnkEmployeeShiftMapping.Enabled = false;
                }

                varUrl = "";
                varSoftwareSubComponent = (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_SalaryDetail;
                BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponent, ref varUrl);

                if (varUrl != "")
                {
                    //if (BL_Common.Form_Common_Method.Check_UserSalaryLimit(objLogin_Information.LoginUserID))
                    //{
                    var EmployeeSalary = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["GrossSalary"].ToString();
                    var Status = BL_Common.Form_Common_Method.Check_UserSalaryLimit(objLogin_Information.LoginUserID, objLogin_Information.LoginOrganizationUnitID, 0, Convert.ToInt32(hdfEmployeeID.Value), "", 0, 0, 0);
                    if (Status == "")
                    {
                        lnkEmployee_SalaryDetail.Enabled = true;
                        lnkEmployee_SalaryDetail.Attributes.Add("OnClick", "Open_Employee_SalaryDetail('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                    }
                    else
                    {
                        lnkEmployee_SalaryDetail.Enabled = false;
                        lnkEmployee_SalaryDetail.Attributes.Remove("OnClick");
                    }

                    //lnkEmployee_SalaryDetail.Attributes.Add("OnClick", "Open_Employee_SalaryDetail('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + ViewState["FullName"] + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "', '" + Status + "')");
                    //}
                    //else
                    //{
                    //    ajxmngr.Alert("No Right");
                    //}

                }
                else
                {
                    lnkEmployee_SalaryDetail.Enabled = false;
                    lnkEmployee_SalaryDetail.Attributes.Remove("OnClick");
                }

                //if (varUrl != "")
                //{
                //    lnkEmployee_SalaryDetail.Enabled = true;
                //    lnkEmployee_SalaryDetail.Attributes.Add("OnClick", "Open_Employee_SalaryDetail('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + ViewState["FullName"] + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                //}
                //else
                //{
                //    lnkEmployee_SalaryDetail.Enabled = false;
                //    lnkEmployee_SalaryDetail.Attributes.Remove("OnClick");
                //}


                int varModuleSoftwareSubComponentID = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee);
                lnkbtnUploadDocuments.Attributes.Add("OnClick", "Open_PP_TDocuments(" + Convert.ToInt32(ViewState["EmployeeID"]) + " ,'" + Server.UrlEncode(txtEmployeeCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(EmpnametoSendOtherPage.ToString()).Replace("'", "\\'") + "','" + varModuleSoftwareSubComponentID + "','" + Convert.ToString(Path.GetFileNameWithoutExtension(Page.AppRelativeVirtualPath)) + "','" + Convert.ToString(Guid.NewGuid()) + "')");


                varUrl = "";
                varSoftwareSubComponent = (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeOUMapping;
                BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponent, ref varUrl);

                if (varUrl != "")
                {
                    lnkEmployeeOrganizationUnit.Enabled = true;
                    lnkEmployeeOrganizationUnit.Attributes.Add("OnClick", "Open_Employee_OUMpping('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                }
                else
                {
                    lnkEmployeeOrganizationUnit.Enabled = false;
                    lnkEmployeeOrganizationUnit.Attributes.Remove("OnClick");
                }


                //for cost center
                varUrl = "";
                varSoftwareSubComponent = (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeCostCenterMapping;
                BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponent, ref varUrl);

                if (varUrl != "")
                {
                    lnkEmployeeCostCenter.Enabled = true;
                    lnkEmployeeCostCenter.Attributes.Add("OnClick", "Open_Employee_CostCenterMpping('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                }
                else
                {
                    lnkEmployeeCostCenter.Enabled = false;
                    lnkEmployeeCostCenter.Attributes.Remove("OnClick");
                }

                //cost center end



                varUrl = "";
                varSoftwareSubComponent = (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeDesignationMapping;
                BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponent, ref varUrl);

                if (varUrl != "")
                {
                    lnkbtnEmployeeDesignationMapping.Enabled = true;
                    lnkbtnEmployeeDesignationMapping.Attributes.Add("OnClick", "Open_Employee_DesignationMpping('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                }
                else
                {
                    lnkbtnEmployeeDesignationMapping.Enabled = false;
                    lnkbtnEmployeeDesignationMapping.Attributes.Remove("OnClick");
                }

                //varUrl = "";
                //varSoftwareSubComponent = (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeTransfer;
                //BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponent, ref varUrl);

                //if (Convert.ToString(ConfigurationManager.AppSettings["Company"]) == "Illusion")
                //{
                //    //lnkbtnEmpTransfer.Text = "Transfer from Illusion To Laxmi";
                //    lnkbtnEmpTransfer.Text = "Transfer from Illusion To Other Company";
                //}
                //else if (Convert.ToString(ConfigurationManager.AppSettings["Company"]) == "Laxmi")
                //{
                //    lnkbtnEmpTransfer.Text = "Transfer from Laxmi To Illusion";
                //}
                //if (varUrl != "")
                //{
                //bool IsDeactivate = false;
                
                
                    
                
                
                //}
                //else
                //{
                //    lnkbtnEmpTransfer.Enabled = false;
                //    lnkbtnEmpTransfer.Attributes.Remove("OnClick");
                //}

                varUrl = "";
                varSoftwareSubComponent = (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeRejoin;
                BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponent, ref varUrl);

                if (varUrl != "")
                {
                    lnkEmployeeRejoin.Enabled = true;
                    lnkEmployeeRejoin.Attributes.Add("OnClick", "Open_Employee_Rejoin('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                }
                else
                {
                    lnkEmployeeRejoin.Enabled = false;
                    lnkEmployeeRejoin.Attributes.Remove("OnClick");
                }


                varUrl = "";
                varSoftwareSubComponent = (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeDepartmentMapping;
                BL_Common.Form_Common_Method.Search_Auto_menuitem_url_Information(Session, ref varSoftwareSubComponent, ref varUrl);

                if (varUrl != "")
                {
                    lnkDepartmentMapping.Enabled = true;
                    lnkDepartmentMapping.Attributes.Add("OnClick", "Open_Employee_DepartmentMpping('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                }
                else
                {
                    lnkDepartmentMapping.Enabled = false;
                    lnkDepartmentMapping.Attributes.Remove("OnClick");
                }
                //if (chkIsDeactivate.Checked)
                //{
                //    lnkbtnEmpTransfer.Text = "Transfer from " + Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]) + " to other Company";
                //    lnkbtnEmpTransfer.Enabled = true;
                //    //ajxmngr.Alert("Deactivate employee cannot be transfer.");
                //    lnkbtnEmpTransfer.Attributes.Add("OnClick", "Open_EmployeeTransferAlert()");
                //}
                //else
                //{
                    lnkbtnEmpTransfer.Text = "Transfer from " + Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]) + " to other Company";
                    lnkbtnEmpTransfer.Enabled = true;
                    lnkbtnEmpTransfer.Attributes.Add("OnClick", "Open_EmployeeTransfer('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                //}



                lnkAssetInformation.Attributes.Add("OnClick", "Open_MEmployee_Assets_Information('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                //lnkEmployeeAttendance.Attributes.Add("OnClick", "Open_EmployeeAttendance('" + hdfEmployeeID.Value + "' ,'" + System.DateTime.Now.AddDays(-30) + "','" + System.DateTime.Now + "')");
                if (chkPurchasingGroupMember.Checked == true)
                {
                    lnkbtnAssignPurchGrpMember.Enabled = true;
                    lnkbtnAssignPurchGrpMember.Attributes.Add("OnClick", "Open_AssignEmployee_To_PurchasingGroup('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                }
            }
            else
            {
                lnkFamilyspecialdetail.Enabled = false;
                lnkbtnAddAdditionalInformation.Enabled = false;
                lnkIdentificationknownlanguagedetail.Enabled = false;
                lnkQualificationexperiencedetail.Enabled = false;
                lnkbtnEmployeeAccountRoleDefinition.Enabled = false;

                lnkFamilyspecialdetail.Attributes.Remove("OnClick");
                lnkbtnAddAdditionalInformation.Attributes.Remove("OnClick");
                lnkIdentificationknownlanguagedetail.Attributes.Remove("OnClick");
                lnkQualificationexperiencedetail.Attributes.Remove("OnClick");

                lnkbtnAssignPurchGrpMember.Enabled = false;
                lnkbtnAssignPurchGrpMember.Attributes.Remove("OnClick");
                lnkemployeereplacementdetail.Enabled = false;
                lnkemployeereplacementdetail.Attributes.Remove("OnClick");

                lnkbtnEmployeeConfiguration.Enabled = false;
                lnkbtnEmployeeConfiguration.Attributes.Remove("OnClick");

                lnkbtnEmployeeLeaves.Enabled = false;
                lnkbtnEmployeeLeaves.Attributes.Remove("OnClick");

                lnkbtnEmployeeIncentiveMapping.Enabled = false;
                lnkbtnEmployeeIncentiveMapping.Attributes.Remove("OnClick");

                lnkEmployeeRejoin.Enabled = false;
                lnkEmployeeRejoin.Attributes.Remove("OnClick");


                lnkEmployeeShiftMapping.Enabled = false;
                lnkEmployeeShiftMapping.Attributes.Remove("OnClick");

                lnkEmployee_SalaryDetail.Enabled = false;
                lnkEmployee_SalaryDetail.Attributes.Remove("OnClick");

                lnkAssetInformation.Enabled = false;
                lnkAssetInformation.Attributes.Remove("OnClick");

                lnkEmployee_Increment.Enabled = false;
                lnkEmployee_Increment.Attributes.Remove("OnClick");

                lnkbtnPerformanceBonus.Enabled = false;
                lnkbtnPerformanceBonus.Attributes.Remove("OnClick");

                lnkEmployeeOrganizationUnit.Enabled = false;
                lnkEmployeeOrganizationUnit.Attributes.Remove("OnClick");


                lnkEmployeeCostCenter.Enabled = false;
                lnkEmployeeCostCenter.Attributes.Remove("OnClick");

                lnkbtnEmployeeDesignationMapping.Enabled = false;
                lnkbtnEmployeeDesignationMapping.Attributes.Remove("OnClick");

                lnkDepartmentMapping.Enabled = false;
                lnkDepartmentMapping.Attributes.Remove("OnClick");

                //if (Convert.ToString(ConfigurationManager.AppSettings["Company"]) == "Illusion")
                //{
                //    lnkbtnEmpTransfer.Text = "Transfer from Illusion To Laxmi";
                //}
                //else if (Convert.ToString(ConfigurationManager.AppSettings["Company"]) == "Laxmi")
                //{
                //    lnkbtnEmpTransfer.Text = "Transfer from Laxmi To Illusion";
                //}
                lnkbtnEmpTransfer.Text = "Transfer from " + Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]) + "To Other Company";

                lnkbtnEmpTransfer.Enabled = false;
                lnkbtnEmpTransfer.Attributes.Remove("OnClick");
            }
        }

        //private void ActivateRelatedButtons()
        //{
        //    lnkFamilyspecialdetail.Attributes.Add("OnClick", "Open_Employee_Family_SpDate('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + txtEmployeeName.Text + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
        //    lnkIdentificationknownlanguagedetail.Attributes.Add("OnClick", "Open_Employee_ID_Lang('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + txtEmployeeName.Text + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
        //    lnkQualificationexperiencedetail.Attributes.Add("OnClick", "Open_Employee_Qual_Exp_Training('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + txtEmployeeName.Text + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
        //    //lnkAccedintdetail.Attributes.Add("OnClick", "Open_Employee_Qual_Exp_Training('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + txtEmployeeName.Text + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
        //    if (chkPurchasingGroupMember.Checked == true)
        //    {
        //        lnkbtnAssignPurchGrpMember.Attributes.Add("OnClick", "Open_AssignEmployee_To_PurchasingGroup('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + txtEmployeeName.Text + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
        //    }
        //}

        private void DeactivateRelatedButtons()
        {
            lnkFamilyspecialdetail.Attributes.Remove("OnClick");
            lnkbtnAddAdditionalInformation.Attributes.Remove("OnClick");
            lnkIdentificationknownlanguagedetail.Attributes.Remove("OnClick");
            lnkQualificationexperiencedetail.Attributes.Remove("OnClick");
            lnkbtnUploadDocuments.Attributes.Remove("Onclick");
            //lnkAccedintdetail.Attributes.Remove("OnClick");
            if (chkPurchasingGroupMember.Checked == false)
            {
                lnkbtnAssignPurchGrpMember.Attributes.Remove("OnClick");
            }
        }

        protected void fuBtnEmployeeImage_DataBinding(object sender, EventArgs e)
        {

            //foreach (Telerik.Web.UI.UploadedFile VarUploadedFile in RadUpload1.UploadedFiles)
            //{
            //    if (VarUploadedFile.ContentLength > 0)
            //    {
            //        Session["Employee_Image"] = (RadUpload1.UploadedFiles[0].ContentLength);
            //        rbiShowImage.DataValue = Session["Employee_Image"] as byte[];
            //        int var = RadUpload1.UploadedFiles.Count;

            //        // rbiShowImage.DataValue = RadUpload1.UploadedFiles[0].    

            //    }

            //}


            //if (fuBtnEmployeeImage.HasFile == true)
            //{
            //    rbiShowImage.DataValue = fuBtnEmployeeImage.FileBytes;
            //    rbiShowImage.SavedImageName = fuBtnEmployeeImage.FileName;
            //    rbiShowImage.AlternateText = fuBtnEmployeeImage.FileName;

            //    Session["Employee_Image"] = rbiShowImage.DataValue;
            //    rbiShowImage.DataBind();
            //    rbiShowImage.Visible = true;

            //}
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
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["HR_memployee_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["EmployeeID"] = 0;
                    ViewState["DepartmentID"] = 0;
                    ViewState["GroupID"] = 0;


                    ViewState["Update_Employee_Image"] = false;
                    Session["Employee_Image"] = null;
                    ViewState["Address_Class_ID"] = "";
                    ViewState["Address_Class_Code"] = "";
                    ViewState["Address_Class_Description"] = "";
                    ViewState["PerformanceBonusAmout"] = 0;
                    ViewState["Contact_Class_ID"] = "";
                    ViewState["Contact_Class_Code"] = "";
                    ViewState["Contact_Class_Description"] = "";

                    ViewState["Edit_Address_GridRow"] = true;
                    ViewState["CheckForUpdate_Address"] = false;
                    ViewState["Set_Address_Grid_ControlWise_Information"] = false;

                    ViewState["CheckForUpdate_Contact"] = false;
                    ViewState["Edit_Contact_GridRow"] = true;
                    ViewState["Set_Contact_Grid_ControlWise_Information"] = false;

                    ViewState["DepartmentDetail_Edit_Row"] = true;
                    ViewState["EmployeeGroupDetail_Edit_Row"] = true;
                    ViewState["DepartmentSelected"] = false;
                    ViewState["GroupSelected"] = false;
                    dtpDateOfSeparation.Enabled = false;
                    txtReasonForSeparation.ReadOnly = true;
                    imgbtnReasonForSeparation.Enabled = false;
                    ViewState["AutomaticNumberingSystem"] = false;
                    Fill_Combo();
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    set_Link_Button_Information();
                    ActivateRelatedButtons();
                    cmbState.SelectedValue = "1";
                    cmbState_SelectedIndexChanged(null, null);
                    cmbWorkState.SelectedValue = "1";
                    cmbWorkState_SelectedIndexChanged(null, null);
                    cmbDepartment_SelectedIndexChanged(null, null);
                    //cmbCategory_SelectedIndexChanged(null, null);
                    cmb_PermState.SelectedValue = "1";
                    cmbStatePerm_SelectedIndexChanged(null, null);
                    cmbnationality.SelectedValue = "1";

                    //cmbSubCategory.SelectedValue = "0";
                    //cmbSubCategory1.SelectedValue = "0";

                    cmbShift.SelectedValue = "0";
                    Set_Default_Value_In_Controls();

                    Set_Grid_Value_From_DataSet(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["DepartmentID"]), Convert.ToInt32(ViewState["GroupID"]));
                    lnkbtnAssignPurchGrpMember.Attributes.Add("OnClick", "Open_AssignEmployee_To_PurchasingGroup('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + txtEmployeeName.Text + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "')");
                    //lnkFamilyspecialdetail.Attributes.Add("OnClick", "Open_Employee_Family_SpDate('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + txtEmployeeName.Text + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + ")");


                    Set_Grid_Value_From_DataSet_For_ClassInformation();
                    Set_Operation_Button();

                    if (objLogin_Information.MultiLanguageSupported == false || (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID))
                    {
                        grdAddressInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                        grdContactInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                        grdAddressInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = true;
                        grdContactInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = true;
                    }

                    //if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    //{
                    //    if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                    //    {
                    //        ViewState["AutomaticNumberingSystem"] = true;
                    //        rqfvEmployeeCode.Enabled = false;
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeName);
                    //    }
                    //    else
                    //    {
                    //        ajxmngr.Alert("Manual numbering system is not allowed on this page");
                    //        pnlOperationButton.Visible = false;
                    //        ViewState["AutomaticNumberingSystem"] = false;
                    //        rqfvEmployeeCode.Enabled = true;
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    //    }
                    //}

                    cmbNumberingType_SelectedIndexChanged(null, null);

                    ActiveReletedButtons();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);

                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void ActiveReletedButtons()
        {
            btnUpload.Attributes.Add("onclick", "Open_ImageDetailWindow(" + 0 + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + ")");
        }

        #region Saving validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SavingValidation()
        {
            try
            {
                if (Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.All) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (cmbNumberingType.SelectedValue == "" || cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert("Please Select Numbering Type");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual) && txtEmployeeCode.Text == "")
                {
                    ajxmngr.Alert("Please Provice Code");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["HR_MEmployee_Detail"] as DataSet).Tables[0], pconst_grdDepartment_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDepartment);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((dtpDateOfSeparation.SelectedDate != null) && (dtpDateOfJoin.SelectedDate != null) && (dtpDateOfSeparation.SelectedDate <= dtpDateOfJoin.SelectedDate))
                {
                    ajxmngr.Alert((ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDateOfSeparation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((dtpDateOfBirth.SelectedDate != null) && (dtpDateOfJoin.SelectedDate != null) && (dtpDateOfBirth.SelectedDate >= dtpDateOfJoin.SelectedDate))
                {
                    ajxmngr.Alert((ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDateOfJoin);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((Convert.ToInt16(txtProbationPeriodUnit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtProbationPeriodUnit.Text)) == 0 && cmbDurationTypeID.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProbationPeriodUnit);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((Convert.ToInt16(txtProbationPeriodUnit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtProbationPeriodUnit.Text)) != 0 && cmbDurationTypeID.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDurationTypeID);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtProbationPeriodUnit.Text == "" && cmbDurationTypeID.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProbationPeriodUnit);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (chkAllowSystemLoginAsUser.Checked && txtUserCode.Text == "")
                {
                    ajxmngr.Alert((ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if ((dtpDateOfSeparation.SelectedDate != null) && (txtReasonForSeparation.Text == ""))
                //{
                //    ajxmngr.Alert((ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonForSeparation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if ((txtReasonForSeparation.Text != "") && (dtpDateOfSeparation.SelectedDate == null))
                //{
                //    ajxmngr.Alert((ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDateOfSeparation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (txtEmployeeCode.Text != "" && txtEmployeeCode.Text == txtRptngMangEMPCode.Text)
                {
                    ajxmngr.Alert("Employee and reporting manager cannot be same");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRptngMangEMPCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (txtEmployeeCode.Text != "" && txtEmployeeCode.Text == txtIsHRManagerCode.Text)
                {
                    ajxmngr.Alert("Employee and HR manager cannot be same.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIsHRManagerCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((chkIsLeft.Checked == true) && (dtpDateOfSeparation.SelectedDate == null))
                {
                    ajxmngr.Alert("Please Select Left Date.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDateOfSeparation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((chkIsLeft.Checked == true) && (txtReasonForSeparation.Text == ""))
                {
                    ajxmngr.Alert("Please Provide Left Reason.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonForSeparation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((chkAttendanceBasedonShift.Checked == true && Convert.ToBoolean(cmbShift.SelectedValue == "" || cmbShift.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)))
                {
                    ajxmngr.Alert("Please Provide Shift.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbShift);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((bool)ViewState["ScreenInEditMode"] != true)
                {
                    if (cmbAdvanceACGroup.SelectedValue == "0")
                    {
                        ajxmngr.Alert("Please Select Advance A/C Group");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAdvanceACGroup);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (cmbLoanACGroup.SelectedValue == "0")
                    {
                        ajxmngr.Alert("Please Select Loan A/C Group");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLoanACGroup);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if ((bool)ViewState["ScreenInEditMode"] != true)
                {
                    if (cmbYear.SelectedValue == "-1" && cmbMonths.SelectedValue == "-1")
                    {
                        ajxmngr.Alert("Please Select Year or Months");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbYear);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (cmbYear.SelectedValue == "0" && cmbMonths.SelectedValue == "-1")
                    {
                        ajxmngr.Alert("Please Select Year or Months");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbYear);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (cmbYear.SelectedValue == "-1" && cmbMonths.SelectedValue == "0")
                    {
                        ajxmngr.Alert("Please Select Year or Months");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbYear);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (txtActivityInterest.Text == "")
                    {
                        ajxmngr.Alert("Please Provide Activity and Interest");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtActivityInterest);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (txtBrief.Text == "")
                    {
                        ajxmngr.Alert("Please Provide Briefs");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBrief);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (chkPerformanceBonusApplicable.Checked)
                    {
                        if (Convert.ToInt32(txtPerformanceBonusAmt.Text == "" ? "0" : txtPerformanceBonusAmt.Text) == 0)
                        {
                            ajxmngr.Alert("Please Provide Performance Bonus Rate ( Per Month ).");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPerformanceBonusAmt);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            string varEmployeeCode;
            int varEmployeeID = 0;
            int varError_Number = 0;
            byte varAtharcardValue = Convert.ToByte(rblistAadhar.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : rblistAadhar.SelectedValue);

            if (Page.IsValid)
            {
                if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                {
                    string[] varResponse = hdfSoftwareSubComponentID.Value.Split(',');
                    if (varResponse[1] == "" ? false : Convert.ToBoolean(varResponse[1]) == true)
                    {
                        txtEmployeeCode.Text = ViewState["Code"].ToString();
                        hdfEmployeeID.Value = ViewState["EmployeeID"].ToString();
                        ViewState["Search_From_TextChange"] = true;
                        btnSearch_Click(sender, e);
                        //ViewState["ScreenInEditMode"] = true;
                        //set_Link_Button_Information();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["Code"].ToString();
                    }
                    else
                    {
                        Clear_Page_Control();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["Code"].ToString();
                    }
                    ViewState["ConfirmationPostBack"] = false;
                    hdfSoftwareSubComponentID.Value = "";
                }
                else
                {
                    if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Update_Into_Detail_DataSet_EmployeeGroup() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        && (ViewState["HR_MEmployee_Detail"] != null) && (ViewState["PP_MEmployeeGroup_Detail"] != null))
                    {
                        if (SavingValidation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                            try
                            {

                                EmployeeOtherInfo EmployeeOtherInfo = new EmployeeOtherInfo();
                                EmployeeOtherInfo.MiddelName = txtMiddleName.Text.Trim();
                                EmployeeOtherInfo.LastName = txtLastName.Text.Trim();
                                EmployeeOtherInfo.Address1 = txtPresentAddress1.Text.Trim();
                                EmployeeOtherInfo.Address2 = txtPresentAddress2.Text.Trim();
                                EmployeeOtherInfo.City = Convert.ToInt32(cmbCity.SelectedValue);
                                EmployeeOtherInfo.CityCode = null;
                                EmployeeOtherInfo.Pincode = (txtPinCode.Text);

                                EmployeeOtherInfo.Parm_Address1 = txtPerm_Address1.Text.Trim();
                                EmployeeOtherInfo.Parm_Address2 = txtPerm_Address2.Text.Trim();
                                EmployeeOtherInfo.Parm_StateID = Convert.ToInt32(cmb_PermState.SelectedValue == "" ? "0" : cmb_PermState.SelectedValue);
                                EmployeeOtherInfo.Parm_StateCode = null;
                                EmployeeOtherInfo.Parm_CityID = Convert.ToInt32(cmbPerm_City.SelectedValue == "" ? "0" : cmbPerm_City.SelectedValue);
                                EmployeeOtherInfo.Parm_CityCode = null;
                                EmployeeOtherInfo.Parm_Pincode = (txtPerm_PinCode.Text);

                                EmployeeOtherInfo.MobileNo1 = Convert.ToString(txtMobileNo1.Text.Trim());
                                EmployeeOtherInfo.MobileNo2 = Convert.ToString(txtMobileNo2.Text.Trim());
                                EmployeeOtherInfo.LandlineNumber = Convert.ToString(txtLandlineNumber.Text.Trim());
                                EmployeeOtherInfo.ConsiderForSalary = chkconsiderforsalary.Checked;
                                EmployeeOtherInfo.NumberingsystemDetailID = Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue);
                                EmployeeOtherInfo.IsTransfer = false;
                                EmployeeOtherInfo.IsTransferred = false;
                                EmployeeOtherInfo.Applicable_For = Convert.ToString(cmbExtraWorkApplicablefor.SelectedItem.Text.Trim());
                                EmployeeOtherInfo.CategoryID = Convert.ToInt32(cmbCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCategory.SelectedValue);
                                EmployeeOtherInfo.IsHRManager = chkIsHRManager.Checked;
                                EmployeeOtherInfo.IsHRManagerID = Convert.ToInt32(hdfIsHRManagerID.Value == "" ? "0" : hdfIsHRManagerID.Value);
                                EmployeeOtherInfo.Year = Convert.ToInt32(cmbYear.SelectedValue == "" ? "0" : cmbYear.SelectedValue);
                                EmployeeOtherInfo.Months = Convert.ToInt32(cmbMonths.SelectedValue == "" ? "0" : cmbMonths.SelectedValue);
                                EmployeeOtherInfo.ActivityInterest = Convert.ToString(txtActivityInterest.Text == "" ? "0" : txtActivityInterest.Text);
                                EmployeeOtherInfo.Brief = Convert.ToString(txtBrief.Text == "" ? "0" : txtBrief.Text);
                                EmployeeOtherInfo.WorkStateID = Convert.ToInt32(cmbWorkState.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbWorkState.SelectedValue);
                                EmployeeOtherInfo.WorkCityID = Convert.ToInt32(cmbWorkCity.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbWorkCity.SelectedValue);
                                EmployeeOtherInfo.PerformanceBonusApplicable = chkPerformanceBonusApplicable.Checked;
                                EmployeeOtherInfo.SubcategoryID = Convert.ToInt32(cmbSubCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSubCategory.SelectedValue);
                                EmployeeOtherInfo.QualificationID = Convert.ToInt32(cmbQualification.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbQualification.SelectedValue);
                                EmployeeOtherInfo.HasRejoin = chkHasRejoin.Checked;
                                EmployeeOtherInfo.IsTargetBased = chkIsTargetBased.Checked;
                                EmployeeOtherInfo.AadhaarCard_Name = txtAadhaarCardName.Text.Trim();
                                EmployeeOtherInfo.ProcessID = Convert.ToInt32(cmbCurrentProcess.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrentProcess.SelectedValue);
                                EmployeeOtherInfo.Subcategory1ID = Convert.ToInt32(cmbSubCategory1.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSubCategory1.SelectedValue);
                                EmployeeOtherInfo.DiwaliBonusApplicable = chkDiwaliBonusApplicable.Checked;
                                EmployeeOtherInfo.IsLeaveApplicable = chkIsLeaveApplicable.Checked;
                                EmployeeOtherInfo.LeaveEncashmentApplicable = chkLeaveEncashmentApplicable.Checked;
                                EmployeeOtherInfo.RegionalHeadID = Convert.ToInt32(hdfRegionalHeadID.Value == "" ? "0" : hdfRegionalHeadID.Value);
                                EmployeeOtherInfo.TransferFrom = null;
                                EmployeeOtherInfo.IsTransferFlag = false;
                                EmployeeOtherInfo.Qualification = null;

                                if ((bool)ViewState["ScreenInEditMode"] == false)
                                {
                                    EmployeeOtherInfo.PerformanceBonusAmt = Convert.ToInt32(txtPerformanceBonusAmt.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPerformanceBonusAmt.Text);
                                }

                                //$$$ If Screen is in edit mode then update record
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                                    //*** Screen wise changes for parameters
                                    varError_Number = objWS_ProductionPlanning.PP_MEmployee_Update(
                                    BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee,
                                    objLogin_Information.LoginLanguageID,
                                    objLogin_Information.LoginReferenceID,
                                    Convert.ToInt32((Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString()),
                                    txtEmployeeCode.Text.Trim(),
                                    txtEmployeeName.Text.Trim(),
                                    chkHandlesDeliveryResponsibility.Checked,
                                    Convert.ToByte(cmbGender.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGender.SelectedValue),
                                    Convert.ToDateTime(dtpDateOfBirth.SelectedDate == null ? objLogin_Information.NullDate : dtpDateOfBirth.SelectedDate),
                                    Convert.ToByte(cmbMaritalStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMaritalStatus.SelectedValue),
                                    Convert.ToByte(cmbnationality.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbnationality.SelectedValue),
                                    Convert.ToByte(cmbReligion.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReligion.SelectedValue),

                                    Convert.ToDateTime(dtpDateOfJoin.SelectedDate == null ? objLogin_Information.NullDate : dtpDateOfJoin.SelectedDate),
                                    txtRefEntryNumber.Text.Trim(),
                                    Convert.ToByte(txtProbationPeriodUnit.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtProbationPeriodUnit.Text.Trim()), Convert.ToByte(cmbDurationTypeID.SelectedValue),
                                    //Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                    Convert.ToInt32(hdfEmployeetypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeetypeID.Value),
                                    Convert.ToDateTime(dtpConfirmationDate.SelectedDate == null ? objLogin_Information.NullDate : dtpConfirmationDate.SelectedDate),
                                    Convert.ToInt32(hdfDesignationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDesignationID.Value),
                                    Convert.ToDateTime(dtpActualConfirmationDate.SelectedDate == null ? objLogin_Information.NullDate : dtpActualConfirmationDate.SelectedDate),
                                    txtOfficialemailid.Text.Trim(),
                                    txtPersonalemailid.Text.Trim(),
                                    chkAllowSystemLoginAsUser.Checked,
                                    chkPurchasingGroupMember.Checked,
                                    Convert.ToInt32(hdfUserID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUserID.Value),
                                    Convert.ToDateTime(dtpDateOfSeparation.SelectedDate == null ? objLogin_Information.NullDate : dtpDateOfSeparation.SelectedDate),
                                    Convert.ToInt32(hdfReasonForSeparationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonForSeparationID.Value),
                                    objLogin_Information.LoginUserID,
                                    Session["ScanImage"] as byte[],
                                    (bool)ViewState["AutomaticNumberingSystem"],
                                     Convert.ToInt32(cmbShift.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbShift.SelectedValue),
                                      //Convert.ToInt32(hdfLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfLocationID.Value),
                                      Convert.ToInt32(cmbProcessLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbProcessLocation.SelectedValue),

                                    Convert.ToInt32(txtAirticketCode.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAirticketCode.Text.Trim()),
                                    Convert.ToInt32(cmbbonustype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbbonustype.SelectedValue),
                                    Convert.ToDecimal(txtbonus.Text.ToString().Trim()),
                                    //Convert.ToDecimal(txtbonus.Text),
                                    //Convert.ToDecimal(txtbonus.Text==""?BL_Common.Common.Const_Zero_Value_In_String_DataType : txtbonus.Text),
                                    Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value),
                                    Convert.ToDateTime(txtVacationStartDate.Text.Trim() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(txtVacationStartDate.Text.Trim())),
                                    Convert.ToDateTime(dtpVacationReentryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpVacationReentryDate.SelectedDate.ToString())),
                                     chkEmployeeIsManager.Checked,
                                    chkEmployeeIsPartner.Checked,
                                    Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value),
                                    Convert.ToByte(txtAgreementfor.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAgreementfor.Text.Trim()),
                                    Convert.ToInt32(hdfEOSCalTemplateID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEOSCalTemplateID.Value),
                                    Convert.ToByte(cmbBloodGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBloodGroup.SelectedValue),
                                    chkTicketMoneyApllicable.Checked,
                                    chkSalaryDoesNotDependOnAttendance.Checked,
                                    chkRaiseEmployeeDocumentExpiryAlert.Checked,

                                    Convert.ToString(txtContactPerson.Text.Trim()),
                                    Convert.ToString(txtContactNo.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtContactNo.Text.ToString().Trim()),
                                    Convert.ToInt32(hdfRelationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRelationID.Value),
                                    Convert.ToInt32(txtVacationAllowAfterDays1.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtVacationAllowAfterDays1.Text.Trim()),
                                    Convert.ToInt32(txtVacationAllowAfterDays2.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtVacationAllowAfterDays2.Text.Trim()),
                                    Convert.ToInt32(txtVacationAllowAfterDays3.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtVacationAllowAfterDays3.Text.Trim()),
                                    Convert.ToInt32(txtVacationAllowAfterDays4.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtVacationAllowAfterDays4.Text.Trim()),
                                    Convert.ToInt32(txtTotalServiceDays1.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalServiceDays1.Text.Trim()),
                                    Convert.ToInt32(txtTotalServiceDays2.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalServiceDays2.Text.Trim()),
                                    Convert.ToInt32(txtTotalServiceDays3.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalServiceDays3.Text.Trim()),
                                    Convert.ToInt32(txtTotalServiceDays4.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalServiceDays4.Text.Trim()),
                                    Convert.ToInt32(txtTotalServiceDays4.Text.Trim() == "" ? 0 : 3),
                                    Convert.ToByte(cmbEmployeetype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbEmployeetype.SelectedValue),
                                    chkAuthorizeRedoProcess.Checked,

                                    chkAuthorizeRequery.Checked,
                                    Convert.ToString(txtPFno.Text.Trim()),
                                    Convert.ToString(txtUANno.Text.Trim()),
                                    Convert.ToInt32(cmblocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmblocation.SelectedValue),
                                    //Convert.ToInt32(txtGrossSalary.Text.Trim()),
                                    0,
                                    Convert.ToByte(cmbSalaryType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSalaryType.SelectedValue),
                                    Convert.ToDateTime(dtpEmployeeWorkinghr.SelectedDate.ToString().Trim()),
                                    Convert.ToString(cmbBank.Text.Trim()),
                                    Convert.ToString(txtAccountNo.Text.Trim()),
                                    Convert.ToByte(cmbSalaryBaseOn.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSalaryBaseOn.SelectedValue),
                                    Convert.ToString(txtPANno.Text.Trim()),
                                    Convert.ToString(txtESICno.Text.Trim()),

                                    Convert.ToDateTime(dtpBankAccActDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpBankAccActDate.SelectedDate.ToString())),
                                    Convert.ToByte(cmbHolidayMaster.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbHolidayMaster.SelectedValue),
                                    chkISReportMang.Checked, Convert.ToInt16(hdfRptngMangEMPID.Value == "" ? "0" : hdfRptngMangEMPID.Value), chkISPhysicallydisable.Checked, Convert.ToInt32(cmbDepartment.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDepartment.SelectedValue),
                                    (ViewState["HR_MEmployee_Detail"] as DataSet),

                                    (DataSet)ViewState["HR_MEmployee_InfoType_DataSet"],
                                    (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)] as DataSet),
                                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)] as DataSet).Copy()),
                                    (ViewState["PP_MEmployeeGroup_Detail"] as DataSet), chkIsLeft.Checked,
                                    Convert.ToInt32(cmbState.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbState.SelectedValue),
                                    txtAdharcardno.Text.Trim(),
                                    txtIFSCcode.Text.Trim(),
                                    Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value),
                                    ChkOptforPF.Checked,
                                    ChkOptforESIC.Checked, chkSmeAsCurrAdd.Checked, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                    chkIsDeactivate.Checked,
                                    chkAttendanceBasedonShift.Checked,
                                    Convert.ToString(ViewState["PhysicalFilePath"]),
                                    Convert.ToString(ViewState["VirtualPath"]),
                                    Convert.ToString(ViewState["PhysicalFilePath_Other"]),
                                    Convert.ToString(ViewState["VirtualPath_Other"]),
                                    ChkTDSApplicable.Checked,
                                    varAtharcardValue, EmployeeOtherInfo
                                    , (txtMiddleName.Text == "" ? "" : txtMiddleName.Text.Trim()), (txtLastName.Text == "" ? "" : txtLastName.Text.Trim()),null,null
                                    );

                                    //$$$ If update into database is sucessful
                                    if (varError_Number == 0)
                                    {
                                        //$$$ If insert into dataset is sucessful
                                        if (Update_Into_DataSet() == true)
                                        {
                                            ViewState["Set_Address_Grid_ControlWise_Information"] = true;
                                            ViewState["Set_Contact_Grid_ControlWise_Information"] = true;
                                            Set_Control_Value_From_DataSet();
                                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                            ViewState["Update_Employee_Image"] = false;
                                        }
                                        //$$$ If update into dataset is not sucessful
                                        else
                                        {
                                            Clear_Page_Control();
                                            Set_Operation_Button();

                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                        }
                                    }
                                    //$$$ If update into database is not sucessful
                                    else
                                    {
                                        //$$$ If Unique Key Violation 
                                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);

                                        }
                                        //$$$ If Other than Unique Key Violation 
                                        else
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                        }
                                    }
                                }

                                //$$$ If Screen is in insert mode then insert record
                                else
                                {

                                    //*** Screen wise changes for parameters
                                    varError_Number = objWS_ProductionPlanning.PP_MEmployee_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee,
                                                objLogin_Information.LoginLanguageID,
                                                objLogin_Information.LoginReferenceID,
                                                txtEmployeeCode.Text.Trim(),
                                                txtEmployeeName.Text.Trim(), chkHandlesDeliveryResponsibility.Checked,
                                                Convert.ToByte(cmbGender.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGender.SelectedValue),
                                                Convert.ToDateTime(dtpDateOfBirth.SelectedDate == null ? objLogin_Information.NullDate : dtpDateOfBirth.SelectedDate),
                                                Convert.ToByte(cmbMaritalStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMaritalStatus.SelectedValue),
                                                Convert.ToByte(cmbnationality.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbnationality.SelectedValue),
                                                Convert.ToByte(cmbReligion.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReligion.SelectedValue),
                                                Convert.ToDateTime(dtpDateOfJoin.SelectedDate == null ? objLogin_Information.NullDate : dtpDateOfJoin.SelectedDate),
                                                txtRefEntryNumber.Text.Trim(), Convert.ToByte(txtProbationPeriodUnit.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtProbationPeriodUnit.Text.Trim()), Convert.ToByte(cmbDurationTypeID.SelectedValue),
                                                //Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                                Convert.ToInt32(hdfEmployeetypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeetypeID.Value),
                                                Convert.ToDateTime(dtpConfirmationDate.SelectedDate == null ? objLogin_Information.NullDate : dtpConfirmationDate.SelectedDate),
                                                Convert.ToInt32(hdfDesignationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDesignationID.Value),
                                                Convert.ToDateTime(dtpActualConfirmationDate.SelectedDate == null ? objLogin_Information.NullDate : dtpActualConfirmationDate.SelectedDate),
                                                txtOfficialemailid.Text.Trim(),
                                                txtPersonalemailid.Text.Trim(),
                                                chkPurchasingGroupMember.Checked,
                                                chkAllowSystemLoginAsUser.Checked,
                                                Convert.ToInt32(hdfUserID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUserID.Value),
                                                Convert.ToDateTime(dtpDateOfSeparation.SelectedDate == null ? objLogin_Information.NullDate : dtpDateOfSeparation.SelectedDate),
                                                Convert.ToInt32(hdfReasonForSeparationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonForSeparationID.Value),
                                                objLogin_Information.LoginUserID,
                                                objLogin_Information.LoginUserID,
                                                Session["ScanImage"] as byte[],
                                                (bool)ViewState["AutomaticNumberingSystem"],
                                                 Convert.ToInt32(cmbShift.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbShift.SelectedValue),
                                                 //Convert.ToInt32(hdfLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfLocationID.Value),
                                                 Convert.ToInt32(cmbProcessLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbProcessLocation.SelectedValue),
                                    //---New Added--//
                                    Convert.ToInt32(txtAirticketCode.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAirticketCode.Text.Trim()),
                                                 Convert.ToInt32(cmbbonustype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbbonustype.SelectedValue),
                                                 Convert.ToInt32(txtbonus.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtbonus.Text.Trim()),
                                                 Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value),
                                                 Convert.ToDateTime(txtVacationStartDate.Text.Trim() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(txtVacationStartDate.Text.Trim())),
                                                 Convert.ToDateTime(dtpVacationReentryDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpVacationReentryDate.SelectedDate.ToString())),
                                                 chkEmployeeIsManager.Checked,
                                                 chkEmployeeIsPartner.Checked,
                                                 Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value),
                                                 Convert.ToByte(txtAgreementfor.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAgreementfor.Text),
                                                 Convert.ToInt32(hdfEOSCalTemplateID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEOSCalTemplateID.Value),
                                                 Convert.ToByte(cmbBloodGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBloodGroup.SelectedValue),
                                                 chkTicketMoneyApllicable.Checked,
                                                 chkSalaryDoesNotDependOnAttendance.Checked,
                                                 chkRaiseEmployeeDocumentExpiryAlert.Checked,
                                                 Convert.ToString(txtContactPerson.Text.Trim()),
                                                 Convert.ToString(txtContactNo.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtContactNo.Text.Trim()),
                                                 Convert.ToInt32(hdfRelationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRelationID.Value),
                                                 Convert.ToInt32(txtVacationAllowAfterDays1.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtVacationAllowAfterDays1.Text.Trim()),
                                                 Convert.ToInt32(txtVacationAllowAfterDays2.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtVacationAllowAfterDays2.Text.Trim()),
                                                 Convert.ToInt32(txtVacationAllowAfterDays3.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtVacationAllowAfterDays3.Text.Trim()),
                                                 Convert.ToInt32(txtVacationAllowAfterDays4.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtVacationAllowAfterDays4.Text.Trim()),
                                                 Convert.ToInt32(txtTotalServiceDays1.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalServiceDays1.Text.Trim()),
                                                 Convert.ToInt32(txtTotalServiceDays2.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalServiceDays2.Text.Trim()),
                                                 Convert.ToInt32(txtTotalServiceDays3.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalServiceDays3.Text.Trim()),
                                                 Convert.ToInt32(txtTotalServiceDays4.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTotalServiceDays4.Text.Trim()),
                                                 Convert.ToInt32(txtTotalServiceDays4.Text == "" ? 0 : 3),
                                                 Convert.ToByte(cmbEmployeetype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbEmployeetype.SelectedValue),
                                                 //--New Added--//
                                                 chkAuthorizeRedoProcess.Checked,
                                                 chkAuthorizeRequery.Checked,// "", "",0,0,0,objLogin_Information.NullDate,"","",0,
                                                 Convert.ToString(txtPFno.Text.Trim()), Convert.ToString(txtUANno.Text.Trim()), Convert.ToByte(cmblocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmblocation.SelectedValue),
                                                 Convert.ToInt32(txtGrossSalary.Text.Trim()), Convert.ToByte(cmbSalaryType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSalaryType.SelectedValue),
                                                 Convert.ToDateTime(dtpEmployeeWorkinghr.SelectedDate.ToString()),
                                                 Convert.ToString(cmbBank.Text == "" ? "" : cmbBank.Text.Trim()),
                                                 Convert.ToString(txtAccountNo.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAccountNo.Text.Trim()),
                                                 Convert.ToByte(cmbSalaryBaseOn.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSalaryBaseOn.SelectedValue),
                                                 Convert.ToString(txtPANno.Text.Trim()), Convert.ToString(txtESICno.Text.Trim()), Convert.ToDateTime(dtpBankAccActDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpBankAccActDate.SelectedDate.ToString())),
                                                 Convert.ToByte(cmbHolidayMaster.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbHolidayMaster.SelectedValue),
                                                 chkISReportMang.Checked, Convert.ToInt16(hdfRptngMangEMPID.Value == "" ? "0" : hdfRptngMangEMPID.Value), chkISPhysicallydisable.Checked, Convert.ToInt32(cmbDepartment.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDepartment.SelectedValue),
                                                 (ViewState["HR_MEmployee_Detail"] as DataSet), (DataSet)ViewState["HR_MEmployee_InfoType_DataSet"],
                                                 (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)] as DataSet),
                                                 ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)] as DataSet).Copy()),
                                                 (ViewState["PP_MEmployeeGroup_Detail"] as DataSet), out varEmployeeCode, out varEmployeeID, chkIsLeft.Checked,
                                                 Convert.ToInt32(cmbState.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbState.SelectedValue),
                                                 txtAdharcardno.Text.Trim(), txtIFSCcode.Text.Trim(), Convert.ToInt32(hdfGeneralLedgerAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGeneralLedgerAccountID.Value),
                                                 ChkOptforPF.Checked, ChkOptforESIC.Checked, chkSmeAsCurrAdd.Checked, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                                 chkAttendanceBasedonShift.Checked, ChkTDSApplicable.Checked, varAtharcardValue, Convert.ToInt32(cmbAdvanceACGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAdvanceACGroup.SelectedValue),
                                                 Convert.ToInt32(cmbLoanACGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLoanACGroup.SelectedValue), objLogin_Information.LoginCompanyChartOfAccountID, objLogin_Information.LoginCompanyID, objLogin_Information.LocalCurrencyID,
                                                 EmployeeOtherInfo, false, (txtMiddleName.Text == "" ? "" : txtMiddleName.Text.Trim()), (txtLastName.Text == "" ? "" : txtLastName.Text.Trim()),null,null);

                                    //$$$ If insert into database is sucessful
                                    if (varError_Number == 0)
                                    {
                                        if (varError_Number == 0)
                                        {
                                            hdfEmployeeID.Value = varEmployeeID.ToString();
                                            ViewState["Code"] = varEmployeeCode;
                                            ViewState["EmployeeID"] = varEmployeeID;
                                            BL_Common.Error_Message.ShowConfirm((ViewState["HR_memployee_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString(), btnSave.ID, hdfSoftwareSubComponentID.ID);
                                            ViewState["ConfirmationPostBack"] = true;
                                            return;
                                        }

                                    }
                                    //$$$ If insert into database is not sucessful
                                    else
                                    {
                                        //$$$ If Unique Key Violation 
                                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                        }
                                        //$$$ If Other than Unique Key Violation 
                                        else
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                //$$$ If Screen is in edit mode
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    ajxmngr.Alert(ex.Message);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                }
                                //$$$ If Screen is in insert mode
                                else
                                {
                                    ajxmngr.Alert(ex.Message);
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                }
                            }
                            finally
                            {
                                objWS_ProductionPlanning = null;
                            }
                        }
                    }
                }
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_MEmployee_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee,
                        objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID,
                        0,
                        txtEmployeeCode.Text.Trim(),
                        txtEmployeeName.Text.Trim(),
                        0, objLogin_Information.NullDate, 0, 0, 0, objLogin_Information.NullDate,
                        "", 0, objLogin_Information.NullDate, 0, objLogin_Information.NullDate,
                        "", "", 0, objLogin_Information.NullDate, 0, 0, false, 0, out Sql_MyDataSet,
                        out SQL_MyDataAdapter, 0);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_MEmployee_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee,
                        objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID,
                        0,
                        txtEmployeeCode.Text.Trim(),
                        txtEmployeeName.Text.Trim(),
                        Convert.ToByte(cmbGender.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGender.SelectedValue),
                        Convert.ToDateTime(dtpDateOfBirth.SelectedDate == null ? objLogin_Information.NullDate : dtpDateOfBirth.SelectedDate),
                        Convert.ToByte(cmbMaritalStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMaritalStatus.SelectedValue),
                        Convert.ToByte(cmbnationality.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbnationality.SelectedValue),
                        Convert.ToByte(cmbReligion.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReligion.SelectedValue),
                        Convert.ToDateTime(dtpDateOfJoin.SelectedDate == null ? objLogin_Information.NullDate : dtpDateOfJoin.SelectedDate),
                        txtRefEntryNumber.Text.Trim(),
                        //Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                        Convert.ToInt32(hdfEmployeetypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeetypeID.Value),
                        Convert.ToDateTime(dtpConfirmationDate.SelectedDate == null ? objLogin_Information.NullDate : dtpConfirmationDate.SelectedDate),
                        Convert.ToInt32(hdfDesignationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDesignationID.Value),
                        Convert.ToDateTime(dtpActualConfirmationDate.SelectedDate == null ? objLogin_Information.NullDate : dtpActualConfirmationDate.SelectedDate),
                        txtOfficialemailid.Text.Trim(),
                        txtPersonalemailid.Text.Trim(),
                        Convert.ToInt16(hdfUserID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUserID.Value),
                        Convert.ToDateTime(dtpDateOfSeparation.SelectedDate == null ? objLogin_Information.NullDate : dtpDateOfSeparation.SelectedDate),
                        Convert.ToInt32(hdfReasonForSeparationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReasonForSeparationID.Value), 0, false,
                        Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), out Sql_MyDataSet, out SQL_MyDataAdapter, 0);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["HR_memployee_DataSet"] = Sql_MyDataSet;
                    Session["HR_memployee_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    set_Link_Button_Information();
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            finally
            {
                objWS_ProductionPlanning = null;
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
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (Session["HR_memployee_DataSet"] as DataSet);
                    int varTotalCount = (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows.Count;
                    int varDeletedEmployeeID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[(int)ViewState["DataSet_RowCounter"]]["EmployeeID"]);
                    //int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"]);

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_MEmployee_Delete(varDeletedEmployeeID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["HR_memployee_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet();
                                Set_Navigate_Button();
                            }
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                            }
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Code"].ToString() != "")
                {
                    hdfEmployeeID.Value = My_DataRow["ID"].ToString();
                    txtEmployeeCode.Text = My_DataRow["Code"].ToString();
                    txtEmployeeName.Text = (My_DataRow["Description"].ToString());
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
            }
        }

        //protected void txtDepartmentCode_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, "", false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepartmentCode.ID, out My_DataRow);
        //    ViewState["ImageButtonClicked"] = false;
        //    hdfDepartmentID.Value = My_DataRow["ID"].ToString();
        //    txtDepartmentCode.Text = My_DataRow["Code"].ToString();
        //    txtDepartment.Text = My_DataRow["Description"].ToString();
        //    if (hdfDepartmentID.Value != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeetype);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
        //    }
        //}

        protected void txtUserCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            string varMessage = string.Empty;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser, txtUserCode.Text.Trim(), false, 
            //    Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtUserCode.ID, out My_DataRow);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser_QuickSearch, txtUserCode.Text.Trim().ToString(), false,
                Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtUserCode.ID, out My_DataRow, 2);


            ViewState["ImageButtonClicked"] = false;
            hdfUserID.Value = My_DataRow["ID"].ToString();
            txtUserCode.Text = My_DataRow["Code"].ToString();
            txtUserDescription.Text = My_DataRow["Description"].ToString();
            if (hdfUserID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDateOfSeparation);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
            }

            if (hdfUserID.Value != "")
            {
                int varErrorNo = objWS_ProductionPlanning.PP_MEmployee_Validate(txtUserCode.Text, Convert.ToInt32(hdfUserID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUserID.Value), out varMessage);
                if (varMessage != "")
                {
                    ajxmngr.Alert(varMessage);
                    hdfUserID.Value = "";
                    txtUserCode.Text = "";
                    txtUserDescription.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                }
            }
        }

        protected void txtEmployeetype_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            // Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtEmployeetype.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeetype.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Type, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", txtEmployeetype.Text, false, true);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtEmployeetype.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeetype.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Type, 1, 1, 0, txtEmployeetype.Text, 0, 1, 0);
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeetypeID.Value = My_DataRow["ID"].ToString();
            txtEmployeetype.Text = My_DataRow["Code"].ToString();
            txtEmployeetypedescription.Text = My_DataRow["Description"].ToString();
            if (hdfEmployeetypeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpConfirmationDate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeetype);
            }

        }

        protected void txtReasonForSeparation_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonForSeparation.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReasonForSeparation.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_SeparationReason, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", txtReasonForSeparation.Text, false, true);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonForSeparation.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReasonForSeparation.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_SeprationReason, 1, 1, 0, txtReasonForSeparation.Text, 0, 1, 0);
            ViewState["ImageButtonClicked"] = false;
            hdfReasonForSeparationID.Value = My_DataRow["ID"].ToString();
            txtReasonForSeparation.Text = My_DataRow["Code"].ToString();
            txtReasonForSeparationdescription.Text = My_DataRow["Description"].ToString();
            if (hdfReasonForSeparationID.Value != "")
            {
                rdtabPersonalInfomation.SelectedIndex = 0;
                rdmulpagePersonalInfomation.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContactPerson);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReasonForSeparation);
            }
        }

        protected void txtDesignation_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //  Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtDesignation.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDesignation.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Designation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", txtDesignation.Text, false, true);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtDesignation.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDesignation.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Designation, 1, 1, 0, txtDesignation.Text, 0, 0, 0);
            ViewState["ImageButtonClicked"] = false;
            hdfDesignationID.Value = My_DataRow["ID"].ToString();
            txtDesignation.Text = My_DataRow["Code"].ToString();
            txtDesignationdescription.Text = My_DataRow["Description"].ToString();

            if (hdfDesignationID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpActualConfirmationDate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDesignation);
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["HR_memployee_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_memployee].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_memployee_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["HR_memployee_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    cmbState.SelectedValue = "1";
                    cmbState_SelectedIndexChanged(null, null);
                    cmbWorkState.SelectedValue = "1";
                    cmbWorkState_SelectedIndexChanged(null, null);
                    cmbDepartment_SelectedIndexChanged(null, null);
                    cmb_PermState.SelectedValue = "1";
                    cmbStatePerm_SelectedIndexChanged(null, null);
                    cmbnationality.SelectedValue = "1";
                    cmbCategory.SelectedValue = "1";
                    Set_Default_Value_In_Controls();
                    Set_Operation_Button();
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        public DataTable GetDataTable(string query)
        {
            String ConnString = ConfigurationManager.ConnectionStrings["METACUBEConnectionString"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = new SqlCommand(query, conn);

            DataTable myDataTable = new DataTable();

            conn.Open();
            try
            {
                adapter.Fill(myDataTable);
            }
            finally
            {
                conn.Close();
            }

            return myDataTable;
        }

        protected void chkPurchasingGroupMember_CheckedChanged(object sender, EventArgs e)
        {
            set_Link_Button_Information();
        }

        protected void chkAllowSystemLoginAsUser_CheckedChanged(object sender, EventArgs e)
        {
            chkAllowsystemUser();
        }

        private void chkAllowsystemUser()
        {
            if (chkAllowSystemLoginAsUser.Checked)
            {
                txtUserCode.Enabled = true;
                imgbtnUser.Enabled = true;
                txtUserDescription.Enabled = true;
                rqfvUser.Enabled = true;
            }
            else
            {
                txtUserCode.Enabled = false;
                imgbtnUser.Enabled = false;
                txtUserDescription.Enabled = false;

                txtUserCode.Text = "";
                txtUserDescription.Text = "";
                hdfUserID.Value = "";
                rqfvUser.Enabled = false;
            }
        }

        //*** Address, Contact, Tax, Document
        #region Address_Grid_Related_Code

        protected void cmbAddress_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;

                ViewState["Edit_Address_GridRow"] = true;
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;
                ViewState["Address_SelectedIndex"] = cmbAddress.SelectedIndex;
                ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                ViewState["Address_SelectedIndex_IsDeactivate"] = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                DataRow[] MyDatRow = (ViewState["HR_MEmployee_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                grdAddressInformation.DataSource = (ViewState["HR_MEmployee_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                grdAddressInformation.Rebind();
            }
            else
            {
                txtAddressClassDescription.Text = "";

                ViewState["Address_SelectedIndex"] = 0;
                ViewState["Address_Class_ID"] = 0;
                grdAddressInformation.Rebind();
            }
        }

        protected void imgbtnAddressClassCancel_OnClick(object sender, EventArgs e)
        {
            if (cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((ViewState["HR_MEmployee_InfoType_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)] as DataSet), Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]), false);
                grdAddressInformation.Rebind();
                (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                BL_Common.Common_Admin_ClassDetailInformation.Select_For_Repeated_Infosubtype(cmbAddress);
            }
        }

        protected void imgbtnAddressClassConfirm_OnClick(object sender, EventArgs e)
        {
            if (cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Address);
            }
        }



        protected void grdDepartment_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDepartment.DataSource = (Session["FI_aa_mdepreciationrulessetupdetail"] as DataSet);
            }
        }

        protected void grdDepartment_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DepartmentDetail_Edit_Row"]) == true)
            {

                for (int i = 0; i < grdDepartment.Items.Count; i++)
                {
                    grdDepartment.Items[i].Edit = true;
                }
                grdDepartment.Rebind();
                SetSelectColumnForAttributes();
                ViewState["DepartmentDetail_Edit_Row"] = false;
            }
        }

        protected void grdDepartment_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdDepartment, e);
            //BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdDepartment, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdDepartment);

        }

        private void SetSelectColumnForAttributes()
        {
            //for  Attributes//
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = ViewState["HR_MEmployee_Detail"] as DataSet;
            for (int i = 0; i < grdDepartment.Items.Count; i++)
            {
                (grdDepartment.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDepartment_Select]);
            }
            //CheckChanged();
        }

        private void SetSelectColumnForAttributes_EmployeeGroup()
        {
            DataSet SQL_MyDataSet_Detail_Information_EmployeeGroup = new DataSet();
            SQL_MyDataSet_Detail_Information_EmployeeGroup = ViewState["PP_MEmployeeGroup_Detail"] as DataSet;
            for (int i = 0; i < grdEmployeeGroup.Items.Count; i++)
            {
                (grdEmployeeGroup.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_EmployeeGroup.Tables[0].Rows[i][pconst_grdEmployeeGroup_Select]);
            }
        }

        protected void grdDepartment_ToggleRowSelection(object sender, EventArgs e)
        {
            if (grdDepartment.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex].Edit == true)
            {
                ViewState["DepartmentID"] = (grdDepartment.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdDepartment_DepartmentID].Controls[0] as RadNumericTextBox).Text;
            }
            else
            {
                ViewState["DepartmentID"] = grdDepartment.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdDepartment_DepartmentID].Text;
            }


            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            ViewState["DepartmentSelected"] = (sender as CheckBox).Checked;
        }

        protected void grdDepartment_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdDepartment.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdDepartment.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
        }

        #endregion

        #region address class


        protected void grdAddressInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Edit_Address_GridRow"]) == true)
            {
                for (int i = 0; i < grdAddressInformation.Items.Count; i++)
                {
                    grdAddressInformation.Items[i].Edit = true;
                }
                grdAddressInformation.Rebind();
                ViewState["Edit_Address_GridRow"] = false;
            }

            if (Convert.ToBoolean(ViewState["Set_Address_Grid_ControlWise_Information"]) == true)
            {
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet(Session, (DataSet)ViewState["HR_MEmployee_InfoType_DataSet"], grdAddressInformation, Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Address_Grid_ControlWise_Information"] = false;
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetAddressContactDetail]["Description"].ToString());
                }
            }
        }

        protected void grdAddressInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Common_Admin_ClassDetailInformation.Set_Grid_Control(Session, grdAddressInformation, cmbAddress, imgbtnAddressClassCancel, imgbtnAddressClassConfirm, pconst_grd_OtherLanguage, e);
            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ImageButton btnOtherLanguage = (ImageButton)item[pconst_grd_OtherLanguage].FindControl("imgbtnLanguage");
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + ",'" + ViewState["EmployeeID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + ")");
            }
        }

        protected void grdAddressInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAddressInformation.DataSource = (ViewState["HR_MEmployee_InfoType_DataSet"] as DataSet); //.Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]));//txtAddressClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAddressClassCode.Text));
            }
        }

        #endregion

        #region Contact_Grid_Related_Code

        protected void cmbContact_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbContact.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;

                ViewState["Edit_Contact_GridRow"] = true;
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

                ViewState["Contact_SelectedIndex"] = cmbContact.SelectedIndex;
                ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                ViewState["Contact_SelectedIndex_IsDeactivate"] = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                grdContactInformation.DataSource = (ViewState["HR_MEmployee_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                grdContactInformation.Rebind();
            }
            else
            {
                txtContactClassDescription.Text = "";

                ViewState["Contact_SelectedIndex"] = 0;
                ViewState["Contact_Class_ID"] = 0;
                grdContactInformation.Rebind();
            }
        }

        protected void imgbtnContactClassCancel_OnClick(object sender, EventArgs e)
        {
            if (cmbContact.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((ViewState["HR_MEmployee_InfoType_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee)] as DataSet), Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"]), false);
                grdContactInformation.Rebind();
                (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
            }
        }

        protected void imgbtnContactClassConfirm_OnClick(object sender, EventArgs e)
        {
            if (cmbContact.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Contact);
            }
        }

        protected void grdContactInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Edit_Contact_GridRow"]) == true)
            {
                for (int i = 0; i < grdContactInformation.Items.Count; i++)
                {
                    grdContactInformation.Items[i].Edit = true;
                }
                grdContactInformation.Rebind();
                ViewState["Edit_Contact_GridRow"] = false;
            }

            if (Convert.ToBoolean(ViewState["Set_Contact_Grid_ControlWise_Information"]) == true)
            {
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet(Session, (DataSet)ViewState["HR_MEmployee_InfoType_DataSet"], grdContactInformation, Convert.ToInt32(cmbContact.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContact.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Contact_Grid_ControlWise_Information"] = false;
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetAddressContactDetail]["Description"].ToString());
                }
            }
        }

        protected void grdContactInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Common_Admin_ClassDetailInformation.Set_Grid_Control(Session, grdContactInformation, cmbContact, imgbtnContactClassCancel, imgbtnContactClassConfirm, pconst_grd_OtherLanguage, e);
            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ImageButton btnOtherLanguage = (ImageButton)item[pconst_grd_OtherLanguage].FindControl("imgbtnLanguage");
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + ",'" + ViewState["EmployeeID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Contact) + ")");
            }
        }

        protected void grdContactInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdContactInformation.DataSource = (ViewState["HR_MEmployee_InfoType_DataSet"] as DataSet); //.Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"]));//txtContactClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtContactClassCode.Text));
            }
        }

        #endregion

        protected BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype enuminfotype)
        {
            try
            {
                if ((enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Address || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All) && cmbAddress.SelectedIndex != -1)
                {
                    if (Convert.ToBoolean((cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value == "" ? "false" : (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value) == false)
                    {
                        DataSet SQL_MyDataSet_Address_Information = new DataSet();
                        SQL_MyDataSet_Address_Information = (ViewState["HR_MEmployee_InfoType_DataSet"] as DataSet);

                        ViewState["Edit_Address_GridRow"] = true;
                        ViewState["Set_Address_Grid_ControlWise_Information"] = true;

                        BL_Common.Common_Admin_ClassDetailInformation.Update_AddressContactInfo_Into_DataSet(Session, SQL_MyDataSet_Address_Information, grdAddressInformation, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                        if (BL_Common.Common_Admin_ClassDetailInformation.AddreessContact_Information_Exists(Session, SQL_MyDataSet_Address_Information, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString())))
                        {
                            if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation(Session, SQL_MyDataSet_Address_Information, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                cmbAddress.SelectedValue = ViewState["Address_Class_ID"].ToString();
                                txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;

                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                rdtabPersonalInfomation.SelectedIndex = 0;
                                rdmulpagePersonalInfomation.SelectedIndex = 0;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = true;
                            BL_Common.Common_Admin_ClassDetailInformation.Deselect_For_Repeated_Infosubtype(cmbAddress);
                        }
                        else
                        {
                            (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                            BL_Common.Common_Admin_ClassDetailInformation.Select_For_Repeated_Infosubtype(cmbAddress);
                        }
                        ViewState["Address_SelectedIndex"] = cmbAddress.SelectedIndex;
                        ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                        ViewState["Address_SelectedIndex_IsDeactivate"] = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                        ViewState["HR_MEmployee_InfoType_DataSet"] = SQL_MyDataSet_Address_Information;
                        grdAddressInformation.DataSource = (ViewState["HR_MEmployee_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                        grdAddressInformation.Rebind();
                    }
                }

                if ((enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Contact || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All) && cmbContact.SelectedIndex != -1)
                {
                    if (Convert.ToBoolean((cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value == "" ? "false" : (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value) == false)
                    {

                        DataSet SQL_MyDataSet_Contact_Information = new DataSet();
                        SQL_MyDataSet_Contact_Information = (ViewState["HR_MEmployee_InfoType_DataSet"] as DataSet);

                        ViewState["Edit_Contact_GridRow"] = true;
                        ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

                        BL_Common.Common_Admin_ClassDetailInformation.Update_AddressContactInfo_Into_DataSet(Session, SQL_MyDataSet_Contact_Information, grdContactInformation, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                        if (BL_Common.Common_Admin_ClassDetailInformation.AddreessContact_Information_Exists(Session, SQL_MyDataSet_Contact_Information, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString())))
                        {
                            if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation(Session, SQL_MyDataSet_Contact_Information, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                cmbContact.SelectedValue = ViewState["Contact_Class_ID"].ToString();
                                txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                rdtabPersonalInfomation.SelectedIndex = 1;
                                rdmulpagePersonalInfomation.SelectedIndex = 1;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = true;

                        }
                        else
                        {
                            (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                        }
                        ViewState["Contact_SelectedIndex"] = cmbContact.SelectedIndex;
                        ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                        ViewState["Contact_SelectedIndex_IsDeactivate"] = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                        ViewState["HR_MEmployee_InfoType_DataSet"] = SQL_MyDataSet_Contact_Information;
                        grdContactInformation.DataSource = (ViewState["HR_MEmployee_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                        grdContactInformation.Rebind();
                    }
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #region Search_Detail_Information_For_ClassInformation //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_For_ClassInformation()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Info_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataSet_Info_Information = BL_Common.Common_Admin_ClassDetailInformation.Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, Convert.ToInt32(ViewState["EmployeeID"]), 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee));
                ViewState["HR_MEmployee_InfoType_DataSet"] = SQL_MyDataSet_Info_Information;

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Info_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_For_ClassInformation//Grid New Code

        private void Set_Grid_Value_From_DataSet_For_ClassInformation()
        {
            try
            {
                ViewState["Address_SelectedIndex"] = 0;
                ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                if (cmbAddress.SelectedIndex != -1)
                {
                    txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtAddressClassDescription.Text = "";
                }

                ViewState["Contact_SelectedIndex"] = 0;
                ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                if (cmbContact.SelectedIndex != -1)
                {
                    txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtContactClassDescription.Text = "";
                }

                ViewState["Edit_Address_GridRow"] = true;
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;

                ViewState["Edit_Contact_GridRow"] = true;
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

                if (Search_Detail_Information_For_ClassInformation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAddressInformation.DataSource = (ViewState["HR_MEmployee_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                    grdAddressInformation.DataBind();

                    grdContactInformation.DataSource = (ViewState["HR_MEmployee_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                    grdContactInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion
        //*** Address, Contact, Tax, Document
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //protected void imgbtnShiftCode_click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtShiftCode_TextChanged(sender, e);
        //}
        //protected void txtShiftCode_TextChanged(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    DataRow My_DataRow;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MShift, txtShiftCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtShiftCode.ID, out My_DataRow);
        //    ViewState["ImageButtonClicked"] = false;
        //    txtShiftCode.Text = My_DataRow["Code"].ToString();
        //    txtShift.Text = My_DataRow["Description"].ToString();
        //    hdfShiftID.Value = My_DataRow["ID"].ToString();
        //    if (My_DataRow["Code"].ToString() != "")
        //    {

        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShiftCode);
        //    }
        //}
        protected void txtLocationCode_TextChanged(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation, txtLocationCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtLocationCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            txtLocationCode.Text = My_DataRow["Code"].ToString();
            txtLocation.Text = My_DataRow["Description"].ToString();
            hdfLocationID.Value = My_DataRow["ID"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbShift);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLocationCode);
            }
        }


        protected void lnkEmployeeInformationReport_Clicked(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();

            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_hr_MEmployee_Information.rpt"));
            if (objWS_Report.Employee_Information(Session, this, myReportDocument,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee,
                     0, "", Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                     0, 0, "", "", 0, "", "", 0, "", "", 0, "", "", 0, "", "", 0, "", "", 0, "", "", 0, "", "", 0, "", "", Convert.ToDateTime(objLogin_Information.ServerDate), false, 0, "", "", null, true, 0, 0, "", "", "") == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkEmployeeInformationReport);
                return;
            }

        }

        //protected void lnkAssetInformation_Clicked(object sender, EventArgs e)
        //{
        //    objWS_Report = new WS_DentaSoft.WS_Reports();
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    ReportDocument myReportDocument = new ReportDocument();

        //    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_MAsset_Information.rpt"));
        //    if (objWS_Report.Asset_Information(Session, this, myReportDocument,
        //            0, "", "",
        //            0, "", "",
        //            Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value), txtAssetLocationCode.Text.Trim(), txtAssetLocation.Text.Trim(),
        //            0, "", "",
        //            0, "",
        //            Convert.ToByte(BL_Common.Common.Enum_Auto_Common_GroupBy.Asset_class), "", 0, "",
        //            objLogin_Information.NullDate, objLogin_Information.NullDate, true
        //           ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkEmployeeInformationReport);
        //        return;
        //    }

        //}

        protected void lnkSalaryStructure_Clicked(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();

            myReportDocument.Load(Server.MapPath(@"../Reports/rpt_hr_EmployeeSalaryStructure.rpt"));

            if (objWS_Report.Employee_Salary_Structure(this, myReportDocument,
                0, "", "",
                0, "", "",
                0, "", "",
                0, "", "",
                0, "", "",
                0, "", "",
                false,
                0, "",
                Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                //Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : txtStartingDate.Text),
                //Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : txtEndingDate.Text),
                "", "", null,
                Convert.ToDateTime(objLogin_Information.ServerDate), true, 0, 0, 0
                //chkDisplayOnlyAsymmetrical.Checked
                )
                == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkSalaryStructure);
                return;
            }
        }

        protected void lnkEmployeeIncrement_Clicked(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();

            myReportDocument.Load(Server.MapPath(@"../Reports/rpt_hr_Employee_Increment.rpt"));
            if (objWS_Report.Employee_Increment(Session, this, myReportDocument,
                0, "",
                Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                0, "", "",
                0, "", "",
                0, "", "",
                0, "", "",
                0, "", "",
                0, "", "",
                objLogin_Information.NullDate, objLogin_Information.NullDate, Convert.ToDateTime(objLogin_Information.ServerDate),
                "", "", null, true
                //chkDisplayOnlyAsymmetrical.Checked
                )
                == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkEmployeeIncrement);
                return;
            }
        }

        protected void lnkEmployeeAssignment_Clicked(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();

            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_hr_MEmployee_Assignment.rpt"));
            if (objWS_Report.Employee_Assignment(Session, this, myReportDocument, Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkEmployeeAssignment);
                return;
            }
        }

        protected void lnkEmployeeAttendance_Clicked(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            string EmpnametoSendOtherPage = "";
            if (ViewState["FullName"] != null && !ViewState["FullName"].Equals("-1"))
            {
                var EmpName = (ViewState["FullName"]).ToString().Trim();
                EmpnametoSendOtherPage = Regex.Replace(EmpName, "[^a-zA-Z0-9_]+", " ");
            }
            else
            {
                EmpnametoSendOtherPage = "";
            }

            int varEmployeeID;
            varEmployeeID = Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value);
            DateTime now = DateTime.Now;
            var varFormDate = new DateTime(now.Year, now.Month, 1);
            //DateTime varFormDate = System.DateTime.Now.AddDays(-30);
            DateTime varToDate = System.DateTime.Now;
            if (varEmployeeID != 0)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_EmployeeAttendance(" + varEmployeeID + ",'" + varFormDate + "','" + varToDate + "','" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "');", true);
            }
        }

        protected void grdEmployeeGroup_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdEmployeeGroup.DataSource = (Session["FI_aa_mdepreciationrulessetupdetail"] as DataSet);
            }
        }

        protected void grdEmployeeGroup_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdEmployeeGroup, e);
            //BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdDepartment, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdEmployeeGroup);
        }

        protected void grdEmployeeGroup_PreRender(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["EmployeeGroupDetail_Edit_Row"]) == true)
            {

                for (int i = 0; i < grdEmployeeGroup.Items.Count; i++)
                {
                    grdEmployeeGroup.Items[i].Edit = true;
                }
                grdEmployeeGroup.Rebind();
                SetSelectColumnForAttributes_EmployeeGroup();
                ViewState["EmployeeGroupDetail_Edit_Row"] = false;
            }
        }

        protected void grdEmployeeGroup_ToggleRowSelection(object sender, EventArgs e)
        {
            if (grdEmployeeGroup.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex].Edit == true)
            {
                ViewState["GroupID"] = (grdEmployeeGroup.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdEmployeeGroup_GroupID].Controls[0] as RadNumericTextBox).Text;
            }
            else
            {
                ViewState["GroupID"] = grdEmployeeGroup.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdEmployeeGroup_GroupID].Text;
            }


            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            ViewState["GroupSelected"] = (sender as CheckBox).Checked;
        }

        protected void grdEmployeeGroup_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdEmployeeGroup.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdEmployeeGroup.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
        }
        //protected void imgbtnEmployeeWorking_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtEmployeeWorking_TextChanged(sender, e);
        //}
        //protected void txtEmployeeWorking_TextChanged(object sender, EventArgs e)
        //{
        //    //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    //objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

        //    //DataRow My_DataRow;
        //    //// Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtEmployeetype.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeetype.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Type, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", txtEmployeetype.Text, false, true);
        //    //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtEmployeetype.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDesignation.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Type, 1, 1, 0, txtEmployeetype.Text, 0, 1, BL_Common.Common.Enum_SituationID.One);
        //    //ViewState["ImageButtonClicked"] = false;
        //    //hdfEmployeetypeID.Value = My_DataRow["ID"].ToString();
        //    //txtEmployeetype.Text = My_DataRow["Code"].ToString();
        //    //txtEmployeetypedescription.Text = My_DataRow["Description"].ToString();
        //    //if (hdfEmployeetypeID.Value != "")
        //    //{
        //    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpConfirmationDate);
        //    //}
        //    //else
        //    //{
        //    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeetype);
        //    //}

        //}
        protected void imgbtnRptngMangEMP_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRptngMangEMPCode_TextChanged(sender, e);
        }

        protected void txtRptngMangEMPCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtRptngMangEMPCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRptngMangEMPCode.ID, out My_DataRow
                //0, Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value), 0
                , (byte)BL_Common.Common.Enum_SituationID.None, Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value), 0, 0
                , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                );
            ViewState["ImageButtonClicked"] = false;
            hdfRptngMangEMPID.Value = My_DataRow["ID"].ToString();
            txtRptngMangEMPCode.Text = My_DataRow["Code"].ToString();
            txtRptngMangEMP.Text = My_DataRow["Description"].ToString();

            if (hdfRptngMangEMPID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContactPerson);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRptngMangEMPCode);
            }
        }

        protected void chkIsLeft_CheckedChanged(object sender, EventArgs e)//V!Vek 
        {
            if (chkIsLeft.Checked == true)
            {
                txtReasonForSeparation.ReadOnly = false;
                imgbtnReasonForSeparation.Enabled = true;
                lblReasonForSeparation.Font.Bold = true;
                lblDateOfSeparation.Font.Bold = true;
                dtpDateOfSeparation.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDateOfSeparation);
            }
            else
            {


                if (chkHasRejoin.Checked == false)
                {
                    txtReasonForSeparation.Text = "";
                    hdfReasonForSeparationID.Value = "";
                    txtReasonForSeparationdescription.Text = "";
                    dtpDateOfSeparation.SelectedDate = null;
                }
                else if ((bool)ViewState["ScreenInEditMode"] == false && chkHasRejoin.Checked == false)
                {
                    txtReasonForSeparation.Text = "";
                    hdfReasonForSeparationID.Value = "";
                    txtReasonForSeparationdescription.Text = "";
                    dtpDateOfSeparation.SelectedDate = null;
                }
                txtReasonForSeparation.ReadOnly = true;
                imgbtnReasonForSeparation.Enabled = false;
                lblReasonForSeparation.Font.Bold = false;
                lblDateOfSeparation.Font.Bold = false;
                dtpDateOfSeparation.Enabled = false;
            }
        }

        protected void txtGeneralLedgerAccountCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
               ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_QuickSearch,
               txtGeneralLedgerAccountCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(txtGeneralLedgerAccountCode.ID.ToString()),
               out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
               txtGeneralLedgerAccountCode.Text.ToString(), objLogin_Information.LoginCompanyChartOfAccountID,
               BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Employee, false, 0, 0, 0);

            ViewState["ImageButtonClicked"] = false;

            hdfGeneralLedgerAccountID.Value = My_DataRow["ID"].ToString();
            txtGeneralLedgerAccountCode.Text = My_DataRow["Code"].ToString();
            txtGeneralLedgerAccount.Text = My_DataRow["Description"].ToString();

            if (hdfGeneralLedgerAccountID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGeneralLedgerAccountCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }
        protected void imgbtnGeneralLedgerAccount_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGeneralLedgerAccountCode_TextChanged(sender, e);
        }

        protected void ChkOptforESIC_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkOptforESIC.Checked == true)
            {
                txtESICno.ReadOnly = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtESICno);
            }
            else
            {
                txtESICno.ReadOnly = true;
                txtESICno.Text = "";
            }
        }

        protected void chkOptforPF_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkOptforPF.Checked == true)
            {
                txtPFno.ReadOnly = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPFno);
            }
            else
            {
                txtPFno.ReadOnly = true;
                txtPFno.Text = "";
            }

        }

        protected void lnkbtnEmployeeAccountRoleDefinition_Click(object sender, EventArgs e)
        {
            string EmpnametoSendOtherPage = "";
            if (ViewState["FullName"] != null && !ViewState["FullName"].Equals("-1"))
            {
                var EmpName = (ViewState["FullName"]).ToString().Trim();
                EmpnametoSendOtherPage = Regex.Replace(EmpName, "[^a-zA-Z0-9_]+", " ");
            }
            else
            {
                EmpnametoSendOtherPage = "";
            }
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            int varEmployeeCategoryID = Convert.ToInt32(cmbCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCategory.SelectedValue);
            LinkButton imgbtnview = sender as LinkButton;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_EmployeeAccountRoleDefinition('" + Convert.ToInt32(ViewState["EmployeeID"]) + "','" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + varEmployeeCategoryID + "',);", true);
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
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode_.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, (short)objLogin_Information.LoginUserID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(objLogin_Information.LoginCompanyID), "", txtOrganizationUnitCode_.Text.Trim(), 0, 0, 0, 0, true);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            //hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDesignation);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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

                //txtCostCenterCode.Text=
                //txtCostCenter.Text=
                //hdfCostCenterID.Value =

                ChkOptforPF.Checked = true;
                chkOptforPF_CheckedChanged(null, null);
                ChkOptforESIC.Checked = true;
                ChkOptforESIC_CheckedChanged(null, null);
                chkAttendanceBasedonShift.Checked = true;
                //chkAttendanceBasedonShift_CheckedChanged(null, null);
                //txtOrganizationUnitCode.ReadOnly = true;
                //imgbtnOrganizationUnitCode.Enabled = false;      
                SetLoginOrganizationUnitDetail();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            else
            {
                SetLoginOrganizationUnitDetail();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            cmbCategory.SelectedValue = "1";
            //cmbCategory_SelectedIndexChanged(null, null);
            //cmbSubCategory_SelectedIndexChanged(null, null);
        }

        private void SetLoginOrganizationUnitDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            //{
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                Set_Numbering_System_ViewState();
            }
            //}
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }
        protected void fuBtnpath_DataBinding(object sender, EventArgs e)
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                if (txtEmployeeCode.Text.Trim() != "")
                {
                    if (fuBtnpath.HasFile)
                    {
                        string FolderPath, varVirtualPath;
                        DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.EmployeeImage);
                        if (dsServerPath != null)
                        {
                            FolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["PhysicalFilePath"]);
                            varVirtualPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["VirtualPath"]);

                            int DocumentslocationID = Convert.ToInt32(dsServerPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : dsServerPath.Tables[0].Rows[0]["Documents_location"]);
                            string ContainerName = Convert.ToString(dsServerPath.Tables[0].Rows[0]["ContainerName"]);
                            string AzureFolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["FolderPath"]);
                            AzureFolderPath = System.IO.Path.Combine(AzureFolderPath);
                            string StorageConnectionString = Convert.ToString(dsServerPath.Tables[0].Rows[0]["StorageConnectionString"]);

                            //AzureFolderPath = AzureFolderPath + "/" + txtEmployeeCode.Text.Trim();
                            FolderPath = FolderPath + txtEmployeeCode.Text.Trim();

                            if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                            {
                                if (!System.IO.Directory.Exists(FolderPath))
                                {
                                    System.IO.Directory.CreateDirectory(FolderPath);
                                }
                            }
                            string FileName = txtEmployeeCode.Text.Trim() + ".jpeg";

                            string filePath = FolderPath + "/" + FileName.ToUpper();
                            varVirtualPath = varVirtualPath + "/" + FileName.ToUpper();
                            //string DeletePath = FolderPath;//Azure Start
                            fuBtnpath.SaveAs(filePath);

                            ViewState["PhysicalFilePath"] = filePath;
                            ViewState["VirtualPath"] = varVirtualPath;
                            if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Azure_Location)
                            {
                                try
                                {
                                    #region Cloud storage code...
                                    CloudStorageAccount storageAccount = CloudStorageAccount.Parse(StorageConnectionString);
                                    CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
                                    CloudBlobContainer container = bc.GetContainerReference(System.IO.Path.Combine(ContainerName, AzureFolderPath));
                                    //container.CreateIfNotExists();

                                    string fullpath = filePath;
                                    string key = Path.GetFileName(fullpath);
                                    new BL_Common.AzureStorage().UploadBlob(container, key, fullpath);
                                    #endregion

                                    System.IO.File.Delete(fullpath);
                                }
                                catch (Exception ex)
                                {
                                    ajxmngr.Alert(ex.Message);
                                    lblMessage.Text = ex.Message;
                                }
                            }
                        }
                    }
                    else
                    {
                        ajxmngr.Alert("Please Provide File To Attach");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, fuBtnpath);
                    }
                }
                else
                {
                    ajxmngr.Alert("Please Provide Employee Code");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
            }
            else
            {
                ajxmngr.Alert("Please Save the Record First.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }
        protected void fuBtnpath1_DataBinding(object sender, EventArgs e)
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                if (txtEmployeeCode.Text.Trim() != "")
                {
                    if (fuBtnpath1.HasFile)
                    {
                        string FolderPath1, varVirtualPath1;
                        DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.EmployeeImage);
                        if (dsServerPath != null)
                        {
                            FolderPath1 = Convert.ToString(dsServerPath.Tables[0].Rows[0]["PhysicalFilePath"]);
                            varVirtualPath1 = Convert.ToString(dsServerPath.Tables[0].Rows[0]["VirtualPath"]);

                            int DocumentslocationID = Convert.ToInt32(dsServerPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : dsServerPath.Tables[0].Rows[0]["Documents_location"]);
                            string ContainerName = Convert.ToString(dsServerPath.Tables[0].Rows[0]["ContainerName"]);
                            string AzureFolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["FolderPath"]);
                            AzureFolderPath = System.IO.Path.Combine(AzureFolderPath);
                            string StorageConnectionString = Convert.ToString(dsServerPath.Tables[0].Rows[0]["StorageConnectionString"]);

                            AzureFolderPath = AzureFolderPath + "/" + txtEmployeeCode.Text.Trim();
                            FolderPath1 = FolderPath1 + txtEmployeeCode.Text.Trim();
                            if (!System.IO.Directory.Exists(FolderPath1))
                            {
                                System.IO.Directory.CreateDirectory(FolderPath1);
                            }

                            string FileName = txtEmployeeCode.Text.Trim() + "_1" + ".jpeg";

                            string filePath = FolderPath1 + "/" + FileName.ToUpper();
                            varVirtualPath1 = varVirtualPath1 + "/" + FileName.ToUpper();
                            //string DeletePath = FolderPath1;//Azure Start
                            fuBtnpath1.SaveAs(filePath);

                            ViewState["PhysicalFilePath_Other"] = filePath;
                            ViewState["VirtualPath_Other"] = varVirtualPath1;

                            if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Azure_Location)
                            {
                                try
                                {
                                    #region Cloud storage code...
                                    CloudStorageAccount storageAccount = CloudStorageAccount.Parse(StorageConnectionString);
                                    CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
                                    CloudBlobContainer container = bc.GetContainerReference(System.IO.Path.Combine(ContainerName, AzureFolderPath));
                                    container.CreateIfNotExists();

                                    string fullpath = filePath;
                                    string key = Path.GetFileName(fullpath);
                                    new BL_Common.AzureStorage().UploadBlob(container, key, fullpath);
                                    #endregion

                                    System.IO.File.Delete(fullpath);
                                }
                                catch (Exception ex)
                                {
                                    ajxmngr.Alert(ex.Message);
                                    lblMessage.Text = ex.Message;
                                }
                            }
                        }
                    }
                    else
                    {
                        ajxmngr.Alert("Please Provide File To Attach");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, fuBtnpath1);
                    }
                }
                else
                {
                    ajxmngr.Alert("Please Provide Employee Code");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
            }
            else
            {
                ajxmngr.Alert("Please Save the Record First.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        //protected void chkAttendanceBasedonShift_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkAttendanceBasedonShift.Checked)
        //    {
        //        lblShiftCode.Font.Bold = true;
        //        txtShiftCode.ReadOnly = false;
        //        imgbtnShiftCode.Enabled = true;

        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtShiftCode);
        //    }
        //    else
        //    {
        //        lblShiftCode.Font.Bold = false;
        //        txtShiftCode.ReadOnly = true;
        //        imgbtnShiftCode.Enabled = false;
        //        hdfShiftID.Value = "";
        //        txtShiftCode.Text = "";
        //        txtShift.Text = "";
        //    }
        //}

        protected void cmbState_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbState.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCity, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbState.SelectedValue, 1);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCity);
            }
            else
            {
                cmbState.SelectedValue = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbState);
            }
        }

        protected void cmbWorkState_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbWorkState.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbWorkCity, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbWorkState.SelectedValue, 1);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbWorkCity);
            }
            else
            {
                cmbWorkState.SelectedValue = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbWorkState);
            }
        }
        protected void cmbDepartment_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbDepartment.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrentProcess, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbDepartment.SelectedValue, 0);//rupesh
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrentProcess);
            }
            else
            {
                cmbCurrentProcess.SelectedValue = "0";
                cmbCurrentProcess.Items.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
            }
        }

        protected void cmbStatePerm_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmb_PermState.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPerm_City, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmb_PermState.SelectedValue, 1);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmb_PermState);
            }
            else
            {
                cmb_PermState.SelectedValue = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmb_PermState);
            }
        }

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblEmployeeCode.Font.Bold = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            else
            {
                ViewState["AutomaticNumberingSystem"] = true;
                lblEmployeeCode.Font.Bold = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }

            if ((Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual) ||
               cmbNumberingType.SelectedValue == "0"))
            {
                txtEmployeeCode.Enabled = true;
                imgbtnEmployeeCode.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            else
            {
                txtEmployeeCode.Enabled = false;
                imgbtnEmployeeCode.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

        protected void cmbNumberingType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbNumberingType.SelectedValue != "")
            {
                Set_Numbering_System_ViewState();
            }
        }



        protected void imgbtnIsHRManager_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtIsHRManagerCode_TextChanged(sender, e);
        }

        protected void txtIsHRManagerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtIsHRManagerCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIsHRManagerCode.ID, out My_DataRow
                //0, Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value), 0
                , (byte)BL_Common.Common.Enum_SituationID.Twelve, Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value), 0, 0
                , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                );
            ViewState["ImageButtonClicked"] = false;
            hdfIsHRManagerID.Value = My_DataRow["ID"].ToString();
            txtIsHRManagerCode.Text = My_DataRow["Code"].ToString();
            txtIsHRManager.Text = My_DataRow["Description"].ToString();

            if (hdfIsHRManagerID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContactPerson);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIsHRManagerCode);
            }
        }

        protected void btnsendmail_Click(object sender, EventArgs e)
        {
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (Session["HR_memployee_DataSet"] as DataSet);
                int varEmployeeID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[(int)ViewState["DataSet_RowCounter"]]["EmployeeID"]);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                varError_Number = objWS_ProductionPlanning.PP_MEmployee_SendMail(varEmployeeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginLanguageID,
                   objLogin_Information.LoginUserDescription, 0);
                btnsendmail.Enabled = false;
                btnsendmail_top.Enabled = false;
                if (varError_Number == 0)
                    ajxmngr.Alert("Email Sent Successfully.");
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }


        protected void btnsendwelcome_msg_Click(object sender, EventArgs e)
        {
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (Session["HR_memployee_DataSet"] as DataSet);
                int varEmployeeID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_memployee].Rows[(int)ViewState["DataSet_RowCounter"]]["EmployeeID"]);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                varError_Number = objWS_ProductionPlanning.PP_MEmployee_SendMail(varEmployeeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginLanguageID,
                   objLogin_Information.LoginUserDescription, 1);
                btnsendwelcome_msg.Enabled = false;
                btnsendwelcome_msg_top.Enabled = false;
                if (varError_Number == 0)
                    ajxmngr.Alert("Welcome Message Sent Successfully.");
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void cmbSearchEmployees_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbSearchEmployees.SelectedValue != "0" && cmbSearchEmployees.SelectedValue != "")
            {
                txtEmployeeCode.Text = (cmbSearchEmployees.SelectedItem.FindControl("lblSearchEmployeeDescriptionCode") as Label).Text;
                txtEmployeeName.Text = "";

                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else
            {
                cmbSearchEmployees.SelectedValue = "0";
                ajxmngr.Alert("Please Select Employee");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSearchEmployees);
            }
        }

        protected void txtRecord_top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_top.Text;
        }
        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_top.Text = txtRecord.Text;
        }

        protected void chkPerformanceBonusApplicable_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPerformanceBonusApplicable.Checked)
            {
                lblPerformanceBonusAmt.Font.Bold = true;
                txtPerformanceBonusAmt.Text = "";
                txtPerformanceBonusAmt.Enabled = true;
            }
            else
            {
                lblPerformanceBonusAmt.Font.Bold = false;
                txtPerformanceBonusAmt.Text = "";
                txtPerformanceBonusAmt.Enabled = false;
            }
        }

        protected void txtOfficialemailid_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            if (BL_Common.Form_Common_Method.Email_Validation_API(txtOfficialemailid.Text.Trim(), objLogin_Information.MailBoxLayerApiKey) == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOfficialemailid);
                ajxmngr.Alert("Please Enter Official Valid Email ID : " + txtOfficialemailid.Text);
                txtOfficialemailid.Text = "";
                return;
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPersonalemailid);
            }

        }

        protected void txtPersonalemailid_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Email_Validation_API(txtPersonalemailid.Text.Trim(), objLogin_Information.MailBoxLayerApiKey) == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPersonalemailid);
                ajxmngr.Alert("Please Enter Personal Valid Email ID : " + txtPersonalemailid.Text);
                txtPersonalemailid.Text = "";
                return;
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkHandlesDeliveryResponsibility);
            }

        }

        protected void cmbCategory_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbCategory.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSubCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSubCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 2, cmbCategory.SelectedValue, 0);
                //cmbSubCategory1.SelectedValue = "0";
                //cmbSubCategory1.Items.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSubCategory);
            }
            else
            {
                cmbSubCategory.SelectedValue = "0";
                cmbSubCategory.Items.Clear();
                //cmbSubCategory1.SelectedValue = "0";
                //cmbSubCategory1.Items.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCategory);
            }
        }

        protected void cmbSubCategory_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbSubCategory.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSubCategory1, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_EmployeeSubcategory1, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 3, 0, 0);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSubCategory1);
            }
            else
            {
                cmbSubCategory1.SelectedValue = "0";
                cmbSubCategory1.Items.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSubCategory);
            }
        }


        protected void imglnkRegionalHeadCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRegionalHeadCode_TextChanged(sender, e);
        }




        protected void txtRegionalHeadCode_TextChanged(object sender, EventArgs e)
        {
            DataRow SQL_MyDataRow = null;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtRegionalHeadCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRegionalHeadCode.ID,
                out SQL_MyDataRow, (byte)BL_Common.Common.Enum_SituationID.Thirteen, Convert.ToInt32(hdfRegionalHeadID.Value == "" ? "0" : hdfRegionalHeadID.Value), 0, 0
                , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                );


            hdfRegionalHeadID.Value = SQL_MyDataRow["ID"].ToString();
            txtRegionalHeadCode.Text = SQL_MyDataRow["Code"].ToString();
            txtRegionalHeadDescription.Text = SQL_MyDataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfRegionalHeadID.Value != "")
            {
            }
            else
            {
            }
            ViewState["ImageButtonClicked"] = false;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRegionalHeadCode);
        }

        protected void cmbSubCategory1_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbSubCategory1.SelectedValue == "13")
            {
                hdfRegionalHeadID.Value = "";
                txtRegionalHeadCode.Text = "";
                txtRegionalHeadDescription.Text = "";
                txtRegionalHeadCode.Enabled = true;
                txtRegionalHeadDescription.Enabled = true;
                imglnkRegionalHeadCode.Enabled = true;
            }
            else
            {
                hdfRegionalHeadID.Value = "";
                txtRegionalHeadCode.Text = "";
                txtRegionalHeadDescription.Text = "";
                txtRegionalHeadCode.Enabled = false;
                txtRegionalHeadDescription.Enabled = false;
                imglnkRegionalHeadCode.Enabled = false;
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
        }

        protected void lnkbtnEmployeeLeaves_Click(object sender, EventArgs e)
        {
            if(chkIsLeaveApplicable.Checked ==false ) 
            {
                ajxmngr.Alert("Please Checked IsLeaveApplicable For Employee.");
                return ;
            }else if(cmbSalaryBaseOn.SelectedValue == "3") //salary Base on Month
            {
                ajxmngr.Alert("Please Checked Leave Can not be Add For Employee type SalaryBase On Monthly.");
                return;
            }
            else
            {
                var EmpName = (ViewState["FullName"]).ToString().Trim();
                string EmpnametoSendOtherPage = Regex.Replace(EmpName, "[^a-zA-Z0-9_]+", " ");
               // ViewState["FullName"] = replacestr;
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), "Javascript", "javascript:pg_PP_MEmployee_Leave('" + hdfEmployeeID.Value + "' ,'" + txtEmployeeCode.Text + "','" + EmpnametoSendOtherPage + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee) + "'); ", true); ;
            }
            
        }
    }
}