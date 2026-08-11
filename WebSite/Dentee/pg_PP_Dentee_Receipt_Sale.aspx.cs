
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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_PP_Dentee_Receipt_Sale : System.Web.UI.Page
    {
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    dtpFromDate.SelectedDate = System.DateTime.Now.AddDays(-1);
                    dtpToDate.SelectedDate = System.DateTime.Now;
                    btnGetDetail_Click(null, null);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
            }

        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {

        }

        protected void btnAttached_Click(object sender, EventArgs e)
        {
            WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet ds_result = new DataSet();
            ViewState["Grid_Result"] = null;
            if ((ViewState["Dentee_Sales_DataSet"] as DataSet) != null && (ViewState["Dentee_Sales_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
            {
                ajxmngr.Alert("Cannot be upload file in screen edit mode");
                return;
            }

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
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 4) != "DenteeSales")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xlsx")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "DenteeSales")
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

                    ds_result = objWS_HR.Import_Dentee_Sales(
                                (ViewState["strFileType"].ToString()), ViewState["strNewPath"].ToString(),
                                 Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_Dentee_Receipt_Sale)
                               );


                    if (ds_result != null && ds_result.Tables[0].Rows.Count > 0)
                    {
                        if (ds_result == null || ds_result.Tables[1].Rows.Count == 0)
                        {
                            ViewState["Dentee_Sales_DataSet"] = ds_result;
                            ViewState["Dentee_Sales_DataSet_new"] = ds_result.Copy();

                            ViewState["Dentee_Sales_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                        }
                        else
                        {
                            ds_result.Tables[0].Rows.Clear();
                            ViewState["Dentee_Sales_DataSet"] = ds_result;
                            ViewState["Dentee_Sales_DataSet_new"] = ds_result.Copy();

                            ViewState["Dentee_Sales_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                    }
                    else
                    {
                        ds_result.Tables[0].Rows.Clear();
                        ViewState["Dentee_Sales_DataSet"] = ds_result;
                        ViewState["Dentee_Sales_DataSet_new"] = ds_result.Copy();


                        if (ds_result == null || ds_result.Tables[1].Rows.Count > 0)
                        {
                            ViewState["Dentee_Sales_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                        else
                        {
                            ds_result.Tables[1].Rows.Clear();
                            ViewState["Dentee_Sales_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                            ajxmngr.Alert("Data successfully uploaded.");
                        }
                    }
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

        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataTable)ViewState["Dentee_Sales_UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }

        protected void btnAttachedReceipt_Click(object sender, EventArgs e)
        {
            WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet ds_result = new DataSet();
            ViewState["Grid_Result"] = null;
            if ((ViewState["Dentee_Receipt_DataSet"] as DataSet) != null && (ViewState["Dentee_Receipt_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
            {
                ajxmngr.Alert("Cannot be upload file in screen edit mode");
                return;
            }

            if (fuBtnUploadReceipt.HasFile == true)
            {
                string varFileExt = System.IO.Path.GetExtension(fuBtnUploadReceipt.FileName);
                if (varFileExt.ToLower() == ".xls" || varFileExt.ToLower() == ".xlsx")
                {
                    string strFileName = fuBtnUploadReceipt.FileName;
                    string strFileType = varFileExt;
                    string strNewPath = string.Empty;

                    if (varFileExt.ToLower() == ".xls")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 4) != "DenteeReceipt")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xlsx")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "DenteeReceipt")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xls")
                    {
                        strFileType = ".xls";//".xlsx";
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xls";// ".xlsx";
                        fuBtnUploadReceipt.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    else if (varFileExt.ToLower() == ".xlsx")
                    {
                        strFileType = ".xlsx";//".xlsx";
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xlsx";// ".xlsx";
                        fuBtnUploadReceipt.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    else
                    {
                        fuBtnUploadReceipt.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }



                    ViewState["strFileType"] = strFileType;
                    ViewState["strNewPath"] = strNewPath;

                    ds_result = objWS_HR.Import_Dentee_Receipt(
                                (ViewState["strFileType"].ToString()), ViewState["strNewPath"].ToString(),
                                 Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_Dentee_Receipt_Sale)
                                 
                               );


                    if (ds_result != null && ds_result.Tables[0].Rows.Count > 0)
                    {
                        if (ds_result == null || ds_result.Tables[1].Rows.Count == 0)
                        {
                            ViewState["Dentee_Receipt_DataSet"] = ds_result;
                            ViewState["Dentee_Receipt_DataSet_new"] = ds_result.Copy();

                            ViewState["Dentee_Receipt_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetailsReceipt.Visible = false;
                        }
                        else
                        {
                            ds_result.Tables[0].Rows.Clear();
                            ViewState["Dentee_Receipt_DataSet"] = ds_result;
                            ViewState["Dentee_Receipt_DataSet_new"] = ds_result.Copy();

                            ViewState["Dentee_Receipt_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetailsReceipt.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                    }
                    else
                    {
                        ds_result.Tables[0].Rows.Clear();
                        ViewState["Dentee_Receipt_DataSet"] = ds_result;
                        ViewState["Dentee_Receipt_DataSet_new"] = ds_result.Copy();


                        if (ds_result == null || ds_result.Tables[1].Rows.Count > 0)
                        {
                            ViewState["Dentee_Receipt_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetailsReceipt.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                        else
                        {
                            ds_result.Tables[1].Rows.Clear();
                            ViewState["Dentee_Receipt_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetailsReceipt.Visible = false;
                            ajxmngr.Alert("Data successfully uploaded.");
                        }
                    }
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

        protected void lnkbtnViewErrorDetailsReceipt_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataTable)ViewState["Dentee_Receipt_UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            DataSet ds_result = new DataSet();
            WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();

            DateTime FromDate, ToDate;

            if (Convert.ToInt32(cmbEntryType.SelectedValue == "" ? "0" : cmbEntryType.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please Select Import Type");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbEntryType);
                return;
            }

            FromDate = Convert.ToDateTime(dtpFromDate.SelectedDate);
            ToDate = Convert.ToDateTime(dtpToDate.SelectedDate);

            ds_result = objWS_HR.Dentee_Sales_Receipt(
                               FromDate, ToDate, Convert.ToInt32(cmbEntryType.SelectedValue == "" ? "0" : cmbEntryType.SelectedValue)
                              );
            int TypeID = Convert.ToInt32(cmbEntryType.SelectedValue == "" ? "0" : cmbEntryType.SelectedValue);
            if (TypeID==1)
            {
                lblInconsistantDataReceipt.Text = "";
                btnResetDataReceipt.Visible = false;
                int InconsistantSalesCount = 0;
                if (ds_result.Tables[0].Rows.Count > 0)
                {
                    InconsistantSalesCount = Convert.ToInt32(ds_result.Tables[0].Rows[0]["InconsistantSalesCount"]);
                } 
                lblinConsistantDataSales.Text = "Inconsistent Data" + " : " + Convert.ToString(InconsistantSalesCount);
                if (InconsistantSalesCount > 0)
                {
                    btnResetDataSales.Visible = true;
                }
                else
                {
                    btnResetDataSales.Visible = false; 
                }
                grdDenteeTReceipt.Visible = false;
                grdDenteeTSales.Visible = true;
                grdDenteeTSales.DataSource = ds_result;
                grdDenteeTSales.DataBind();
                ViewState["Dentee_TSales"] = ds_result;
            }
            else
            {

                btnResetDataSales.Visible = false;
                lblinConsistantDataSales.Text = "";
                int InconsistantReceiptCount = 0;
                if (ds_result.Tables[0].Rows.Count > 0)
                {
                     InconsistantReceiptCount = Convert.ToInt32(ds_result.Tables[0].Rows[0]["InconsistantReceiptCount"]);
                }


                lblInconsistantDataReceipt.Text = "Inconsistent Data" + " : " + Convert.ToString(InconsistantReceiptCount);
                if (InconsistantReceiptCount > 0)
                {
                    btnResetDataReceipt.Visible = true;
                }
                else
                {
                    btnResetDataReceipt.Visible = false;
                }
                grdDenteeTSales.Visible = false;
                grdDenteeTReceipt.Visible = true;
                grdDenteeTReceipt.DataSource = ds_result;
                grdDenteeTReceipt.DataBind();
                ViewState["Dentee_TReceipt"] = ds_result;
            }
          
        }



        protected void grdDenteeTSales_ItemCommand(object source, GridCommandEventArgs e)
        {
            grdDenteeTSales.ExportSettings.FileName = "Dentee Sales Entry Details";                        
        }

        protected void grdUploadErrorDetails_ItemCommand(object source, GridCommandEventArgs e)
        {
            grdUploadErrorDetails.ExportSettings.FileName = "Error Details";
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
                ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CustomerDirectInvoice_Page('" + varTransactionNumber.Value + "')", true);

        }
        protected void lnkbtnVoucherNumber_Click(object sender, EventArgs e)
        {
            LinkButton lnkbtnviewJobDetail = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)lnkbtnviewJobDetail.NamingContainer;
            GridEditableItem varGridEditableItem = (sender as LinkButton).NamingContainer as GridEditableItem;
            string varImpressionNo = "";
            varImpressionNo = item["VoucherNumber"].Text;
            lnkbtnviewJobDetail.ForeColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Enum_Hyperlink_Visited);
            Page page = HttpContext.Current.CurrentHandler as Page;
            HiddenField varVoucherNumber = (HiddenField)item.FindControl("VoucherNumber");
            if (varVoucherNumber.Value != "")
                ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_Voucher_Page('" + varVoucherNumber.Value + "')", true);

        }

        protected void grdDenteeTSales_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdDenteeTSales.Rebind();
        }

        protected void grdDenteeTSales_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDenteeTSales.DataSource = (ViewState["Dentee_TSales"] as DataSet).Tables[0];
            }
        }
        protected void grdDenteeTReceipt_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdDenteeTReceipt.Rebind();
        }

        protected void grdDenteeTReceipt_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDenteeTReceipt.DataSource = (ViewState["Dentee_TReceipt"] as DataSet).Tables[0];
            }
        }
        protected void grdDenteeTReceipt_ItemCommand(object source, GridCommandEventArgs e)
        {
            grdDenteeTReceipt.ExportSettings.FileName = "Dentee Receipt Entry Details";
        }

        protected void btnExportSales_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
             
            dt = (ViewState["Dentee_TSales"] as DataSet).Tables[0].Copy();

            dt.Columns.Remove("IsDeleted");
            string FileName = "Dentee Sales Entry Details";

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


        protected void btnExportReceipt_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            
                
            dt = (ViewState["Dentee_TReceipt"] as DataSet).Tables[0].Copy();

            dt.Columns.Remove("IsDeleted");

            string FileName = "Dentee Receipt Entry Details";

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

        protected void btnReset_Click(object sender, EventArgs e)
        {
           
           
            DateTime FromDate, ToDate;
            FromDate = Convert.ToDateTime(dtpFromDate.SelectedDate);
            ToDate = Convert.ToDateTime(dtpToDate.SelectedDate);

            WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
            int varError_Number = 0;


                try
                {
                  varError_Number = objWS_HR.Dentee_Sales_Receipt_Delete(FromDate, ToDate, 
                  Convert.ToInt32(cmbEntryType.SelectedValue == "" ? "0" : cmbEntryType.SelectedValue));

                //$$$ If delete from database is successful
                if (varError_Number == 0)
                {
                    btnGetDetail_Click(null, null);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString());
                }
                //$$$ If delete from database is not successful
                else
                {

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                }
                
                   
                    //$$$ If delete from dataset is not successful
                    
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                  // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                finally
                {
                objWS_HR.Dispose();
                    
                }
            
        }




    }
}