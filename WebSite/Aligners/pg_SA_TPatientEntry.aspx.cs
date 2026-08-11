using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Telerik.Web.UI.Grid;
using System.Collections;
using Telerik.Web.UI;
using CrystalDecisions.CrystalReports.Engine;
using AjaxControlToolkit;
using RestSharp;

namespace DentaSoft.Aligners
{
    public partial class pg_SA_TPatientEntry : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_TPatientEntry = 0;

        //*** Changes required if module is different   
        WS_DentaSoft.WS_Aligners objWS_Aligners;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        //WS_DentaSoft.WS_Logistic objWS_Logistic;


        int pvarDataSet_RowCounter;



        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvNumberingSystem.ErrorMessage = ("Please Select Numbering System.");
                rqfvOrganizationunit.ErrorMessage = ("Please Provide Organization Unit.");
                rqfvPatientEntryNo.ErrorMessage = ("Please Provide Patient Entry No.");
                rqfvTransactionDate.ErrorMessage = ("Please Provide Transaction Date.");
                rqfvCustomerCode.ErrorMessage = ("Please Provide Customer.");
                rqfvBranchCode.ErrorMessage = ("Please Provide Office.");
                rqfvDoctorCode.ErrorMessage = ("Please Provide Doctor.");
               // rqfvPatient.ErrorMessage = ("Please Provide Patient.");
                rqfvGender.ErrorMessage = ("Please Select Gender.");
                rqfvFirstName.ErrorMessage = ("Please Provide First Name.");
                rqfvLastName.ErrorMessage = ("Please Provide Last Name.");
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["SA_TPatientEntry_DataSet"] as DataSet) == null ? null : (ViewState["SA_TPatientEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_TPatientEntry]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SA_TPatientEntry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SA_TPatientEntry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #endregion



        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtPatientEntryNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                }
            }
            else if (sender == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtPatientEntryNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                }
            }
            else if (sender == txtPatientEntryNo)
            {
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtPatientEntryNo.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                }
            }
            else if (sender == dtpTransactionDate)
            {
                if (dtpTransactionDate.SelectedDate == null)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                }

                else if (txtRemark.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }

            }

            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            }
        }

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter)
        {
            DataSet Sql_MyDataSet_Detail = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_Aligners = new WS_DentaSoft.WS_Aligners();
            try
            {
                pvarDataSet_RowCounter = varRowCounter;

                //*** Screen wise changes
                ViewState["PatientID"] = (ViewState["SA_TPatientEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["PatientID"].ToString();
                ViewState["ModuleReferenceID"] = (ViewState["SA_TPatientEntry_DataSet"] as DataSet).Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                hdfOrganizationunitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationunitdescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();

                // Added by Sudhir
                bool FinancialYearClose_New = BL_Common.Form_Common_Method.Check_FinancialYearClose_New_OR_Not(Convert.ToInt16(ViewState["ModuleReferenceID"]));
                objLogin_Information.FinancialYearClose_New = FinancialYearClose_New;
                // End

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                cmbNumberingSystem.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);

                cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                txtNumberingTypeDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["NumberingSystemDetailCode"].ToString();
                cmbNumberingSystem.Enabled = false;
                Set_Numbering_System_ViewState();

                txtPatientEntryNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["TransactionNo"].ToString();

                dtpTransactionDate.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["TransactionDate"].ToString()).ToShortDateString()));

                hdfCustomerID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                txtCustomerDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                hdfBranchID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["BranchID"].ToString();
                txtBranchCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["BranchCode"].ToString();
                txtBranch.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["Branch"].ToString();
                txtDoctorCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["Doctor"].ToString();
                hdfDoctorID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["DoctorID"].ToString();

                txtPatient.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["Patient"].ToString();
                txtFirstName.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["FirstName"].ToString();
                txtLastName.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["LastName"].ToString();
                txtAge.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["Age"].ToString();

                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["Remark"].ToString();


                string strGender = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["Gender"].ToString();
                if (strGender.Trim() == "F")
                    rblistGender.SelectedIndex = 1;
                else if (strGender.Trim() == "M")
                    rblistGender.SelectedIndex = 0;
                else
                    rblistGender.SelectedIndex = -1;


                string varErrorMsg = "";
                varErrorMsg = objWS_Aligners.Check_Patient_Validation(Convert.ToInt32(ViewState["PatientID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), 1);
                if (varErrorMsg != "")
                {
                    txtCustomerCode.ReadOnly = true;
                    imgCustomerCode.Enabled = false;
                    txtBranchCode.ReadOnly = true;
                    imgbtnBranchCode.Enabled = false;
                    txtDoctorCode.ReadOnly = true;
                    imgbtnDoctor.Enabled = false;
                    rblistGender.Enabled = false;
                    txtPatient.Enabled = false;
                    txtFirstName.Enabled = false;
                    txtLastName.Enabled = false;
                    txtAge.Enabled = false;
                    txtRemark.Enabled = false;
                }
                else
                {
                    txtCustomerCode.ReadOnly = false;
                    imgCustomerCode.Enabled = true;
                    txtBranchCode.ReadOnly = false;
                    imgbtnBranchCode.Enabled = true;
                    txtDoctorCode.ReadOnly = false;
                    imgbtnDoctor.Enabled = true;
                    rblistGender.Enabled = true;
                    txtPatient.Enabled = true;
                    txtFirstName.Enabled = true;
                    txtLastName.Enabled = true;
                    txtAge.Enabled = true;
                    txtRemark.Enabled = true;
                }



                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());


                ActivateRelatedButtons();

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows.Count.ToString());
                txtPatient.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryNo);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            finally
            {
                Sql_MyDataSet = null;
                objLogin_Information = null;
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
                Sql_MyDataSet = (DataSet)ViewState["SA_TPatientEntry_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"] = cmbNumberingSystem.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailCode"] = txtNumberingTypeDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationunitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationunitdescription.Text.Trim();

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["TransactionNo"] = txtPatientEntryNo.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["TransactionDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpTransactionDate.SelectedDate.ToString());

                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["Patient"] = txtFirstName.Text.Trim() + " " + txtLastName.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["FirstName"] = txtFirstName.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["LastName"] = txtLastName.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["Age"] = txtAge.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["Gender"] = rblistGender.SelectedItem != null ? rblistGender.SelectedItem.Value : "";
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["CustomerID"] = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomerDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["BranchID"] = Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["BranchCode"] = txtBranchCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["Branch"] = txtBranch.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["Doctor"] = txtDoctorCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["DoctorID"] = hdfDoctorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctorID.Value;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["SA_TPatientEntry_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingSystem.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                if (cmbNumberingSystem.Items.Count == 1 && cmbNumberingSystem.Items[0].Text == "")
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion

        #region Set_Default_OU_Value

        protected void Set_Default_OU_Value()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                rqfvOrganizationunit.Enabled = false;
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationunitdescription.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationunitID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                }
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationunitdescription.Text = "";
                hdfOrganizationunitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;
            }
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            Set_Value_To_DateTime_Controls();
            Set_Default_OU_Value();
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

                txtNumberingTypeDescription.Text = "";
                txtPatientEntryNo.Text = "";
                hdfPatientEntryID.Value = "";
                txtRemark.Text = "";
                dtpTransactionDate.SelectedDate = null;
                ViewState["PatientID"] = 0;
                ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;

                ViewState["AutomaticNumberingSystem"] = false;
                lblPatientEntryNo.Font.Bold = true;
                rqfvPatientEntryNo.Enabled = true;
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                hdfBranchID.Value = "";
                txtBranchCode.Text = "";
                txtBranch.Text = "";
                hdfDoctorID.Value = "";
                txtDoctorCode.Text = "";
                txtPatient.Text = "";
                txtFirstName.Text = "";
                txtLastName.Text = "";
                txtAge.Text = "";
                txtRemark.Text = "";
                rblistGender.SelectedIndex = -1;
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                lnkbtnScanDocument.Enabled = false;
                lnkbtnAddProduct.Enabled = false;
                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationunitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationunitdescription.Text = "";

                    cmbNumberingSystem.Items.Clear();
                    txtNumberingTypeDescription.Text = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationunit.Enabled = true;
                }
                else
                {
                    cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        cmbNumberingSystem.SelectedValue = Convert.ToString(ViewState["DefaultNumberingSystemValue"]);
                        txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    }
                }
                else
                {
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                }

                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    rqfvPatientEntryNo.Enabled = false;
                }
                else
                {
                    rqfvPatientEntryNo.Enabled = true;
                }

                txtCustomerCode.ReadOnly = false;
                imgCustomerCode.Enabled = true;
                txtBranchCode.ReadOnly = false;
                imgbtnBranchCode.Enabled = true;
                txtDoctorCode.ReadOnly = false;
                imgbtnDoctor.Enabled = true;
                cmbNumberingSystem.Enabled = true;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";


                lblRecord.Text = "";
                txtRecord.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["SA_TPatientEntry_DataAdapter"] = null;
                ViewState["SA_TPatientEntry_DataSet"] = null;


            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        #endregion



        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_Aligners = new WS_DentaSoft.WS_Aligners();

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            DataSet SQL_MyDataSet_CostCenterDetail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            try
            {
                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                if (BL_Common.Form_Common_Method.TransactionDate_Validation_New(Session, ajxmngr, lblTransactionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpTransactionDate.SelectedDate.ToString())), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objWS_Aligners = null;

                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion 

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            if ((cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (cmbNumberingSystem.SelectedValue == ""))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
            }
            else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = false;
                lblPatientEntryNo.Font.Bold = true;
                lblPatientEntryNo.Font.Italic = true;
                rqfvPatientEntryNo.Enabled = true;
            }
            else
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblPatientEntryNo.Font.Bold = false;
                lblPatientEntryNo.Font.Italic = false;
                rqfvPatientEntryNo.Enabled = false;
            }
            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationunit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry, txtPatientEntryNo, txtPatientEntryNo.ID, imgbtnPatientEntryNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtDoctorCode, txtDoctorCode.ID, imgbtnDoctor.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtBranchCode, txtBranchCode.ID, imgbtnBranchCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingTypeDescription, txtNumberingTypeDescription.ID, "NOBUTTON", "", 0, "", (short)BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry);

        }
        #endregion

        #region Set DateTime Controls
        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpTransactionDate.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString()));
        }
        #endregion

        //Grid New Code


        #region Update_Record
        private int Update_Record(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            objWS_Aligners = new WS_DentaSoft.WS_Aligners();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varError_Number = 0;
            try
            {
                //$$$ If Screen is in edit mode then update record

                DataSet Sql_MyDataSet = new DataSet();
                Sql_MyDataSet = (DataSet)ViewState["SA_TPatientEntry_DataSet"];

                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes for parameters


                varError_Number = objWS_Aligners.SA_TPatientEntry_Update(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["PatientID"]),
                                                                                Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["ReferenceID"]),
                                                                                Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                                                                                Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                                                                                txtPatientEntryNo.Text.Trim(), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpTransactionDate.SelectedDate.ToString())),
                                                                                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                                                                Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                                                                                Convert.ToInt32(hdfDoctorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctorID.Value),
                                                                                txtFirstName.Text + " " + txtLastName.Text, txtFirstName.Text.Trim(), txtLastName.Text.Trim(),
                                                                                Convert.ToInt32(txtAge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAge.Text),
                                                                                txtRemark.Text.Trim(), rblistGender.SelectedItem != null ? rblistGender.SelectedItem.Value : "",
                                                                                Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), objLogin_Information.LoginUserID); Sql_MyDataSet = null;

                //$$$ If update into database is sucessful
                if (varError_Number == 0)
                {

                    //$$$ If update into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        Set_Control_Value_From_DataSet((ViewState["SA_TPatientEntry_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                }
                //$$$ If update into database is not sucessful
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
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

                varError_Number = -1;
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                else if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            finally
            {
                objWS_Aligners = null;
            }
            return varError_Number;
        }
        #endregion

        #region Insert_Record
        private int Insert_Record(BL_Common.Common.Enum_Operation_Button enum_Operation_Button, out string varPatientEntryNo)
        {
            objWS_Aligners = new WS_DentaSoft.WS_Aligners();

            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //$$$ If Screen is in insert mode then insert record
                //*** Screen wise changes for parameters

                varError_Number = objWS_Aligners.SA_TPatientEntry_Insert(
                                 objLogin_Information.LoginReferenceID,
                                 objLogin_Information.LoginRoleTypeID,
                                 Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                                 Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                                 txtPatientEntryNo.Text.Trim(),
                                 Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpTransactionDate.SelectedDate.ToString())),
                                 txtRemark.Text.Trim(),
                                 Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                 Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                                 Convert.ToInt32(hdfDoctorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctorID.Value),
                                 txtFirstName.Text + " " + txtLastName.Text, txtFirstName.Text.Trim(), txtLastName.Text.Trim(),
                                 Convert.ToInt32(txtAge.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAge.Text),
                                 rblistGender.SelectedItem != null ? rblistGender.SelectedItem.Value : "",
                                 Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), objLogin_Information.LoginUserID, out varPatientEntryNo);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {


                    if (Convert.ToBoolean(ConfigurationManager.AppSettings["Chat_21Applicable"]) == true)
                    {
                        try
                        {

                            Cometchat_Activity(varPatientEntryNo.Trim(), 22001);
                        }
                        catch (Exception ex)
                        {
                            ajxmngr.Alert(ex.Message);
                            //
                            throw;
                        }
                    }

                    ViewState["TransactionNo"] = varPatientEntryNo;
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(null, null);
                    // BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    //ViewState["ConfirmationPostBack_Save"] = true;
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
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                varError_Number = -1;
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            finally
            {
                objWS_Aligners = null;
                objLogin_Information = null;
                varPatientEntryNo = "";
            }
            return varError_Number;
        }
        #endregion


        public void Cometchat_Activity(string varImpNo, int SSCID)
        {
            // Comet chat API call
            var client = new RestClient(Convert.ToString(ConfigurationManager.AppSettings["API_URL"]) + "/Mobile/Cometchat_Chat");
            //  var client = new RestClient(Convert.ToString("https://localhost:44354/api") + "/Mobile/Cometchat_Chat");

            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AlwaysMultipartFormData = true;
            request.AddParameter("Cometchat", "{\"TransactionNumber\":\"" + varImpNo + "\",\"SSCID\":\"" + SSCID + "\",\"Notify\":\"" + false + "\"}");
            IRestResponse response = client.Execute(request);
            Console.WriteLine(response.Content);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_Aligners = new WS_DentaSoft.WS_Aligners();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Aligners.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["SA_TPatientEntry_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;


                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["PatientID"] = 0;
                    ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["AuthorizationBy"] = 0;
                    ViewState["AuthorizationDate"] = null;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["oldImpressionNo_Confirmation"] = false;

                    ViewState["DefaultNumberingSystemValue"] = cmbNumberingSystem.SelectedValue;
                    Set_Default_Value_In_Controls();

                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Set_Validator_Error_Message();
                    Set_Operation_Button();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_Aligners = null;
                    objLogin_Information = null;
                }
            }
        }

        #region Operation Button


        protected void btnSave_Click(object sender, EventArgs e)
        {
            objWS_Aligners = new WS_DentaSoft.WS_Aligners();

            if (Page.IsValid)
            {
                int varError_Number = 0;
                string varPatientEntryNo = "";

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        varError_Number = Update_Record(BL_Common.Common.Enum_Operation_Button.Save);
                        if (varError_Number == 0)
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                    }
                    else
                    {
                        if (Convert.ToBoolean(ViewState["oldImpressionNo_Confirmation"]) == false)
                        {
                            int varReferenceCustomerID = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
                            //string varPatient = txtPatient.Text;
                            string varPatient = txtFirstName.Text+" " +txtLastName.Text;
                            string varoldImpressionNo = "";
                            varoldImpressionNo = BL_Common.Form_Common_Method.Customer_Patient_exit(varReferenceCustomerID, varPatient, 1);
                            if (varoldImpressionNo != "")
                            {
                                BL_Common.Error_Message.ShowConfirm("Patient Entry No. : " + varoldImpressionNo + " Already Exist With Same Customer and Patient if you want continue then click ok button.", btnSave.ID, hdfSoftwareSubComponentID.ID);
                                ViewState["oldImpressionNo_Confirmation"] = true;
                                return;
                            }
                        }

                        if (Convert.ToBoolean(ViewState["oldImpressionNo_Confirmation"]) == true)
                        {
                            ViewState["oldImpressionNo_Confirmation"] = false;
                            if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                            {
                                hdfSoftwareSubComponentID.Value = "";
                                return;
                            }
                        }

                        varError_Number = Insert_Record(BL_Common.Common.Enum_Operation_Button.Save, out varPatientEntryNo);

                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Aligners = new WS_DentaSoft.WS_Aligners();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Aligners.SA_TPatientEntry_Search(0, 0, 0, objLogin_Information.LoginReferenceID, objLogin_Information.LoginUserID, Convert.ToString(ViewState["TransactionNo"]).Trim(), objLogin_Information.NullDate,
                                                                                "", 0, 0, 0, "","","", out Sql_MyDataSet, out SQL_MyDataAdapter);


                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Aligners.SA_TPatientEntry_Search(0, Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                                                                                Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                                                                              objLogin_Information.LoginReferenceID, objLogin_Information.LoginUserID, txtPatientEntryNo.Text.Trim(),
                                                                                Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpTransactionDate.SelectedDate.ToString()))),
                                                                                txtRemark.Text.Trim(),
                                                                                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                                                                Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                                                                                Convert.ToInt32(hdfDoctorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctorID.Value),
                                                                                txtPatient.Text.Trim(), txtFirstName.Text.Trim(), txtLastName.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["SA_TPatientEntry_DataSet"] = Sql_MyDataSet;
                    Session["SA_TPatientEntry_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString());
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_Aligners = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["SA_TPatientEntry_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);
                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["SA_TPatientEntry_DataSet"] = Sql_MyDataSet;
                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    }
                }
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;

                SQL_MyDataAdapter = null;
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        #endregion

        #region Nevigation Button

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet((ViewState["SA_TPatientEntry_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet((ViewState["SA_TPatientEntry_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["SA_TPatientEntry_DataSet"];


                varMoveToRecordCounter = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet((ViewState["SA_TPatientEntry_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                    Set_Operation_Button();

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Search Component

        protected void imgbtnPatientEntryNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPatientEntryNo_textChanged(sender, e);
        }

        protected void txtPatientEntryNo_textChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Aligners, (short)BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry, txtPatientEntryNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPatientEntryNo.ID, out My_DataRow, 0, objLogin_Information.LoginReferenceID, txtPatientEntryNo.Text.Trim(), objLogin_Information.NullDate, 0,
                     Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value));
                if (My_DataRow["ID"].ToString() != "")
                {
                    ViewState["TransactionNo"] = "";
                    hdfPatientEntryID.Value = My_DataRow["ID"].ToString();
                    txtPatientEntryNo.Text = My_DataRow["TransactionNumber"].ToString();
                    ViewState["TransactionNo"] = txtPatientEntryNo.Text;
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                ViewState["ImageButtonClicked"] = false;
            }

            Set_Focus_To_Next_Control(txtPatientEntryNo);
        }

        protected void imgbtnOrganizationunit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }



        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;

            Set_Numbering_System_ViewState();
        }
        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationunitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationunitdescription.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationunitID.Value != "")
            {

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    Set_Focus_To_Next_Control(sender as Control);
                }
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                hdfBranchID.Value = "";
                txtBranchCode.Text = "";
                txtBranch.Text = "";
                hdfDoctorID.Value = "";
                txtDoctorCode.Text = "";
                txtPatient.Text = "";
                txtFirstName.Text = "";
                txtLastName.Text = "";
                txtAge.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }
        #endregion

        #region ActivateRelatedButtons()
        private void ActivateRelatedButtons()
        {
            short varModuleSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_FolderID.Patient_Entry_Images);
            lnkbtnScanDocument.Enabled = true;
            if (lnkbtnScanDocument.Enabled == true)
            {
                //lnkbtnScanDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + txtPatientEntryNo.Text.Trim() + "','" + true + "');");
                lnkbtnScanDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + txtPatientEntryNo.Text.Trim() + "','" + true + "'," + varModuleSoftwareSubComponentID + ");");
            }
            lnkbtnAddProduct.Enabled = true;
            if (lnkbtnAddProduct.Enabled == true)
            {
                lnkbtnAddProduct.Attributes.Add("OnClick", "Open_PatientEntry_ProductDetail(" + Convert.ToInt16(ViewState["PatientID"]) + "," + Convert.ToInt16(ViewState["ModuleReferenceID"]) + ",'" + txtPatientEntryNo.Text.Trim() + "');");
            }
        }
        #endregion

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
        }
        #endregion


        // cost center related code......


        //>>>>>>.

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                //By Vikram
                #region ForNumberingSystem

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForNumberingSystem:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingSystem.ID, false);

                        if (Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) != 0)
                        {
                            Search_For_NumberingSystem();
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }

                    }
                    break;

                #endregion

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {

                        //if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        //{
                        //    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                        //    if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                        //    {
                        //        txtPatientEntryNo.Text = ViewState["TransactionNo"].ToString();
                        //        ViewState["Search_From_TextChange"] = true;
                        //        btnSearch_Click(sender, e);

                        //    }
                        //    else
                        //    {
                        //        Clear_Page_Control(true);
                        //        Set_Operation_Button();

                        //    }
                        //    ViewState["TransactionNo"] = "";
                        //    ViewState["ConfirmationPostBack_Save"] = false;
                        //    hdfSoftwareSubComponentID.Value = "";
                        //}

                        //============================================\\
                        if (Convert.ToBoolean(ViewState["oldImpressionNo_Confirmation"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                btnSave_Click(null, null);
                            }
                            else
                            {
                                btnClear_Click(null, null);
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnClear.ID.ToString(), false);
                            ViewState["oldImpressionNo_Confirmation"] = false;
                        }
                        //============================================\\

                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry);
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch_ForJobEntry:
                                    {

                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(null);

                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDescription);
                                            varControlArrayList.Add(hdfBranchID);
                                            varControlArrayList.Add(txtBranchCode);
                                            varControlArrayList.Add(txtBranch);
                                            varControlArrayList.Add(txtDoctorCode);
                                            varControlArrayList.Add(hdfDoctorID);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null); // PRODUCT
                                            varControlArrayList.Add(null);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_44, varSearchComponent.Length);

                                            if (hdfCustomerID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryNo);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                                            }
                                            string varErrorMsg = "";
                                            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) > 0)
                                            {
                                                varErrorMsg = objWS_ProductionPlanning.Check_SD_MCustomer_Credit_Block_New(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), objLogin_Information.LoginCompanyID, 0);
                                                if (varErrorMsg != "")
                                                {
                                                    hdfCustomerID.Value = "";
                                                    txtCustomerCode.Text = "";
                                                    txtCustomerDescription.Text = "";
                                                    hdfBranchID.Value = "";
                                                    txtBranchCode.Text = "";
                                                    txtBranch.Text = "";
                                                    hdfDoctorID.Value = "";
                                                    txtDoctorCode.Text = "";
                                                    ajxmngr.Alert(varErrorMsg);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                    return;
                                                }
                                            }
                                            if (hdfBranchID.Value != "" && hdfBranchID.Value != "0")
                                            {
                                                txtDoctorCode_Search(sender, e);
                                            }

                                            else
                                            {
                                                hdfBranchID.Value = "";
                                                txtBranchCode.Text = "";
                                                txtBranch.Text = "";
                                                txtBranchCode.ReadOnly = false;
                                                imgbtnBranchCode.Enabled = true;
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDoctorCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDoctorID);
                                            varControlArrayList.Add(txtDoctorCode);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                            if (hdfDoctorID.Value != "")
                                            {

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatient);
                                            }
                                            else
                                            {

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                    {
                                        if (varSearchComponent[2].ToString() == txtBranchCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfBranchID);
                                            varControlArrayList.Add(txtBranchCode);
                                            varControlArrayList.Add(txtBranch);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfBranchID.Value != "")
                                            {
                                                if (hdfBranchID.Value != "" && hdfBranchID.Value != "0")
                                                    txtDoctorCode_Search(sender, e);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                                            }
                                            else
                                            {
                                                hdfDoctorID.Value = "";
                                                txtDoctorCode.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationunitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationunitdescription);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOrganizationunitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtNumberingTypeDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    Set_Numbering_System_ViewState();
                                                }
                                                else
                                                {
                                                    Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                                }
                                            }
                                            else
                                            {
                                                cmbNumberingSystem.Items.Clear();
                                                txtNumberingTypeDescription.Text = "";
                                                hdfCustomerID.Value = "";
                                                txtCustomerCode.Text = "";
                                                txtCustomerDescription.Text = "";
                                                hdfBranchID.Value = "";
                                                txtBranchCode.Text = "";
                                                txtBranch.Text = "";
                                                hdfDoctorID.Value = "";
                                                txtDoctorCode.Text = "";
                                                txtPatient.Text = "";
                                                txtLastName.Text = "";
                                                txtFirstName.Text = "";
                                                txtAge.Text = "";
                                                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount:

                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPatientEntryNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPatientEntryID);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtPatientEntryNo);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtPatient);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfPatientEntryID.Value != "")
                                            {
                                                ViewState["TransactionNo"] = txtPatientEntryNo.Text;
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                Set_Focus_To_Next_Control(txtPatientEntryNo);
                                            }
                                        }
                                    }
                                    break;
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            /* Reversal Validation */
            DataSet DataSet_Detail = new DataSet();

            objWS_Aligners = new WS_DentaSoft.WS_Aligners();

            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (DataSet)ViewState["SA_TPatientEntry_DataSet"];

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
                int varError_Number = 0;

                try
                {
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows.Count;

                    int varDeletedPateintID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["PatientID"]);
                    int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TPatientEntry].Rows[pvarDataSet_RowCounter]["ReferenceID"]);

                    string varErrorMsg = "";
                    varErrorMsg = objWS_Aligners.Check_Patient_Validation(Convert.ToInt32(varDeletedPateintID), Convert.ToInt32(varReferenceID), 0);
                    if (varErrorMsg != "")
                    {
                        ajxmngr.Alert(varErrorMsg);
                        return;
                    }
                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Aligners.SA_TPatientEntry_Delete(varDeletedPateintID, varReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {


                            if (Convert.ToBoolean(ConfigurationManager.AppSettings["Chat_21Applicable"]) == true)
                            {
                                try
                                {

                                    Cometchat_Activity(txtPatientEntryNo.Text, 22001);
                                }
                                catch (Exception ex)
                                {
                                    ajxmngr.Alert(ex.Message);
                                    //
                                    throw;
                                }
                            }


                            Sql_MyDataSet.AcceptChanges();
                            ViewState["SA_TPatientEntry_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"]);
                                Set_Navigate_Button();

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                            }
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString();
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
                            }
                        }
                    }

                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_Aligners = null;
                    Sql_MyDataSet = null;
                }
            }
        }


        protected void imgbtnDoctor_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDoctorCode_TextChange(sender, e);
        }
        protected void txtDoctorCode_TextChange(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfBranchID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, txtDoctorCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDoctorCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor,
                    objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0,
                    0,//Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), 
                    Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value), "", txtDoctorCode.Text.Trim(), true);
                hdfDoctorID.Value = My_DataRow["ID"].ToString();
                txtDoctorCode.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Description"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatient);

                }
                else
                {

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                }
            }
            else
            {
                ajxmngr.Alert("Please Provide Customer Office");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
            }
        }
        protected void txtDoctorCode_Search(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfBranchID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, txtDoctorCode.Text.Trim(),
                    true, true, txtDoctorCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0,
                   0, //Convert.ToInt32(hdfReferenceCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceCustomerID.Value), 
                    Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value), "", txtDoctorCode.Text.Trim(), true);
                hdfDoctorID.Value = My_DataRow["ID"].ToString();
                txtDoctorCode.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Description"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                }
            }
            else
            {
                ajxmngr.Alert("Please Provide Customer Office");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
            }
        }
        protected void imgbtnBranchCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBranchCode_TextChange(sender, e);
        }
        protected void txtBranchCode_TextChange(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfCustomerID.Value != "")
            {
                DataRow My_DataRow;

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtBranchCode.Text.Trim(), false,
                    Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBranchCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", txtBranchCode.Text.Trim(), 0, true, 0, true);

                hdfBranchID.Value = My_DataRow["ID"].ToString();
                txtBranchCode.Text = My_DataRow["Code"].ToString();
                txtBranch.Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Description"].ToString() != "")
                {
                    if (hdfBranchID.Value != "" && hdfBranchID.Value != "0")
                        txtDoctorCode_Search(sender, e);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                }
                else
                {
                    hdfDoctorID.Value = "";
                    txtDoctorCode.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
                }
            }
            else
            {
                ajxmngr.Alert("Please Provide Customer");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }
        protected void imgCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfOrganizationunitID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch_ForJobEntry, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true,
                   //Convert.ToInt32(hdfParentCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCustomerID.Value)
                   0, 0);
                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomerDescription.Text = My_DataRow["Description"].ToString();

                hdfBranchID.Value = My_DataRow["BranchID"].ToString();
                txtBranchCode.Text = My_DataRow["BranchCode"].ToString();
                txtBranch.Text = My_DataRow["Branch"].ToString();

                hdfDoctorID.Value = My_DataRow["DoctorID"].ToString();
                txtDoctorCode.Text = My_DataRow["Doctor"].ToString();
                string varErrorMsg = "";
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) > 0)
                {
                    varErrorMsg = objWS_ProductionPlanning.Check_SD_MCustomer_Credit_Block_New(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), objLogin_Information.LoginCompanyID, 0);
                    if (varErrorMsg != "")
                    {
                        hdfCustomerID.Value = "";
                        txtCustomerCode.Text = "";
                        txtCustomerDescription.Text = "";

                        hdfBranchID.Value = "";
                        txtBranchCode.Text = "";
                        txtBranch.Text = "";
                        hdfDoctorID.Value = "";
                        txtDoctorCode.Text = "";
                        ajxmngr.Alert(varErrorMsg);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                        return;
                    }
                }


                if (hdfBranchID.Value != "" && hdfBranchID.Value != "0")
                    txtDoctorCode_Search(sender, e);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatient);
            }
            else
            {
                txtCustomerCode.Text = "";
                ajxmngr.Alert("Please Provide Organization Unit");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }
    }
}
