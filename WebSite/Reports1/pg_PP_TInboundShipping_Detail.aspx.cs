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
using BL_Common;
using OfficeOpenXml;

namespace DentaSoft.Reports1
{
    public partial class pg_PP_TInboundShipping_Detail : System.Web.UI.Page
    {

        #region Varible_Declaration
        const string pconst_grdJobCartInformation_Delete = "Delete";
        const string pconst_grdJobCartInformation_Edit = "Edit";
        const string pconst_grdJobCartInformation_ImressionDate = "Transactiondate";
        const string pconst_grdJobCartInformation_CustomerCode = "Code ";
        const string pconst_grdJobCartInformation_Customer = "Customer";
        const string pconst_grdJobCartInformation_CustomerID = "CustomerID";
        const string pconst_grdJobCartInformation_NumberOfCases = "NumberOfCustomers";
        const string pconst_grdJobCartInformation_TracingNo = "TracingNo";
        const string pconst_grdJobCartInformation_AttachedFile = "AttachedFile";
        const string pconst_grdJobCartInformation_AttachNewFile = "AttachNewFile";
        const string pconst_grdJobCartInformation_SendEmail = "MailSent";
        const string pconst_grdJobCartInformation_FileNames = "FileNames";
        const string pconst_grdJobCartInformation_FileName = "FileName";
        const string pconst_grdJobCartInformation_FilePath = "FilePath";
        const string pconst_grdJobCartInformation_BranchID = "BranchID";
        const string pconst_grdJobCartInformation_Transactionnumber = "Transactionnumber";
        const string pconst_grdJobCartInformation_Courier = "Courier";


