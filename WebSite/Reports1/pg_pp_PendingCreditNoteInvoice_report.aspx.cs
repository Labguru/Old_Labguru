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

namespace DentaSoft.Reports
{
    public partial class pg_pp_PendingCreditNoteInvoice_report : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_Finance objWS_Finance;
        #endregion       
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                try
                {

                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN_For_APPROVAL, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PENDING_CREDIT_NOTE_FOR_APPROVAL"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["IsApprove"] = 0;
                    ViewState["IsApprove"] = Convert.ToBoolean(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Authorize]["Hasprivilege"]);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();


                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                        txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                        hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                        txtOrganizationUnitCode.ReadOnly = true;
                        imgbtnOrganizationUnit.Enabled = false;
                    }
                    else
                    {
                        txtOrganizationUnitCode.ReadOnly = false;
                        imgbtnOrganizationUnit.Enabled = true;
                    }
                    SetDateTimeControls();

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdFinanceReport);
                    ViewState["FinanceTransactionReport"] = SQL_MyDataSet_Detail_Information;
                    grdFinanceReport.DataSource = SQL_MyDataSet_Detail_Information.Copy();
                    grdFinanceReport.DataBind();

                    if (Convert.ToBoolean(ViewState["IsApprove"]) == true)
                    {
                        grdFinanceReport.Columns[0].Visible = true;
                    }
                    else
                    {
                        grdFinanceReport.Columns[0].Visible = false;
                    }

                    btnGetDetail_Click(null, null);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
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


        public void SetDateTimeControls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpStartingDate.SelectedDate = new DateTime(objLogin_Information.ServerDate.Year, objLogin_Information.ServerDate.Month, 1);
            dtpEndingDate.SelectedDate = objLogin_Information.ServerDate;

        }
        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }
        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            ViewState["ImageButtonClicked"] = false;
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer);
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
                                            //varControlArrayList.Add(hdfOUCalendarStartingDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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

        protected void grdFinanceReport_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdFinanceReport.DataSource = (ViewState["FinanceTransactionReport"] as DataSet).Tables[0];
            }
        }

        #region Get Detail
        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                //if (hdfOrganizationUnitID.Value != "")
                //{
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                ds = objWS_ProductionPlanning.PendingCreditNoteInvoice(
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                        Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
                        Convert.ToInt32(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                        objLogin_Information.LoginUserID,objLogin_Information.LoginCompanyID);

                if (ds.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Record Found !!!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
                grdFinanceReport.DataSource = ds;
                grdFinanceReport.VirtualItemCount = ds.Tables[0].Rows.Count;
                grdFinanceReport.CurrentPageIndex = 0;
                ViewState["FinanceTransactionReport"] = ds;
                grdFinanceReport.Rebind();
                //}
                //else
                //{
                //    ajxmngr.Alert("Please Provide Organization Unit");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }
        #endregion

        #region Clear_Page_Control
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
        private void Clear_Page_Control()
        {
            try
            {
                grdFinanceReport.DataSource = null;
                grdFinanceReport.DataBind();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdFinanceReport);
                ViewState["FinanceTransactionReport"] = SQL_MyDataSet_Detail_Information;
                grdFinanceReport.DataSource = SQL_MyDataSet_Detail_Information.Copy();
                grdFinanceReport.DataBind();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion         

        protected void grdFinanceReport_PreRender(object source, EventArgs e)
        {
        }

        protected void grdFinanceReport_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdFinanceReport.Rebind();
        }



        protected void btnExport_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if ((ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Contains("CustomerCreditNoteID"))
            {
                (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Remove("CustomerCreditNoteID");
                (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Remove("ReferenceID");
            }
            dt = (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Copy();

            string FileName = "Pending CreditNote Invoice For Approval";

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
                    HttpContext.Current.Response.Write(sTab + (dr[i].ToString()).Trim());
                    sTab = "\t";
                }
                HttpContext.Current.Response.Write("\n");
            }
            HttpContext.Current.Response.End();
        }
        protected void lnkbtnApproved_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                LinkButton imgbtnApproved = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnApproved.NamingContainer;
                int varCustomerCreditNoteID, varReferenceID, varStatusID, varReferenceDocumentType, varModuleID, varModuleReferenceID = 0;
                DateTime varTransactionDate;
                varCustomerCreditNoteID = Convert.ToInt32((item["CustomerCreditNoteID"]).Text);

                varCustomerCreditNoteID = Convert.ToInt32((item["CustomerCreditNoteID"]).Text);

                varModuleID = Convert.ToInt32((item["ModuleID"]).Text);
                varModuleReferenceID = Convert.ToInt32((item["ModuleReferenceID"]).Text);

                varReferenceDocumentType = Convert.ToInt32((item["ReferenceDocumentType"]).Text);
                varReferenceID = Convert.ToInt32((item["ReferenceID"]).Text);
                varStatusID = Convert.ToInt32((item["StatusID"]).Text);
                varTransactionDate = Convert.ToDateTime((item["TransactionDate"]).Text);
                HiddenField varTransactionNumber = (HiddenField)item.FindControl("TransactionNumber");
                decimal varAmt = Convert.ToDecimal((item["NetSaleValue"]).Text == "" ? "0" : (item["NetSaleValue"]).Text);
                decimal varBalanceAmt = Convert.ToDecimal((item["TotalSaleValue"]).Text == "" ? "0" : (item["TotalSaleValue"]).Text);
                decimal varInvoiceAmount = Convert.ToDecimal((item["RefdocAmount"]).Text == "" ? "0" : (item["RefdocAmount"]).Text);

                //decimal varAmt = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Amount].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAccountingInformation_Amount]);
                if (varAmt > varBalanceAmt)
                {
                    ajxmngr.Alert("Net sale value INR not greater than Total sale value INR amount .. ! ");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdFinanceReport);
                    return;
                }
                if (BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN), Convert.ToInt32(objLogin_Information.LoginUserID), varTransactionDate, objLogin_Information.FinancialYearClose) == true)
                {
                    ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdFinanceReport);
                    return;
                }
                string varErrorMsg = "";
                varErrorMsg = BL_Common.Form_Common_Method.fn_Check_RM_acc_tcustomercreditnote_HSN_Reference_Exist(Convert.ToString(varTransactionNumber.Value), varReferenceDocumentType);
                if (varErrorMsg != "")
                {
                    ajxmngr.Alert(varErrorMsg);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdFinanceReport);
                    return;
                }
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                decimal varAmount = new WS_DentaSoft.WS_Finance().Get_document_amount(Convert.ToInt32(varReferenceDocumentType), varModuleID,
                                     varModuleReferenceID, 0, Convert.ToDecimal(varInvoiceAmount), 0, 0, 0, 0, 0, objLogin_Information.NullDate);
                if (varAmount == 0 && varAmt != 0)
                {

                    ajxmngr.Alert("You can not authorize this record as this invoice has already been adjusted with balance amount (" + Math.Round(varAmount, 2) + ") \nKindly delete Credit Note and re-enter with valid amount.(" + Math.Round(varAmount, 2) + ")");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdFinanceReport);
                    return;
                }
                decimal totalAmount = varAmount - varBalanceAmt;
                if (totalAmount < 0 && varAmt != 0)
                {
                    ajxmngr.Alert("You can not authorize this record as this invoice has already been adjusted with balance amount (" + Math.Round(varAmount, 2) + ") \nKindly delete Credit Note and re-enter with valid amount.(" + Math.Round(varAmount, 2) + ")");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdFinanceReport);
                    return;
                }

                if (varStatusID == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, varCustomerCreditNoteID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, null, null) == 0)
                    {
                        ajxmngr.Alert("Records Authorize Successfully");
                        btnGetDetail_Click(null, null);
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {

                ajxmngr.Alert(ex.Message);
            }
        }
        protected void lnkbtnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                LinkButton imgbtnApproved = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnApproved.NamingContainer;
                int varCustomerCreditNoteID, varReferenceID, varStatusID, varReferenceDocumentType, varModuleID, varModuleReferenceID = 0;
                DateTime varTransactionDate;
                varCustomerCreditNoteID = Convert.ToInt32((item["CustomerCreditNoteID"]).Text);

                varCustomerCreditNoteID = Convert.ToInt32((item["CustomerCreditNoteID"]).Text);

                varModuleID = Convert.ToInt32((item["ModuleID"]).Text);
                varModuleReferenceID = Convert.ToInt32((item["ModuleReferenceID"]).Text);

                varReferenceDocumentType = Convert.ToInt32((item["ReferenceDocumentType"]).Text);
                varReferenceID = Convert.ToInt32((item["ReferenceID"]).Text);
                varStatusID = Convert.ToInt32((item["StatusID"]).Text);
                varTransactionDate = Convert.ToDateTime((item["TransactionDate"]).Text);
                HiddenField varTransactionNumber = (HiddenField)item.FindControl("TransactionNumber");

                if (varStatusID == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, varCustomerCreditNoteID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
                    {
                        ajxmngr.Alert("Records Cancel Successfully");
                        btnGetDetail_Click(null, null);
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        protected void lnkbtnTransactionNumber_Click(object sender, EventArgs e)
        {
            LinkButton lnkbtnviewJobDetail = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)lnkbtnviewJobDetail.NamingContainer;
            GridEditableItem varGridEditableItem = (sender as LinkButton).NamingContainer as GridEditableItem;
            string varImpressionNo = "";
            varImpressionNo = item["TransactionNumber"].Text;
            lnkbtnviewJobDetail.ForeColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Enum_Hyperlink_Visited);
            Page page = HttpContext.Current.CurrentHandler as Page;
            HiddenField varTransactionNumber = (HiddenField)item.FindControl("TransactionNumber");
            if (varTransactionNumber.Value != "")
                ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_HSN_Page('" + varTransactionNumber.Value + "')", true);

        }

       
    }
}