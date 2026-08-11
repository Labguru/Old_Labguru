using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;
using System.Collections;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;

namespace DentaSoft.Reports1
{
    public partial class pg_SA_TJobOut : System.Web.UI.Page
    {
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_Aligners objWS_Aligners;


        const string pconst_grdJobDelivery_Edit = "Edit";
        const string pconst_grdJobDelivery_Delete = "Delete";
        const string pconst_grdJobDelivery_JobOutID = "JobOutID";
        const string pconst_grdJobDelivery_ReferenceID = "ReferenceID";
        const string pconst_grdJobDelivery_JobEntryID = "JobEntryID";
        const string pconst_grdJobDelivery_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdJobDelivery_JobEntryNo = "JobEntryNo";

        //protected void Set_Atribute_For_Search_Component_And_Link_Window()
        //{
        //    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
        //    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Aligners, BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry, txtPatientEntryCode, txtPatientEntryCode.ID, imgPatientEntry.ID, "", 0, "");
        //}

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Report = new WS_DentaSoft.WS_Reports();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                try
                {
                    //for Page Load Warning Message
                    //string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();
                    //if (LiveUrl != "")
                    //{
                    //    HyperLiveUrl.Text = LiveUrl;
                    //    HyperLiveUrl.NavigateUrl = LiveUrl;
                    //    tltpPageLoadMessage.Show();
                    //}

                    ViewState["SSCID"] = Convert.ToInt16(Request.QueryString["SSCID"]);
                    if (Convert.ToInt16(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.SA_TJobOut)//ALIGNER
                    {
                        lblScreenInformation.Text = "ALIGNER JOB OUT";
                    }
                    else
                    {
                        lblScreenInformation.Text = "DISPATCH DEPARTMENT IN"; //JOBENTRY
                    }
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //SQL_MyScreenInitialInformation_DataSet = objWS_Report.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SA_TJobOut);
                    if (Convert.ToInt16(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.SA_TJobOut)//ALIGNER
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SA_TJobOut,
                            objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    }
                    else if (Convert.ToInt16(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut_DISPATCH_DEPARTMENT_IN)
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut_DISPATCH_DEPARTMENT_IN,
                            objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    }


                    ViewState["SA_TJobOut"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    dtpStartingDate.SelectedDate = objLogin_Information.ServerDate.AddMonths(-1);
                    dtpEndingDate.SelectedDate = objLogin_Information.ServerDate;

                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["InvoiceInformation_Edit_Row"] = true;


                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobDelivery);
                    ViewState["SA_TJobOut_Detail"] = SQL_MyDataSet_Detail_Information;
                    grdJobDelivery.DataSource = SQL_MyDataSet_Detail_Information;
                    grdJobDelivery.DataBind();

                    btnGetDetail_Click(null, null);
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
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void grdJobOutReport_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdJobOutReport.DataSource = (ViewState["SA_Aligner_Dashboard_Header"] as DataSet).Tables[0];
            }
        }



        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_Aligners = new WS_DentaSoft.WS_Aligners();
            try
            {
                string varEntrySource = "";
                if (Convert.ToInt16(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.SA_TJobOut)
                {
                    varEntrySource = BL_Common.Common.PP_TJOBENTRY_SOURCE_ALIGNERS;
                }
                else
                {
                    varEntrySource = BL_Common.Common.PP_TJOBENTRY_SOURCE_JOBENTRY;
                }
                DataSet ds = new DataSet();
                ds = objWS_Aligners.Get_Patient_ALIGNERReport_JobOut(Convert.ToInt32(cmbStatus.SelectedValue == "" ? "0" : cmbStatus.SelectedValue),
                    Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                    Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
                    varEntrySource, objLogin_Information.LoginOrganizationUnitID);

                grdJobOutReport.DataSource = ds;
                grdJobOutReport.VirtualItemCount = ds.Tables[0].Rows.Count;
                grdJobOutReport.DataBind();
                ViewState["SA_Aligner_Dashboard_Header"] = ds;
                if (ds.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Record(s) Found.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobOutReport);
                }
            }

            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }

