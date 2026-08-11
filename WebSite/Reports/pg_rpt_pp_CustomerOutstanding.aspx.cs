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
    public partial class pg_rpt_pp_CustomerOutstanding : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["RPT_PP_CutomerOutstanding_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["RPT_PP_CutomerOutstanding_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {



            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerOutStanding, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["RPT_PP_CutomerOutstanding_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");

                    ViewState["Set_Edit_Delete_Column"] = true;
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }

            }


        }
        #region Get Detail
        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                ds = objWS_ProductionPlanning.RPT_PP_CustomerOutstanding_Details(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                grdInvoiceDetail.DataSource = ds;
                grdInvoiceDetail.VirtualItemCount = ds.Tables[0].Rows.Count;
                grdInvoiceDetail.DataBind();
                Session["PP_MCustomerOutStanding_DataSet"] = ds;
            }

            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }
        #endregion
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                //break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            if (varSearchComponent_Grid.Length == 1)
                            {
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                            }
                            else
                            {
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                            }
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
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
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_17, varSearchComponent.Length);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                        }
                                    }
                                    break;
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                            break;
                        }
                    }
                    break;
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

            }
        }

        protected void grdInvoiceDetail_PreRender(object source, EventArgs e)
        {
            for (int i = 0; i < grdInvoiceDetail.Items.Count; i++)
            {
                grdInvoiceDetail.Items[i].Edit = true;
            }
            grdInvoiceDetail.Rebind();
        }

        protected void grdInvoiceDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                //grdInvoiceDetail.DataSource = (Session["PP_MCustomerOutStanding_DataSet"] as DataSet).Tables[0];
            }
        }

        protected void grdInvoiceDetail_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {

            grdInvoiceDetail.Rebind();
        }

        protected void lnkbtnCode_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                ReportDocument myReportDocument = new ReportDocument();
                myReportDocument.Load(Server.MapPath("rpt_pp_CustomerStatement_New.rpt"));
                if (objWS_ProductionPlanning.Show_RPT_PP_CustomerStatement(Session, this, myReportDocument, objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                    objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID,
                    0,
                   imgbtnview.Text.Trim(), imgbtnview.Text.Trim(),
                    true, true,
                    0,
                    0,
                    Convert.ToDateTime(objLogin_Information.ServerDate.AddMonths(-12)),
                    Convert.ToDateTime(objLogin_Information.ServerDate), true) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceDetail);
                    return;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceDetail);
            }
        }

        protected void imgInvoice_Click(object sender, EventArgs e)
        {
            ImageButton imgbtnview = sender as ImageButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                string varInvoiceNo = (item["InvoiceNo"].FindControl("lblInvoiceNo") as Label).Text;
                string varInvoiceDate = (item["InvoiceNo"].FindControl("hdfInvoiceDate") as HiddenField).Value;
                int varCustomerID = Convert.ToInt32((item["InvoiceNo"].FindControl("hdfCustomerID") as HiddenField).Value);
                int varCustomerBranchID = Convert.ToInt32((item["InvoiceNo"].FindControl("hdfCustomerBranchID") as HiddenField).Value);
                int varCustomerInvoiceID = Convert.ToInt32((item["InvoiceNo"].FindControl("hdfCustomerInvoiceID") as HiddenField).Value);
                int varReferenceID = Convert.ToInt32((item["InvoiceNo"].FindControl("hdfReferenceID") as HiddenField).Value);

                ReportDocument myReportDocument = new ReportDocument();
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                {
                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice.rpt"));
                }
                else
                {
                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceStatement.rpt"));
                }

                if (objWS_ProductionPlanning.Show_RPT_PP_CustomerInvoice(Session, this, myReportDocument,
                   (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice,
                   objLogin_Information.OrganizationLanguageID,
                   objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                   Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID), objLogin_Information.LoginUserID,
                   varReferenceID, varCustomerInvoiceID, varCustomerBranchID,
                   objLogin_Information.LoginCompanyID,
                   0,
                  "", "", (null as DataSet), 6,
                  Convert.ToDateTime(varInvoiceDate), varCustomerID, varInvoiceNo.Trim(), "", "", 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceDetail);
                    return;
                }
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
        protected void imgbtnCustomerCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
            (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);

            ViewState["ImageButtonClicked"] = false;
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDescription.Text = My_DataRow["Description"].ToString();


        }

        protected void grdInvoiceDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                string varInvoiceNo = (item["InvoiceNo"].FindControl("lblInvoiceNo") as Label).Text;
                if (varInvoiceNo == "-")
                {
                    (item["InvoiceNo"].FindControl("imgInvoice") as ImageButton).Visible = false;
                }
                if (Convert.ToDecimal((item["CreditCasesAmount"].FindControl("lblCreditCasesAmount") as Label).Text) == 0)
                {
                    (item["CreditCasesAmount"].FindControl("imgCreditCasesAmount") as ImageButton).Visible = false;
                }
                if (Convert.ToDecimal((item["ConvenienceAmount"].FindControl("lblConvenienceAmount") as Label).Text) == 0)
                {
                    (item["ConvenienceAmount"].FindControl("imgConvenienceAmount") as ImageButton).Visible = false;
                }
                if (Convert.ToDecimal((item["InboundShippingAmount"].FindControl("lblInboundShippingAmount") as Label).Text) == 0)
                {
                    (item["InboundShippingAmount"].FindControl("imgInboundShippingAmount") as ImageButton).Visible = false;
                }
            }
        }

        protected void imgConvenienceAmount_Click(object sender, EventArgs e)
        {

            ImageButton imgbtnview = sender as ImageButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                string varInvoiceNo = (item["InvoiceNo"].FindControl("lblInvoiceNo") as Label).Text;
                string varInvoiceDate = (item["InvoiceNo"].FindControl("hdfInvoiceDate") as HiddenField).Value;
                int varCustomerID = Convert.ToInt32((item["InvoiceNo"].FindControl("hdfCustomerID") as HiddenField).Value);

                ReportDocument myReportDocument = new ReportDocument();
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                grdShippingDetails.DataSource = objWS_ProductionPlanning.PP_TCustomerInvoice_OtherCharges(Session,
                varCustomerID, Convert.ToDateTime(varInvoiceDate), 1, varInvoiceNo);
                grdShippingDetails.DataBind();
                tltpShippingDetails.Show();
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

        protected void imgCreditCasesAmount_Click(object sender, EventArgs e)
        {

            ImageButton imgbtnview = sender as ImageButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                string varInvoiceNo = (item["InvoiceNo"].FindControl("lblInvoiceNo") as Label).Text;
                string varInvoiceDate = (item["InvoiceNo"].FindControl("hdfInvoiceDate") as HiddenField).Value;
                int varCustomerID = Convert.ToInt32((item["InvoiceNo"].FindControl("hdfCustomerID") as HiddenField).Value);
                int varCustomerBranchID = Convert.ToInt32((item["InvoiceNo"].FindControl("hdfCustomerBranchID") as HiddenField).Value);
                int varCustomerInvoiceID = Convert.ToInt32((item["InvoiceNo"].FindControl("hdfCustomerInvoiceID") as HiddenField).Value);
                int varReferenceID = Convert.ToInt32((item["InvoiceNo"].FindControl("hdfReferenceID") as HiddenField).Value);

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                grdShippingDetails.DataSource = objWS_ProductionPlanning.Show_RPT_PP_CustomerInvoice_CreditCases(Session, this, null,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice,
                objLogin_Information.OrganizationLanguageID,
                objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID), objLogin_Information.LoginUserID, varReferenceID, varCustomerInvoiceID, varCustomerBranchID,

                objLogin_Information.LoginCompanyID,
                0,
                "", "", (null as DataSet), 6,
                Convert.ToDateTime(varInvoiceDate), varCustomerID, varInvoiceNo.Trim());
                grdShippingDetails.DataBind();
                tltpShippingDetails.Show();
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

        protected void imgCallHistory_Click(object sender, EventArgs e)
        {
            Label1.Text = "";
            ImageButton imgbtnview = sender as ImageButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            try
            {
                string varInvoiceNo = (item["InvoiceNo"].FindControl("lblInvoiceNo") as Label).Text;
                int varCustomerID = Convert.ToInt32((item["InvoiceNo"].FindControl("hdfCustomerID") as HiddenField).Value);
                int varCustomerBranchID = Convert.ToInt32((item["InvoiceNo"].FindControl("hdfCustomerBranchID") as HiddenField).Value);
                lblContact.Text = "CONTACT DETAILS OF THE OFFICE : " + (item["Code"].FindControl("lnkbtnCode") as LinkButton).Text;
                ViewState["InvoiceNo"] = varInvoiceNo;
                ViewState["CustomerID"] = varCustomerID;
                ViewState["CustomerBranchID"] = varCustomerBranchID;
                Search_Detail_Information_For_ClassInformation();
                Set_Grid_Value_From_DataSet();
                tltpCallHistory.Show();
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

        protected void gridBtnExcel_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = (Session["PP_MCustomerOutStanding_DataSet"] as DataSet).Tables[0].Copy();

            dt.Columns.Remove("CustomerID");
            dt.Columns.Remove("CustomerBranchID");
            dt.Columns.Remove("CustomerInvoiceID");
            dt.Columns.Remove("ReferenceID");

            foreach (DataColumn dc in dt.Columns)
            {
                if (dc.ColumnName == "InvoiceNo")
                    dc.ColumnName = "Invoice No";
                if (dc.ColumnName == "InvoiceDate")
                    dc.ColumnName = "Invoice Date";
                if (dc.ColumnName == "OpeningBalance")
                    dc.ColumnName = "Opening Balance";
                if (dc.ColumnName == "NetAmount")
                    dc.ColumnName = "Net Amount";
                if (dc.ColumnName == "UnbilledAmount")
                    dc.ColumnName = "Unbilled Amount";
                if (dc.ColumnName == "CreditCasesAmount")
                    dc.ColumnName = "Credit Cases Amount";
                if (dc.ColumnName == "ConvenienceAmount")
                    dc.ColumnName = "Convenience Amount";
                if (dc.ColumnName == "InboundShippingAmount")
                    dc.ColumnName = "Inbound Shipping Amount";
                if (dc.ColumnName == "OutboundShippingAmount")
                    dc.ColumnName = "Outbound Shipping Amount";
                if (dc.ColumnName == "BalanceAmount")
                    dc.ColumnName = "Balance Amount";
                if (dc.ColumnName == "LastFollowUpDate")
                    dc.ColumnName = "Last FollowUp Date";
            }
            string FileName = "Customer Outstanding";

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

        protected void imgInboundShippingAmount_Click(object sender, EventArgs e)
        {
            ImageButton imgbtnview = sender as ImageButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            try
            {
                string varInvoiceNo = (item["InvoiceNo"].FindControl("lblInvoiceNo") as Label).Text;
                int varCustomerID = Convert.ToInt32((item["InvoiceNo"].FindControl("hdfCustomerID") as HiddenField).Value);
                string varInvoiceDate = (item["InvoiceNo"].FindControl("hdfInvoiceDate") as HiddenField).Value;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                grdShippingDetails.DataSource = objWS_ProductionPlanning.PP_TCustomerInvoice_OtherCharges(Session,
                varCustomerID, Convert.ToDateTime(varInvoiceDate), 0, varInvoiceNo);
                grdShippingDetails.DataBind();
                tltpShippingDetails.Show();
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

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet()
        {
            try
            {
                if (Search_Detail_Information() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdCallHistory.DataSource = (ViewState["PP_TPaymentCallHistory_DataSet"] as DataSet).Tables[0];
                    grdCallHistory.VirtualItemCount = (ViewState["PP_TPaymentCallHistory_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdCallHistory.DataBind();
                    ViewState["Set_Edit_Delete_Column"] = true;

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                throw ex;
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information()
        {
            DataSet PP_TPaymentCallHistory_DataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                PP_TPaymentCallHistory_DataSet = objWS_ProductionPlanning.Search_CallHistoryForPayment(0, Convert.ToInt32(ViewState["CustomerID"]), Convert.ToString(ViewState["InvoiceNo"]));
                ViewState["PP_TPaymentCallHistory_DataSet"] = PP_TPaymentCallHistory_DataSet;
                Session["PP_TPaymentCallHistory_DataSet_Original"] = PP_TPaymentCallHistory_DataSet.Copy();

                ViewState["Set_Edit_Delete_Column"] = true;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                PP_TPaymentCallHistory_DataSet = null;
            }

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            Label1.Text = "";

            try
            {
                if ((grdCallHistory.EditItems.Count != 0) || (grdCallHistory.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCallHistory);
                    return;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_TPaymentCallHistory_DataSet"] as DataSet).Tables[0], "Date", "Delete", false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCallHistory);
                    return;
                }
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                objWS_ProductionPlanning.Save_CallHistoryForPayment(Convert.ToInt32(ViewState["CustomerID"]), Convert.ToString(ViewState["InvoiceNo"]), objLogin_Information.LoginUserID, (ViewState["PP_TPaymentCallHistory_DataSet"] as DataSet));
                Label1.Text = "Record Save Successfully";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCallHistory);
                tltpCallHistory.Show();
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


        #endregion

        #region Grid AttemptsDetailInfo

        protected void grdCallHistory_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdCallHistory.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCallHistory, (ViewState["PP_TPaymentCallHistory_DataSet"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdCallHistory_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCallHistory.DataSource = (ViewState["PP_TPaymentCallHistory_DataSet"] as DataSet);
            }
        }

        protected void grdCallHistory_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }

            if (
                      (e.CommandName == RadGrid.EditCommandName)
                   || (e.CommandName == RadGrid.UpdateCommandName)
                   || (e.CommandName == RadGrid.DeleteCommandName)
                    )
            {
                if ((grdCallHistory.Items[e.Item.ItemIndex]["CallID"].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                   && (e.CommandName == RadGrid.EditCommandName || e.CommandName == RadGrid.DeleteCommandName))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("You can not Edit or Delete Information once saved.");
                }
                else
                {
                    Update_Single_Row_In_Dataset(e);
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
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
                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {

                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["Set_Edit_Delete_Column"] = true;
                        grdCallHistory.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdCallHistory.EditItems.Count != 0 || grdCallHistory.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    DataSet PP_TPaymentCallHistory_DataSet = new DataSet();
                    PP_TPaymentCallHistory_DataSet = (DataSet)ViewState["PP_TPaymentCallHistory_DataSet"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet PP_TPaymentCallHistory_DataSet = new DataSet();
                PP_TPaymentCallHistory_DataSet = (DataSet)ViewState["PP_TPaymentCallHistory_DataSet"];
                ViewState["PP_TPaymentCallHistory_DataSet"] = PP_TPaymentCallHistory_DataSet;
            }

        }

        protected void grdCallHistory_ItemCreated(object sender, GridItemEventArgs e)
        {

        }

        protected void grdCallHistory_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCallHistory, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item["Comments#"].Controls[0] as TextBox).TextMode = TextBoxMode.MultiLine;
                (item["Comments#"].Controls[0] as TextBox).Rows = 3;
                if ((item["Date#"].Controls[0] as RadDatePicker).SelectedDate == null)
                {
                    (item["Date#"].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate.Date;
                }
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCallHistory, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item["Date#"].Controls[0] as RadDatePicker), (item["Comments#"].Controls[0] as TextBox));
            }

        }

        private void Display_Message_For_Compulsary_Column(int varItemIndex, string varColumnUniqueName)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == "Date#")
                {
                    ajxmngr.Alert("Please Provide Date");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCallHistory, varItemIndex, "Date#");
                }
                if (varColumnUniqueName == "Comments#")
                {
                    ajxmngr.Alert("Please Provide Comments");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCallHistory, varItemIndex, "Comments#");
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCallHistory);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet PP_TPaymentCallHistory_DataSet = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    PP_TPaymentCallHistory_DataSet = (DataSet)ViewState["PP_TPaymentCallHistory_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = PP_TPaymentCallHistory_DataSet.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = PP_TPaymentCallHistory_DataSet.Tables[0].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(e.Item.ItemIndex, varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row["Delete"] = false;
                                DataSet_Row["CallID"] = 0;
                                DataSet_Row["Edit"] = false;

                                PP_TPaymentCallHistory_DataSet.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["PP_TPaymentCallHistory_DataSet"] = PP_TPaymentCallHistory_DataSet;
                                grdCallHistory.VirtualItemCount = PP_TPaymentCallHistory_DataSet.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row["Edit"] = true;
                                ViewState["PP_TPaymentCallHistory_DataSet"] = PP_TPaymentCallHistory_DataSet;
                            }
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    PP_TPaymentCallHistory_DataSet = (DataSet)ViewState["PP_TPaymentCallHistory_DataSet"];
                    PP_TPaymentCallHistory_DataSet.Tables[0].Rows[(grdCallHistory.CurrentPageIndex * grdCallHistory.PageSize) + e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((PP_TPaymentCallHistory_DataSet.Tables[0].Rows[(grdCallHistory.CurrentPageIndex * grdCallHistory.PageSize) + e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(PP_TPaymentCallHistory_DataSet.Tables[0].Rows[(grdCallHistory.CurrentPageIndex * grdCallHistory.PageSize) + e.Item.ItemIndex]["Delete"].ToString()));
                    ViewState["PP_TPaymentCallHistory_DataSet"] = PP_TPaymentCallHistory_DataSet;
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCallHistory);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                PP_TPaymentCallHistory_DataSet = null;
            }
        }

        #endregion

        #region Search_Detail_Information_For_ClassInformation //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_For_ClassInformation()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Info_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator,
                      BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                      BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info,
                      objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["CustomerBranchID"]), 0, false, true, false, true);

                SQL_MyDataSet_Info_Information = BL_Common.Common_Admin_ClassDetailInformation.Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0,
                Convert.ToInt32(ViewState["CustomerBranchID"]), 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info));
                grdContactInformation.DataSource = SQL_MyDataSet_Info_Information.Tables[0].Select("ClassManagementID = " + Convert.ToInt32(cmbContact.SelectedValue));
                grdContactInformation.DataBind();
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Info_Information = null;
            }
            return returnVal;
        }

        #endregion

        protected void grdInvoiceDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by amit on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["RPT_PP_CutomerOutstanding_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceDetail);
                    throw;
                }
               
            }
            
        }

        protected void grdShippingDetails_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by amit on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["RPT_PP_CutomerOutstanding_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdShippingDetails);
                    throw;
                }
                
            }
          
        }
    }
}
