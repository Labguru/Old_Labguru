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
using Microsoft.WindowsAzure.Storage.Blob;
using Microsoft.WindowsAzure.Storage;
using Ionic.Zip;

namespace DentaSoft.General
{
    public partial class pg_General_TUploadDocuments : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const string pconst_grd_Select = "Select";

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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    txtCode.Text = Request.QueryString["Code"].ToString();
                    txtDescription.Text = Request.QueryString["Description"].ToString();

                    string varFormName = Request.QueryString["FormName"].ToString();
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCommon_CommunicationRule, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Common_CommunicationRule_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCommon_CommunicationRule, hlnkHelp);
                    ViewState["DataSet_RowCounter"] = -1;


                    ViewState["OrganizationMapping_Edit_Row"] = true;
                    ViewState["SetReadOnlyColumn_Attachment"] = true;

                    if (Request.QueryString["PageNameForUploadFiles"] != null && Request.QueryString["PageID"] != null)
                    {
                        Session["PageNameForUploadFiles"] = Request.QueryString["PageNameForUploadFiles"].ToString();
                        Session["PageID"] = Request.QueryString["PageID"].ToString();
                    }
                    else
                    {
                        Session["PageNameForUploadFiles"] = "";
                        Session["PageID"] = "";
                    }

                    ViewState["SSCID"] = Request.QueryString["SSCID"];
                    ViewState["ID"] = Request.QueryString["ModuleID"];
                    lblScreenInformation.Text = varFormName;

                    ViewState["FolderID"] = Request.QueryString["FolderID"];
                    Set_Grid_Value_From_DataSet(true);

                    DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath(Convert.ToInt32(ViewState["FolderID"]));
                    Session["dsServerPath"] = dsServerPath;

                    //string jscript = "function UploadComplete(){" + ClientScript.GetPostBackEventReference(LinkButton, "") + "};";
                    //Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "FileCompleteUpload", jscript, true);
                    lnkbtnViewErrorDetails.Visible = false;//srinivas
                }
                catch
                {

                }
                finally
                {
                    objWS_ProductionPlanning = null;

                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (txtCode.Text.Trim() == "")
            {
                ajxmngr.Alert("Please provide Code");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                return;

            }

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            Document_FilesDTO documentFilesDTO = new Document_FilesDTO();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CustomerDocuments_DataSet"];


            DataSet serverFolderPath;

            serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath(Convert.ToInt32(ViewState["FolderID"]));

            string folderPath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();
            string CurrentMonth = DateTime.Now.ToString("MMMM");
            string CurrentYear = DateTime.Now.ToString("yyyy");
            folderPath = folderPath + CurrentYear + "/" + CurrentMonth + "/";



            int DocumentslocationID = Convert.ToInt32(serverFolderPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : serverFolderPath.Tables[0].Rows[0]["Documents_location"]);

            string ContainerName = Convert.ToString(serverFolderPath.Tables[0].Rows[0]["ContainerName"]);
            string AzureFolderPath = Convert.ToString(serverFolderPath.Tables[0].Rows[0]["FolderPath"]);
            AzureFolderPath = System.IO.Path.Combine(AzureFolderPath, CurrentYear, CurrentMonth);
            string StorageConnectionString = Convert.ToString(serverFolderPath.Tables[0].Rows[0]["StorageConnectionString"]);

            int count = 0;

            foreach (DataRow row in SQL_MyDataSet_Detail_Information.Tables[0].Rows)
            {

                if (Convert.ToBoolean(row["delete"]) == false && Convert.ToInt32(row["DocumentID"]) == 0)
                {
                    string FileType = Convert.ToString(row["FileType"]).ToUpper();
                    string FileName = Convert.ToString(row["FileName"]).ToUpper();
                    if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                    {

                        if (!System.IO.Directory.Exists(folderPath))
                        {
                            System.IO.Directory.CreateDirectory(folderPath);
                        }

                        byte[] imageBytes = (byte[])row["FileContent"];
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
                                    if (FileType.ToUpper().Equals("EML"))
                                    {
                                        if (!System.IO.File.Exists(folderPath + FileName + "." + FileType))
                                            File.WriteAllBytes(folderPath + FileName + "." + FileType, imageBytes);
                                    }
                                    if (FileType.ToUpper().Equals("RAR") || FileType.ToUpper().Equals("RAR"))
                                    {
                                        if (!System.IO.File.Exists(folderPath + FileName + "." + FileType))
                                            File.WriteAllBytes(folderPath + FileName + "." + FileType, imageBytes);
                                    }
                                    if (FileType.ToUpper().Equals("ZIP") || FileType.ToUpper().Equals("ZIP"))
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
                            DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/RepositoryNew"));
                            string partialName = Convert.ToString(Session["PageNameForUploadFiles"]) + "_" + Convert.ToString(Session["PageID"]) + "_";
                            FileInfo[] args = dinfo.GetFiles("*" + partialName + "*.*");

                            if (count == 0)
                            {
                                count = 0;
                            }
                            else
                            {
                                count = count + 1;
                            }

                            #region Cloud storage code...
                            CloudStorageAccount storageAccount = CloudStorageAccount.Parse(StorageConnectionString);
                            CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
                            CloudBlobContainer container = bc.GetContainerReference(System.IO.Path.Combine(ContainerName, AzureFolderPath));
                            //container.CreateIfNotExists();

                            string fullpath = Context.Server.MapPath(Context.Request.ApplicationPath + "/RepositoryNew/" + args[count]);
                            string key = FileName + "." + FileType;
                            //string key = Path.GetFileName(fullpath);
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
                documentFilesDTO.FolderId = Convert.ToInt32(ViewState["FolderID"]);

                documentFilesDTO.StatusID = 1;
                documentFilesDTO.Description = null;
                documentFilesDTO.FileName = row["FileName"].ToString();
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
                documentFilesDTO.FileType = row["FileType"].ToString();
                documentFilesDTO.UploadedFileName = row["FileName"].ToString();
                documentFilesDTO.TransactionNumber = txtCode.Text;
                Guid emailAttachmentID = Guid.Empty;
                documentFilesDTO.EmailAttachmentsID = emailAttachmentID;

                new BL_Common.Form_Common_Method().SaveDocumentFiles(documentFilesDTO);

                if (documentFilesDTO.IsDeleted == true)
                {
                    if (System.IO.File.Exists(folderPath + Convert.ToString(row["FileName"]) + "." + Convert.ToString(row["FileType"])))
                        File.Delete(folderPath + Convert.ToString(row["FileName"]) + "." + Convert.ToString(row["FileType"]));
                }

            }

            Set_Grid_Value_From_DataSet(true);
            ajxmngr.Alert("Documents saved successfully.");
            if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Azure_Location)
            {
                DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/RepositoryNew"));
                FileInfo[] args = dinfo.GetFiles();

                for (int j = 0; j < args.Length; j++)
                {
                    args[j].Delete();
                }
                count = 0;
            }

            lnkbtnViewErrorDetails.Visible = false;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            {

                ViewState["Delete_Confirmation"] = true;
                return;
            }
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            {
                ViewState["Delete_Confirmation"] = false;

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
            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["Common_CommunicationRule"] as DataSet).Tables[0], pconst_grd_Select) == false)
            {

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        protected void dsCommonCommunication_Init(object sender, EventArgs e)
        {

        }

        private void SetSelectColumn()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

        }

        protected void grdOrganizationMapping_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }





        protected void txtCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCode.Text = My_DataRow["Code"].ToString();
            txtDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ID"] = My_DataRow["ID"].ToString();
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
            txtCode_TextChanged(sender, e);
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

        //    SetImageAvailableNew1();

        //}

        protected void btnUploadFiles_Click(object sender, EventArgs e)
        {

            string varResult = new BL_Common.Form_Common_Method().Save_Files_Repository(fluploadRx,
                Context.Server.MapPath(Context.Request.ApplicationPath + "/RepositoryNew"), Convert.ToString(Session["PageID"]), Convert.ToString(Session["PageNameForUploadFiles"]), 0, "");
            if (varResult == "")
            {
                SetImageAvailableNew1();
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnUploadFiles);
                ajxmngr.Alert(varResult);
            }


        }

        //Start...Srinivas
        DataTable dtErrorDetails = null;
        private void SetImageAvailableNew1()
        {
            DataSet SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CustomerDocuments_DataSet"];
            DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/RepositoryNew"));

            string partialName = Convert.ToString(Session["PageNameForUploadFiles"]) + "_" + Convert.ToString(Session["PageID"]) + "_";
            FileInfo[] args = dinfo.GetFiles("*" + partialName + "*.*");

            if (args.Length == 0)
            {
                ajxmngr.Alert("Please Select File To Upload.");
                return;
            }
            int DocumentslocationID = 0;
            if (Session["dsServerPath"] != null)
            {
                DocumentslocationID = Convert.ToInt32((Session["dsServerPath"] as DataSet).Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : (Session["dsServerPath"] as DataSet).Tables[0].Rows[0]["Documents_location"]);
            }

            string[] arrDuplicateFiles = null;
            if (SQL_MyDataSet_Detail_Information != null)
            {
                dtErrorDetails = new DataTable();
                dtErrorDetails.Columns.Add("FileName");
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    //DataRow[] drPhysicalfile = (ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0].Select("CompleteFilePath <> ''");
                    //string[] varPhysicalFileExistsPath = drPhysicalfile.Select(k => Path.GetFileName(k["CompleteFilePath"].ToString())).ToArray();
                    string[] varPhysicalFileExistsPath = SQL_MyDataSet_Detail_Information.Tables[0].Rows.OfType<DataRow>().Select(k => k["FileName"].ToString() + "." + k["FileType"].ToString()).ToArray();
                    string[] varUploadedFilesPath = args.Select(f => f.Name.Replace(Convert.ToString(Session["PageNameForUploadFiles"]) + "_" + Convert.ToString(Session["PageID"]) + "_", Request.QueryString["Code"].ToString() + "_")).ToArray();
                    string[] varAllFiles = new string[varPhysicalFileExistsPath.Length + varUploadedFilesPath.Length];

                    Array.Copy(varPhysicalFileExistsPath, varAllFiles, varPhysicalFileExistsPath.Length);
                    Array.Copy(varUploadedFilesPath, 0, varAllFiles, varPhysicalFileExistsPath.Length, varUploadedFilesPath.Length);


                    var duplicateFiles = varAllFiles.GroupBy(x => x)
                                .Where(g => g.Count() > 1)
                                .Select(y => y.Key)
                                .ToList();

                    arrDuplicateFiles = new string[duplicateFiles.Count];
                    int varCount = 0;
                    foreach (var file in duplicateFiles)
                    {
                        DataRow dr = dtErrorDetails.NewRow();
                        dr[0] = Convert.ToString(file);
                        dtErrorDetails.Rows.Add(dr);
                        arrDuplicateFiles[varCount] = Convert.ToString(file);
                        varCount += 1;
                    }
                }

                string varFileName, varFileType;
                string varFileNameWithoutExtension;
                long varFileLength;
                for (int j = 0; j < args.Length; j++)
                {

                    varFileName = args[j].Name;
                    varFileLength = args[j].Length;
                    varFileNameWithoutExtension = varFileName.Substring(0, varFileName.LastIndexOf('.')).Replace(Convert.ToString(Session["PageNameForUploadFiles"]) + "_" + Convert.ToString(Session["PageID"]) + "_", Request.QueryString["Code"].ToString() + "_");

                    if (arrDuplicateFiles == null || !arrDuplicateFiles.Contains(varFileName.Replace(Convert.ToString(Session["PageNameForUploadFiles"]) + "_" + Convert.ToString(Session["PageID"]) + "_", Request.QueryString["Code"].ToString() + "_")))
                    {
                        varFileType = varFileName.Substring(varFileName.LastIndexOf('.') + 1);
                        byte[] varImageArray = new byte[varFileLength];
                        DataRow dr_NewRow = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();

                        if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                        {
                            string varFilePath = Context.Server.MapPath(Context.Request.ApplicationPath + "/RepositoryNew");
                            BinaryReader binReader = new BinaryReader(args[j].Open(FileMode.Open));
                            int varResult = binReader.Read(varImageArray, 0, (int)varFileLength);
                            dr_NewRow["FileContent"] = varImageArray;
                            binReader.Close();
                        }
                        dr_NewRow["FileName"] = varFileNameWithoutExtension;
                        dr_NewRow["FileType"] = varFileType;
                        dr_NewRow["FileSize"] = varFileLength;


                        dr_NewRow["Edit"] = false;
                        dr_NewRow["Delete"] = false;
                        dr_NewRow["DocumentID"] = 0;

                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(dr_NewRow);
                    }

                    if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                    {
                        args[j].Delete();
                    }
                }

            }

            ViewState["SetReadOnlyColumn_Attachment"] = true;
            ViewState["PP_CustomerDocuments_DataSet"] = SQL_MyDataSet_Detail_Information;
            grdAttachments.DataSource = SQL_MyDataSet_Detail_Information;
            grdAttachments.DataBind();

            if (dtErrorDetails.Rows.Count > 0)
            {
                ViewState["UploadErrorDetails"] = dtErrorDetails;
                lnkbtnViewErrorDetails.Visible = true;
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
                    grdAttachments.DataSource = (ViewState["PP_CustomerDocuments_DataSet"] as DataSet);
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
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().SearchDocumentFiles(txtCode.Text, Convert.ToInt32(ViewState["FolderID"]), 0);

                ViewState["PP_CustomerDocuments_DataSet"] = SQL_MyDataSet_Detail_Information;
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow drow in SQL_MyDataSet_Detail_Information.Tables[0].Rows)
                    {
                        string path = Convert.ToString(drow["CompleteFilePath"]);
                        byte[] byteImage = new BL_Common.AzureStorage().GetBytesFromFilePath(path);
                        drow["FileContent"] = byteImage;
                    }
                    ViewState["PP_CustomerDocuments_DataSet"] = SQL_MyDataSet_Detail_Information;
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
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            string varFileType = "", strLength, strName;

            if (ViewState["PP_CustomerDocuments_DataSet"] != null)
            {
                byte[] varImage = null;
                varImage = ((ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileContent"] as byte[]);
                string varFilePath = ((ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["CompleteFilePath"].ToString());
                varFileType = (ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileType"].ToString();
                strLength = (ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileSize"].ToString();
                strName = (ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileName"].ToString();

                //    string varImageFile = (ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["ImageFile"].ToString();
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
                    if (varImage != null)
                    {
                        string filepath = (ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["PhysicalFilePath"].ToString();
                        string filename = (ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileName"].ToString() + "." + (ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileType"].ToString();
                        string ImageFile = filepath + filename;


                        varFileType = filename.Substring(filename.LastIndexOf('.') + 1);
                        viewPage(ImageFile, varFileType, filename);
                    }
                    else
                    {
                        ajxmngr.Alert("File cannot be viewed at this stage, please save row first");
                    }

                }
            }


        }

        void viewPage(string FilePath, string filetype, string filename)
        {
            string AzurePath = "";
            DataSet dsServerPath = new BL_Common.Form_Common_Method().SelectServerFolderPath();

            if (dsServerPath != null)
            {
                AzurePath = dsServerPath.Tables[0].Rows[0]["AzurePath"].ToString();
            }

            if (!FilePath.Contains(AzurePath))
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
            }
            else if (new BL_Common.AzureStorage().downloadFile_New(FilePath))
            {

                using (ZipFile zip = new ZipFile())
                {
                    zip.AlternateEncodingUsage = ZipOption.AsNecessary;
                    string file = System.IO.Path.GetFileName(FilePath);
                    string downloadImagepath = @"C:\MyImages";
                    string finalFileName = string.Empty;
                    finalFileName = System.IO.Path.Combine(downloadImagepath, file);
                    zip.AddFile(finalFileName, "Files").FileName = filename;

                    Response.ContentType = "application/zip";
                    Response.AddHeader("content-disposition", "attachment; filename=" + string.Concat(System.IO.Path.GetFileNameWithoutExtension(finalFileName) + ".zip"));
                    zip.Save(Response.OutputStream);


                    DirectoryInfo dinfo = new DirectoryInfo(downloadImagepath);
                    FileInfo[] args = dinfo.GetFiles();

                    for (int j = 0; j < args.Length; j++)
                    {
                        args[j].Delete();
                    }
                    Response.End();
                }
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CustomerDocuments_DataSet"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CustomerDocuments_DataSet"];
                ViewState["PP_CustomerDocuments_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CustomerDocuments_DataSet"];
                    if (e.Item.OwnerGridID == grdAttachments.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                    ViewState["PP_CustomerDocuments_DataSet"] = SQL_MyDataSet_Detail_Information;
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
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CustomerDocuments_DataSet"];
                for (int i = 0; i < grdAttachments.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAttachments, (ViewState["PP_CustomerDocuments_DataSet"] as DataSet).Tables[0], "Edit", "Delete", i);

                    if (grdAttachments.Items[i]["FileType"].Text.ToUpper() == "PNG" || grdAttachments.Items[i]["FileType"].Text.ToUpper() == "JPG"
                        || grdAttachments.Items[i]["FileType"].Text.ToUpper() == "JPEG")
                    {
                        grdAttachments.Items[i]["FileContent"].FindControl("rbiFileContent").Visible = true;
                        grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1").Visible = false;

                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview").Visible = true;
                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview1").Visible = false;
                    }
                    else if (grdAttachments.Items[i]["FileType"].Text.ToUpper() == "PDF")
                    {
                        grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1").Visible = true;
                        grdAttachments.Items[i]["FileContent"].FindControl("rbiFileContent").Visible = false;
                        (grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1") as RadBinaryImage).ImageUrl = "~/Image/pdf_icon3.jpg";

                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview").Visible = false;
                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview1").Visible = true;
                    }
                    else if (grdAttachments.Items[i]["FileType"].Text.ToUpper() == "XLS" || grdAttachments.Items[i]["FileType"].Text.ToUpper() == "XLSX")
                    {
                        grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1").Visible = true;
                        grdAttachments.Items[i]["FileContent"].FindControl("rbiFileContent").Visible = false;
                        (grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1") as RadBinaryImage).ImageUrl = "~/Image/Excel_icon_2.png";
                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview").Visible = false;
                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview1").Visible = true;
                    }
                    else if (grdAttachments.Items[i]["FileType"].Text.ToUpper() == "TXT")
                    {
                        grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1").Visible = true;
                        grdAttachments.Items[i]["FileContent"].FindControl("rbiFileContent").Visible = false;
                        (grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1") as RadBinaryImage).ImageUrl = "~/Image/txtfile_icon_1.jpg";
                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview").Visible = false;
                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview1").Visible = true;
                    }
                    else if (grdAttachments.Items[i]["FileType"].Text.ToUpper() == "DOC" || grdAttachments.Items[i]["FileType"].Text.ToUpper() == "DOCX")
                    {
                        grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1").Visible = true;
                        grdAttachments.Items[i]["FileContent"].FindControl("rbiFileContent").Visible = false;
                        (grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1") as RadBinaryImage).ImageUrl = "~/Image/DocFile_icon1.png";
                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview").Visible = false;
                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview1").Visible = true;
                    }
                    else if (grdAttachments.Items[i]["FileType"].Text.ToUpper() == "EML")
                    {
                        grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1").Visible = true;
                        grdAttachments.Items[i]["FileContent"].FindControl("rbiFileContent").Visible = false;
                        (grdAttachments.Items[i]["FileContent"].FindControl("RadBinaryImage1") as RadBinaryImage).ImageUrl = "~/Image/mail_tick.png";
                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview").Visible = false;
                        grdAttachments.Items[i]["FileContent"].FindControl("lnkbtnview1").Visible = true;
                    }
                }

                ViewState["SetReadOnlyColumn_Attachment"] = false;
            }
        }

        protected void grdAttachments_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAttachments.DataSource = (ViewState["PP_CustomerDocuments_DataSet"] as DataSet);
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

            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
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
                            if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                            {

                                varControlArrayList.Add(hdfCustomerID);
                                varControlArrayList.Add(txtCode);
                                varControlArrayList.Add(txtDescription);
                                varControlArrayList.Add(null);
                                varControlArrayList.Add(null);

                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);
                                if (txtCode.Text != "")
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttachments);
                                }
                                else
                                {
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                }
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataTable)ViewState["UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }

    }
}