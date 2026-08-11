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
using Ionic.Zip;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Net;

namespace DentaSoft.Reports
{
    public partial class pg_pp_MergeInvoice : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const string pconst_grd_Select = "Select";

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                try
                {
                    ViewState["MergeInvoiceInformation_Edit_Row"] = true;
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MerageInvoice, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MerageInvoice_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    dtpInvoiceDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    hlnkHelp.Enabled = false;
                    btnBulkEmailSend.Enabled = false;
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

                        }
                    }
                    break;
            }
        }


        #region GetDetail
        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();


            if (dtpInvoiceDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                return;

            }
            DataSet ds = new DataSet();

            ds = objWS_ProductionPlanning.Show_PP_MerageInvoice(Convert.ToDateTime(dtpInvoiceDate.SelectedDate), 0, 0);
            ViewState["MergeInvoiceInformation_Edit_Row"] = true;
            Session["PP_MergeInvoiceCustomer_Detail_DataSet"] = ds;
            grdMergeInvoiceCustomerDetail.DataSource = Session["PP_MergeInvoiceCustomer_Detail_DataSet"];
            grdMergeInvoiceCustomerDetail.VirtualItemCount = (Session["PP_MergeInvoiceCustomer_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
            grdMergeInvoiceCustomerDetail.Rebind();

            if (ds.Tables[0].Rows.Count != 0)
            {
                int results = ds.Tables[0].AsEnumerable().Where(x => x.Field<string>("MergeFilePath") == "").Count();
                if (results == 0)
                {
                    btnBulkEmailSend.Enabled = true;
                }
                else
                {
                    btnBulkEmailSend.Enabled = false;
                }
            }

            
        }
        #endregion


        protected void grdMergeInvoiceCustomerDetail_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdMergeInvoiceCustomerDetail.DataSource = (Session["PP_MergeInvoiceCustomer_Detail_DataSet"] as DataSet);
            }
        }






        protected void lnkbtnTotalCount_Click(object sender, EventArgs e)
        {
           

            GridEditableItem varGridEditableItem = (sender as LinkButton).NamingContainer as GridEditableItem;
           

            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet ds = new DataSet();
            if ((sender as LinkButton).Text == "0")
            {
                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdMergeInvoiceCustomerDetail);
                return;
            }
            int varCustomerID = 0;

            varCustomerID = Convert.ToInt32((varGridEditableItem["CustomerID"].Controls[0] as RadNumericTextBox).Text);

            ds = objWS_ProductionPlanning.Show_PP_MerageInvoice(Convert.ToDateTime(dtpInvoiceDate.SelectedDate), varCustomerID, 1);
            //tltpInvoiceDetails.Height = 500;
            //tltpInvoiceDetails.Width = 800;
            Session["PP_MergeInvoice_Detail_DataSet"] = ds;

            grdMergeInvoiceDetail.DataSource = Session["PP_MergeInvoice_Detail_DataSet"];
            grdMergeInvoiceDetail.DataBind();
            tltpInvoiceDetails.Show();
        }


        //protected void lnkbtnMergeFilePath_Click(object sender, EventArgs e)
        //{
        //    LinkButton imgbtnview = sender as LinkButton;
        //    GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
        //    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
        //    DataSet ds = new DataSet();
        //    if ((sender as LinkButton).Text == "0")
        //    {
        //        ajxmngr.Alert("Nothing to display");
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdMergeInvoiceCustomerDetail);
        //        return;
        //    }
        //    string varMergeFilePath = "";

        //    varMergeFilePath = Convert.ToString((sender as LinkButton).Text);
        //    if(varMergeFilePath !="")
        //    {
        //        //WebClient User = new WebClient();
        //        //Byte[] FileBuffer = User.DownloadData(varMergeFilePath);
        //        //if(FileBuffer != null)
        //        //{
        //            Response.ContentType = "application/pdf";
        //            Response.AddHeader("content-lenghth", FileBuffer.Length.ToString());
        //            Response.BinaryWrite(FileBuffer);

        //        //}
        //    }


        //}




        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();


            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MergeInvoiceCustomer_Detail_DataSet"];
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                for (int i = 0; i < grdMergeInvoiceCustomerDetail.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select] = (grdMergeInvoiceCustomerDetail.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;



                }

                Session["PP_MergeInvoiceCustomer_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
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


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["PP_MergeInvoiceCustomer_Detail_DataSet"] as DataSet).Tables[0], pconst_grd_Select) == false)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                grdMergeInvoiceCustomerDetail.Focus();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Page.IsValid)
                {
                    Update_Into_Detail_DataSet();
                    //Saving_Validation();
                    if (dtpInvoiceDate.SelectedDate == null)
                    {
                        ajxmngr.Alert("Please Provide Date");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                        return;

                    }
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        ReportDocument myReportDocument = new ReportDocument();
                        var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerInvoice);
                        string serverPhysicalFilePath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();

                        if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["PP_MergeInvoiceCustomer_Detail_DataSet"] != null))
                        {
                            try
                            {
                                for (int i = 0; i < (Session["PP_MergeInvoiceCustomer_Detail_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                                {
                                    bool Select = Convert.ToBoolean((Session["PP_MergeInvoiceCustomer_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Select"]);
                                    int CustomerID = Convert.ToInt32((Session["PP_MergeInvoiceCustomer_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["CustomerID"]);
                                    string CustomerCode = (Session["PP_MergeInvoiceCustomer_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["CustomerCode"].ToString();
                                    string varTransactionnumber = (Session["PP_MergeInvoiceCustomer_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Transactionnumber"].ToString();
                                    if (Select == true)
                                    {
                                        ExporttoDisk_Bulk(Convert.ToDateTime(dtpInvoiceDate.SelectedDate), CustomerID, varTransactionnumber, myReportDocument, serverPhysicalFilePath);
                                        MergeFile(Convert.ToDateTime(dtpInvoiceDate.SelectedDate), CustomerID, varTransactionnumber, serverPhysicalFilePath, CustomerCode);
                                    }
                                }

                                ajxmngr.Alert("Invoice Merge Successfully");
                                btnGetDetail_Click(null, null);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                                return;
                            }
                            catch (Exception ex)
                            {
                                ajxmngr.Alert(ex.Message);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                            }





                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
            }
        }

        private void ExporttoDisk_Bulk(DateTime varTransactionDate, int varCustomerID, string varTransactionnumber,
            ReportDocument myReportDocument, string serverPhysicalFilePath)

        {
            try
            {


                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;


                string FilePath = string.Empty;
                string Directory = string.Empty;
                string Merge_FilePath = string.Empty;

                myReportDocument = new ReportDocument();
                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_TCustomerInvoice_Merge.rpt"));

                myReportDocument = objWS_ProductionPlanning.Export_RPT_PP_CustomerInvoice_Merge(Session, this, myReportDocument,
                  varCustomerID, Convert.ToDateTime(varTransactionDate));

                myReportDocument.Refresh();


                FilePath = serverPhysicalFilePath + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + varTransactionDate.ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + varTransactionnumber.ToString().ToUpper() + ".PDF";

                Directory = serverPhysicalFilePath + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + varTransactionDate.ToString("dd-MM-yyyy") + "/" + "Standard";

                if (File.Exists(FilePath))
                    File.Delete(FilePath);

                if (!System.IO.Directory.Exists(Directory))
                {
                    System.IO.Directory.CreateDirectory(Directory);
                }

                myReportDocument.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, FilePath);

                varError_Number = objWS_ProductionPlanning.PP_TCustomerInvoice_Merge_Insert(varCustomerID, varTransactionDate, FilePath, "", 0, "", "");

                if (varError_Number != 0)
                {
                    ajxmngr.Alert("Insert Fail");
                }


                objWS_ProductionPlanning.Dispose();
                myReportDocument.Close();
                myReportDocument.Dispose();


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void MergeFile(DateTime varTransactionDate, int varCustomerID, string varTransactionnumber, string serverPhysicalFilePath,
            string Code)
        {

            DataSet ds = new DataSet();
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            ds = objWS_ProductionPlanning.Show_PP_MerageInvoice(varTransactionDate, varCustomerID, 2);
            int varError_Number = 0;

            string varFileNames = "", FilePath = "", Merge_FilePath = "", FileName = "", Transactionnumber = "";

            Transactionnumber = Code + "_" + varTransactionDate.ToString("dd_MM") + "_Merge";
            //FileName = varTransactionnumber.ToString().ToUpper() + "_" + DateTime.Now.ToString("yyyyMMddhh:mm:ss");
            FileName = varTransactionnumber.ToString().ToUpper() + "_" + DateTime.Now.ToString("yyyyMMddhhmmss");
            Merge_FilePath = serverPhysicalFilePath + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + varTransactionDate.ToString("dd-MM-yyyy") + "/" + "Standard" + "/" + FileName + ".PDF";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                FilePath = Convert.ToString(ds.Tables[0].Rows[i]["FilePath"]);

                varFileNames = varFileNames + "," + FilePath;

            }

            if (File.Exists(Merge_FilePath))
                File.Delete(Merge_FilePath);

            MergePDFs(Merge_FilePath, varFileNames.Substring(1));
            varError_Number = objWS_ProductionPlanning.PP_TCustomerInvoice_Merge_Insert(varCustomerID, varTransactionDate, FilePath, Merge_FilePath, 0,
                FileName, Transactionnumber
                );

            if (varError_Number != 0)
            {
                ajxmngr.Alert("Insert Fail");
            }
        }

        private void MergePDFs(string outPutFilePath, string filesPath)
        {
            List<PdfReader> readerList = new List<PdfReader>();
            string[] filesPath1 = filesPath.Split(',');
            foreach (var File in filesPath1)
            {
                PdfReader pdfReader = new PdfReader(File);
                readerList.Add(pdfReader);
            }

            //Define a new output document and its size, type
            Document document = new Document(PageSize.A4, 0, 0, 0, 0);
            //Create blank output pdf file and get the stream to write on it.
            PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(outPutFilePath, FileMode.Create));
            document.Open();

            foreach (PdfReader reader in readerList)
            {
                for (int i = 1; i <= reader.NumberOfPages; i++)
                {
                    PdfImportedPage page = writer.GetImportedPage(reader, i);
                    document.Add(iTextSharp.text.Image.GetInstance(page));
                }
            }
            document.Close();
        }

        protected void btnBulkEmailSend_Click(object sender, EventArgs e)
        {
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);



            if (dtpInvoiceDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                return;

            }




            try
            {

                bool varIsManual = true;
                DataSet SendMergeinvoiceEmail_DS = new DataSet();
                SendMergeinvoiceEmail_DS = objWS_ProductionPlanning.Show_PP_MerageInvoice(Convert.ToDateTime(dtpInvoiceDate.SelectedDate), 0, 3);
                for (int i = 0; i < SendMergeinvoiceEmail_DS.Tables[0].Rows.Count; i++)
                {

                    int varCustomerID = Convert.ToInt32(SendMergeinvoiceEmail_DS.Tables[0].Rows[i]["CustomerID"]);
                    string varCustomerCode = SendMergeinvoiceEmail_DS.Tables[0].Rows[i]["CustomerCode"].ToString();
                    int varOrganizationUnitID = Convert.ToInt32(SendMergeinvoiceEmail_DS.Tables[0].Rows[i]["OrganizationUnitID"]);
                    int varCustomerBranchID = Convert.ToInt32(SendMergeinvoiceEmail_DS.Tables[0].Rows[i]["CustomerBranchID"]);
                    string varMergeFilePath = SendMergeinvoiceEmail_DS.Tables[0].Rows[i]["MergeFilePath"].ToString();

                    string varCC_Email_ID = SendMergeinvoiceEmail_DS.Tables[0].Rows[i]["CC_Email_ID"].ToString();
                    string varCC_PhoneNo = SendMergeinvoiceEmail_DS.Tables[0].Rows[i]["CC_PhoneNo"].ToString();
                    string varOU = SendMergeinvoiceEmail_DS.Tables[0].Rows[i]["OU"].ToString();
                    DateTime varTransactionDate = Convert.ToDateTime(SendMergeinvoiceEmail_DS.Tables[0].Rows[i]["TransactionDate"]);
                    decimal varNetAmountINR = Convert.ToDecimal(SendMergeinvoiceEmail_DS.Tables[0].Rows[i]["NetAmountINR"]);
                    string varTransactionnumber = SendMergeinvoiceEmail_DS.Tables[0].Rows[i]["Transactionnumber"].ToString();
                    string varFileName = SendMergeinvoiceEmail_DS.Tables[0].Rows[i]["FileName"].ToString();




                    string varPassword = Guid.NewGuid().ToString();

                    BL_Common.Document_FilesDTO documentFilesDTO = new BL_Common.Document_FilesDTO();

                    documentFilesDTO.DocumentID = 0;
                    documentFilesDTO.VersionNumber = 1;
                    documentFilesDTO.RelatedVersionID = 1;
                    documentFilesDTO.RelatedVersionNumber = 1;
                    documentFilesDTO.FolderId = (int)BL_Common.Common.Enum_FolderID.CustomerInvoice;
                    documentFilesDTO.StatusID = 1;
                    documentFilesDTO.Description = null;
                    documentFilesDTO.FileName = varFileName.ToUpper();
                    documentFilesDTO.VirtualFilePath = null;
                    documentFilesDTO.PhysicalFilePath = varMergeFilePath;
                    documentFilesDTO.CreatedBy = objLogin_Information.LoginUser;
                    documentFilesDTO.CreatedOn = objLogin_Information.ServerDate;
                    documentFilesDTO.LastUpdatedBy = objLogin_Information.LoginUser;
                    documentFilesDTO.LastUpdatedOn = DateTime.Now;
                    documentFilesDTO.IsDeleted = false;
                    documentFilesDTO.PublishOn = DateTime.Now;
                    documentFilesDTO.ExpirationOn = DateTime.Now;
                    documentFilesDTO.FileSize = "0";
                    documentFilesDTO.FileType = "PDF";
                    documentFilesDTO.UploadedFileName = varFileName.ToUpper();
                    documentFilesDTO.TransactionNumber = varTransactionnumber;
                    Guid emailAttachmentID = Guid.NewGuid();
                    documentFilesDTO.EmailAttachmentsID = emailAttachmentID;
                    documentFilesDTO.IsManual = varIsManual;

                    new BL_Common.Form_Common_Method().SaveDocumentFiles(documentFilesDTO);
                    string varEmailIDPhoneNumber = "";
                    varEmailIDPhoneNumber = objWS_ProductionPlanning.fn_Set_EmailSMSPhoneNo(
                   varCustomerID,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, varOrganizationUnitID, varCustomerBranchID);


                    SendMail(emailAttachmentID, varCustomerID, varCustomerBranchID, varCustomerCode, varOrganizationUnitID, objLogin_Information.LoginCompany,
                        varNetAmountINR, varEmailIDPhoneNumber, varIsManual, varCC_PhoneNo, varCC_Email_ID, varTransactionnumber);

                    //SendSMS(varCustomerID, varCustomerBranchID, varInvoiceNo, varOrganizationUnitID, varOU, varTransactionDate, varNetAmountINR, varEmailIDPhoneNumber, varPassword);

                    //}
                    objWS_ProductionPlanning.Dispose();


                }

                ajxmngr.Alert("Email and SMS Send Successfully");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                return;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
            }







        }



        protected void grdMergeInvoiceDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdMergeInvoiceDetail.DataSource = (Session["PP_MergeInvoice_Detail_DataSet"] as DataSet);
            }
        }

        protected void grdMergeInvoiceCustomerDetail_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdMergeInvoiceCustomerDetail_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdMergeInvoiceCustomerDetail.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdMergeInvoiceCustomerDetail.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void SendMail(Guid emailAttachmentID, int varCustomerID, int varCustomerBranchID, string varInvoiceNo, int varOrganizationUnitID, string varOU, Decimal varNetAmountINR, string varEmailIDPhoneNumber, bool IsManual, string varCC_PhoneNo, string varCC_Email_ID,
            string varTransactionnumber)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            short varSoftwareSubComponentID = (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice;
            DateTime dt = Convert.ToDateTime(dtpInvoiceDate.SelectedDate);
            string InvoiceDate = dt.ToShortDateString();
            string EmailMessageTemplate = string.Empty;
            EmailMessageTemplate = new BL_Common.Form_Common_Method().GetEmailMessageTextSender((short)varSoftwareSubComponentID);
            DataSet setupForOU = new DataSet();
            //setupForOU = new BL_Common.Form_Common_Method().select_Get_invoice_OU(varSoftwareSubComponentID, varInvoiceNo, null);
            //string varSETUPOUNAME = setupForOU.Tables[0].Rows[0]["Organizationunit"].ToString();
            //int varSETUPOUID = Convert.ToInt32(setupForOU.Tables[0].Rows[0]["InvoiceOUID"]);
            string varSETUPOUNAME = varOU;
            int varSETUPOUID = varOrganizationUnitID;
            if (!String.IsNullOrEmpty(EmailMessageTemplate))
            {
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                //string monthName = Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("MMM", System.Globalization.CultureInfo.InvariantCulture);
                // string yearname = Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("yyyy");
                string FullDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy");
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<mmm_year>>", FullDate); //monthName + "/" + yearname
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<amount>>", Math.Round(varNetAmountINR, 0).ToString());
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<OrganizationUnit>>", varSETUPOUNAME);//Vivek//varOU
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<ContactNo>>", varCC_PhoneNo);
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<EmailID>>", varCC_Email_ID);
            }
            //Database insertion code
            BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();

            objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
            objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
            objEmailTransactionDTO.EmailCC = "";
            objEmailTransactionDTO.EmailBcc = "";
            objEmailTransactionDTO.Subject = "Customer Invoice Email";
            objEmailTransactionDTO.MessageText = EmailMessageTemplate;
            objEmailTransactionDTO.ScheduledOn = Convert.ToDateTime(objLogin_Information.ServerDate);
            objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
            objEmailTransactionDTO.Status = 0;
            objEmailTransactionDTO.EmailTypeID = 1;
            objEmailTransactionDTO.SituationCode = varSoftwareSubComponentID;
            objEmailTransactionDTO.OrganisationUnitID = varSETUPOUID;//Vivek//varOrganizationUnitID;
            objEmailTransactionDTO.SituationDescription = "Customer Invoice";
            objEmailTransactionDTO.TransactionNumber = varTransactionnumber;
            objEmailTransactionDTO.CustomerID = varCustomerID;
            objEmailTransactionDTO.BranchID = varCustomerBranchID;
            objEmailTransactionDTO.JobEntryNo = "";
            objEmailTransactionDTO.EmailAttachmentsID = emailAttachmentID;
            objEmailTransactionDTO.DoctorID = 0;
            objEmailTransactionDTO.IsManual = IsManual;

            BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO, null);
            // update Document_Files with emailAttachmentID where 31 and transa/..
            //if (objemailtransactiondto.emailattachmentsid != null)
            //{
            //    bl_common.form_common_method.update_document_files(objemailtransactiondto, (int)bl_common.common.enum_folderid.customerinvoice, txtinvoiceno.text);
            //}           

        }
        private void SendSMS(int varCustomerID, int varCustomerBranchID, string varInvoiceNo, int varOrganizationUnitID, string varOU, DateTime varTransactionDate, Decimal varNetAmountINR, string varEmailIDPhoneNumber, string varPassword)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataSet setupForOU = new DataSet();
            //setupForOU = new BL_Common.Form_Common_Method().select_Get_invoice_OU((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, varInvoiceNo, null);
            //string varSETUPOUNAME = setupForOU.Tables[0].Rows[0]["Organizationunit"].ToString();
            //int varSETUPOUID = Convert.ToInt32(setupForOU.Tables[0].Rows[0]["InvoiceOUID"]);

            string varSETUPOUNAME = varOU;
            int varSETUPOUID = varOrganizationUnitID;

            short varSoftwareSubComponentID = (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice;
            // string SMSMessageTemplate = new BL_Common.Form_Common_Method().GetSMSMessageText(varSoftwareSubComponentID);
            string SMSMessageTemplate = new BL_Common.Form_Common_Method().GetAutoSMSEventMessageText(varSoftwareSubComponentID,
                varOrganizationUnitID);

            if (!String.IsNullOrEmpty(SMSMessageTemplate))
            {
                SMSMessageTemplate = SMSMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                //string monthName = varTransactionDate.ToString("MMM", System.Globalization.CultureInfo.InvariantCulture);
                //string yearname = varTransactionDate.ToString("yyyy");
                string FullDate = Convert.ToDateTime(dtpInvoiceDate.SelectedDate).ToString("dd-MM-yyyy");
                SMSMessageTemplate = SMSMessageTemplate.Replace("<<mmm_year>>", FullDate); //monthName + "/" + yearname
                SMSMessageTemplate = SMSMessageTemplate.Replace("<<amount>>", Math.Round(varNetAmountINR, 2).ToString());
                SMSMessageTemplate = SMSMessageTemplate.Replace("<<OrganizationUnit>>", varSETUPOUNAME);//vivek// varOU
                SMSMessageTemplate = SMSMessageTemplate.Replace("<<EmailID>>", varEmailIDPhoneNumber.Trim() == "" ? "NA" : varEmailIDPhoneNumber);
                //SMSMessageTemplate = SMSMessageTemplate.Replace("<<Passwrd>>", varPassword);

                BL_Common.SMSTransationDTO objSMSTransactionDTO = new BL_Common.SMSTransationDTO();
                objSMSTransactionDTO.TransactionNumber = varInvoiceNo;
                objSMSTransactionDTO.CustomerID = varCustomerID;
                objSMSTransactionDTO.OrganisationUnitID = varSETUPOUID;//vivek// varOrganizationUnitID;
                //objSMSTransactionDTO.MobileNumber = "7498479074";
                objSMSTransactionDTO.SituationDescription = "Customer Invoice";
                objSMSTransactionDTO.ScheduledOn = varTransactionDate;
                //objSMSTransactionDTO.SentOn = DateTime.Now;
                objSMSTransactionDTO.SMSTypeID = 1;
                objSMSTransactionDTO.MessageText = SMSMessageTemplate;//Get the message from SMS Template Table
                objSMSTransactionDTO.SentStatus = false;
                objSMSTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                objSMSTransactionDTO.SituationCode = varSoftwareSubComponentID;
                objSMSTransactionDTO.BranchID = varCustomerBranchID;
                objSMSTransactionDTO.JobEntryNo = "";
                objSMSTransactionDTO.DoctorID = 0;
                BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO, null);
            }


        }




        protected void grdMergeInvoiceCustomerDetail_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdMergeInvoiceCustomerDetail.Rebind();
        }

        protected void grdMergeInvoiceCustomerDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            //if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            //{
            //    GridEditableItem item = (GridEditableItem)e.Item;
            //    int ExportCount = Convert.ToInt32((item["ExportCount"].Controls[0] as TextBox).Text);
            //    int TotalCount = Convert.ToInt32((item["TotalCount"].Controls[0] as TextBox).Text);
            //    if (ExportCount == TotalCount)
            //    {
            //        (item["Select"].Controls[0] as CheckBox).Enabled = true;
            //    }
            //    else
            //    {
            //        (item["Select"].Controls[0] as CheckBox).Enabled = false;
            //    }


            //}            //if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            //{
            //    GridEditableItem item = (GridEditableItem)e.Item;
            //    int ExportCount = Convert.ToInt32((item["ExportCount"].Controls[0] as TextBox).Text);
            //    int TotalCount = Convert.ToInt32((item["TotalCount"].Controls[0] as TextBox).Text);
            //    if (ExportCount == TotalCount)
            //    {
            //        (item["Select"].Controls[0] as CheckBox).Enabled = true;
            //    }
            //    else
            //    {
            //        (item["Select"].Controls[0] as CheckBox).Enabled = false;
            //    }


            //}
        }

        //protected void grdMergeInvoiceCustomerDetail_ItemDataBound(object sender, GridItemEventArgs e)
        //{

        //    if (e.Item is GridEditableItem && e.Item.IsInEditMode)
        //    {
        //        GridEditableItem item = (GridEditableItem)e.Item;
        //        int ExportCount = Convert.ToInt32((item["ExportCount"].Controls[0] as TextBox).Text);
        //        int TotalCount = Convert.ToInt32((item["TotalCount"].Controls[0] as TextBox).Text);
        //        if (ExportCount == TotalCount)
        //        {
        //            (item["Select"].Controls[0] as CheckBox).Enabled = true;
        //        }
        //        else
        //        {
        //            (item["Select"].Controls[0] as CheckBox).Enabled = false;
        //        }


        //    }


        //}

        protected void grdMergeInvoiceCustomerDetail_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
           
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                int ExportCount = Convert.ToInt32((item["ExportCount"].Controls[0] as RadNumericTextBox).Text);
                int TotalCount = Convert.ToInt32((item["TotalCountNew"].Controls[0] as RadNumericTextBox).Text); 
                if (ExportCount == TotalCount)
                {
                    (item["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Enabled = true;
                    
                }
                else
                {
                    (item["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Enabled = false;
                }
            }
        }


        protected void grdMergeInvoiceCustomerDetail_PreRender(object sender, EventArgs e)
        {

            if ((bool)ViewState["MergeInvoiceInformation_Edit_Row"] == true)
            {
                for (int i = 0; i < grdMergeInvoiceCustomerDetail.Items.Count; i++)
                {
                    grdMergeInvoiceCustomerDetail.Items[i].Edit = true;
                }
                grdMergeInvoiceCustomerDetail.Rebind();
                ViewState["MergeInvoiceInformation_Edit_Row"] = false;
            }
            
        }

    }
}
  
    


