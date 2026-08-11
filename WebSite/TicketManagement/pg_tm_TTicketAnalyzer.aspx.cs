using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;
using System.Collections;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;
using Ionic.Zip;
using System.Net;

namespace DentaSoft.TicketManagement
{
    public partial class pg_tm_TTicketAnalyzer : System.Web.UI.Page
    {
        //*** Replace TM_MTicketType With the your table name
        //*** Replace WS_TicketManagement With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration
        const string pconst_JobEntryLOCID = "JobEntryLocationID";
        const string pconst_JobEntryLOCCode = "JobEntryLOCCode";
        const string pconst_JobEntryLOC = "JobEntryLOC";
        const string pconst_grdBlankSpace = "&nbsp;";
        const byte pconstDataSet_Table_TM_MTicketType = 0;
        //*** Changes required if module is different

        const string pconst_grdTicketDetailInfo_RowID = "RowID";
        const string pconst_grdTicketDetailInfo_Edit = "Edit";
        const string pconst_grdTicketDetailInfo_Delete = "Delete";
        const string pconst_grdTicketDetailInfo_TicketRegisterID = "TicketRegisterID";
        const string pconst_grdTicketDetailInfo_ReferenceID = "ReferenceID";
        const string pconst_grdTicketDetailInfo_Transactionnumber = "Transactionnumber";
        const string pconst_grdTicketDetailInfo_Transactiondate = "Transactiondate";
        const string pconst_grdTicketDetailInfo_CustomerID = "CustomerID";
        const string pconst_grdTicketDetailInfo_CustomerCode = "CustomerCode";
        const string pconst_grdTicketDetailInfo_Customer = "Customer";
        const string pconst_grdTicketDetailInfo_JobEntryID = "JobEntryID";
        const string pconst_grdTicketDetailInfo_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdTicketDetailInfo_JobEntryNo = "JobEntryNo";
        const string pconst_grdTicketDetailInfo_Subject = "Subject";
        const string pconst_grdTicketDetailInfo_Subject1 = "Subject1";
        const string pconst_grdTicketDetailInfo_TicketTypeID = "TicketTypeID";
        const string pconst_grdTicketDetailInfo_TicketType = "TicketType";
        const string pconst_grdTicketDetailInfo_PriorityID = "PriorityID#";
        const string pconst_grdTicketDetailInfo_Priority = "Priority";
        const string pconst_grdTicketDetailInfo_StatusID = "StatusID#";
        const string pconst_grdTicketDetailInfo_Status = "Status";
        const string pconst_grdTicketDetailInfo_TicketSourceID = "TicketSourceID";
        const string pconst_grdTicketDetailInfo_TicketSource = "TicketSource";
        const string pconst_grdTicketDetailInfo_EmployeeID = "EmployeeID#";
        const string pconst_grdTicketDetailInfo_EmployeeCode = "EmployeeCode";
        const string pconst_grdTicketDetailInfo_Employee = "Employee";
        const string pconst_grdTicketDetailInfo_DeliveryDaysID = "DeliveryDaysID";
        const string pconst_grdTicketDetailInfo_DeliveryDaysCode = "DeliveryDaysCode";
        const string pconst_grdTicketDetailInfo_DeliveryDays = "DeliveryDays";
        const string pconst_grdTicketDetailInfo_Description = "Description";
        const string pconst_grdTicketDetailInfo_Description1 = "Description1";
        const string pconst_grdTicketDetailInfo_View = "View";
        const string pconst_grdTicketDetailInfo_WorkLocation = "Work Location";
        const string pconst_grdTicketDetailInfo_CaseType = "CaseType";

        const string pconst_grdTicketDetailInfo_Createdby = "Createdby";
        const string pconst_grdTicketDetailInfo_CreationDate = "CreationDate";
        const string pconst_grdTicketDetailInfo_ModifyBy = "ModifyBy";
        const string pconst_grdTicketDetailInfo_ModificationDate = "ModificationDate";



        WS_DentaSoft.WS_TicketManagement objWS_TicketManagement;
        int pvarDataSet_RowCounter;
        #endregion


        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet) == null ? null : (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["TM_MTicketType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["TM_MTicketType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                //*** Screen wise changes

                ViewState["TicketRegisterID"] = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["TicketRegisterID"].ToString();
                ViewState["ReferenceID"] = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                cmbNumberingType.SelectedValue = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["NumberingSystemDetailID"].ToString();
                dtpInvoiceDate.SelectedDate = Convert.ToDateTime((ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["Transactiondate"]);

                txtTicketNo.Text = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();

                //txtReferenceEntryNo.Text = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();
                //dtpEntryDate.SelectedDate = Convert.ToDateTime((ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["EntryDate"]);


                hdfImpressionNo.Value = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["JobEntryID"].ToString();
                hdfImpressinReferenceID.Value = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["JobEntryReferenceID"].ToString();
                txtImpressionNo.Text = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["JobEntry"].ToString();
                txtSubject.Text = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["Subject"].ToString();



                hdfCustomerID.Value = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                txtCustomer.Text = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["Customer"].ToString();

                //hdfTicketTypeID.Value = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["TicketTypeId"].ToString();
                //txtTicketTypecode.Text = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["TicketTypeCode"].ToString();
                //txtTicketType.Text = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["TicketType"].ToString();

                //hdfTicketSourceID.Value = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["TicketSourceID"].ToString();
                //txtTicketSourcecode.Text = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["TicketSourceCode"].ToString();
                //txtTicketSource.Text = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["TicketSource"].ToString();

                hdfAgentID.Value = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();
                txtAgentcode.Text = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["EmployeeCode"].ToString();
                txtAgent.Text = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["Employee"].ToString();

                cmbPriority.SelectedValue = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["PriorityID"].ToString();
                cmbStatus.SelectedValue = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();

                txtNumberingTypeDescription.Text = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["NumberingSystemDetail"].ToString();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                Set_Numbering_System_ViewState();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                cmbNumberingType.Enabled = false;
                Set_Grid_Value_From_DataSet(false);
                //*** Screen wise changes
                lblCreatedBy.Text = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows.Count.ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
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
                Sql_MyDataSet = (DataSet)ViewState["TM_TTicketAnalyzer_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                //*** Screen wise changes
                //*** Screen wise changes
                Sql_MyDataSet.AcceptChanges();
                ViewState["TM_TTicketAnalyzer_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_TM_MTicketType].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                //*** Screen wise changes

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnit.Text = "";
                    txtOrganizationUnitCode.Text = "";
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbNumberingType.Items.Clear();
                    cmbNumberingType.Enabled = true;
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }

                cmbNumberingType.Enabled = true;
                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtTicketNo.Text = "";
                txtNumberingTypeDescription.Text = "";
                txtReferenceEntryNo.Text = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                txtImpressionNo.Text = "";
                txtSubject.Text = "";
                // txtTicketTypecode.Text = "";
                // txtTicketType.Text = "";
                // txtTicketSourcecode.Text = "";
                // txtTicketSource.Text = "";
                txtAgentcode.Text = "";
                txtAgent.Text = "";
                // txtDeliveryDayscode.Text = "";

                hdfCustomerID.Value = "";
                hdfImpressionNo.Value = "";
                hdfImpressinReferenceID.Value = "";
                // hdfTicketTypeID.Value = "";
                //  hdfTicketSourceID.Value = "";
                hdfAgentID.Value = "";
                // hdfDeliveryDaysID.Value = "";
                cmbPriority.SelectedValue = "0";
                cmbStatus.SelectedValue = "0";
                //  dtpDuedate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;
                dtpInvoiceDate.SelectedDate = null;
                cmbFilter.SelectedValue = "0";
                cmbDepartment.SelectedValue = "0";
                //*** Screen wise changes
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                txtPateint.Text = "";
                txtAlternateNo.Text = "";
                txtCustomerOffice.Text = "";


                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["TM_MTicketType_DataAdapter"] = null;
                ViewState["TM_TTicketAnalyzer_DataSet"] = null;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                }

                //  Set_Grid_Value_From_DataSet(true);
                (ViewState["PP_TicketAnalyzer_DataSet"] as DataTable).Rows.Clear();
                (ViewState["PP_TicketAnalyzer_DataSet"] as DataTable).AcceptChanges();
                grdTicketDetailInfo.DataSource = (ViewState["PP_TicketAnalyzer_DataSet"] as DataTable);
                grdTicketDetailInfo.DataBind();
                lblRecordCount.Text = "";
                pnlAttempt.Visible = false;

                grdAttemptInfo.DataSource = null;
                grdAttemptInfo.DataBind();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPriority, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_TM_Priority, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_TM_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDepartment, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbJobEntryLocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_JobEntryLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCaseType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_CaseType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmdUnitsIDs, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Units, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbJobEntryCaseType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_CaseType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            cmbJobEntryCaseType.Items.Insert(0, new RadComboBoxItem("", BL_Common.Common.Const_Zero_Value_In_String_DataType));
            cmbJobEntryCaseType.SelectedValue = "0";

            cmbJobEntryLocation.Items[0].Text = "All";
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_TicketManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["TM_MTicketType_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //for Page Load Warning Message
                    string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();
                    if (LiveUrl != "")
                    {
                        HyperLiveUrl.Text = LiveUrl;
                        HyperLiveUrl.NavigateUrl = LiveUrl;
                        tltpPageLoadMessage.Show();
                    }

                    DateTime varStartDate, varEndDate;
                    varStartDate = objLogin_Information.ServerDate.AddDays(-6);
                    varEndDate = objLogin_Information.ServerDate;
                    dtpStartingDate.SelectedDate = varStartDate;
                    dtpEndingDate.SelectedDate = varEndDate;
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;
                    Fill_Combo();
                    Get_Cookies();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDays, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.Auto_TM_Days, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    Set_Default_Value_In_Controls();
                    Set_Operation_Button();
                    ViewState["SetReadOnlyColumn_Attachment"] = true;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    if (Request.QueryString["Status"] != null)
                    {
                        cmbStatus.SelectedValue = Convert.ToString(Request.QueryString["Status"]);
                        if (cmbStatus.SelectedValue == "0")
                            dtpInvoiceDate.SelectedDate = objLogin_Information.ServerDate.Date;
                    }

                    if (Request.QueryString["Days"] != null)
                    {
                        //if (Request.QueryString["Days"].ToString() == "10%2b")
                        //{
                        //    cmbDays.SelectedValue = "11";
                        //}
                        //else
                        //{
                        cmbDays.SelectedValue = Request.QueryString["Days"];
                        cmbDays.Text = Request.QueryString["Days"].ToString();
                        //}
                    }

                    Set_Grid_Value_From_DataSet(true);
                    //Set_Grid_Value_From_DataSet(false);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);

                    Session["PageNameForUploadFiles"] = "";
                    Session["PageID"] = "";
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                }
                finally
                {
                    objWS_TicketManagement = null;
                }
            }
        }


        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //dtpInvoiceDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            // dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            SetLoginOrganizationUnitDetail();
            cmbStatus.SelectedValue = "1";
            cmbPriority.SelectedValue = "1";
            cmbDepartment.SelectedValue = "0";

        }

        private void SetLoginOrganizationUnitDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
            }
        }


        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Ticket_Management, BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration, txtTicketNo, txtTicketNo.ID, imgbtnInvoiceNo.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtImpressionNo, txtImpressionNo.ID, imgbtnImpressionNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");

            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Ticket_Management, BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketType, txtTicketTypecode, txtTicketTypecode.ID, imgbtnTicketType.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Ticket_Management, BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketSource, txtTicketSourcecode, txtTicketSourcecode.ID, imgbtnTicketSource.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtAgentcode, txtAgentcode.ID, imgbtnAgent.ID, "", 0, "");
            // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Ticket_Management, BL_Common.Common.Enum_SoftwareSubComponent.TM_MDueTime, txtDeliveryDayscode, txtDeliveryDayscode.ID, imgbtnDeliveryDays.ID, "", 0, "");
        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (objLogin_Information.LoginUserID == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    return;
                }
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();

                int varError_Number = 0;

                if ((grdTicketDetailInfo.EditItems.Count != 0) || (grdTicketDetailInfo.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert("Remove Edit mode.");
                    grdTicketDetailInfo.Focus();
                    return;
                }
                if (grdTicketDetailInfo.Items.Count == 0)
                {
                    ajxmngr.Alert("Nothing to save.");
                    return;
                }

                for (int i = 0; i < (ViewState["PP_TicketAnalyzer_DataSet"] as DataTable).Rows.Count; i++)
                {
                    if ((ViewState["PP_TicketAnalyzer_DataSet"] as DataTable).Rows[i]["StatusID"].ToString() == "7"
                        && Convert.ToBoolean((ViewState["PP_TicketAnalyzer_DataSet"] as DataTable).Rows[i]["Edit"]) == true)
                    {
                        if (objWS_TicketManagement.Check_TM_TTicketRegister_Response(Convert.ToInt32((ViewState["PP_TicketAnalyzer_DataSet"] as DataTable).Rows[i]["ReferenceID"].ToString()), (ViewState["PP_TicketAnalyzer_DataSet"] as DataTable).Rows[i]["Transactionnumber"].ToString()))
                        {
                            ajxmngr.Alert("Please Enter the Reason.");
                            return;
                        }
                    }
                }


                try
                {

                    //*** Screen wise changes for parameters
                    varError_Number = objWS_TicketManagement.TM_TTicketAnalyser_Insert(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration,
                           objLogin_Information.LoginRoleTypeID,
                           Convert.ToInt32(hdfOrganizationUnitID.Value),
                           objLogin_Information.LoginReferenceID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID,
                           (DataTable)ViewState["PP_TicketAnalyzer_DataSet"]);

                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
                        grdAttemptInfo.DataSource = null;
                        grdAttemptInfo.DataBind();
                        pnlAttempt.Visible = false;
                        Set_Grid_Value_From_DataSet(true);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                    }

                }
                catch (Exception ex)
                {
                    //$$$ If Screen is in edit mode
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        ajxmngr.Alert(ex.Message);
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                    }
                    //$$$ If Screen is in insert mode
                    else
                    {
                        ajxmngr.Alert(ex.Message);
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                }
                finally
                {
                    objWS_TicketManagement = null;
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    Sql_MyDataSet = objWS_TicketManagement.TM_TTicketRegister_Search(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration,
                                objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, 0, objLogin_Information.LoginReferenceID,
                                0,
                                0,
                                txtTicketNo.Text.Trim(),
                                objLogin_Information.NullDate,
                                0, 0, 0, "", 0, 0, 0, 0, 0, 0, "", true, false, objLogin_Information.NullDate, objLogin_Information.NullDate,
                                objLogin_Information.NullDate, objLogin_Information.NullDate, "", "",
                                (cmbFilter.SelectedValue.ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFilter.SelectedValue.ToString()),
                                Convert.ToInt32(cmbDepartment.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDepartment.SelectedValue),
                                "", 0, Convert.ToInt32(cmbDays.SelectedValue == "" ? "-1" : cmbDays.SelectedValue), 0, 0, 0, 0, "", out SQL_MyDataAdapter); ViewState["Search_From_TextChange"] = false;
                }

                //Search_Component
                else
                {
                    //*** Screen wise changes for parameter
                    Sql_MyDataSet = objWS_TicketManagement.TM_TTicketRegister_Search(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration,
                                objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, 0, objLogin_Information.LoginReferenceID,
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                                0,
                                txtTicketNo.Text.Trim(),
                                  Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpInvoiceDate.SelectedDate)),
                                   Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                   Convert.ToInt32(hdfImpressionNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionNo.Value),
                                   Convert.ToInt32(hdfImpressinReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressinReferenceID.Value),
                                   txtSubject.Text,

                                   Convert.ToInt32(0),
                                   Convert.ToInt32(cmbPriority.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPriority.SelectedValue),
                                   Convert.ToInt32(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                                   Convert.ToInt32(0),
                                  Convert.ToInt32(hdfAgentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAgentID.Value),
                                  Convert.ToInt32(0),
                                  "", true, false, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.NullDate,
                                  txtPateint.Text.Trim(), txtAlternateNo.Text.Trim(),
                                  (cmbFilter.SelectedValue.ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFilter.SelectedValue.ToString()),
                                  Convert.ToInt32(cmbDepartment.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDepartment.SelectedValue), "", 0,
                                  Convert.ToInt32(cmbDays.SelectedValue == "" ? "-1" : cmbDays.SelectedValue), 0, 0,
                                 0, 0, "", out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_TM_MTicketType].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                {
                    ViewState["TM_TTicketAnalyzer_DataSet"] = Sql_MyDataSet;
                    Session["TM_MTicketType_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    // Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TM_MTicketType].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    lblRecordCount.Text = "No of Record(s) : " + (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[0].Rows.Count;


                }
                //$$$ If in search system not found record
                else
                {
                    lblRecordCount.Text = "";
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
            }
            finally
            {
                objWS_TicketManagement = null;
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
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["TM_TTicketAnalyzer_DataSet"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_TM_MTicketType].Rows.Count;
                    int varDeletedTicketID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TM_MTicketType].Rows[(int)ViewState["DataSet_RowCounter"]]["TicketRegisterID"].ToString());
                    int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TM_MTicketType].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"].ToString());

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_TicketManagement.TM_TTicketRegister_Delete(varDeletedTicketID, varDeletedReferenceID, txtTicketNo.Text.Trim());

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["TM_TTicketAnalyzer_DataSet"] = Sql_MyDataSet;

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
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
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
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                    }
                }
                catch (Exception ex)
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                }
                finally
                {
                    objWS_TicketManagement = null;
                    Sql_MyDataSet = null;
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            btnSearchDetail_Click(null, null);
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["TM_TTicketAnalyzer_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
            }
        }


        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            //Exit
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketType);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent.Length > 2)
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtTicketNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtTicketNo);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                            if (txtTicketNo.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearchDetail_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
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
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    Set_Numbering_System_ViewState();
                                                }
                                                else
                                                {
                                                    cmbNumberingType.Items.Clear();
                                                    txtNumberingTypeDescription.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                                                }
                                            }
                                            else
                                            {
                                                cmbNumberingType.Items.Clear();
                                                txtNumberingTypeDescription.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {

                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomer);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtCustomerOffice);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);
                                            if (txtCustomerCode.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPateint);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_Patient:
                                    {
                                        if (varSearchComponent[2].ToString() == txtImpressionNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfImpressionNo);
                                            varControlArrayList.Add(hdfImpressinReferenceID);
                                            varControlArrayList.Add(txtImpressionNo);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (txtImpressionNo.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_TM:
                                    {
                                        if (varSearchComponent[2].ToString() == txtImpressionNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfImpressionNo);
                                            varControlArrayList.Add(hdfImpressinReferenceID);
                                            varControlArrayList.Add(txtImpressionNo);
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomer);
                                            varControlArrayList.Add(txtCustomerOffice);
                                            varControlArrayList.Add(txtPateint);
                                            varControlArrayList.Add(txtAlternateNo);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (txtImpressionNo.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSubject);
                                                btnSearchDetail_Click(null, null);
                                                pnlAttempt.Visible = false;
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                                (ViewState["PP_TicketAnalyzer_DataSet"] as DataTable).Rows.Clear();
                                                grdTicketDetailInfo.DataSource = (ViewState["PP_TicketAnalyzer_DataSet"] as DataTable);
                                                grdTicketDetailInfo.DataBind();
                                                lblRecordCount.Text = "No of Record(s) : 0";
                                                pnlAttempt.Visible = false;
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtAgentcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAgentID);
                                            varControlArrayList.Add(txtAgentcode);
                                            varControlArrayList.Add(txtAgent);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfAgentID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAgentcode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
                                            }
                                        }

                                        if (varSearchComponent_Grid[2] == grdTicketDetailInfo.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdTicketDetailInfo_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdTicketDetailInfo_EmployeeCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTicketDetailInfo_EmployeeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTicketDetailInfo_EmployeeCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdTicketDetailInfo_Employee].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                Session["grdTicketDetailInfo_Row"] = null;
                                                if (((e1.Item as GridEditableItem)[pconst_grdTicketDetailInfo_EmployeeID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdTicketDetailInfo_StatusID].Controls[0] as RadComboBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdTicketDetailInfo_Employee].Controls[0] as TextBox));
                                                }

                                            }
                                        }
                                    }
                                    break;
                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketSource:
                                    //    {
                                    //        if (varSearchComponent[2].ToString() == txtTicketSourcecode.ID.ToString())
                                    //        {
                                    //            varControlArrayList.Add(hdfTicketSourceID);
                                    //            varControlArrayList.Add(txtTicketSourcecode);
                                    //            varControlArrayList.Add(txtTicketSource);
                                    //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                    //            if (hdfTicketSourceID.Value == "")
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketSourcecode);
                                    //            }
                                    //            else
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAgentcode);
                                    //            }
                                    //        }
                                    //    }
                                    //    break;

                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketType:
                                    //    {
                                    //        if (varSearchComponent[2].ToString() == txtTicketTypecode.ID.ToString())
                                    //        {
                                    //            varControlArrayList.Add(hdfTicketTypeID);
                                    //            varControlArrayList.Add(txtTicketTypecode);
                                    //            varControlArrayList.Add(txtTicketType);
                                    //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                    //            if (hdfTicketTypeID.Value == "")
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketTypecode);
                                    //            }
                                    //            else
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriority);
                                    //            }
                                    //        }
                                    //    }
                                    //    break;

                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MDueTime:
                                    //    {
                                    //        if (varSearchComponent[2].ToString() == txtDeliveryDayscode.ID.ToString())
                                    //        {
                                    //            varControlArrayList.Add(hdfDeliveryDaysID);
                                    //            varControlArrayList.Add(txtDeliveryDayscode);
                                    //            varControlArrayList.Add(null);
                                    //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                    //            if (hdfTicketTypeID.Value == "")
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketTypecode);
                                    //            }
                                    //            else
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDuedate);
                                    //            }
                                    //        }
                                    //    }
                                    //    break;

                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                    }
                    break;
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void txtTicketNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtTicketNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTicketNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtTicketNo.Text.Trim(), "", 0, 0, 0, 0);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Transactionnumber"].ToString() != "")
            {
                txtTicketNo.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearchDetail_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
            }
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            txtImpressionNo.Text = "";
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingTypeDescription.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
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

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingType.SelectedValue != "")
            {
                Set_Numbering_System_ViewState();
            }

        }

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }

            if (cmbNumberingType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual)))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblInvoiceNo.Font.Bold = true;
                lblInvoiceNo.Font.Italic = true;
            }
            else
            {
                ViewState["AutomaticNumberingSystem"] = true;
                lblInvoiceNo.Font.Bold = false;
                lblInvoiceNo.Font.Italic = false;
            }

        }

        protected void imgbtnInvoiceNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTicketNo_TextChanged(sender, e);
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, true, true, 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomer.Text = My_DataRow["Description"].ToString();
                txtCustomerOffice.Text = My_DataRow["Branch"].ToString();
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Description"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPateint);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }

            }
            else
            {
                ajxmngr.Alert("Please Provide Employee.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void txtImpressionNo_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value) == 0)
            {
                txtImpressionNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                ajxmngr.Alert("Please Provide Organization Unit");
                return;
            }

            //DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_TM,
            //txtImpressionNo.Text.Trim(),
            //false,
            //Convert.ToBoolean(ViewState["ImageButtonClicked"]),
            //txtImpressionNo.ID, out My_DataRow,
            //txtImpressionNo.Text.Trim(),
            //1,
            //Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value));

            DataSet Ds = new BL_Common.Form_Common_Method().Get_PP_TJobEntry_TM(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                objLogin_Information.LoginUserID, txtImpressionNo.Text.Trim(), 1);

            if (Ds != null && Ds.Tables[0].Rows.Count != 0)
            {
                txtImpressionNo.Text = Ds.Tables[0].Rows[0]["TransactionNumber"].ToString();
                hdfImpressionNo.Value = Ds.Tables[0].Rows[0]["JobEntryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Ds.Tables[0].Rows[0]["ID"].ToString();
                hdfImpressinReferenceID.Value = Ds.Tables[0].Rows[0]["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Ds.Tables[0].Rows[0]["ReferenceID"].ToString();

                hdfCustomerID.Value = Ds.Tables[0].Rows[0]["CustomerID"].ToString();
                txtCustomerCode.Text = Ds.Tables[0].Rows[0]["CustomerCode"].ToString();
                txtCustomer.Text = Ds.Tables[0].Rows[0]["Customer"].ToString(); ;
                txtCustomerOffice.Text = Ds.Tables[0].Rows[0]["Branch"].ToString(); ;
                txtPateint.Text = Ds.Tables[0].Rows[0]["Patient"].ToString(); ;
                txtAlternateNo.Text = Ds.Tables[0].Rows[0]["ReferenceEntryNo"].ToString(); ;
                // txtDeliveryDate.Text = My_DataRow["ExpectedDeliveryDate"].ToString(); ;
                // txtDoctor.Text = My_DataRow["Doctor"].ToString();
            }

            if (txtImpressionNo.Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSubject);
                btnSearchDetail_Click(null, null);
                pnlAttempt.Visible = false;
                //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Search", "$(document).ready(function () {$('#" + btnSearch.UniqueID + "').click();});", true);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                (ViewState["PP_TicketAnalyzer_DataSet"] as DataTable).Rows.Clear();
                grdTicketDetailInfo.DataSource = (ViewState["PP_TicketAnalyzer_DataSet"] as DataTable);
                grdTicketDetailInfo.DataBind();
                lblRecordCount.Text = "No of Record(s) : 0";
                pnlAttempt.Visible = false;
            }

            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnImpressionNo_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtImpressionNo_TextChanged(sender, e);
        }

        protected void txtTicketTypecode_TextChanged(object sender, EventArgs e)
        {

            //DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Ticket_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketType, txtTicketTypecode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTicketTypecode.ID, out My_DataRow);
            //ViewState["ImageButtonClicked"] = false;
            //txtTicketTypecode.Text = My_DataRow["Code"].ToString();
            //txtTicketType.Text = My_DataRow["Description"].ToString();
            //hdfTicketTypeID.Value = My_DataRow["ID"].ToString();
            //if (My_DataRow["Code"].ToString() != "")
            //{

            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriority);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketTypecode);
            //}

        }

        protected void imgbtnTicketType_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTicketTypecode_TextChanged(sender, e);
        }

        protected void imgbtnTicketSource_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTicketSourcecode_TextChanged(sender, e);
        }

        protected void txtTicketSourcecode_TextChanged(object sender, EventArgs e)
        {
            //DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Ticket_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketSource, txtTicketSourcecode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTicketSourcecode.ID, out My_DataRow);
            //ViewState["ImageButtonClicked"] = false;
            //hdfTicketSourceID.Value = My_DataRow["ID"].ToString();
            //txtTicketSourcecode.Text = My_DataRow["Code"].ToString();
            //txtTicketSource.Text = My_DataRow["Description"].ToString();

            //if (My_DataRow["Code"].ToString() != "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAgentcode);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketSourcecode);
            //}

        }

        protected void txtAgentcode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtAgentcode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAgentcode.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;
            hdfAgentID.Value = My_DataRow["ID"].ToString();
            txtAgentcode.Text = My_DataRow["Code"].ToString();
            txtAgent.Text = My_DataRow["Description"].ToString();

            if (hdfAgentID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAgentcode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
        }

        protected void imgbtnAgent_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAgentcode_TextChanged(sender, e);
        }

        protected void imgbtnDeliveryDays_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDeliveryDayscode_TextChanged(sender, e);
        }

        protected void txtDeliveryDayscode_TextChanged(object sender, EventArgs e)
        {
            //DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Ticket_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MDueTime, txtDeliveryDayscode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDeliveryDayscode.ID, out My_DataRow);
            //ViewState["ImageButtonClicked"] = false;
            //txtDeliveryDayscode.Text = My_DataRow["Code"].ToString();
            //hdfDeliveryDaysID.Value = My_DataRow["ID"].ToString();
            //if (My_DataRow["Code"].ToString() != "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDuedate);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryDayscode);
            //}

        }



        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            DataTable sql_MyDataTable = new DataTable();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string varSelectedUnit = "";
            string varSelectedUnitText = "";
            int varSelectedUnitCount = 0;

            for (int i = 0; i < cmdUnitsIDs.Items.Count; i++)
            {
                if ((cmdUnitsIDs.Items[i].FindControl("chkcmdUnitIDs") as CheckBox).Checked == true)
                {
                    varSelectedUnit = varSelectedUnit + "," + (cmdUnitsIDs.Items[i].FindControl("lblcmdUnitIDs") as Label).Text;
                    varSelectedUnitText = (cmdUnitsIDs.Items[i].FindControl("lblcmdUnitIDs") as Label).Text;
                    varSelectedUnitCount++;
                }
            }

            ViewState["unit"] = varSelectedUnit;
            try
            {
                if ((grdTicketDetailInfo.EditItems.Count != 0) || (grdTicketDetailInfo.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert("Remove Edit mode.");
                    grdTicketDetailInfo.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();

                SQL_MyDataSet_Detail_Information = objWS_TicketManagement.TM_TTicketRegister_Search(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration,
                            objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, 0, objLogin_Information.LoginReferenceID,
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                            0,
                            txtTicketNo.Text.Trim(),
                            Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpInvoiceDate.SelectedDate)),
                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                            Convert.ToInt32(hdfImpressionNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionNo.Value),
                            Convert.ToInt32(hdfImpressinReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressinReferenceID.Value),
                            txtSubject.Text,
                            0,
                            Convert.ToInt32(cmbPriority.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPriority.SelectedValue),
                            Convert.ToInt32(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                            0,
                            Convert.ToInt32(hdfAgentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAgentID.Value),
                            0,
                            "", true, false,
                            //objLogin_Information.NullDate, objLogin_Information.NullDate,
                            Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate),
                            //Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEndingDate.SelectedDate)),
                            objLogin_Information.NullDate, objLogin_Information.NullDate,
                            txtPateint.Text.Trim(), txtAlternateNo.Text.Trim(),
                            (cmbFilter.SelectedValue.ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbFilter.SelectedValue.ToString()),
                            Convert.ToInt32(cmbDepartment.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDepartment.SelectedValue),
                            "", 0, Convert.ToInt32(cmbDays.SelectedValue == "" ? "-1" : cmbDays.SelectedValue),
                            Convert.ToInt32(cmbJobEntryLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobEntryLocation.SelectedValue),
                            Convert.ToInt32(cmbCaseType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCaseType.SelectedValue),
                             0, Convert.ToInt32(cmbJobEntryCaseType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbJobEntryCaseType.SelectedValue),
                             varSelectedUnit,
                            out SQL_MyDataAdapter);

                sql_MyDataTable = SQL_MyDataSet_Detail_Information.Tables[0];
                ViewState["PP_TicketAnalyzer_DataSet"] = sql_MyDataTable;
                ViewState["PP_TicketAnalyzer_DataSet_Original"] = sql_MyDataTable.Copy();

                if ((ViewState["PP_TicketAnalyzer_DataSet"] as DataTable).Rows.Count == 0)
                {
                    ajxmngr.Alert("No Ticket Registration Detail Found.");
                    lblRecordCount.Text = "";
                }
                else
                {
                    lblRecordCount.Text = "No of Record(s) : " + (ViewState["PP_TicketAnalyzer_DataSet"] as DataTable).Rows.Count;
                }
                ViewState["SetReadOnlyColumn_Attachment"] = true;

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        protected void btnSearchDetail_Click(object sender, EventArgs e)
        {
            if (dtpStartingDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide Date Range");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                return;
            }
            if (dtpEndingDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide Date Range");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEndingDate);
                return;
            }
            int Result = DateTime.Compare(Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate));
            if (Result == 1)
            {
                ajxmngr.Alert("From date cannot be greather than To Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                return;
            }

            grdAttemptInfo.DataSource = null;
            grdAttemptInfo.DataBind();
            pnlAttempt.Visible = false;
            Set_Grid_Value_From_DataSet(false);
        }

        protected void cmbFilter_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            //if (cmbFilter.SelectedValue != "0")
            //{
            Set_Grid_Value_From_DataSet(false);
            //DataTable dt = new DataTable();
            //dt = (ViewState["PP_TicketAnalyzer_DataSet"] as DataTable);
            //ViewState["PP_TicketAnalyzer_DataSet"] = dt;

            //dt.DefaultView.Sort = cmbFilter.SelectedValue + " Desc";
            //dt = dt.DefaultView.ToTable();
            //ViewState["PP_TicketAnalyzer_DataSet"] = dt;
            //grdTicketDetailInfo.DataSource = (ViewState["PP_TicketAnalyzer_DataSet"] as DataTable);
            //grdTicketDetailInfo.VirtualItemCount = (ViewState["PP_TicketAnalyzer_DataSet"] as DataTable).Rows.Count;
            //grdTicketDetailInfo.Rebind();
            //}
        }

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    //grdTicketDetailInfo.DataSource = (ViewState["PP_TicketAnalyzer_DataSet"] as DataTable).DefaultView;
                    //grdTicketDetailInfo.DataBind();
                    grdTicketDetailInfo.DataSource = (ViewState["PP_TicketAnalyzer_DataSet"] as DataTable);
                    grdTicketDetailInfo.VirtualItemCount = (ViewState["PP_TicketAnalyzer_DataSet"] as DataTable).Rows.Count;
                    grdTicketDetailInfo.Rebind();
                    //grdTicketDetailInfo.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

            }
        }

        #endregion

        protected void grdTicketDetailInfo_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdTicketDetailInfo.Rebind();
            ViewState["grdTicketDetailInfo_Edit_Row"] = true;
        }

        protected void grdTicketDetailInfo_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdTicketDetailInfo.DataSource = (ViewState["PP_TicketAnalyzer_DataSet"] as DataTable);
            }
        }

        protected void grdTicketDetailInfo_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_Attachment"] == true)
            {
                DataTable SQL_MyDataSet_Detail_Information = new DataTable();
                SQL_MyDataSet_Detail_Information = (DataTable)ViewState["PP_TicketAnalyzer_DataSet"];
                for (int i = 0; i < grdTicketDetailInfo.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdTicketDetailInfo, (ViewState["PP_TicketAnalyzer_DataSet"] as DataTable), "Edit", "Delete", i);
                }
                ViewState["SetReadOnlyColumn_Attachment"] = false;
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            SetImageAvailableNew();
        }
        private void SetImageAvailableNew()
        {
            DataTable SQL_MyDataSet_Detail_Information = (DataTable)ViewState["PP_TicketAnalyzer_DataSet"];

            DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository"));
            FileInfo[] args = dinfo.GetFiles();

            if (args.Length == 0)
            {
                ajxmngr.Alert("Please Select File To Upload.");
                return;
            }

            //DataRow[] dr;
            if (SQL_MyDataSet_Detail_Information != null)
            {
                string varFileName, varFileType;
                string varFileNameWithoutExtension;
                long varFileLength;
                for (int j = 0; j < args.Length; j++)
                {
                    varFileName = args[j].Name;
                    varFileLength = args[j].Length;
                    varFileNameWithoutExtension = varFileName.Substring(0, varFileName.LastIndexOf('.'));
                    varFileType = varFileName.Substring(varFileName.LastIndexOf('.') + 1);
                    string varFilePath = Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository");
                    BinaryReader binReader = new BinaryReader(args[j].Open(FileMode.Open));
                    byte[] varImageArray = new byte[varFileLength];
                    int varResult = binReader.Read(varImageArray, 0, (int)varFileLength);

                    DataRow dr_NewRow = SQL_MyDataSet_Detail_Information.NewRow();
                    dr_NewRow["FileName"] = varFileNameWithoutExtension;
                    dr_NewRow["FileType"] = varFileType;
                    dr_NewRow["FileSize"] = varFileLength;
                    dr_NewRow["FileContent"] = varImageArray;
                    dr_NewRow["Edit"] = false;
                    dr_NewRow["Delete"] = false;
                    dr_NewRow["TicketFileID"] = 0;
                    binReader.Close();
                    SQL_MyDataSet_Detail_Information.Rows.Add(dr_NewRow);
                }


                for (int j = 0; j < args.Length; j++)
                {
                    args[j].Delete();
                }
            }

            ViewState["PP_TicketAnalyzer_DataSet"] = SQL_MyDataSet_Detail_Information;
            grdTicketDetailInfo.DataSource = SQL_MyDataSet_Detail_Information;
            grdTicketDetailInfo.DataBind();
        }
        protected void imgbtnRemove_Click(object sender, EventArgs e)
        {
            ImageButton imgbtnview = sender as ImageButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            DataTable SQL_MyDataSet_Detail_Information = (DataTable)ViewState["PP_TicketAnalyzer_DataSet"];

            try
            {
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Rows.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information.Rows.RemoveAt(item.ItemIndex);
                    SQL_MyDataSet_Detail_Information.AcceptChanges();
                    ViewState["PP_TicketAnalyzer_DataSet"] = SQL_MyDataSet_Detail_Information;
                    grdTicketDetailInfo.DataSource = SQL_MyDataSet_Detail_Information;
                    grdTicketDetailInfo.DataBind();
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(" Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
        }
        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataTable SQL_MyDataSet_Detail_Information = new DataTable();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataTable)ViewState["PP_TicketAnalyzer_DataSet"];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {

                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdTicketDetailInfo.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Rows[(grdTicketDetailInfo.PageSize * grdTicketDetailInfo.CurrentPageIndex) + e.Item.ItemIndex];
                        }
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdTicketDetailInfo.ID)
                                {
                                    DataSet_Row[pconst_grdTicketDetailInfo_Edit] = true;
                                }
                                ViewState["PP_TicketAnalyzer_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataTable)ViewState["PP_TicketAnalyzer_DataSet"];
                    if (e.Item.OwnerGridID == grdTicketDetailInfo.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Rows[e.Item.ItemIndex][pconst_grdTicketDetailInfo_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Rows[e.Item.ItemIndex][pconst_grdTicketDetailInfo_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Rows[e.Item.ItemIndex][pconst_grdTicketDetailInfo_Delete].ToString()));
                    }
                    ViewState["PP_TicketAnalyzer_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }


        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdTicketDetailInfo_PriorityID)
                {
                    ajxmngr.Alert("Please Provide Priority");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdTicketDetailInfo, varItemIndex, pconst_grdTicketDetailInfo_PriorityID);
                }
                if (varColumnUniqueName == pconst_grdTicketDetailInfo_StatusID)
                {
                    ajxmngr.Alert("Please Provide Status");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdTicketDetailInfo, varItemIndex, pconst_grdTicketDetailInfo_StatusID);
                }
                if (varColumnUniqueName == pconst_grdTicketDetailInfo_EmployeeID)
                {
                    ajxmngr.Alert("Please Provide Agent.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdTicketDetailInfo, varItemIndex, pconst_grdTicketDetailInfo_Employee);
                }
                //if (varColumnUniqueName == "Description#")
                //{
                //    ajxmngr.Alert("Please Provide Remarks.");
                //    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdTicketDetailInfo, varItemIndex, "Description#");
                //}               

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTicketDetailInfo);
            }
        }

        protected void grdTicketDetailInfo_SortCommand(object source, Telerik.Web.UI.GridSortCommandEventArgs e)
        {

            GridSortExpression sortExpr = new GridSortExpression();
            sortExpr.FieldName = e.SortExpression;
            string varDataSetSort = "";
            if (e.NewSortOrder == GridSortOrder.Ascending)
            {
                sortExpr.SortOrder = GridSortOrder.Ascending;
                varDataSetSort = "DESC";
            }
            else if (e.NewSortOrder == GridSortOrder.Descending)
            {
                sortExpr.SortOrder = GridSortOrder.Descending;
                varDataSetSort = "ASC";

            }
            else if (e.NewSortOrder == GridSortOrder.None)
            {
                sortExpr.SortOrder = GridSortOrder.None;
            }
            if (ViewState["PP_TicketAnalyzer_DataSet"] != null)
            {
                DataTable PP_TicketAnalyzer_DataSet = new DataTable();
                PP_TicketAnalyzer_DataSet = (ViewState["PP_TicketAnalyzer_DataSet"] as DataTable);
                PP_TicketAnalyzer_DataSet.DefaultView.Sort = "" + sortExpr.FieldName + " " + varDataSetSort + "";
                PP_TicketAnalyzer_DataSet.AcceptChanges();
                PP_TicketAnalyzer_DataSet = PP_TicketAnalyzer_DataSet.DefaultView.ToTable();
                ViewState["PP_TicketAnalyzer_DataSet"] = PP_TicketAnalyzer_DataSet;
            }

            e.Item.OwnerTableView.SortExpressions.AddSortExpression(sortExpr);
            grdTicketDetailInfo.Rebind();
        }


        protected void grdTicketDetailInfo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdTicketDetailInfo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdTicketDetailInfo, e);

            if (e.Item is GridDataItem)
            {
                GridDataItem item = (GridDataItem)e.Item;

                Image imgbtn = (Image)item["Attempt"].FindControl("imgReply");
                if (imgbtn != null)
                {
                    if ((item["Attempt"].FindControl("lblIsClientResponse") as Label).Text == "False")
                    {
                        imgbtn.Visible = false;
                    }
                }
                Image imgEmail = (Image)item["Email"].FindControl("imgEmail");
                if (imgEmail != null)
                {
                    if ((item["Email"].FindControl("lblEmailReceived") as Label).Text == "Client")
                    {
                        //   imgEmail.Visible = false;
                        imgEmail.ImageUrl = "~/Image/leftArrow.png";
                        imgEmail.ToolTip = "Last Reply from Client";
                    }
                    else if ((item["Email"].FindControl("lblEmailReceived") as Label).Text == "Labguru")
                    {
                        imgEmail.ImageUrl = "~/Image/RightArrow.png";
                        imgEmail.ToolTip = "Last Reply from Call Center";
                    }
                    else if ((item["Email"].FindControl("lblEmailReceived") as Label).Text == "")
                    {
                        imgEmail.Visible = false;
                    }
                }
                if (Convert.ToString(item["RowColour"].Text) != "")
                {
                    item.Style["background-color"] = Convert.ToString(item["RowColour"].Text);

                }

                if (item["JobTypeSoftwareSubComponentID"].Text == "3040") // correrction job yellow color
                {
                    item["JobEntry"].BackColor = System.Drawing.Color.Yellow;
                    item["JobEntry"].ForeColor = System.Drawing.Color.Black;
                }
                if (item["JobTypeSoftwareSubComponentID"].Text == "3038") // Redo job red color
                {
                    item["JobEntry"].BackColor = System.Drawing.Color.Red;
                    item["JobEntry"].ForeColor = System.Drawing.Color.White;
                }

                //if (Convert.ToString(item["JobTypeRowColour"].Text) != "")
                //{
                //    item.Style["background-color"] = Convert.ToString(item["JobTypeRowColour"].Text); //add by rupesh 26Oct2020

                //}
                //if (Convert.ToString(item["Status"].Text) != "")
                //{
                //    ViewState["StatusID"] =  Convert.ToString(item["StatusID"].Text); //add by rupesh 26Oct2020
                //}

            }
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                Image imgbtn = (Image)item["Attempt"].FindControl("imgReply1");
                if (imgbtn != null)
                {
                    if ((item["Attempt"].FindControl("lblIsClientResponse1") as Label).Text == "False")
                    {
                        imgbtn.Visible = false;
                    }
                }
                Image imgEmail = (Image)item["Email"].FindControl("imgEmail");
                if (imgEmail != null)
                {
                    imgEmail.Visible = false;
                }
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdTicketDetailInfo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdTicketDetailInfo_Employee].Controls[0] as TextBox), (item[pconst_grdTicketDetailInfo_Description].Controls[0] as TextBox));
                if ((item["viewAttachment1"].FindControl("hdfJobDeliveredID") as HiddenField).Value == "True" && (item[pconst_grdTicketDetailInfo_StatusID].Controls[0] as RadComboBox).SelectedValue == "5")
                {
                    (item[pconst_grdTicketDetailInfo_StatusID].Controls[0] as RadComboBox).Enabled = false;
                }
                  (item[pconst_grdTicketDetailInfo_StatusID].Controls[0] as RadComboBox).DropDownWidth = new Unit(110, UnitType.Pixel);
            }

        }

        protected void grdTicketDetailInfo_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdTicketDetailInfo_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdTicketDetailInfo_Employee].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdTicketDetailInfo_Employee].Controls[0] as TextBox).TextChanged += new EventHandler(txtAgent_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdTicketDetailInfo_Employee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdTicketDetailInfo_Employee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdTicketDetailInfo.ID);
                ((e.Item as GridEditableItem)[pconst_grdTicketDetailInfo_StatusID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdTicketDetailInfo_StatusID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbGridStatus_SelectedIndexChanged);

            }
        }

        protected void cmbGridStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((sender as RadComboBox).SelectedValue != "0")
            {
                if ((sender as RadComboBox).SelectedValue != "4" && (sender as RadComboBox).SelectedValue != "5" && (sender as RadComboBox).SelectedValue != "6" &&
                  Convert.ToByte((varGridEditableItem["OldStatusID"].Controls[0] as TextBox).Text) == 7 //close and hold
                 )
                {
                    (sender as RadComboBox).SelectedValue = "";
                    ajxmngr.Alert("Previous Status not allowed");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdTicketDetailInfo_StatusID].Controls[0] as RadComboBox));
                }

                else if ((sender as RadComboBox).SelectedValue != "4" &&
                    Convert.ToByte((sender as RadComboBox).SelectedValue) != Convert.ToByte((varGridEditableItem["OldStatusID"].Controls[0] as TextBox).Text) &&
                    Convert.ToByte((sender as RadComboBox).SelectedValue) < Convert.ToByte((varGridEditableItem["OldStatusID"].Controls[0] as TextBox).Text) &&
                    Convert.ToByte((varGridEditableItem["OldStatusID"].Controls[0] as TextBox).Text) != 7)
                {
                    (sender as RadComboBox).SelectedValue = "";
                    ajxmngr.Alert("Previous Status not allowed");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdTicketDetailInfo_StatusID].Controls[0] as RadComboBox));
                }

                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem["Description"].Controls[0] as TextBox));
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdTicketDetailInfo_StatusID].Controls[0] as RadComboBox));
            }
        }


        protected void grdTicketDetailInfo_SelectedIndexChanged(object source, GridSelectCommandEventArgs e)
        {
        }

        protected void grdTicketDetailInfo_ItemCommand(object source, GridCommandEventArgs e)
        {
            pnlAttempt.Visible = false;

            if ((grdTicketDetailInfo.EditItems.Count != 0) && (e.CommandName == RadGrid.EditCommandName))
            {
                e.Canceled = true;
                return;
            }

            if (e.CommandName == "RowClick")
            {
                if ((grdTicketDetailInfo.EditItems.Count != 0) || (grdTicketDetailInfo.MasterTableView.IsItemInserted == true))
                {
                    e.Canceled = true;
                    return;
                }
                if (e.Item.IsInEditMode == false)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    Search_Detail_Information_Attempts(false,
                        Convert.ToInt32(grdTicketDetailInfo.Items[e.Item.ItemIndex]["TicketRegisterID"].Text),
                        Convert.ToInt32(grdTicketDetailInfo.Items[e.Item.ItemIndex]["ReferenceID"].Text),
                        Convert.ToString(grdTicketDetailInfo.Items[e.Item.ItemIndex]["Transactionnumber"].Text), objLogin_Information.LoginOrganizationUnitID
                    );
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTicketDetailInfo);

                }
            }

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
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
                ViewState["SetReadOnlyColumn_Attachment"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {

                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn_Attachment"] = true;
                        grdTicketDetailInfo.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdTicketDetailInfo.EditItems.Count != 0 || grdTicketDetailInfo.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    DataTable SQL_MyDataSet_Detail_Information = new DataTable();
                    SQL_MyDataSet_Detail_Information = (DataTable)ViewState["PP_TicketAnalyzer_DataSet"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataTable SQL_MyDataSet_Detail_Information = new DataTable();
                SQL_MyDataSet_Detail_Information = (DataTable)ViewState["PP_TicketAnalyzer_DataSet"];
                ViewState["PP_TicketAnalyzer_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void lnkbtnviewDetail_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varJobEntryID, varJobEntryReferenceID;
            string varJobEntryNo = "";
            varJobEntryID = Convert.ToInt32((item["JobEntryID"].Controls[0] as TextBox).Text);
            varJobEntryReferenceID = Convert.ToInt32((item["JobEntryReferenceID"].Controls[0] as TextBox).Text);
            varJobEntryNo = Convert.ToString((item["JobEntry"].Controls[0] as TextBox).Text);

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobEntry_RX(" + varJobEntryID + ",'" + varJobEntryReferenceID + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketAnalyzer) + ",'" + varJobEntryNo + "')", true);
        }

        protected void lnkbtnviewAttachement_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varTicketRegisterID, varReferenceID;
            string varTicketNo, varImpNo;
            varTicketRegisterID = Convert.ToInt32((item["TicketRegisterID"].Controls[0] as TextBox).Text);
            varReferenceID = Convert.ToInt32((item["ReferenceID"].Controls[0] as TextBox).Text);
            varTicketNo = Convert.ToString((item["Transactionnumber"].Controls[0] as TextBox).Text);
            varImpNo = Convert.ToString((item["JobEntry"].Controls[0] as TextBox).Text);

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_TicketAttachments(" + varTicketRegisterID + "," + varReferenceID + ",0,'" + varTicketNo + "','" + varImpNo + "')", true);
        }
        protected void lnkbtnviewAttempt_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varTicketRegisterID, varReferenceID, varStatusID;
            string varTicketNo, varImpNo;
            varTicketRegisterID = Convert.ToInt32((item["TicketRegisterID"].Controls[0] as TextBox).Text);
            varReferenceID = Convert.ToInt32((item["ReferenceID"].Controls[0] as TextBox).Text);
            varTicketNo = Convert.ToString((item["Transactionnumber"].Controls[0] as TextBox).Text);
            varImpNo = Convert.ToString((item["JobEntry"].Controls[0] as TextBox).Text);
            varStatusID = Convert.ToInt32((item["StatusID#"].Controls[0] as RadComboBox).SelectedValue);

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_TicketAttachments(" + varTicketRegisterID + "," + varReferenceID + ",1,'" + varTicketNo + "','" + varImpNo + "','" + varStatusID + "')", true);
        }

        protected void imgEmail_Click(object sender, EventArgs e)
        {
            ImageButton imgbtnQuery = sender as ImageButton;
            var item = (GridItem)imgbtnQuery.NamingContainer;
            Label lblPhysicalFilePath = (Label)grdTicketDetailInfo.Items[item.ItemIndex].FindControl("lblFolderPath");
            ViewState["EmailContent"] = null;
            ViewState["EmailContent"] = lblPhysicalFilePath.Text;
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFilesInBrowser()", true);
        }


        protected void dsPriority_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPriority, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_TM_Priority, objLogin_Information.LoginLanguageID, true);
        }

        protected void dsStatus_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_TM_Status, objLogin_Information.LoginLanguageID, true);
        }

        protected void txtAgent_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdTicketDetailInfo_EmployeeCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdTicketDetailInfo_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdTicketDetailInfo_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdTicketDetailInfo_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdTicketDetailInfo_EmployeeID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdTicketDetailInfo_StatusID].Controls[0] as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdTicketDetailInfo_Employee].Controls[0] as TextBox));
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdTicketDetailInfo_Row"];
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["ImageButtonClicked"] = true;
                e1 = (GridItemEventArgs)Session["grdTicketDetailInfo_Row"];


                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    txtAgent_TextChanged(((e1.Item as GridEditableItem)[pconst_grdTicketDetailInfo_Employee].Controls[0] as TextBox), e);
                }


            }
        }

        #region Grid AttemptsDetailInfo

        protected void grdAttemptInfo_PreRender(object sender, EventArgs e)
        {

        }

        protected void grdAttemptInfo_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {

        }

        protected void grdAttemptInfo_ItemCommand(object source, GridCommandEventArgs e)
        {

        }

        protected void grdAttemptInfo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAttemptInfo, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAttemptInfo, e, BL_Common.Common.Enum_SoftwareComponent.Finance);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                int value;
                GridEditableItem item = e.Item as GridEditableItem;
                RadComboBox cmb = (RadComboBox)item["StatusID"].Controls[0];
                value = Convert.ToInt32(cmb.SelectedValue);
            }

        }

        protected void grdAttemptInfo_ItemCreated(object sender, GridItemEventArgs e)
        {

        }

        #region Search_Detail_Information //Grid New Code

        private void Search_Detail_Information_Attempts(bool varFromPageLoad, int varTicketRegisterID, int varReferenceID, string varTicketNo, int varLoginOrganizationUnitID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                SQL_MyDataSet_Detail_Information = objWS_TicketManagement.TM_TTicketRegister_Search_Attempt_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration,
                               varTicketRegisterID, varReferenceID, 0, varTicketNo, varLoginOrganizationUnitID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID);

                //if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                //{
                //    foreach (DataRow drow in SQL_MyDataSet_Detail_Information.Tables[0].Rows)
                //    {
                //        string path = Convert.ToString(drow["ImageFile"]);
                //        byte[] byteImage = GetBytesFromImage(path);
                //        drow["FileContent"] = byteImage;

                //        ViewState["tm_TicketAnalyzer_grdAttemptInfo"] = SQL_MyDataSet_Detail_Information;
                //    }

                //}
                ViewState["tm_TicketAnalyzer_grdAttemptInfo"] = SQL_MyDataSet_Detail_Information;
                DataTable dt = null;
                if (SQL_MyDataSet_Detail_Information.Tables[0].Select("Seq = 1").Count() > 0)
                {
                    dt = SQL_MyDataSet_Detail_Information.Tables[0].Select("Seq = 1").CopyToDataTable();

                }
                ViewState["Distinct_tm_TicketAnalyzer_grdAttemptInfo"] = dt;
                grdAttemptInfo.DataSource = (ViewState["Distinct_tm_TicketAnalyzer_grdAttemptInfo"] as DataTable);
                grdAttemptInfo.DataBind();
                pnlAttempt.Visible = true;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert("Error" + ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }

        }

        #endregion
        #endregion

        //private byte[] GetBytesFromImage(string Path)
        //{
        //    byte[] photo = { 1, 2, 3 };
        //    if (Path != "")
        //    {
        //        FileInfo myfile = new FileInfo(Path);
        //        if (myfile.Exists)
        //        {
        //            photo = File.ReadAllBytes(Path);
        //            return photo;
        //        }
        //    }
        //    return photo;
        //}

        protected void lnkbtnview1_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            string varFileType = "", strLength, strName;

            if ((ViewState["tm_TicketAnalyzer_grdAttemptInfo"] as DataSet) != null)
            {
                byte[] varImage = null;
                varImage = ((ViewState["tm_TicketAnalyzer_grdAttemptInfo"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileContent"] as byte[]);

                varFileType = (ViewState["tm_TicketAnalyzer_grdAttemptInfo"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileType"].ToString();
                strLength = (ViewState["tm_TicketAnalyzer_grdAttemptInfo"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileSize"].ToString();
                strName = (ViewState["tm_TicketAnalyzer_grdAttemptInfo"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileName"].ToString();

                string varImageFile = (ViewState["tm_TicketAnalyzer_grdAttemptInfo"] as DataSet).Tables[0].Rows[item.ItemIndex]["ImageFile"].ToString();
                if (varFileType.ToUpper() == "GIF" ||
                    varFileType.ToUpper() == "PNG" ||
                    varFileType.ToUpper() == "JPG" ||
                    varFileType.ToUpper() == "JPEG")
                {
                    if (varImage != null)
                    {
                        Session["QueryImage"] = varImage;
                        Page page = HttpContext.Current.CurrentHandler as Page;
                        ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFiles()", true);
                    }
                    else
                    {
                        ajxmngr.Alert("Preview Not Available");
                    }
                }

            }


        }
        protected void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            grdAttemptInfo.DataSource = null;
            grdAttemptInfo.DataBind();
            pnlAttempt.Visible = false;
            btnSearchDetail_Click(null, null);
        }

        protected void imgbtnQuery_Click(object sender, EventArgs e)
        {
            ImageButton imgbtnQuery = sender as ImageButton;
            GridDataItem item = (GridDataItem)imgbtnQuery.NamingContainer;

            txtChecklistRemarks.Content = (item["viewAttachment1"].FindControl("lblQuery") as Label).Text;

            tltpQuery.Show();

        }


        protected void imgbtnSendEmail_Click(object sender, EventArgs e)
        {
            ImageButton imgbtnQuery = sender as ImageButton;
            GridDataItem item = (GridDataItem)imgbtnQuery.NamingContainer;
            ViewState["CustomerID"] = item["CustomerID"].Text;
            ViewState["TransactionNumber"] = item["Transactionnumber"].Text;
            ViewState["ReferenceID"] = item["ReferenceID"].Text;
            ViewState["JobEntryNo"] = item["JobEntry"].Text;
            ViewState["BranchID"] = item["BranchID"].Text;
            ViewState["Patient"] = item["Patient"].Text;
            ViewState["EmailAttachmentID"] = item["EmailAttachmentID"].Text;
            ViewState["DoctorID"] = item["DoctorID"].Text;
            txtChecklistEmail.Content = (item["viewAttachment1"].FindControl("lblQuery") as Label).Text;

            if (Convert.ToBoolean(item["IsMailSent"].Text))
            {
                txtChecklistEmail.Enabled = false;
                btnSendEmail.Enabled = false;
                btnSendEmail.Visible = false;
                txtChecklistEmail.BackColor = System.Drawing.Color.Gray;
                txtChecklistEmail.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                txtChecklistEmail.Enabled = true;
                btnSendEmail.Enabled = true;
                btnSendEmail.Visible = true;
                txtChecklistEmail.BackColor = System.Drawing.Color.White;
                txtChecklistEmail.ForeColor = System.Drawing.Color.Black;
            }

            tltpSendEmailQuery.Show();
        }

        protected void btnSendEmail_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                string SMSMessageTemplate = "Dear Doctor,Your case for Patient <<PATIENT_NAME>>, has been raised for a query. Please check your email for further details. Our technician will call you shortly.";

                if (!String.IsNullOrEmpty(SMSMessageTemplate))
                {
                    SMSMessageTemplate = SMSMessageTemplate.Replace("<<PATIENT_NAME>>", Convert.ToString(ViewState["Patient"]));

                    BL_Common.SMSTransationDTO objSMSTransactionDTO = new BL_Common.SMSTransationDTO();
                    objSMSTransactionDTO.TransactionNumber = ViewState["TransactionNumber"].ToString();
                    objSMSTransactionDTO.CustomerID = Convert.ToInt32(ViewState["CustomerID"]);
                    objSMSTransactionDTO.OrganisationUnitID = objLogin_Information.LoginOrganizationUnitID;
                    objSMSTransactionDTO.SituationDescription = "Query Registration";
                    objSMSTransactionDTO.ScheduledOn = DateTime.Now;
                    objSMSTransactionDTO.SMSTypeID = 1;
                    objSMSTransactionDTO.MessageText = SMSMessageTemplate;
                    objSMSTransactionDTO.SentStatus = false;
                    objSMSTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                    objSMSTransactionDTO.SituationCode = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration);
                    objSMSTransactionDTO.BranchID = Convert.ToInt32(ViewState["BranchID"]);
                    objSMSTransactionDTO.JobEntryNo = Convert.ToString(ViewState["JobEntryNo"]);
                    objSMSTransactionDTO.DoctorID = Convert.ToInt32(ViewState["DoctorID"]);
                    BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO, null);
                }

                #region Email Transaction Code

                BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();

                if (new Guid(ViewState["EmailAttachmentID"].ToString()) != Guid.Empty)
                {
                    objEmailTransactionDTO.EmailAttachmentsID = new Guid(ViewState["EmailAttachmentID"].ToString());
                }
                objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
                objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
                objEmailTransactionDTO.EmailCC = "";
                objEmailTransactionDTO.EmailBcc = "";
                objEmailTransactionDTO.Subject = "Query Registration Email For Impression No. " + ViewState["JobEntryNo"].ToString();
                objEmailTransactionDTO.MessageText = txtChecklistEmail.Content;
                objEmailTransactionDTO.ScheduledOn = DateTime.Now;
                objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                objEmailTransactionDTO.Status = 0;//0:Not Sent; 1: Sent
                objEmailTransactionDTO.EmailTypeID = 1;
                objEmailTransactionDTO.SituationCode = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration);
                objEmailTransactionDTO.OrganisationUnitID = objLogin_Information.LoginOrganizationUnitID;
                objEmailTransactionDTO.SituationDescription = "Query Registration";
                objEmailTransactionDTO.TransactionNumber = ViewState["TransactionNumber"].ToString();
                objEmailTransactionDTO.CustomerID = Convert.ToInt32(ViewState["CustomerID"]);
                objEmailTransactionDTO.BranchID = Convert.ToInt32(ViewState["BranchID"]);
                objEmailTransactionDTO.JobEntryNo = Convert.ToString(ViewState["JobEntryNo"]);
                objEmailTransactionDTO.DoctorID = Convert.ToInt32(ViewState["DoctorID"]);
                BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO, null);
                #endregion

                SqlCommand SQL_MyCommand;
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_TM_TTicketRegister_Response_System";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", 9005);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(ViewState["ReferenceID"]));
                SQL_MyCommand.Parameters.AddWithValue("@ChecklistRemark", "Mail sent from Labguru for Query");
                SQL_MyCommand.Parameters.AddWithValue("@ResponseDate", Convert.ToDateTime(System.DateTime.Now.Date));
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", ViewState["TransactionNumber"].ToString());

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();

                #region Update Ticket Register
                bool IsMailSent = true;
                BL_Common.Form_Common_Method.Update_TicketRegister(ViewState["TransactionNumber"].ToString(), IsMailSent, txtChecklistEmail.Content);
                #endregion
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "RefreshForm", "RefreshForm()", true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
            }
        }

        protected void imgReply_click(object sender, EventArgs e)
        {
            ImageButton imgbtnQuery = sender as ImageButton;
            GridDataItem item = (GridDataItem)imgbtnQuery.NamingContainer;
            ViewState["lblBody"] = (item["Email"].FindControl("lblBody") as Label).Text;
            Page page = HttpContext.Current.CurrentHandler as Page;
            string varCustomerID = item["CustomerID"].Text;
            string varBranchID = item["BranchID"].Text;//Added by Vikash - not inserting email into transaction table
            string varTransactionNumber = item["Transactionnumber"].Text;
            string varJobEntryNo = item["JobEntry"].Text;
            string varEmailID = (item["Email"].FindControl("lblEmailAttID") as Label).Text;
            string varTicketRegisterID = item["TicketRegisterID"].Text;
            string varReferenceID = item["ReferenceID"].Text;
            string varDoctorID = item["DoctorID"].Text;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_Email_Communication(" + varCustomerID + ",'" + varTransactionNumber + "','" + varJobEntryNo + "'," + varEmailID + "," + varTicketRegisterID + "," + varReferenceID + "," + varBranchID + "," + varDoctorID + ")", true);

        }

        protected void lnkbtnviewPreference_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton imgbtnview = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
                int varViewPref, varCustomerID, varCustomerBranchID, varDoctorID;
                varViewPref = 1;
                int varViewOnly = 1;
                varCustomerID = Convert.ToInt32(item["CustomerID"].Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : item["CustomerID"].Text);//Convert.ToInt32(item["CustomerID"].Text);
                varCustomerBranchID = Convert.ToInt32(item["BranchID"].Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : item["BranchID"].Text);//Convert.ToInt32(item["CustomerBranchID"].Text);
                //if (item["DoctorID"].Text == "&nbsp;") { item["DoctorID"].Text = ""; }
                varDoctorID = Convert.ToInt32(item["DoctorID"].Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : item["DoctorID"].Text);
                if (varDoctorID > 0 && varCustomerBranchID > 0 && varCustomerID > 0)
                {
                    Page page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_Doctor_Preference(" + varViewPref + "," + varCustomerID + "," + varCustomerBranchID + "," + varDoctorID + "," + varViewOnly + ");", true);
                }
                else
                {
                    ajxmngr.Alert("Not Applicable.");
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }

        }
        protected void imgbtnVoiceMail_Click(object sender, EventArgs e)
        {
            ImageButton imgbtnview = sender as ImageButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            string varFilePath = (item["Path"].FindControl("hdfPath") as HiddenField).Value;
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow1", "Open_VoiceMail('" + varFilePath + "');", true);
        }

        protected void lnkbtnview_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            int varJobEntryID, varJobEntryReferenceID;
            string varJobEntryNo = "";

            varJobEntryID = Convert.ToInt32(item["JobEntryID"].Text);
            varJobEntryReferenceID = Convert.ToInt32(item["JobEntryReferenceID"].Text);
            varJobEntryNo = Convert.ToString(item["JobEntry"].Text);
            string varSource = item["EntrySource"].Text;
            int varStepID = Convert.ToInt32(item["StepID"].Text);
            if (varJobEntryNo != "")
            {
                Page page = HttpContext.Current.CurrentHandler as Page;
                //ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobCardPrint( '" + varJobEntryID + "','" + varJobEntryReferenceID + "','" + varJobEntryNo + "')", true);
                ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobCardPrint( '" + varJobEntryID + "','" + varJobEntryReferenceID + "','" + varJobEntryNo + "','" + varSource + "','" + varStepID + "')", true);
            }
        }

        protected void lnkbtnDownload_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            string AzurePath = "";
            DataSet dsServerPath = new BL_Common.Form_Common_Method().SelectServerFolderPath();

            if (dsServerPath != null)
            {
                AzurePath = dsServerPath.Tables[0].Rows[0]["AzurePath"].ToString();
            }

            if ((ViewState["tm_TicketAnalyzer_grdAttemptInfo"] as DataSet) != null)
            {

                int varResponseID = Convert.ToInt32(((ViewState["Distinct_tm_TicketAnalyzer_grdAttemptInfo"] as DataTable).Rows[item.ItemIndex]["ResponseID"]));
                int varRefID = Convert.ToInt32(((ViewState["Distinct_tm_TicketAnalyzer_grdAttemptInfo"] as DataTable).Rows[item.ItemIndex]["ReferenceID"]));
                DataTable dt = null;
                if ((ViewState["tm_TicketAnalyzer_grdAttemptInfo"] as DataSet).Tables[0].Select("ResponseID = " + Convert.ToInt32(varResponseID) + " and ReferenceID = " + Convert.ToInt32(varRefID), "").Count() > 0)
                {
                    dt = (ViewState["tm_TicketAnalyzer_grdAttemptInfo"] as DataSet).Tables[0].Select("ResponseID = " + Convert.ToInt32(varResponseID) + " and ReferenceID = " + Convert.ToInt32(varRefID), "").CopyToDataTable();
                }
                if (dt != null || dt.Rows.Count > 0)
                {
                    if (dt.Rows.Count > 1)
                    {
                        using (ZipFile zip = new ZipFile())
                        {
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                string path = dt.Rows[i]["ImageFile"].ToString();
                                string FileName = dt.Rows[i]["FileName"].ToString();
                                string FileType = dt.Rows[i]["FileType"].ToString();
                                if (!path.Contains(AzurePath))
                                {
                                    System.IO.FileInfo file = new System.IO.FileInfo(path);
                                    if (file.Exists)
                                    {
                                        zip.AddFile(path, "files");

                                    }
                                }
                            }


                            for (int j = 0; j < dt.Rows.Count; j++)
                            {
                                string downloadImagepath = @"C:\MyImages";
                                string finalFileName = string.Empty;
                                string path = dt.Rows[j]["ImageFile"].ToString();
                                string FileName = dt.Rows[j]["FileName"].ToString();
                                string FileType = dt.Rows[j]["FileType"].ToString();

                                if (new BL_Common.AzureStorage().downloadFile_New(path))
                                {
                                    string file = System.IO.Path.GetFileName(path);
                                    finalFileName = System.IO.Path.Combine(downloadImagepath, file);
                                    zip.AddFile(finalFileName, "Files").FileName = FileName + "." + FileType;
                                }
                                if (j == (dt.Rows.Count - 1))
                                {
                                    finalFileName = "Final";
                                    Response.ContentType = "application/zip";
                                    Response.AddHeader("content-disposition", "attachment; filename=" + string.Concat(System.IO.Path.GetFileNameWithoutExtension(finalFileName) + ".zip"));
                                    zip.Save(Response.OutputStream);

                                    DirectoryInfo dinfo = new DirectoryInfo(downloadImagepath);
                                    FileInfo[] args = dinfo.GetFiles();

                                    for (int k = 0; k < args.Length; k++)
                                    {
                                        args[k].Delete();
                                    }

                                    Response.End();
                                }
                            }


                            if (zip.Count() > 0)
                            {
                                Response.Clear();
                                Response.AddHeader("Content-Disposition", "attachment; filename=DownloadedFile.zip");
                                Response.ContentType = "application/zip";
                                zip.Save(Response.OutputStream);
                                Response.End();
                            }
                            else
                            {
                                ajxmngr.Alert("No File Found to Download");
                            }
                        }
                    }
                    else
                    {
                        string path = dt.Rows[0]["ImageFile"].ToString();
                        string FileName = dt.Rows[0]["FileName"].ToString();
                        string FileType = dt.Rows[0]["FileType"].ToString();

                        if (!path.Contains(AzurePath))
                        {
                            FileInfo fi = new FileInfo(path);
                            if (fi.Exists)
                            {
                                long varSize = fi.Length;

                                HttpContext.Current.Response.ClearContent();
                                HttpContext.Current.Response.ContentType = MimeType(Path.GetExtension(path));
                                HttpContext.Current.Response.AddHeader("Content-Disposition", string.Format("attachment; filename = {0}", System.IO.Path.GetFileName(path)));
                                HttpContext.Current.Response.AddHeader("Content-Length", varSize.ToString("F0"));
                                HttpContext.Current.Response.TransmitFile(path);
                                Response.End();
                            }
                            else
                            {
                                ajxmngr.Alert("No File Found to Download");
                            }
                        }
                        else if (new BL_Common.AzureStorage().downloadFile_New(path))
                        {
                            string downloadImagepath = @"C:\MyImages";
                            using (ZipFile zip = new ZipFile())
                            {

                                string file = System.IO.Path.GetFileName(path);

                                string finalFileName = string.Empty;
                                finalFileName = System.IO.Path.Combine(downloadImagepath, file);
                                zip.AddFile(finalFileName, "Files").FileName = FileName + "." + FileType;

                                Response.ContentType = "application/zip";
                                Response.AddHeader("content-disposition", "attachment; filename=" + string.Concat(System.IO.Path.GetFileNameWithoutExtension(finalFileName) + ".zip"));
                                zip.Save(Response.OutputStream);
                                Response.End();
                            }

                            DirectoryInfo dinfo = new DirectoryInfo(downloadImagepath);
                            FileInfo[] args = dinfo.GetFiles();

                            for (int j = 0; j < args.Length; j++)
                            {
                                args[j].Delete();
                            }
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert("No File Found to Download.");
                }
            }
        }

        private bool downloadFile(string url)
        {
            bool downloadresult = false;
            try
            {
                string file = System.IO.Path.GetFileName(url);

                var webClient = new WebClient();
                byte[] imageBytes = webClient.DownloadData(url);

                string downloadImagepath = @"C:\MyImages";
                string finalFileName = string.Empty;
                string directoryTomake;
                finalFileName = System.IO.Path.Combine(downloadImagepath, file);
                directoryTomake = downloadImagepath;

                if (!(Directory.Exists(directoryTomake)))
                    Directory.CreateDirectory(directoryTomake);

                if (file != null)
                {
                    try
                    {
                        using (var fileStream = System.IO.File.Create(finalFileName))
                        {
                            using (BinaryWriter bw = new BinaryWriter(fileStream))
                            {
                                bw.Write(imageBytes); bw.Close();
                                downloadresult = true;
                            }
                        }
                    }
                    catch (Exception)
                    {

                        downloadresult = false;
                    }
                }
            }
            catch (Exception)
            {
                downloadresult = false;
            }
            return downloadresult;
        }

        public static string MimeType(string Extension)
        {
            string mime = "application/octetstream";
            if (string.IsNullOrEmpty(Extension))
                return mime;
            string ext = Extension.ToLower();
            Microsoft.Win32.RegistryKey rk = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey(ext);
            if (rk != null && rk.GetValue("Content Type") != null)
                mime = rk.GetValue("Content Type").ToString();
            return mime;
        }



        private void Get_Cookies()
        {
            try
            {
                HttpCookie LocationID = Request.Cookies[pconst_JobEntryLOCID];
                cmbJobEntryLocation.SelectedValue = (LocationID == null ? "" : LocationID[pconst_JobEntryLOCID].ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


    }
}