        const int pconst_grdJobCartInformation_ColIndex_Delete = 0;
        const int pconst_grdJobCartInformation_ColIndex_Edit = 1;
        const int pconst_grdJobCartInformation_ColIndex_ImressionDate = 2;
        const int pconst_grdJobCartInformation_ColIndex_CustomerCode = 3;
        const int pconst_grdJobCartInformation_ColIndex_Customer = 4;
        const int pconst_grdJobCartInformation_ColIndex_CustomerID = 5;
        const int pconst_grdJobCartInformation_ColIndex_NumberOfCases = 6;
        const int pconst_grdJobCartInformation_ColIndex_TracingNo = 7;
        const int pconst_grdJobCartInformation_ColIndex_AttachedFile = 8;
        const int pconst_grdJobCartInformation_ColIndex_AttachNewFile = 9;
        const int pconst_grdJobCartInformation_ColIndex_SendEmail = 10;
        const int pconst_grdJobCartInformation_ColIndex_FileNames = 11;
        const int pconst_grdJobCartInformation_ColIndex_FileName = 12;
        const int pconst_grdJobCartInformation_ColIndex_FilePath = 13;
        const int pconst_grdJobCartInformation_ColIndex_BranchID = 14;
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["Page_PP_InboundShipping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["Page_PP_InboundShipping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion
        #region Clear_Page_Control
        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";

                if (ViewState["PP_TJobsEntry_Detail_DataSet"] != null)
                {
                    (ViewState["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    (ViewState["PP_TJobsEntry_Detail_DataSet"] as DataSet).AcceptChanges();
                    grdJobCartInformation.DataSource = (ViewState["PP_TJobsEntry_Detail_DataSet"] as DataSet);
                    grdJobCartInformation.DataBind();
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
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
                    //*** Screen wise changes for softwaresubcomponent
                    dtpStartingDate.SelectedDate = DateTime.Now.AddDays(-1).Date;
                    dtpEndingDate.SelectedDate = DateTime.Now;
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TInboundShippingDetail, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Page_PP_InboundShipping_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["Set_Edit_Delete_Column"] = true;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }
        #region GetDetails
        protected void btnGetDetails_Click(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (dtpStartingDate.SelectedDate == null || dtpEndingDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Provide Date Range");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                    return;
                }

                //if (!string.IsNullOrEmpty(hdfCustomerID.Value))
                //{
                BL_Common.Grid_Common_Function.Clear_Grid(grdJobCartInformation);
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Inbound_Shipping_Detail(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate), 0, "");
                ViewState["PP_TJobsEntry_Detail_DataSet"] = SQL_MyDataSet_Detail_Information; grdJobCartInformation.DataSource = SQL_MyDataSet_Detail_Information;
                grdJobCartInformation.VirtualItemCount = (ViewState["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
                grdJobCartInformation.Rebind();
                ViewState["Set_Edit_Delete_Column"] = true;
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
        #endregion

        protected void lnkbtnSendEmail_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                DataSet Db = new DataSet();
                Db = (DataSet)ViewState["PP_TJobsEntry_Detail_DataSet"];
                DateTime varTransactiondate;
                int varCustomerID, varNumberOfCases;
                string varTracingNo, varCustomercode, varCourier;
                Boolean varMailSent;
                int varSituationID = 1;
                string folderPath = "";
                string FileName1 = "";
                DataSet serverFolderPath;
                string CompleteFileName = "";



                varTransactiondate = Convert.ToDateTime((item[pconst_grdJobCartInformation_ImressionDate].Controls[0] as TextBox).Text);
                varCustomerID = Convert.ToInt32((item[pconst_grdJobCartInformation_CustomerID].Controls[0] as RadNumericTextBox).Text);
                varNumberOfCases = Convert.ToInt32((item[pconst_grdJobCartInformation_NumberOfCases].Controls[0] as TextBox).Text);
                varCourier = Convert.ToString((item[pconst_grdJobCartInformation_Courier].Controls[0] as TextBox).Text);

                varCustomercode = Convert.ToString((item[pconst_grdJobCartInformation_CustomerCode].Controls[0] as TextBox).Text);
                varTracingNo = (item[pconst_grdJobCartInformation_TracingNo].Controls[0] as TextBox).Text;
                // varFileName = (item[pconst_grdJobCartInformation_FileName].Controls[0] as TextBox).Text;
                // varFilePath = (item[pconst_grdJobCartInformation_FilePath].Controls[0] as TextBox).Text;
                varTracingNo = (item[pconst_grdJobCartInformation_TracingNo].Controls[0] as TextBox).Text;
                varMailSent = Convert.ToBoolean((item[pconst_grdJobCartInformation_SendEmail].Controls[0] as CheckBox).Checked);


                DataSet SQL_MyDataSet = new DataSet();
                SQL_MyDataSet = new BL_Common.Form_Common_Method().Inbound_Shipping_Detail(Convert.ToInt32(varCustomerID), Convert.ToDateTime(varTransactiondate), Convert.ToDateTime(dtpEndingDate.SelectedDate), 1, varTracingNo);

                if (SQL_MyDataSet.Tables[0].Rows.Count > 0)
                {

                    serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.InboundShippingDocument);
                    folderPath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();

                    FileName1 = varTransactiondate.ToString("dd-MM-yyyy") + "_" + varCustomercode;

                    CompleteFileName = folderPath + FileName1 + ".xlsx";
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    var existingFile = new FileInfo(CompleteFileName);
                    if (existingFile.Exists)
                        existingFile.Delete();

                    using (ExcelPackage pck = new ExcelPackage(existingFile))
                    {
                        if (pck.Workbook.Worksheets[FileName1] == null)
                        {
                            SQL_MyDataSet.Tables[0].TableName = varCustomercode;
                            ExcelWorksheet ws = pck.Workbook.Worksheets.Add(SQL_MyDataSet.Tables[0].TableName);
                            ws.Cells["A1"].LoadFromDataTable(SQL_MyDataSet.Tables[0], true);
                            ws.View.FreezePanes(2, 2);

                            pck.SaveAs(new FileInfo(CompleteFileName));
                        }
                    }
                }

                new BL_Common.Form_Common_Method().insert_TInboundShipping(varTransactiondate, varCustomerID, varTracingNo, FileName1, CompleteFileName, varMailSent, varSituationID);
                varSendEmailFlag = 1;

                ViewState["Set_Edit_Delete_Column"] = true;
                SaveDocument_File(FileName1 + ".xlsx", folderPath, varTransactiondate, varTracingNo, varCourier, varNumberOfCases);
                btnGetDetails_Click(null, null);
                ajxmngr.Alert("Mail has been Send Successfully.");
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void SaveDocument_File(string filename, string filepath, DateTime varTransactiondate, string varTracingNo, string varCourier, int varNumberOfCases)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            Document_FilesDTO documentFilesDTO = new Document_FilesDTO();
            Guid emailAttachmentID;
            if (filename != null && filename != "")
            {
                documentFilesDTO.DocumentID = Convert.ToInt32(0);
                documentFilesDTO.VersionNumber = 1;
                documentFilesDTO.RelatedVersionID = 1;
                documentFilesDTO.RelatedVersionNumber = 1;
                documentFilesDTO.FolderId = (int)BL_Common.Common.Enum_FolderID.InboundShippingDocument;
                documentFilesDTO.StatusID = 1;
                documentFilesDTO.Description = null;
                documentFilesDTO.FileName = filename.Substring(0, filename.LastIndexOf("."));
                documentFilesDTO.VirtualFilePath = null;
                documentFilesDTO.PhysicalFilePath = filepath;
                documentFilesDTO.CreatedBy = objLogin_Information.LoginUser;
                documentFilesDTO.CreatedOn = objLogin_Information.ServerDate;
                documentFilesDTO.LastUpdatedBy = objLogin_Information.LoginUser;
                documentFilesDTO.LastUpdatedOn = DateTime.Now;
                documentFilesDTO.IsDeleted = Convert.ToBoolean(false);
                documentFilesDTO.PublishOn = DateTime.Now;
                documentFilesDTO.ExpirationOn = DateTime.Now;
                documentFilesDTO.FileSize = "0";
                documentFilesDTO.FileType = filename.Substring(filename.LastIndexOf('.') + 1).ToLower();
                documentFilesDTO.UploadedFileName = filename;
                documentFilesDTO.TransactionNumber = "ISD";

                emailAttachmentID = Guid.NewGuid();
                documentFilesDTO.EmailAttachmentsID = emailAttachmentID;

                new BL_Common.Form_Common_Method().SaveDocumentFiles(documentFilesDTO);


                SendMail(emailAttachmentID, varTransactiondate, varTracingNo, varCourier, varNumberOfCases);
            }
            else
            {
                emailAttachmentID = Guid.Empty;
                SendMail(emailAttachmentID, varTransactiondate, varTracingNo, varCourier, varNumberOfCases);
            }
        }

        protected void SendMail(Guid emailAttachmentID, DateTime varTransactiondate, string varTracingNo, string varCourier, int varNumberOfCases)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet JobDelivery_Detail_DataSet;
            JobDelivery_Detail_DataSet = (ViewState["PP_TJobsEntry_Detail_DataSet"] as DataSet);

            int varSoftwareSubComponentID = (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TInboundShippingDetail;

            //DateTime dt = Convert.ToDateTime(dtpJobDate.SelectedDate);
            //string InvoiceDate = dt.ToShortDateString();

            //DataView view = new DataView(JobDelivery_Detail_DataSet.Tables[0]);
            //DataTable distinctValues = view.ToTable(true, "JobEntryNo");

            // string varCount = NumbersToWords(distinctValues.Rows.Count);

            if (JobDelivery_Detail_DataSet != null)
            {
                string EmailMessageTemplate = string.Empty;
                EmailMessageTemplate = "<table><tr>	<td>Hello,<td></tr><tr> <td><br/></td><tr/><tr> <td>We have received shipment with " + varCourier + " AWB no. " + varTracingNo + ". Date " + varTransactiondate.ToString("dd/MM/yyyy") + " Total " + varNumberOfCases.ToString() + " cases.<td></tr><tr> <td>Thanks.<td></tr></table><br><b>This is an auto generated email, please reach us with Support@laxmidental.com.</b><br>";
                BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();

                objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
                objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
                objEmailTransactionDTO.EmailCC = "";
                objEmailTransactionDTO.EmailBcc = "";
                objEmailTransactionDTO.Subject = "Inbound Shipment Detail";
                objEmailTransactionDTO.MessageText = EmailMessageTemplate;
                objEmailTransactionDTO.ScheduledOn = Convert.ToDateTime(objLogin_Information.ServerDate);
                objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                objEmailTransactionDTO.Status = 0;
                objEmailTransactionDTO.EmailTypeID = 1;
                objEmailTransactionDTO.SituationCode = (short)varSoftwareSubComponentID;
                objEmailTransactionDTO.OrganisationUnitID = objLogin_Information.LoginOrganizationUnitID;
                objEmailTransactionDTO.SituationDescription = "Inbound Shipment Detail";
                objEmailTransactionDTO.TransactionNumber = "ISD";
                objEmailTransactionDTO.CustomerID = Convert.ToInt32(JobDelivery_Detail_DataSet.Tables[0].Rows[0]["CustomerID"]);
                objEmailTransactionDTO.BranchID = Convert.ToInt32(JobDelivery_Detail_DataSet.Tables[0].Rows[0]["BranchID"]);
                objEmailTransactionDTO.JobEntryNo = "";
                objEmailTransactionDTO.EmailAttachmentsID = emailAttachmentID;
                objEmailTransactionDTO.DoctorID = 0;
                objEmailTransactionDTO.IsManual = true;
                BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO, null);

            }
        }
        public static string NumbersToWords(int inputNumber)
        {
            int inputNo = inputNumber;

            if (inputNo == 0)
                return "Zero";

            int[] numbers = new int[4];
            int first = 0;
            int u, h, t;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            if (inputNo < 0)
            {
                sb.Append("Minus ");
                inputNo = -inputNo;
            }

            string[] words0 = {"" ,"One ", "Two ", "Three ", "Four ",
            "Five " ,"Six ", "Seven ", "Eight ", "Nine "};
            string[] words1 = {"Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ",
            "Fifteen ","Sixteen ","Seventeen ","Eighteen ", "Nineteen "};
            string[] words2 = {"Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ",
            "Seventy ","Eighty ", "Ninety "};
            string[] words3 = { "Thousand ", "Lakh ", "Crore " };

            numbers[0] = inputNo % 1000; // units
            numbers[1] = inputNo / 1000;
            numbers[2] = inputNo / 100000;
            numbers[1] = numbers[1] - 100 * numbers[2]; // thousands
            numbers[3] = inputNo / 10000000; // crores
            numbers[2] = numbers[2] - 100 * numbers[3]; // lakhs

            for (int i = 3; i > 0; i--)
            {
                if (numbers[i] != 0)
                {
                    first = i;
                    break;
                }
            }
            for (int i = first; i >= 0; i--)
            {
                if (numbers[i] == 0) continue;
                u = numbers[i] % 10; // ones
                t = numbers[i] / 10;
                h = numbers[i] / 100; // hundreds
                t = t - 10 * h; // tens
                if (h > 0) sb.Append(words0[h] + "Hundred ");
                if (u > 0 || t > 0)
                {
                    if (h > 0 || i == 0)
                        if (t == 0)
                            sb.Append(words0[u]);
                        else if (t == 1)
                            sb.Append(words1[u]);
                        else
                            sb.Append(words2[t - 2] + words0[u]);
                }
                if (i != 0) sb.Append(words3[i - 1]);
            }
            return sb.ToString().TrimEnd();
        }

        #region CustomerCode
        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                    ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(),
                    false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0);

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
        }
        #endregion
        protected void btnViewFile_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton imgbtnview = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
                string varFileType = "";

