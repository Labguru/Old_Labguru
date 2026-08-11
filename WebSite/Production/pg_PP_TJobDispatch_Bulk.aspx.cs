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
using System.IO;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Drawing.Printing;
using RestSharp;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_PP_TJobDispatch_Bulk : System.Web.UI.Page
    {
        #region Varibles_Declaration
        int FilterBaseID = 0;

        const byte pconstDataSet_Table_PP_TJobDispatch_Bulk = 0;
        const byte pconstDataSet_Table_PP_TJobDispatch_BulkDetail = 0;
        bool IsCondition = false;
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        ////Grid New Code
        ////*** Changes required grid column uniquename constants

        const string pconst_grdJobDispatch_Select = "Select";
        const string pconst_grdJobDispatch_JobDeliveryDetailID = "JobDispatchDetailID";
        const string pconst_grdJobDispatch_ReferenceID = "ReferenceID";
        const string pconst_grdJobDispatch_JobDeliveryID = "JobDispatchID";
        const string pconst_grdJobDispatch_JobEntryID = "JobEntryID";
        const string pconst_grdJobDispatch_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdJobDispatch_JobEntryNo = "JobEntryNo";
        const string pconst_grdJobDispatch_OrgUnit = "OrgUnit";
        const string pconst_grdJobDispatch_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdJobDispatch_NumberingSystem = "NumberingSystem";
        const string pconst_grdJobDispatch_NumberingsystemDetailID = "NumberingsystemDetailID";
        const string pconst_grdJobDispatch_ChallanNo = "ChallanNo";
        const string pconst_grdJobDispatch_Type = "Type";
        const string pconst_grdJobDispatch_CustomerID = "CustomerID";
        const string pconst_grdJobDispatch_CustomerCode = "CustomerCode";
        const string pconst_grdJobDispatch_Customer = "Customer";
        const string pconst_grdJobDispatch_JobDeliveryModeID = "JobDeliveryModeID";
        const string pconst_grdJobDispatch_JobDeliveryMode = "JobDeliveryMode";
        const string pconst_grdJobDispatch_CourierID = "CourierID";
        const string pconst_grdJobDispatch_CourierCode = "CourierCode";
        const string pconst_grdJobDispatch_Courier = "Courier";
        const string pconst_grdJobDispatch_OutgoingCourierAWBNo = "OutgoingCourierAWBNo";
        const string pconst_grdJobDispatch_DeliveryBoyEmployeeID = "DeliveryBoyEmployeeID";
        const string pconst_grdJobDispatch_DeliveryBoyEmployeeCode = "DeliveryBoyEmployeeCode";
        const string pconst_grdJobDispatch_DeliveryBoyEmployee = "DeliveryBoyEmployee";
        const string pconst_grdJobDispatch_MobileNumber = "MobileNumber";
        const string pconst_grdJobDispatch_DeliveryConfirmed = "DeliveryConfirmed";
        const string pconst_grdJobDispatch_Remark = "Remark";
        const string pconst_grdJobDispatch_Createdby = "Createdby";
        const string pconst_grdJobDispatch_CreationDate = "CreationDate";
        const string pconst_grdJobDispatch_ModifyBy = "ModifyBy";
        const string pconst_grdJobDispatch_ModificationDate = "ModificationDate";


        const int pconst_grdJobDispatch_ColIndex_Select = 0;
        const int pconst_grdJobDispatch_ColIndex_JobDispatchDetailID = 1;
        const int pconst_grdJobDispatch_ColIndex_ReferenceID = 2;
        const int pconst_grdJobDispatch_ColIndex_JobDispatchID = 3;
        const int pconst_grdJobDispatch_ColIndex_JobEntryID = 4;
        const int pconst_grdJobDispatch_ColIndex_JobEntryReferenceID = 5;
        const int pconst_grdJobDispatch_ColIndex_JobEntryNo = 6;
        const int pconst_grdJobDispatch_ColIndex_OrgUnit = 7;
        const int pconst_grdJobDispatch_ColIndex_OrganizationUnitID = 8;
        const int pconst_grdJobDispatch_ColIndex_NumberingSystem = 9;
        const int pconst_grdJobDispatch_ColIndex_NumberingsystemDetailID = 10;
        const int pconst_grdJobDispatch_ColIndex_ChalanNo = 11;
        const int pconst_grdJobDispatch_ColIndex_Type = 12;
        const int pconst_grdJobDispatch_ColIndex_DeliveryType = 13;
        const int pconst_grdJobDispatch_ColIndex_DeliveryTypeID = 14;
        const int pconst_grdJobDispatch_ColIndex_CustomerID = 15;
        const int pconst_grdJobDispatch_ColIndex_CustomerCode = 16;
        const int pconst_grdJobDispatch_ColIndex_Customer = 17;
        const int pconst_grdJobDispatch_ColIndex_JobDeliveryModeID = 18;
        const int pconst_grdJobDispatch_ColIndex_JobDeliveryMode = 19;
        const int pconst_grdJobDispatch_ColIndex_CourierID = 20;
        const int pconst_grdJobDispatch_ColIndex_CourierCode = 21;
        const int pconst_grdJobDispatch_ColIndex_Courier = 22;
        const int pconst_grdJobDispatch_ColIndex_OutgoingCourierAWBNo = 23;
        const int pconst_grdJobDispatch_ColIndex_DeliveryBoyEmployeeID = 24;
        const int pconst_grdJobDispatch_ColIndex_DeliveryBoyEmployeeCode = 25;
        const int pconst_grdJobDispatch_ColIndex_DeliveryBoyEmployee = 26;
        const int pconst_grdJobDispatch_ColIndex_MobileNumber = 27;
        const int pconst_grdJobDispatch_ColIndex_Remark = 28;
        const int pconst_grdJobDispatch_ColIndex_Createdby = 29;
        const int pconst_grdJobDispatch_ColIndex_CreationDate = 30;
        const int pconst_grdJobDispatch_ColIndex_ModifyBy = 31;
        const int pconst_grdJobDispatch_ColIndex_ModificationDate = 32;


        const string pconst_grdDueToday_Two_AreaID = "AreaID";
        const string pconst_grdDueToday_Two_Area = "Area";
        const string pconst_grdDueToday_Two_Unit = "Unit";

        const int pconst_grdDueToday_Two_ColIndex_AreaID = 0;
        const int pconst_grdDueToday_Two_ColIndex_Area = 1;
        const int pconst_grdDueToday_Two_ColIndex_Unit = 2;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button



        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TJobDispatch_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TJobDispatch_Bulk_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                //Set_Navigate_Button(); NP
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["JobDeliveryID"] = (Session["PP_TJobDispatch_Bulk_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["JobDeliveryID"].ToString();
                ViewState["ReferenceID"] = (Session["PP_TJobDispatch_Bulk_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                //hdfNumberingSystemID.Value = (Session["PP_TJobDispatch_Bulk_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                hdfOrganizationUnitID.Value = (Session["PP_TJobDispatch_Bulk_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["PP_TJobDispatch_Bulk_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["PP_TJobDispatch_Bulk_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;


                cmbNumberingType.Items.Clear();
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch_Bulk, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                }
                Set_Numbering_System_ViewState();
                cmbNumberingType.SelectedValue = (Session["PP_TJobDispatch_Bulk_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                txtNumberingTypeDescription.Text = (Session["PP_TJobDispatch_Bulk_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"].ToString();
                cmbNumberingType.Enabled = false;


                txtJobDeliveryNo.Text = (Session["PP_TJobDispatch_Bulk_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                dtpJobDate.SelectedDate = Convert.ToDateTime((Session["PP_TJobDispatch_Bulk_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                txtReferenceEntryNo.Text = (Session["PP_TJobDispatch_Bulk_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["PP_TJobDispatch_Bulk_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["EntryDate"]);




                lblCreatedBy.Text = (Session["PP_TJobDispatch_Bulk_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["PP_TJobDispatch_Bulk_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["PP_TJobDispatch_Bulk_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["PP_TJobDispatch_Bulk_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();



            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                    varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                    if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblJobDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpJobDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }


                    if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                }

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["PP_TJobDispatch_Bulk_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk], pconst_grdJobDispatch_Select) == false && cmbDispatch.SelectedValue=="0" && txtJobDeliveryNo.Text == "")
                if ((Session["PP_TJobDispatch_Bulk_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Select("Select = true").Length == 0 && cmbDispatch.SelectedValue == "0" && txtJobDeliveryNo.Text == "")
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobDispatch);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (Session["PP_TJobDispatch_Bulk_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);


                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"] = Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailCode"] = cmbNumberingType.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"] = txtNumberingTypeDescription.Text.Trim();
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtJobDeliveryNo.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["TransactionDate"] = dtpJobDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;


                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["PP_TJobDispatch_Bulk_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                //cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                IsCondition = false;
                txtJobDeliveryNo.Text = "";
                txtNumberingTypeDescription.Text = "";
                txtReferenceEntryNo.Text = "";
                txtOutgoingcourier.Text = "";
                txtOutgoingCourierAWBNo.Text = "";
                txtOutgoingdescription.Text = "";
                txtImpressionNo.Text = "";
                //sudhir
                txtCustomer.Text = "";
                txtCustomerCode.Text = "";
                hdfCustomerID.Value = "";
                hdfDeliveryBoyEMPID.Value = "";
                txtDeliveryBoyEMP.Text = "";
                txtArea.Text = "";
                txtAreaCode.Text = "";
                hdfAreaID.Value = "";
                txtDeliveryBoyEMPCode.Text = "";
                txtMobileNo.Text = "";
                txtChalanNo.Text = "";
                lblRecordCount.Text = "";
                cmbFilterOn.SelectedValue = "2";
                cmbDispatch.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbDeliveryMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                //txtRemarks.Text = "";
                //txtTotalweight.Text = "";
                //txtCustomerDescription.Text = "";
                //txtCustomerCode.Text = "";

                dtpJobDate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                hdfoutgoingcourierid.Value = "";
                hdfSoftwareSubComponentID.Value = "";
                hdfJobDeliveryNo.Value = "";
                //hdfOrganizationunitIdSearch.Value = "";
                hdfoutgoingcourierid.Value = "";

                //**************************************

                txtOutgoingcourier.ReadOnly = true;
                imgbtnCourier.Enabled = false;
                txtOutgoingCourierAWBNo.ReadOnly = true;
                txtDeliveryBoyEMPCode.ReadOnly = true;
                imgbtnDeliveryBoyEMP.Enabled = false;
                txtMobileNo.ReadOnly = true;


                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                else
                {
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }

                //Set_Numbering_System_ViewState();
                cmbNumberingType.Enabled = true;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();


                DeliveryModeChange();
                //GridColumnChange();
                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    hdfOUCalendarStartingDate.Value = "";

                    hdfNumberingTypeID.Value = "";
                    cmbNumberingType.Items.Clear();
                    txtNumberingTypeDescription.Text = "";

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
                }


                ViewState["cmbDeliveryMode_Old"] = cmbDeliveryMode.SelectedValue;

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["PP_TJobDispatch_Bulk_DataAdapter"] = null;
                Session["PP_TJobDispatch_Bulk_DataSet"] = null;
                ViewState["JobDeliveryID"] = 0;
                ViewState["ReferenceID"] = 0;
                //btnSave.Enabled = true;
                // DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                // SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobDispatch);
                // Session["PP_TJobDispatch_Bulk_Detail"] = SQL_MyDataSet_Detail_Information;
                (Session["PP_TJobDispatch_Bulk_Detail"] as DataSet).Tables[0].Rows.Clear();
                grdJobDispatch.VirtualItemCount = 0;
                grdJobDispatch.Rebind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                //grdJobDispatch.DataSource = (Session["PP_TJobDispatch_Bulk_Detail"] as DataSet);
                //grdJobDispatch.DataBind();
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Set_Value_To_DateTime_Controls();
            cmbDeliveryMode.SelectedValue = objLogin_Information.LoginCompany == "Illusion" ? Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)) : Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier));
            // Set_Control_DeliveryType_Wise();
            Set_Default_OU_Value();

        }

        #endregion

        #region Set_Control_DeliveryType_Wise

        protected void Set_Control_DeliveryType_Wise()
        {

        }

        #endregion

        #region Set_Value_To_DateTime_Controls

        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            dtpJobDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
        }

        #endregion

        #region Set_Default_OU_Value

        protected void Set_Default_OU_Value()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                trjd1.Visible = true;
                tr2.Visible = true;
                //cmbNumberingType.Items.Clear();
                //cmbNumberingType.DataBind();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch_Bulk, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    hdfNumberingTypeID.Value = cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue;
                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    //Set_Numbering_System_ViewState();                    
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                }
                Set_Numbering_System_ViewState();
                ViewState["NumberingType"] = cmbNumberingType.SelectedIndex;
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                ViewState["NumberingType"] = 0;
                trjd1.Visible = false;
                tr2.Visible = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
        }

        #endregion

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDeliveryMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReceivingMode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
        }
        #endregion

        private void GrdFill_DueToday_Two()
        {


            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string CaseNotAvailable = "";

            DataSet ds = new DataSet();

            ds = new BL_Common.Form_Common_Method().Get_MM_Common_JobDispatchProcessCompleted(objLogin_Information.LoginUserID,
            objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
            (txtImpressionNo.Text == "" ? "" : txtImpressionNo.Text), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAreaID.Value),
            (txtChalanNo.Text == "" ? "" : txtChalanNo.Text),
            Convert.ToInt16(cmbDispatch.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDispatch.SelectedValue), txtJobDeliveryNo.Text == "" ? "" : txtJobDeliveryNo.Text
            , 1, objLogin_Information.LoginCompanyID, Convert.ToInt16(cmbFilterOn.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFilterOn.SelectedValue), FilterBaseID, 0, out CaseNotAvailable);


            ViewState["grdDueToday_Two"] = ds;

            if (cmbFilterOn.SelectedValue == "1")
            {
                grdDueToday_Two.Columns[1].HeaderText = "Area";
            }
            else if (cmbFilterOn.SelectedValue == "2")
            {
                grdDueToday_Two.Columns[1].HeaderText = "City";
            }
            else if (cmbFilterOn.SelectedValue == "3")
            {
                grdDueToday_Two.Columns[1].HeaderText = "Station";
            }
            else
            {
                grdDueToday_Two.Columns[1].HeaderText = "State";
            }

            grdDueToday_Two.DataSource = ds;
            grdDueToday_Two.DataBind();
        }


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

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCustomerCode);
            }
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, txtJobDeliveryNo, txtJobDeliveryNo.ID, imgbtnJobdeliveryno.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtOutgoingcourier, txtOutgoingcourier.ID, imgbtnCourier.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtDeliveryBoyEMPCode, txtDeliveryBoyEMPCode.ID, imgbtnDeliveryBoyEMP.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, txtAreaCode, txtAreaCode.ID, imgbtnArea.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, hlnkHelp);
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch_Bulk, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TJobDispatch_Bulk_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["SetReadOnlyColumn_JobDispatch"] = true;

                    //for Page Load Warning Message
                    string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();

                    if (LiveUrl != "")
                    {
                        HyperLiveUrl.Text = LiveUrl;
                        HyperLiveUrl.NavigateUrl = LiveUrl;
                        tltpPageLoadMessage.Show();
                    }

                    ViewState["cmbDeliverytype_Old"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    ViewState["cmbDeliveryMode_Old"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    ViewState["GridColumnVisible"] = true;
                    ViewState["JobDeliveryID"] = 0;
                    ViewState["ReferenceID"] = 0;
                    ViewState["GridItemClicked"] = false;

                    Fill_Combo();

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Default_Value_In_Controls();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);

                    DeliveryModeChange();
                    Set_Operation_Button();
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobDispatch);
                    Session["PP_TJobDispatch_Bulk_Detail"] = SQL_MyDataSet_Detail_Information;
                    grdJobDispatch.DataSource = SQL_MyDataSet_Detail_Information;
                    grdJobDispatch.DataBind();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    //  GrdFill_DueToday_Two();
                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMJobDelivery);

                    // BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmMJobDelivery, 3158, 4, "", "labguru", "Common_I18N_New", 0);

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
                }
                finally
                {
                    objWS_ProductionPlanning.Dispose();
                }
            }
        }


        protected void grdJobDispatch_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet();
            grdJobDispatch.Rebind();
            ViewState["SetReadOnlyColumn_JobDispatch"] = true;
        }

        private bool RequiredFieldValidation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                if (hdfOrganizationUnitID.Value == "")
                {
                    ajxmngr.Alert("Please Provide OU");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    return false;

                }

                if (cmbNumberingType.SelectedValue == "" || cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert("Please select Numbering System.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                    return false;
                }
            }

            if (cmbNumberingType.SelectedValue != "")
            {
                if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual) && txtJobDeliveryNo.Text == "")
                {
                    ajxmngr.Alert("Please Provide Job Delivery No.");

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
                    return false;
                }
            }

            if (dtpJobDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide Job Delivery Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobDate);
                return false;
            }

            if (dtpEntryDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide Entry Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                return false;
            }

            if (cmbDeliveryMode.SelectedValue == "0")
            {
                ajxmngr.Alert("Please Select Deliver Mode");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
                return false;
            }

            if (cmbDeliveryMode.SelectedValue == "2" && txtDeliveryBoyEMP.Text == "" && cmbDispatch.SelectedValue == "0")
            {
                ajxmngr.Alert("Please Enter Delivery Person");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
                return false;
            }

            if (cmbDeliveryMode.SelectedValue == "1" && txtOutgoingcourier.Text == "" && cmbDispatch.SelectedValue == "0")
            {
                ajxmngr.Alert("Please Enter Out Going Courier");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
                return false;
            }

            if (cmbDeliveryMode.SelectedValue == "1" && txtOutgoingCourierAWBNo.Text == "" && cmbDispatch.SelectedValue == "0")
            {
                ajxmngr.Alert("Please Enter Tracking Number");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingCourierAWBNo);
                return false;
            }

            //if (hdfCustomerID.Value == "" && hdfAreaID.Value == "" && txtChalanNo.Text == "" && txtImpressionNo.Text == "" && cmbDispatch.SelectedValue == "0")
            //{
            //    ajxmngr.Alert("Please Enter either of these Options: Customer ,Area ,Challan No. ,Impression No.");
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            //    return false;
            //}
            return true;
        }
        //sudhir
        protected void grdDueToday_Two_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                //RadGrid grdDueToday_Two = (RadGrid)grdJobDispatch.Items[0].FindControl("grdDueToday_Two");
                grdDueToday_Two.DataSource = (ViewState["grdDueToday_Two"] as DataTable);
            }
        }

        protected void grdDueToday_Two_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DueDate_Edit_Row_Warehouse"]) == true)
            {
                //RadGrid grdDueToday_Two = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Two");
                for (int i = 0; i < grdDueToday_Two.Items.Count; i++)
                {
                    if (i < grdDueToday_Two.Items.Count)
                    {
                        grdDueToday_Two.Items[i].Edit = true;
                    }
                }
                grdDueToday_Two.Rebind();
                ViewState["DueDate_Edit_Row_Warehouse"] = false;

            }
        }

        private void SetSelectColumn()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["PP_TJobDispatch_Bulk_Detail"] as DataSet;
            if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables.Count > 0 && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < grdJobDispatch.MasterTableView.Items.Count; i++)
                {
                    (grdJobDispatch.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_Select]);
                }
            }
        }
        protected void grdDueToday_Two_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {


            //RadGrid grdDueToday_Two = (RadGrid)grdInvoiceDetail.Items[0].FindControl("grdDueToday_Today");
            DataSet dsFromDT = new DataSet();
            dsFromDT.Tables.Add(ViewState["grdDueToday_Two"] as DataTable);
            DataSet SortedDataSet = BL_Common.Helper.TableSortView(dsFromDT, e.SortExpression, e.NewSortOrder);

            grdDueToday_Two.DataSource = SortedDataSet;
            grdDueToday_Two.Rebind();


        }

        //sudhir For second Grid
        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    ReportDocument myReportDocument = new ReportDocument();
                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_Dispatch_Challan.rpt"));
                    ReportDocument myReportDocument1 = new ReportDocument();
                    if (objWS_ProductionPlanning.Show_RPT_PP_Dispatch_Challan_Bulk(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, Convert.ToInt32(ViewState["JobDeliveryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDeliveryID"]), objLogin_Information.LoginCompanyID, Convert.ToInt32(ViewState["ReferenceID"]), "", "", false, 0, 0, (null as DataSet), out myReportDocument1) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        return;
                    }
                    objWS_ProductionPlanning.Dispose();
                }
                catch (Exception ex)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginUserID == 0)
            {
                ajxmngr.Alert("Session Expired !");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                return;
            }

            if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["PP_TJobDispatch_Bulk_DataSet"] != null))
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    string varJobDeliveryTransactionNumber;
                    int varJobDeliveryID;
                    int varError_Number = 0;
                    int varJobDeliveryReferenceID;
                    DataSet ds = new DataSet();

                    try
                    {
                        varError_Number = objWS_ProductionPlanning.PP_TJobDispatch_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch_Bulk,
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            Convert.ToInt16(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                            txtJobDeliveryNo.Text, Convert.ToDateTime(dtpJobDate.SelectedDate), txtReferenceEntryNo.Text,
                            Convert.ToDateTime(dtpEntryDate.SelectedDate), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID,
                            Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (DataSet)Session["PP_TJobDispatch_Bulk_Detail"],
                            out varJobDeliveryTransactionNumber, out varJobDeliveryID, out varJobDeliveryReferenceID, out ds);
                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            if (varError_Number == 0)
                            {
                                //if (Convert.ToBoolean(ConfigurationManager.AppSettings["FireBaseApplicable"]) == true)
                                //{
                                //    try
                                //    {
                                //        FireBaseActivity((Session["PP_TJobDispatch_Bulk_Detail"] as DataSet), "Case", "", 3158);
                                //    }
                                //    catch (Exception ex)
                                //    {
                                //        ajxmngr.Alert(ex.Message);
                                //        throw;
                                //    }
                                //}

                                if (Convert.ToBoolean(ConfigurationManager.AppSettings["Chat_21Applicable"]) == true)
                                {
                                    try
                                    {
                                        Cometchat_Activity((Session["PP_TJobDispatch_Bulk_Detail"] as DataSet), "Case", "", 3165);
                                    }
                                    catch (Exception ex)
                                    {
                                        ajxmngr.Alert(ex.Message);
                                        throw;
                                    }
                                }
                            }
                            Clear_Page_Control(true);
                            if (ds != null) // && dt.Rows.Count == 1
                            {
                                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                                ReportDocument myReportDocument = new ReportDocument();
                                ReportDocument myReportDocument1 = new ReportDocument();
                                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_Dispatch_Challan_Bulk.rpt"));
                                if (objWS_ProductionPlanning.Show_RPT_PP_Dispatch_Challan_Bulk(Session, this, myReportDocument,
                                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID,
                                    objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                    objLogin_Information.LoginUserID,
                                    varJobDeliveryID, objLogin_Information.LoginCompanyID,
                                    varJobDeliveryReferenceID,
                                    Convert.ToString(ds.DataSetName),
                                    Convert.ToString(ds.Tables[0].TableName),
                                    false, 0, 0, ds, out myReportDocument1) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    return;
                                }
                            }
                            //  Clear_Page_Control(true);                         
                            //lblMessage.Text = "Record Save Successfully";
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varJobDeliveryTransactionNumber;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                            // GrdFill_DueToday_Two();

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
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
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
                        objWS_ProductionPlanning.Dispose();
                    }
                }
            }
        }

        //protected void btnSearch_Click(object sender, EventArgs e)
        //{
        //    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
        //    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
        //    DataSet Sql_MyDataSet = new DataSet();
        //    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
        //    DataSet ds = new DataSet();
        //    string CaseNotAvailable = "";

        //    try
        //    {
        //        if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
        //        {
        //           ds = new BL_Common.Form_Common_Method().Get_MM_Common_JobDispatchProcessCompleted(objLogin_Information.LoginUserID,
        //                objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
        //                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
        //                (txtImpressionNo.Text == "" ? "" : txtImpressionNo.Text), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAreaID.Value),
        //                (txtChalanNo.Text == "" ? "" : txtChalanNo.Text),1,
        //                Convert.ToInt32(hdfJobDeliveryNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDeliveryNo.Value),0, out CaseNotAvailable);
        //        }
        //        else
        //        {
        //            SearchResult = objWS_ProductionPlanning.PP_TJobDispatch_Bulk_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (short)objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), txtJobDeliveryNo.Text, Convert.ToDateTime(dtpJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
        //                0, 0, "", out Sql_MyDataSet, out SQL_MyDataAdapter, objLogin_Information.NullDate, objLogin_Information.NullDate);
        //        }
        //            Session["PP_TJobDispatch_Bulk_Detail"] = ds;
        //            ViewState["SetReadOnlyColumn_JobDispatch"] = true;
        //            grdJobDispatch.DataSource = (Session["PP_TJobDispatch_Bulk_Detail"] as DataSet);
        //            grdJobDispatch.DataBind();
        //            ViewState["ImageButtonClicked"] = false;
        //            btnSave.Enabled = false;
        //            //Set_Control_Value_From_DataSet();
        //            //Set_Operation_Button();
        //            //lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();

        //    }
        //    catch
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
        //    }
        //    finally
        //    {
        //        objWS_ProductionPlanning = null;
        //        Sql_MyDataSet = null;
        //        SQL_MyDataAdapter = null;
        //    }

        //}

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            //  GrdFill_DueToday_Two();
            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_TJobDispatch_Bulk_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records

                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_TJobDispatch_Bulk_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                        //btnSave.Enabled = true;
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        // GrdFill_DueToday_Two();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text);
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (hdfOrganizationUnitID.Value != "")
            {
                cmbNumberingType.Items.Clear();
                //  cmbNumberingType.DataBind();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch_Bulk, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    hdfNumberingTypeID.Value = cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue;
                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                }
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                ViewState["NumberingType"] = cmbNumberingType.SelectedIndex;
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                hdfNumberingTypeID.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }

        protected void txtJobDeliveryNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtJobDeliveryNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobDeliveryNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch_Bulk, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtJobDeliveryNo.Text.Trim(), "", 0, 0, 0, 0);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                hdfJobDeliveryNo.Value = My_DataRow["ID"].ToString();
                txtJobDeliveryNo.Text = My_DataRow["TransactionNumber"].ToString();
                dtpJobDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                ViewState["Search_From_TextChange"] = true;
                //IsCondition = false;
                cmbDispatch.SelectedValue = "1";
                btnGetDetails_Click(null, null);
            }
            else
            {
                if (txtJobDeliveryNo.Text != "")
                {
                    if (dtpJobDate.SelectedDate != null)
                    {
                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobDate);
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
                }
            }

        }

        protected void txtOutgoingcourier_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtOutgoingcourier.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOutgoingcourier.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfoutgoingcourierid.Value = My_DataRow["ID"].ToString();
            txtOutgoingcourier.Text = My_DataRow["Code"].ToString();
            txtOutgoingdescription.Text = My_DataRow["Description"].ToString();

            if (hdfoutgoingcourierid.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingCourierAWBNo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
            }
        }

        protected void txtDeliveryBoyEMPCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtDeliveryBoyEMPCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDeliveryBoyEMPCode.ID, out My_DataRow
            , (byte)BL_Common.Common.Enum_SituationID.Five, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
            );
            ViewState["ImageButtonClicked"] = false;
            hdfDeliveryBoyEMPID.Value = My_DataRow["ID"].ToString();
            txtDeliveryBoyEMPCode.Text = My_DataRow["Code"].ToString();
            txtDeliveryBoyEMP.Text = My_DataRow["Description"].ToString();
            txtMobileNo.Text = My_DataRow["ContactNumber"].ToString();

            if (hdfDeliveryBoyEMPID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMobileNo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
            }

        }

        protected void cmbNumberingType_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            hdfNumberingTypeID.Value = cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue;
            txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
            if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
        }

        protected void cmbDeliveryMode_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            DeliveryModeChange();

            if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)))
            {
                hdfDeliveryBoyEMPID.Value = "";
                txtMobileNo.Text = "";
                txtDeliveryBoyEMPCode.Text = "";
                txtDeliveryBoyEMP.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingCourierAWBNo);

            }
            else if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)))
            {
                hdfoutgoingcourierid.Value = "";
                txtOutgoingcourier.Text = "";
                txtOutgoingdescription.Text = "";
                txtOutgoingCourierAWBNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);

            }
            else
            {
                hdfDeliveryBoyEMPID.Value = "";
                txtDeliveryBoyEMPCode.Text = "";
                txtDeliveryBoyEMP.Text = "";
                hdfoutgoingcourierid.Value = "";
                txtOutgoingcourier.Text = "";
                txtOutgoingdescription.Text = "";
                txtOutgoingCourierAWBNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
            }

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobDispatch);
            Session["PP_TJobDispatch_Bulk_Detail"] = SQL_MyDataSet_Detail_Information;
            grdJobDispatch.DataSource = SQL_MyDataSet_Detail_Information;
            grdJobDispatch.DataBind();
        }

        protected void txtImpressionNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (txtImpressionNo.Text.Trim() == "")
            {
                txtImpressionNo.Text = "";
                ajxmngr.Alert("Please provide Impression no.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                return;
            }
            DataRow[] drExisting = (Session["PP_TJobDispatch_Bulk_Detail"] as DataSet).Tables[0].Select("JobEntryNo = '" + txtImpressionNo.Text.Trim() + "' and Select = True");
            if (drExisting.Length > 0)
            {
                txtImpressionNo.Text = "";
                ajxmngr.Alert("Provided Impression no. already exists.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                return;
            }
            else
            {
                if (cmbDeliveryMode.Text != "")
                {
                    if (cmbDeliveryMode.Text == "Courier" ? txtOutgoingcourier.Text != "" && txtOutgoingCourierAWBNo.Text != "" : txtDeliveryBoyEMPCode.Text != "")
                    {

                        string CaseNotAvailable = "";

                        DataSet ds = new DataSet();
                        DataRow dr = (Session["PP_TJobDispatch_Bulk_Detail"] as DataSet).Tables[0].NewRow();

                        ds = new BL_Common.Form_Common_Method().Get_MM_Common_JobDispatchProcessCompleted(objLogin_Information.LoginUserID,
                            objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            (txtImpressionNo.Text.Trim() == "" ? "" : txtImpressionNo.Text.Trim()), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAreaID.Value),
                            (txtChalanNo.Text == "" ? "" : txtChalanNo.Text),
                            Convert.ToInt16(cmbDispatch.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDispatch.SelectedValue), txtJobDeliveryNo.Text == "" ? "" : txtJobDeliveryNo.Text
                            , 0, objLogin_Information.LoginCompanyID, Convert.ToInt16(cmbFilterOn.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFilterOn.SelectedValue), FilterBaseID, 0, out CaseNotAvailable);

                        if (CaseNotAvailable != "")
                        {
                            ajxmngr.Alert(CaseNotAvailable);
                            txtImpressionNo.Text = "";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                            return;
                        }
                        else
                        {
                            if (ds != null && ds.Tables[0].Rows.Count > 0)
                            {
                                dr[pconst_grdJobDispatch_JobEntryNo] = ds.Tables[0].Rows[0]["JobEntryNo"].ToString();
                                txtImpressionNo.Text = ds.Tables[0].Rows[0]["JobEntryNo"].ToString();
                                dr[pconst_grdJobDispatch_JobEntryID] = ds.Tables[0].Rows[0]["JobEntryID"].ToString();
                                dr["Type"] = ds.Tables[0].Rows[0]["Type"].ToString();
                                dr["DeliveryType"] = ds.Tables[0].Rows[0]["DeliveryType"].ToString();
                                dr["DeliveryTypeID"] = ds.Tables[0].Rows[0]["DeliveryTypeID"].ToString();
                                dr[pconst_grdJobDispatch_JobEntryReferenceID] = ds.Tables[0].Rows[0]["JobEntryReferenceID"].ToString();
                                dr[pconst_grdJobDispatch_CustomerID] = ds.Tables[0].Rows[0]["CustomerID"].ToString();
                                dr[pconst_grdJobDispatch_CustomerCode] = ds.Tables[0].Rows[0]["CustomerCode"].ToString();
                                dr[pconst_grdJobDispatch_Customer] = ds.Tables[0].Rows[0]["Customer"].ToString();
                                dr[pconst_grdJobDispatch_OrgUnit] = ds.Tables[0].Rows[0]["OrgUnit"].ToString();
                                dr[pconst_grdJobDispatch_OrganizationUnitID] = ds.Tables[0].Rows[0]["OrganizationUnitID"].ToString();
                                dr[pconst_grdJobDispatch_NumberingSystem] = ds.Tables[0].Rows[0]["NumberingSystem"].ToString();
                                dr["ChallanNo"] = ds.Tables[0].Rows[0]["ChallanNo"].ToString();
                                dr[pconst_grdJobDispatch_NumberingsystemDetailID] = ds.Tables[0].Rows[0]["NumberingsystemDetailID"].ToString();
                                dr[pconst_grdJobDispatch_Select] = true;
                                dr[pconst_grdJobDispatch_JobDeliveryDetailID] = ds.Tables[0].Rows[0]["JobDispatchDetailID"].ToString();
                                dr[pconst_grdJobDispatch_ReferenceID] = ds.Tables[0].Rows[0]["ReferenceID"].ToString();
                                dr[pconst_grdJobDispatch_JobDeliveryID] = ds.Tables[0].Rows[0]["JobDispatchID"].ToString();
                                dr["ProductID"] = ds.Tables[0].Rows[0]["ProductID"].ToString();
                                dr[pconst_grdJobDispatch_JobDeliveryModeID] = cmbDeliveryMode.SelectedValue;
                                dr[pconst_grdJobDispatch_JobDeliveryMode] = cmbDeliveryMode.SelectedItem.Text;
                                if (Convert.ToByte(cmbDeliveryMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
                                {
                                    dr[pconst_grdJobDispatch_CourierID] = hdfoutgoingcourierid.Value == "" ? "0" : hdfoutgoingcourierid.Value;
                                    dr[pconst_grdJobDispatch_CourierCode] = txtOutgoingcourier.Text;
                                    dr[pconst_grdJobDispatch_Courier] = txtOutgoingdescription.Text;
                                    dr[pconst_grdJobDispatch_OutgoingCourierAWBNo] = txtOutgoingCourierAWBNo.Text;
                                    dr[pconst_grdJobDispatch_DeliveryBoyEmployeeID] = 0;
                                }
                                else if (Convert.ToByte(cmbDeliveryMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))
                                {
                                    dr[pconst_grdJobDispatch_DeliveryBoyEmployeeID] = hdfDeliveryBoyEMPID.Value == "" ? "0" : hdfDeliveryBoyEMPID.Value;
                                    dr[pconst_grdJobDispatch_DeliveryBoyEmployeeCode] = txtDeliveryBoyEMPCode.Text;
                                    dr[pconst_grdJobDispatch_DeliveryBoyEmployee] = txtDeliveryBoyEMP.Text;
                                    dr[pconst_grdJobDispatch_MobileNumber] = txtMobileNo.Text;
                                    dr[pconst_grdJobDispatch_CourierID] = 0;
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                ViewState["SetReadOnlyColumn_JobDispatch"] = true;
                                (Session["PP_TJobDispatch_Bulk_Detail"] as DataSet).Tables[0].Rows.Add(dr);
                                grdJobDispatch.DataSource = (Session["PP_TJobDispatch_Bulk_Detail"] as DataSet);
                                grdJobDispatch.VirtualItemCount = (Session["PP_TJobDispatch_Bulk_Detail"] as DataSet).Tables[0].Rows.Count;
                                grdJobDispatch.Rebind();

                            }



                            txtImpressionNo.Text = "";

                        }
                    }
                    else
                    {
                        txtImpressionNo.Text = "";
                        if (cmbDeliveryMode.Text == "Courier")
                        {
                            if (txtOutgoingCourierAWBNo.Text == "" && txtOutgoingcourier.Text == "")
                            {
                                txtOutgoingcourier.Text = "";
                                ajxmngr.Alert("Please provide Out. courier and Tracking no.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
                            }
                            else if (txtOutgoingCourierAWBNo.Text == "")
                            {
                                txtOutgoingCourierAWBNo.Text = "";
                                ajxmngr.Alert("Please provide Tracking no.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingCourierAWBNo);
                            }
                            else if (txtOutgoingcourier.Text == "")
                            {
                                txtOutgoingcourier.Text = "";
                                ajxmngr.Alert("Please provide Out. courier.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
                            }

                        }
                        else if (cmbDeliveryMode.Text == "Delivery Person" && txtDeliveryBoyEMPCode.Text == "")
                        {
                            txtDeliveryBoyEMPCode.Text = "";
                            ajxmngr.Alert("Please provide Delivery person.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
                        }
                    }
                }
                else
                {
                    txtImpressionNo.Text = "";
                    if (cmbDeliveryMode.Text == "Courier")
                    {
                        if (txtOutgoingCourierAWBNo.Text == "" && txtOutgoingcourier.Text == "")
                        {
                            txtOutgoingcourier.Text = "";
                            ajxmngr.Alert("Please provide Out. courier and Tracking no.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
                        }
                        else if (txtOutgoingCourierAWBNo.Text == "")
                        {
                            txtOutgoingCourierAWBNo.Text = "";
                            ajxmngr.Alert("Please provide Tracking no.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingCourierAWBNo);
                        }
                        else if (txtOutgoingcourier.Text == "")
                        {
                            txtOutgoingcourier.Text = "";
                            ajxmngr.Alert("Please provide Out. courier.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
                        }

                    }
                    else if (cmbDeliveryMode.Text == "Delivery Person" && txtDeliveryBoyEMPCode.Text == "")
                    {
                        txtDeliveryBoyEMPCode.Text = "";
                        ajxmngr.Alert("Please provide Delivery person.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
                    }
                }
            }
        }

        private void DeliveryModeChange()
        {
            if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)))
            {
                txtOutgoingcourier.ReadOnly = false;
                imgbtnCourier.Enabled = true;
                txtOutgoingCourierAWBNo.ReadOnly = false;
                txtDeliveryBoyEMPCode.ReadOnly = true;
                imgbtnDeliveryBoyEMP.Enabled = false;
                txtMobileNo.ReadOnly = true;

                txtOutgoingcourier.Visible = true;
                imgbtnCourier.Visible = true;
                txtOutgoingCourierAWBNo.Visible = true;
                txtOutgoingdescription.Visible = true;
                // lblOrganizationUnitCode.Visible = true;
                lblOutgoingcourier.Visible = true;
                lblOutgoingCourierAWBNo.Visible = true;

                txtDeliveryBoyEMPCode.Visible = false;
                imgbtnDeliveryBoyEMP.Visible = false;
                txtMobileNo.Visible = false;
                txtDeliveryBoyEMP.Visible = false;
                lblDeliveryBoyEMP.Visible = false;
                lblMobileNo.Visible = false;


                //grdJobDispatch.MasterTableView.GetColumnSafe("CourierID").Visible = true;
                //grdJobDispatch.MasterTableView.GetColumnSafe("CourierCode").Visible = true;
                //grdJobDispatch.MasterTableView.GetColumnSafe("Courier").Visible = true;
                //grdJobDispatch.MasterTableView.GetColumnSafe("OutgoingCourierAWBNo").Visible = true;

                //grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_CourierID].Visible = true;
                //grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_CourierCode].Visible = true;
                //grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_Courier].Visible = true;
                //grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_OutgoingCourierAWBNo].Visible = true;

                //grdJobDispatch.MasterTableView.GetColumnSafe("DeliveryBoyEmployeeID").Visible = false;
                //grdJobDispatch.MasterTableView.GetColumnSafe("DeliveryBoyEmployeeCode").Visible = false;
                //grdJobDispatch.MasterTableView.GetColumnSafe("DeliveryBoyEmployee").Visible = false;
                //grdJobDispatch.MasterTableView.GetColumnSafe("MobileNumber").Visible = false;

                //grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_JobDeliveryModeID].Visible = false;

                //grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_DeliveryBoyEmployeeCode].Visible = false;
                grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_DeliveryBoyEmployee].Visible = false;
                grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_MobileNumber].Visible = false;

                grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_Courier].Visible = true;
                grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_OutgoingCourierAWBNo].Visible = true;

                grdJobDispatch.Rebind();

                //btnChangeTrackingNo.Enabled = true; NP
                SearchDefaultCourier();
            }
            else
            {
                grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_DeliveryBoyEmployee].Visible = true;
                grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_MobileNumber].Visible = true;

                grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_Courier].Visible = false;
                grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_OutgoingCourierAWBNo].Visible = false;
            }

            if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)))
            {
                txtOutgoingcourier.ReadOnly = true;
                imgbtnCourier.Enabled = false;
                txtOutgoingCourierAWBNo.ReadOnly = true;
                txtDeliveryBoyEMPCode.ReadOnly = false;
                imgbtnDeliveryBoyEMP.Enabled = true;
                txtMobileNo.ReadOnly = false;

                txtOutgoingcourier.Visible = false;
                imgbtnCourier.Visible = false;
                txtOutgoingCourierAWBNo.Visible = false;
                txtOutgoingdescription.Visible = false;
                //lblOrganizationUnitCode.Visible = false;
                lblOutgoingcourier.Visible = false;
                lblOutgoingCourierAWBNo.Visible = false;

                txtDeliveryBoyEMPCode.Visible = true;
                imgbtnDeliveryBoyEMP.Visible = true;
                txtMobileNo.Visible = true;
                txtDeliveryBoyEMP.Visible = true;
                lblDeliveryBoyEMP.Visible = true;
                lblMobileNo.Visible = true;

                //grdJobDispatch.MasterTableView.GetColumnSafe("DeliveryBoyEmployeeID").Visible = true;
                //grdJobDispatch.MasterTableView.GetColumnSafe("DeliveryBoyEmployeeCode").Visible = true;
                //grdJobDispatch.MasterTableView.GetColumnSafe("DeliveryBoyEmployee").Visible = true;
                //grdJobDispatch.MasterTableView.GetColumnSafe("MobileNumber").Visible = true;

                //grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_JobDeliveryModeID].Visible = true;


                //grdJobDispatch.MasterTableView.GetColumnSafe("CourierID").Visible = false;
                //grdJobDispatch.MasterTableView.GetColumnSafe("CourierCode").Visible = false;
                //grdJobDispatch.MasterTableView.GetColumnSafe("Courier").Visible = false;
                //grdJobDispatch.MasterTableView.GetColumnSafe("OutgoingCourierAWBNo").Visible = false;

                //grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_CourierID].Visible = false;

                //grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_CourierCode].Visible = false;
                grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_Courier].Visible = false;
                grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_OutgoingCourierAWBNo].Visible = false;

                grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_DeliveryBoyEmployee].Visible = true;
                grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_MobileNumber].Visible = true;
                //btnChangeTrackingNo.Enabled = false; NP
                grdJobDispatch.Rebind();
            }
            else
            {
                grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_Courier].Visible = true;
                grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_OutgoingCourierAWBNo].Visible = true;

                grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_DeliveryBoyEmployee].Visible = false;
                grdJobDispatch.Columns[pconst_grdJobDispatch_ColIndex_MobileNumber].Visible = false;
            }

            //else
            //{
            //    txtOutgoingcourier.ReadOnly = true;
            //    imgbtnCourier.Enabled = false;
            //    txtOutgoingCourierAWBNo.ReadOnly = true;
            //    txtDeliveryBoyEMPCode.ReadOnly = true;
            //    imgbtnDeliveryBoyEMP.Enabled = false;
            //    txtMobileNo.ReadOnly = true;

            //    grdJobDispatch.MasterTableView.GetColumnSafe("DeliveryBoyEmployeeID").Visible = true;
            //    grdJobDispatch.MasterTableView.GetColumnSafe("DeliveryBoyEmployeeCode").Visible = true;
            //    grdJobDispatch.MasterTableView.GetColumnSafe("DeliveryBoyEmployee").Visible = true;
            //    grdJobDispatch.MasterTableView.GetColumnSafe("MobileNumber").Visible = true;

            //    grdJobDispatch.MasterTableView.GetColumnSafe("CourierID").Visible = true;
            //    grdJobDispatch.MasterTableView.GetColumnSafe("CourierCode").Visible = true;
            //    grdJobDispatch.MasterTableView.GetColumnSafe("Courier").Visible = true;
            //    grdJobDispatch.MasterTableView.GetColumnSafe("OutgoingCourierAWBNo").Visible = true;
            //    //btnChangeTrackingNo.Enabled = false; NP
            //}
        }



        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnCourier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOutgoingcourier_TextChanged(sender, e);
        }

        protected void imgbtnDeliveryBoyEMP_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDeliveryBoyEMPCode_TextChanged(sender, e);
        }

        protected void imgbtnJobdeliveryno_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobDeliveryNo_TextChanged(sender, e);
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

                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                        {
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch_Bulk);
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

                                            if (varSearchComponent[2].ToString() == txtDeliveryBoyEMPCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfDeliveryBoyEMPID);
                                                varControlArrayList.Add(txtDeliveryBoyEMPCode);
                                                varControlArrayList.Add(txtDeliveryBoyEMP);
                                                varControlArrayList.Add(txtMobileNo);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length); //Result_Pattern_4
                                                if (hdfDeliveryBoyEMPID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                                }
                                            }

                                            else if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdJobDispatch.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdEmployeeAdvance_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdJobDispatch_DeliveryBoyEmployee)
                                                    {
                                                        varControlArrayList.Add(grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add(grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_DeliveryBoyEmployeeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add(grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_DeliveryBoyEmployee].Controls[0] as TextBox);
                                                        varControlArrayList.Add(grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_MobileNumber].Controls[0] as RadNumericTextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (varControlArrayList.Add(grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).ToString() == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_DeliveryBoyEmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_MobileNumber].Controls[0] as RadDatePicker));
                                                        }
                                                    }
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

                                                if (hdfOrganizationUnitID.Value != "")
                                                {
                                                    cmbNumberingType.Items.Clear();
                                                    cmbNumberingType.DataBind();


                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch_Bulk, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                        {
                                                            hdfNumberingTypeID.Value = cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue;
                                                            txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                            Set_Numbering_System_ViewState();
                                                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                                                        }
                                                        else
                                                        {
                                                            txtNumberingTypeDescription.Text = "";
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        txtNumberingTypeDescription.Text = "";
                                                    }
                                                    ViewState["NumberingType"] = cmbNumberingType.SelectedIndex;
                                                }
                                                else
                                                {
                                                    cmbNumberingType.Items.Clear();
                                                    ViewState["NumberingType"] = 0;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }

                                            }
                                        }
                                        break;

                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtJobDeliveryNo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfJobDeliveryNo);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtJobDeliveryNo);
                                                varControlArrayList.Add(dtpJobDate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_10, varSearchComponent.Length);
                                                cmbDispatch.SelectedValue = "1";
                                                if (txtJobDeliveryNo.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    //IsCondition = false;
                                                    btnGetDetails_Click(null, null);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                        {//
                                            if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(txtCustomerCode);
                                                varControlArrayList.Add(txtCustomer);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfCustomerID.Value != "")
                                                {

                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
                                                }
                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea:
                                        {

                                            if (varSearchComponent[2].ToString() == txtAreaCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfAreaID);
                                                varControlArrayList.Add(txtAreaCode);
                                                varControlArrayList.Add(txtArea);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfAreaID.Value != "")
                                                {

                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAreaCode);
                                                }
                                            }
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOutgoingcourier.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfoutgoingcourierid);
                                                varControlArrayList.Add(txtOutgoingcourier);
                                                varControlArrayList.Add(txtOutgoingdescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfoutgoingcourierid.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                                }
                                            }

                                            else
                                            {
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobDispatch_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdJobDispatch_CourierCode)
                                                    {
                                                        varControlArrayList.Add(grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_CourierID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add(grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_CourierCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add(grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_Courier].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSearchComponent.Value = "";
                                                        Session["grdJobDispatch_Row"] = null;

                                                        if ((grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_CourierID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_CourierCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_Courier].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_OutgoingCourierAWBNo].Controls[0] as TextBox));
                                                        }

                                                    }
                                                }
                                            }

                                            break;

                                        }
                                }
                            }
                            break;
                        }
                }
                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                hdfSoftwareSubComponentID.Value = "";
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdJobDispatch_Row"];
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            if (hdfSearchComponent.Value != "")
            {
                ViewState["ImageButtonClicked"] = true;
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier))
                {
                    txtCourier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobDispatch_Courier].Controls[0] as TextBox), e);

                }

                else if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    txtDeliveryBoy_TextChanged(((e1.Item as GridEditableItem)[pconst_grdJobDispatch_DeliveryBoyEmployee].Controls[0] as TextBox), e);

                }
            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        private void SearchDefaultCourier()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            SearchResult = objWS_ProductionPlanning.PP_MCourier_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", "", "", "", true, false, false, out Sql_MyDataSet, out SQL_MyDataAdapter);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                hdfoutgoingcourierid.Value = Sql_MyDataSet.Tables[0].Rows[0]["CourierID"].ToString();
                txtOutgoingcourier.Text = Sql_MyDataSet.Tables[0].Rows[0]["Code"].ToString();
                txtOutgoingdescription.Text = Sql_MyDataSet.Tables[0].Rows[0]["Description"].ToString();
            }
            objWS_ProductionPlanning.Dispose();
        }
        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow);

            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomer.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            else
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }

        }

        protected void txtAreaCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, txtAreaCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAreaCode.ID, out My_DataRow);//, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, "", txtCustomerCode.Text.Trim());
            hdfAreaID.Value = My_DataRow["ID"].ToString();
            txtAreaCode.Text = My_DataRow["Code"].ToString();
            txtArea.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            else
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAreaCode);
            }

            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnArea_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAreaCode_TextChanged(sender, e);
        }


        protected void txtChalanNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtChalanNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtChalanNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtChalanNo.Text.Trim(), "", 0, 0, 0, 0);
            ViewState["ImageButtonClicked"] = false;
            txtChalanNo.Text = My_DataRow["TransactionNumber"].ToString();

            if (txtChalanNo.Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDispatch);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtChalanNo);
            }


        }
        protected void grdJobDispatch_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            Update_Into_Detail_DataSet();

        }

        protected void grdJobDispatch_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                if (Session["PP_TJobDispatch_Bulk_Detail"] != null)
                {
                    foreach (DataRow row in (Session["PP_TJobDispatch_Bulk_Detail"] as DataSet).Tables[0].Rows)
                    {
                        row[pconst_grdJobDispatch_Select] = true;
                    }

                }
                foreach (GridDataItem dataItem in grdJobDispatch.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                if (Session["PP_TJobDispatch_Bulk_Detail"] != null)
                {
                    foreach (DataRow row in (Session["PP_TJobDispatch_Bulk_Detail"] as DataSet).Tables[0].Rows)
                    {
                        row[pconst_grdJobDispatch_Select] = false;
                    }
                }

                foreach (GridDataItem dataItem in grdJobDispatch.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
            Update_Into_Detail_DataSet();

        }

        protected void grdJobDispatch_PreRender(object sender, EventArgs e)
        {


            if ((bool)ViewState["SetReadOnlyColumn_JobDispatch"] == true)
            {

                for (int i = 0; i < grdJobDispatch.Items.Count; i++)
                {
                    grdJobDispatch.Items[i].Edit = true;
                    //(grdJobDispatch.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    //(grdJobDispatch.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = true;
                }
                grdJobDispatch.Rebind();
                ViewState["SetReadOnlyColumn_JobDispatch"] = false;
            }
            SetSelectColumn();
        }

        protected void grdJobDispatch_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdJobDispatch, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdJobDispatch, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdJobDispatch_MobileNumber].Controls[0] as RadNumericTextBox).NumberFormat.GroupSeparator = "";
                (item[pconst_grdJobDispatch_MobileNumber].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
            }
        }

        protected void grdJobDispatch_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdJobDispatch_Row"] = e;


                ((e.Item as GridEditableItem)[pconst_grdJobDispatch_Courier].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJobDispatch_Courier].Controls[0] as TextBox).TextChanged += new EventHandler(txtCourier_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, ((e.Item as GridEditableItem)[pconst_grdJobDispatch_Courier].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobDispatch_Courier.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobDispatch.ID);

                ((e.Item as GridEditableItem)[pconst_grdJobDispatch_DeliveryBoyEmployee].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdJobDispatch_DeliveryBoyEmployee].Controls[0] as TextBox).TextChanged += new EventHandler(txtDeliveryBoy_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdJobDispatch_DeliveryBoyEmployee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdJobDispatch_DeliveryBoyEmployee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdJobDispatch.ID);

            }
        }

        protected void txtCourier_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, (grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_Courier].Controls[0] as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobDispatch_CourierCode.ToString()), out My_DataRow);


            (grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_CourierID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_CourierCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_Courier].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdJobDispatch_CourierID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_Courier].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_OutgoingCourierAWBNo].Controls[0] as TextBox));
            }

        }

        protected void txtDeliveryBoy_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_DeliveryBoyEmployee].Controls[0] as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobDispatch_DeliveryBoyEmployee.ToString()), out My_DataRow);


            (grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_DeliveryBoyEmployee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_MobileNumber].Controls[0] as RadNumericTextBox).Text = My_DataRow["ContactNumber"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdJobDispatch_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_DeliveryBoyEmployee].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdJobDispatch.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdJobDispatch_MobileNumber].Controls[0] as RadDatePicker)); ;
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                SQL_MyDataSet_Detail_Information = (Session["PP_TJobDispatch_Bulk_Detail"] as DataSet);
                for (int i = 0; i < grdJobDispatch.Items.Count; i++)
                {
                    // no need for this calculation
                    //decimal varAlloyRate = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerInvoice].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_AlloyRate]) * Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_AlloyWeight] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdInvoiceInformation.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_AlloyWeight]));

                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_Select] = (grdJobDispatch.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_CourierID] = (grdJobDispatch.Items[i][pconst_grdJobDispatch_CourierID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdJobDispatch.Items[i][pconst_grdJobDispatch_CourierID].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_CourierCode] = (grdJobDispatch.Items[i][pconst_grdJobDispatch_CourierCode].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_Courier] = (grdJobDispatch.Items[i][pconst_grdJobDispatch_Courier].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_OutgoingCourierAWBNo] = (grdJobDispatch.Items[i][pconst_grdJobDispatch_OutgoingCourierAWBNo].Controls[0] as TextBox).Text;

                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_DeliveryBoyEmployeeID] = (grdJobDispatch.Items[i][pconst_grdJobDispatch_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdJobDispatch.Items[i][pconst_grdJobDispatch_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_DeliveryBoyEmployeeCode] = (grdJobDispatch.Items[i][pconst_grdJobDispatch_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_DeliveryBoyEmployee] = (grdJobDispatch.Items[i][pconst_grdJobDispatch_DeliveryBoyEmployee].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_MobileNumber] = (grdJobDispatch.Items[i][pconst_grdJobDispatch_MobileNumber].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdJobDispatch.Items[i][pconst_grdJobDispatch_MobileNumber].Controls[0] as RadNumericTextBox).Text;

                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[(grdJobDispatch.PageSize * grdJobDispatch.CurrentPageIndex) + i][pconst_grdJobDispatch_Remark] = (grdJobDispatch.Items[i][pconst_grdJobDispatch_Remark].Controls[0] as TextBox).Text;
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[(grdJobDispatch.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_UnitRate] = (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_UnitRate].Controls[0] as RadNumericTextBox).Text;
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[(grdJobDispatch.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_AlloyWeight] = (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_AlloyWeight].Controls[0] as RadNumericTextBox).Text;
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[(grdJobDispatch.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_AlloyRate] = (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_AlloyRate].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_AlloyRate].Controls[0] as RadNumericTextBox).Text;
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[(grdJobDispatch.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_TotalPrice] = Math.Round((Convert.ToDecimal((grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).Text)), 2);// + varAlloyRate), 2);
                    //SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[(grdJobDispatch.PageSize * grdInvoiceInformation.CurrentPageIndex) + i][pconst_grdInvoiceInformation_Remark] = (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_Remark].Controls[0] as TextBox).Text;
                    //varTotalPrice = varTotalPrice + Math.Round((Convert.ToDecimal((grdJobDispatch.Items[i][pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdInvoiceInformation.Items[i][pconst_grdInvoiceInformation_TotalPrice].Controls[0] as TextBox).Text)), 2);// + varAlloyRate), 2);
                }

                SQL_MyDataSet_Detail_Information.AcceptChanges();
                Session["PP_TJobDispatch_Bulk_DataSet"] = SQL_MyDataSet_Detail_Information;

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

        protected void cmbDispatch_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbDispatch.SelectedValue == "0")
                IsCondition = true;
            else
                IsCondition = false;
        }


        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            if (cmbDispatch.SelectedValue == "0")
            {
                if (RequiredFieldValidation())
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    if (cmbDeliveryMode.Text != "")
                    {

                        # region OLD CODE

                        string CaseNotAvailable = "";

                        DataSet ds = new DataSet();

                        ds = new BL_Common.Form_Common_Method().Get_MM_Common_JobDispatchProcessCompleted(objLogin_Information.LoginUserID,
                            objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            (txtImpressionNo.Text == "" ? "" : txtImpressionNo.Text), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAreaID.Value),
                            (txtChalanNo.Text == "" ? "" : txtChalanNo.Text),
                            Convert.ToInt16(cmbDispatch.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDispatch.SelectedValue),
                            txtJobDeliveryNo.Text == "" ? "" : txtJobDeliveryNo.Text, 0, objLogin_Information.LoginCompanyID, Convert.ToInt16(cmbFilterOn.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFilterOn.SelectedValue), FilterBaseID, 0, out CaseNotAvailable);


                        for (pvarDataSet_RowCounter = 0; pvarDataSet_RowCounter < ds.Tables[0].Rows.Count; pvarDataSet_RowCounter++)
                        {
                            ds.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["CourierID"] = Convert.ToInt32(hdfoutgoingcourierid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfoutgoingcourierid.Value);
                            ds.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["CourierCode"] = txtOutgoingcourier.Text.Trim();
                            ds.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["Courier"] = txtOutgoingdescription.Text.Trim();
                            ds.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["OutgoingCourierAWBNo"] = txtOutgoingCourierAWBNo.Text.Trim();
                            ds.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["DeliveryBoyEmployeeID"] = Convert.ToInt32(hdfDeliveryBoyEMPID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDeliveryBoyEMPID.Value);
                            ds.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["DeliveryBoyEmployeeCode"] = txtDeliveryBoyEMPCode.Text.Trim();
                            ds.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["DeliveryBoyEmployee"] = txtDeliveryBoyEMP.Text.Trim();
                            ds.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["MobileNumber"] = txtMobileNo.Text.Trim();
                            ds.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["JobDeliveryModeID"] = cmbDeliveryMode.SelectedValue;
                            ds.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["JobDeliveryMode"] = cmbDeliveryMode.SelectedItem.Text;
                            ds.Tables[pconstDataSet_Table_PP_TJobDispatch_Bulk].Rows[pvarDataSet_RowCounter]["Select"] = true;
                        }

                        //if (ds.Tables[0].Rows.Count != 0)
                        //{
                        //    foreach (DataRow row in ds.Tables[0].Rows)
                        //    {
                        //        row[pconst_grdJobDispatch_Select] = true;
                        //       //(grdJobDispatch.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        //    }
                        //}


                        Session["PP_TJobDispatch_Bulk_Detail"] = ds;
                        ViewState["SetReadOnlyColumn_JobDispatch"] = true;
                        //(Session["PP_TJobDispatch_Bulk_Detail"] as DataSet).Tables[0].Rows.Add(dr);
                        lblRecordCount.Visible = true;
                        lblRecordCount.Text = "No of Record(s) : " + ds.Tables[0].Rows.Count;

                        grdJobDispatch.DataSource = (Session["PP_TJobDispatch_Bulk_Detail"] as DataSet);
                        grdJobDispatch.VirtualItemCount = (Session["PP_TJobDispatch_Bulk_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDispatch_BulkDetail].Rows.Count;
                        grdJobDispatch.Rebind();

                        if ((Session["PP_TJobDispatch_Bulk_Detail"] as DataSet).Tables[0].Rows.Count == 0)
                        {
                            ajxmngr.Alert("No Record(s) Found.");
                        }

                        ViewState["ImageButtonClicked"] = false;
                        bool flag = Convert.ToBoolean(ViewState["GridItemClicked"].ToString());
                        if (flag == false)
                        {
                            //GrdFill_DueToday_Two();
                        }
                        //btnSave.Enabled = true;
                        #endregion

                    }
                    else
                    {
                        txtImpressionNo.Text = "";
                        if (cmbDeliveryMode.Text == "Courier")
                        {
                            if (txtOutgoingCourierAWBNo.Text == "" && txtOutgoingcourier.Text == "")
                            {
                                txtOutgoingcourier.Text = "";
                                ajxmngr.Alert("Please provide Out. courier and Tracking no.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
                            }
                            else if (txtOutgoingCourierAWBNo.Text == "")
                            {
                                txtOutgoingCourierAWBNo.Text = "";
                                ajxmngr.Alert("Please provide Tracking no.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingCourierAWBNo);
                            }
                            else if (txtOutgoingcourier.Text == "")
                            {
                                txtOutgoingcourier.Text = "";
                                ajxmngr.Alert("Please provide Out. courier.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
                            }

                        }
                        else if (cmbDeliveryMode.Text == "Delivery Person" && txtDeliveryBoyEMPCode.Text == "")
                        {
                            txtDeliveryBoyEMPCode.Text = "";
                            ajxmngr.Alert("Please provide Delivery person.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
                        }
                    }
                }
            }
            else
            {
                if (RequiredFieldValidation())
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    if (cmbDeliveryMode.Text != "")
                    {

                        # region OLD CODE

                        string CaseNotAvailable = "";

                        DataSet ds = new DataSet();

                        ds = new BL_Common.Form_Common_Method().Get_MM_Common_JobDispatchProcessCompleted(objLogin_Information.LoginUserID,
                            objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            (txtImpressionNo.Text == "" ? "" : txtImpressionNo.Text), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAreaID.Value),
                            (txtChalanNo.Text == "" ? "" : txtChalanNo.Text),
                            Convert.ToInt16(cmbDispatch.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDispatch.SelectedValue),
                            txtJobDeliveryNo.Text == "" ? "" : txtJobDeliveryNo.Text, 0, objLogin_Information.LoginCompanyID, Convert.ToInt16(cmbFilterOn.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFilterOn.SelectedValue), FilterBaseID, 0, out CaseNotAvailable);

                        Session["PP_TJobDispatch_Bulk_Detail"] = ds;
                        ViewState["SetReadOnlyColumn_JobDispatch"] = true;

                        lblRecordCount.Visible = true;
                        lblRecordCount.Text = "No of Record(s) : " + ds.Tables[0].Rows.Count;
                        grdJobDispatch.DataSource = (Session["PP_TJobDispatch_Bulk_Detail"] as DataSet);
                        grdJobDispatch.VirtualItemCount = (Session["PP_TJobDispatch_Bulk_Detail"] as DataSet).Tables[0].Rows.Count;
                        grdJobDispatch.Rebind();

                        ViewState["ImageButtonClicked"] = false;
                        //GrdFill_DueToday_Two();
                        //btnSave.Enabled = false;
                        #endregion
                    }
                    else
                    {
                        txtImpressionNo.Text = "";
                        if (cmbDeliveryMode.Text == "Courier")
                        {
                            if (txtOutgoingCourierAWBNo.Text == "" && txtOutgoingcourier.Text == "")
                            {
                                txtOutgoingcourier.Text = "";
                                ajxmngr.Alert("Please provide Out. courier and Tracking no.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
                            }
                            else if (txtOutgoingCourierAWBNo.Text == "")
                            {
                                txtOutgoingCourierAWBNo.Text = "";
                                ajxmngr.Alert("Please provide Tracking no.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingCourierAWBNo);
                            }
                            else if (txtOutgoingcourier.Text == "")
                            {
                                txtOutgoingcourier.Text = "";
                                ajxmngr.Alert("Please provide Out. courier.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
                            }

                        }
                        else if (cmbDeliveryMode.Text == "Delivery Person" && txtDeliveryBoyEMPCode.Text == "")
                        {
                            txtDeliveryBoyEMPCode.Text = "";
                            ajxmngr.Alert("Please provide Delivery person.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
                        }
                    }
                }
            }


        }

        protected void grdJobDispatch_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdJobDispatch.DataSource = (Session["PP_TJobDispatch_Bulk_Detail"] as DataSet);
            }
        }

        protected void grdDueToday_Two_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (e.CommandName == "RowClick")
            {
                ViewState["GridItemClicked"] = true;
                FilterBaseID = Convert.ToInt32(grdDueToday_Two.Items[e.Item.ItemIndex][pconst_grdDueToday_Two_AreaID].Text);
                //IsCondition = true;
                btnGetDetails_Click(null, null);
            }
        }

        protected void btnRefreshh_Click(object sender, EventArgs e)
        {
            //GrdFill_DueToday_Two();
        }

        protected void cmbFilterOn_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbFilterOn.SelectedValue == "1")
            {
                cmbFilterOn.SelectedValue = "1";
                //  GrdFill_DueToday_Two();
            }
            else if (cmbFilterOn.SelectedValue == "2")
            {
                cmbFilterOn.SelectedValue = "2";
                // GrdFill_DueToday_Two();
            }
            else if (cmbFilterOn.SelectedValue == "3")
            {
                cmbFilterOn.SelectedValue = "3";
                //  GrdFill_DueToday_Two();
            }
            else
            {
                cmbFilterOn.SelectedValue = "4";
                //GrdFill_DueToday_Two();
            }
        }
        //protected void grdDueToday_Two_ItemDataBound(object sender, GridItemEventArgs e)
        //{
        //    if (e.Item is GridHeaderItem)
        //    {
        //        GridHeaderItem item = e.Item as GridHeaderItem;

        //    }
        //}

        public void FireBaseActivity(DataSet DS, string varRoute, string varTransactionNo, int SSCID)
        {
            for (int j = 0; j < DS.Tables[0].Rows.Count; j++)
            {
                if (Convert.ToBoolean(DS.Tables[0].Rows[j]["Select"]) == true)
                {
                    DataSet PendingNotification_Mobile = new BL_Common.Form_Common_Method().PendingNotification_Mobile(Convert.ToString(DS.Tables[0].Rows[j]["JobEntryNo"]), SSCID, 0, "", null, "");
                    if (PendingNotification_Mobile != null && PendingNotification_Mobile.Tables[0].Rows.Count != 0)
                    {
                        for (int i = 0; i < PendingNotification_Mobile.Tables[0].Rows.Count; i++)
                        {
                            try
                            {
                                BL_Common.Message_DTP Message_DTP_new = new BL_Common.Message_DTP();
                                Message_DTP_new.ServerKey = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["ServerKey"]);
                                Message_DTP_new.To = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["PlayersID"]);
                                Message_DTP_new.Page = varRoute;
                                Message_DTP_new.Params = Convert.ToString(varTransactionNo);
                                Message_DTP_new.Text = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Message"]);
                                Message_DTP_new.Badge = 0;
                                Message_DTP_new.Title = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Title"]);
                                Message_DTP_new.OnlyData = false;
                                Message_DTP_new.Sound = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Sound"]);
                                Message_DTP_new.DeviceOS = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["DeviceOS"]);

                                Message_DTP_new.URL = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["URL"]);
                                Message_DTP_new.OneSignalAppID = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["OneSignalAppID"]);
                                Message_DTP_new.RESTAPIKey = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["RESTAPIKey"]);

                                int varLoginTypeID = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["LoginTypeID"]);
                                string varParent = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Parent"]);
                                string varChild = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Child"]);
                                int varBranchID = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["BranchID"]);
                                string varDoctor = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Doctor"]);
                                int varQuery = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["Query"]);
                                int varPickup = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["Pickup"]);
                                int varCase = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["Case"]);
                                int varTotal = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["Total"]);
                                int varUserID = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["UserID"]);

                                ScriptManager.RegisterStartupScript(this, this.GetType(), "Badge" + i.ToString(), "Set_Badge_Count('Case','" + varChild + "'," + varPickup + "," + varQuery + "," + varCase + "," + varTotal + ");", true);
                                if (varLoginTypeID != 1)
                                {
                                    DataSet DS12 = new BL_Common.Form_Common_Method().GET_DASHBOARDNOTIFICATIONCOUNT(varUserID, 0, 0, varLoginTypeID, 1, varBranchID, null);
                                    if (DS12 != null && DS12.Tables[0].Rows.Count != 0)
                                    {
                                        for (int k = 0; k < DS12.Tables[0].Rows.Count; k++)
                                        {
                                            int varCaseSearch_BranchCount = Convert.ToInt32(DS12.Tables[0].Rows[k]["CaseSearch_BranchCount"]);
                                            int varCommunication_BranchCount = Convert.ToInt32(DS12.Tables[0].Rows[k]["Communication_BranchCount"]);
                                            int varCustomerID = Convert.ToInt32(DS12.Tables[0].Rows[k]["CustomerID"]);
                                            string varCustomerName = Convert.ToString(DS12.Tables[0].Rows[k]["CustomerName"]);

                                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Office" + (i + k).ToString(), "Set_OfficeList_Count('" + varChild + "'," + varBranchID + "," + varCaseSearch_BranchCount + "," + varCommunication_BranchCount + "," + varCustomerID + ",'" + varCustomerName + "');", true);
                                        }
                                    }
                                }
                                Message_DTP_new.Badge = varTotal;

                                if (Message_DTP_new.To != "" && Convert.ToBoolean(PendingNotification_Mobile.Tables[0].Rows[i]["Alert_Dispatch"].ToString()) == true)
                                {
                                    //<<<<<< one signal
                                    try
                                    {
                                        string responseLine1 = new BL_Common.Form_Common_Method().OneSignal_notification(Message_DTP_new);
                                    }
                                    catch (Exception ex)
                                    {
                                        ajxmngr.Alert(ex.Message);
                                    }
                                }

                                //if (Message_DTP_new.To != "")
                                //{
                                //    if (Message_DTP_new.DeviceOS.ToUpper() == "ANDROID")
                                //    {
                                //        Message_DTP_new.Badge = varTotal;

                                //        try
                                //        {
                                //            Message_DTP_new.OnlyData = true;
                                //            new BL_Common.MobileApp().SendNotification_badge(Message_DTP_new);
                                //        }
                                //        catch (Exception)
                                //        {
                                //        }

                                //        try
                                //        {
                                //            Message_DTP_new.OnlyData = false;
                                //            new BL_Common.MobileApp().SendNotification_Message(Message_DTP_new);
                                //        }
                                //        catch (Exception)
                                //        {
                                //        }
                                //    }
                                //    else
                                //    {
                                //        try
                                //        {
                                //            Message_DTP_new.Badge = varTotal;
                                //            Message_DTP_new.OnlyData = false;
                                //            new BL_Common.MobileApp().SendNotification_Message_IOS(Message_DTP_new);
                                //        }
                                //        catch (Exception)
                                //        {
                                //        }
                                //    }
                                //}
                            }
                            catch (Exception ex)
                            {
                                ajxmngr.Alert(ex.Message);
                            }
                        }
                    }
                }
            }
        }

        public void Cometchat_Activity(DataSet DS, string varRoute, string varTransactionNo, int SSCID)
        {
            for (int j = 0; j < DS.Tables[0].Rows.Count; j++)
            {
                if (Convert.ToBoolean(DS.Tables[0].Rows[j]["Select"]) == true)
                {
                    //FCMt API call
                           var client = new RestClient(Convert.ToString(ConfigurationManager.AppSettings["API_URL"]) + "/Mobile/FCM_Notification");

                    client.Timeout = -1;
                    var request = new RestRequest(Method.POST);
                    request.AlwaysMultipartFormData = true;
                    request.AddParameter("Cometchat", "{\"TransactionNumber\":\"" + DS.Tables[0].Rows[j]["JobEntryNo"].ToString() + "\",\"SSCID\":\"" + SSCID + "\"}");

                    IRestResponse response = client.Execute(request);
                    Console.WriteLine(response.Content);
                }
            }
        }
    }
}

