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

namespace DentaSoft.TicketManagement
{
    public partial class pg_tm_Email : System.Web.UI.Page
    {
        public List<System.Net.Mail.Attachment> viewStateAttachment
        {
            get { return Session["Attachments"] as List<System.Net.Mail.Attachment>; }
            set { Session["Attachments"] = value; }

        }
        WS_DentaSoft.WS_TicketManagement objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                try
                {
                    if ((Request["ViewOnlyEmail"] != null) && (Request["ViewOnlyEmail"] == "1"))
                    {
                        trEditorUploader.Visible = false;
                        trHeaderRow.Visible = true;
                        //Call SP to assign the values here usp_get_TM_TTicketRegister
                        string ImpressionNo = Request.QueryString["ImpNo"];
                        Get_TicketRegisterInfo(ImpressionNo);
                        if (ddlTicketNos.DataSource == null)
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Close", "alert('No ticket registeration found');var oWindow = GetRadWindow();oWindow.get_windowManager().getActiveWindow().Close();", true);


                    }
                    else
                    {
                        trHeaderRow.Visible = false;
                        if (Session["lblBody"] != null)
                        {
                            rdEmail.Content = Convert.ToString(Session["lblBody"]);
                            ViewState["CustomerID"] = Convert.ToInt32(Request["CustID"]);
                            ViewState["BranchID"] = Convert.ToInt32(Request["BranchID"]);
                            ViewState["DoctorID"] = Convert.ToInt32(Request["DoctorID"]);
                            ViewState["TransactionNumber"] = Convert.ToString(Request["TransNo"]);
                            ViewState["JobEntryNo"] = Convert.ToString(Request["JobEntryNo"]);
                            ViewState["EmailID"] = Convert.ToString(Request["EmailID"]);
                            ViewState["TicketRegisterID"] = Convert.ToInt32(Request["TicketRegisterID"]);
                            ViewState["ReferenceID"] = Convert.ToInt32(Request["ReferenceID"]);

                            Set_Grid_Value_From_DataSet(false);
                            string jscript = "function UploadComplete(){" + ClientScript.GetPostBackEventReference(LinkButton1, "") + "};";
                            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "FileCompleteUpload", jscript, true);


                            DataTable dt = new DataTable();
                            dt.Clear();
                            dt.Columns.Add("FileName", typeof(string));
                            dt.Columns.Add("FileType", typeof(string));
                            dt.Columns.Add("FileSize", typeof(string));
                            dt.Columns.Add("FileContent", typeof(byte[]));
                            dt.Columns.Add("Edit", typeof(bool));
                            dt.Columns.Add("Delete", typeof(bool));
                            dt.Columns.Add("TicketFileID", typeof(int));
                            dt.Columns.Add("PhysicalFilePath", typeof(string));
                            dt.Columns.Add("EmailAttachmentsID", typeof(Guid));
                            DataSet MyAttacahmentDataSet_Detail_Information = new DataSet();
                            MyAttacahmentDataSet_Detail_Information.Tables.Add(dt);
                            ViewState["PP_EmailAttachments_DataSet"] = MyAttacahmentDataSet_Detail_Information;

                            Session["PageNameForUploadFiles"] = "";
                            Session["PageID"] = "";
                        }
                    }                    

