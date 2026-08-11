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
using System.Text.RegularExpressions;
using System.IO;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_Verify_Job_Cart : System.Web.UI.Page
    {

        #region Varible_Declaration

        const byte pconstDataSet_Table_Customer = 0;
        const byte pconstDataSet_Table_Customer_Detail = 0;

        //WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        //int pvarDataSet_RowCounter;

        const string pconst_grdJobCartInformation_Select = "Select";
        const int pconst_grdJobCartInformation_ColIndex_Select = 0;

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["Page_PP_VerifyJobCart_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["Page_PP_VerifyJobCart_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                //cvFromToDate.ErrorMessage = (ViewState["Page_PP_VerifyJobCart_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbJobtype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.JobEntry_Type, false, true);
        }

        #endregion



        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TJobsEntry_Detail_DataSet"];

                for (int i = 0; i < grdJobCartInformation.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Customer_Detail].Rows[i][pconst_grdJobCartInformation_ColIndex_Select] = (grdJobCartInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                Session["PP_TJobsEntry_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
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



        protected void grdJobCartInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdJobCartInformation.DataSource = (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0];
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

                hdfRefCustomerID.Value = "";
                txtRefCustomerCode.Text = "";
                txtRefCustomer.Text = "";
                txtDoctorCode.Text = "";

                cmbCity.SelectedIndex = 0;
                cmbStation.SelectedIndex = 0;
                cmbState.SelectedIndex = 0;
                cmbArea.SelectedIndex = 0;

                if (Session["PP_TJobsEntry_Detail_DataSet"] != null)
                {
                    (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    grdJobCartInformation.Rebind();
                }
                dv.Visible = false;
                dtpEntryDate.SelectedDate = null;
                chkUpdateEntryDate.Checked = false;
                cmbJobtype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                ViewState["SituationID"] = 1;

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
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, txtCustomerAreaCode, txtCustomerAreaCode.ID, imgbtnCustomerAreaCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganization.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerOfficeCode, txtCustomerOfficeCode.ID, imgbtnCustomerOffice.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtIncomingCourierCode, txtIncomingCourierCode.ID, imgbtnIncomingCourierCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtRefCustomerCode, txtRefCustomerCode.ID, imgbtnRefCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtDoctorCode, txtDoctorCode.ID, imgbtnDoctorCode.ID, "", 0, "");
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

                    dtpStartingDate.SelectedDate = DateTime.Now.AddDays(-7).Date;
                    dtpEndingDate.SelectedDate = DateTime.Now.Date;
                    //for Page Load Warning Message
                    //string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();
                    //if (LiveUrl != "")
                    //{
                    //    HyperLiveUrl.Text = LiveUrl;
                    //    HyperLiveUrl.NavigateUrl = LiveUrl;
                    //    tltpPageLoadMessage.Show();
                    //}

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobEntryRegister, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Page_PP_VerifyJobCart_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["SituationID"] = 1;
                    Fill_Combo();
                    Set_Operation_Button();
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbState, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 0);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbArea, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

                    //if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    //{
                    //    txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                    //    txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                    //    hdfOrganizationUnit.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                    //    txtOrganizationUnitCode.ReadOnly = true;

                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    //}
                    //else
                    //{
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    //}
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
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
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            LinkButton imgbtnviewCart = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnviewCart.NamingContainer;
            string varImpressionNo = "";
            varImpressionNo = item["ImpressionNo"].Text;
            int varJobEntryID = Convert.ToInt32(item["JobEntryID"].Text);
            int varReferenceID = Convert.ToInt32(item["ReferenceID"].Text);
            Page page = HttpContext.Current.CurrentHandler as Page;
            //  ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobCardPrint('" + varImpressionNo + "')", true);
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobCardPrint( '" + varJobEntryID + "','" + varReferenceID + "','" + varImpressionNo + "')", true);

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

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //if (!string.IsNullOrEmpty(hdfCustomerID.Value))
                //{
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                //grdJobCartInformation.AutoGenerateColumns = true;
                DataSet ds = new DataSet();
                ds = objWS_ProductionPlanning.Show_PP_Verify_JobCart(Session, this.Page, Convert.ToInt16(hdfSoftwareSubComponentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSoftwareSubComponentID.Value),
                 objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfRefCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefCustomerID.Value),
                 Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? "0" : hdfCustomerOfficeID.Value),
                 Convert.ToInt32(hdfDoctorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctorID.Value),
                 Convert.ToDateTime(dtpStartingDate.SelectedDate),
                 Convert.ToDateTime(dtpEndingDate.SelectedDate),
                 objLogin_Information.LoginOrganizationUnitID,
                 objLogin_Information.LoginReferenceID,
                 Convert.ToInt16(cmbJobtype.SelectedValue),
                 Convert.ToInt16(cmbVerifyStatus.SelectedValue),
                 Convert.ToInt32(cmbState.SelectedValue == "0" ? "0" : cmbState.SelectedValue),
                 Convert.ToInt32(cmbCity.SelectedValue == "" ? "0" : cmbCity.SelectedValue),
                Convert.ToInt32(cmbStation.SelectedValue == "" ? "0" : cmbStation.SelectedValue),
                0);
                Session["PP_TJobsEntry_Detail_DataSet"] = ds;
                grdJobCartInformation.DataSource = Session["PP_TJobsEntry_Detail_DataSet"];
                grdJobCartInformation.DataBind();
                //}
                //else
                //{
                //    ajxmngr.Alert("Please Provide Customer");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                //}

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
            // ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobEntry_RXImageWindow(" + varJobEntryID + ",'" + varJobEntryReferenceID + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TExploreJobs) + ")", true);
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobEntry_RX(" + varJobEntryID + ",'" + varJobEntryReferenceID + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketAnalyzer) + ",'" + varImpressionNo + "')", true);

        }
        protected void lnkbtnViewOtherDocs_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            int varJobEntryID, varJobEntryReferenceID;
            string varImpressionNo = "";
            varJobEntryID = Convert.ToInt32(item["JobEntryID"].Text);
            varImpressionNo = item["ImpressionNo"].Text;
            varJobEntryReferenceID = Convert.ToInt32(item["ReferenceID"].Text);
            imgbtnview.Attributes.Add("OnClick", "Open_ScanDocument('" + varImpressionNo + "','" + false + "','')");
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
            catch
            {
            }
        }

        protected void lnkbtnviewJobDetail_Click(object sender, EventArgs e)
        {
            LinkButton lnkbtnviewJobDetail = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)lnkbtnviewJobDetail.NamingContainer;
            string varImpressionNo = "";
            varImpressionNo = item["ImpressionNo"].Text;

            Page page = HttpContext.Current.CurrentHandler as Page;
            // ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobEntry_RXImageWindow(" + varJobEntryID + ",'" + varJobEntryReferenceID + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TExploreJobs) + ")", true);
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobEntry_DetailWindow('" + varImpressionNo + "')", true);

        }

        #region Grid Events

        private void SetSelectColumn()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["PP_TJobsEntry_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdJobCartInformation.MasterTableView.Items.Count; i++)
            {
                (grdJobCartInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJobCartInformation_ColIndex_Select]);
            }
        }

        protected void grdJobCartInformation_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet();
            grdJobCartInformation.Rebind();
            ViewState["CustomerInformation_Edit_Row"] = true;
        }

        protected void grdJobCartInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdJobCartInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            try
            {
                if ((sender as CheckBox).Checked)
                {
                    if (Session["PP_TJobsEntry_Detail_DataSet"] != null)
                    {
                        foreach (DataRow row in (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Rows)
                        {
                            row[pconst_grdJobCartInformation_Select] = true;
                        }

                    }
                    foreach (GridDataItem dataItem in grdJobCartInformation.MasterTableView.Items)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
                else
                {
                    if (Session["PP_TJobsEntry_Detail_DataSet"] != null)
                    {
                        foreach (DataRow row in (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Rows)
                        {
                            row[pconst_grdJobCartInformation_Select] = false;
                        }
                    }

                    foreach (GridDataItem dataItem in grdJobCartInformation.MasterTableView.Items)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        //New Added Code
        protected void grdJobCartInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["CustomerInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdJobCartInformation.Items.Count; i++)
                {
                    grdJobCartInformation.Items[i].Edit = true;
                }
                grdJobCartInformation.Rebind();
                SetSelectColumn();
                ViewState["CustomerInformation_Edit_Row"] = false;
            }
        }

        #endregion


        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, objLogin_Information.LoginOrganizationUnitCode, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), objLogin_Information.LoginOrganizationUnitCode, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginOrganizationUnitCode);
            ViewState["ImageButtonClicked"] = false;


            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            // Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                  (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0
                  );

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
                hdfRefCustomerID.Value = "";
                txtRefCustomerCode.Text = "";
                txtRefCustomer.Text = "";
                hdfCustomerOfficeID.Value = "";
                txtCustomerOffice.Text = "";
                txtCustomerOfficeCode.Text = "";
                hdfDoctorID.Value = "";
                txtDoctorCode.Text = "";

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefCustomerCode);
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

        protected void cmbState_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbCity.SelectedValue = "0";
            cmbCity.Text = "";
            cmbCity.Items.Clear();
            cmbStation.Items.Clear();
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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }


        protected void cmbCity_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbStation.SelectedValue = "0";
            cmbStation.Text = "";
            cmbStation.Items.Clear();
            if (cmbCity.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStation, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbCity.SelectedValue, 2);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStation);
            }
            else
            {
                cmbCity.SelectedValue = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCity);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }



        protected void imgbtnRefCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefCustomerCode_TextChanged(sender, e);
        }

        protected void txtRefCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfCustomerID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtRefCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtRefCustomerCode.Text.Trim(), false, true, true, 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));

                hdfRefCustomerID.Value = My_DataRow["ID"].ToString();
                txtRefCustomerCode.Text = My_DataRow["Code"].ToString();
                txtRefCustomer.Text = My_DataRow["Description"].ToString();
                hdfCustomerOfficeID.Value = My_DataRow["BranchID"].ToString();
                txtCustomerOfficeCode.Text = My_DataRow["BranchCode"].ToString();
                txtCustomerOffice.Text = My_DataRow["Branch"].ToString();
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Description"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefCustomerCode);
                }
            }
            else
            {
                txtRefCustomerCode.Text = "";
                ajxmngr.Alert((ViewState["Page_PP_VerifyJobCart_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            hdfDoctorID.Value = "";
            txtDoctorCode.Text = "";

        }

        protected void txtDoctorCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfCustomerID.Value != "")
            {
                if (hdfCustomerOfficeID.Value != "")
                {
                    DataRow My_DataRow;
                    //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, txtDoctorCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDoctorCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfRefCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefCustomerID.Value), Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value), "", txtDoctorCode.Text.Trim(), true);
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, txtDoctorCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDoctorCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value), "", txtDoctorCode.Text.Trim(), true);

                    hdfDoctorID.Value = My_DataRow["ID"].ToString();
                    //txtDoctorCode.Text = My_DataRow["Code"].ToString();
                    txtDoctorCode.Text = My_DataRow["Description"].ToString();

                    ViewState["ImageButtonClicked"] = false;
                    if (My_DataRow["Description"].ToString() != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbJobtype);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                    }
                }
                else
                {
                    txtDoctorCode.Text = "";
                    ajxmngr.Alert("Please provide Customer office.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                }
            }
            else
            {
                txtDoctorCode.Text = "";
                ajxmngr.Alert((ViewState["Page_PP_VerifyJobCart_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void imgbtnDoctorCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDoctorCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerOffice_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerOfficeCode_TextChanged(sender, e);
        }

        protected void imgbtnOrganization_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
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
                // break;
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
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefCustomerCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == txtRefCustomerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefCustomerID);
                                                varControlArrayList.Add(txtRefCustomerCode);
                                                varControlArrayList.Add(txtRefCustomer);
                                                varControlArrayList.Add(hdfCustomerOfficeID);
                                                varControlArrayList.Add(txtCustomerOfficeCode);
                                                varControlArrayList.Add(txtCustomerOffice);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);
                                                if (txtRefCustomerCode.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefCustomerCode);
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
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefCustomerCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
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
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbJobtype);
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

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (grdJobCartInformation.Items.Count > 0)
            {
                if (dtpEntryDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Select New Entry Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return;
                }
                if (dtpEntryDate.SelectedDate < DateTime.Now.Date)
                {
                    ajxmngr.Alert("New Entry Date Should not be Past Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return;
                }
                if (dtpEntryDate.SelectedDate > DateTime.Now.AddDays(7))
                {
                    ajxmngr.Alert("New Entry Date Should be in Next 1 Week");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return;
                }

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                try
                {
                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    int varVerifyById = objLogin_Information.LoginUserID;
                    int returnVal = objWS_ProductionPlanning.Update_PP_TJobEntry_EntryDate((Session["PP_TJobsEntry_Detail_DataSet"] as DataSet), Convert.ToDateTime(dtpEntryDate.SelectedDate), varVerifyById);
                    btnGetDetails_Click(null, EventArgs.Empty);


                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
            }
            else
            {
                ajxmngr.Alert("Nothing to update");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                return;
            }
        }

        protected void chkUpdateEntryDate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUpdateEntryDate.Checked)
            {
                dv.Visible = true;
            }
            else
            {
                dv.Visible = false;
                dtpEntryDate.SelectedDate = null;
            }
        }
    }
}
