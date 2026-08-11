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
    public partial class pg_PP_TDocumentProcess : System.Web.UI.Page
    {
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TDocumentProcess, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TDocumentProcess_MyScreenInitialInformation_DataSet"] = SQL_MyScreenInitialInformation_DataSet;

                    dtpStartingDate.SelectedDate = DateTime.Now.Date;
                    dtpEndingDate.SelectedDate = DateTime.Now.Date;

                    Session["UserID"] = objLogin_Information.LoginUserID;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_DocumentCollectionStatus, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    RefreshGrid(-1);
                    ViewState["Authorize"] = 0;
                    bool Authorize = BL_Common.Form_Common_Method.Check_For_Security((int)BL_Common.Common.Enum_SoftwareSubComponent.PP_TDocumentProcess, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_Authorize);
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

                dt = new BL_Common.Form_Common_Method().DocumentProcess(Convert.ToDateTime(dtpStartingDate.SelectedDate),
                    Convert.ToDateTime(dtpEndingDate.SelectedDate), Convert.ToInt32(cmbStatus.SelectedValue == "" ? "0" : cmbStatus.SelectedValue), objLogin_Information.LoginUserID);

                ViewState["CustomerInformation_Edit_Row"] = true;
                ViewState["PP_TJobsEntry_Detail_DataSet"] = dt;
                ViewState["PP_TJobsEntry_Detail_DataSet1"] = dt;
                int ResultCount = dt.Tables[0].DefaultView.ToTable(true, "TransactionNumber").Rows.Count;
                lblRecordCount.Visible = true;
                lblRecordCount.Text = "No of Record(s) : " + ResultCount;

                lnkDocumentReceived.Text = (dt.Tables[1].Rows[0]["DocumentReceived"]).ToString();
                lnkJVPending.Text = (dt.Tables[1].Rows[0]["JVPending"]).ToString();
                lnkDocumentRejected.Text = (dt.Tables[1].Rows[0]["DocumentRejected"]).ToString();
                lnkJVPostingDone.Text = (dt.Tables[1].Rows[0]["JVPostingDone"]).ToString();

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
                if ((item["StatusID"].Controls[0] as RadNumericTextBox).Text == "1" || (item["StatusID"].Controls[0] as RadNumericTextBox).Text == "2")
                {
                    hyli.Enabled = true;
                }
                else
                {
                    hyli.Enabled = false;
                }
                LinkButton lnbtnJV = (LinkButton)item.FindControl("lnkbtnJVNo");

                if ((item["StatusID"].Controls[0] as RadNumericTextBox).Text == "3" ||
                    (item["StatusID"].Controls[0] as RadNumericTextBox).Text == "1")
                {
                    lnbtnJV.Enabled = false;
                }
                else
                {
                    lnbtnJV.Enabled = true;
                }
                if ((item["StatusID"].Controls[0] as RadNumericTextBox).Text == "1")
                {
                    item.Style["background-color"] = "lightgreen";
                }
                else if ((item["StatusID"].Controls[0] as RadNumericTextBox).Text == "2")
                {
                    item.Style["background-color"] = "lightblue";
                }
                else if ((item["StatusID"].Controls[0] as RadNumericTextBox).Text == "3")
                {
                    item.Style["background-color"] = "lightgray";
                }
                else if ((item["StatusID"].Controls[0] as RadNumericTextBox).Text == "4")
                {
                    item.Style["background-color"] = "lightyellow";
                }

                LinkButton lnbtn = (LinkButton)item.FindControl("lnkbtnSkipEntry");
                if (!Convert.ToBoolean(ViewState["Authorize"]))
                {
                    lnbtn.Visible = false;
                }
            }
        }

        [System.Web.Services.WebMethod]
        public static void UpdateStatus(string TransactionNumber = "", int LoginUserID = 0)
        {
            int varError_Number = 0;
            try
            {
                varError_Number = new BL_Common.Form_Common_Method().DocumentCollectionUpdateStatus(TransactionNumber, LoginUserID, 0, "");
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
            LinkButton lnkbtnSkipEntry = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)lnkbtnSkipEntry.NamingContainer;

            string TransactionNumber = (item["TransactionNumber"].Controls[0] as TextBox).Text;
            txtRemarks.Text = "";
            lblRemarks.Text = TransactionNumber;
            Label92.Text = "Reject : " + TransactionNumber;
            tltpRejectRemark.Visible = true;
            tltpRejectRemark.Show();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string TransactionNumber = lblRemarks.Text;
            if (txtRemarks.Text == "")
            {
                ajxmngr.Alert("Please Provide Remark ..!");
                return;
            }
            int varError_Number = 0;
            varError_Number = new BL_Common.Form_Common_Method().DocumentCollectionUpdateStatus(TransactionNumber, 0, 1, txtRemarks.Text);
            RefreshGrid(2);
        }

        protected void lnkbtnJVNo_Click(object sender, EventArgs e)
        {
            LinkButton lnkbtnJVNo = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)lnkbtnJVNo.NamingContainer;

            string JVNo = "";
            JVNo = lnkbtnJVNo.Text;
            string TransactionNumber = (item["TransactionNumberID"].Controls[0] as RadNumericTextBox).Text;
            lnkbtnJVNo.ForeColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Enum_Hyperlink_Visited);
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JV_DetailWindow('" + JVNo + "','" + TransactionNumber + "')", true);
        }

        void RefreshGrid(int StatusID)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet dt = new DataSet();

                if (StatusID == -1 || StatusID == 1 || StatusID == 2)
                {
                    dt = new BL_Common.Form_Common_Method().DocumentProcess(objLogin_Information.NullDate, objLogin_Information.NullDate, StatusID, objLogin_Information.LoginUserID);
                }
                else
                {
                    dt = new BL_Common.Form_Common_Method().DocumentProcess(Convert.ToDateTime(dtpStartingDate.SelectedDate),
                                Convert.ToDateTime(dtpEndingDate.SelectedDate), StatusID, objLogin_Information.LoginUserID);
                }

                ViewState["CustomerInformation_Edit_Row"] = true;
                ViewState["PP_TJobsEntry_Detail_DataSet"] = dt;
                ViewState["PP_TJobsEntry_Detail_DataSet1"] = dt;
                int ResultCount = dt.Tables[0].DefaultView.ToTable(true, "TransactionNumber").Rows.Count;
                lblRecordCount.Visible = true;
                lblRecordCount.Text = "No of Record(s) : " + ResultCount;

                lnkDocumentReceived.Text = (dt.Tables[1].Rows[0]["DocumentReceived"]).ToString();
                lnkJVPending.Text = (dt.Tables[1].Rows[0]["JVPending"]).ToString();
                lnkDocumentRejected.Text = (dt.Tables[1].Rows[0]["DocumentRejected"]).ToString();
                lnkJVPostingDone.Text = (dt.Tables[1].Rows[0]["JVPostingDone"]).ToString();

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

        protected void lnkDocumentReceived_Click(object sender, EventArgs e)
        {
            RefreshGrid(1);
        }

        protected void lnkJVPending_Click(object sender, EventArgs e)
        {
            RefreshGrid(2);
        }

        protected void lnkDocumentRejected_Click(object sender, EventArgs e)
        {
            RefreshGrid(3);
        }

        protected void lnkJVPostingDone_Click(object sender, EventArgs e)
        {
            RefreshGrid(4);
        }
    }
}
