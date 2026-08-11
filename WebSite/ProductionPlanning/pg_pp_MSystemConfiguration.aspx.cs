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
using CrystalDecisions.CrystalReports.Engine;
using System.IO;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MSystemConfiguration : System.Web.UI.Page
    {
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;
        const byte pconstDataSet_Table_PP_MSystemConfiguration_OU = 0;

        const string pconst_Is_Dept_Fixed = "Is_Dept_Fixed";
        const string pconst_DeptID = "DeptID";
        const string pconst_DeptCode = "DeptCode";
        const string pconst_Dept = "Dept";

        const string pconst_Is_Process_Fixed = "Is_Process_Fixed";
        const string pconst_ProcessID = "ProcessID";
        const string pconst_ProcessCode = "ProcessCode";
        const string pconst_Process = "Process";
        const string pconst_AutomaticProcessSecs = "AutomaticProcessSecs";

        const string pconst_LOCID = "LocationID";
        const string pconst_LOCCode = "LOCCode";
        const string pconst_LOC = "LOC";

        #region Fill_Combo

        protected void Fill_Combo()
        {
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLocalTeethNoSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, true);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator,
                  BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement,
                  BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                  BL_Common.Common.Enum_Auto_admin_infotype.Document,
                  BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                  objLogin_Information.LoginLanguageID, 0, 0,
                  false, true, false, true);

            if (cmbDocument.SelectedValue != "")
            {
                hdfDocumentClassID.Value = cmbDocument.SelectedValue;
                cmbDocument.Text = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("lblCode") as Label).Text;
                txtDocumentClass.Text = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("lblDescription") as Label).Text;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAttribute, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassAttribute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(cmbDocument.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocument.SelectedValue), true);
            }

        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //rqfvOrganizationUnit.ErrorMessage = (ViewState["PP_MSystemConfiguration_OU_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                revEmailAddress.ErrorMessage = (ViewState["PP_MSystemConfiguration_OU_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void cmbDocument_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDocument.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {

                hdfDocumentClassID.Value = cmbDocument.SelectedValue;
                cmbDocument.Text = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("lblCode") as Label).Text;
                txtDocumentClass.Text = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("lblDescription") as Label).Text;
                cmbAttribute.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAttribute, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassAttribute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(cmbDocument.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocument.SelectedValue), true);
            }


        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //if (Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID) != 0)
                //{
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSystemConfiguration_OU, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MSystemConfiguration_OU_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    //Fill_Combo();
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Default_Value_In_Controls();
                    lnkbtnViewErrorDetails.Visible = false;
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_LocationTypeID.Production);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDesignCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Design, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    Get_Cookies();
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillingDetail);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }

                //else
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                //}

            }
        }

        public DataTable GetDataTable(string query)
        {
            String ConnString = ConfigurationManager.ConnectionStrings["DENTASOFTConnectionString"].ConnectionString;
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

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                if (Session["PP_MSystemConfiguration_OU_DataSet"] != null)
                {
                    hdfOrganizationUnitID.Value = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                    txtOrganizationUnitCode.Text = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                    txtOrganizationUnit.Text = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();

                    txtBillingDetail.Text = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["BillingDetail"].ToString();
                    txtCustomerMessage.Text = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["CustomerMessage"].ToString();

                    txtNewEmailID.Text = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["EmailID"].ToString();
                    txtNewPassword.Text = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["Password"].ToString();
                    txtSenderName.Text = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["SenderName"].ToString();
                    txtHost.Text = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["Host"].ToString();
                    txtPort.Text = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["Port"].ToString();
                    ChkisDeptApp.Checked = Convert.ToBoolean((Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["DeptINapp"]);
                    chkSkipProcess.Checked = Convert.ToBoolean((Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["IsSkipProcess_Challan"]);
                    chkIssueReceiveAtOnce.Checked = Convert.ToBoolean((Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["IssueReceive_AtOnce"]);
                    chkAllDeptInCheck.Checked = Convert.ToBoolean((Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["IsDeptCompulsory_Challan"]);
                    chkCheckMTBTRedo.Checked = Convert.ToBoolean((Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["CheckMTBTRedo"]);
                    chkCheckFOBRate.Checked = Convert.ToBoolean((Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["CheckFOBRate"]);
                    chkAllowPastDateEntry.Checked = Convert.ToBoolean((Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["AllowPastDateEntry"]);
                    chkAllowFutureDateEntry.Checked = Convert.ToBoolean((Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["AllowFutureDateEntry"]);
                    chkAllowCustomerChange.Checked = Convert.ToBoolean((Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["AllowCustomerChange"]);
                    chkAutoProcessOut.Checked = Convert.ToBoolean((Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["AutoProcessOut"]);
                    chkUnknownReason.Checked = Convert.ToBoolean((Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["Unknown_Reason"]);
                    chkCommunicationInvolved.Checked = Convert.ToBoolean((Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["Communication_Involved"]);
                     chkChargeMTBT.Checked = Convert.ToBoolean((Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["ChargeMTBTCases"]);
                    ChkIsEnableVirtualAccount.Checked = Convert.ToBoolean((Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["IsEnableVirtualAccount"]);
                    txtBankAccountNumber.Text = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["BankAccountNumber"].ToString();

                    cmbDesignCategory.SelectedValue = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["DesignCategoryID"].ToString();
                    chkGlaze.Checked = Convert.ToBoolean((Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["Glaze"]);
                    chkRush.Checked = Convert.ToBoolean((Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["Rush"]);
                    chkAmount.Checked = Convert.ToBoolean((Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["Amount"]);


                    txtEmailID.Text = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["CC_Email_ID"].ToString();
                    txtPhoneNo.Text = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["CC_PhoneNo"].ToString();

                    txtOUReportTextInvoiceMessage.Content = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["ReportTextInvoiceMessage"].ToString();
                    txtOUReportTextChallanMessage.Content = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["ReportTextChallanMessage"].ToString();
                    //---------Aligner----
                    txtEmailIDAligners.Text = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["EmailID_AL"].ToString();
                    txtPasswordAligners.Text = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["Password_AL"].ToString();
                    txtSenderNameAligners.Text = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["SenderName_AL"].ToString();
                    txtHostAligners.Text = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["Host_AL"].ToString();
                    txtPortAligners.Text = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["Port_AL"].ToString();

                    ChkQRCodeAVailable.Checked = Convert.ToBoolean((Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["QRCodeAVailable"]);
                    chkGeneratedCSIIndividually.Checked = Convert.ToBoolean((Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["GeneratedCSIindividually"]);
                    cmbLocalTeethNoSystem.SelectedValue = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["TeethNumberingSystemID"].ToString();
                    cmbDocument.SelectedValue = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["ClassManagementID"].ToString();
                    if (cmbDocument.SelectedValue != "")
                    {
                        hdfDocumentClassID.Value = cmbDocument.SelectedValue;
                        cmbDocument.Text = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("lblCode") as Label).Text;
                        txtDocumentClass.Text = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("lblDescription") as Label).Text;

                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAttribute, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassAttribute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(cmbDocument.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocument.SelectedValue), true);
                    }
                    cmbAttribute.SelectedValue = (Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["ClassAttributeID"].ToString();
                }
                if (Session["PP_MSystemConfiguration_Company_DataSet"] != null)
                {
                    txtReportTextInvoiceMessage.Text = (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["ReportTextInvoiceMessage"].ToString();
                    txtReportTextChallanMessage.Text = (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["ReportTextChallanMessage"].ToString();

                    txtCompanyEmailID.Text = (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["CompanyEmailAddress"].ToString();
                    txtCompanyPassword.Text = (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["CompanyEmailPassword"].ToString();
                    chkStopSMS.Checked = Convert.ToBoolean((Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["StopSMS"]);
                    hdfVSPhaseID.Value = (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["TransactionPhaseID"].ToString();
                    txtVSPhaseCode.Text = (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["TransactionPhaseCode"].ToString();
                    txtVSPhase.Text = (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["TransactionPhaseDesciption"].ToString();
                    hdfCSPhaseID.Value = (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["CustomerStatementPhaseID"].ToString();
                    txtCSPhaseCode.Text = (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["CustomerStatementPhaseCode"].ToString();
                    txtCSPhase.Text = (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["CustomerStatementPhaseDesciption"].ToString();
                }
                if (Session["PP_MSystemConfiguration_Organization_DataSet"] != null)
                {
                    txtSessionTimeout.Text = (Session["PP_MSystemConfiguration_Organization_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["SessionTimeout"].ToString();
                    txtFeedbackEmailText.Text = (Session["PP_MSystemConfiguration_Organization_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["FeedBackEmailContents"].ToString();
                    txtEmailAddress.Text = (Session["PP_MSystemConfiguration_Organization_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["EmailAddress"].ToString();
                    txtPassword.Text = (Session["PP_MSystemConfiguration_Organization_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["Password"].ToString();

                }
                set_Password();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillingDetail);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MSystemConfiguration_OU_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MSystemConfiguration_OU_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSystemConfiguration_OU);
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
                                                Fill_Combo();
                                                Record_Search();
                                            }
                                            else
                                            {
                                                Clear_Page_Control();
                                                Set_Operation_Button();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase:
                                    {
                                        if (varSearchComponent[2].ToString() == txtVSPhaseCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfVSPhaseID);
                                            varControlArrayList.Add(txtVSPhaseCode);
                                            varControlArrayList.Add(txtVSPhase);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                            if (hdfVSPhaseID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVSPhaseCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCSPhaseCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtCSPhaseCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCSPhaseID);
                                            varControlArrayList.Add(txtCSPhaseCode);
                                            varControlArrayList.Add(txtCSPhase);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfCSPhaseID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCSPhaseCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
                                            }
                                            else
                                            {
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
                                            if (hdfProcessID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLocationCode);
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

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase, txtVSPhaseCode, txtVSPhaseCode.ID, imgbtnVSPhase.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase, txtCSPhaseCode, txtCSPhaseCode.ID, imgbtnCSPhase.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartmentCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, txtProcessCode, txtProcessCode.ID, imgbtnProcessCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation, txtLocationCode, txtLocationCode.ID, imgbtnLocation.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSystemConfiguration_OU, hlnkHelp);
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillingDetail);
                Fill_Combo();
                Record_Search();
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            Company_Record_Search();
            Organization_Record_Search();
            set_Password();
        }

        #endregion

        #region "Record_Search..."
        public void Record_Search()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                SearchResult = objWS_ProductionPlanning.PP_MSystemConfiguration_OU_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSystemConfiguration_OU, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(cmbLocalTeethNoSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLocalTeethNoSystem.SelectedValue), txtBillingDetail.Text.Trim(), txtCustomerMessage.Text.Trim(), Convert.ToInt32(cmbDocument.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocument.SelectedValue), Convert.ToInt32(cmbAttribute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAttribute.SelectedValue), false, out Sql_MyDataSet, out SQL_MyDataAdapter,
                    txtOUReportTextInvoiceMessage.Text == "" ? " " : txtOUReportTextInvoiceMessage.Text, txtOUReportTextChallanMessage.Text == "" ? " " : txtOUReportTextChallanMessage.Text);

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_MSystemConfiguration_OU_DataSet"] = Sql_MyDataSet;
                    Session["PP_MSystemConfiguration_OU_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                }
                //else
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                //}
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }
        #endregion

        #region "Company_Record_Search..."
        public void Company_Record_Search()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                Sql_MyDataSet = objWS_ProductionPlanning.PP_SystemConfiguration_Company_Search();

                //$$$ If in search system found records
                if (Sql_MyDataSet != null)
                {
                    Session["PP_MSystemConfiguration_Company_DataSet"] = Sql_MyDataSet;
                    Session["PP_MSystemConfiguration_Company_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }
        #endregion

        #region "Organization_Record_Search..."
        public void Organization_Record_Search()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                Sql_MyDataSet = objWS_ProductionPlanning.PP_SystemConfiguration_Organization_Search();

                //$$$ If in search system found records
                if (Sql_MyDataSet != null)
                {
                    Session["PP_MSystemConfiguration_Organization_DataSet"] = Sql_MyDataSet;
                    Session["PP_MSystemConfiguration_Organization_DataSet_Adapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }
        #endregion


        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";

                txtCompanyEmailID.Text = "";
                txtCompanyPassword.Text = "";
                chkStopSMS.Checked = false;

                txtBillingDetail.Text = "";
                txtCustomerMessage.Text = "";

                txtNewEmailID.Text = "";
                txtNewPassword.Text = "";
                txtSenderName.Text = "";
                txtHost.Text = "";
                txtPort.Text = "";

                txtEmailIDAligners.Text = "";
                txtPasswordAligners.Text = "";
                txtSenderNameAligners.Text = "";
                txtHostAligners.Text = "";
                txtPortAligners.Text = "";

                cmbLocalTeethNoSystem.SelectedValue = "";
                cmbDocument.Items.Clear();
                cmbAttribute.Items.Clear();
                txtDocumentClass.Text = "";
                txtReportTextChallanMessage.Text = "";
                txtReportTextInvoiceMessage.Text = "";

                hdfCSPhaseID.Value = "";
                txtCSPhaseCode.Text = "";
                txtCSPhase.Text = "";
                hdfVSPhaseID.Value = "";
                txtVSPhaseCode.Text = "";
                txtVSPhase.Text = "";
                txtSessionTimeout.Text = "";
                txtFeedbackEmailText.Text = "";
                txtEmailID.Text = "";
                txtPhoneNo.Text = "";
                ChkQRCodeAVailable.Checked = false;
                chkGeneratedCSIIndividually.Checked = false;
                ChkIsEnableVirtualAccount.Checked = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["PP_MSystemConfiguration_Company_DataSet"] = null;
                Session["PP_MSystemConfiguration_Company_DataAdapter"] = null;
                Session["PP_MSystemConfiguration_OU_DataAdapter"] = null;
                Session["PP_MSystemConfiguration_OU_DataSet"] = null;
                Session["PP_MSystemConfiguration_Organization_DataSet"] = null;
                Session["PP_MSystemConfiguration_Organization_DataSet_Adapter"] = null;
                Company_Record_Search();
                Organization_Record_Search();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)Session["PP_MSystemConfiguration_OU_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                if (Sql_MyDataSet != null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text.Trim();


                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["BillingDetail"] = txtBillingDetail.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["CustomerMessage"] = txtCustomerMessage.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["TeethNumberingSystemID"] = cmbLocalTeethNoSystem.SelectedValue.Trim();
                }
                if (Session["PP_MSystemConfiguration_Company_DataSet"] != null)
                {
                    (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["ReportTextInvoiceMessage"] = txtReportTextInvoiceMessage.Text.Trim();
                    (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["ReportTextChallanMessage"] = txtReportTextChallanMessage.Text.Trim();

                    (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["CompanyEmailAddress"] = txtCompanyEmailID.Text.Trim();
                    (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["CompanyEmailPassword"] = txtCompanyPassword.Text.Trim();
                    (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["StopSMS"] = chkStopSMS.Checked;
                    (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["TransactionPhaseID"] = hdfVSPhaseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfVSPhaseID.Value;
                    (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["TransactionPhaseCode"] = txtVSPhaseCode.Text.Trim();
                    (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["TransactionPhaseDesciption"] = txtVSPhase.Text.Trim();
                    (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["CustomerStatementPhaseID"] = hdfCSPhaseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCSPhaseID.Value;
                    (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["CustomerStatementPhaseCode"] = txtCSPhaseCode.Text.Trim();
                    (Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["CustomerStatementPhaseDesciption"] = txtCSPhase.Text.Trim();
                    //(Session["PP_MSystemConfiguration_Company_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["CustomerStatementPhaseDesciption"] = txtBankAccountNumber.Text.Trim();

                }
                if (Session["PP_MSystemConfiguration_Organization_DataSet"] != null)
                {
                    (Session["PP_MSystemConfiguration_Organization_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["SessionTimeout"] = txtSessionTimeout.Text.Trim() == "" ? "15" : txtSessionTimeout.Text.Trim();
                    (Session["PP_MSystemConfiguration_Organization_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["FeedBackEmailContents"] = txtFeedbackEmailText.Text.Trim();
                    (Session["PP_MSystemConfiguration_Organization_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["EmailAddress"] = txtEmailAddress.Text.Trim();

                    if (txtPassword.Text.Trim() != "")
                    {
                        (Session["PP_MSystemConfiguration_Organization_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["Password"] = txtPassword.Text;
                    }
                }

                //*** Screen wise changes

                // Sql_MyDataSet.AcceptChanges();
                // Session["PP_MSystemConfiguration_OU_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }

        #endregion

        protected void txtEmailAddress_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Email_Validation_API(txtEmailAddress.Text.Trim(), objLogin_Information.MailBoxLayerApiKey) == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailAddress);
                ajxmngr.Alert("Please Enter Official Valid Email ID : " + txtEmailAddress.Text);
                txtEmailAddress.Text = "";
                return;
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPassword);
            }
            set_Password();


        }

        protected void set_Password()
        {
            if (txtEmailAddress.Text != "")
            {
                txtPassword.ReadOnly = false;
            }
            else
            {
                txtPassword.ReadOnly = true;
            }
        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnVSPhase_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtVSPhaseCode_TextChanged(sender, e);
        }

        protected void imgbtnCSPhase_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCSPhaseCode_TextChanged(sender, e);
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text);
                hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
                txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
                txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
                hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

                if (My_DataRow["ID"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    Clear_Page_Control();
                    Set_Operation_Button();
                }
                else
                {
                    Fill_Combo();
                    Record_Search();
                }
                ViewState["ImageButtonClicked"] = false;
            }
            catch
            {
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnit.Text = "";
                txtOrganizationUnitCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtVSPhaseCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase, txtVSPhaseCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtVSPhaseCode.ID, out My_DataRow,
                    0, txtVSPhaseCode.Text.Trim(), 0);

            ViewState["ImageButtonClicked"] = false;

            hdfVSPhaseID.Value = My_DataRow["ID"].ToString();
            txtVSPhaseCode.Text = My_DataRow["Code"].ToString();
            txtVSPhase.Text = My_DataRow["Description"].ToString();

            if (hdfVSPhaseID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVSPhaseCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCSPhaseCode);
            }
        }


        protected void txtCSPhaseCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase, txtCSPhaseCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCSPhaseCode.ID, out My_DataRow,
                    0, txtCSPhaseCode.Text.Trim(), 0);

            ViewState["ImageButtonClicked"] = false;

            hdfCSPhaseID.Value = My_DataRow["ID"].ToString();
            txtCSPhaseCode.Text = My_DataRow["Code"].ToString();
            txtCSPhase.Text = My_DataRow["Description"].ToString();

            if (hdfCSPhaseID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCSPhaseCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if ((txtEmailAddress.Text != "") && (txtPassword.Text == ""))
                {
                    ajxmngr.Alert((ViewState["PP_MSystemConfiguration_OU_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPassword);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                else if ((txtEmailAddress.Text == "") && (txtPassword.Text != ""))
                {
                    ajxmngr.Alert((ViewState["PP_MSystemConfiguration_OU_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailAddress);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (ChkIsDeptFix.Checked == true && Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value) == 0)
                {
                    ajxmngr.Alert("Please Provide Department.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (ChkIsProcessFix.Checked == true && Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value) == 0)
                {
                    ajxmngr.Alert("Please Provide Process.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    int varError_Number = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


                    try
                    {

                        Set_Cookies();

                        //$$$ If Screen is in edit mode then update record

                        //$$$ If Screen is in edit mode then update record
                        varError_Number = objWS_ProductionPlanning.PP_SystemConfiguration_Organization_Update(
                            Convert.ToInt32(txtSessionTimeout.Text == "" ? "15" : txtSessionTimeout.Text.Trim()), txtFeedbackEmailText.Text.Trim(), txtEmailAddress.Text.Trim(), txtPassword.Text);

                        varError_Number = objWS_ProductionPlanning.PP_SystemConfiguration_Company_Update(
                            txtReportTextInvoiceMessage.Text.Trim(), txtReportTextChallanMessage.Text.Trim(),
                            Convert.ToInt32(hdfVSPhaseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfVSPhaseID.Value),
                            Convert.ToInt32(hdfCSPhaseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCSPhaseID.Value),
                            txtCompanyEmailID.Text, txtCompanyPassword.Text, chkStopSMS.Checked);

                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                            //*** Screen wise changes for parameters                      

                            if (hdfOrganizationUnitID.Value != "" && Session["PP_MSystemConfiguration_OU_DataSet"] != null)
                            {
                                varError_Number = objWS_ProductionPlanning.PP_MSystemConfiguration_OU_Update(
                                    Convert.ToInt32((Session["PP_MSystemConfiguration_OU_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString()), objLogin_Information.LoginLanguageID, Convert.ToInt32(cmbLocalTeethNoSystem.SelectedValue.Trim()), txtBillingDetail.Text.Trim(), txtCustomerMessage.Text.Trim(),
                                    Convert.ToInt32(cmbDocument.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocument.SelectedValue),
                                    Convert.ToInt32(cmbAttribute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAttribute.SelectedValue),
                                    txtNewEmailID.Text.Trim(), txtNewPassword.Text.Trim(), txtSenderName.Text.Trim(), txtHost.Text.Trim(), txtPort.Text.Trim(), ChkisDeptApp.Checked,
                                    chkSkipProcess.Checked, chkIssueReceiveAtOnce.Checked, txtOUReportTextInvoiceMessage.Content == "" ? " " : txtOUReportTextInvoiceMessage.Content, txtOUReportTextChallanMessage.Content == "" ? " " : txtOUReportTextChallanMessage.Content,
                                    chkAllDeptInCheck.Checked, txtEmailID.Text.Trim(), txtPhoneNo.Text, ChkQRCodeAVailable.Checked, chkGeneratedCSIIndividually.Checked, chkCheckMTBTRedo.Checked, chkCheckFOBRate.Checked,
                                    chkAllowPastDateEntry.Checked, chkAllowFutureDateEntry.Checked, Convert.ToInt32(cmbDesignCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDesignCategory.SelectedValue),
                                    chkGlaze.Checked, chkRush.Checked, chkAmount.Checked,chkAllowCustomerChange.Checked,chkAutoProcessOut.Checked, chkUnknownReason.Checked,
                                    chkCommunicationInvolved.Checked,
                                    txtEmailIDAligners.Text.Trim(),
                                   txtPasswordAligners.Text.Trim(),
                                   txtSenderNameAligners.Text.Trim(),
                                   txtHostAligners.Text.Trim(),
                                   txtPortAligners.Text.Trim(),
                                   chkChargeMTBT.Checked,
                                   ChkIsEnableVirtualAccount.Checked,
                                   txtBankAccountNumber.Text.Trim());
                            }
                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                                    {
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBillingDetail);
                                    }
                                    else
                                    {
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    }

                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                    Set_Default_Value_In_Controls();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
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
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            if (hdfOrganizationUnitID.Value != "")
                            {
                                varError_Number = objWS_ProductionPlanning.PP_MSystemConfiguration_OU_Insert(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginLanguageID, Convert.ToInt32(cmbLocalTeethNoSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLocalTeethNoSystem.SelectedValue), txtBillingDetail.Text.Trim(), txtCustomerMessage.Text.Trim(), Convert.ToInt32(cmbDocument.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocument.SelectedValue),
                                    Convert.ToInt32(cmbAttribute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAttribute.SelectedValue), txtOUReportTextInvoiceMessage.Content == "" ? " " : txtOUReportTextInvoiceMessage.Content, txtOUReportTextChallanMessage.Content == "" ? " " : txtOUReportTextChallanMessage.Content, chkAllDeptInCheck.Checked,
                                    chkChargeMTBT.Checked,ChkIsEnableVirtualAccount.Checked, txtBankAccountNumber.Text.Trim());//, chkCheckFOBRate.Checked
                            }
                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {

                                Clear_Page_Control();
                                Record_Search();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();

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
                            }
                        }
                    }
                    catch
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {

        }
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //DataSet Sql_MyDataSet = new DataSet();
            //SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            //try
            //{
            //    if ((bool)ViewState["ScreenInEditMode"] == true)
            //    {
            //        SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MSystemConfiguration_OU_DataAdapter"];
            //        SQL_MyDataAdapter.Fill(Sql_MyDataSet);

            //        if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
            //        {
            //            Session["PP_MSystemConfiguration_OU_DataSet"] = Sql_MyDataSet;

            //            if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows.Count)
            //            {
            //                ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
            //            }
            //            Set_Control_Value_From_DataSet();
            //            Set_Operation_Button();                        

            //            lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSystemConfiguration_OU].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
            //        }
            //        else
            //        {
            //            Clear_Page_Control();
            //            Set_Operation_Button();
            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            //        }
            //    }
            //    else
            //    {
            //        Clear_Page_Control();
            //        Set_Operation_Button();
            //    }
            //}
            //catch
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());

            //}
            //finally
            //{
            //    Sql_MyDataSet = null;
            //    SQL_MyDataAdapter = null;
            //}

        }
        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {

        }
        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {

        }
        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {

        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }


        #region txtDepartmentCode_TextChanged

        protected void txtDepartmentCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepartmentCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfDepartmentID.Value = My_DataRow["ID"].ToString();
            txtDepartmentCode.Text = My_DataRow["Code"].ToString();
            txtDepartment.Text = My_DataRow["Description"].ToString();
            hdfProcessID.Value = "";
            txtProcessCode.Text = "";
            txtProcess.Text = "";

            if (hdfDepartmentID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
            }
            else
            {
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

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, txtProcessCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProcessCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", txtProcessCode.Text.Trim(), Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value), true);
                ViewState["ImageButtonClicked"] = false;
                hdfProcessID.Value = My_DataRow["ID"].ToString();
                txtProcessCode.Text = My_DataRow["Code"].ToString();
                txtProcess.Text = My_DataRow["Description"].ToString();

                if (hdfProcessID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
                }
            }
            else
            {
                ajxmngr.Alert("Please Select Department.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
        }

        protected void imgbtnProcessCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProcessCode_TextChanged(sender, e);
        }

        #endregion


        private void Set_Cookies()
        {
            try
            {
                if (Request.Browser.Cookies == true)
                {
                    // DEPARTMENT COOKIES
                    HttpCookie Is_Dept_Fixed = new HttpCookie(pconst_Is_Dept_Fixed);
                    Is_Dept_Fixed[pconst_Is_Dept_Fixed] = ChkIsDeptFix.Checked.ToString().Trim();
                    Is_Dept_Fixed.Expires = DateTime.MaxValue;
                    Response.Cookies.Add(Is_Dept_Fixed);

                    HttpCookie DeptID = new HttpCookie(pconst_DeptID);
                    DeptID[pconst_DeptID] = hdfDepartmentID.Value.Trim();
                    DeptID.Expires = DateTime.MaxValue;
                    Response.Cookies.Add(DeptID);

                    HttpCookie DeptCode = new HttpCookie(pconst_DeptCode);
                    DeptCode[pconst_DeptCode] = txtDepartmentCode.Text.Trim();
                    DeptCode.Expires = DateTime.MaxValue;
                    Response.Cookies.Add(DeptCode);

                    HttpCookie Dept = new HttpCookie(pconst_Dept);
                    Dept[pconst_Dept] = txtDepartment.Text.Trim();
                    Dept.Expires = DateTime.MaxValue;
                    Response.Cookies.Add(Dept);

                    //  PROCESS COOKIES
                    HttpCookie Is_Process_Fixed = new HttpCookie(pconst_Is_Process_Fixed);
                    Is_Process_Fixed[pconst_Is_Process_Fixed] = ChkIsProcessFix.Checked.ToString().Trim();
                    Is_Process_Fixed.Expires = DateTime.MaxValue;
                    Response.Cookies.Add(Is_Process_Fixed);

                    HttpCookie ProcessID = new HttpCookie(pconst_ProcessID);
                    ProcessID[pconst_ProcessID] = hdfProcessID.Value.Trim();
                    ProcessID.Expires = DateTime.MaxValue;
                    Response.Cookies.Add(ProcessID);

                    HttpCookie ProcessCode = new HttpCookie(pconst_ProcessCode);
                    ProcessCode[pconst_ProcessCode] = txtProcessCode.Text.Trim();
                    ProcessCode.Expires = DateTime.MaxValue;
                    Response.Cookies.Add(ProcessCode);

                    HttpCookie Process = new HttpCookie(pconst_Process);
                    Process[pconst_Process] = txtProcess.Text.Trim();
                    Process.Expires = DateTime.MaxValue;
                    Response.Cookies.Add(Process);

                    HttpCookie AutomaticProcessSecs = new HttpCookie(pconst_AutomaticProcessSecs);
                    AutomaticProcessSecs[pconst_AutomaticProcessSecs] = txtConfirmSecs.Text.Trim();
                    AutomaticProcessSecs.Expires = DateTime.MaxValue;
                    Response.Cookies.Add(AutomaticProcessSecs);

                    HttpCookie KeyBoard = new HttpCookie("KeyBoard");
                    KeyBoard["KeyBoard"] = chkKeyBoard.Checked.ToString();
                    KeyBoard.Expires = DateTime.MaxValue;
                    Response.Cookies.Add(KeyBoard);


                    // LOCATION

                    HttpCookie LOCID = new HttpCookie(pconst_LOCID);
                    //LOCID[pconst_LOCID] = hdfLocationID.Value.Trim();
                    LOCID[pconst_LOCID] = Convert.ToString(cmbLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLocation.SelectedValue);
                    LOCID.Expires = DateTime.MaxValue;
                    Response.Cookies.Add(LOCID);

                    HttpCookie LOCCode = new HttpCookie(pconst_LOCCode);
                    // LOCCode[pconst_LOCCode] = txtLocationCode.Text.Trim();
                    LOCCode[pconst_LOCCode] = cmbLocation.SelectedItem.Text;
                    LOCCode.Expires = DateTime.MaxValue;
                    Response.Cookies.Add(LOCCode);

                    HttpCookie LOC = new HttpCookie(pconst_LOC);
                    // LOC[pconst_LOC] = txtLocation.Text.Trim();
                    LOC[pconst_LOC] = cmbLocation.SelectedItem.Text;
                    LOC.Expires = DateTime.MaxValue;
                    Response.Cookies.Add(LOC);

                }
                else
                {
                    ajxmngr.Alert("Please enable your cookies in Internet option in Explorer.");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void Get_Cookies()
        {
            try
            {

                HttpCookie Is_Dept_Fixed = Request.Cookies[pconst_Is_Dept_Fixed];
                ChkIsDeptFix.Checked = (Is_Dept_Fixed == null ? false : Convert.ToBoolean(Is_Dept_Fixed[pconst_Is_Dept_Fixed]));

                HttpCookie DeptID = Request.Cookies[pconst_DeptID];
                hdfDepartmentID.Value = (DeptID == null ? "" : DeptID[pconst_DeptID].ToString());

                HttpCookie DeptCode = Request.Cookies[pconst_DeptCode];
                txtDepartmentCode.Text = (DeptCode == null ? "" : DeptCode[pconst_DeptCode].ToString());

                HttpCookie Dept = Request.Cookies[pconst_Dept];
                txtDepartment.Text = (Dept == null ? "" : Dept[pconst_Dept].ToString());


                HttpCookie Is_Process_Fixed = Request.Cookies[pconst_Is_Process_Fixed];
                ChkIsProcessFix.Checked = (Is_Process_Fixed == null ? false : Convert.ToBoolean(Is_Process_Fixed[pconst_Is_Process_Fixed]));

                HttpCookie ProcessID = Request.Cookies[pconst_ProcessID];
                hdfProcessID.Value = (ProcessID == null ? "" : ProcessID[pconst_ProcessID].ToString());

                HttpCookie ProcessCode = Request.Cookies[pconst_ProcessCode];
                txtProcessCode.Text = (DeptCode == null ? "" : ProcessCode[pconst_ProcessCode].ToString());

                HttpCookie Process = Request.Cookies[pconst_Process];
                txtProcess.Text = (Process == null ? "" : Process[pconst_Process].ToString());

                HttpCookie AutomaticProcessSecs = Request.Cookies[pconst_AutomaticProcessSecs];
                txtConfirmSecs.Text = (AutomaticProcessSecs == null ? "30" : AutomaticProcessSecs[pconst_AutomaticProcessSecs].ToString());

                HttpCookie KeyBoard = Request.Cookies["KeyBoard"];
                chkKeyBoard.Checked = KeyBoard == null ? false : Convert.ToBoolean(KeyBoard["KeyBoard"]);

                HttpCookie LocationID = Request.Cookies[pconst_LOCID];
                //hdfLocationID.Value = (LocationID == null ? "" : LocationID[pconst_LOCID].ToString());
                cmbLocation.SelectedValue = (LocationID == null ? "" : LocationID[pconst_LOCID].ToString());

                HttpCookie LOCCode = Request.Cookies[pconst_LOCCode];
                txtLocationCode.Text = (LOCCode == null ? "" : LOCCode[pconst_LOCCode].ToString());

                HttpCookie LOC = Request.Cookies[pconst_LOC];
                txtLocation.Text = (LOC == null ? "" : LOC[pconst_LOC].ToString());




            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void imgbtnLocation_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtLocationCode_TextChanged(sender, e);
        }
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

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLocationCode);
            }
        }

        protected void btnCoverLetter_Click(object sender, EventArgs e)
        {
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports1/Rpt_Cover_Letter.rpt"));

            if (objWS_ProductionPlanning.Show_RPT_Print_Cover_Letter(Session, this, myReportDocument,
                objLogin_Information.LoginCompanyID, objLogin_Information.LoginCompanyChartOfAccountID,
                   Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)
               ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCoverLetter);
                return;
            }
            objWS_ProductionPlanning.Dispose();
        }

        protected void txtEmailID_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Email_Validation_API(txtEmailID.Text.Trim(), objLogin_Information.MailBoxLayerApiKey) == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailID);
                ajxmngr.Alert("Please Enter Official Valid Email ID : " + txtEmailID.Text);
                txtEmailID.Text = "";
                return;
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewPassword);
            }
        }
        protected void txtNewEmailID_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Email_Validation_API(txtNewEmailID.Text.Trim(), objLogin_Information.MailBoxLayerApiKey) == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNewEmailID);
                ajxmngr.Alert("Please Enter Official Valid Email ID : " + txtNewEmailID.Text);
                txtNewEmailID.Text = "";
                return;
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailID);
            }

        }
        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataTable)ViewState["UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }

        protected void btnAttached_Click(object sender, EventArgs e)
        {


            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet ds_result = new DataSet();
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
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 4) != "JobEntry_Import")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xlsx")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "JobEntry_Import")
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
                    ds_result = new BL_Common.Form_Common_Method().PP_TJobEntry_Import(ViewState["strFileType"].ToString(), ViewState["strNewPath"].ToString(), objLogin_Information.LoginUserID);
                    
                    if (ds_result == null || ds_result.Tables[0].Rows.Count == 0)
                    {
                        ViewState["UploadErrorDetails"] = ds_result.Tables[0];
                        lnkbtnViewErrorDetails.Visible = false;
                        ViewState["Set_Edit_Delete_Column"] = true;
                        ajxmngr.Alert("Record(s) save successfully");
                    }
                    else
                    {
                        //ds_result.Tables[0].Rows.Clear();
                        ViewState["UploadErrorDetails"] = ds_result.Tables[0];
                        lnkbtnViewErrorDetails.Visible = true;
                        ajxmngr.Alert("Incorrect data found in file.");
                    }
                    //}
                    //else
                    //{
                    //    ds_result.Tables[0].Rows.Clear();
                    //    //SQL_MyDataSet_Detail_Information = ds_result;
                    //    ViewState["Detail_Original"] = ds_result.Copy();
                    //    //grdEmployeeInformation.DataSource = ds_result;
                    //    //grdEmployeeInformation.DataBind();

                    //    if (ds_result == null || ds_result.Tables[0].Rows.Count > 0)
                    //    {
                    //        ViewState["UploadErrorDetails"] = ds_result.Tables[0];
                    //        lnkbtnViewErrorDetails.Visible = true;
                    //        ajxmngr.Alert("Incorrect data found in file.");
                    //    }
                    //    else
                    //    {
                    //        ds_result.Tables[0].Rows.Clear();
                    //        ViewState["UploadErrorDetails"] = ds_result.Tables[0];
                    //        lnkbtnViewErrorDetails.Visible = false;
                    //        ajxmngr.Alert("No Records Found.");
                    //    }
                    //}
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
        }

        protected void btnProcess_Click(object sender, EventArgs e)
        {
            try
            {
                new BL_Common.Form_Common_Method().PP_TJobEntry_Process();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnProcess);
            }
         
            ajxmngr.Alert("Success");
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnProcess);
        }


        protected void btnExportPL_Click(object sender, EventArgs e)
        {
            
            DataSet DataSetCustomerPL = new DataSet();
            DataSetCustomerPL = new BL_Common.Form_Common_Method().GetCustomer_PL();

            if (DataSetCustomerPL != null)
            {
                for (int i = 0; i < DataSetCustomerPL.Tables[0].Rows.Count; i++)
                {
                        try
                        {
                            Export_PL(Convert.ToInt32(DataSetCustomerPL.Tables[0].Rows[i]["CustomerID"]),
                                DataSetCustomerPL.Tables[0].Rows[i]["CityName"].ToString(),
                                DataSetCustomerPL.Tables[0].Rows[i]["Code"].ToString());
                        }
                        catch (Exception ex)
                        {
                            ajxmngr.Alert(ex.Message);
                            return;
                        }
                    
                }
            }
        }
        private void Export_PL(int varCustomerID,string city,string Code)
        {
            DataSet serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerInvoice);
            string serverPhysicalFilePath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            string PhysicalFilePath = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
            {
                ReportDocument myReportDocument_PL = new ReportDocument();
                myReportDocument_PL = new ReportDocument();
                myReportDocument_PL.Load(Server.MapPath(@"~/Reports1/rpt_Customer_PriceList.rpt"));

                DataSet setupForOU = new DataSet();
                setupForOU = new BL_Common.Form_Common_Method().Customer_PL(myReportDocument_PL, varCustomerID);
                string varPriceList = "PriceList", serverPhysicalFolderPath = "";
                if (setupForOU.Tables[0].Rows.Count > 0)
                {

                    PhysicalFilePath = serverPhysicalFilePath + "/" + varPriceList + "/" + city + "_"+ Code + ".pdf";
                    serverPhysicalFolderPath = serverPhysicalFilePath + "/" + varPriceList;

                    if (File.Exists(PhysicalFilePath))
                        File.Delete(PhysicalFilePath);

                    if (!System.IO.Directory.Exists(serverPhysicalFolderPath))
                    {
                        System.IO.Directory.CreateDirectory(serverPhysicalFolderPath);
                    }
                    myReportDocument_PL.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, PhysicalFilePath);


                }
                myReportDocument_PL.Close();
                myReportDocument_PL.Dispose();
            }
        }

        protected void txtEmailIDAligners_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Email_Validation_API(txtEmailIDAligners.Text.Trim(), objLogin_Information.MailBoxLayerApiKey) == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailIDAligners);
                ajxmngr.Alert("Please Enter Official Valid Email ID : " + txtEmailIDAligners.Text);
                txtEmailIDAligners.Text = "";
                return;
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailIDAligners);
            }
        }
    }
}