                if (ViewState["PP_TJobsEntry_Detail_DataSet"] != null && (ViewState["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Rows.Count > 0 && item.ItemIndex != -1)
                {
                    //byte[] varImage = null;
                    string filepath = Convert.ToString((ViewState["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FilePath"]);
                    string filename = Convert.ToString((ViewState["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileName"]);
                    string ImageFile = filepath + filename;

                    //byte[] byteImage = GetBytesFromImage(ImageFile);

                    //varImage = byteImage;

                    varFileType = filename.Substring(filename.LastIndexOf('.') + 1);
                    viewPage(ImageFile, varFileType);
                }
                else
                {
                    ajxmngr.Alert("File cannot be viewed at this stage, please save row first");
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
            else
            {
                ajxmngr.Alert("File not available to download.");
            }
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

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["PP_TJobsEntry_Dataset_Detail"];
                }
            }
        }
        protected void lnkbtnFile_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            string FileName = imgbtnview.Text;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + FileName + "',2);", true);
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
        #region RdwinClose
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (varSearchComponent[1] == "5")
            {
                GridItemEventArgs e1 = (GridItemEventArgs)Session["PP_TJobsEntry_Dataset_Detail"];
                if (e1 != null)
                {
                    ((e1.Item as GridEditableItem)["FileName"].Controls[0] as TextBox).Text = Convert.ToString(Session["FileName"]);
                    ((e1.Item as GridEditableItem)["FilePath"].Controls[0] as TextBox).Text = Convert.ToString(Session["FilePath"]);
                    ((e1.Item as GridEditableItem)["FileNames"].FindControl("btnViewFile") as LinkButton).Text = Convert.ToString(Session["FileName"]);

                    (ViewState["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Rows[e1.Item.ItemIndex]["FileName"] = Convert.ToString(Session["FileName"]);
                    (ViewState["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Rows[e1.Item.ItemIndex]["FilePath"] = Convert.ToString(Session["FilePath"]);
                    hdfSoftwareSubComponentID.Value = "";
                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdJobCartInformation.ID.ToString(), false);
                }
            }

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TInboundShippingDetail);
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
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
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
                                                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefCustomerCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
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
        #endregion
        #region grid
        protected void grdJobCartInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdJobCartInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdJobCartInformation, (ViewState["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0], pconst_grdJobCartInformation_Edit, pconst_grdJobCartInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }
        protected void grdJobCartInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["PP_TJobsEntry_Dataset_Detail"] = e;
            }
        }
        protected void grdJobCartInformation_ItemCommand(object source, GridCommandEventArgs e)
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

                Update_Single_Row_In_Dataset(e);
                ViewState["Set_Edit_Delete_Column"] = true;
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
                        grdJobCartInformation.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdJobCartInformation.EditItems.Count != 0 || grdJobCartInformation.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobsEntry_Detail_DataSet"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobsEntry_Detail_DataSet"];
                ViewState["PP_TJobsEntry_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
            }

        }
        protected void grdJobCartInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdJobCartInformation.DataSource = (ViewState["PP_TJobsEntry_Detail_DataSet"] as DataSet);
            }
        }
        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobsEntry_Detail_DataSet"];
                    DataRow DataSet_Row = null;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdJobCartInformation.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdJobCartInformation.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                        }
                    }
                    if (e.Canceled == false)
                    {
                        if (e.Item.OwnerTableView.IsItemInserted)
                        {
                            if (e.Item.OwnerGridID == grdJobCartInformation.ID)
                            {
                                DataSet_Row[pconst_grdJobCartInformation_Delete] = false;
                                DataSet_Row[pconst_grdJobCartInformation_Edit] = false;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                            }
                            ViewState["PP_TJobsEntry_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            grdJobCartInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                        }
                        else
                        {
                            if (e.Item.OwnerGridID == grdJobCartInformation.ID)
                            {
                                DataSet_Row[pconst_grdJobCartInformation_Edit] = true;
                            }
                            ViewState["PP_TJobsEntry_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                        }
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdJobCartInformation.Items.Count + " );", true);
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobsEntry_Detail_DataSet"];
                    if (e.Item.OwnerGridID == grdJobCartInformation.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdJobCartInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdJobCartInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdJobCartInformation_Delete].ToString()));
                    }
                    ViewState["PP_TJobsEntry_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        byte varSendEmailFlag = 0;

        protected void grdJobCartInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdJobCartInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdJobCartInformation, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                if (varSendEmailFlag == 1)
                {
                    (item[pconst_grdJobCartInformation_FileNames].FindControl("btnUploadFile") as LinkButton).Enabled = false;
                    (item[pconst_grdJobCartInformation_FileNames].FindControl("lnkbtnSendEmail") as LinkButton).Enabled = false;
                }
                if ((item[pconst_grdJobCartInformation_SendEmail].Controls[0] as CheckBox).Checked == true)
                {
                    (item[pconst_grdJobCartInformation_FileNames].FindControl("btnUploadFile") as LinkButton).Enabled = false;
                    (item[pconst_grdJobCartInformation_FileNames].FindControl("lnkbtnSendEmail") as LinkButton).Enabled = false;
                }
            }
        }
        protected void grdJobCartInformation_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            ViewState["ItemInformation_Edit_Row"] = true;
            grdJobCartInformation.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobCartInformation);
        }
        #endregion
        protected void grdJobCartInformation_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {

            GridBoundColumn boundColumn = e.Column as GridBoundColumn;
            //boundColumn.DataFormatString = "{0:d}";

        }
    }
}