                    if (ViewState["EmailID"] != null)
                        UpdateEmailReadSTatus(Convert.ToInt32(ViewState["EmailID"]));
                }
                catch (Exception EX)
                {
                    ajxmngr.Alert(EX.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, rdReply);
                }
                finally
                {

                }
            }
        }

        private void UpdateEmailReadSTatus(int emailID)
        {
            if (emailID > 0)
            {
                new BL_Common.Form_Common_Method().Update_Auto_Email_Receiver(emailID);
            }
        }

        private void GetEmailBody(string TransactionNumber)
        {
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Sql_MyDataSet = objWS_TicketManagement.TM_TTicketRegister_Search(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration,
                    objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, 0, objLogin_Information.LoginReferenceID,
                    0,
                    0,
                    TransactionNumber,
                      objLogin_Information.NullDate,
                       0, 0, 0, "", 0, 0, 0, 0, 0, 0, "", true, false, objLogin_Information.NullDate, objLogin_Information.NullDate,
                       objLogin_Information.NullDate, objLogin_Information.NullDate, "", "", "", 0,"", 0, -1,0,0,0,0,"",out SQL_MyDataAdapter);

            txtImpressionNo.Text = Request["ImpNo"].ToString();
            txtOffice.Text = Sql_MyDataSet.Tables[0].Rows[0]["BranchCode"].ToString();
            rdEmail.Content = Sql_MyDataSet.Tables[0].Rows[0]["Body"].ToString();

            ViewState["CustomerID"] = Convert.ToInt32(Request["CustID"]);
            ViewState["BranchID"] = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[0]["BranchID"]);
            ViewState["TransactionNumber"] = TransactionNumber;
            ViewState["JobEntryNo"] = Sql_MyDataSet.Tables[0].Rows[0]["JobEntry"].ToString();
            ViewState["EmailID"] = Sql_MyDataSet.Tables[0].Rows[0]["EmailID"].ToString();
            ViewState["TicketRegisterID"] = Sql_MyDataSet.Tables[0].Rows[0]["TicketRegisterID"].ToString();
            ViewState["ReferenceID"] = Sql_MyDataSet.Tables[0].Rows[0]["ReferenceID"].ToString();

            Set_Grid_Value_From_DataSet(false);
        }

        protected void ddlTicketNos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlTicketNos.SelectedItem != null && ddlTicketNos.SelectedIndex > -1)
                GetEmailBody(ddlTicketNos.SelectedItem.Text);
        }

        private void Get_TicketRegisterInfo(string ImpressionNo)
        {
            //Call storeprocedure
            DataSet dsTicketRegInfo = new BL_Common.Form_Common_Method().Get_TicketRegisterInfo(ImpressionNo);
            if (dsTicketRegInfo != null && dsTicketRegInfo.Tables[0].Rows.Count > 0)
            {
                ddlTicketNos.DataSource = dsTicketRegInfo.Tables[0];
                ddlTicketNos.DataTextField = "TicketNo";
                ddlTicketNos.DataValueField = "TicketRegisterID";
                ddlTicketNos.DataBind();
                ViewState["ReferenceID"] = dsTicketRegInfo.Tables[0].Rows[0]["ReferenceID"];
                ddlTicketNos.Visible = true;

                GetEmailBody(ddlTicketNos.SelectedItem.Text);
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            //ArrayList varControlArrayList = new ArrayList();
            //string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenWindow1", "$(function(){alert('Hello Help');});", true);
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnReply_click(object sender, EventArgs e)
        {
            //SetImageAvailableNew();
            int varError_Number = 0;
            if (rdReply.Content == "")
            {
                ajxmngr.Alert("Please Provide some text");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnReply);
                return;
            }
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            Guid emailAttachmentID = Guid.Empty;
            if ((ViewState["PP_EmailAttachments_DataSet"] as DataSet) != null && (ViewState["PP_EmailAttachments_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
            {
                emailAttachmentID = Guid.NewGuid();
            }
            BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();
            objEmailTransactionDTO.EmailAttachmentsID = emailAttachmentID;
            objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
            objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
            objEmailTransactionDTO.EmailCC = "";
            objEmailTransactionDTO.EmailBcc = "";
            objEmailTransactionDTO.Subject = Convert.ToString(ViewState["JobEntryNo"]);
            objEmailTransactionDTO.MessageText = rdReply.Content + "<br />" + rdEmail.Content;
            objEmailTransactionDTO.ScheduledOn = objLogin_Information.ServerDate;
            objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
            objEmailTransactionDTO.Status = 0;//0:Not Sent; 1: Sent
            objEmailTransactionDTO.EmailTypeID = 2; // email reply from call center
            objEmailTransactionDTO.SituationCode = 9005;
            objEmailTransactionDTO.OrganisationUnitID = objLogin_Information.LoginOrganizationUnitID;
            objEmailTransactionDTO.SituationDescription = "Query Registration";
            objEmailTransactionDTO.TransactionNumber = Convert.ToString(ViewState["TransactionNumber"]);
            objEmailTransactionDTO.CustomerID = Convert.ToInt32(ViewState["CustomerID"]);
            objEmailTransactionDTO.BranchID = Convert.ToInt32(ViewState["BranchID"]);
            objEmailTransactionDTO.JobEntryNo = Convert.ToString(ViewState["JobEntryNo"]);
            objEmailTransactionDTO.DoctorID = Convert.ToInt32(ViewState["DoctorID"]);

            BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO,null);

            SaveFilesToServer(ViewState["PP_EmailAttachments_DataSet"] as DataSet, emailAttachmentID);

            varError_Number = objWS_TicketManagement.Save_Attachments_Information(
                (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration,
               Convert.ToInt32(ViewState["TicketRegisterID"]), Convert.ToInt32(ViewState["ReferenceID"]), objLogin_Information.LoginUserID, Convert.ToString(ViewState["TransactionNumber"]), ViewState["PP_EmailAttachments_DataSet"] as DataSet);



            #region Quick Email Sent - Vikash
            //try
            //{
            //BL_General.EmailDTO emailDTO = new BL_General.EmailDTO();
            //emailDTO.EmailTo = objEmailTransactionDTO.EmailFrom;
            //emailDTO.EmailToName = objEmailTransactionDTO.EmailFromName;
            //emailDTO.EmailCC = objEmailTransactionDTO.EmailCC;
            //emailDTO.EmailBCC = objEmailTransactionDTO.EmailBcc;
            //emailDTO.EmailFrom = objEmailTransactionDTO.EmailFrom;
            //emailDTO.EmailFromName = objEmailTransactionDTO.EmailFromName;
            //emailDTO.Subject = objEmailTransactionDTO.Subject;
            //emailDTO.MessageBody = objEmailTransactionDTO.MessageText;
            //emailDTO.Status = objEmailTransactionDTO.Status;
            //emailDTO.SentStatus = false;
            //emailDTO.IsBodyHtml = true;
            //if (objEmailTransactionDTO.EmailAttachmentsID != null && objEmailTransactionDTO.EmailAttachmentsID != Guid.Empty)
            //{
            //    emailDTO.Attachments = new List<System.Net.Mail.Attachment>();
            //    emailDTO.Attachments = viewStateAttachment;
            //}
            //string varErrorMsg;
            // bool sentStatus = new BL_General.EmailComponent().SendEmail(emailDTO, out varErrorMsg);

            //}
            //catch { }
            #endregion
            // rdReply.Content = "";
            ajxmngr.Alert("Reply sent");
            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnReply);
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Closeit();", true);
        }

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    #region Convert to Byte Image Vikash
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TicketAttachments_DataSet"];
                    if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow drow in SQL_MyDataSet_Detail_Information.Tables[0].Rows)
                        {
                            string path = Convert.ToString(drow["ImageFile"]);
                            string FileName = Convert.ToString(drow["FileName"]);
                            string CurrentMonth = Convert.ToDateTime(drow["CreatedOn"]).ToString("MMMM");
                            string CurrentYear = Convert.ToDateTime(drow["CreatedOn"]).ToString("yyyy");
                            path = path + CurrentYear + "/" + CurrentMonth + "/" + FileName;
                            byte[] byteImage = new BL_Common.AzureStorage().GetBytesFromFilePath(path);
                            drow["FileContent"] = byteImage;

                        }
                        ViewState["PP_TicketAttachments_DataSet"] = SQL_MyDataSet_Detail_Information;
                    }
                    #endregion
                    lblCount.Text = (ViewState["PP_TicketAttachments_DataSet"] as DataSet).Tables[0].Rows.Count + " attachements Record(s) Found";
                    grdAttachments.DataSource = (ViewState["PP_TicketAttachments_DataSet"] as DataSet);
                    grdAttachments.DataBind();
                    lblEmailFile.Text = (ViewState["PP_TicketAttachments_DataSet"] as DataSet).Tables[1].Rows.Count + " email file Record(s) Found";
                    grdEmlFiles.DataSource = (ViewState["PP_TicketAttachments_DataSet"] as DataSet).Tables[1];
                    grdEmlFiles.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

            }
        }
        //private byte[] GetBytesFromImage(string Path)
        //{
        //    byte[] photo = { 1, 2, 3 }; ;
        //    FileInfo myfile = new FileInfo(Path);
        //    if (myfile.Exists)
        //    {
        //        photo = File.ReadAllBytes(Path);
        //        return photo;
        //    }
        //    return photo;
        //}

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                SQL_MyDataSet_Detail_Information = objWS_TicketManagement.TM_TTicketRegister_Search_ReplyAttachments(
                 Convert.ToInt32(ViewState["EmailID"]), Convert.ToString(ViewState["JobEntryNo"]));
                ViewState["PP_TicketAttachments_DataSet"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }

        }

        protected void imgbtnDownload_Click(object sender, EventArgs e)
        {
            ImageButton imgbtnQuery = sender as ImageButton;
            var item = (RepeaterItem)imgbtnQuery.NamingContainer;
            Label lblPhysicalFilePath = (Label)grdAttachments.Items[item.ItemIndex].FindControl("lblPhysicalFilePath");

            Session["ImageContent"] = null;
            Session["ImageContent"] = lblPhysicalFilePath.Text;
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFilesInBrowser()", true);
        }
        protected void EmailimgbtnDownload_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnQuery = sender as LinkButton;
            var item = (RepeaterItem)imgbtnQuery.NamingContainer;
            Label lblPhysicalFilePath = (Label)grdEmlFiles.Items[item.ItemIndex].FindControl("Label1");

            Session["EmailContent"] = null;
            Session["EmailContent"] = lblPhysicalFilePath.Text;
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFilesInBrowser()", true);
        }

        #endregion

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            SetImageAvailableNew(HttpContext.Current);
        }
        private void SetImageAvailableNew(HttpContext context)
        {
            //Createing DataTable Structure          

            DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository"));
            FileInfo[] args = dinfo.GetFiles();
            string varFileName, varFileType;
            string varFileNameWithoutExtension;
            long varFileLength;

            for (int j = 0; j < args.Length; j++)
            {
                varFileName = args[j].Name;
                varFileLength = args[j].Length;
                varFileNameWithoutExtension = varFileName.Substring(0, varFileName.LastIndexOf('.'));
                varFileType = varFileName.Substring(varFileName.LastIndexOf('.') + 1);
                string varFilePath = Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository");
                BinaryReader binReader = new BinaryReader(args[j].Open(FileMode.Open));
                byte[] varImageArray = new byte[varFileLength];
                int varResult = binReader.Read(varImageArray, 0, (int)varFileLength);

                DataRow dr_NewRow = (ViewState["PP_EmailAttachments_DataSet"] as DataSet).Tables[0].NewRow();
                dr_NewRow["FileName"] = varFileNameWithoutExtension;
                dr_NewRow["FileType"] = varFileType;
                dr_NewRow["FileSize"] = varFileLength;
                dr_NewRow["FileContent"] = varImageArray;
                dr_NewRow["Edit"] = false;
                dr_NewRow["Delete"] = false;
                dr_NewRow["TicketFileID"] = 0;
                dr_NewRow["PhysicalFilePath"] = null;
                dr_NewRow["EmailAttachmentsID"] = Guid.Empty;
                (ViewState["PP_EmailAttachments_DataSet"] as DataSet).Tables[0].Rows.Add(dr_NewRow);
                binReader.Close();

            }
            for (int j = 0; j < args.Length; j++)
            {
                args[j].Delete();
            }
            lblMessage.Text = (ViewState["PP_EmailAttachments_DataSet"] as DataSet).Tables[0].Rows.Count.ToString() + " File(s) attached";
        }

        private void SaveFilesToServer(DataSet AttachmentsDataSet, Guid emailAttachmentID)
        {
            //Get the Folder path
            string FolderPath;
            DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CC_EmailAttachements);
            if (dsServerPath != null)
            {
                FolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["PhysicalFilePath"]);
                string CurrentMonth = DateTime.Now.ToString("MMMM");
                string CurrentYear = DateTime.Now.ToString("yyyy");
                FolderPath = FolderPath + CurrentYear + "/" + CurrentMonth + "/";
                if (!System.IO.Directory.Exists(FolderPath))
                {
                    System.IO.Directory.CreateDirectory(FolderPath);
                }
                AttachmentsDataSet.Tables[0].Rows.Cast<DataRow>().ToList().ForEach(r => r.SetField("PhysicalFilePath", FolderPath));
                AttachmentsDataSet.Tables[0].Rows.Cast<DataRow>().ToList().ForEach(r => r.SetField("EmailAttachmentsID", emailAttachmentID));
                ViewState["PP_EmailAttachments_DataSet"] = AttachmentsDataSet;
                //Save files to server
                foreach (DataRow drow in AttachmentsDataSet.Tables[0].Rows)
                {
                    if (Convert.ToBoolean(drow["delete"]) == false)
                    {
                        byte[] imageBytes = (byte[])drow["FileContent"];
                        string FileType = Convert.ToString(drow["FileType"]);
                        string FileName = Convert.ToString(drow["FileName"]);
                        if (imageBytes != null)
                        {
                            System.Drawing.Imaging.ImageFormat format = System.Drawing.Imaging.ImageFormat.Png;

                            using (System.IO.MemoryStream ms = new System.IO.MemoryStream(imageBytes))
                            {
                                if (FileType.ToUpper() == "GIF" ||
                                    FileType.ToUpper() == "PNG" ||
                                    FileType.ToUpper() == "JPG" ||
                                    FileType.ToUpper() == "JPEG")
                                {
                                    if (FileType.ToUpper().Equals("JPG") || FileType.ToUpper().Equals("JPEG"))
                                        format = System.Drawing.Imaging.ImageFormat.Jpeg;
                                    if (FileType.ToUpper().Equals("PNG"))
                                        format = System.Drawing.Imaging.ImageFormat.Png;
                                    if (FileType.ToUpper().Equals("GIF"))
                                        format = System.Drawing.Imaging.ImageFormat.Gif;

                                    System.Drawing.Image img = System.Drawing.Image.FromStream(ms);
                                    if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                        img.Save(FolderPath + FileName + "." + FileType, format);
                                }
                                else
                                {
                                    if (FileType.ToUpper().Equals("PDF"))
                                    {
                                        if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                            File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                    }
                                    if (FileType.ToUpper().Equals("DOC") || FileType.ToUpper().Equals("DOCX"))
                                    {
                                        if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                        {
                                            byte[] wordContent = imageBytes;

                                            var tmpFile = FolderPath + FileName + "." + FileType;
                                            var tmpFileStream = File.OpenWrite(tmpFile);
                                            tmpFileStream.Write(wordContent, 0, wordContent.Length);
                                            tmpFileStream.Close();
                                        }
                                    }
                                    if (FileType.ToUpper().Equals("XLS") || FileType.ToUpper().Equals("XLSX"))
                                    {
                                        if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                            File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                    }
                                }
                            }

                        }
                    }
                }
            }
        }
    }
}
