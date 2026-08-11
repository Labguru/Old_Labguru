using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using Telerik.Web.UI.Grid;
using System.Data.OleDb;
using System.Collections;
using BL_Common;
using System.IO;
using Ionic.Zip;
using Microsoft.WindowsAzure.Storage.Blob;
using Microsoft.WindowsAzure.Storage;

namespace DentaSoft.Dashboard
{
    public partial class pg_CaseEntry_Dashboard_UploadDocuments : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_MSalesOrganization = 0;
        WS_DentaSoft.WS_Common objWS_Common;
        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grd_Select = "Select";


        //New Added Code

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        #endregion

        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                ViewState["OrganizationMapping_Edit_Row"] = false;//To stop object null reference exception
                try
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                    txtTransactionNumber.Text = Request.QueryString["TransactionNumber"].ToString();
                    ViewState["StatusID"] = Convert.ToInt32(Request.QueryString["StatusID"]);
                    //txtDescription.Text = Request.QueryString["Description"].ToString();

                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCommon_CommunicationRule, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Common_CommunicationRule_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCommon_CommunicationRule, hlnkHelp);
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["OrganizationMapping_Edit_Row"] = true;
                    ViewState["SetReadOnlyColumn_Attachment"] = true;
                    Set_Grid_Value_From_DataSet(true);

                    if (Convert.ToInt32(ViewState["StatusID"]) == 1006)
                    {
                        btnSave.Visible = false;
                        btnConfirm.Visible = false;
                    }
                    if (Request.QueryString["SSCID"] != null && Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["SSCID"] = Request.QueryString["SSCID"];
                        ViewState["ID"] = Request.QueryString["ModuleID"];
                    }

                    //string jscript = "function UploadComplete(){" + ClientScript.GetPostBackEventReference(LinkButton, "") + "};";
                    //Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "FileCompleteUpload", jscript, true);

                    Session["PageNameForUploadFiles"] = "";
                    Session["PageID"] = "";

                }
                catch
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;

                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string renameFiles = string.Empty;
                ////int lastIndex = 0;

                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (txtTransactionNumber.Text.Trim() == "")
                    {
                        ajxmngr.Alert("Please Provide Transaction Number.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                        return;

                    }

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    Document_FilesDTO documentFilesDTO = new Document_FilesDTO();
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"];

                    var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerDesignDocuments_Upload);
                    string folderPath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();
                    string CurrentMonth = DateTime.Now.ToString("MMMM");
                    string CurrentYear = DateTime.Now.ToString("yyyy");
                    folderPath = folderPath + CurrentYear + "/" + CurrentMonth + "/";

                    int DocumentslocationID = Convert.ToInt32(serverFolderPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : serverFolderPath.Tables[0].Rows[0]["Documents_location"]);
                    string ContainerName = Convert.ToString(serverFolderPath.Tables[0].Rows[0]["ContainerName"]);
                    string AzureFolderPath = Convert.ToString(serverFolderPath.Tables[0].Rows[0]["FolderPath"]);
                    AzureFolderPath = System.IO.Path.Combine(AzureFolderPath, CurrentYear, CurrentMonth);
                    string StorageConnectionString = Convert.ToString(serverFolderPath.Tables[0].Rows[0]["StorageConnectionString"]);

                    foreach (DataRow row in SQL_MyDataSet_Detail_Information.Tables[0].Rows)
                    {

                        if (Convert.ToBoolean(row["Delete"]) == false && Convert.ToBoolean(row["Edit"]) == true)
                        {

                            string varFilePath = Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository");

                            byte[] imageBytes = null;// (byte[])row["FileContent"];
                            string FileType = Convert.ToString(row["FileType"]).ToUpper();
                            string FileName = Convert.ToString(row["FileName"]).ToUpper();

                            if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                            {
                                if (!System.IO.Directory.Exists(folderPath))
                                {
                                    System.IO.Directory.CreateDirectory(folderPath);
                                }

                                int varFileLength = Convert.ToInt32(row["FileSize"]);
                                string varCompletePath = varFilePath + "\\" + FileName + "." + FileType;
                                imageBytes = new BL_Common.AzureStorage().GetBytesFromFilePath(varCompletePath);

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
                                            if (!System.IO.File.Exists(folderPath + FileName + "." + FileType))
                                                img.Save(folderPath + FileName + "." + FileType, format);
                                        }
                                        else
                                        {
                                            if (FileType.ToUpper().Equals("PDF"))
                                            {
                                                if (!System.IO.File.Exists(folderPath + FileName + "." + FileType))
                                                    File.WriteAllBytes(folderPath + FileName + "." + FileType, imageBytes);
                                            }
                                            if (FileType.ToUpper().Equals("DOC") || FileType.ToUpper().Equals("DOCX"))
                                            {
                                                if (!System.IO.File.Exists(folderPath + FileName + "." + FileType))
                                                {
                                                    byte[] wordContent = imageBytes;

                                                    var tmpFile = folderPath + FileName + "." + FileType;
                                                    var tmpFileStream = File.OpenWrite(tmpFile);
                                                    tmpFileStream.Write(wordContent, 0, wordContent.Length);
                                                    tmpFileStream.Close();
                                                }
                                            }
                                            if (FileType.ToUpper().Equals("XLS") || FileType.ToUpper().Equals("XLSX"))
                                            {
                                                if (!System.IO.File.Exists(folderPath + FileName + "." + FileType))
                                                    File.WriteAllBytes(folderPath + FileName + "." + FileType, imageBytes);
                                            }

                                            if (FileType.ToUpper().Equals("STL"))
                                            {
                                                if (!System.IO.File.Exists(folderPath + FileName + "." + FileType))
                                                    File.WriteAllBytes(folderPath + FileName + "." + FileType, imageBytes);
                                            }

                                            if (FileType.ToUpper().Equals("ORDER"))
                                            {
                                                if (!System.IO.File.Exists(folderPath + FileName + "." + FileType))
                                                    File.WriteAllBytes(folderPath + FileName + "." + FileType, imageBytes);
                                            }
                                            if (FileType.ToUpper().Equals("DENTALCAD"))
                                            {
                                                if (!System.IO.File.Exists(folderPath + FileName + "." + FileType))
                                                    File.WriteAllBytes(folderPath + FileName + "." + FileType, imageBytes);
                                            }
                                            else
                                            {
                                                if (!System.IO.File.Exists(folderPath + FileName + "." + FileType))
                                                    File.WriteAllBytes(folderPath + FileName + "." + FileType, imageBytes);
                                            }

                                        }
                                    }

                                }
                            }
                            else
                            {
                                try
                                {
                                    #region Cloud storage code...
                                    CloudStorageAccount storageAccount = CloudStorageAccount.Parse(StorageConnectionString);
                                    CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
                                    CloudBlobContainer container = bc.GetContainerReference(System.IO.Path.Combine(ContainerName, AzureFolderPath));
                                    //container.CreateIfNotExists();

                                    string fullpath = Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/" + FileName + "." + FileType);
                                    string key = Path.GetFileName(fullpath);
                                    new BL_Common.AzureStorage().UploadBlob(container, key, fullpath);
                                    //Delte temp file 
                                    if (File.Exists(fullpath))
                                        File.Delete(fullpath);
                                    #endregion
                                }
                                catch (Exception ex)
                                {
                                    ajxmngr.Alert(ex.Message);
                                    lblMessage.Text = ex.Message;
                                }
                            }

                        }
                        documentFilesDTO.DocumentID = Convert.ToInt32(row["DocumentID"]);
                        documentFilesDTO.VersionNumber = 1;
                        documentFilesDTO.RelatedVersionID = 1;
                        documentFilesDTO.RelatedVersionNumber = 1;
                        documentFilesDTO.FolderId = (int)BL_Common.Common.Enum_FolderID.CustomerDesignDocuments_Upload;
                        documentFilesDTO.StatusID = 1;
                        documentFilesDTO.Description = null;
                        documentFilesDTO.FileName = row["FileName"].ToString().ToUpper();
                        documentFilesDTO.VirtualFilePath = null;
                        documentFilesDTO.PhysicalFilePath = folderPath;
                        documentFilesDTO.CreatedBy = objLogin_Information.LoginUser;
                        documentFilesDTO.CreatedOn = objLogin_Information.ServerDate;
                        documentFilesDTO.LastUpdatedBy = objLogin_Information.LoginUser;
                        documentFilesDTO.LastUpdatedOn = DateTime.Now;
                        documentFilesDTO.IsDeleted = Convert.ToBoolean(row["Delete"]);
                        documentFilesDTO.PublishOn = DateTime.Now;
                        documentFilesDTO.ExpirationOn = DateTime.Now;
                        documentFilesDTO.FileSize = row["FileSize"].ToString();
                        documentFilesDTO.FileType = row["FileType"].ToString().ToUpper();
                        documentFilesDTO.UploadedFileName = row["FileName"].ToString().ToUpper();
                        documentFilesDTO.TransactionNumber = txtTransactionNumber.Text;
                        Guid emailAttachmentID = Guid.Empty;
                        documentFilesDTO.EmailAttachmentsID = emailAttachmentID;

                        new BL_Common.Form_Common_Method().SaveDocumentFiles(documentFilesDTO);


                    }

                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"];
                    DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository"));
                    FileInfo[] args = dinfo.GetFiles();

                    foreach (DataRow row in SQL_MyDataSet_Detail_Information.Tables[0].Rows)
                    {
                        string varFilePath = Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository");
                        string FileType = Convert.ToString(row["FileType"]).ToUpper();
                        string FileName = Convert.ToString(row["FileName"]).ToUpper();
                        int varFileLength = Convert.ToInt32(row["FileSize"]);
                        string varCompletePath = varFilePath + "\\" + FileName + "." + FileType;
                        FileInfo myfile = new FileInfo(varCompletePath);
                        if (myfile.Exists)
                        {
                            myfile.Delete();
                        }
                    }

                    Set_Grid_Value_From_DataSet(true);
                    if (documentFilesDTO.IsDeleted == false)
                        ajxmngr.Alert("Documents saved successfully and To update Case Status please Confirm.");
                    else
                        ajxmngr.Alert("Documents saved successfully.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                }
            }
        }


        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(ViewState["StatusID"]) == 1006)
            {
                ajxmngr.Alert("Files already uploaded.");
                return;
            }

            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {

                try
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    int varError_Number = 0;

                    varError_Number = new BL_Common.Form_Common_Method().PP_TCaseEntry_Update_Status(
                                             Convert.ToInt32(ViewState["StatusID"]),
                                             txtTransactionNumber.Text,
                                             1,
                                             Convert.ToInt32(objLogin_Information.LoginUserID)
                                             );

                    if (varError_Number == 0)
                    {
                        (ViewState["StatusID"]) = 1006;
                        DataSet dt = new DataSet();
                        //************For Email******************************
                        List<BL_Common.PP_TCaseEntryDTO> PP_TCaseEntryDTOList = new BL_Common.Form_Common_Method().Get_CaseEntry_ForDesigning(
                           new BL_Common.PP_TCaseEntryDTO()
                           {
                               CustomerID = 0,
                               AlternateNumber = "",
                               BranchID = 0,
                               Doctor = "",
                               StatusID = 0,
                               TransactionNumber = txtTransactionNumber.Text.Trim(),
                               Patient = "",
                               FromDate = objLogin_Information.NullDate,
                               ToDate = objLogin_Information.NullDate,
                               LoginUserID = objLogin_Information.LoginUserID,
                               LoginOrganizationUnitID = objLogin_Information.LoginOrganizationUnitID,
                           }, out dt, 0, -1, 0);

                        Guid emailAttachmentID = Guid.Empty;

                        string EmailBody = "Dear " + PP_TCaseEntryDTOList[0].PortalUser + ",</br></br>" +
                        "We have uploaded the completed files of the below mentioned case:</br></br>" +
                        "Case # " + PP_TCaseEntryDTOList[0].TransactionNumber + "</br>" +
                        "Patient Name: " + PP_TCaseEntryDTOList[0].Patient + "</br>" +
                        "Date Time: " + PP_TCaseEntryDTOList[0].TransactionDate.ToShortDateString() + "</br>" +
                        // "Comment: "+   PP_TCaseEntryDTOList[0].Instructions+ "</br></br>"+
                        "Please log in to your account to download the completed files.</br></br>" +
                        "Click at: <a href='http://designportal.laxmidental.com' 'target=_blank' >designportal.laxmidental.com</a></br></br>" +
                        "Should you have any questions, please feel free to contact us.</br></br>" +
                        "Thank you,</br>" +
                        "Laxmi Dental Lab USA" + "</br>" +
                        "Design Team" + "</br>" +
                        "Phone – 1.855.Go.Laxmi" + "</br>" +
                        "www.laxmidentalusa.com</br></br>" +
                        "<b>This is just notification message please do not reply.</b>";


                        BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();
                        objEmailTransactionDTO.EmailAttachmentsID = emailAttachmentID;
                        objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
                        objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
                        objEmailTransactionDTO.EmailCC = PP_TCaseEntryDTOList[0].EmailID;
                        objEmailTransactionDTO.EmailBcc = "";
                        objEmailTransactionDTO.Subject = "Design File(s) Uploaded for Patient: " + PP_TCaseEntryDTOList[0].Patient + ", Doctor: " + PP_TCaseEntryDTOList[0].Doctor + " and Ref. No.: " + PP_TCaseEntryDTOList[0].AlternateNumber + ".";
                        objEmailTransactionDTO.MessageText = EmailBody;
                        objEmailTransactionDTO.ScheduledOn = objLogin_Information.ServerDate;
                        objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                        objEmailTransactionDTO.Status = 0;//0:Not Sent; 1: Sent
                        objEmailTransactionDTO.EmailTypeID = 7; // Design Portal File Upload
                        objEmailTransactionDTO.SituationCode = 3152;
                        objEmailTransactionDTO.OrganisationUnitID = objLogin_Information.LoginOrganizationUnitID;
                        objEmailTransactionDTO.SituationDescription = "Design File Upload";
                        objEmailTransactionDTO.TransactionNumber = txtTransactionNumber.Text.Trim();
                        objEmailTransactionDTO.CustomerID = PP_TCaseEntryDTOList[0].CustomerID;
                        objEmailTransactionDTO.BranchID = PP_TCaseEntryDTOList[0].BranchID;
                        objEmailTransactionDTO.JobEntryNo = txtTransactionNumber.Text.Trim();
                        objEmailTransactionDTO.DoctorID = 0;

                        BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO, null);

                        ajxmngr.Alert("Files Uploaded Successfully");

                        //***************************************************
                    }
                    else
                    {
                        ajxmngr.Alert("Something Went Wrong!");


                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
            }

        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            {
                // BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
                ViewState["Delete_Confirmation"] = true;
                return;
            }
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            {
                ViewState["Delete_Confirmation"] = false;
                //if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                //{
                //    hdfSoftwareSubComponentID.Value = "";
                //    return;
                //}
                //hdfSoftwareSubComponentID.Value = "";
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                if (Session["Common_CommunicationRule"] != null)
                {
                    for (int i = 0; i < (Session["Common_CommunicationRule"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        (Session["Common_CommunicationRule"] as DataSet).Tables[0].Rows[i][pconst_grd_Select] = false;
                    }
                }
            }
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(short varSoftwareSubComponentID, int varModuleID, byte varLoginLanguageID, int varLoginCompanyID, int varLoginOrganisationUnitID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                Session["Common_CommunicationRule"] = SQL_MyDataSet_Detail_Information;

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    ViewState["Search_From_TextChange"] = false;
                }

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

        #endregion

        #region Update_Into_Detail_DataSet
        //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();


            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["Common_CommunicationRule"];
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                Session["Common_CommunicationRule"] = SQL_MyDataSet_Detail_Information;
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

        #endregion

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if ((grdAttachments.EditItems.Count != 0) || (grdAttachments.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttachments);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] as DataSet).Tables[0], "FileName", "Delete", false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttachments);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdAttachments, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] as DataSet).Tables[0], 3, 1, false, 10) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttachments);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"];
                string renameFiles = string.Empty;
                //int lastIndex = 0;
                foreach (DataRow row in SQL_MyDataSet_Detail_Information.Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row["delete"]) == false)
                    {
                        string FileName = Convert.ToString(row["FileName"]);

                        if (!FileName.Contains(txtTransactionNumber.Text))
                        {
                            FileName = FileName + ", ";
                            renameFiles = renameFiles + FileName;
                        }
                    }
                }

                /*if (renameFiles.ToString() != "")
                {
                    lastIndex = renameFiles.LastIndexOf(",");
                    renameFiles = renameFiles.Remove(lastIndex);
                    ajxmngr.Alert("The File You are uploading is not valid for this case. Please check file name or file: " + renameFiles);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }*/
            }
            catch
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }

        protected void dsCommonCommunication_Init(object sender, EventArgs e)
        {
            // BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCommonCommunication, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_CommonCommunication);
        }

        private void SetSelectColumn()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        }

        protected void grdOrganizationMapping_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void txtTransactionNumber_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_CaseEntryDashboard, txtTransactionNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTransactionNumber.ID, out My_DataRow);
            //hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtTransactionNumber.Text = My_DataRow["TransactionNumber"].ToString();
            //txtDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ID"] = My_DataRow["ID"].ToString();
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            ViewState["ImageButtonClicked"] = false;
            ViewState["ID"] = 0;
            Set_Grid_Value_From_DataSet(true);


        }

        protected void imgbtnSearchCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTransactionNumber_TextChanged(sender, e);
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void ajxmngr1_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {

        }

        protected void imgbtnSearchCode_Click(object sender, ImageClickEventArgs e)
        {

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {

        }

        //protected void LinkButton_Click(object sender, EventArgs e)
        //{
        //    SetImageAvailableNew();
        //}
        //protected void LinkButton1_Click(object sender, EventArgs e)
        //{
        //    SetImageAvailableNew();
        //}

        protected void btnUploadFiles_Click(object sender, EventArgs e)
        {
            string varResult = new BL_Common.Form_Common_Method().Save_Files_Repository(fluploadRx, Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository"), "", "", 0, "");
            if (varResult == "")
            {
                SetImageAvailableNew();
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnUploadFiles);
                ajxmngr.Alert(varResult);
            }


        }
        private void SetImageAvailableNew()
        {
            try
            {

                DataSet SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"];

                DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository"));
                FileInfo[] args = dinfo.GetFiles();

                if (args.Length == 0)
                {
                    ajxmngr.Alert("Please Select File To Upload.");
                    return;
                }

                //DataRow[] dr;
                if (SQL_MyDataSet_Detail_Information != null)
                {
                    string varFileName, varFileType;
                    string varFileNameWithoutExtension;
                    long varFileLength;
                    for (int j = 0; j < args.Length; j++)
                    {
                        varFileName = args[j].Name;
                        varFileLength = args[j].Length;
                        varFileNameWithoutExtension = varFileName.Substring(0, varFileName.LastIndexOf('.'));
                        varFileType = varFileName.Substring(varFileName.LastIndexOf('.') + 1);

                        DataRow dr_NewRow = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        dr_NewRow["FileName"] = varFileNameWithoutExtension;
                        dr_NewRow["FileType"] = varFileType;
                        dr_NewRow["FileSize"] = varFileLength;

                        dr_NewRow["Edit"] = true;
                        dr_NewRow["Delete"] = false;
                        dr_NewRow["DocumentID"] = 0;
                        // binReader.Close();
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Select("FileName = '" + dr_NewRow["FileName"].ToString() + "'").Length == 0)
                        {
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(dr_NewRow);
                        }
                    }


                    //for (int j = 0; j < args.Length; j++)
                    //{
                    //    args[j].Delete();
                    //}
                }

                ViewState["SetReadOnlyColumn_Attachment"] = true;
                ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] = SQL_MyDataSet_Detail_Information;
                grdAttachments.DataSource = SQL_MyDataSet_Detail_Information;
                grdAttachments.DataBind();
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
        }



        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(bool varFromClearScreen)
        {
            try
            {
                ViewState["SetReadOnlyColumn_Attachment"] = true;
                if (Search_Detail_Information(varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAttachments.DataSource = (ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] as DataSet);
                    grdAttachments.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

            }
        }

        #endregion

        #region Search_Detail_Information

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                // objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                //SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAttachments);
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().SearchDocumentFiles(txtTransactionNumber.Text, (int)BL_Common.Common.Enum_FolderID.CustomerDesignDocuments_Upload);
                ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] = SQL_MyDataSet_Detail_Information;
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    //foreach (DataRow drow in SQL_MyDataSet_Detail_Information.Tables[0].Rows)
                    //{
                    //    string path = Convert.ToString(drow["CompleteFilePath"]);
                    //    byte[] byteImage = GetBytesFromImage(path);
                    //    drow["FileContent"] = byteImage;
                    //}

                    ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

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

        protected void lnkbtnview_Click(object sender, EventArgs e)
        {
            //*****************************Download File after uploading it***********************************************
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                string varFileType = "";

                SQL_MyDataSet_Detail_Information = (ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] as DataSet);
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {

                    string filepath = (ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["PhysicalFilePath"].ToString();
                    string filename = (ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileName"].ToString() + "." + (ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileType"].ToString();
                    string ImageFile = filepath + filename;


                    varFileType = filename.Substring(filename.LastIndexOf('.') + 1);
                    viewPage(ImageFile, varFileType);

                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }

            //*************************************************************************************************************


            ///////////////////////////////////////////////////////Old code/////////////////////////
            /* LinkButton imgbtnview = sender as LinkButton;
             GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
             string varFileType = "", strLength, strName;

             if (ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] != null)
             {
                 byte[] varImage = null;
                 varImage = ((ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileContent"] as byte[]);

                 varFileType = (ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileType"].ToString();
                 strLength = (ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileSize"].ToString();
                 strName = (ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileName"].ToString();

                 //    string varImageFile = (ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["ImageFile"].ToString();
                 if (varFileType.ToUpper() == "GIF" ||
                     varFileType.ToUpper() == "PNG" ||
                     varFileType.ToUpper() == "JPG" ||
                     varFileType.ToUpper() == "JPEG")
                 {
                     if (varImage != null)
                     {
                         Session["QueryImage"] = varImage;
                         Page page = HttpContext.Current.CurrentHandler as Page;
                         ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFiles();", true);
                     }
                     else
                     {
                         ajxmngr.Alert("Preview Not Available");
                     }
                 }
                 else
                 {

                     if (varFileType.ToUpper() == "PDF")
                     {
                         //if (varImage != null)
                         //{
                         //    Session["PDFContent"] = null;
                         //    Session["PDFContent"] = varImage;
                         //    Page page = HttpContext.Current.CurrentHandler as Page;
                         //    ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFilesInBrowser()", true);
                         //}

                        // varImage = ((ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileContent_New"] as byte[]);

                         if (varImage != null)
                         {
                             string filepath = (ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["PhysicalFilePath"].ToString();
                             string filename = (ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileName"].ToString() + "." + (ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileType"].ToString();
                             string ImageFile = filepath + filename;


                             varFileType = filename.Substring(filename.LastIndexOf('.') + 1);
                             viewPage(ImageFile, varFileType);
                         }
                         else
                         {
                             ajxmngr.Alert("File cannot be viewed at this stage, please save row first");
                         }

                     }
                     if (varFileType.ToUpper() == "DOC" || varFileType.ToUpper() == "DOCX")
                     {
                         //ShowDocumentInBrowser(varImageFile);
                         if (varImage != null)
                         {
                             Session["WordContent"] = null;
                             Session["WordContent"] = varImage;
                             Page page = HttpContext.Current.CurrentHandler as Page;
                             ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFilesInBrowser();", true);
                         }
                     }
                     if (varFileType.ToUpper() == "XLS" || varFileType.ToUpper() == "XLSX")
                     {
                         //ShowDocumentInBrowser(varImageFile);
                         if (varImage != null)
                         {
                             Session["ExcelContent"] = null;
                             Session["ExcelContent"] = varImage;
                             Page page = HttpContext.Current.CurrentHandler as Page;
                             ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFilesInBrowser();", true);
                         }
                     }

                     if (varFileType.ToUpper() == "STL")
                     {
                         if (varImage != null)
                         {
                             Session["ExcelContent"] = null;
                             Session["ExcelContent"] = varImage;
                             Page page = HttpContext.Current.CurrentHandler as Page;
                             ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_AttachedFilesInBrowser();", true);
                         }
                     }
                 }
             }
             */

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
                case ".stl":
                    return "application/vnd.ms-pki.stl";
                default:
                    return "application/octet-stream";
            }
        }


        //private byte[] GetBytesFromImage(string Path)
        //{
        //    byte[] photo = { 1, 2, 3 }; ;
        //    //string path = HttpContext.Current.Server.MapPath("~/image/noimage.jpg");
        //    FileInfo myfile = new FileInfo(Path);
        //    if (myfile.Exists)
        //    {
        //        photo = File.ReadAllBytes(Path);
        //        return photo;
        //    }
        //    return photo;
        //}

        #endregion

        protected void grdAttachments_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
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
                ViewState["SetReadOnlyColumn_Attachment"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {

                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn_Attachment"] = true;
                        grdAttachments.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdAttachments.EditItems.Count != 0 || grdAttachments.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"];
                ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"];
                    if (e.Item.OwnerGridID == grdAttachments.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                    ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void grdAttachments_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_Attachment"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"];
                for (int i = 0; i < grdAttachments.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAttachments, (ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] as DataSet).Tables[0], "Edit", "Delete", i);

                    //if (grdAttachments.Items[i]["FileType"].Text.ToUpper() == "PNG" || grdAttachments.Items[i]["FileType"].Text.ToUpper() == "JPG"
                    //    || grdAttachments.Items[i]["FileType"].Text.ToUpper() == "JPEG")
                    //{
                    //    grdAttachments.Items[i]["FileContent"].FindControl("rbiFileContent").Visible = true;
                    //    grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1").Visible = false;

                    //    grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview").Visible = true;
                    //    grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview1").Visible = false;
                    //}
                    //else if (grdAttachments.Items[i]["FileType"].Text.ToUpper() == "PDF")
                    //{
                    //    grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1").Visible = true;
                    //    grdAttachments.Items[i]["FileContent"].FindControl("rbiFileContent").Visible = false;
                    //    (grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1") as RadBinaryImage).ImageUrl = "~/Image/pdf_icon3.jpg";

                    //    grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview").Visible = false;
                    //    grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview1").Visible = true;
                    //}
                    //else if (grdAttachments.Items[i]["FileType"].Text.ToUpper() == "XLS" || grdAttachments.Items[i]["FileType"].Text.ToUpper() == "XLSX")
                    //{
                    //    grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1").Visible = true;
                    //    grdAttachments.Items[i]["FileContent"].FindControl("rbiFileContent").Visible = false;
                    //    (grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1") as RadBinaryImage).ImageUrl = "~/Image/Excel_icon_2.png";
                    //    grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview").Visible = false;
                    //    grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview1").Visible = true;
                    //}
                    //else if (grdAttachments.Items[i]["FileType"].Text.ToUpper() == "TXT")
                    //{
                    //    grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1").Visible = true;
                    //    grdAttachments.Items[i]["FileContent"].FindControl("rbiFileContent").Visible = false;
                    //    (grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1") as RadBinaryImage).ImageUrl = "~/Image/txtfile_icon_1.jpg";
                    //    grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview").Visible = false;
                    //    grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview1").Visible = true;
                    //}
                    //else if (grdAttachments.Items[i]["FileType"].Text.ToUpper() == "DOC" || grdAttachments.Items[i]["FileType"].Text.ToUpper() == "DOCX")
                    //{
                    //    grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1").Visible = true;
                    //    grdAttachments.Items[i]["FileContent"].FindControl("rbiFileContent").Visible = false;
                    //    (grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1") as RadBinaryImage).ImageUrl = "~/Image/DocFile_icon1.png";
                    //    grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview").Visible = false;
                    //    grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview1").Visible = true;
                    //}
                    //else if (grdAttachments.Items[i]["FileType"].Text.ToUpper() == "STL")
                    //{
                    //    grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1").Visible = true;
                    //    grdAttachments.Items[i]["FileContent"].FindControl("rbiFileContent").Visible = false;

                    //    grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview").Visible = false;
                    //    grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview1").Visible = true;
                    //}
                    //else if (grdAttachments.Items[i]["FileType"].Text.ToUpper() == "ORDER")
                    //{
                    //    grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1").Visible = true;
                    //    grdAttachments.Items[i]["FileContent"].FindControl("rbiFileContent").Visible = false;

                    //    grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview").Visible = false;
                    //    grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview1").Visible = true;
                    //}
                }

                ViewState["SetReadOnlyColumn_Attachment"] = false;
            }
        }

        protected void grdAttachments_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAttachments.DataSource = (ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"] as DataSet);
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
        }

        protected void btnSaveandMail_Click(object sender, EventArgs e)
        {

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {

        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {

        }


        protected void btnDownloadAll_Click(object sender, EventArgs e)
        {

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                objWS_Common = new WS_DentaSoft.WS_Common();


                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().SearchDocumentFiles(txtTransactionNumber.Text, (int)BL_Common.Common.Enum_FolderID.CustomerDesignDocuments_Upload);
                ViewState["PP_TJobsEntry_Files_DataSet"] = SQL_MyDataSet_Detail_Information;
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {


                    using (ZipFile zip = new ZipFile())
                    {
                        zip.AlternateEncodingUsage = ZipOption.AsNecessary;
                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        {
                            string filename = (ViewState["PP_TJobsEntry_Files_DataSet"] as DataSet).Tables[0].Rows[i]["FileName"].ToString() + "." + (ViewState["PP_TJobsEntry_Files_DataSet"] as DataSet).Tables[0].Rows[i]["FileType"].ToString();
                            string filepath = (ViewState["PP_TJobsEntry_Files_DataSet"] as DataSet).Tables[0].Rows[i]["PhysicalFilePath"].ToString() + filename;
                            zip.AddFile(filepath, "Files").FileName = filename;
                        }

                        if (zip.Count > 0)
                        {
                            string zipName = "STL_Files_Uploaded.zip";

                            Response.Clear();
                            Response.BufferOutput = false;
                            Response.ContentType = "application/zip";
                            Response.AddHeader("content-disposition", "attachment; filename=" + zipName);
                            zip.Save(Response.OutputStream);
                            Response.End();
                        }
                        //Vikash ends here

                        //Response.Clear();
                        //Response.BufferOutput = false;
                        //string zipName = "STL_Files.zip";
                        //Response.ContentType = "application/zip";
                        //Response.AddHeader("content-disposition", "attachment; filename=" + zipName);
                        //zip.Save(Response.OutputStream);
                        //Response.Flush();

                    }
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }


        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {

        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CaseEntry_Dashboard_UploadDocuments_DataSet"];
            DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository"));
            FileInfo[] args = dinfo.GetFiles();

            foreach (DataRow row in SQL_MyDataSet_Detail_Information.Tables[0].Rows)
            {
                string varFilePath = Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository");
                string FileType = Convert.ToString(row["FileType"]);
                string FileName = Convert.ToString(row["FileName"]);
                int varFileLength = Convert.ToInt32(row["FileSize"]);
                string varCompletePath = varFilePath + "\\" + FileName + "." + FileType;
                FileInfo myfile = new FileInfo(varCompletePath);
                if (myfile.Exists)
                {
                    myfile.Delete();
                }
            }

            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //Exit
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketType);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                //break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            if (varSearchComponent[2].ToString() == txtTransactionNumber.ID.ToString())
                            {

                                //varControlArrayList.Add(hdfCustomerID);
                                varControlArrayList.Add(txtTransactionNumber);
                                //varControlArrayList.Add(txtDescription);
                                varControlArrayList.Add(null);
                                varControlArrayList.Add(null);

                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);
                                if (txtTransactionNumber.Text != "")
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttachments);
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNumber);
                                }
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

    }
}

