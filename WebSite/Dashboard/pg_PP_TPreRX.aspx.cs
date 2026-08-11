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
using System.Drawing;

namespace DentaSoft.Dashboard
{
    public partial class pg_PP_TPreRX : System.Web.UI.Page
    {
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        const string pconst_RTID = "RestorationTypeID";
        protected void grdPerRxformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPerRxformation.DataSource = (ViewState["PP_TJobsEntry_Detail_DataSet1"] as DataSet);
            }
        }

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                dtpStartingDate.SelectedDate = System.DateTime.Now;
                dtpEndingDate.SelectedDate = System.DateTime.Now;
                if (ViewState["PP_TJobsEntry_Detail_DataSet1"] != null)
                {
                    (ViewState["PP_TJobsEntry_Detail_DataSet1"] as DataSet).Tables[0].Rows.Clear();
                    lblRecordCount.Text = "No of Record(s) : " + 0;
                    grdPerRxformation.Rebind();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TPreRX, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TPreRX_MyScreenInitialInformation_DataSet"] = SQL_MyScreenInitialInformation_DataSet;

                    //for Page Load Warning Message
                    //string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();

                    //if (LiveUrl != "")
                    //{
                    //    HyperLiveUrl.Text = LiveUrl;
                    //    HyperLiveUrl.NavigateUrl = LiveUrl;
                    //    tltpPageLoadMessage.Show();
                    //}

                    dtpStartingDate.SelectedDate = DateTime.Now.Date;
                    dtpEndingDate.SelectedDate = DateTime.Now.Date;

                    Session["UserID"] = objLogin_Information.LoginUserID;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDeliveryZone, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDeliveryZone, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 2 , true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRestorationType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_TRestorationType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, objLogin_Information.LoginRoleID);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRT, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_TRestorationType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TPreRX, objLogin_Information.LoginRoleID );
                    cmbRT.Items.Insert(0, new RadComboBoxItem("All", "0"));
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Get_Cookies();
                    btnGetDetails_Click(null, null);
                    ViewState["Authorize"] = 0;
                    bool Authorize = BL_Common.Form_Common_Method.Check_For_Security((int)BL_Common.Common.Enum_SoftwareSubComponent.PP_TPreRX, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_Authorize);
                    ViewState["Authorize"] = Authorize;
                   
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                }
                finally
                {
                }
            }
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet dt = new DataSet();

                dt = new BL_Common.Form_Common_Method().PreRxDashboard(Convert.ToDateTime(dtpStartingDate.SelectedDate),
                    Convert.ToDateTime(dtpEndingDate.SelectedDate), cmbStatus.SelectedValue, objLogin_Information.LoginUserID, 
                    Convert.ToInt32(cmbDeliveryZone.SelectedValue == "" ? "0" : cmbDeliveryZone.SelectedValue),
                    Convert.ToInt32(cmbRT.SelectedValue), objLogin_Information.LoginRoleID );

                ViewState["CustomerInformation_Edit_Row"] = true;
                ViewState["PP_TJobsEntry_Detail_DataSet"] = dt;
                ViewState["PP_TJobsEntry_Detail_DataSet1"] = dt;
                int ResultCount = dt.Tables[0].DefaultView.ToTable(true, "TransactionNumber").Rows.Count;
                lblRecordCount.Visible = true;
                lblRecordCount.Text = "No of Record(s) : " + ResultCount;

                grdPerRxformation.DataSource = (ViewState["PP_TJobsEntry_Detail_DataSet1"]);
                grdPerRxformation.DataBind();

                if (dt.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Records Found .!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
        }
        //New Added Code
        protected void grdPerRxformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["CustomerInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdPerRxformation.Items.Count; i++)
                {
                    grdPerRxformation.Items[i].Edit = true;

                }
                ViewState["CustomerInformation_Edit_Row"] = false;
                grdPerRxformation.Rebind();

            }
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
                                }
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

        protected void grdPerRxformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                int i = item.ItemIndex;
                HyperLink hyli = (HyperLink)item.FindControl("HPview");
                if ((item["Status"].Controls[0] as TextBox).Text == "Open" || (item["Status"].Controls[0] as TextBox).Text == "Entry Pending")
                {
                    hyli.Enabled = true;
                }
                else
                {
                    hyli.Enabled = false;
                }
                LinkButton lnbtnJE = (LinkButton)item.FindControl("lnkbtnJobEntryNo");
                LinkButton lnbtnRE = (LinkButton)item.FindControl("lnkbtnRestorationTypeNo");
                LinkButton lnbtnJI = (LinkButton)item.FindControl("lnkbtnJobInNo");

                if ((item["Status"].Controls[0] as TextBox).Text == "Skip Entry" ||
                    (item["Status"].Controls[0] as TextBox).Text == "Open")
                {
                    lnbtnJE.Enabled = false;
                    lnbtnJI.Enabled = false;
                }
                else
                {
                    lnbtnJE.Enabled = true;
                    lnbtnJI.Enabled = true;
                }
                if ((item["Status"].Controls[0] as TextBox).Text == "Entry Pending")
                {
                    //item.Style["background-color"] = "green";                    
                    item["PreRx"].BackColor = Color.Green;
                }


                if ((item["Status"].Controls[0] as TextBox).Text == "Entry Done")
                {
                    if (lnbtnJE.Text != "" && lnbtnJE.Text != "...")
                    {
                        lnbtnJI.Enabled = false;
                        lnbtnJE.Enabled = true;
                    }
                    else if (lnbtnJI.Text != "" && lnbtnJI.Text != "...")
                    {
                        lnbtnJE.Enabled = false;
                        lnbtnJI.Enabled = true;
                    }
                }
                else
                {
                    lnbtnJE.Enabled = true;
                    lnbtnJI.Enabled = true;
                }


                LinkButton lnbtn = (LinkButton)item.FindControl("lnkbtnSkipEntry");
                if (!Convert.ToBoolean(ViewState["Authorize"]))
                {
                    lnbtn.Visible = false;
                }
            }
        }



        protected void lnkbtnJobEntryNo_Click(object sender, EventArgs e)
        {
            LinkButton lnkbtnJobEntryNo = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)lnkbtnJobEntryNo.NamingContainer;

            string varImpressionNo = "";
            //varImpressionNo = item["JobEntryNo"].Text;
            varImpressionNo = lnkbtnJobEntryNo.Text;
            string DBEmployeeCode = (item["DeliveryBoyCode"].Controls[0] as TextBox).Text;
            string PreRxNo = (item["TransactionNumber"].Controls[0] as TextBox).Text;
            lnkbtnJobEntryNo.ForeColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Enum_Hyperlink_Visited);
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobEntry_DetailWindow('" + varImpressionNo + "','" + DBEmployeeCode + "','" + PreRxNo + "')", true);
        }

        [System.Web.Services.WebMethod]
        public static void UpdateStatus(string PreRxNo = "", int LoginUserID = 0)
        {
            int varError_Number = 0;
            try
            {
                varError_Number = new BL_Common.Form_Common_Method().PreRxUpdateStatus(PreRxNo, LoginUserID, 0, "");
            }
            catch (Exception ex)
            {
            }
            finally
            {
            }
        }

        protected void lnkbtnSkipEntry_Click(object sender, EventArgs e)
        {
            LinkButton lnkbtnJobEntryNo = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)lnkbtnJobEntryNo.NamingContainer;

            string varImpressionNo = "";
            varImpressionNo = lnkbtnJobEntryNo.Text;
            string PreRxNo = (item["TransactionNumber"].Controls[0] as TextBox).Text;
            txtRemarks.Text = "";
            lblRemarks.Text = PreRxNo;
            Label92.Text = "Reject and Skiped Pre-Rx : " + PreRxNo;
            tltpRejectRemark.Visible = true;
            tltpRejectRemark.Show();
        }

        protected void lnkbtnJobInNo_Click(object sender, EventArgs e)
        {
            LinkButton lnkbtnJobInNo = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)lnkbtnJobInNo.NamingContainer;
            LinkButton lnbtnJE = (LinkButton)item.FindControl("lnkbtnJobEntryNo");

            string varImpressionNo = "", varJobInNo = "";
            varImpressionNo = lnbtnJE.Text;
            varJobInNo = lnkbtnJobInNo.Text;
            string DBEmployeeCode = (item["DeliveryBoyCode"].Controls[0] as TextBox).Text;
            string PreRxNo = (item["TransactionNumber"].Controls[0] as TextBox).Text;
            lnkbtnJobInNo.ForeColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Enum_Hyperlink_Visited);
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobIn_DetailWindow('" + varImpressionNo + "','" + varJobInNo + "','" + PreRxNo + "')", true);
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string PreRxNo = lblRemarks.Text;
            if (txtRemarks.Text == "")
            {
                ajxmngr.Alert("Please Provide Remark ..!");
                return;
            }
            int varError_Number = 0;
            varError_Number = new BL_Common.Form_Common_Method().PreRxUpdateStatus(PreRxNo, 0, 1, txtRemarks.Text);
            btnGetDetails_Click(sender, e);
        }

        protected void lnkbtnRestorationTypeNo_Click(object sender, EventArgs e)
        {


            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            GridEditableItem varGridEditableItem = (sender as LinkButton).NamingContainer as GridEditableItem;


            HiddenField varRestorationType = (HiddenField)item.FindControl("RestorationType");

            string PreRxNo = (item["TransactionNumber"].Controls[0] as TextBox).Text;
            ViewState["PreRxNo"] = PreRxNo;
            cmbRestorationType.SelectedValue = cmbRestorationType.Items.FindItemByText(varRestorationType.Value).Value;
            tltpRestorationtype.Visible = true;
            tltpRestorationtype.Show();

        }
        protected void btnRestiorationtype_Click(object sender, EventArgs e)
        {
            int Result = new BL_Common.Form_Common_Method().UpdatePreRxDashboard(ViewState["PreRxNo"].ToString(), Convert.ToInt32(cmbRestorationType.SelectedValue == "" ? "0" : cmbRestorationType.SelectedValue));
            if (Result >= 0)
            {
                ajxmngr.Alert("Restoration Type Update Succeully");
                btnGetDetails_Click(sender, e);
            }
            else
            {
                ajxmngr.Alert("Restoration Type Not Update Succeully");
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
