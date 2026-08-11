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
using System.Drawing;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TJobProcess : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TJobProcess = 0;
        const byte pconstDataSet_Table_PP_TJobProcess_Detail = 0;

        const string pconst_JobProcessID = "JobProcessID";
        const string pconst_ReferenceID = "ReferenceID";
        const string pconst_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_OrganizationUnitCode = "OrganizationUnitCode";
        const string pconst_OrganizationUnit = "OrganizationUnit";
        const string pconst_OUCalendarStartingDate = "OUCalendarStartingDate";
        const string pconst_NumberingSystemDetailID = "NumberingSystemDetailID";
        const string pconst_NumberingSystemDetail = "NumberingSystemDetail";
        const string pconst_Transactionnumber = "Transactionnumber";
        const string pconst_TransactionDate = "TransactionDate";
        const string pconst_ReferenceEntryNo = "ReferenceEntryNo";
        const string pconst_EntryDate = "EntryDate";
        const string pconst_DepartmentID = "DepartmentID";
        const string pconst_DepartmentCode = "DepartmentCode";
        const string pconst_Department = "Department";
        const string pconst_ProcessID = "ProcessID";
        const string pconst_ProcessCode = "ProcessCode";
        const string pconst_Process = "Process";
        const string pconst_Impressionno = "Impressionno";
        const string pconst_JobEntryID = "JobEntryID";
        const string pconst_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_IssuedReceivedTypeID = "IssuedReceivedTypeID";
        const string pconst_Remark = "Remark";
        const string pconst_Createdby = "Createdby";
        const string pconst_CreationDate = "CreationDate";
        const string pconst_ModifyBy = "ModifyBy";
        const string pconst_ModificationDate = "ModificationDate";

        const string pconst_grdJobProcessInformation_RowID = "RowID";
        const string pconst_grdJobProcessInformation_Edit = "Edit";
        const string pconst_grdJobProcessInformation_Delete = "Delete";
        const string pconst_grdJobProcessInformation_JobProcessDetailID = "JobProcessDetailID";
        const string pconst_grdJobProcessInformation_ReferenceID = "ReferenceID";
        const string pconst_grdJobProcessInformation_JobProcessID = "JobProcessID";
        const string pconst_grdJobProcessInformation_JobEntryID = "JobEntryID";
        const string pconst_grdJobProcessInformation_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdJobProcessInformation_JobEntryNo = "JobEntryNo#";
        const string pconst_grdJobProcessInformation_ProductID = "ProductID#";
        const string pconst_grdJobProcessInformation_ProductCode = "ProductCode";
        const string pconst_grdJobProcessInformation_Product = "Product";
        const string pconst_grdJobProcessInformation_JobDesignID = "JobDesignID";
        const string pconst_grdJobProcessInformation_JobDesignCode = "JobDesignCode@";
        const string pconst_grdJobProcessInformation_JobDesign = "JobDesign";
        const string pconst_grdJobProcessInformation_EmployeeID = "EmployeeID#";
        const string pconst_grdJobProcessInformation_EmployeeCode = "EmployeeCode@";
        const string pconst_grdJobProcessInformation_Employee = "Employee$";
        const string pconst_grdJobProcessInformation_Unit = "Units";
        const string pconst_grdJobProcessInformation_IsLast = "IsLast";
        const string pconst_grdJobProcessInformation_GivenTime = "GivenTime#";
        const string pconst_grdJobProcessInformation_ReciveTime = "ReciveTime";
        const string pconst_grdJobProcessInformation_Rework1GivenTime = "Rework1GivenTime";
        const string pconst_grdJobProcessInformation_Rework1ReciveTime = "Rework1ReciveTime";
        const string pconst_grdJobProcessInformation_Rework2GivenTime = "Rework2GivenTime";
        const string pconst_grdJobProcessInformation_Rework2ReciveTime = "Rework2ReciveTime";
        const string pconst_grdJobProcessInformation_Rework3GivenTime = "Rework3GivenTime";
        const string pconst_grdJobProcessInformation_Rework3ReciveTime = "Rework3ReciveTime";
        const string pconst_grdJobProcessInformation_Rework4GivenTime = "Rework4GivenTime";
        const string pconst_grdJobProcessInformation_Rework4ReciveTime = "Rework4ReciveTime";
        const string pconst_grdJobProcessInformation_ProcessPlanID = "ProcessPlanID";
        const string pconst_grdJobProcessInformation_ProcessPlanCode = "ProcessPlanCode@";
        const string pconst_grdJobProcessInformation_ProcessPlan = "ProcessPlan";
        const string pconst_grdJobProcessInformation_IssuedReceievedTypeID = "IssuedReceivedTypeID";
        const string pconst_grdJobProcessInformation_ProcessTimeID = "ProcessTimeID";
        const string pconst_grdJobProcessInformation_RequiredDesignWise = "RequiredDesignWise";
        const string pconst_grdJobProcessInformation_LastProcessDoneByEmployeeID = "LastProcessDoneByEmployeeID";
        const string pconst_grdJobProcessInformation_IsRecordToBeSaved = "IsRecordToBeSaved";
        const string pconst_grdJobProcessInformation_Comments = "Comments";
        const string pconst_grdJobProcessInformation_Comments1 = "Comments1";
        const string pconst_grdJobProcessInformation_Createdby = "Createdby";
        const string pconst_grdJobProcessInformation_CreationDate = "CreationDate";
        const string pconst_grdJobProcessInformation_ModifyBy = "ModifyBy";
        const string pconst_grdJobProcessInformation_ModificationDate = "ModificationDate";

        const int pconst_grdJobProcessInformation_ColIndex_RowID = 0;
        const int pconst_grdJobProcessInformation_ColIndex_Edit = 1;
        const int pconst_grdJobProcessInformation_ColIndex_Delete = 2;
        const int pconst_grdJobProcessInformation_ColIndex_JobProcessDetailID = 3;
        const int pconst_grdJobProcessInformation_ColIndex_ReferenceID = 4;
        const int pconst_grdJobProcessInformation_ColIndex_JobProcessID = 5;
        const int pconst_grdJobProcessInformation_ColIndex_JobEntryID = 6;
        const int pconst_grdJobProcessInformation_ColIndex_JobEntryReferenceID = 7;
        const int pconst_grdJobProcessInformation_ColIndex_JobEntryNo = 8;
        const int pconst_grdJobProcessInformation_ColIndex_ProductID = 9;
        const int pconst_grdJobProcessInformation_ColIndex_ProductCode = 10;
        const int pconst_grdJobProcessInformation_ColIndex_Product = 11;
        const int pconst_grdJobProcessInformation_ColIndex_JobDesignID = 12;
        const int pconst_grdJobProcessInformation_ColIndex_JobDesignCode = 13;
        const int pconst_grdJobProcessInformation_ColIndex_JobDesign = 14;
        const int pconst_grdJobProcessInformation_ColIndex_EmployeeID = 15;
        const int pconst_grdJobProcessInformation_ColIndex_EmployeeCode = 16;
        const int pconst_grdJobProcessInformation_ColIndex_Employee = 17;
        const int pconst_grdJobProcessInformation_ColIndex_Unit = 18;
        const int pconst_grdJobProcessInformation_ColIndex_IsLast = 19;
        const int pconst_grdJobProcessInformation_ColIndex_GivenTime = 20;
        const int pconst_grdJobProcessInformation_ColIndex_ReciveTime = 21;
        const int pconst_grdJobProcessInformation_ColIndex_Rework1GivenTime = 22;
        const int pconst_grdJobProcessInformation_ColIndex_Rework1ReciveTime = 23;
        const int pconst_grdJobProcessInformation_ColIndex_Rework2GivenTime = 24;
        const int pconst_grdJobProcessInformation_ColIndex_Rework2ReciveTime = 25;
        const int pconst_grdJobProcessInformation_ColIndex_Rework3GivenTime = 26;
        const int pconst_grdJobProcessInformation_ColIndex_Rework3ReciveTime = 27;
        const int pconst_grdJobProcessInformation_ColIndex_Rework4GivenTime = 28;
        const int pconst_grdJobProcessInformation_ColIndex_Rework4ReciveTime = 29;
        const int pconst_grdJobProcessInformation_ColIndex_ProcessPlanID = 30;
        const int pconst_grdJobProcessInformation_ColIndex_ProcessPlanCode = 31;
        const int pconst_grdJobProcessInformation_ColIndex_ProcessPlan = 32;
        const int pconst_grdJobProcessInformation_ColIndex_IssuedReceievedTypeID = 33;
        const int pconst_grdJobProcessInformation_ColIndex_ProcessTimeID = 34;
        const int pconst_grdJobProcessInformation_ColIndex_RequiredDesignWise = 35;
        const int pconst_grdJobProcessInformation_ColIndex_LastProcessDoneByEmployeeID = 36;
        const int pconst_grdJobProcessInformation_ColIndex_IsRecordToBeSaved = 37;
        const int pconst_grdJobProcessInformation_ColIndex_Comments = 38;
        const int pconst_grdJobProcessInformation_ColIndex_Comments1 = 39;
        const int pconst_grdJobProcessInformation_ColIndex_Createdby = 40;
        const int pconst_grdJobProcessInformation_ColIndex_CreationDate = 41;
        const int pconst_grdJobProcessInformation_ColIndex_ModifyBy = 42;
        const int pconst_grdJobProcessInformation_ColIndex_ModificationDate = 43;

        //*** Changes required if module is different        
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
            try
            {
                //*** Screen wise changes
                rqfvOrganizationUnitCode.ErrorMessage = (ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvTransactionnumber.ErrorMessage = (ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvCurrentDate.ErrorMessage = (ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvDepartmentCode.ErrorMessage = (ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvProcessCode.ErrorMessage = (ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();

                rqfvOrganizationUnitCode_GetDetail.ErrorMessage = (ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDepartmentCode_GetDetail.ErrorMessage = (ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvProcessCode_GetDetail.ErrorMessage = (ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                //$$$ If code generation setting is automatic.
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, txtJobProcessno, txtJobProcessno.ID, imgbtnJobProcessno.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartmentCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, txtProcessCode, txtProcessCode.ID, imgbtnProcessCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtImpressionno, txtImpressionno.ID, imgbtnImpressionno.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, hlnkHelp);
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;
                DateTime varEffectiveFrom;
                DateTime varEffectiveTo;

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblCurrentDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpCurrentDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCurrentDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 1; i <= 10; i++)
                {
                    for (int j = 1; j <= 10; j++)
                    {
                        int pvarDataSet_RowCounter1 = Convert.ToInt32(ViewState["DataSet_RowCounter_Department" + i]);
                        int pvarDataSet_RowCounter2 = Convert.ToInt32(ViewState["DataSet_RowCounter_Department" + j]);

                        int varOUID1;
                        int varOUID2;
                        if (i == varDepartment_SelectedTabIndex)
                        {
                            varOUID1 = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);
                        }
                        else
                        {
                            varOUID1 = Convert.ToInt32((Session["PP_TJobProcess_DataSet_Department" + i] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter1]["OrganizationUnitID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["PP_TJobProcess_DataSet_Department" + i] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter1]["OrganizationUnitID"].ToString());
                        }
                        if (j == varDepartment_SelectedTabIndex)
                        {
                            varOUID2 = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);
                        }
                        else
                        {
                            varOUID2 = Convert.ToInt32((Session["PP_TJobProcess_DataSet_Department" + j] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter2]["OrganizationUnitID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["PP_TJobProcess_DataSet_Department" + j] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter2]["OrganizationUnitID"].ToString());
                        }


                        int varDepartmentID1;
                        int varDepartmentID2;
                        if (i == varDepartment_SelectedTabIndex)
                        {
                            varDepartmentID1 = Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value);
                        }
                        else
                        {
                            varDepartmentID1 = Convert.ToInt32((Session["PP_TJobProcess_DataSet_Department" + i] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter1]["DepartmentID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["PP_TJobProcess_DataSet_Department" + i] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter1]["DepartmentID"].ToString());
                        }
                        if (j == varDepartment_SelectedTabIndex)
                        {
                            varDepartmentID2 = Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value);
                        }
                        else
                        {
                            varDepartmentID2 = Convert.ToInt32((Session["PP_TJobProcess_DataSet_Department" + j] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter2]["DepartmentID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["PP_TJobProcess_DataSet_Department" + j] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter2]["DepartmentID"].ToString());
                        }

                        int varProcessID1;
                        int varProcessID2;
                        if (i == varDepartment_SelectedTabIndex)
                        {
                            varProcessID1 = Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value);
                        }
                        else
                        {
                            varProcessID1 = Convert.ToInt32((Session["PP_TJobProcess_DataSet_Department" + i] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter1]["ProcessID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["PP_TJobProcess_DataSet_Department" + i] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter1]["ProcessID"].ToString());
                        }
                        if (j == varDepartment_SelectedTabIndex)
                        {
                            varProcessID2 = Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value);
                        }
                        else
                        {
                            varProcessID2 = Convert.ToInt32((Session["PP_TJobProcess_DataSet_Department" + j] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter2]["ProcessID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["PP_TJobProcess_DataSet_Department" + j] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter2]["ProcessID"].ToString());
                        }

                        if (i == j || (varOUID2 == 0 && varDepartmentID2 == 0 && varProcessID2 == 0))
                        {
                            continue;
                        }
                        else if (varOUID1 == varOUID2 && varDepartmentID1 == varDepartmentID2 && varProcessID1 == varProcessID2)
                        {

                            if (varOUID1 != 0 && varOUID2 != 0 && varDepartmentID1 != 0 && varDepartmentID2 != 0 && varProcessID1 != 0 && varProcessID2 != 0)
                            {
                                ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                                Update_Into_DataSet(true);
                                rdtabJobProcess.SelectedIndex = i - 1;
                                rdMulPageJobProcess.SelectedIndex = i - 1;
                                ViewState["Department_SelectedTabIndex"] = rdtabJobProcess.SelectedIndex;
                                Set_Control_Value_From_DataSet(true);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }
                if ((grdJobProcessInformation.EditItems.Count != 0) || (grdJobProcessInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobProcessInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess_Detail], pconst_grdJobProcessInformation_JobProcessDetailID, pconst_grdJobProcessInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobProcessInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                DataSet Sql_MyDataSet = (Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] as DataSet);


                if (Sql_MyDataSet != null)
                {
                    int varJobEntryID, varJobEntryreferenceID;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i][pconst_JobProcessID]) == 0 && Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Delete]) == false)
                        {
                            varJobEntryID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i][pconst_JobEntryID]);
                            varJobEntryreferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i][pconst_JobEntryReferenceID]);
                            if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess,
                            varJobEntryID, varJobEntryreferenceID, 1) == true)
                            {
                                ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyNine]["Description"].ToString());
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }




                if ((bool)ViewState["ScreenInEditMode_Department" + varDepartment_SelectedTabIndex] == false)
                {
                    bool varIsRecordToBeSaved = false;
                    for (int i = 0; i < grdJobProcessInformation.Items.Count; i++)
                    {
                        if (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_IsRecordToBeSaved]) == true)
                        {
                            varIsRecordToBeSaved = true;
                        }
                    }
                    if (varIsRecordToBeSaved == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobProcessInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdJobProcessInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess_Detail], pconst_grdJobProcessInformation_ColIndex_JobProcessDetailID, pconst_grdJobProcessInformation_ColIndex_Delete, false, pconst_grdJobProcessInformation_ColIndex_JobEntryNo, pconst_grdJobProcessInformation_ColIndex_ProductID, pconst_grdJobProcessInformation_ColIndex_JobDesignID) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobProcessInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //grid repeated row information Screen wise

                DataRow[] dr = (Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[0].Select("Delete = false");
                if (dr.Length > 0)
                {
                    for (int i = 0; i < dr.Length; i++)
                    {
                        for (int j = 0; j < dr.Length; j++)
                        {
                            if (i != j)
                            {
                                if ((dr[i][pconst_grdJobProcessInformation_JobEntryNo.Remove(pconst_grdJobProcessInformation_JobEntryNo.IndexOf("#"))].ToString() == dr[j][pconst_grdJobProcessInformation_JobEntryNo.Remove(pconst_grdJobProcessInformation_JobEntryNo.IndexOf("#"))].ToString()) && (dr[i][pconst_grdJobProcessInformation_JobEntryReferenceID].ToString() == dr[j][pconst_grdJobProcessInformation_JobEntryReferenceID].ToString()))
                                {
                                    if (dr[i][pconst_grdJobProcessInformation_ProductID.Remove(pconst_grdJobProcessInformation_ProductID.IndexOf("#"))].ToString() == dr[j][pconst_grdJobProcessInformation_ProductID.Remove(pconst_grdJobProcessInformation_ProductID.IndexOf("#"))].ToString())
                                    {
                                        if ((Convert.ToInt32(dr[i][pconst_grdJobProcessInformation_JobDesignID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : dr[i][pconst_grdJobProcessInformation_JobDesignID].ToString()) == 0) || (Convert.ToInt32(dr[j][pconst_grdJobProcessInformation_JobDesignID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : dr[j][pconst_grdJobProcessInformation_JobDesignID].ToString()) == 0))
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                        if (dr[i][pconst_grdJobProcessInformation_JobDesignID].ToString() == dr[j][pconst_grdJobProcessInformation_JobDesignID].ToString())
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                for (int i = 0; i < grdJobProcessInformation.Items.Count; i++)
                {
                    if (Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_ReciveTime]) == false)
                    {
                        if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_GivenTime.Trim('#')]) > Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_ReciveTime]))
                        {
                            ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, i, pconst_grdJobProcessInformation_GivenTime);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_ReciveTime]) == false && Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1GivenTime]) == false)
                    {
                        if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_ReciveTime]) > Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1GivenTime]))
                        {
                            ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, i, pconst_grdJobProcessInformation_ReciveTime);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1GivenTime]) == false && Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1ReciveTime]) == false)
                    {
                        if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1GivenTime]) > Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1ReciveTime]))
                        {
                            ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, i, pconst_grdJobProcessInformation_Rework1GivenTime);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1ReciveTime]) == false && Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2GivenTime]) == false)
                    {
                        if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework1ReciveTime]) > Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2GivenTime]))
                        {
                            ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, i, pconst_grdJobProcessInformation_Rework1ReciveTime);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2GivenTime]) == false && Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2ReciveTime]) == false)
                    {
                        if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2GivenTime]) > Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2ReciveTime]))
                        {
                            ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, i, pconst_grdJobProcessInformation_Rework2GivenTime);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2ReciveTime]) == false && Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3GivenTime]) == false)
                    {
                        if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework2ReciveTime]) > Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3GivenTime]))
                        {
                            ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, i, pconst_grdJobProcessInformation_Rework2ReciveTime);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3GivenTime]) == false && Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3ReciveTime]) == false)
                    {
                        if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3GivenTime]) > Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3ReciveTime]))
                        {
                            ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyOne]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, i, pconst_grdJobProcessInformation_Rework3GivenTime);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3ReciveTime]) == false && Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4GivenTime]) == false)
                    {
                        if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework3ReciveTime]) > Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4GivenTime]))
                        {
                            ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyTwo]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, i, pconst_grdJobProcessInformation_Rework3ReciveTime);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4GivenTime]) == false && Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4ReciveTime]) == false)
                    {
                        if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4GivenTime]) > Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdJobProcessInformation_Rework4ReciveTime]))
                        {
                            ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyThree]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, i, pconst_grdJobProcessInformation_Rework4GivenTime);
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

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet) == null ? null : (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess]), (int)ViewState["DataSet_RowCounter_Department" + varDepartment_SelectedTabIndex], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode_Department" + varDepartment_SelectedTabIndex], true, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(bool varTabClick)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;

                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter_Department" + varDepartment_SelectedTabIndex]);

                ViewState["JobProcessID_Department" + varDepartment_SelectedTabIndex] = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["JobProcessID"].ToString();
                ViewState["ReferenceID_Department" + varDepartment_SelectedTabIndex] = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                hdfOrganizationUnitID.Value = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();

                if ((bool)ViewState["ScreenInEditMode_Department" + varDepartment_SelectedTabIndex] == true)
                {
                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnitCode.Enabled = false;
                    txtDepartmentCode.ReadOnly = true;
                    imgbtnDepartmentCode.Enabled = false;
                    txtProcessCode.ReadOnly = true;
                    imgbtnProcessCode.Enabled = false;
                    btnGetDetail.Enabled = false;
                    cmbNumberingType.Enabled = false;
                    txtImpressionno.Text = "";
                    txtImpressionno.Enabled = false;
                    imgbtnImpressionno.Enabled = false;
                    cmbIssuingReceivedType.Enabled = false;
                }
                else
                {
                    if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    {
                        txtOrganizationUnitCode.ReadOnly = false;
                        imgbtnOrganizationUnitCode.Enabled = true;
                    }
                    txtDepartmentCode.ReadOnly = false;
                    imgbtnDepartmentCode.Enabled = true;
                    txtProcessCode.ReadOnly = false;
                    imgbtnProcessCode.Enabled = true;
                    btnGetDetail.Enabled = true;
                    cmbNumberingType.Enabled = true;
                    txtImpressionno.Enabled = true;
                    imgbtnImpressionno.Enabled = true;
                    cmbIssuingReceivedType.Enabled = true;
                }
                cmbNumberingType.Items.Clear();

                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                }

                cmbNumberingType.SelectedValue = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                txtNumberingType.Text = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"].ToString();

                Set_Numbering_System_ViewState();

                txtJobProcessno.Text = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();

                if ((Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["TransactionDate"] == DBNull.Value)
                {
                    dtpCurrentDate.SelectedDate = null;
                }
                else
                {
                    dtpCurrentDate.SelectedDate = Convert.ToDateTime((Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                }

                txtReferenceEntryNo.Text = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();

                if ((Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["EntryDate"] == DBNull.Value)
                {
                    dtpEntryDate.SelectedDate = null;
                }
                else
                {
                    dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                }

                hdfDepartmentID.Value = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["DepartmentID"].ToString();
                txtDepartmentCode.Text = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["DepartmentCode"].ToString();
                txtDepartment.Text = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["Department"].ToString();

                if ((bool)ViewState["ScreenInEditMode_Department" + varDepartment_SelectedTabIndex] == false)
                {
                    txtProcessCode.Enabled = true;
                    imgbtnProcessCode.Enabled = true;

                    txtImpressionno.Text = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["Impressionno"].ToString();
                    txtImpressionno.Enabled = true;
                    imgbtnImpressionno.Enabled = true;
                }

                hdfProcessID.Value = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["ProcessID"].ToString();
                txtProcessCode.Text = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["ProcessCode"].ToString();
                txtProcess.Text = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["Process"].ToString();

                txtRemark.Text = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                if ((bool)ViewState["ScreenInEditMode_Department" + varDepartment_SelectedTabIndex] == true)
                {
                    // rdtabJobProcess.SelectedTab.Text = txtDepartment.Text + " - " + txtProcess.Text;

                    rdtabJobProcess.SelectedTab.Text = txtOrganizationUnit.Text + " - " + txtProcess.Text;
                    lblCreatedBy.Text = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                    lblModifyBy.Text = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                    lblCreationDate.Text = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                    lblModificationDate.Text = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                    txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                    lblRecord.Text = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows.Count.ToString();
                }
                else
                {
                    lblCreatedBy.Text = "";
                    lblModifyBy.Text = "";
                    lblCreationDate.Text = "";
                    lblModificationDate.Text = "";

                    txtRecord.Text = "";
                    lblRecord.Text = "";
                }

                ViewState["Set_Edit_Delete_Column_Department" + varDepartment_SelectedTabIndex] = true;

                if (varTabClick == false)
                {
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobProcessID_Department" + varDepartment_SelectedTabIndex]), Convert.ToInt32(ViewState["ReferenceID_Department" + varDepartment_SelectedTabIndex]), false, false);
                }
                else
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdJobProcessInformation);
                    grdJobProcessInformation.DataSource = (DataSet)Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex];
                    grdJobProcessInformation.VirtualItemCount = (Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[0].Rows.Count;
                    grdJobProcessInformation.DataBind();
                }
                if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    if ((bool)ViewState["AutomaticNumberingType_Department" + varDepartment_SelectedTabIndex] == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobProcessno);
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(bool IsFromSave, params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;

                ViewState["JobProcessID_Department" + varDepartment_SelectedTabIndex] = 0;

                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User) && IsFromSave == false)
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    hdfOUCalendarStartingDate.Value = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnitCode.Enabled = true;
                    cmbNumberingType.Items.Clear();
                }

                cmbNumberingType.Enabled = true;
                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingType.Text = "";

                txtJobProcessno.Text = "";
                dtpCurrentDate.SelectedDate = null;
                txtReferenceEntryNo.Text = "";
                dtpEntryDate.SelectedDate = null;
                if (IsFromSave == false)
                {
                    hdfDepartmentID.Value = "";
                    txtDepartmentCode.Text = "";
                    txtDepartment.Text = "";
                    hdfProcessID.Value = "";
                    txtProcessCode.Text = "";
                    txtProcess.Text = "";
                }
                txtDepartmentCode.ReadOnly = false;
                imgbtnDepartmentCode.Enabled = true;


                txtProcessCode.ReadOnly = false;
                imgbtnProcessCode.Enabled = true;

                txtImpressionno.Text = "";
                txtImpressionno.Enabled = true;
                imgbtnImpressionno.Enabled = true;

                cmbIssuingReceivedType.Enabled = true;

                txtRemark.Text = "";

                ViewState["ScreenInEditMode_Department" + varDepartment_SelectedTabIndex] = false;

                ViewState["GetDetail_Department" + varDepartment_SelectedTabIndex] = false;

                ViewState["Set_Edit_Delete_Column_Department" + varDepartment_SelectedTabIndex] = true;

                Session["PP_TJobProcess_DataAdapter_Department" + varDepartment_SelectedTabIndex] = null;

                // rdtabJobProcess.SelectedTab.Text = ViewState["TabText_Department"].ToString() + varDepartment_SelectedTabIndex;
                rdtabJobProcess.SelectedTab.Text = txtOrganizationUnit.Text + " - " + txtProcess.Text;
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobProcessID_Department" + varDepartment_SelectedTabIndex]), Convert.ToInt32(ViewState["ReferenceID_Department" + varDepartment_SelectedTabIndex]), false, false);

                ViewState["DataSet_RowCounter_Department" + varDepartment_SelectedTabIndex] = 0;

                for (int i = 1; i < (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[0].Rows.Count; i++)
                {
                    (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[0].Rows[i].Delete();
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        cmbNumberingType.SelectedValue = ViewState["Numbering_System_Default"].ToString();
                        txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    }
                    Set_Value_To_DateTime_Controls();
                }

                Update_Into_DataSet(true);

                btnGetDetail.Enabled = true;

                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }

                Set_Numbering_System_ViewState();

                dtpStartDate.SelectedDate = null;
                dtpEndDate.SelectedDate = null;
                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet(bool varTabClick)
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            DataRow DataSet_Row = null;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;

                Sql_MyDataSet = (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter_Department" + varDepartment_SelectedTabIndex]);

                if (pvarDataSet_RowCounter == -1 && (bool)ViewState["ScreenInEditMode_Department" + varDepartment_SelectedTabIndex] == false)
                {
                    DataSet_Row = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobProcess].NewRow();
                }
                else
                {
                    DataSet_Row = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter];
                }

                DataSet_Row["JobProcessID"] = ViewState["JobProcessID_Department" + varDepartment_SelectedTabIndex];
                DataSet_Row["ReferenceID"] = ViewState["ReferenceID_Department" + varDepartment_SelectedTabIndex];

                DataSet_Row["OrganizationUnitID"] = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);
                DataSet_Row["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                DataSet_Row["OrganizationUnit"] = txtOrganizationUnit.Text.Trim();
                DataSet_Row["OUCalendarStartingDate"] = Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value));

                DataSet_Row["NumberingSystemDetailID"] = Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue);
                DataSet_Row["NumberingSystemDetail"] = txtNumberingType.Text.Trim();

                if ((Convert.ToBoolean(ViewState["AutomaticNumberingType_Department" + varDepartment_SelectedTabIndex]) == false) || (varTabClick == true))
                {
                    DataSet_Row["Transactionnumber"] = txtJobProcessno.Text.Trim();
                }

                if (dtpCurrentDate.SelectedDate == null)
                {
                    DataSet_Row["TransactionDate"] = DBNull.Value;
                }
                else
                {
                    DataSet_Row["TransactionDate"] = dtpCurrentDate.SelectedDate;
                }

                DataSet_Row["ReferenceEntryNo"] = txtReferenceEntryNo.Text.Trim();

                if (dtpEntryDate.SelectedDate == null)
                {
                    DataSet_Row["EntryDate"] = DBNull.Value;
                }
                else
                {
                    DataSet_Row["EntryDate"] = dtpEntryDate.SelectedDate;
                }

                DataSet_Row["DepartmentCode"] = txtDepartmentCode.Text.Trim();
                DataSet_Row["Department"] = txtDepartment.Text.Trim();
                DataSet_Row["DepartmentID"] = Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value);

                DataSet_Row["ProcessCode"] = txtProcessCode.Text.Trim();
                DataSet_Row["Process"] = txtProcess.Text.Trim();
                DataSet_Row["ProcessID"] = Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value);

                DataSet_Row["Impressionno"] = txtImpressionno.Text.Trim();
                DataSet_Row["IssuedReceivedTypeID"] = Convert.ToInt32(cmbIssuingReceivedType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbIssuingReceivedType.SelectedValue);

                DataSet_Row["Remark"] = txtRemark.Text.Trim();

                DataSet_Row["Createdby"] = lblCreatedBy.Text.Trim();
                DataSet_Row["ModifyBy"] = lblModifyBy.Text.Trim();
                if (lblCreationDate.Text.Trim() == "")
                {
                    DataSet_Row["CreationDate"] = DBNull.Value;
                }
                else
                {
                    DataSet_Row["CreationDate"] = Convert.ToDateTime(lblCreationDate.Text);
                }
                if (lblModificationDate.Text.Trim() == "")
                {
                    DataSet_Row["ModificationDate"] = DBNull.Value;
                }
                else
                {
                    DataSet_Row["ModificationDate"] = Convert.ToDateTime(lblModificationDate.Text.Trim());
                }

                if (pvarDataSet_RowCounter == -1)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobProcess_Detail].Rows.Add(DataSet_Row);
                }

                Sql_MyDataSet.AcceptChanges();
                Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] = Sql_MyDataSet;

                ViewState["Department_SelectedTabIndex"] = rdtabJobProcess.SelectedIndex;

                //*** Screen wise changes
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
                int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobProcess].Rows[(int)ViewState["DataSet_RowCounter_Department" + varDepartment_SelectedTabIndex]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Search_Detail_Information

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varJobProcessID, int varReferenceID, bool varGetDetail, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true && varJobProcessID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobProcessInformation);
                    Session["PP_TJobProcess_Detail_Department1"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TJobProcess_Detail_Original_Department1"] = (Session["PP_TJobProcess_Detail_Department1"] as DataSet).Copy();

                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobProcessInformation);
                    Session["PP_TJobProcess_Detail_Department2"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TJobProcess_Detail_Original_Department2"] = (Session["PP_TJobProcess_Detail_Department2"] as DataSet).Copy();

                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobProcessInformation);
                    Session["PP_TJobProcess_Detail_Department3"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TJobProcess_Detail_Original_Department3"] = (Session["PP_TJobProcess_Detail_Department3"] as DataSet).Copy();

                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobProcessInformation);
                    Session["PP_TJobProcess_Detail_Department4"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TJobProcess_Detail_Original_Department4"] = (Session["PP_TJobProcess_Detail_Department4"] as DataSet).Copy();

                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobProcessInformation);
                    Session["PP_TJobProcess_Detail_Department5"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TJobProcess_Detail_Original_Department5"] = (Session["PP_TJobProcess_Detail_Department5"] as DataSet).Copy();

                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobProcessInformation);
                    Session["PP_TJobProcess_Detail_Department6"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TJobProcess_Detail_Original_Department6"] = (Session["PP_TJobProcess_Detail_Department6"] as DataSet).Copy();

                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobProcessInformation);
                    Session["PP_TJobProcess_Detail_Department7"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TJobProcess_Detail_Original_Department7"] = (Session["PP_TJobProcess_Detail_Department7"] as DataSet).Copy();

                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobProcessInformation);
                    Session["PP_TJobProcess_Detail_Department8"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TJobProcess_Detail_Original_Department8"] = (Session["PP_TJobProcess_Detail_Department8"] as DataSet).Copy();

                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobProcessInformation);
                    Session["PP_TJobProcess_Detail_Department9"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TJobProcess_Detail_Original_Department9"] = (Session["PP_TJobProcess_Detail_Department9"] as DataSet).Copy();

                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobProcessInformation);
                    Session["PP_TJobProcess_Detail_Department10"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TJobProcess_Detail_Original_Department10"] = (Session["PP_TJobProcess_Detail_Department10"] as DataSet).Copy();
                }

                if (rdtabJobProcess.SelectedIndex == 0)
                {
                    if (varFromPageLoad == false && varJobProcessID == 0 && varGetDetail == false)
                    {
                        (Session["PP_TJobProcess_Detail_Department1"] as DataSet).Tables[0].Rows.Clear();
                        Session["PP_TJobProcess_Detail_Original_Department1"] = (Session["PP_TJobProcess_Detail_Department1"] as DataSet).Copy();
                    }
                    if (varFromPageLoad == false && varJobProcessID != 0 && varGetDetail == false)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        //Grid New Code
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, varReferenceID, varJobProcessID);
                        Session["PP_TJobProcess_Detail_Department1"] = SQL_MyDataSet_Detail_Information;
                        Session["PP_TJobProcess_Detail_Original_Department1"] = (Session["PP_TJobProcess_Detail_Department1"] as DataSet).Copy();
                    }
                    if (varFromPageLoad == false && varGetDetail == true)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        DataSet Sql_MyDataSet = new DataSet();
                        SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                        SearchResult = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information_For_Product(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, varReferenceID, Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0, 0, 0, 0, 0, txtImpressionno.Text, "", Convert.ToInt32(cmbIssuingReceivedType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbIssuingReceivedType.SelectedValue), true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                        Session["PP_TJobProcess_Detail_Department1"] = Sql_MyDataSet;
                        Session["PP_TJobProcess_Detail_Original_Department1"] = (Session["PP_TJobProcess_Detail_Department1"] as DataSet).Copy();
                        ViewState["Set_Edit_Delete_Column_Department1"] = true;
                        ViewState["GetDetail_Department1"] = true;
                        if (Sql_MyDataSet.Tables[0].Rows.Count == 0)
                        {
                            ViewState["GetDetail_Department1"] = false;
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                        }
                        grdJobProcessInformation.Rebind();
                    }
                }

                if (rdtabJobProcess.SelectedIndex == 1)
                {
                    if (varFromPageLoad == false && varJobProcessID == 0 && varGetDetail == false)
                    {
                        (Session["PP_TJobProcess_Detail_Department2"] as DataSet).Tables[0].Rows.Clear();
                        Session["PP_TJobProcess_Detail_Original_Department2"] = (Session["PP_TJobProcess_Detail_Department2"] as DataSet).Copy();
                    }
                    if (varFromPageLoad == false && varJobProcessID != 0 && varGetDetail == false)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        //Grid New Code
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, varReferenceID, varJobProcessID);
                        Session["PP_TJobProcess_Detail_Department2"] = SQL_MyDataSet_Detail_Information;
                        Session["PP_TJobProcess_Detail_Original_Department2"] = (Session["PP_TJobProcess_Detail_Department2"] as DataSet).Copy();
                    }
                    if (varFromPageLoad == false && varGetDetail == true)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        DataSet Sql_MyDataSet = new DataSet();
                        SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                        SearchResult = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information_For_Product(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, varReferenceID, Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0, 0, 0, 0, 0, txtImpressionno.Text, "", Convert.ToInt32(cmbIssuingReceivedType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbIssuingReceivedType.SelectedValue), true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                        Session["PP_TJobProcess_Detail_Department2"] = Sql_MyDataSet;
                        Session["PP_TJobProcess_Detail_Original_Department2"] = (Session["PP_TJobProcess_Detail_Department2"] as DataSet).Copy();
                        ViewState["Set_Edit_Delete_Column_Department2"] = true;
                        ViewState["GetDetail_Department2"] = true;
                        if (Sql_MyDataSet.Tables[0].Rows.Count == 0)
                        {
                            ViewState["GetDetail_Department2"] = false;
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                        }
                        grdJobProcessInformation.Rebind();
                    }
                }

                if (rdtabJobProcess.SelectedIndex == 2)
                {
                    if (varFromPageLoad == false && varJobProcessID == 0 && varGetDetail == false)
                    {
                        (Session["PP_TJobProcess_Detail_Department3"] as DataSet).Tables[0].Rows.Clear();
                        Session["PP_TJobProcess_Detail_Original_Department3"] = (Session["PP_TJobProcess_Detail_Department3"] as DataSet).Copy();
                    }
                    if (varFromPageLoad == false && varJobProcessID != 0 && varGetDetail == false)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        //Grid New Code
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, varReferenceID, varJobProcessID);
                        Session["PP_TJobProcess_Detail_Department3"] = SQL_MyDataSet_Detail_Information;
                        Session["PP_TJobProcess_Detail_Original_Department3"] = (Session["PP_TJobProcess_Detail_Department3"] as DataSet).Copy();
                    }
                    if (varFromPageLoad == false && varGetDetail == true)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        DataSet Sql_MyDataSet = new DataSet();
                        SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                        SearchResult = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information_For_Product(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, varReferenceID, Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0, 0, 0, 0, 0, txtImpressionno.Text, "", Convert.ToInt32(cmbIssuingReceivedType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbIssuingReceivedType.SelectedValue), true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                        Session["PP_TJobProcess_Detail_Department3"] = Sql_MyDataSet;
                        Session["PP_TJobProcess_Detail_Original_Department3"] = (Session["PP_TJobProcess_Detail_Department3"] as DataSet).Copy();
                        ViewState["Set_Edit_Delete_Column_Department3"] = true;
                        ViewState["GetDetail_Department3"] = true;
                        if (Sql_MyDataSet.Tables[0].Rows.Count == 0)
                        {
                            ViewState["GetDetail_Department3"] = false;
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                        }
                        grdJobProcessInformation.Rebind();
                    }
                }

                if (rdtabJobProcess.SelectedIndex == 3)
                {
                    if (varFromPageLoad == false && varJobProcessID == 0 && varGetDetail == false)
                    {
                        (Session["PP_TJobProcess_Detail_Department4"] as DataSet).Tables[0].Rows.Clear();
                        Session["PP_TJobProcess_Detail_Original_Department4"] = (Session["PP_TJobProcess_Detail_Department4"] as DataSet).Copy();
                    }
                    if (varFromPageLoad == false && varJobProcessID != 0 && varGetDetail == false)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        //Grid New Code
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, varReferenceID, varJobProcessID);
                        Session["PP_TJobProcess_Detail_Department4"] = SQL_MyDataSet_Detail_Information;
                        Session["PP_TJobProcess_Detail_Original_Department4"] = (Session["PP_TJobProcess_Detail_Department4"] as DataSet).Copy();
                    }
                    if (varFromPageLoad == false && varGetDetail == true)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        DataSet Sql_MyDataSet = new DataSet();
                        SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                        SearchResult = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information_For_Product(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, varReferenceID, Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0, 0, 0, 0, 0, txtImpressionno.Text, "", Convert.ToInt32(cmbIssuingReceivedType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbIssuingReceivedType.SelectedValue), true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                        Session["PP_TJobProcess_Detail_Department4"] = Sql_MyDataSet;
                        Session["PP_TJobProcess_Detail_Original_Department4"] = (Session["PP_TJobProcess_Detail_Department4"] as DataSet).Copy();
                        ViewState["Set_Edit_Delete_Column_Department4"] = true;
                        ViewState["GetDetail_Department4"] = true;
                        if (Sql_MyDataSet.Tables[0].Rows.Count == 0)
                        {
                            ViewState["GetDetail_Department4"] = false;
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                        }
                        grdJobProcessInformation.Rebind();
                    }
                }

                if (rdtabJobProcess.SelectedIndex == 4)
                {
                    if (varFromPageLoad == false && varJobProcessID == 0 && varGetDetail == false)
                    {
                        (Session["PP_TJobProcess_Detail_Department5"] as DataSet).Tables[0].Rows.Clear();
                        Session["PP_TJobProcess_Detail_Original_Department5"] = (Session["PP_TJobProcess_Detail_Department5"] as DataSet).Copy();
                    }
                    if (varFromPageLoad == false && varJobProcessID != 0 && varGetDetail == false)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        //Grid New Code
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, varReferenceID, varJobProcessID);
                        Session["PP_TJobProcess_Detail_Department5"] = SQL_MyDataSet_Detail_Information;
                        Session["PP_TJobProcess_Detail_Original_Department5"] = (Session["PP_TJobProcess_Detail_Department5"] as DataSet).Copy();
                    }
                    if (varFromPageLoad == false && varGetDetail == true)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        DataSet Sql_MyDataSet = new DataSet();
                        SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                        SearchResult = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information_For_Product(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, varReferenceID, Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0, 0, 0, 0, 0, txtImpressionno.Text, "", Convert.ToInt32(cmbIssuingReceivedType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbIssuingReceivedType.SelectedValue), true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                        Session["PP_TJobProcess_Detail_Department5"] = Sql_MyDataSet;
                        Session["PP_TJobProcess_Detail_Original_Department5"] = (Session["PP_TJobProcess_Detail_Department5"] as DataSet).Copy();
                        ViewState["Set_Edit_Delete_Column_Department5"] = true;
                        ViewState["GetDetail_Department5"] = true;
                        if (Sql_MyDataSet.Tables[0].Rows.Count == 0)
                        {
                            ViewState["GetDetail_Department5"] = false;
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                        }
                        grdJobProcessInformation.Rebind();
                    }
                }

                if (rdtabJobProcess.SelectedIndex == 5)
                {
                    if (varFromPageLoad == false && varJobProcessID == 0 && varGetDetail == false)
                    {
                        (Session["PP_TJobProcess_Detail_Department6"] as DataSet).Tables[0].Rows.Clear();
                        Session["PP_TJobProcess_Detail_Original_Department6"] = (Session["PP_TJobProcess_Detail_Department6"] as DataSet).Copy();
                    }
                    if (varFromPageLoad == false && varJobProcessID != 0 && varGetDetail == false)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        //Grid New Code
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, varReferenceID, varJobProcessID);
                        Session["PP_TJobProcess_Detail_Department6"] = SQL_MyDataSet_Detail_Information;
                        Session["PP_TJobProcess_Detail_Original_Department6"] = (Session["PP_TJobProcess_Detail_Department6"] as DataSet).Copy();
                    }
                    if (varFromPageLoad == false && varGetDetail == true)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        DataSet Sql_MyDataSet = new DataSet();
                        SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                        SearchResult = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information_For_Product(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, varReferenceID, Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0, 0, 0, 0, 0, txtImpressionno.Text, "", Convert.ToInt32(cmbIssuingReceivedType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbIssuingReceivedType.SelectedValue), true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                        Session["PP_TJobProcess_Detail_Department6"] = Sql_MyDataSet;
                        Session["PP_TJobProcess_Detail_Original_Department6"] = (Session["PP_TJobProcess_Detail_Department6"] as DataSet).Copy();
                        ViewState["Set_Edit_Delete_Column_Department6"] = true;
                        ViewState["GetDetail_Department6"] = true;
                        if (Sql_MyDataSet.Tables[0].Rows.Count == 0)
                        {
                            ViewState["GetDetail_Department6"] = false;
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                        }
                        grdJobProcessInformation.Rebind();
                    }
                }

                if (rdtabJobProcess.SelectedIndex == 6)
                {
                    if (varFromPageLoad == false && varJobProcessID == 0 && varGetDetail == false)
                    {
                        (Session["PP_TJobProcess_Detail_Department7"] as DataSet).Tables[0].Rows.Clear();
                        Session["PP_TJobProcess_Detail_Original_Department7"] = (Session["PP_TJobProcess_Detail_Department7"] as DataSet).Copy();
                    }
                    if (varFromPageLoad == false && varJobProcessID != 0 && varGetDetail == false)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        //Grid New Code
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, varReferenceID, varJobProcessID);
                        Session["PP_TJobProcess_Detail_Department7"] = SQL_MyDataSet_Detail_Information;
                        Session["PP_TJobProcess_Detail_Original_Department7"] = (Session["PP_TJobProcess_Detail_Department7"] as DataSet).Copy();
                    }
                    if (varFromPageLoad == false && varGetDetail == true)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        DataSet Sql_MyDataSet = new DataSet();
                        SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                        SearchResult = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information_For_Product(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, varReferenceID, Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0, 0, 0, 0, 0, txtImpressionno.Text, "", Convert.ToInt32(cmbIssuingReceivedType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbIssuingReceivedType.SelectedValue), true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                        Session["PP_TJobProcess_Detail_Department7"] = Sql_MyDataSet;
                        Session["PP_TJobProcess_Detail_Original_Department7"] = (Session["PP_TJobProcess_Detail_Department7"] as DataSet).Copy();
                        ViewState["Set_Edit_Delete_Column_Department7"] = true;
                        ViewState["GetDetail_Department7"] = true;
                        if (Sql_MyDataSet.Tables[0].Rows.Count == 0)
                        {
                            ViewState["GetDetail_Department7"] = false;
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                        }
                        grdJobProcessInformation.Rebind();
                    }
                }
                if (rdtabJobProcess.SelectedIndex == 7)
                {
                    if (varFromPageLoad == false && varJobProcessID == 0 && varGetDetail == false)
                    {
                        (Session["PP_TJobProcess_Detail_Department8"] as DataSet).Tables[0].Rows.Clear();
                        Session["PP_TJobProcess_Detail_Original_Department8"] = (Session["PP_TJobProcess_Detail_Department8"] as DataSet).Copy();
                    }
                    if (varFromPageLoad == false && varJobProcessID != 0 && varGetDetail == false)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        //Grid New Code
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, varReferenceID, varJobProcessID);
                        Session["PP_TJobProcess_Detail_Department8"] = SQL_MyDataSet_Detail_Information;
                        Session["PP_TJobProcess_Detail_Original_Department8"] = (Session["PP_TJobProcess_Detail_Department8"] as DataSet).Copy();
                    }
                    if (varFromPageLoad == false && varGetDetail == true)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        DataSet Sql_MyDataSet = new DataSet();
                        SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                        SearchResult = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information_For_Product(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, varReferenceID, Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0, 0, 0, 0, 0, txtImpressionno.Text, "", Convert.ToInt32(cmbIssuingReceivedType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbIssuingReceivedType.SelectedValue), true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                        Session["PP_TJobProcess_Detail_Department8"] = Sql_MyDataSet;
                        Session["PP_TJobProcess_Detail_Original_Department8"] = (Session["PP_TJobProcess_Detail_Department8"] as DataSet).Copy();
                        ViewState["Set_Edit_Delete_Column_Department8"] = true;
                        ViewState["GetDetail_Department8"] = true;
                        if (Sql_MyDataSet.Tables[0].Rows.Count == 0)
                        {
                            ViewState["GetDetail_Department8"] = false;
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                        }
                        grdJobProcessInformation.Rebind();
                    }
                }
                if (rdtabJobProcess.SelectedIndex == 8)
                {
                    if (varFromPageLoad == false && varJobProcessID == 0 && varGetDetail == false)
                    {
                        (Session["PP_TJobProcess_Detail_Department9"] as DataSet).Tables[0].Rows.Clear();
                        Session["PP_TJobProcess_Detail_Original_Department9"] = (Session["PP_TJobProcess_Detail_Department9"] as DataSet).Copy();
                    }
                    if (varFromPageLoad == false && varJobProcessID != 0 && varGetDetail == false)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        //Grid New Code
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, varReferenceID, varJobProcessID);
                        Session["PP_TJobProcess_Detail_Department9"] = SQL_MyDataSet_Detail_Information;
                        Session["PP_TJobProcess_Detail_Original_Department9"] = (Session["PP_TJobProcess_Detail_Department9"] as DataSet).Copy();
                    }
                    if (varFromPageLoad == false && varGetDetail == true)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        DataSet Sql_MyDataSet = new DataSet();
                        SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                        SearchResult = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information_For_Product(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, varReferenceID, Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0, 0, 0, 0, 0, txtImpressionno.Text, "", Convert.ToInt32(cmbIssuingReceivedType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbIssuingReceivedType.SelectedValue), true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                        Session["PP_TJobProcess_Detail_Department9"] = Sql_MyDataSet;
                        Session["PP_TJobProcess_Detail_Original_Department9"] = (Session["PP_TJobProcess_Detail_Department9"] as DataSet).Copy();
                        ViewState["Set_Edit_Delete_Column_Department9"] = true;
                        ViewState["GetDetail_Department9"] = true;
                        if (Sql_MyDataSet.Tables[0].Rows.Count == 0)
                        {
                            ViewState["GetDetail_Department9"] = false;
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                        }
                        grdJobProcessInformation.Rebind();
                    }
                }

                if (rdtabJobProcess.SelectedIndex == 9)
                {
                    if (varFromPageLoad == false && varJobProcessID == 0 && varGetDetail == false)
                    {
                        (Session["PP_TJobProcess_Detail_Department10"] as DataSet).Tables[0].Rows.Clear();
                        Session["PP_TJobProcess_Detail_Original_Department10"] = (Session["PP_TJobProcess_Detail_Department10"] as DataSet).Copy();
                    }
                    if (varFromPageLoad == false && varJobProcessID != 0 && varGetDetail == false)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        //Grid New Code
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, varReferenceID, varJobProcessID);
                        Session["PP_TJobProcess_Detail_Department10"] = SQL_MyDataSet_Detail_Information;
                        Session["PP_TJobProcess_Detail_Original_Department10"] = (Session["PP_TJobProcess_Detail_Department10"] as DataSet).Copy();
                    }
                    if (varFromPageLoad == false && varGetDetail == true)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        DataSet Sql_MyDataSet = new DataSet();
                        SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                        SearchResult = objWS_ProductionPlanning.PP_TJobProcess_Search_Detail_Information_For_Product(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, varReferenceID, Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0, 0, 0, 0, 0, txtImpressionno.Text, "", Convert.ToInt32(cmbIssuingReceivedType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbIssuingReceivedType.SelectedValue), true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                        Session["PP_TJobProcess_Detail_Department10"] = Sql_MyDataSet;
                        Session["PP_TJobProcess_Detail_Original_Department10"] = (Session["PP_TJobProcess_Detail_Department10"] as DataSet).Copy();
                        ViewState["Set_Edit_Delete_Column_Department10"] = true;
                        ViewState["GetDetail_Department10"] = true;
                        if (Sql_MyDataSet.Tables[0].Rows.Count == 0)
                        {
                            ViewState["GetDetail_Department10"] = false;
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                        }
                        grdJobProcessInformation.Rebind();
                    }
                }

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch(Exception ec)
            {
                ajxmngr.Alert(ec.Message);
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objWS_ProductionPlanning = null;
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(int varJobProcessID, int varReferenceID, bool varGetDetail, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varJobProcessID, varReferenceID, varGetDetail, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdJobProcessInformation);

                    if (rdtabJobProcess.SelectedIndex == 0 || varFromPageLoad == true)
                    {
                        grdJobProcessInformation.DataSource = (DataSet)Session["PP_TJobProcess_Detail_Department1"];
                        grdJobProcessInformation.VirtualItemCount = (Session["PP_TJobProcess_Detail_Department1"] as DataSet).Tables[0].Rows.Count;
                    }

                    if (rdtabJobProcess.SelectedIndex == 1 || varFromPageLoad == true)
                    {
                        grdJobProcessInformation.DataSource = (DataSet)Session["PP_TJobProcess_Detail_Department2"];
                        grdJobProcessInformation.VirtualItemCount = (Session["PP_TJobProcess_Detail_Department2"] as DataSet).Tables[0].Rows.Count;
                    }

                    if (rdtabJobProcess.SelectedIndex == 2 || varFromPageLoad == true)
                    {
                        grdJobProcessInformation.DataSource = (DataSet)Session["PP_TJobProcess_Detail_Department3"];
                        grdJobProcessInformation.VirtualItemCount = (Session["PP_TJobProcess_Detail_Department3"] as DataSet).Tables[0].Rows.Count;
                    }

                    if (rdtabJobProcess.SelectedIndex == 3 || varFromPageLoad == true)
                    {
                        grdJobProcessInformation.DataSource = (DataSet)Session["PP_TJobProcess_Detail_Department4"];
                        grdJobProcessInformation.VirtualItemCount = (Session["PP_TJobProcess_Detail_Department4"] as DataSet).Tables[0].Rows.Count;
                    }

                    if (rdtabJobProcess.SelectedIndex == 4 || varFromPageLoad == true)
                    {
                        grdJobProcessInformation.DataSource = (DataSet)Session["PP_TJobProcess_Detail_Department5"];
                        grdJobProcessInformation.VirtualItemCount = (Session["PP_TJobProcess_Detail_Department5"] as DataSet).Tables[0].Rows.Count;
                    }

                    if (rdtabJobProcess.SelectedIndex == 5 || varFromPageLoad == true)
                    {
                        grdJobProcessInformation.DataSource = (DataSet)Session["PP_TJobProcess_Detail_Department6"];
                        grdJobProcessInformation.VirtualItemCount = (Session["PP_TJobProcess_Detail_Department6"] as DataSet).Tables[0].Rows.Count;
                    }
                    if (rdtabJobProcess.SelectedIndex == 6 || varFromPageLoad == true)
                    {
                        grdJobProcessInformation.DataSource = (DataSet)Session["PP_TJobProcess_Detail_Department7"];
                        grdJobProcessInformation.VirtualItemCount = (Session["PP_TJobProcess_Detail_Department7"] as DataSet).Tables[0].Rows.Count;
                    }
                    if (rdtabJobProcess.SelectedIndex == 7 || varFromPageLoad == true)
                    {
                        grdJobProcessInformation.DataSource = (DataSet)Session["PP_TJobProcess_Detail_Department8"];
                        grdJobProcessInformation.VirtualItemCount = (Session["PP_TJobProcess_Detail_Department8"] as DataSet).Tables[0].Rows.Count;
                    }
                    if (rdtabJobProcess.SelectedIndex == 8 || varFromPageLoad == true)
                    {
                        grdJobProcessInformation.DataSource = (DataSet)Session["PP_TJobProcess_Detail_Department9"];
                        grdJobProcessInformation.VirtualItemCount = (Session["PP_TJobProcess_Detail_Department9"] as DataSet).Tables[0].Rows.Count;
                    }
                    if (rdtabJobProcess.SelectedIndex == 9 || varFromPageLoad == true)
                    {
                        grdJobProcessInformation.DataSource = (DataSet)Session["PP_TJobProcess_Detail_Department10"];
                        grdJobProcessInformation.VirtualItemCount = (Session["PP_TJobProcess_Detail_Department10"] as DataSet).Tables[0].Rows.Count;
                    }
                    grdJobProcessInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #endregion

        #region Set_Value_To_DateTime_Controls

        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            dtpCurrentDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbIssuingReceivedType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_IssuedReceivedType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;
            Set_Value_To_DateTime_Controls();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                rdtabJobProcess.SelectedTab.Text = txtOrganizationUnit.Text + " - " + txtProcess.Text;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Numbering_System_Default"] = cmbNumberingType.SelectedValue;
                    txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                    if ((bool)ViewState["AutomaticNumberingType_Department" + varDepartment_SelectedTabIndex] == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobProcessno);
                    }
                }
                else
                {
                    ViewState["Numbering_System_Default"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    Set_Numbering_System_ViewState();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    txtNumberingType.Text = "";
                }



            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnitCode.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #endregion

        #region Page_Load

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["Department_SelectedTabIndex"] = 0;

                    for (int i = 1; i <= 10; i++)
                    {
                        ViewState["ScreenInEditMode_Department" + i] = false;
                        ViewState["DataSet_RowCounter_Department" + i] = -1;
                        ViewState["GetDetail_Department" + i] = false;
                        ViewState["JobProcessID_Department" + i] = 0;
                        ViewState["ReferenceID_Department" + i] = objLogin_Information.LoginReferenceID;
                        ViewState["Set_Edit_Delete_Column_Department" + i] = true;
                        ViewState["Search_From_TextChange_Department" + i] = false;
                        ViewState["ProcessID_Old_Department" + i] = "";
                        ViewState["ProcessCode_Old_Department" + i] = "";
                        ViewState["Process_Old_Department" + i] = "";
                        ViewState["DepartmentID_Old_Department" + i] = "";
                        ViewState["DepartmentCode_Old_Department" + i] = "";
                        ViewState["Department_Old_Department" + i] = "";
                    }

                    const string pconst_LOC = "LOC";
                    HttpCookie LOC = Request.Cookies[pconst_LOC];
                    string varLocation = LOC == null ? "" : LOC[pconst_LOC];
                    if (varLocation == "" && objLogin_Information.LoginUserID != 1)
                    {
                        rdtabJobProcess.Visible = false;
                        rdMulPageJobProcess.Visible = false;
                        pgvDepartment1.Visible = false;
                        pnlNavigationButton.Visible = false;
                        pnlOperationButton.Visible = false;
                        ajxmngr.Alert("Please ask Admin to set Process Location for this system!");
                        return;

                    }
                    else
                    {
                        lblScreenInformation.Text = "JOB PROCESS FOR LOCATION " + varLocation;
                    }

                    Set_Default_Value_In_Controls();

                    CreateNewEmptyDataSet();

                    ViewState["TabText_Department"] = "OU-Department";

                    Fill_Combo();

                    Set_Grid_Value_From_DataSet((int)ViewState["JobProcessID_Department1"], (int)ViewState["ReferenceID_Department1"], false, true);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdJobProcessInformation, null);

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        grdJobProcessInformation.Columns[pconst_grdJobProcessInformation_ColIndex_JobDesign].HeaderStyle.Font.Italic = true;
                        if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            grdJobProcessInformation.Columns[pconst_grdJobProcessInformation_ColIndex_Comments1].Visible = true;
                        }
                        else
                        {
                            grdJobProcessInformation.Columns[pconst_grdJobProcessInformation_ColIndex_Comments1].Visible = false;
                        }
                    }
                    else
                    {
                        grdJobProcessInformation.Columns[pconst_grdJobProcessInformation_ColIndex_Comments1].Visible = false;
                    }

                    Set_Operation_Button();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        #endregion

        #region Numbering_Type_Defined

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

        #endregion

        #region txtOrganizationUnitCode_TextChanged

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, 0, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            rdtabJobProcess.SelectedTab.Text = txtOrganizationUnit.Text + " - " + txtProcess.Text;

            ViewState["ImageButtonClicked"] = false;

            if (grdJobProcessInformation.MasterTableView.Items.Count > 0)
            {
                if ((string)ViewState["OrganizationUnitID_Old_Department" + varDepartment_SelectedTabIndex] != hdfOrganizationUnitID.Value)
                {
                    BL_Common.Error_Message.ShowConfirm((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_OrganizationUnit"] = true;
                }
            }
            else
            {
                ViewState["OrganizationUnitID_Old_Department" + varDepartment_SelectedTabIndex] = hdfOrganizationUnitID.Value;
                ViewState["OrganizationUnitCode_Old_Department" + varDepartment_SelectedTabIndex] = txtOrganizationUnitCode.Text;
                ViewState["OrganizationUnit_Old_Department" + varDepartment_SelectedTabIndex] = txtOrganizationUnit.Text;
                if (hdfOrganizationUnitID.Value != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        txtNumberingType.Text = "";
                    }
                    Set_Numbering_System_ViewState();
                    if ((bool)ViewState["AutomaticNumberingType_Department" + varDepartment_SelectedTabIndex] == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobProcessno);
                    }
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingType.Text = "";
                    rdtabJobProcess.SelectedTab.Text = ViewState["TabText_Department"].ToString() + varDepartment_SelectedTabIndex;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
        }

        protected void imgbtnOrganizationUnitCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        #endregion

        #region cmbNumberingType_SelectedIndexChanged

        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;

            txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
            if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if ((bool)ViewState["AutomaticNumberingType_Department" + varDepartment_SelectedTabIndex] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobProcessno);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
        }

        #endregion

        #region CreateNewEmptyDataSet

        private void CreateNewEmptyDataSet()
        {
            DataSet SQL_MyDataSet_JobProcess_Information = new DataSet();
            DataTable SQL_MyDataTable_JobProcess_Information = new DataTable();
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_JobProcessID);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_ReferenceID);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_OrganizationUnitID);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_OrganizationUnitCode);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_OrganizationUnit);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_OUCalendarStartingDate);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_NumberingSystemDetailID);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_NumberingSystemDetail);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_Transactionnumber);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_TransactionDate);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_ReferenceEntryNo);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_EntryDate);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_DepartmentID);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_DepartmentCode);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_Department);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_ProcessID);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_ProcessCode);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_Process);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_Impressionno);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_IssuedReceivedTypeID);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_Remark);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_Createdby);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_CreationDate);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_ModifyBy);
            SQL_MyDataTable_JobProcess_Information.Columns.Add(pconst_ModificationDate);

            SQL_MyDataSet_JobProcess_Information.Tables.Add(SQL_MyDataTable_JobProcess_Information);

            Session["PP_TJobProcess_DataSet_Department1"] = SQL_MyDataSet_JobProcess_Information;
            Session["PP_TJobProcess_DataSet_Department2"] = SQL_MyDataSet_JobProcess_Information.Copy();
            Session["PP_TJobProcess_DataSet_Department3"] = SQL_MyDataSet_JobProcess_Information.Copy();
            Session["PP_TJobProcess_DataSet_Department4"] = SQL_MyDataSet_JobProcess_Information.Copy();
            Session["PP_TJobProcess_DataSet_Department5"] = SQL_MyDataSet_JobProcess_Information.Copy();

            Session["PP_TJobProcess_DataSet_Department6"] = SQL_MyDataSet_JobProcess_Information.Copy();
            Session["PP_TJobProcess_DataSet_Department7"] = SQL_MyDataSet_JobProcess_Information.Copy();
            Session["PP_TJobProcess_DataSet_Department8"] = SQL_MyDataSet_JobProcess_Information.Copy();
            Session["PP_TJobProcess_DataSet_Department9"] = SQL_MyDataSet_JobProcess_Information.Copy();
            Session["PP_TJobProcess_DataSet_Department10"] = SQL_MyDataSet_JobProcess_Information.Copy();

            ViewState["Department_SelectedTabIndex"] = 0;
            Update_Into_DataSet(true);
            ViewState["DataSet_RowCounter_Department1"] = BL_Common.Common.Const_On_First_Record;

            ViewState["Department_SelectedTabIndex"] = 1;
            Update_Into_DataSet(true);
            ViewState["DataSet_RowCounter_Department2"] = BL_Common.Common.Const_On_First_Record;

            ViewState["Department_SelectedTabIndex"] = 2;
            Update_Into_DataSet(true);
            ViewState["DataSet_RowCounter_Department3"] = BL_Common.Common.Const_On_First_Record;

            ViewState["Department_SelectedTabIndex"] = 3;
            Update_Into_DataSet(true);
            ViewState["DataSet_RowCounter_Department4"] = BL_Common.Common.Const_On_First_Record;

            ViewState["Department_SelectedTabIndex"] = 4;
            Update_Into_DataSet(true);
            ViewState["DataSet_RowCounter_Department5"] = BL_Common.Common.Const_On_First_Record;


            ViewState["Department_SelectedTabIndex"] = 5;
            Update_Into_DataSet(true);
            ViewState["DataSet_RowCounter_Department6"] = BL_Common.Common.Const_On_First_Record;

            ViewState["Department_SelectedTabIndex"] = 6;
            Update_Into_DataSet(true);
            ViewState["DataSet_RowCounter_Department7"] = BL_Common.Common.Const_On_First_Record;

            ViewState["Department_SelectedTabIndex"] = 7;
            Update_Into_DataSet(true);
            ViewState["DataSet_RowCounter_Department8"] = BL_Common.Common.Const_On_First_Record;

            ViewState["Department_SelectedTabIndex"] = 8;
            Update_Into_DataSet(true);
            ViewState["DataSet_RowCounter_Department9"] = BL_Common.Common.Const_On_First_Record;

            ViewState["Department_SelectedTabIndex"] = 9;
            Update_Into_DataSet(true);
            ViewState["DataSet_RowCounter_Department10"] = BL_Common.Common.Const_On_First_Record;
        }

        #endregion

        #region Operation Button Events

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    string varJobProcessTransactionNumber;
                    int varJobProcessID;
                    int varJobProcessReferenceID;

                    int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;

                    int varError_Number = 0;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode_Department" + varDepartment_SelectedTabIndex] == true)
                        {
                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter_Department" + varDepartment_SelectedTabIndex];
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_TJobProcess_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, Convert.ToInt32((Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["JobProcessID"].ToString()),
                                Convert.ToInt32((Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString()), txtJobProcessno.Text.Trim(),
                                Convert.ToDateTime(dtpCurrentDate.SelectedDate), txtReferenceEntryNo.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToInt32(hdfDepartmentID.Value), Convert.ToInt32(hdfProcessID.Value), txtRemark.Text.Trim(), objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingType_Department" + varDepartment_SelectedTabIndex], (Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] as DataSet));

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet(false) == true)
                                {
                                    Set_Control_Value_From_DataSet(false);
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control(false);
                                    Set_Operation_Button();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                }
                            }
                            //$$$ If update into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                        }
                        else
                        {
                            const string pconst_LOCID = "LocationID";
                            HttpCookie LOCID = Request.Cookies[pconst_LOCID];
                            int varLocationID = 0;
                            if (LOCID != null)
                            {
                                varLocationID = Convert.ToInt32(LOCID[pconst_LOCID] == "" ? "0" : LOCID[pconst_LOCID]);
                            }
                            varError_Number = objWS_ProductionPlanning.PP_TJobProcess_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value), objLogin_Information.LoginReferenceID, objLogin_Information.LoginLanguageID, Convert.ToInt32(cmbNumberingType.SelectedValue), txtJobProcessno.Text.Trim(), Convert.ToDateTime(dtpCurrentDate.SelectedDate), txtReferenceEntryNo.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToInt32(hdfDepartmentID.Value), Convert.ToInt32(hdfProcessID.Value),
                                txtRemark.Text.Trim(), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingType_Department" + varDepartment_SelectedTabIndex], varLocationID, (Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] as DataSet), out varJobProcessTransactionNumber, out varJobProcessID, out varJobProcessReferenceID);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control(true, true);
                                Set_Operation_Button();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varJobProcessTransactionNumber;
                            }
                            //$$$ If insert into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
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
            int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //Start Date and EndDate both should be selected if any otherwise OK
                if (dtpStartDate.SelectedDate != null || dtpEndDate.SelectedDate != null)
                {
                    if (dtpStartDate.SelectedDate == null)
                    {
                        ajxmngr.Alert("Both date should be selected.");
                        dtpStartDate.Focus();
                        return;
                    }
                    if (dtpEndDate.SelectedDate == null)
                    {
                        ajxmngr.Alert("Both date should be selected.");
                        dtpEndDate.Focus();
                        return;
                    }

                }

                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange_Department" + varDepartment_SelectedTabIndex]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_TJobProcess_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, 0, (byte)objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, txtJobProcessno.Text.Trim(), Convert.ToDateTime(dtpCurrentDate.SelectedDate == null ? objLogin_Information.NullDate : dtpCurrentDate.SelectedDate), "", objLogin_Information.NullDate, 0, 0, "", out Sql_MyDataSet, out SQL_MyDataAdapter, objLogin_Information.NullDate, objLogin_Information.NullDate);//Here 0 represent JobProcessId
                    ViewState["Search_From_TextChange_Department" + varDepartment_SelectedTabIndex] = false;
                }
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_TJobProcess_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (byte)objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), txtJobProcessno.Text.Trim(), Convert.ToDateTime(dtpCurrentDate.SelectedDate == null ? objLogin_Information.NullDate : dtpCurrentDate.SelectedDate), txtReferenceEntryNo.Text.Trim(), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToInt16(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), Convert.ToInt16(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), txtRemark.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter, Convert.ToDateTime(dtpStartDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartDate.SelectedDate), Convert.ToDateTime(dtpEndDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndDate.SelectedDate));//Here 0 represent JobProcessId
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Sql_MyDataSet.Tables[0].Columns.Add(pconst_Impressionno);
                    Sql_MyDataSet.Tables[0].Columns.Add(pconst_IssuedReceivedTypeID);

                    Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] = Sql_MyDataSet;
                    Session["PP_TJobProcess_DataAdapter_Department" + varDepartment_SelectedTabIndex] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter_Department" + varDepartment_SelectedTabIndex] = pvarDataSet_RowCounter;
                    ViewState["GetDetail_Department" + varDepartment_SelectedTabIndex] = false;
                    ViewState["ScreenInEditMode_Department" + varDepartment_SelectedTabIndex] = true;

                    Set_Control_Value_From_DataSet(false);
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobProcess].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobProcess].Rows.Count;

                    int varDeletedJobProcessID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobProcess].Rows[(int)ViewState["DataSet_RowCounter_Department" + varDepartment_SelectedTabIndex]]["JobProcessID"].ToString());
                    int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobProcess].Rows[(int)ViewState["DataSet_RowCounter_Department" + varDepartment_SelectedTabIndex]]["ReferenceID"].ToString());
                    //$$$ If delete from dataset is successful

                    if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess,
                       varDeletedJobProcessID, varDeletedReferenceID, 0) == false)
                    {


                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_ProductionPlanning.PP_TJobProcess_Delete(varDeletedJobProcessID, varDeletedReferenceID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] = Sql_MyDataSet;

                                //$$$ If only one record was present and that was deleted suceessfully.
                                if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter_Department" + varDepartment_SelectedTabIndex] == BL_Common.Common.Const_On_First_Record))
                                {
                                    Clear_Page_Control(false);
                                    Set_Operation_Button();
                                }
                                else
                                {
                                    //$$$ If last record was deleted and that was deleted suceessfully.
                                    if (varTotalCount == ((int)ViewState["DataSet_RowCounter_Department" + varDepartment_SelectedTabIndex] + 1))
                                    {
                                        ViewState["DataSet_RowCounter_Department" + varDepartment_SelectedTabIndex] = BL_Common.Common.Const_On_First_Record;
                                    }
                                    Set_Control_Value_From_DataSet(false);
                                    Set_Navigate_Button();

                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                }
                            }
                            //$$$ If delete from database is not successful
                            else
                            {
                                if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                                {
                                    Sql_MyDataSet.RejectChanges();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                                }
                                else
                                {
                                    Sql_MyDataSet.RejectChanges();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                        }
                        //$$$ If delete from dataset is not successful
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReferenceExisNotAllowed]["Description"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    Sql_MyDataSet = null;
                }
            }
        }


        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control(false);
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;

            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode_Department" + varDepartment_SelectedTabIndex] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_TJobProcess_DataAdapter_Department" + varDepartment_SelectedTabIndex];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobProcess].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Sql_MyDataSet.Tables[0].Columns.Add(pconst_Impressionno);
                        Sql_MyDataSet.Tables[0].Columns.Add(pconst_IssuedReceivedTypeID);
                        Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter_Department" + varDepartment_SelectedTabIndex] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobProcess].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter_Department" + varDepartment_SelectedTabIndex] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet(false);
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobProcess].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control(false);
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(false, true);
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        #endregion

        #region Navigation Button Events

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;
                ViewState["DataSet_RowCounter_Department" + varDepartment_SelectedTabIndex] = ((int)ViewState["DataSet_RowCounter_Department" + varDepartment_SelectedTabIndex] - 1);
                Set_Control_Value_From_DataSet(false);
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;
                ViewState["DataSet_RowCounter_Department" + varDepartment_SelectedTabIndex] = ((int)ViewState["DataSet_RowCounter_Department" + varDepartment_SelectedTabIndex] + 1);
                Set_Control_Value_From_DataSet(false);
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                if (((varMoveToRecordCounter + 1) <= (Session["PP_TJobProcess_DataSet_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter_Department" + varDepartment_SelectedTabIndex] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet(false);
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #endregion

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;

            if (cmbNumberingType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual)) || (Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue) == 0))
            {
                ViewState["AutomaticNumberingType_Department" + varDepartment_SelectedTabIndex] = false;
                rqfvTransactionnumber.Enabled = true;
            }
            else
            {
                ViewState["AutomaticNumberingType_Department" + varDepartment_SelectedTabIndex] = true;
                rqfvTransactionnumber.Enabled = false;
            }
        }

        #endregion

        #region btnGetDetail_Click

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobProcessID_Department" + varDepartment_SelectedTabIndex]), Convert.ToInt32(ViewState["ReferenceID_Department" + varDepartment_SelectedTabIndex]), true, false);
            }
        }

        #endregion

        #region txtDepartmentCode_TextChanged

        protected void txtDepartmentCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepartmentCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfDepartmentID.Value = My_DataRow["ID"].ToString();
            txtDepartmentCode.Text = My_DataRow["Code"].ToString();
            txtDepartment.Text = My_DataRow["Description"].ToString();
            //  rdtabJobProcess.SelectedTab.Text = txtDepartment.Text + " - " + txtProcess.Text;

            if (grdJobProcessInformation.MasterTableView.Items.Count > 0)
            {
                if ((string)ViewState["DepartmentID_Old_Department" + varDepartment_SelectedTabIndex] != hdfDepartmentID.Value)
                {
                    BL_Common.Error_Message.ShowConfirm((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySix]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_Department"] = true;
                }
            }
            else
            {
                ViewState["DepartmentID_Old_Department" + varDepartment_SelectedTabIndex] = hdfDepartmentID.Value;
                ViewState["DepartmentCode_Old_Department" + varDepartment_SelectedTabIndex] = txtDepartmentCode.Text;
                ViewState["Department_Old_Department" + varDepartment_SelectedTabIndex] = txtDepartment.Text;

                hdfProcessID.Value = "";
                txtProcessCode.Text = "";
                txtProcess.Text = "";

                ViewState["ProcessID_Old_Department" + varDepartment_SelectedTabIndex] = hdfProcessID.Value;
                ViewState["ProcessCode_Old_Department" + varDepartment_SelectedTabIndex] = txtProcessCode.Text;
                ViewState["Process_Old_Department" + varDepartment_SelectedTabIndex] = txtProcess.Text;

            }

            if (hdfDepartmentID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
            }
            else
            {
                //  rdtabJobProcess.SelectedTab.Text = ViewState["TabText_Department"].ToString() + varDepartment_SelectedTabIndex;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
        }

        protected void imgbtnDepartmentCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDepartmentCode_TextChanged(sender, e);
        }

        #endregion

        #region txtProcessCode_TextChanged

        protected void txtProcessCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value) != 0)
            {
                DataRow My_DataRow;
                int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, txtProcessCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProcessCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", txtProcessCode.Text.Trim(), Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), true);
                ViewState["ImageButtonClicked"] = false;
                hdfProcessID.Value = My_DataRow["ID"].ToString();
                txtProcessCode.Text = My_DataRow["Code"].ToString();
                txtProcess.Text = My_DataRow["Description"].ToString();

                // rdtabJobProcess.SelectedTab.Text = txtDepartment.Text + " - " + txtProcess.Text;
                rdtabJobProcess.SelectedTab.Text = txtOrganizationUnit.Text + " - " + txtProcess.Text;

                if (grdJobProcessInformation.MasterTableView.Items.Count > 0)
                {
                    if ((string)ViewState["ProcessID_Old_Department" + varDepartment_SelectedTabIndex] != hdfProcessID.Value)
                    {
                        BL_Common.Error_Message.ShowConfirm((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                        ViewState["ConfirmationPostBack_Process"] = true;
                    }
                }
                else
                {
                    ViewState["ProcessID_Old_Department" + varDepartment_SelectedTabIndex] = hdfProcessID.Value;
                    ViewState["ProcessCode_Old_Department" + varDepartment_SelectedTabIndex] = txtProcessCode.Text;
                    ViewState["Process_Old_Department" + varDepartment_SelectedTabIndex] = txtProcess.Text;
                }

                if (hdfProcessID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionno);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
        }

        protected void imgbtnProcessCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProcessCode_TextChanged(sender, e);
        }

        #endregion

        #region OnTabClick

        protected void OnTabClick(object sender, RadTabStripEventArgs e)
        {
            if ((grdJobProcessInformation.EditItems.Count != 0) || (grdJobProcessInformation.MasterTableView.IsItemInserted == true))
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                rdtabJobProcess.SelectedIndex = (int)ViewState["Department_SelectedTabIndex"];
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobProcessInformation);
            }
            else
            {
                Update_Into_DataSet(true);
                int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;
                ViewState["DataSet_RowCounter_Department" + varDepartment_SelectedTabIndex] = BL_Common.Common.Const_On_First_Record;
                Set_Control_Value_From_DataSet(true);
                Set_Operation_Button();
                lblMessage.Text = "";
                rdtabJobProcess.SelectedTab.Text = txtOrganizationUnit.Text + " - " + txtProcess.Text;
            }
        }

        #endregion

        #region Code for Grid

        protected void grdJobProcessInformation_PreRender(object source, EventArgs e)
        {
            int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;
            if ((bool)ViewState["Set_Edit_Delete_Column_Department" + varDepartment_SelectedTabIndex] == true)
            {
                for (int i = 0; i < grdJobProcessInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdJobProcessInformation, (Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess_Detail], pconst_grdJobProcessInformation_Edit, pconst_grdJobProcessInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column_Department" + varDepartment_SelectedTabIndex] = false;
            }
        }

        protected void grdJobProcessInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdJobProcessInformation.DataSource = (Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess_Detail];
            }
        }

        protected void grdJobProcessInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdJobProcessInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdJobProcessInformation, e);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdJobProcessInformation_Product].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdJobProcessInformation_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdJobProcessInformation_Unit].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdJobProcessInformation_Unit].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdJobProcessInformation_ProcessPlanCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdJobProcessInformation_ProcessPlanCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdJobProcessInformation_ProcessPlan].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdJobProcessInformation_ProcessPlan].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdJobProcessInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox), (item[pconst_grdJobProcessInformation_Comments1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdJobProcessInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox), (item[pconst_grdJobProcessInformation_Comments].Controls[0] as TextBox));
                }

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdJobProcessInformation.Columns[pconst_grdJobProcessInformation_ColIndex_JobDesign].HeaderStyle.Font.Italic = true;
                    (item[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }

                if ((bool)ViewState["GetDetail_Department" + varDepartment_SelectedTabIndex] == true)
                {
                    (item[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJobProcessInformation_EmployeeCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdJobProcessInformation_Employee].Controls[0] as TextBox));
                    }
                }
                else
                {
                    (item[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    (item[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        (item[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).ReadOnly = false;
                        (item[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    }
                    else
                    {
                        (item[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).ReadOnly = false;
                        (item[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    }
                }




                if (Convert.ToInt32((item[pconst_grdJobProcessInformation_JobProcessDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_JobProcessDetailID].Controls[0] as RadNumericTextBox).Text) == 0)
                {
                    byte varProcessTimeID = Convert.ToByte((item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text);

                    if (varProcessTimeID >= 0)
                    {
                        if (varProcessTimeID >= 1)
                        {
                            (item[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox).ReadOnly = true;
                            (item[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            (item[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).ReadOnly = true;
                            (item[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            (item[pconst_grdJobProcessInformation_Product].Controls[0] as TextBox).ReadOnly = true;
                            (item[pconst_grdJobProcessInformation_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            (item[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).ReadOnly = true;
                            (item[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            (item[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).ReadOnly = true;
                            (item[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        }
                        (item[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (item[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (item[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (item[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (item[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (item[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (item[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (item[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (item[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (item[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    }
                    if (varProcessTimeID >= 0 && varProcessTimeID < 2)
                    {
                        (item[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        if ((item[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).SelectedDate == null)
                        {
                            if (((item[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox).Text != "") && ((item[pconst_grdJobProcessInformation_ProductID].Controls[0] as RadNumericTextBox).Text != "") && (((item[pconst_grdJobProcessInformation_JobDesignID].Controls[0] as RadNumericTextBox).Text != "") || (((item[pconst_grdJobProcessInformation_RequiredDesignWise].Controls[0] as CheckBox).Checked != true))))
                            {
                                (item[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                            }
                        }
                        (item[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        if (Convert.ToByte((item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text) == 1)
                        {
                            (item[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                            if ((item[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate == null)
                            {
                                (item[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                            }
                        }
                    }
                    else if (varProcessTimeID >= 2 && varProcessTimeID < 4)
                    {
                        (item[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        if ((item[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).SelectedDate == null)
                        {
                            (item[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                        }
                        (item[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        if (Convert.ToByte((item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text) == 1)
                        {
                            (item[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                            if ((item[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate == null)
                            {
                                (item[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                            }
                        }
                    }
                    else if (varProcessTimeID >= 4 && varProcessTimeID < 6)
                    {
                        (item[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        if ((item[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).SelectedDate == null)
                        {
                            (item[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                        }
                        (item[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        if (Convert.ToByte((item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text) == 1)
                        {
                            (item[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                            if ((item[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate == null)
                            {
                                (item[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                            }
                        }
                    }
                    else if (varProcessTimeID >= 6 && varProcessTimeID < 8)
                    {
                        (item[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        if ((item[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).SelectedDate == null)
                        {
                            (item[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                        }
                        (item[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        if (Convert.ToByte((item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text) == 1)
                        {
                            (item[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                            if ((item[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate == null)
                            {
                                (item[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                            }
                        }
                    }
                    else if (varProcessTimeID >= 8 && varProcessTimeID < 10)
                    {
                        (item[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        if ((item[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).SelectedDate == null)
                        {
                            (item[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                        }
                        (item[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        if (Convert.ToByte((item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text) == 1)
                        {
                            (item[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                            if ((item[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate == null)
                            {
                                (item[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                            }
                        }
                    }
                }

                if (Convert.ToInt32((item[pconst_grdJobProcessInformation_JobProcessDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_JobProcessDetailID].Controls[0] as RadNumericTextBox).Text) != 0)
                {
                    (item[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdJobProcessInformation_Product].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdJobProcessInformation_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    (item[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    (item[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    (item[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    (item[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    (item[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    (item[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    (item[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    (item[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    (item[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    if (Convert.ToBoolean((Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess_Detail].Rows[item.ItemIndex][pconst_grdJobProcessInformation_IsLast]) == false)
                    {
                        (item[pconst_grdJobProcessInformation_EmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdJobProcessInformation_EmployeeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdJobProcessInformation_Employee].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdJobProcessInformation_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdJobProcessInformation_Comments].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdJobProcessInformation_Comments].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdJobProcessInformation_Comments1].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdJobProcessInformation_Comments1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }
                    else
                    {
                        if (Convert.ToByte((item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 1)
                        {
                            (item[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        }
                        else if (Convert.ToByte((item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 2)
                        {
                            if (Convert.ToByte((item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text) == 4)
                            {
                                (item[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                            }
                            else
                            {
                                (item[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                            }
                            (item[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        }
                        else if (Convert.ToByte((item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 3)
                        {
                            (item[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        }
                        else if (Convert.ToByte((item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 4)
                        {
                            if (Convert.ToByte((item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text) == 4)
                            {
                                (item[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                            }
                            else
                            {
                                (item[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                            }
                            (item[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        }
                        else if (Convert.ToByte((item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 5)
                        {
                            (item[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        }
                        else if (Convert.ToByte((item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 6)
                        {
                            if (Convert.ToByte((item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text) == 4)
                            {
                                (item[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                            }
                            else
                            {
                                (item[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                            }
                            (item[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        }
                        else if (Convert.ToByte((item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 7)
                        {
                            (item[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        }
                        else if (Convert.ToByte((item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 8)
                        {
                            if (Convert.ToByte((item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text) == 4)
                            {
                                (item[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                            }
                            else
                            {
                                (item[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                            }
                            (item[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        }
                        else if (Convert.ToByte((item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 9)
                        {
                            (item[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        }
                        else if (Convert.ToByte((item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 10)
                        {
                            if (Convert.ToByte((item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text) == 4)
                            {
                                (item[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                            }
                            else
                            {
                                (item[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                            }
                            (item[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        }
                    }
                }
            }
            if (e.Item is GridCommandItem)
            {
                hdfItemCommandLabelName.Value = pconst_grdJobProcessInformation_JobEntryNo + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdJobProcessInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdJobProcessInformation_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobEntryNo_TextChanged);

                ((e.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdJobProcessInformation.ID + ")");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, ((e.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobProcessInformation_JobEntryNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobProcessInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProductCode_TextChanged);

                ((e.Item as GridEditableItem)[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdJobProcessInformation.ID + ")");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobProcessInformation_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobProcessInformation.ID);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobDesignCode_TextChanged);

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, ((e.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobProcessInformation_JobDesignCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobProcessInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdJobProcessInformation_EmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobProcessInformation_EmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployeeCode_TextChanged);

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdJobProcessInformation_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobProcessInformation_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobProcessInformation.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobDesignCode_TextChanged);

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, ((e.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobProcessInformation_JobDesign.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobProcessInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdJobProcessInformation_Employee].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdJobProcessInformation_Employee].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployeeCode_TextChanged);

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdJobProcessInformation_Employee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobProcessInformation_Employee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobProcessInformation.ID);
                }
            }
        }

        protected void grdJobProcessInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;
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
                Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] = null;
                Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] = (Session["PP_TJobProcess_Detail_Original_Department" + varDepartment_SelectedTabIndex] as DataSet).Copy();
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
                ViewState["Set_Edit_Delete_Column_Department" + varDepartment_SelectedTabIndex] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["Set_Edit_Delete_Column_Department" + varDepartment_SelectedTabIndex] = true;
                        grdJobProcessInformation.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0) || (Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value) == 0) || Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value) == 0)
                    {
                        if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0)
                        {
                            ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                        else if (Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value) == 0)
                        {
                            ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                        }
                        else if (Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value) == 0)
                        {
                            ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
                        }
                        e.Canceled = true;
                    }
                    else if ((bool)ViewState["GetDetail_Department" + varDepartment_SelectedTabIndex] == true)
                    {
                        e.Canceled = true;
                    }
                    else if ((grdJobProcessInformation.EditItems.Count != 0) || (grdJobProcessInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdJobProcessInformation.Rebind();
                    }
                }
            }

        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdJobProcessInformation.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobProcess_Detail].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdJobProcessInformation.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobProcess_Detail].Rows[e.Item.ItemIndex];
                        }
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsory_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    if (e.Canceled == false)
                    {
                        if (e.Item.OwnerTableView.IsItemInserted == true)
                        {
                            if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 0)
                            {
                                if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 1 && DataSet_Row[pconst_grdJobProcessInformation_ReciveTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_ReciveTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 2 && DataSet_Row[pconst_grdJobProcessInformation_Rework1GivenTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework1GivenTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 3 && DataSet_Row[pconst_grdJobProcessInformation_Rework1ReciveTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework1GivenTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 4 && DataSet_Row[pconst_grdJobProcessInformation_Rework2GivenTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework2GivenTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 5 && DataSet_Row[pconst_grdJobProcessInformation_Rework2ReciveTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework2ReciveTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 6 && DataSet_Row[pconst_grdJobProcessInformation_Rework3GivenTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework3GivenTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 7 && DataSet_Row[pconst_grdJobProcessInformation_Rework3ReciveTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework3ReciveTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 8 && DataSet_Row[pconst_grdJobProcessInformation_Rework4GivenTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework4GivenTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 9 && DataSet_Row[pconst_grdJobProcessInformation_Rework4ReciveTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework4ReciveTime;
                                    e.Canceled = true;
                                }
                            }
                            if (e.Canceled == false)
                            {
                                if (Convert.ToBoolean(DataSet_Row[pconst_grdJobProcessInformation_RequiredDesignWise]) == true)
                                {
                                    if (Convert.ToInt32(DataSet_Row[pconst_grdJobProcessInformation_JobDesignID]) == 0)
                                    {
                                        varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_JobDesignID;
                                        e.Canceled = true;
                                        DataSet_Row[pconst_grdJobProcessInformation_IsRecordToBeSaved] = false;
                                        Display_Message_For_Compulsory_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                    }
                                }
                            }
                            else
                            {
                                DataSet_Row[pconst_grdJobProcessInformation_IsRecordToBeSaved] = false;
                                Display_Message_For_Compulsory_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                            }
                        }
                        else
                        {
                            if (Convert.ToInt32(DataSet_Row[pconst_grdJobProcessInformation_JobProcessDetailID]) == 0)
                            {
                                if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 1 && DataSet_Row[pconst_grdJobProcessInformation_ReciveTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_ReciveTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 2 && DataSet_Row[pconst_grdJobProcessInformation_Rework1GivenTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework1GivenTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 3 && DataSet_Row[pconst_grdJobProcessInformation_Rework1ReciveTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework1GivenTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 4 && DataSet_Row[pconst_grdJobProcessInformation_Rework2GivenTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework2GivenTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 5 && DataSet_Row[pconst_grdJobProcessInformation_Rework2ReciveTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework2ReciveTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 6 && DataSet_Row[pconst_grdJobProcessInformation_Rework3GivenTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework3GivenTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 7 && DataSet_Row[pconst_grdJobProcessInformation_Rework3ReciveTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework3ReciveTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 8 && DataSet_Row[pconst_grdJobProcessInformation_Rework4GivenTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework4GivenTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 9 && DataSet_Row[pconst_grdJobProcessInformation_Rework4ReciveTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework4ReciveTime;
                                    e.Canceled = true;
                                }
                                if (e.Canceled == false)
                                {
                                    if (Convert.ToBoolean(DataSet_Row[pconst_grdJobProcessInformation_RequiredDesignWise]) == true)
                                    {
                                        if (Convert.ToInt32(DataSet_Row[pconst_grdJobProcessInformation_JobDesignID]) == 0)
                                        {
                                            varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_JobDesignID;
                                            e.Canceled = true;
                                            DataSet_Row[pconst_grdJobProcessInformation_IsRecordToBeSaved] = false;
                                            Display_Message_For_Compulsory_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                        }
                                    }
                                }
                                else
                                {
                                    DataSet_Row[pconst_grdJobProcessInformation_IsRecordToBeSaved] = false;
                                    Display_Message_For_Compulsory_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                }
                            }
                            else
                            {
                                if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 2 && DataSet_Row[pconst_grdJobProcessInformation_ReciveTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_ReciveTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 3 && DataSet_Row[pconst_grdJobProcessInformation_Rework1GivenTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework1GivenTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 4 && DataSet_Row[pconst_grdJobProcessInformation_Rework1ReciveTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework1GivenTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 5 && DataSet_Row[pconst_grdJobProcessInformation_Rework2GivenTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework2GivenTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 6 && DataSet_Row[pconst_grdJobProcessInformation_Rework2ReciveTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework2ReciveTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 7 && DataSet_Row[pconst_grdJobProcessInformation_Rework3GivenTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework3GivenTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 8 && DataSet_Row[pconst_grdJobProcessInformation_Rework3ReciveTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework3ReciveTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 9 && DataSet_Row[pconst_grdJobProcessInformation_Rework4GivenTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework4GivenTime;
                                    e.Canceled = true;
                                }
                                else if (Convert.ToByte(DataSet_Row[pconst_grdJobProcessInformation_ProcessTimeID]) == 10 && DataSet_Row[pconst_grdJobProcessInformation_Rework4ReciveTime] == DBNull.Value)
                                {
                                    varCompulsary_Column_UniqueName = pconst_grdJobProcessInformation_Rework4ReciveTime;
                                    e.Canceled = true;
                                }
                                if (e.Canceled == true)
                                {
                                    DataSet_Row[pconst_grdJobProcessInformation_IsRecordToBeSaved] = false;
                                    Display_Message_For_Compulsory_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                                }
                            }
                        }
                    }
                    if (varCompulsary_Column_UniqueName == "")
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdJobProcessInformation.ID)
                                {
                                    DataSet_Row[pconst_grdJobProcessInformation_Delete] = false;
                                    DataSet_Row[pconst_grdJobProcessInformation_JobProcessDetailID] = 0;
                                    DataSet_Row[pconst_grdJobProcessInformation_IsRecordToBeSaved] = true;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobProcess_Detail].Rows.Add(DataSet_Row);
                                }
                                Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] = SQL_MyDataSet_Detail_Information;
                                grdJobProcessInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobProcess_Detail].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdJobProcessInformation.ID)
                                {
                                    DataSet_Row[pconst_grdJobProcessInformation_Edit] = true;
                                }
                                DataSet_Row[pconst_grdJobProcessInformation_IsRecordToBeSaved] = true;
                                Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdJobProcessInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    if ((bool)ViewState["ScreenInEditMode_Department" + varDepartment_SelectedTabIndex] == true)
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyEight]["Description"].ToString());
                    }
                    else
                    {
                        SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex];
                        if (e.Item.OwnerGridID == grdJobProcessInformation.ID)
                        {
                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobProcess_Detail].Rows[e.Item.ItemIndex][pconst_grdJobProcessInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobProcess_Detail].Rows[e.Item.ItemIndex][pconst_grdJobProcessInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobProcess_Detail].Rows[e.Item.ItemIndex][pconst_grdJobProcessInformation_Delete].ToString()));
                        }
                        Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] = SQL_MyDataSet_Detail_Information;
                    }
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

        private void Display_Message_For_Compulsory_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdJobProcessInformation_JobEntryNo)
                {
                    ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, varItemIndex, pconst_grdJobProcessInformation_JobEntryNo);
                }

                if (varColumnUniqueName == pconst_grdJobProcessInformation_ProductID)
                {
                    ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, varItemIndex, pconst_grdJobProcessInformation_ProductCode);
                }

                if (varColumnUniqueName == pconst_grdJobProcessInformation_EmployeeID)
                {
                    ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, varItemIndex, pconst_grdJobProcessInformation_EmployeeCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, varItemIndex, pconst_grdJobProcessInformation_Employee);
                    }
                }

                if (varColumnUniqueName == pconst_grdJobProcessInformation_JobDesignID)
                {
                    ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFour]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, varItemIndex, pconst_grdJobProcessInformation_JobDesignCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, varItemIndex, pconst_grdJobProcessInformation_JobDesign);
                    }
                }

                if (varColumnUniqueName == pconst_grdJobProcessInformation_GivenTime)
                {
                    ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, varItemIndex, pconst_grdJobProcessInformation_GivenTime);
                }

                if (varColumnUniqueName == pconst_grdJobProcessInformation_ReciveTime)
                {
                    ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, varItemIndex, pconst_grdJobProcessInformation_ReciveTime);
                }

                if (varColumnUniqueName == pconst_grdJobProcessInformation_Rework1GivenTime)
                {
                    ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, varItemIndex, pconst_grdJobProcessInformation_Rework1GivenTime);
                }

                if (varColumnUniqueName == pconst_grdJobProcessInformation_Rework1ReciveTime)
                {
                    ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, varItemIndex, pconst_grdJobProcessInformation_Rework1ReciveTime);
                }

                if (varColumnUniqueName == pconst_grdJobProcessInformation_Rework2GivenTime)
                {
                    ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, varItemIndex, pconst_grdJobProcessInformation_Rework2GivenTime);
                }

                if (varColumnUniqueName == pconst_grdJobProcessInformation_Rework2ReciveTime)
                {
                    ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, varItemIndex, pconst_grdJobProcessInformation_Rework2ReciveTime);
                }

                if (varColumnUniqueName == pconst_grdJobProcessInformation_Rework3GivenTime)
                {
                    ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, varItemIndex, pconst_grdJobProcessInformation_Rework3GivenTime);
                }

                if (varColumnUniqueName == pconst_grdJobProcessInformation_Rework3ReciveTime)
                {
                    ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, varItemIndex, pconst_grdJobProcessInformation_Rework3ReciveTime);
                }

                if (varColumnUniqueName == pconst_grdJobProcessInformation_Rework4GivenTime)
                {
                    ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, varItemIndex, pconst_grdJobProcessInformation_Rework4GivenTime);
                }

                if (varColumnUniqueName == pconst_grdJobProcessInformation_Rework4ReciveTime)
                {
                    ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, varItemIndex, pconst_grdJobProcessInformation_Rework4ReciveTime);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void txtJobEntryNo_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet Sql_MyDataSet = new DataSet();
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            // validations
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, (sender as TextBox).Text.ToString().Trim(), true, false, pconst_grdJobProcessInformation_JobEntryNo, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID,
                objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,
                objLogin_Information.LoginReferenceID, (sender as TextBox).Text.ToString().Trim(), "", 0, 0, 0, 0);

            if (My_DataRow["Transactionnumber"].ToString() != "")
            {
                DataSet Sql_MyDataSet_Validate = new DataSet();
                bool varProcessIlligeble = true;
                // -- TO CHECK FOR PROCESS AVAIL FOR THAT CASE
                varProcessIlligeble = BL_Common.Form_Common_Method.JobProcess_Validate(
                Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess),
                (sender as TextBox).Text.ToString().Trim(),
                Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
               Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0);

                if (varProcessIlligeble == false)
                {
                    (sender as TextBox).Text = "";
                    ajxmngr.Alert("This case is not eligible for this process");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                    return;
                }

                Sql_MyDataSet_Validate = objWS_ProductionPlanning.Search_Skipped_ProcessDetail((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess,
                (sender as TextBox).Text.ToString().Trim(), 0, objLogin_Information.LoginReferenceID,
                Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0, "", 0, 2,
                objLogin_Information.LoginRoleTypeID,
                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                objLogin_Information.LoginUserID);

                if (Sql_MyDataSet_Validate != null && Sql_MyDataSet_Validate.Tables.Count > 1 && Sql_MyDataSet_Validate.Tables[0].Rows.Count > 0)
                {
                    (sender as TextBox).Text = "";
                    ajxmngr.Alert(Sql_MyDataSet_Validate.Tables[0].Rows[0][0].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox));
                    return;
                }
            }
            else
            {
                (sender as TextBox).Text = "";
                ajxmngr.Alert("Case is not in system.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox));
                return;
            }

            /////---



            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess_Product_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobProcessInformation_JobEntryNo.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0, 0, 0, 0, 0, (sender as TextBox).Text, "", 0, false);

            (varGridEditableItem[pconst_grdJobProcessInformation_JobProcessDetailID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobProcessDetailID"].ToString();
            (varGridEditableItem[pconst_grdJobProcessInformation_JobProcessID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobProcessID"].ToString();

            (varGridEditableItem[pconst_grdJobProcessInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobEntryID"].ToString();
            (varGridEditableItem[pconst_grdJobProcessInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobEntryReferenceID"].ToString();
            (varGridEditableItem[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox).Text = My_DataRow["JobEntryNo"].ToString();

            (varGridEditableItem[pconst_grdJobProcessInformation_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ProductID"].ToString();
            (varGridEditableItem[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).Text = My_DataRow["ProductCode"].ToString();
            (varGridEditableItem[pconst_grdJobProcessInformation_Product].Controls[0] as TextBox).Text = My_DataRow["Product"].ToString();

            (varGridEditableItem[pconst_grdJobProcessInformation_JobDesignID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobDesignID"].ToString();
            (varGridEditableItem[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).Text = My_DataRow["JobDesignCode"].ToString();
            (varGridEditableItem[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).Text = My_DataRow["JobDesign"].ToString();

            (varGridEditableItem[pconst_grdJobProcessInformation_LastProcessDoneByEmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["LastProcessDoneByEmployeeID"].ToString();
            if ((varGridEditableItem[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox).Text != "")
            {
                if ((varGridEditableItem[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).Text != "")
                {
                    (varGridEditableItem[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).ReadOnly = true;
                    (varGridEditableItem[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                else
                {
                    (varGridEditableItem[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).ReadOnly = false;
                    (varGridEditableItem[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox));
                }

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if ((varGridEditableItem[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).Text != "")
                    {
                        (varGridEditableItem[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).ReadOnly = true;
                        (varGridEditableItem[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_EmployeeCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox));
                    }
                }
                else
                {
                    if ((varGridEditableItem[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).Text != "")
                    {
                        (varGridEditableItem[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).ReadOnly = true;
                        (varGridEditableItem[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Employee].Controls[0] as TextBox));
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).ReadOnly = false;
                        (varGridEditableItem[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox));
                    }
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox));
            }
            (varGridEditableItem[pconst_grdJobProcessInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["EmployeeID"].ToString();
            (varGridEditableItem[pconst_grdJobProcessInformation_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["EmployeeCode"].ToString();
            (varGridEditableItem[pconst_grdJobProcessInformation_Employee].Controls[0] as TextBox).Text = My_DataRow["Employee"].ToString();

            (varGridEditableItem[pconst_grdJobProcessInformation_ProcessPlanID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ProcessPlanID"].ToString();
            (varGridEditableItem[pconst_grdJobProcessInformation_ProcessPlanCode].Controls[0] as TextBox).Text = My_DataRow["ProcessPlanCode"].ToString();
            (varGridEditableItem[pconst_grdJobProcessInformation_ProcessPlan].Controls[0] as TextBox).Text = My_DataRow["ProcessPlan"].ToString();

            (varGridEditableItem[pconst_grdJobProcessInformation_Unit].Controls[0] as RadNumericTextBox).Text = My_DataRow["Units"].ToString();

            if (My_DataRow["IsLast"].ToString() == "")
            {
                (varGridEditableItem[pconst_grdJobProcessInformation_IsLast].Controls[0] as CheckBox).Checked = false;
            }
            else
            {
                (varGridEditableItem[pconst_grdJobProcessInformation_IsLast].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["IsLast"].ToString());
            }

            (varGridEditableItem[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["IssuedReceivedTypeID"].ToString();
            (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ProcessTimeID"].ToString();

            if (My_DataRow["RequiredDesignWise"].ToString() == "")
            {
                (varGridEditableItem[pconst_grdJobProcessInformation_RequiredDesignWise].Controls[0] as CheckBox).Checked = false;
            }
            else
            {
                (varGridEditableItem[pconst_grdJobProcessInformation_RequiredDesignWise].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["RequiredDesignWise"].ToString());
            }

            if (My_DataRow["IsRecordToBeSaved"].ToString() == "")
            {
                (varGridEditableItem[pconst_grdJobProcessInformation_IsRecordToBeSaved].Controls[0] as CheckBox).Checked = false;
            }
            else
            {
                (varGridEditableItem[pconst_grdJobProcessInformation_IsRecordToBeSaved].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["IsRecordToBeSaved"].ToString());
            }

            if ((varGridEditableItem[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox).Text != "")
            {
                (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                if (My_DataRow["GivenTime"].ToString() == "")
                {
                    if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 0)
                    {
                        (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                    }
                }
                else
                {
                    (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["GivenTime"]);
                    (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                }
                if (My_DataRow["ReciveTime"].ToString() == "")
                {
                    if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 1)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker));
                        (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                    }
                }
                else
                {
                    (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["ReciveTime"]);
                    (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    if (My_DataRow["Rework1GivenTime"].ToString() == "")
                    {
                        if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 2)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker));
                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                        }
                        else
                        {
                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                        }
                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework1GivenTime"]);
                        if (My_DataRow["Rework1ReciveTime"].ToString() == "")
                        {
                            if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 3)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker));
                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                            }
                            else
                            {
                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                            }
                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        }
                        else
                        {
                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework1ReciveTime"]);
                            if (My_DataRow["Rework2GivenTime"].ToString() == "")
                            {
                                if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 4)
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker));
                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                }
                                else
                                {
                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                }
                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                            }
                            else
                            {
                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework2GivenTime"]);
                                if (My_DataRow["Rework2ReciveTime"].ToString() == "")
                                {
                                    if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 5)
                                    {
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker));
                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                    }
                                    else
                                    {
                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                    }
                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                                }
                                else
                                {
                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework2ReciveTime"]);
                                    if (My_DataRow["Rework3GivenTime"].ToString() == "")
                                    {
                                        if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 6)
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker));
                                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                        }
                                        else
                                        {
                                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                        }
                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                                    }
                                    else
                                    {
                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework3GivenTime"]);
                                        if (My_DataRow["Rework3ReciveTime"].ToString() == "")
                                        {
                                            if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 7)
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker));
                                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                            }
                                            else
                                            {
                                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                            }
                                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                                        }
                                        else
                                        {
                                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework3ReciveTime"]);
                                            if (My_DataRow["Rework4GivenTime"].ToString() == "")
                                            {
                                                if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 8)
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker));
                                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                                }
                                                else
                                                {
                                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                                }
                                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                                            }
                                            else
                                            {
                                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework4GivenTime"]);
                                                if (My_DataRow["Rework4ReciveTime"].ToString() == "")
                                                {
                                                    if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 9)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker));
                                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                                    }
                                                    else
                                                    {
                                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                                    }
                                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Comments].Controls[0] as TextBox));
                                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework4ReciveTime"]);
                                                }
                                            }
                                        }
                                    }

                                }
                            }
                        }
                    }
                }
            }
            else
            {
                (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
            }

            (varGridEditableItem[pconst_grdJobProcessInformation_Comments].Controls[0] as TextBox).Text = My_DataRow["Comments"].ToString();
            (varGridEditableItem[pconst_grdJobProcessInformation_Comments1].Controls[0] as TextBox).Text = My_DataRow["Comments1"].ToString();

            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet Sql_MyDataSet = new DataSet();
            DataRow My_DataRow;
            string varImpressionno = (varGridEditableItem[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox).Text;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (varImpressionno != "")
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess_Product_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobProcessInformation_JobEntryNo.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), Convert.ToInt32((varGridEditableItem[pconst_grdJobProcessInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((varGridEditableItem[pconst_grdJobProcessInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text), 0, 0, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, "", (sender as TextBox).Text, 0, false);

                (varGridEditableItem[pconst_grdJobProcessInformation_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ProductID"].ToString();
                (varGridEditableItem[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).Text = My_DataRow["ProductCode"].ToString();
                (varGridEditableItem[pconst_grdJobProcessInformation_Product].Controls[0] as TextBox).Text = My_DataRow["Product"].ToString();

                (varGridEditableItem[pconst_grdJobProcessInformation_JobDesignID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobDesignID"].ToString();
                (varGridEditableItem[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).Text = My_DataRow["JobDesignCode"].ToString();
                (varGridEditableItem[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).Text = My_DataRow["JobDesign"].ToString();

                if ((varGridEditableItem[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).Text != "")
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if ((varGridEditableItem[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).Text != "")
                        {
                            (varGridEditableItem[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).ReadOnly = true;
                            (varGridEditableItem[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_EmployeeCode].Controls[0] as TextBox));
                        }
                        else
                        {
                            (varGridEditableItem[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).ReadOnly = false;
                            (varGridEditableItem[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox));
                        }
                    }
                    else
                    {
                        if ((varGridEditableItem[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).Text != "")
                        {
                            (varGridEditableItem[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).ReadOnly = true;
                            (varGridEditableItem[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Employee].Controls[0] as TextBox));
                        }
                        else
                        {
                            (varGridEditableItem[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).ReadOnly = false;
                            (varGridEditableItem[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox));
                        }
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox));
                }

                (varGridEditableItem[pconst_grdJobProcessInformation_ProcessPlanID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ProcessPlanID"].ToString();
                (varGridEditableItem[pconst_grdJobProcessInformation_ProcessPlanCode].Controls[0] as TextBox).Text = My_DataRow["ProcessPlanCode"].ToString();
                (varGridEditableItem[pconst_grdJobProcessInformation_ProcessPlan].Controls[0] as TextBox).Text = My_DataRow["ProcessPlan"].ToString();

                (varGridEditableItem[pconst_grdJobProcessInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["EmployeeID"].ToString();
                (varGridEditableItem[pconst_grdJobProcessInformation_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["EmployeeCode"].ToString();
                (varGridEditableItem[pconst_grdJobProcessInformation_Employee].Controls[0] as TextBox).Text = My_DataRow["Employee"].ToString();

                (varGridEditableItem[pconst_grdJobProcessInformation_LastProcessDoneByEmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["LastProcessDoneByEmployeeID"].ToString();

                (varGridEditableItem[pconst_grdJobProcessInformation_Unit].Controls[0] as RadNumericTextBox).Text = My_DataRow["Units"].ToString();

                if (My_DataRow["IsLast"].ToString() == "")
                {
                    (varGridEditableItem[pconst_grdJobProcessInformation_IsLast].Controls[0] as CheckBox).Checked = false;
                }
                else
                {
                    (varGridEditableItem[pconst_grdJobProcessInformation_IsLast].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["IsLast"].ToString());
                }

                (varGridEditableItem[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["IssuedReceivedTypeID"].ToString();
                (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ProcessTimeID"].ToString();

                if (My_DataRow["RequiredDesignWise"].ToString() == "")
                {
                    (varGridEditableItem[pconst_grdJobProcessInformation_RequiredDesignWise].Controls[0] as CheckBox).Checked = false;
                }
                else
                {
                    (varGridEditableItem[pconst_grdJobProcessInformation_RequiredDesignWise].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["RequiredDesignWise"].ToString());
                }

                if (My_DataRow["IsRecordToBeSaved"].ToString() == "")
                {
                    (varGridEditableItem[pconst_grdJobProcessInformation_IsRecordToBeSaved].Controls[0] as CheckBox).Checked = false;
                }
                else
                {
                    (varGridEditableItem[pconst_grdJobProcessInformation_IsRecordToBeSaved].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["IsRecordToBeSaved"].ToString());
                }

                if ((varGridEditableItem[pconst_grdJobProcessInformation_ProductID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                    (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    if (My_DataRow["GivenTime"].ToString() == "")
                    {
                        if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 0)
                        {
                            (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                        }
                        else
                        {
                            (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                        }
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["GivenTime"]);
                        (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    }
                    if (My_DataRow["ReciveTime"].ToString() == "")
                    {
                        if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 1)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker));
                            (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                        }
                        else
                        {
                            (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                        }
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["ReciveTime"]);
                        (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        if (My_DataRow["Rework1GivenTime"].ToString() == "")
                        {
                            if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 2)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker));
                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                            }
                            else
                            {
                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                            }
                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        }
                        else
                        {
                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework1GivenTime"]);
                            if (My_DataRow["Rework1ReciveTime"].ToString() == "")
                            {
                                if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 3)
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker));
                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                }
                                else
                                {
                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                }
                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                            }
                            else
                            {
                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework1ReciveTime"]);
                                if (My_DataRow["Rework2GivenTime"].ToString() == "")
                                {
                                    if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 4)
                                    {
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker));
                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                    }
                                    else
                                    {
                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                    }
                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                                }
                                else
                                {
                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework2GivenTime"]);
                                    if (My_DataRow["Rework2ReciveTime"].ToString() == "")
                                    {
                                        if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 5)
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker));
                                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                        }
                                        else
                                        {
                                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                        }
                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                                    }
                                    else
                                    {
                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework2ReciveTime"]);
                                        if (My_DataRow["Rework3GivenTime"].ToString() == "")
                                        {
                                            if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 6)
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker));
                                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                            }
                                            else
                                            {
                                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                            }
                                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                                        }
                                        else
                                        {
                                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework3GivenTime"]);
                                            if (My_DataRow["Rework3ReciveTime"].ToString() == "")
                                            {
                                                if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 7)
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker));
                                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                                }
                                                else
                                                {
                                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                                }
                                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                                            }
                                            else
                                            {
                                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework3ReciveTime"]);
                                                if (My_DataRow["Rework4GivenTime"].ToString() == "")
                                                {
                                                    if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 8)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker));
                                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                                    }
                                                    else
                                                    {
                                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                                    }
                                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                                                }
                                                else
                                                {
                                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework4GivenTime"]);
                                                    if (My_DataRow["Rework4ReciveTime"].ToString() == "")
                                                    {
                                                        if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 9)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker));
                                                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                                        }
                                                        else
                                                        {
                                                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                                        }
                                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Comments].Controls[0] as TextBox));
                                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework4ReciveTime"]);
                                                    }
                                                }
                                            }
                                        }

                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                    (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                    (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                    (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                }

                (varGridEditableItem[pconst_grdJobProcessInformation_Comments].Controls[0] as TextBox).Text = My_DataRow["Comments"].ToString();
                (varGridEditableItem[pconst_grdJobProcessInformation_Comments1].Controls[0] as TextBox).Text = My_DataRow["Comments1"].ToString();

                ViewState["SearchComponentButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, varGridEditableItem.ItemIndex, pconst_grdJobProcessInformation_JobEntryNo);
            }
        }

        protected void txtJobDesignCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet Sql_MyDataSet = new DataSet();
            DataRow My_DataRow;
            string varImpressionno = (varGridEditableItem[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox).Text;
            int varProductID;
            varProductID = Convert.ToInt32((varGridEditableItem[pconst_grdJobProcessInformation_ProductID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProductID].Controls[0] as RadNumericTextBox).Text);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (varImpressionno != "" && varProductID != 0)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess_Product_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobProcessInformation_JobEntryNo.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), Convert.ToInt32((varGridEditableItem[pconst_grdJobProcessInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((varGridEditableItem[pconst_grdJobProcessInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text), varProductID, 0, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, "", (sender as TextBox).Text, 0, false);

                if (My_DataRow["JobDesignID"].ToString() != "")
                {
                    (varGridEditableItem[pconst_grdJobProcessInformation_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ProductID"].ToString();
                    (varGridEditableItem[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).Text = My_DataRow["ProductCode"].ToString();
                    (varGridEditableItem[pconst_grdJobProcessInformation_Product].Controls[0] as TextBox).Text = My_DataRow["Product"].ToString();

                    (varGridEditableItem[pconst_grdJobProcessInformation_JobDesignID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobDesignID"].ToString();
                    (varGridEditableItem[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).Text = My_DataRow["JobDesignCode"].ToString();
                    (varGridEditableItem[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).Text = My_DataRow["JobDesign"].ToString();

                    (varGridEditableItem[pconst_grdJobProcessInformation_ProcessPlanID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ProcessPlanID"].ToString();
                    (varGridEditableItem[pconst_grdJobProcessInformation_ProcessPlanCode].Controls[0] as TextBox).Text = My_DataRow["ProcessPlanCode"].ToString();
                    (varGridEditableItem[pconst_grdJobProcessInformation_ProcessPlan].Controls[0] as TextBox).Text = My_DataRow["ProcessPlan"].ToString();

                    (varGridEditableItem[pconst_grdJobProcessInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["EmployeeID"].ToString();
                    (varGridEditableItem[pconst_grdJobProcessInformation_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["EmployeeCode"].ToString();
                    (varGridEditableItem[pconst_grdJobProcessInformation_Employee].Controls[0] as TextBox).Text = My_DataRow["Employee"].ToString();

                    (varGridEditableItem[pconst_grdJobProcessInformation_LastProcessDoneByEmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["LastProcessDoneByEmployeeID"].ToString();

                    (varGridEditableItem[pconst_grdJobProcessInformation_Unit].Controls[0] as RadNumericTextBox).Text = My_DataRow["Units"].ToString();

                    if (My_DataRow["IsLast"].ToString() == "")
                    {
                        (varGridEditableItem[pconst_grdJobProcessInformation_IsLast].Controls[0] as CheckBox).Checked = false;
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdJobProcessInformation_IsLast].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["IsLast"].ToString());
                    }

                    (varGridEditableItem[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["IssuedReceivedTypeID"].ToString();
                    (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ProcessTimeID"].ToString();

                    if (My_DataRow["RequiredDesignWise"].ToString() == "")
                    {
                        (varGridEditableItem[pconst_grdJobProcessInformation_RequiredDesignWise].Controls[0] as CheckBox).Checked = false;
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdJobProcessInformation_RequiredDesignWise].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["RequiredDesignWise"].ToString());
                    }

                    if (My_DataRow["IsRecordToBeSaved"].ToString() == "")
                    {
                        (varGridEditableItem[pconst_grdJobProcessInformation_IsRecordToBeSaved].Controls[0] as CheckBox).Checked = false;
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdJobProcessInformation_IsRecordToBeSaved].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["IsRecordToBeSaved"].ToString());
                    }

                    if (My_DataRow["EmployeeID"].ToString() == "")
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_EmployeeCode].Controls[0] as TextBox));
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Employee].Controls[0] as TextBox));
                        }
                    }

                    if ((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text != "")
                    {
                        (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        if (My_DataRow["GivenTime"].ToString() == "")
                        {
                            if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 0)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker));
                                (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                            }
                            else
                            {
                                (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                            }
                        }
                        else
                        {
                            (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["GivenTime"]);
                            (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        }
                        if (My_DataRow["ReciveTime"].ToString() == "")
                        {
                            if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 1)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker));
                                (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                            }
                            else
                            {
                                (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                            }
                        }
                        else
                        {
                            (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["ReciveTime"]);
                            (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                            if (My_DataRow["Rework1GivenTime"].ToString() == "")
                            {
                                if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 2)
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker));
                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                }
                                else
                                {
                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                }
                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                            }
                            else
                            {
                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework1GivenTime"]);
                                if (My_DataRow["Rework1ReciveTime"].ToString() == "")
                                {
                                    if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 3)
                                    {
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker));
                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                    }
                                    else
                                    {
                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                    }
                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                                }
                                else
                                {
                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework1ReciveTime"]);
                                    if (My_DataRow["Rework2GivenTime"].ToString() == "")
                                    {
                                        if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 4)
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker));
                                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                        }
                                        else
                                        {
                                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                        }
                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                                    }
                                    else
                                    {
                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework2GivenTime"]);
                                        if (My_DataRow["Rework2ReciveTime"].ToString() == "")
                                        {
                                            if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 5)
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker));
                                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                            }
                                            else
                                            {
                                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                            }
                                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                                        }
                                        else
                                        {
                                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework2ReciveTime"]);
                                            if (My_DataRow["Rework3GivenTime"].ToString() == "")
                                            {
                                                if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 6)
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker));
                                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                                }
                                                else
                                                {
                                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                                }
                                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                                            }
                                            else
                                            {
                                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework3GivenTime"]);
                                                if (My_DataRow["Rework3ReciveTime"].ToString() == "")
                                                {
                                                    if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 7)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker));
                                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                                    }
                                                    else
                                                    {
                                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                                    }
                                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                                                }
                                                else
                                                {
                                                    (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework3ReciveTime"]);
                                                    if (My_DataRow["Rework4GivenTime"].ToString() == "")
                                                    {
                                                        if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 8)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker));
                                                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                                        }
                                                        else
                                                        {
                                                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                                        }
                                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                                                    }
                                                    else
                                                    {
                                                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework4GivenTime"]);
                                                        if (My_DataRow["Rework4ReciveTime"].ToString() == "")
                                                        {
                                                            if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 9)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker));
                                                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                                                            }
                                                            else
                                                            {
                                                                (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = null;
                                                            }
                                                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Comments].Controls[0] as TextBox));
                                                            (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = Convert.ToDateTime(My_DataRow["Rework4ReciveTime"]);
                                                        }
                                                    }
                                                }
                                            }

                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
                        (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
                    }

                    (varGridEditableItem[pconst_grdJobProcessInformation_Comments].Controls[0] as TextBox).Text = My_DataRow["Comments"].ToString();
                    (varGridEditableItem[pconst_grdJobProcessInformation_Comments1].Controls[0] as TextBox).Text = My_DataRow["Comments1"].ToString();
                }
                else
                {
                    (varGridEditableItem[pconst_grdJobProcessInformation_JobDesignID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox).Text = "";
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox));
                    }
                }

                ViewState["SearchComponentButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobProcessInformation, varGridEditableItem.ItemIndex, pconst_grdJobProcessInformation_JobEntryNo);
            }
        }

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Department_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobProcessInformation_EmployeeCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", (sender as TextBox).Text, Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), true);
            (varGridEditableItem[pconst_grdJobProcessInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdJobProcessInformation_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdJobProcessInformation_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["SearchComponentButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_EmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Employee].Controls[0] as TextBox));
                }
            }
            else
            {
                if ((varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker));
                }
                else if ((varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker));
                }
                else if ((varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker));
                }
                else if ((varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker));
                }
                else if ((varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker));
                }
                else if ((varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker));
                }
                else if ((varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker));
                }
                else if ((varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker));
                }
                else if ((varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker));
                }
                else if ((varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Comments].Controls[0] as TextBox));
                }
            }
        }

        protected void imgbtnJobProcessno_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobProcessno_TextChanged(sender, e);
        }

        protected void txtJobProcessno_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, txtJobProcessno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobProcessno.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtJobProcessno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobProcessno.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtJobProcessno.Text.Trim(), "", 0, 0, 0, 0);

            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Transactionnumber"].ToString() != "")
            {
                txtJobProcessno.Text = My_DataRow["Transactionnumber"].ToString();
                dtpCurrentDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                ViewState["Search_From_TextChange_Department" + varDepartment_SelectedTabIndex] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCurrentDate);
            }
        }

        protected void imgbtnImpressionno_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtImpressionno_TextChanged(sender, e);
        }

        protected void txtImpressionno_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                if (Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value) != 0)
                {
                    if (Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value) != 0)
                    {
                        // validations
                        DataRow My_DataRow;
                        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtImpressionno.Text.Trim(), true, false, txtImpressionno.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID,
                            objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,
                            objLogin_Information.LoginReferenceID, txtImpressionno.Text.Trim(), "", 0, 0, 0, 0);

                        if (My_DataRow["Transactionnumber"].ToString() != "")
                        {
                            DataSet Sql_MyDataSet_Validate = new DataSet();
                            bool varProcessIlligeble = true;
                            // -- TO CHECK FOR PROCESS AVAIL FOR THAT CASE
                            varProcessIlligeble = BL_Common.Form_Common_Method.JobProcess_Validate(
                            Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess),
                            txtImpressionno.Text.Trim(),
                            Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                           Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0);

                            if (varProcessIlligeble == false)
                            {
                                txtImpressionno.Text = "";
                                ajxmngr.Alert("This case is not eligible for this process");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionno);
                                return;
                            }

                            Sql_MyDataSet_Validate = objWS_ProductionPlanning.Search_Skipped_ProcessDetail((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess,
                            txtImpressionno.Text.Trim(), 0, objLogin_Information.LoginReferenceID,
                            Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                            Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0, "", 0, 2,
                            objLogin_Information.LoginRoleTypeID,
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                            objLogin_Information.LoginUserID);

                            if (Sql_MyDataSet_Validate != null && Sql_MyDataSet_Validate.Tables.Count > 1 && Sql_MyDataSet_Validate.Tables[0].Rows.Count > 0)
                            {
                                txtImpressionno.Text = "";
                                ajxmngr.Alert(Sql_MyDataSet_Validate.Tables[0].Rows[0][0].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionno);
                                return;
                            }
                        }
                        else
                        {
                            txtImpressionno.Text = "";
                            ajxmngr.Alert("Case is not in system.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionno);
                            return;
                        }

                        /////---


                        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess_Product_QuickSearch, txtImpressionno.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtImpressionno.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value), 0, 0, 0, 0, 0, txtImpressionno.Text.Trim(), "", 0, false);
                        txtImpressionno.Text = My_DataRow["JobEntryNo"].ToString();
                        ViewState["ImageButtonClicked"] = false;

                        if (txtImpressionno.Text != "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbIssuingReceivedType);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionno);
                        }
                    }
                    else
                    {
                        ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
                    }

                }
                else
                {
                    ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobProcessInformation_Row"];

                    txtJobEntryNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox), e);
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobProcessInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtProductCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtProductCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Product].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobProcessInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtJobDesignCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtJobDesignCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobProcessInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_EmployeeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Employee].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        #endregion

        #region Set_Date_Time_In_Grid

        protected void Set_Date_Time_In_Grid(GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = e.Item as GridEditableItem;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
            (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
            (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
            (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
            (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
            (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
            (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
            (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;
            (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).Enabled = false;
            (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).Enabled = false;

            if (objLogin_Information.MultiLanguageSupported == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_EmployeeCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobProcessInformation_Employee].Controls[0] as TextBox));
            }

            if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 0)
            {
                (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
                (varGridEditableItem[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
            }
            else if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 1)
            {
                (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
            }
            else if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 2)
            {
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
            }
            else if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 3)
            {
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
            }
            else if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 4)
            {
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
            }
            else if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 5)
            {
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
            }
            else if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 6)
            {
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
            }
            else if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 7)
            {
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
            }
            else if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 8)
            {
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
            }
            else if (Convert.ToByte((varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox).Text) == 9)
            {
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).Enabled = true;
                (varGridEditableItem[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).SelectedDate = objWS_ProductionPlanning.PP_TJobProcess_GetJobProcess_ServerDate();
            }
        }

        #endregion

        #region btnrdwinClose_Click

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            try
            {
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                int varDepartment_SelectedTabIndex = (int)ViewState["Department_SelectedTabIndex"] + 1;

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
                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OrganizationUnit"]) == true)
                            {
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID, false);
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdJobProcessInformation.ID, false);
                                if ((Convert.ToBoolean(varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1]))) == true)
                                {
                                    BL_Common.Grid_Common_Function.Clear_Grid(grdJobProcessInformation);
                                    if ((Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess_Detail].Rows.Count > 0)
                                    {
                                        (Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess_Detail].Rows.Clear();
                                        grdJobProcessInformation.Rebind();
                                    }
                                    ViewState["ConfirmationPostBack_OrganizationUnit"] = false;

                                    ViewState["OrganizationUnitID_Old_Department" + varDepartment_SelectedTabIndex] = hdfOrganizationUnitID.Value;
                                    ViewState["OrganizationUnitCode_Old_Department" + varDepartment_SelectedTabIndex] = txtOrganizationUnitCode.Text;
                                    ViewState["OrganizationUnit_Old_Department" + varDepartment_SelectedTabIndex] = txtOrganizationUnit.Text;
                                    ViewState["GetDetail_Department" + varDepartment_SelectedTabIndex] = false;
                                }
                                else
                                {
                                    hdfOrganizationUnitID.Value = (string)ViewState["OrganizationUnitID_Old_Department" + varDepartment_SelectedTabIndex];
                                    txtOrganizationUnitCode.Text = (string)ViewState["OrganizationUnitCode_Old_Department" + varDepartment_SelectedTabIndex];
                                    txtOrganizationUnit.Text = (string)ViewState["OrganizationUnit_Old_Department" + varDepartment_SelectedTabIndex];
                                }
                                if (hdfOrganizationUnitID.Value != "")
                                {
                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                    {
                                        txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                    }
                                    else
                                    {
                                        txtNumberingType.Text = "";
                                    }
                                    Set_Numbering_System_ViewState();
                                    rdtabJobProcess.SelectedTab.Text = txtOrganizationUnit.Text + " - " + txtProcess.Text;
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                                }
                                else
                                {
                                    cmbNumberingType.Items.Clear();
                                    txtNumberingType.Text = "";
                                    rdtabJobProcess.SelectedTab.Text = ViewState["TabText_Department"].ToString() + varDepartment_SelectedTabIndex;
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                }
                                ViewState["ConfirmationPostBack_OrganizationUnit"] = false;
                            }

                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Process"]) == true)
                            {
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtProcessCode.ID, false);
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdJobProcessInformation.ID, false);
                                if ((Convert.ToBoolean(varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1]))) == true)
                                {
                                    BL_Common.Grid_Common_Function.Clear_Grid(grdJobProcessInformation);
                                    if ((Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess_Detail].Rows.Count > 0)
                                    {
                                        (Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess_Detail].Rows.Clear();
                                        grdJobProcessInformation.Rebind();
                                    }


                                    ViewState["ProcessID_Old_Department" + varDepartment_SelectedTabIndex] = hdfProcessID.Value;
                                    ViewState["ProcessCode_Old_Department" + varDepartment_SelectedTabIndex] = txtProcessCode.Text;
                                    ViewState["Process_Old_Department" + varDepartment_SelectedTabIndex] = txtProcess.Text;
                                    ViewState["GetDetail_Department" + varDepartment_SelectedTabIndex] = false;
                                }
                                else
                                {
                                    hdfProcessID.Value = (string)ViewState["ProcessID_Old_Department" + varDepartment_SelectedTabIndex];
                                    txtProcessCode.Text = (string)ViewState["ProcessCode_Old_Department" + varDepartment_SelectedTabIndex];
                                    txtProcess.Text = (string)ViewState["Process_Old_Department" + varDepartment_SelectedTabIndex];
                                }

                                if (Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value) == 0)
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionno);
                                }

                                //  rdtabJobProcess.SelectedTab.Text = txtDepartment.Text + " - " + txtProcess.Text;
                                rdtabJobProcess.SelectedTab.Text = txtOrganizationUnit.Text + " - " + txtProcess.Text;
                                ViewState["ConfirmationPostBack_Process"] = false;
                            }

                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Department"]) == true)
                            {
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtDepartmentCode.ID, false);
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdJobProcessInformation.ID, false);
                                if ((Convert.ToBoolean(varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1]))) == true)
                                {
                                    BL_Common.Grid_Common_Function.Clear_Grid(grdJobProcessInformation);
                                    if ((Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess_Detail].Rows.Count > 0)
                                    {
                                        (Session["PP_TJobProcess_Detail_Department" + varDepartment_SelectedTabIndex] as DataSet).Tables[pconstDataSet_Table_PP_TJobProcess_Detail].Rows.Clear();
                                        grdJobProcessInformation.Rebind();
                                    }

                                    ViewState["DepartmentID_Old_Department" + varDepartment_SelectedTabIndex] = hdfDepartmentID.Value;
                                    ViewState["DepartmentCode_Old_Department" + varDepartment_SelectedTabIndex] = txtDepartmentCode.Text;
                                    ViewState["Department_Old_Department" + varDepartment_SelectedTabIndex] = txtDepartment.Text;

                                    hdfProcessID.Value = "";
                                    txtProcessCode.Text = "";
                                    txtProcess.Text = "";

                                    ViewState["ProcessID_Old_Department" + varDepartment_SelectedTabIndex] = "";
                                    ViewState["ProcessCode_Old_Department" + varDepartment_SelectedTabIndex] = "";
                                    ViewState["Process_Old_Department" + varDepartment_SelectedTabIndex] = "";
                                }
                                else
                                {
                                    hdfDepartmentID.Value = (string)ViewState["DepartmentID_Old_Department" + varDepartment_SelectedTabIndex];
                                    txtDepartmentCode.Text = (string)ViewState["DepartmentCode_Old_Department" + varDepartment_SelectedTabIndex];
                                    txtDepartment.Text = (string)ViewState["Department_Old_Department" + varDepartment_SelectedTabIndex];

                                    hdfProcessID.Value = (string)ViewState["ProcessID_Old_Department" + varDepartment_SelectedTabIndex];
                                    txtProcessCode.Text = (string)ViewState["ProcessCode_Old_Department" + varDepartment_SelectedTabIndex];
                                    txtProcess.Text = (string)ViewState["Process_Old_Department" + varDepartment_SelectedTabIndex];
                                }

                                if (hdfDepartmentID.Value != "")
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
                                    //   rdtabJobProcess.SelectedTab.Text = txtDepartment.Text + " - " + txtProcess.Text;
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                    //  rdtabJobProcess.SelectedTab.Text = ViewState["TabText_Department"].ToString() + varDepartment_SelectedTabIndex;
                                }
                                ViewState["ConfirmationPostBack_Department"] = false;

                            }
                        }
                        break;

                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                        {
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess);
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
                                        //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess:
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                            {
                                                if (varSearchComponent[2].ToString() == txtJobProcessno.ID.ToString())
                                                {
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(txtJobProcessno);
                                                    varControlArrayList.Add(dtpCurrentDate);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                    if (txtJobProcessno.Text != "")
                                                    {
                                                        ViewState["Search_From_TextChange_Department" + varDepartment_SelectedTabIndex] = true;
                                                        btnSearch_Click(sender, e);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobProcessno);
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
                                                    varControlArrayList.Add(hdfOUCalendarStartingDate);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    rdtabJobProcess.SelectedTab.Text = txtOrganizationUnit.Text + " - " + txtProcess.Text;

                                                    if (grdJobProcessInformation.MasterTableView.Items.Count > 0)
                                                    {
                                                        if ((string)ViewState["OrganizationUnitID_Old_Department" + varDepartment_SelectedTabIndex] != hdfOrganizationUnitID.Value)
                                                        {
                                                            BL_Common.Error_Message.ShowConfirm((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtySeven]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                                            ViewState["ConfirmationPostBack_OrganizationUnit"] = true;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        ViewState["OrganizationUnitID_Old_Department" + varDepartment_SelectedTabIndex] = hdfOrganizationUnitID.Value;
                                                        ViewState["OrganizationUnitCode_Old_Department" + varDepartment_SelectedTabIndex] = txtOrganizationUnitCode.Text;
                                                        ViewState["OrganizationUnit_Old_Department" + varDepartment_SelectedTabIndex] = txtOrganizationUnit.Text;
                                                        if (hdfOrganizationUnitID.Value != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                                                            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                            {
                                                                txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                            }
                                                            else
                                                            {
                                                                txtNumberingType.Text = "";
                                                            }
                                                            Set_Numbering_System_ViewState();
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                                                        }
                                                        else
                                                        {
                                                            cmbNumberingType.Items.Clear();
                                                            txtNumberingType.Text = "";
                                                            rdtabJobProcess.SelectedTab.Text = ViewState["TabText_Department"].ToString() + varDepartment_SelectedTabIndex;
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                        }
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

                                                    //  rdtabJobProcess.SelectedTab.Text = txtDepartment.Text + " - " + txtProcess.Text;

                                                    if (grdJobProcessInformation.MasterTableView.Items.Count > 0)
                                                    {
                                                        if ((string)ViewState["DepartmentID_Old_Department" + varDepartment_SelectedTabIndex] != hdfDepartmentID.Value)
                                                        {
                                                            BL_Common.Error_Message.ShowConfirm((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString(), imgbtnDepartmentCode.ID, hdfSoftwareSubComponentID.ID);
                                                            ViewState["ConfirmationPostBack_Department"] = true;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        ViewState["DepartmentID_Old_Department" + varDepartment_SelectedTabIndex] = hdfDepartmentID.Value;
                                                        ViewState["DepartmentCode_Old_Department" + varDepartment_SelectedTabIndex] = txtDepartmentCode.Text;
                                                        ViewState["Department_Old_Department" + varDepartment_SelectedTabIndex] = txtDepartment.Text;

                                                        hdfProcessID.Value = "";
                                                        txtProcessCode.Text = "";
                                                        txtProcess.Text = "";

                                                        ViewState["ProcessID_Old_Department" + varDepartment_SelectedTabIndex] = hdfProcessID.Value;
                                                        ViewState["ProcessCode_Old_Department" + varDepartment_SelectedTabIndex] = txtProcessCode.Text;
                                                        ViewState["Process_Old_Department" + varDepartment_SelectedTabIndex] = txtProcess.Text;

                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
                                                    }

                                                    if (hdfDepartmentID.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
                                                    }
                                                    else
                                                    {
                                                        //  rdtabJobProcess.SelectedTab.Text = ViewState["TabText_Department"].ToString() + varDepartment_SelectedTabIndex;
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                                    }
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess:
                                            {
                                                if (varSearchComponent[2].ToString() == txtProcessCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfProcessID);
                                                    varControlArrayList.Add(txtProcessCode);
                                                    varControlArrayList.Add(txtProcess);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    //  rdtabJobProcess.SelectedTab.Text = txtDepartment.Text + " - " + txtProcess.Text;
                                                    rdtabJobProcess.SelectedTab.Text = txtOrganizationUnit.Text + " - " + txtProcess.Text;
                                                    if (grdJobProcessInformation.MasterTableView.Items.Count > 0)
                                                    {
                                                        if ((string)ViewState["ProcessID_Old_Department" + varDepartment_SelectedTabIndex] != hdfProcessID.Value)
                                                        {
                                                            BL_Common.Error_Message.ShowConfirm((ViewState["PP_TJobProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_ThirtyFive]["Description"].ToString(), imgbtnProcessCode.ID, hdfSoftwareSubComponentID.ID);
                                                            ViewState["ConfirmationPostBack_Process"] = true;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        ViewState["ProcessID_Old_Department" + varDepartment_SelectedTabIndex] = hdfProcessID.Value;
                                                        ViewState["ProcessCode_Old_Department" + varDepartment_SelectedTabIndex] = txtProcessCode.Text;
                                                        ViewState["Process_Old_Department" + varDepartment_SelectedTabIndex] = txtProcess.Text;
                                                    }

                                                    if (hdfProcessID.Value != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionno);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
                                                    }
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Department_QuickSearch:
                                            {
                                                // string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                                if (varSearchComponent_Grid[2] == grdJobProcessInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobProcessInformation_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdJobProcessInformation_EmployeeCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_EmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_EmployeeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Employee].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_EmployeeCode].Controls[0] as TextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_EmployeeCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Employee].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker).Enabled == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker));
                                                            }
                                                            else if (((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker).Enabled == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker));
                                                            }
                                                            else if (((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker).Enabled == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker));
                                                            }
                                                            else if (((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker).Enabled == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker));
                                                            }
                                                            else if (((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker).Enabled == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker));
                                                            }
                                                            else if (((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker).Enabled == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker));
                                                            }
                                                            else if (((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker).Enabled == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework3GivenTime].Controls[0] as RadDateTimePicker));
                                                            }
                                                            else if (((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker).Enabled == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework3ReciveTime].Controls[0] as RadDateTimePicker));
                                                            }
                                                            else if (((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker).Enabled == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework4GivenTime].Controls[0] as RadDateTimePicker));
                                                            }
                                                            else if (((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker).Enabled == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework4ReciveTime].Controls[0] as RadDateTimePicker));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Comments].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    Session["grdJobProcessInformation_Row"] = null;
                                                }
                                            }
                                            break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess_Product_QuickSearch:
                                            {
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                                    if (varSearchComponent_Grid[2] == grdJobProcessInformation.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobProcessInformation_Row"];
                                                        if ((varSearchComponent[2].ToString() == pconst_grdJobProcessInformation_JobEntryNo) || (varSearchComponent[2].ToString() == pconst_grdJobProcessInformation_ProductCode) || (varSearchComponent[2].ToString() == pconst_grdJobProcessInformation_JobDesignCode))
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_RowID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobProcessDetailID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobProcessID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobEntryID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_ProductID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Product].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobDesignID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobDesign].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_EmployeeID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_EmployeeCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Employee].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Unit].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_IsLast].Controls[0] as CheckBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_GivenTime].Controls[0] as RadDateTimePicker);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_ReciveTime].Controls[0] as RadDateTimePicker);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework1GivenTime].Controls[0] as RadDateTimePicker);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework1ReciveTime].Controls[0] as RadDateTimePicker);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework2GivenTime].Controls[0] as RadDateTimePicker);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Rework2ReciveTime].Controls[0] as RadDateTimePicker);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_ProcessPlanID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_ProcessPlanCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_ProcessPlan].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_IssuedReceievedTypeID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_ProcessTimeID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_RequiredDesignWise].Controls[0] as CheckBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_LastProcessDoneByEmployeeID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_IsRecordToBeSaved].Controls[0] as CheckBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Comments].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_Comments1].Controls[0] as TextBox);

                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                            hdfSearchComponent.Value = "";
                                                            if (varSearchComponent[2].ToString() == pconst_grdJobProcessInformation_JobEntryNo)
                                                            {
                                                                if (((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobEntryNo].Controls[0] as TextBox).Text != "")
                                                                {
                                                                    Set_Date_Time_In_Grid(e1);
                                                                }
                                                            }
                                                            else if (varSearchComponent[2].ToString() == pconst_grdJobProcessInformation_ProductCode)
                                                            {
                                                                if (((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_ProductCode].Controls[0] as TextBox).Text != "")
                                                                {
                                                                    Set_Date_Time_In_Grid(e1);
                                                                }
                                                            }
                                                            else if (varSearchComponent[2].ToString() == pconst_grdJobProcessInformation_JobDesignCode)
                                                            {
                                                                if (((e1.Item as GridEditableItem)[pconst_grdJobProcessInformation_JobDesignCode].Controls[0] as TextBox).Text != "")
                                                                {
                                                                    Set_Date_Time_In_Grid(e1);
                                                                }
                                                            }
                                                        }
                                                        Session["grdJobProcessInformation_Row"] = null;
                                                    }
                                                }
                                                else
                                                {
                                                    if (varSearchComponent[2].ToString() == txtImpressionno.ID.ToString())
                                                    {
                                                        varControlArrayList.Add(txtImpressionno);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    }
                                                }
                                            }
                                            break;
                                    }
                                }

                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                hdfSoftwareSubComponentID.Value = "";
                                hdfSearchComponent.Value = "";
                            }
                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobProcessno);
            }
        }
        #endregion

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

    }
}