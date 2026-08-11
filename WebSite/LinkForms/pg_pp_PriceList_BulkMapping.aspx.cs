using ClosedXML.Excel;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.LinkForms
{
    public partial class pg_pp_PriceList_BulkMapping : System.Web.UI.Page
    {
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        static int varStaticBulkID = 0;

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {               
                rqfvPriceListType.ErrorMessage = "Please Provide Price List Type";
              
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                Set_Validator_Error_Message();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPriceListType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_PriceListType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

                dtpFromDate.SelectedDate = DateTime.UtcNow;
                dtpToDate.SelectedDate = DateTime.UtcNow;
                cmbPriceListType.SelectedValue = "2"; //Dental Lab
                cmbPriceListType_SelectedIndexChanged(null, null);
                for (int i = 0; i < cmbPriceListType.Items.Count; i++)
                {

                    if(cmbPriceListType.Items[i].Value != "2")
                    {
                        cmbPriceListType.Items[i].Enabled = false;
                    }
                }
            
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceListType);
                btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                btnExportToExcel.Visible = false;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
               
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            SaveOrUpdateOrDelete(1,Convert.ToInt32(cmbPriceListType.SelectedValue));
            ClearControls();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceList);
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            SaveOrUpdateOrDelete(2, Convert.ToInt32(cmbPriceListType.SelectedValue));
            ClearControls();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceList);
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            SaveOrUpdateOrDelete(3, Convert.ToInt32(cmbPriceListType.SelectedValue));
            ClearControls();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceList);
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls();
            lblMessage.Text = "";
            btnExportToExcel.Visible = false;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceList);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //Exit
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
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
            }
        }

        private void ClearControls()
        {
            
            for (int i = 0; i < cmbPriceList.Items.Count; i++)
            {
                (cmbPriceList.Items[i].FindControl("chkPriceList") as CheckBox).Checked = false;

            }
            for (int i = 0; i < cmbProduct.Items.Count; i++)
            {
                (cmbProduct.Items[i].FindControl("chkProduct") as CheckBox).Checked = false;
                (cmbProduct.Items[i].FindControl("txtPrice") as TextBox).Text = "";
                (cmbProduct.Items[i].FindControl("txtRemarks") as TextBox).Text = "";
            }
            cmbPriceList.SelectedIndex = 0;
            cmbProduct.SelectedIndex = 0;
            cmbPriceListType.SelectedValue = "2";
            cmbPriceListType_SelectedIndexChanged(null, null);
            lblProdcut.Text = "Product Code & Price";
            ViewState["dsErrorData"] = null;          

            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }
        private void SaveOrUpdateOrDelete(int saveUpdateDelete,int varPriceListType)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            int varError_Number = 0;

            int varSelectedPriceListCount = 0;
            string varSelectedPriceList = "";

            int varSelectedProductCount = 0;
            string varSelectedProductAndPrice = "";
            string varPrice = "";

            for (int i = 1; i < cmbPriceList.Items.Count; i++)
            {
                if ((cmbPriceList.Items[i].FindControl("chkPriceList") as CheckBox).Checked == true)
                {
                    varSelectedPriceList = varSelectedPriceList + "|" + (cmbPriceList.Items[i].FindControl("chkPriceList") as CheckBox).Text;
                    varSelectedPriceListCount++;
                }
            }
            if (varSelectedPriceListCount == 0)
            {
                ajxmngr.Alert("No Selected PriceList Code Found");
                return;
            }

            for (int i = 1; i < cmbProduct.Items.Count; i++)
            {
                if ((cmbProduct.Items[i].FindControl("chkProduct") as CheckBox).Checked == true)
                {
                    varPrice = (cmbProduct.Items[i].FindControl("txtPrice") as TextBox).Text;
                    string varRemarks = (cmbProduct.Items[i].FindControl("txtRemarks") as TextBox).Text;

                    if (varRemarks == "")
                        varRemarks = "NULL";

                                       
                    if (varPrice == "")
                    {
                        varSelectedProductAndPrice = varSelectedProductAndPrice + "|" + (cmbProduct.Items[i].FindControl("chkProduct") as CheckBox).Text + "#" + "0" + "#" + varRemarks;
                        //varPrice = varPrice + "," + "0";
                    }
                    else
                    {
                        varSelectedProductAndPrice = varSelectedProductAndPrice + "|" + (cmbProduct.Items[i].FindControl("chkProduct") as CheckBox).Text + "#" + varPrice + "#" + varRemarks;
                        //varPrice = varPrice + "," + (cmbProduct.Items[i].FindControl("txtPrice") as TextBox).Text;
                    }


                    varSelectedProductCount++;
                }
            }
            if (varSelectedProductCount == 0)
            {
                if(varPriceListType == 2)
                    ajxmngr.Alert("No Selected Product Code Found");
                else
                    ajxmngr.Alert("No Selected Item Code Found");
                return;
            }
            try
            {
                int varBulkID = 0;
                if (saveUpdateDelete == 1)
                {

                    varError_Number = objWS_ProductionPlanning.BulkInsert_PP_MPriceList(varSelectedPriceList.Substring(1), varSelectedProductAndPrice.Substring(1), objLogin_Information.LoginUserID, out varBulkID, Convert.ToInt32(cmbPriceListType.SelectedValue));
                    if (varError_Number == 0)
                    {
                        DataSet dsErrorData = new DataSet();
                        dsErrorData = objWS_ProductionPlanning.BulkErrorData_PP_MPriceList(varBulkID);                        
                        if (dsErrorData.Tables[0].Rows.Count > 0)
                        {
                            lblMessage.Text = "Some of the records didn't saved successfully. To Check Error details, click on Export To Excel Button.";
                            btnExportToExcel.Visible = true;
                            varStaticBulkID = varBulkID;
                            // ExportToExcel(dsErrorData);

                        }
                        else
                        {
                            lblMessage.Text = "Records Saved Successfully";
                            btnExportToExcel.Visible = false;
                            varStaticBulkID = 0;
                        }

                    }
                    else
                    {
                        //$$$ If Unique Key Violation 
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                    }
                }
                else if (saveUpdateDelete == 2)
                {
                    varError_Number = objWS_ProductionPlanning.BulkDelete_PP_MPriceList(varSelectedPriceList.Substring(1), varSelectedProductAndPrice.Substring(1), objLogin_Information.LoginUserID, out varBulkID, Convert.ToInt32(cmbPriceListType.SelectedValue));
                    if (varError_Number == 0)
                    {
                        DataSet dsErrorData = new DataSet();
                        dsErrorData = objWS_ProductionPlanning.BulkErrorData_PP_MPriceList(varBulkID);                      
                        if (dsErrorData.Tables[0].Rows.Count > 0)
                        {
                            lblMessage.Text = "Some of the records didn't deleted successfully. To Check Error details, click on Export To Excel Button.";
                            btnExportToExcel.Visible = true;
                            varStaticBulkID = varBulkID;
                            // ExportToExcel(dsErrorData);

                        }
                        else
                        {
                            lblMessage.Text = "Records Deleted Successfully";
                            btnExportToExcel.Visible = false;
                            varStaticBulkID = 0;
                        }

                    }
                    else
                    {
                        //$$$ If Unique Key Violation 
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        }
                    }
                }

                else if (saveUpdateDelete == 3)
                {
                    varError_Number = objWS_ProductionPlanning.BulkUpdate_PP_MPriceList(varSelectedPriceList.Substring(1), varSelectedProductAndPrice.Substring(1), objLogin_Information.LoginUserID, out varBulkID, Convert.ToInt32(cmbPriceListType.SelectedValue));                    
                    if (varError_Number == 0)
                    {
                        DataSet dsErrorData = new DataSet();
                        dsErrorData = objWS_ProductionPlanning.BulkErrorData_PP_MPriceList(varBulkID);                       
                        if (dsErrorData.Tables[0].Rows.Count > 0)
                        {
                            lblMessage.Text = "Some of the records didn't updated successfully. To Check Error details, click on Export To Excel Button.";
                            btnExportToExcel.Visible = true;
                            varStaticBulkID = varBulkID;
                            // ExportToExcel(dsErrorData);

                        }
                        else
                        {
                            lblMessage.Text = "Records Updated Successfully";
                            btnExportToExcel.Visible = false;
                            varStaticBulkID = 0;
                        }

                    }
                    else
                    {
                        //$$$ If Unique Key Violation 
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                ClearControls();
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

            }
            finally
            {
                objWS_ProductionPlanning = null;
            }
        }
      
        private void ExportToExcel(DataSet dsErroData)
        {
            try
            {
                           
                DataTable dt = new DataTable();
                dt = dsErroData.Tables[0].Copy();
              
                string FileName = "BulkPriceCodeMappingWithProduct";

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
            catch (Exception ex)
            {
                ajxmngr.Alert("Export to Excel Failed. " + ex.Message);
            }
        }

        protected void btnExportToExcel_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet dsErrorData = new DataSet();
            dsErrorData = objWS_ProductionPlanning.BulkErrorData_PP_MPriceList(varStaticBulkID);
            ExportToExcel(dsErrorData);
            ClearControls();
        }

        protected void cmbPriceListType_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            cmbPriceList.Items.Clear();
            cmbProduct.Items.Clear();
            if (cmbPriceListType.SelectedValue == "2")//Dental Lab
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPriceList, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_BulkMapping, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, objLogin_Information.LoginLanguageID,true,Convert.ToInt32(cmbPriceListType.SelectedValue));
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProduct, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, "BulkPriceListMapping_Product");
                cmbPriceList.SelectedIndex = 0;
                cmbProduct.SelectedIndex = 0;
                lblProdcut.Text = "Product Code & Price";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
            }
            else if(cmbPriceListType.SelectedValue == "1" || cmbPriceListType.SelectedValue == "3")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPriceList, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_BulkMapping, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, objLogin_Information.LoginLanguageID, true, Convert.ToInt32(cmbPriceListType.SelectedValue));
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProduct, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, "BulkPriceListMapping_Item");
                cmbPriceList.SelectedIndex = 0;
                cmbProduct.SelectedIndex = 0;
                lblProdcut.Text = "Item Code & Price";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
            }
            else
            {
                cmbPriceList.Items.Clear();
                cmbProduct.Items.Clear();
                lblProdcut.Text = "Product Code & Price";
            }
          

        }

        protected void cmbType_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if(cmbType.SelectedValue=="1")
            {
                HeaderID.Text = "Excel Uplaod";
                DivManual.Visible = false;
                DivExcel.Visible = true;
            }
            else
            {
                HeaderID.Text = "Update Price List Manualy";
                DivManual.Visible = true;
                DivExcel.Visible = false;
            }
        }
        protected void btnDownload_Click(object sender, EventArgs e)
        {
            cmbPriceListUplaodType.Enabled = false;
            dtpFromDate.Enabled = false;
            dtpToDate.Enabled = false;

            if (dtpFromDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide From Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                return;
            }
            if (dtpToDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide To Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpToDate);
                return;
            }
            int Result = DateTime.Compare(Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate));
            if (Result == 1)
            {
                ajxmngr.Alert("From date cannot be greather than To Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                return;
            }

          
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet PriceListDateWise_DataSet = new DataSet();
                DataTable PriceListDateWise_dt = new DataTable();
            try
            {
                PriceListDateWise_DataSet = objWS_ProductionPlanning.Search_PriceListDetail_DateWise(Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate),
                    Convert.ToInt32(cmbPriceListUplaodType.SelectedValue));
                PriceListDateWise_dt = PriceListDateWise_DataSet.Tables[0].Copy();
                ViewState["PriceListDateWise_DataSet"] = PriceListDateWise_DataSet;
                

                using (XLWorkbook wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add(PriceListDateWise_dt);
                    ws.Name = "UpdatePriceList";
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=UpdatePriceList.xlsx");
                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        wb.SaveAs(MyMemoryStream);
                        MyMemoryStream.WriteTo(Response.OutputStream);
                       // Response.Flush();
                        //HttpContext.Current.Response.End();
                        //Response.End();
                        HttpContext.Current.Response.Flush(); // Sends all currently buffered output to the client.
                        HttpContext.Current.Response.SuppressContent = true;  // Gets or sets a value indicating whether to send HTTP content to the client.
                        HttpContext.Current.ApplicationInstance.CompleteRequest(); // Causes ASP.NET to bypass all events and filtering in the HTTP pipeline chain of execution and directly execute the EndRequest event.
                    }
                }

            }
            catch (Exception ex)
            {

               
            }
                

           
           
            
        }
        protected void btnAttached_Click(object sender, EventArgs e)
        {

            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet ds_result = new DataSet();
            DataSet PriceListDateWise_DataSet = new DataSet();
           
            if (fuBtnUpload.HasFile == true)
            {
                string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                if (varFileExt.ToLower() == ".xlsx")
                {
                    string strFileName = fuBtnUpload.FileName;
                    string strFileType = varFileExt;
                    string strNewPath = string.Empty;

                    if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "UpdatePriceList")
                    {
                        ajxmngr.Alert("File name is not same as dowloaded file name.");
                        return;
                    }

                    strFileType = ".xlsx";//".xlsx";
                    strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 5) + ".xlsx";// ".xlsx";
                    fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                    strNewPath = Server.MapPath("~/Import/" + strFileName);

                    ViewState["strFileType"] = strFileType;
                    ViewState["strNewPath"] = strNewPath;

                    string varErrorMessage;
                    ds_result = objWS_ProductionPlanning.UpdatePriceListFromExcelFile(
                                (ViewState["strFileType"].ToString()), ViewState["strNewPath"].ToString(),
                                  Convert.ToInt32(cmbPriceListUplaodType.SelectedValue),
                                 out varErrorMessage
                               );

                    if (varErrorMessage == "")
                    {
                        ViewState["PriceList_UploadErrorDetails"] = ds_result;


                        if (ds_result != null && ds_result.Tables[1].Rows.Count > 0)
                        {
                            string varMessage = Convert.ToString(ds_result.Tables[1].Rows[0]["Message"]);

                            if (ds_result != null && Convert.ToBoolean(ds_result.Tables[1].Rows[0]["IsSuccess"]) == true)
                            {
                                lnkbtnViewErrorDetails.Visible = false;
                                ajxmngr.Alert(varMessage);
                            }
                            else
                            {
                                lnkbtnViewErrorDetails.Visible = true;
                                ajxmngr.Alert(varMessage);
                            }
                        }


                    }
                    else
                    {
                        ajxmngr.Alert(varErrorMessage);
                        return;
                    }


                }
                else
                {
                    ajxmngr.Alert("File type shoulb be .xslx");
                }
            }
            else
            {
                ajxmngr.Alert("File not found");
            }

        }

        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (ViewState["PriceList_UploadErrorDetails"] as DataSet).Tables[0];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }
        protected void grdUploadErrorDetails_ItemCommand(object source, GridCommandEventArgs e)
        {
            grdUploadErrorDetails.ExportSettings.FileName = "Error Details";
        }

        protected void btnExportToExcelError_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            ds = (ViewState["PriceList_UploadErrorDetails"] as DataSet);
            DataTable dt = new DataTable();
            dt = ds.Tables[0].Copy();

            using (XLWorkbook wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add(dt);
                ws.Name = "UpdatePriceList_Error";
                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=UpdatePriceList_Error.xlsx");
                using (MemoryStream MyMemoryStream = new MemoryStream())
                {
                    wb.SaveAs(MyMemoryStream);
                    MyMemoryStream.WriteTo(Response.OutputStream);
                    Response.Flush();
                    Response.End();
                }
            }
        }

        protected void ExceluploadbtnClear_Click(object sender, EventArgs e)
        {
            cmbPriceListUplaodType.Enabled = true;
            dtpFromDate.Enabled = true;
            dtpToDate.Enabled = true;
        }
    }
}