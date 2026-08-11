using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using Ionic.Zip;
using BL_Common;

namespace DentaSoft.Dashboard
{
    public partial class pg_CaseEntry_Dashboard_Local : System.Web.UI.Page
    {
        const string pconst_RTID = "RestorationTypeID";
        #region Varible_Declaration
        WS_DentaSoft.WS_Common objWS_Common;

        const string pconst_grdJobCaseformation_DownLoadedFiles = "DownLoadedFiles";
        const string pconst_grdJobCaseformation_UploadedFiles = "UploadedFiles";
        const string pconst_StatusID = "StatusID";


        #endregion

        protected void grdJobCaseformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdJobCaseformation.DataSource = (ViewState["PP_TJobsEntry_Detail_DataSet1"] as DataSet);
            }
        }

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                hdfCustomerOfficeID.Value = "";
                txtCustomerOfficeCode.Text = "";
                txtCustomerOffice.Text = "";

                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                txtDoctorCode.Text = "";
                cmbStatus.Text = "";
                cmbStatus.SelectedValue = "0";
                cmbRT.SelectedValue = "0";
                txtCaseNo.Text = "";
                txtPatient.Text = "";
                txtAltNo.Text = "";
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                }
                else
                {
                    cmbOrganizationUnit.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                    cmbOrganizationUnit.Enabled = false;
                }

                if (ViewState["PP_TJobsEntry_Detail_DataSet1"] != null)
                {
                    (ViewState["PP_TJobsEntry_Detail_DataSet1"] as DataSet).Tables[0].Rows.Clear();
                    lblRecordCount.Text = "No of Record(s) : " + 0;
                    grdJobCaseformation.Rebind();
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerOfficeCode, txtCustomerOfficeCode.ID, imgbtnCustomerOffice.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


                try
                {

                    dtpStartingDate.SelectedDate = DateTime.Now.AddDays(-30).Date;
                    dtpEndingDate.SelectedDate = DateTime.Now.Date;

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_CaseEntryDashboard_Local, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Page_PP_CaseEntry_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_Cad_Cam_Dashboard, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 2);

                    //if (objLogin_Information.LoginUserID != 1)
                    //{
                    //    btnAddToCookies.Visible = false;
                    //    //cmbStatus.Enabled = false;
                    //    HttpCookie StatusID = Request.Cookies[pconst_StatusID];
                    //    cmbStatus.SelectedValue = (StatusID == null ? "" : StatusID[pconst_StatusID].ToString());

                    //    if (cmbStatus.SelectedValue == "0")
                    //    {
                    //        ajxmngr.Alert("Please Ask Admin to Set Default Case Status.");
                    //        btnGetDetails.Visible = false;
                    //    }
                    //}
                    //else
                    {
                        cmbStatus.SelectedValue = "1000";
                    }

                    Set_Atribute_For_Search_Component_And_Link_Window();


                    if (Request.QueryString["Status"] != null)
                        cmbStatus.SelectedValue = Request.QueryString["Status"];

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                        0, objLogin_Information.LoginUserID, false, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProduteDesign, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Design, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

                    cmbProduteDesign.SelectedValue = "4";

                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                    {
                    }
                    else
                    {
                        cmbOrganizationUnit.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                        cmbOrganizationUnit.Enabled = false;
                    }
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRT, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_TRestorationType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_CaseEntryDashboard_Local, objLogin_Information.LoginRoleID);
                    cmbRT.Items.Insert(0, new RadComboBoxItem("All", "0"));
                    Get_Cookies();
                    btnGetDetails_Click(null, null);

                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void lnkbtnJobCartDetail_Click(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            LinkButton imgbtnviewCart = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnviewCart.NamingContainer;
            string varImpressionNo = "";
            // varImpressionNo = item["TransactionNumber"].Text;
            varImpressionNo = (item["TransactionNumber"].Controls[0] as TextBox).Text;
            ViewState["CustomerInformation_Edit_Row"] = true;
            try
            {

                ReportDocument myReportDocument = new ReportDocument();
                myReportDocument.Load(Server.MapPath(@"~/Reports/RPT_PP_TCaseEntry_Design.rpt"));
                if (objWS_ProductionPlanning.Show_RPT_PP_Design(Session, this, myReportDocument, varImpressionNo, (null as DataSet), 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    return;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            //Page page = HttpContext.Current.CurrentHandler as Page;
            //ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobCardPrint( '" + varJobEntryID + "','" + varReferenceID + "','" + varImpressionNo + "')", true);

        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet dt = new DataSet();
                List<BL_Common.PP_TCaseEntryDTO> PP_TCaseEntryDTOList = new BL_Common.Form_Common_Method().Get_CaseEntry_ForDesigning_Local(
                    new BL_Common.PP_TCaseEntryDTO()
                    {
                        CustomerID = Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value),
                        AlternateNumber = txtAltNo.Text.Trim(),
                        BranchID = Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? "0" : hdfCustomerOfficeID.Value),
                        Doctor = txtDoctorCode.Text.Trim(),
                        StatusID = Convert.ToInt32(cmbStatus.SelectedValue),
                        TransactionNumber = txtCaseNo.Text.Trim(),
                        Patient = txtPatient.Text.Trim(),
                        FromDate = Convert.ToDateTime(dtpStartingDate.SelectedDate),
                        ToDate = Convert.ToDateTime(dtpEndingDate.SelectedDate),
                        ProductID = 0,
                        NatureOfBusinessID = objLogin_Information.NatureOfBusinessID,
                        LoginUserID = objLogin_Information.LoginUserID,
                        LoginOrganizationUnitID = Convert.ToInt32(cmbOrganizationUnit.SelectedValue == "" ? "0" : cmbOrganizationUnit.SelectedValue),
                        RTID = Convert.ToInt32(cmbRT.SelectedValue == "" ? "0" : cmbRT.SelectedValue),
                        ServiceTypeID = Convert.ToInt32(cmbProduteDesign.SelectedValue == "" ? "0" : cmbProduteDesign.SelectedValue),
                        RoleID = objLogin_Information.LoginRoleID
                    }, out dt, 0, -1, 0); ;

                //if (Convert.ToInt32(cmbStatus.SelectedValue) == 1000)//Open
                //{
                //    grdJobCaseformation.Columns[pconst_grdJobCaseformation_ColIndex_DownloadTime].Visible = false;
                //    grdJobCaseformation.Columns[pconst_grdJobCaseformation_ColIndex_UploadedFiles].Visible = false;
                //    grdJobCaseformation.Columns[pconst_grdJobCaseformation_ColIndex_UploadTime].Visible = false;
                //    grdJobCaseformation.Columns[pconst_grdReceivingRowJob_ColIndex_TechName].Visible = false;
                //}
                //else if (Convert.ToInt32(cmbStatus.SelectedValue) == 1005)//InProcess
                //{
                //    grdJobCaseformation.Columns[pconst_grdJobCaseformation_ColIndex_DownloadTime].Visible = true;
                //    grdJobCaseformation.Columns[pconst_grdJobCaseformation_ColIndex_UploadedFiles].Visible = true;
                //    grdJobCaseformation.Columns[pconst_grdJobCaseformation_ColIndex_UploadTime].Visible = true;
                //    grdJobCaseformation.Columns[pconst_grdReceivingRowJob_ColIndex_TechName].Visible = true;

                //    grdJobCaseformation.Columns[pconst_grdJobCaseformation_ColIndex_UploadTime].Visible = false;
                //}
                //else if (Convert.ToInt32(cmbStatus.SelectedValue) == 1006 || Convert.ToInt32(cmbStatus.SelectedValue) == 0)// 1006 = Completed and 0 = All
                //{
                //    grdJobCaseformation.Columns[pconst_grdJobCaseformation_ColIndex_DownloadTime].Visible = true;
                //    grdJobCaseformation.Columns[pconst_grdJobCaseformation_ColIndex_UploadedFiles].Visible = true;
                //    grdJobCaseformation.Columns[pconst_grdJobCaseformation_ColIndex_UploadTime].Visible = true;
                //    grdJobCaseformation.Columns[pconst_grdReceivingRowJob_ColIndex_TechName].Visible = true;

                //    grdJobCaseformation.Columns[pconst_grdJobCaseformation_ColIndex_UploadTime].Visible = true;
                //}

                ViewState["CustomerInformation_Edit_Row"] = true;
                ViewState["PP_TJobsEntry_Detail_DataSet"] = PP_TCaseEntryDTOList;
                ViewState["PP_TJobsEntry_Detail_DataSet1"] = dt;
                int ResultCount = dt.Tables[0].DefaultView.ToTable(true, "TransactionNumber").Rows.Count;
                lblRecordCount.Visible = true;
                lblRecordCount.Text = "No of Record(s) : " + ResultCount;

                //bool PlayFile = false;
                DataTable dt1 = new DataTable();
                DataView dv = new DataView((ViewState["PP_TJobsEntry_Detail_DataSet1"] as DataSet).Tables[0], "IsAudioPlayed=False and StatusID=1000", "", DataViewRowState.OriginalRows);
                dt1 = dv.ToTable();
                if (dt1.Rows.Count > 0)
                {
                    for (int i = 0; i < dt1.Rows.Count; i++)
                    {
                        int varError_Number = 0;
                        varError_Number = new BL_Common.Form_Common_Method().PP_TCaseEntry_Update_Status(
                        1000,
                        dt1.Rows[i]["TransactionNumber"].ToString(),
                        3,
                        Convert.ToInt32(objLogin_Information.LoginUserID)
                        );
                    }
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Play", "enableAutoplay();", true);
                }

                grdJobCaseformation.DataSource = (ViewState["PP_TJobsEntry_Detail_DataSet1"]);
                grdJobCaseformation.DataBind();

                if (PP_TCaseEntryDTOList.Count == 0)
                {
                    ajxmngr.Alert("No Records Found .!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }





        protected void lnkbtnviewDetail_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varJobEntryID, varJobEntryReferenceID;
            string varImpressionNo = "";
            varJobEntryID = Convert.ToInt32(item["JobEntryID"].Text);
            varImpressionNo = item["ImpressionNo"].Text;
            varJobEntryReferenceID = Convert.ToInt32(item["ReferenceID"].Text);

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobEntry_RX(" + varJobEntryID + ",'" + varJobEntryReferenceID + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketAnalyzer) + ",'" + varImpressionNo + "')", true);

        }

        protected void lnkbtnVerify_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                LinkButton imgbtnverify = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnverify.NamingContainer;
                string varImpressionNo = "";
                varImpressionNo = item["ImpressionNo"].Text;
                int varVerifyById = objLogin_Information.LoginUserID;
                int returnVal = objWS_ProductionPlanning.Insert_PP_TJobEntry_Verification(varImpressionNo, varVerifyById);
                if (returnVal == 0)
                {
                    btnGetDetails_Click(null, EventArgs.Empty);
                }

            }
            catch { }
        }

        protected void lnkbtnviewJobDetail_Click(object sender, EventArgs e)
        {
            LinkButton lnkbtnviewJobDetail = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)lnkbtnviewJobDetail.NamingContainer;
            string varImpressionNo = "";
            varImpressionNo = item["ImpressionNo"].Text;

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobEntry_DetailWindow('" + varImpressionNo + "')", true);

        }

        protected void lnkbtnJobEntryNo_Click(object sender, EventArgs e)
        {
            LinkButton lnkbtnJobEntryNo = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)lnkbtnJobEntryNo.NamingContainer;

            string varImpressionNo = "";
            //varImpressionNo = item["JobEntryNo"].Text;
            varImpressionNo = lnkbtnJobEntryNo.Text;
            string CaseEntryNo = (item["TransactionNumber"].Controls[0] as TextBox).Text;
            string OrganizationUnitCode = (item["OrganizationUnitCode"].Controls[0] as TextBox).Text;

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobEntry_DetailWindow('" + varImpressionNo + "','" + CaseEntryNo + "','" + OrganizationUnitCode + "')", true);
        }

        protected void grdJobCaseformation_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdJobCaseformation.Rebind();
            ViewState["CustomerInformation_Edit_Row"] = true;
        }

        protected void grdJobCaseformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdJobCaseformation_ToggleSelectedState(object sender, EventArgs e)
        {
        }
        //New Added Code
        protected void grdJobCaseformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["CustomerInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdJobCaseformation.Items.Count; i++)
                {
                    grdJobCaseformation.Items[i].Edit = true;

                }
                ViewState["CustomerInformation_Edit_Row"] = false;
                grdJobCaseformation.Rebind();

            }
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                  (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0);

            //Clear_Page_Control();

            ViewState["ImageButtonClicked"] = false;
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDescription.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else
            {
                hdfCustomerOfficeID.Value = "";
                txtCustomerOffice.Text = "";
                txtCustomerOfficeCode.Text = "";
                txtDoctorCode.Text = "";

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
            }
        }

        protected void txtCustomerOfficeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerOfficeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerOfficeCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", txtCustomerOfficeCode.Text.Trim(), 0, false, 0, true);
            ViewState["ImageButtonClicked"] = false;
            hdfCustomerOfficeID.Value = My_DataRow["ID"].ToString();
            txtCustomerOfficeCode.Text = My_DataRow["Code"].ToString();
            txtCustomerOffice.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
            }

        }

        protected void imgbtnCustomerOffice_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerOfficeCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobEntryRegister);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                //break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent.Length > 2)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                            {

                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {

                                            if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                            {

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(txtCustomerCode);
                                                varControlArrayList.Add(txtCustomerDescription);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null); // PRODUCT
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);

                                                if (hdfCustomerID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                }
                                            }


                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                        {

                                            if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(txtCustomerCode);
                                                varControlArrayList.Add(txtCustomerDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (hdfCustomerID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                }
                                            }

                                        }
                                        break;



                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCustomerOfficeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerOfficeID);
                                                varControlArrayList.Add(txtCustomerOfficeCode);
                                                varControlArrayList.Add(txtCustomerOffice);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfCustomerOfficeID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                                                }
                                            }
                                        }
                                        break;

                                }

                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

        protected void lnkbtnUploadFiles_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            Page page = HttpContext.Current.CurrentHandler as Page;

            List<BL_Common.PP_TCaseEntryDTO> result = ViewState["PP_TJobsEntry_Detail_DataSet"] as List<BL_Common.PP_TCaseEntryDTO>;

            if (result[item.ItemIndex].StatusID == 1000)
            {
                ajxmngr.Alert("Please downlaod files first!");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                return;
            }
            if (result[item.ItemIndex].StatusID == 1006)
            {
                ajxmngr.Alert("Files already Uploaded.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                return;
            }

            string varTransactionNumber = result[item.ItemIndex].TransactionNumber;
            int varStatusID = result[item.ItemIndex].StatusID;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CaseEntry_Dashboard_UploadDocuments('" + varTransactionNumber + "','" + varStatusID + "')", true);
        }


        private int GetColumnIndexByNameUnits(RadGrid grid, string name)
        {
            try
            {
                foreach (GridColumn Gcol in grid.Columns)
                {
                    if (Gcol.HeaderText.ToLower().Trim() == name.ToLower().Trim())
                    {
                        return grid.Columns.IndexOf(Gcol);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return -1;
        }

        protected void btnAddToCookies_Click(object sender, EventArgs e)
        {
            if (cmbStatus.SelectedValue == "0")
            {
                ajxmngr.Alert("Please Select one Status.");
                return;
            }

            HttpCookie StatusID = new HttpCookie(pconst_StatusID);
            StatusID[pconst_StatusID] = cmbStatus.SelectedValue.Trim();
            StatusID.Expires = DateTime.MaxValue;
            Response.Cookies.Add(StatusID);
            ajxmngr.Alert("Status Fixed.");
        }

        protected void lnkbtnDownloadFiles_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            List<BL_Common.PP_TCaseEntryDTO> result = ViewState["PP_TJobsEntry_Detail_DataSet"] as List<BL_Common.PP_TCaseEntryDTO>;

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_Common = new WS_DentaSoft.WS_Common();
                int varError_Number = 0;
                DataSet serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerDesignDocuments);
                ExporttoDisk_Bulk(result[item.ItemIndex].TransactionNumber, null, serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString());

                //if (result[item.ItemIndex].StatusID == 1005 || result[item.ItemIndex].StatusID == 1006)
                //{
                //    ajxmngr.Alert("Files already downloaded.");
                //    return;
                //}

                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().SearchDocumentFiles(result[item.ItemIndex].TransactionNumber, (int)BL_Common.Common.Enum_FolderID.CustomerDesignDocuments);
                ViewState["PP_TJobsEntry_Files_DataSet"] = SQL_MyDataSet_Detail_Information;
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {

                    //For Updating Status
                    if (result[item.ItemIndex].StatusID == 1000 || result[item.ItemIndex].StatusID == 1013)
                    {
                        if (result[item.ItemIndex].StatusID == 1000)
                        {
                            varError_Number = new BL_Common.Form_Common_Method().PP_TCaseEntry_Update_Status(
                                              result[item.ItemIndex].StatusID,
                                              result[item.ItemIndex].TransactionNumber,
                                              0,
                                              Convert.ToInt32(objLogin_Information.LoginUserID)
                                          );

                            //if (varError_Number == 0)
                            //{
                            //    //************For Email******************************                      

                            //    Guid emailAttachmentID = Guid.Empty;

                            //    string EmailBody = "Dear " + result[item.ItemIndex].PortalUser + ",</br></br>" +
                            //    "Thank you for Uploading your case with Laxmi Dental. We have received the files and are currently under process.</br></br>" +
                            //    "Kindly review the list below to confirm all your files:</br></br>" +
                            //    "Case # " + result[item.ItemIndex].TransactionNumber + "</br>" +
                            //    "Patient Name: " + result[item.ItemIndex].Patient + "</br>" +
                            //    "Date Time: " + result[item.ItemIndex].TransactionDate.ToShortDateString() + "</br>" +
                            //    // "Comment: " + result[item.ItemIndex].Instructions + "</br></br>" +
                            //    "Please log in to your account for case tracking.</br></br>" +
                            //    "Click at: <a href='http://designportal.laxmidental.com' 'target=_blank' >designportal.laxmidental.com</a></br></br>" +
                            //    "Should you have any questions, please feel free to contact us.</br></br>" +
                            //    "Thank you,</br>" +
                            //    "Laxmi Dental Lab USA" + "</br>" +
                            //    "Design Team" + "</br>" +
                            //    "Phone – 1.855.Go.Laxmi" + "</br>" +
                            //    "www.laxmidentalusa.com</br></br>" +
                            //    "<b>This is just notification message please do not reply.</b>";

                            //    BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();
                            //    objEmailTransactionDTO.EmailAttachmentsID = emailAttachmentID;
                            //    objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
                            //    objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
                            //    objEmailTransactionDTO.EmailCC = result[item.ItemIndex].EmailID;
                            //    objEmailTransactionDTO.EmailBcc = "";
                            //    objEmailTransactionDTO.Subject = "Design File(s) Downloaded for Patient: " + result[item.ItemIndex].Patient + ", Doctor: " + result[item.ItemIndex].Doctor + " and Ref. No.: " + result[item.ItemIndex].AlternateNumber + ".";
                            //    objEmailTransactionDTO.MessageText = EmailBody;
                            //    objEmailTransactionDTO.ScheduledOn = objLogin_Information.ServerDate;
                            //    objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                            //    objEmailTransactionDTO.Status = 0;//0:Not Sent; 1: Sent
                            //    objEmailTransactionDTO.EmailTypeID = 8; // Design Portal File Download
                            //    objEmailTransactionDTO.SituationCode = 3152;
                            //    objEmailTransactionDTO.OrganisationUnitID = objLogin_Information.LoginOrganizationUnitID;
                            //    objEmailTransactionDTO.SituationDescription = "Design File Download";
                            //    objEmailTransactionDTO.TransactionNumber = result[item.ItemIndex].TransactionNumber;
                            //    objEmailTransactionDTO.CustomerID = result[item.ItemIndex].CustomerID;
                            //    objEmailTransactionDTO.BranchID = result[item.ItemIndex].BranchID;
                            //    objEmailTransactionDTO.JobEntryNo = result[item.ItemIndex].TransactionNumber;
                            //    objEmailTransactionDTO.DoctorID = 0;

                            //    BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO, null);
                            //}

                            //Sudhir
                            string TransactionNumber = (item["TransactionNumber"].Controls[0] as TextBox).Text;
                            BL_Common.Form_Common_Method.CaseEntry_ActivityLog(TransactionNumber, objLogin_Information.LoginUserID);
                        }
                        ajxmngr.Alert("Files Downloaded Successfully");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                        btnGetDetails_Click(null, null);
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetails.ID, false);
                        {
                            using (ZipFile zip = new ZipFile())
                            {
                                zip.AlternateEncodingUsage = ZipOption.AsNecessary;
                                //zip.AddDirectoryByName("Files");
                                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                                {
                                    //string filePath = (row.FindControl("lblFilePath") as Label).Text;
                                    string filename = (ViewState["PP_TJobsEntry_Files_DataSet"] as DataSet).Tables[0].Rows[i]["FileName"].ToString() + "." + (ViewState["PP_TJobsEntry_Files_DataSet"] as DataSet).Tables[0].Rows[i]["FileType"].ToString();
                                    string filepath = (ViewState["PP_TJobsEntry_Files_DataSet"] as DataSet).Tables[0].Rows[i]["PhysicalFilePath"].ToString() + filename;
                                    if (File.Exists(filepath))
                                    {
                                        zip.AddFile(filepath, "Files").FileName = result[item.ItemIndex].TransactionNumber + "_" + (i + 1).ToString() + "." + (ViewState["PP_TJobsEntry_Files_DataSet"] as DataSet).Tables[0].Rows[i]["FileType"].ToString();
                                    }
                                }

                                //Vikash added this code
                                if (zip.Count > 0)
                                {
                                    string zipName = result[item.ItemIndex].TransactionNumber + ".zip";
                                    Response.Clear();
                                    Response.BufferOutput = false;
                                    Response.ContentType = "application/zip";
                                    Response.AddHeader("content-disposition", "attachment; filename=" + zipName);
                                    zip.Save(Response.OutputStream);
                                    Response.End();
                                }
                                //Vikash ends here                          
                            }
                        }
                    }
                    else
                    {
                        ajxmngr.Alert("Files already Downloaded");
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetails.ID, false);
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnGetDetails.ID, false);
                    ajxmngr.Alert("No Files for Download .. !");
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        void viewPage(string FilePath, string filetype)
        {
            FileInfo myfile = new FileInfo(FilePath);
            if (myfile.Exists)
            {
                Response.ClearContent();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", myfile.Name));
                // Add the file size into the response header
                Response.AddHeader("Content-Length", myfile.Length.ToString());
                // Set the ContentType
                Response.ContentType = ReturnExtension(myfile.Extension.ToLower());
                // Write the file into the response (TransmitFile is for ASP.NET 2.0. In ASP.NET 1.1 you have to use WriteFile instead)
                Response.TransmitFile(myfile.FullName);
            }
            //else
            //{
            //    ajxmngr.Alert("File not available to download.");
            //}
        }

        private string ReturnExtension(string fileExtension)
        {
            switch (fileExtension)
            {
                case ".htm":
                case ".html":
                case ".log":
                    return "text/HTML";
                case ".txt":
                    return "text/plain";
                case ".doc":
                    return "application/ms-word";
                case ".tiff":
                case ".tif":
                    return "image/tiff";
                case ".asf":
                    return "video/x-ms-asf";
                case ".avi":
                    return "video/avi";
                case ".zip":
                    return "application/zip";
                case ".xls":
                case ".csv":
                    return "application/vnd.ms-excel";
                case ".gif":
                    return "image/gif";
                case ".jpg":
                case "jpeg":
                    return "image/jpeg";
                case ".bmp":
                    return "image/bmp";
                case ".wav":
                    return "audio/wav";
                case ".mp3":
                    return "audio/mpeg3";
                case ".mpg":
                case "mpeg":
                    return "video/mpeg";
                case ".rtf":
                    return "application/rtf";
                case ".asp":
                    return "text/asp";
                case ".pdf":
                    return "application/pdf";
                case ".fdf":
                    return "application/vnd.fdf";
                case ".ppt":
                    return "application/mspowerpoint";
                case ".dwg":
                    return "image/vnd.dwg";
                case ".msg":
                    return "application/msoutlook";
                case ".xml":
                case ".sdxl":
                    return "application/xml";
                case ".xdp":
                    return "application/vnd.adobe.xdp+xml";
                default:
                    return "application/octet-stream";
            }
        }

        private byte[] GetBytesFromImage(string Path)
        {
            byte[] photo = { 1, 2, 3 };
            FileInfo myfile = new FileInfo(Path);
            if (myfile.Exists)
            {
                photo = File.ReadAllBytes(Path);
                return photo;
            }
            return photo;
        }

        protected void grdJobCaseformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            // {
            //GridEditableItem item = (GridEditableItem)e.Item;
            //(item["TransactionNumber"].Controls[0] as TextBox).ReadOnly = true;
            //(item["TransactionNumber"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            //int i = item.ItemIndex;
            //if ((ViewState["PP_TJobsEntry_Detail_DataSet1"] as DataSet).Tables[0].Rows[i]["Status"].ToString() == "Cancelled")
            //{
            //    item["DownLoadedFiles"].FindControl("lnkbtnDownloadFiles").Visible = false;
            //    item["DownLoadedFiles"].FindControl("shwDownloadFiles").Visible = true;

            //    item["UploadedFiles"].FindControl("lnkbtnUploadFiles").Visible = false;
            //    item["UploadedFiles"].FindControl("shwUploadFiles").Visible = true;
            //}
            //else
            //{
            //    item["DownLoadedFiles"].FindControl("lnkbtnDownloadFiles").Visible = true;
            //    item["DownLoadedFiles"].FindControl("shwDownloadFiles").Visible = false;

            //    item["UploadedFiles"].FindControl("lnkbtnUploadFiles").Visible = true;
            //    item["UploadedFiles"].FindControl("shwUploadFiles").Visible = false;
            //}
            //if ((ViewState["PP_TJobsEntry_Detail_DataSet1"] as DataSet).Tables[0].Rows[i]["InHouseMiling"].ToString() != "")
            //{
            //    item["UploadedFiles"].FindControl("lnkbtnUploadFiles").Visible = false;
            //    item["UploadedFiles"].FindControl("shwUploadFiles").Visible = false;
            //}

            // }
        }
        //protected void dsInHouseMiling_Init(object sender, EventArgs e)
        //{
        //    BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsInHouseMiling, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_softwarecomponent);
        //}

        private void ExporttoDisk_Bulk(string varImpressionNo, ReportDocument myReportDocument, string serverPhysicalFilePath)
        {
            try
            {
                int varError_Number = 0;

                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                string FolderPath = string.Empty;
                string Directory = string.Empty;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                string AzurePath = "";

                FolderPath = "~/Reports/Statements/" + System.DateTime.Now.Date.ToString("yyyy") + "/" + System.DateTime.Now.Date.ToString("MMMM") + "/" + varImpressionNo.ToString().ToUpper() + ".PDF";
                Directory = "~/Reports/Statements/" + System.DateTime.Now.Date.ToString("yyyy") + "/" + System.DateTime.Now.Date.ToString("MMMM");
                AzurePath = objLogin_Information.LoginOULegacyCode;

                string varServerFolderPath = string.Empty;
                string varServerDirectory = string.Empty;
                string varVirtualFolderPath = string.Empty;

                varServerFolderPath = FolderPath.Replace("~/Reports/Statements/", serverPhysicalFilePath);
                varServerDirectory = Directory.Replace("~/Reports/Statements/", serverPhysicalFilePath);

                if (!File.Exists(varServerFolderPath))
                {
                    Document_FilesDTO documentFilesDTO = new Document_FilesDTO();

                    myReportDocument = new ReportDocument();
                    myReportDocument.Load(Server.MapPath(@"~/Reports/RPT_PP_TCaseEntry_Design.rpt"));

                    objWS_ProductionPlanning.Show_RPT_PP_Design(Session, this, myReportDocument, varImpressionNo, (null as DataSet), 1);
                    myReportDocument.Refresh();

                    string varPassword = Guid.NewGuid().ToString();// System.Web.Security.Membership.GeneratePassword(6, 3);                                    

                    //if (File.Exists(varServerFolderPath))
                    //    File.Delete(varServerFolderPath);

                    if (!System.IO.Directory.Exists(varServerDirectory))
                    {
                        System.IO.Directory.CreateDirectory(varServerDirectory);
                    }

                    myReportDocument.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, varServerFolderPath);


                    documentFilesDTO.DocumentID = 0;
                    documentFilesDTO.VersionNumber = 1;
                    documentFilesDTO.RelatedVersionID = 1;
                    documentFilesDTO.RelatedVersionNumber = 1;
                    documentFilesDTO.FolderId = (int)BL_Common.Common.Enum_FolderID.CustomerDesignDocuments;
                    documentFilesDTO.StatusID = 1;
                    documentFilesDTO.Description = null;
                    documentFilesDTO.FileName = varImpressionNo.ToString().ToUpper();
                    documentFilesDTO.VirtualFilePath = null;
                    documentFilesDTO.PhysicalFilePath = varServerDirectory + "/";
                    documentFilesDTO.CreatedBy = objLogin_Information.LoginUser;
                    documentFilesDTO.CreatedOn = objLogin_Information.ServerDate;
                    documentFilesDTO.LastUpdatedBy = objLogin_Information.LoginUser;
                    documentFilesDTO.LastUpdatedOn = DateTime.Now;
                    documentFilesDTO.IsDeleted = false;
                    documentFilesDTO.PublishOn = DateTime.Now;
                    documentFilesDTO.ExpirationOn = DateTime.Now;
                    documentFilesDTO.FileSize = "";
                    documentFilesDTO.FileType = "PDF";
                    documentFilesDTO.UploadedFileName = varImpressionNo.ToString().ToUpper();
                    documentFilesDTO.TransactionNumber = varImpressionNo.ToString().ToUpper();
                    Guid emailAttachmentID = Guid.Empty;
                    documentFilesDTO.EmailAttachmentsID = emailAttachmentID;
                    new BL_Common.Form_Common_Method().SaveDocumentFiles(documentFilesDTO);

                    myReportDocument.Close();
                    myReportDocument.Dispose();
                }
                objWS_ProductionPlanning.Dispose();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void btnsetRT_Click(object sender, EventArgs e)
        {
            Set_Cookies();
        }

        private void Set_Cookies()
        {
            try
            {
                #region Job Entry Location

                HttpCookie RTID = new HttpCookie(pconst_RTID);
                RTID[pconst_RTID] = Convert.ToString(cmbRT.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRT.SelectedValue);
                RTID.Expires = DateTime.MaxValue;
                Response.Cookies.Add(RTID);
                ajxmngr.Alert("Setup Done.!");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnsetRT);
                #endregion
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
                HttpCookie RTID = Request.Cookies[pconst_RTID];
                cmbRT.SelectedValue = (RTID == null ? "0" : RTID[pconst_RTID].ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