        protected void grdJobOutReport_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdJobOutReport.Rebind();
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_CustomerReceipt);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent.Length > 2)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                            {

                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }


        protected void btnExport_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();

            dt = (ViewState["SA_Aligner_Dashboard_Header"] as DataSet).Tables[0].Copy();

            string FileName = "ALIGNER_REPORT";

            string attachment = "attachment; filename=" + FileName + ".xls";
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("content-disposition", attachment);
            HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
            string sTab = "";
            foreach (DataColumn dc in dt.Columns)
            {
                HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                sTab = "\t";
            }
            HttpContext.Current.Response.Write("\n");
            int i;
            foreach (DataRow dr in dt.Rows)
            {
                sTab = "";
                for (i = 0; i < dt.Columns.Count; i++)
                {
                    HttpContext.Current.Response.Write(sTab + dr[i].ToString());
                    sTab = "\t";
                }
                HttpContext.Current.Response.Write("\n");
            }
            HttpContext.Current.Response.End();
        }

        protected void grdJobOutReport_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {

            if (e.Column.UniqueName == "Imp. Date" ||
                e.Column.UniqueName == "Next Reminder" ||
                e.Column.UniqueName == "IMP Date")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.DataFormatString = "{0:d}";
            }

            if (e.Column.UniqueName == "Imp. Date")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 85;
            }

            if (e.Column.UniqueName == "Imp. No.")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 90;
            }

            if (e.Column.UniqueName == "Patient ID")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 90;
            }

            if (e.Column.UniqueName == "City")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 90;
            }

            if (e.Column.UniqueName == "Aligners Stage")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 90;
            }

            if (e.Column.UniqueName == "Aligner Units")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 90;
            }

            if (
                e.Column.UniqueName == "Total Aligner Units")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 105;
            }

            if (e.Column.UniqueName == "Balance Units")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 110;
            }

            if (e.Column.UniqueName == "Next Reminder")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 100;
            }


            if (e.Column.UniqueName == "Fabrication Mode")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 140;
            }
            if (e.Column.UniqueName == "Year")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 42;
            }
            if (e.Column.UniqueName == "Quarter")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 80;
            }
            if (e.Column.UniqueName == "Month")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 80;
            }
            if (e.Column.UniqueName == "Week")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 50;
            }
            if (e.Column.UniqueName == "Entry Date")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 75;
            }
            if (e.Column.UniqueName == "Job Type")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 120;
            }
            if (e.Column.UniqueName == "Ref.Entry No")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 90;
            }
            if (e.Column.UniqueName == "Code")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 95;
            }
            if (e.Column.UniqueName == "Customer")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 200;
            }
            if (e.Column.UniqueName == "Office Code")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 95;
            }
            if (e.Column.UniqueName == "Doctor")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 120;
            }
            if (e.Column.UniqueName == "Patient")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 200;
            }
            if (e.Column.UniqueName == "Product")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 200;
            }
            if (e.Column.UniqueName == "Job Desigin")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 95;
            }
            if (e.Column.UniqueName == "Tooth Count")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 80;
            }
            if (e.Column.UniqueName == "Status")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 110;
            }
            if (e.Column.UniqueName == "Expected Delivery Date")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 140;
            }
            if (e.Column.UniqueName == "Delivery Date")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 90;
            }
            if (e.Column.UniqueName == "Product Code")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 85;
            }
            if (e.Column.UniqueName == "Product Group Code")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 115;
            }
            if (e.Column.UniqueName == "Product Group")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 200;
            }
            if (e.Column.UniqueName == "Product Category Code")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 130;
            }
            if (e.Column.UniqueName == "Product Category")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 200;
            }
            if (e.Column.UniqueName == "Entry By")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 140;
            }
            if (e.Column.UniqueName == "Organization Unit")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 150;
            }
            if (e.Column.UniqueName == "Creation Date")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 140;
            }
            if (e.Column.UniqueName == "Correction Reason")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 180;
            }
            if (e.Column.UniqueName == "Redo Reason")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 180;
            }
            if (e.Column.UniqueName == "Due Date")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 140;
            }
            if (e.Column.UniqueName == "Case Status")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 120;
            }
            if (e.Column.UniqueName == "Case Type")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 90;
            }


        }

        protected void grdJobOutReport_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (e.CommandName == RadGrid.ExportToExcelCommandName)
            {
                if (Convert.ToInt16(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.SA_TJobOut)//ALIGNER
                {
                    grdJobOutReport.ExportSettings.FileName = "ALIGNER_REPORT";
                }
                else
                {
                    grdJobOutReport.ExportSettings.FileName = "DISPATCHED_DEPARTMENT_IN_REPORT";
                }
            }
        }

        protected void grdJobOutReport_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                if (Convert.ToBoolean((ViewState["SA_TJobOut"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                {
                    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                    BtnExceltoExcel.Visible = false;
                }
            }
        }

        protected void grdJobDelivery_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["InvoiceInformation_Edit_Row"] == true)
            {
                for (int i = 0; i < grdJobDelivery.Items.Count; i++)
                {
                    grdJobDelivery.Items[i].Edit = true;
                }
                grdJobDelivery.Rebind();
                ViewState["InvoiceInformation_Edit_Row"] = false;
            }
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
            DataRow[] drExisting = (ViewState["SA_TJobOut_Detail"] as DataSet).Tables[0].Select("JobEntryNo = '" + txtImpressionNo.Text.Trim() + "' and delete = false");
            if (drExisting.Length > 0)
            {
                txtImpressionNo.Text = "";
                ajxmngr.Alert("Provided Impression no. already exists.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                return;
            }

            #region OLD CODE

            DataRow dr = (ViewState["SA_TJobOut_Detail"] as DataSet).Tables[0].NewRow();
            string CaseNotAvailable = "";

            DataSet ds = new DataSet();

            string varEntrySource = "";
            if (Convert.ToInt16(ViewState["SSCID"]) == (int)BL_Common.Common.Enum_SoftwareSubComponent.SA_TJobOut)
            {
                varEntrySource = BL_Common.Common.PP_TJOBENTRY_SOURCE_ALIGNERS;
            }
            else
            {
                varEntrySource = BL_Common.Common.PP_TJOBENTRY_SOURCE_JOBENTRY;
            }
            ds = new BL_Common.Form_Common_Method().Get_list_SA_TJobOut_ProcessCompeleted(txtImpressionNo.Text.Trim(), out CaseNotAvailable, varEntrySource,objLogin_Information.LoginOrganizationUnitID);

            ViewState["ds"] = ds;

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

                    dr[pconst_grdJobDelivery_JobEntryNo] = ds.Tables[0].Rows[0]["JobEntryNo"].ToString();
                    //txtImpressionNo.Text = ds.Tables[0].Rows[0]["JobEntryNo"].ToString();
                    dr[pconst_grdJobDelivery_JobEntryID] = ds.Tables[0].Rows[0]["JobEntryID"].ToString();
                    dr[pconst_grdJobDelivery_JobEntryReferenceID] = ds.Tables[0].Rows[0]["JobEntryReferenceID"].ToString();

                    dr[pconst_grdJobDelivery_Edit] = false;
                    dr[pconst_grdJobDelivery_Delete] = false;
                    dr[pconst_grdJobDelivery_JobOutID] = 0;
                    dr[pconst_grdJobDelivery_ReferenceID] = 0;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                    (ViewState["SA_TJobOut_Detail"] as DataSet).Tables[0].Rows.Add(dr);
                    grdJobDelivery.DataSource = (ViewState["SA_TJobOut_Detail"] as DataSet);
                    grdJobDelivery.DataBind();
                    txtImpressionNo.Text = "";

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                    ViewState["InvoiceInformation_Edit_Row"] = true;
                }
                else
                {
                    txtImpressionNo.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                }
            }
            ViewState["ImageButtonClicked"] = false;
            #endregion
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    int varError_Number = 0;
                    DataSet ds = new DataSet();

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    if (objLogin_Information.LoginUserID == 0)
                    {
                        ajxmngr.Alert("Session Expired !");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        return;
                    }

                    varError_Number = objWS_ProductionPlanning.PP_TJobOut_Insert(
                                     objLogin_Information.LoginUserID, (short)BL_Common.Common.Enum_SoftwareSubComponent.SA_TJobOut,
                                    (DataSet)ViewState["SA_TJobOut_Detail"]);


                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobDelivery);
                    ViewState["SA_TJobOut_Detail"] = SQL_MyDataSet_Detail_Information;
                    grdJobDelivery.DataSource = SQL_MyDataSet_Detail_Information;
                    grdJobDelivery.DataBind();

                    btnGetDetail_Click(null, null);

                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                }
            }
        }


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["SA_TJobOut_Detail"] as DataSet).Tables[0], pconst_grdJobDelivery_JobEntryNo, pconst_grdJobDelivery_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobDelivery);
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
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
    }
}
