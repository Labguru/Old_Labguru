using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;
using System.Collections;
using System.IO;
using System.Net;
using Newtonsoft.Json;
using Microsoft.WindowsAzure.Storage.Blob;
using Microsoft.WindowsAzure.Storage;
using Ionic.Zip;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_DM_MDocument_Upload : System.Web.UI.Page
    {
        //*** Replace TM_MTicketType With the your table name
        //*** Replace WS_TicketManagement With Your Module Name
        //*** Add Form related Message In Table.
        WS_DentaSoft.WS_Admin objWS_Admin;

        #region Varibles_Declaration

        //*** Changes required if module is different
        WS_DentaSoft.WS_TicketManagement objWS_TicketManagement;
        #endregion 

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Clear();
            if (!Page.IsPostBack)
            {

                try
                {
                    ViewState["DocumnetSubCategoryID"] = 0;
                    ViewState["DocumnetCategoryID"] = 0;
                    ViewState["DocumnetCategory"] = "";
                    ViewState["DocumnetSubCategory"] = "";
                    ViewState["saveInfo"] = true;
                    ViewState["DocumnetSubCategoryID"] = Request.QueryString["DocumnetSubCategoryID"];
                    ViewState["DocumnetCategoryID"] = Request.QueryString["DocumnetCategoryID"];
                    ViewState["DocumnetCategory"] = Request.QueryString["DocumnetCategory"];
                    ViewState["DocumnetSubCategory"] = Request.QueryString["DocumnetSubCategory"];
                    lblScreenInformation.Text = "DOCUMENT UPLOADED FOR " + Convert.ToString(ViewState["DocumnetCategory"]).ToUpper() + " " + Convert.ToString(ViewState["DocumnetSubCategory"]).ToUpper();


                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_DM_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

                    Set_Grid_Value_From_DataSet(false, Convert.ToInt32(BL_Common.Common.Enum_SituationID.None));
                    //string jscript = "function UploadComplete(){" + ClientScript.GetPostBackEventReference(LinkButton1, "") + "};";
                    //Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "FileCompleteUpload", jscript, true);

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                    ViewState["SetReadOnlyColumn_Attachment"] = true;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    Session["PageNameForUploadFiles"] = "pg_DM_MDocument_Upload";
                    Session["PageID"] = (short)BL_Common.Common.Enum_SoftwareSubComponent.DM_DocumentSubCategory;

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_TicketManagement = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                objWS_Admin = new WS_DentaSoft.WS_Admin();
                int varError_Number = 0;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    if (grdAttachments.Items.Count == 0)
                    {
                        ajxmngr.Alert("Nothing to save...");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAttachments);
                        return;
                    }
                    if ((bool)ViewState["saveInfo"] == false)
                    {
                        if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                        {
                            //*** Screen wise changes for parameters
                            SaveFilesToServer((DataSet)Session["DM_MDocumnet_Upload"]);

                            varError_Number = objWS_Admin.Insert(Convert.ToInt32(ViewState["DocumnetSubCategoryID"]), Convert.ToInt32(ViewState["DocumnetCategoryID"]),
                                  (DataSet)Session["DM_MDocumnet_Upload"]);

                            ViewState["saveInfo"] = true;
                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                ajxmngr.Alert("Record inserted successfully.");
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                Set_Grid_Value_From_DataSet(false, Convert.ToInt32(BL_Common.Common.Enum_SituationID.None));
                            }
                            //$$$ If insert into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {

                    ajxmngr.Alert(ex.Message);

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_TicketManagement = null;
                }
            }
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //Exit
        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad, int SituationID)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();

                objWS_Admin = new WS_DentaSoft.WS_Admin();

                SQL_MyDataSet_Detail_Information = objWS_Admin.Search_Documnet_SubCategoryDetail(
                    Convert.ToInt32(ViewState["DocumnetSubCategoryID"]),
                    Convert.ToInt32(ViewState["DocumnetCategoryID"]), SituationID,
                    Convert.ToInt32(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue));

                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Document(s) Found !!!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnAdd);
                }
                Session["DM_MDocumnet_Upload"] = SQL_MyDataSet_Detail_Information;
                Session["PP_TicketAttachments_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                ViewState["SetReadOnlyColumn_Attachment"] = true;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }

        }

        private void Set_Grid_Value_From_DataSet(bool varFromClearScreen, int SituationID)
        {
            try
            {
                if (Search_Detail_Information(varFromClearScreen, SituationID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["DM_MDocumnet_Upload"];

                    grdAttachments.DataSource = (Session["DM_MDocumnet_Upload"] as DataSet);
                    grdAttachments.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

            }
        }

        protected void grdAttachments_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAttachments.DataSource = (Session["DM_MDocumnet_Upload"] as DataSet);
            }
        }

        protected void grdAttachments_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_Attachment"] == true)
            {
                for (int i = 0; i < grdAttachments.Items.Count; i++)
                {
                    grdAttachments.Items[i].Edit = true;
                    //BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAttachments, (Session["DM_MDocumnet_Upload"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["SetReadOnlyColumn_Attachment"] = false;
                grdAttachments.Rebind();
            }
        }

        //protected void LinkButton1_Click(object sender, EventArgs e)
        //{
        //    SetImageAvailableNew();
        //}

        protected void btnUploadFiles_Click(object sender, EventArgs e)
        {
            string varResult = new BL_Common.Form_Common_Method().Save_Files_Repository(fluploadRx, Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/DM"), "", "", 0, "");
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
            DataSet SQL_MyDataSet_Detail_Information = (DataSet)Session["DM_MDocumnet_Upload"];

            DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/DM"));
            FileInfo[] args = dinfo.GetFiles();
            string FolderPath, varVirtualPath;
            DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.DM_Document_Category);
            int DocumentslocationID = Convert.ToInt32(dsServerPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : dsServerPath.Tables[0].Rows[0]["Documents_location"]);
            if (args.Length == 0)
            {
                ajxmngr.Alert("Please Select File To Upload.");
                return;
            }
            FolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["PhysicalFilePath"]);
            varVirtualPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["VirtualPath"]);
            FolderPath = FolderPath + ViewState["DocumnetCategory"] + "/" + ViewState["DocumnetSubCategory"];
            varVirtualPath = varVirtualPath + "/" + "Document Managment/" + ViewState["DocumnetCategory"] + "/" + ViewState["DocumnetSubCategory"];
            if (SQL_MyDataSet_Detail_Information != null)
            {
                string varFileName, varFileType;
                string varFileNameWithoutExtension;
                long varFileLength;
                string Filecollection = "";
                string varFilePath = Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/DM");


                for (int j = 0; j < args.Length; j++)
                {
                    varFileName = args[j].Name;
                    varFileLength = args[j].Length;
                    varFileNameWithoutExtension = varFileName.Substring(0, varFileName.LastIndexOf('.'));
                    varFileType = varFileName.Substring(varFileName.LastIndexOf('.') + 1);

                    DataRow dr_NewRow = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    byte[] varImageArray = new byte[varFileLength];

                    string vardatasetFileName1 = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].AsEnumerable().Where(r => r.Field<string>("FileName").ToUpper() == varFileName.ToString().ToUpper() && r.Field<string>("FileType").ToUpper() == varFileType.ToString().ToUpper()));

                    //var query = from r in SQL_MyDataSet_Detail_Information.Tables[0].AsEnumerable()
                    //            where r.Field<string>("FileName").ToString().ToUpper() == varFileName.ToString().ToUpper()
                    //                  && r.Field<string>("FileType").ToString().ToUpper() == varFileType.ToString().ToUpper()
                    //            select r;
                    DataRow[] drExisting1 = SQL_MyDataSet_Detail_Information.Tables[0].Select("FileName = '" + varFileNameWithoutExtension.ToString().ToUpper() + "' and FileType = '" + varFileType.ToString().ToUpper() + "'");

                    if (drExisting1.Length == 0)
                    {
                        if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                        {

                            BinaryReader binReader = new BinaryReader(args[j].Open(FileMode.Open));
                            int varResult = binReader.Read(varImageArray, 0, (int)varFileLength);
                            dr_NewRow["FileContent"] = varImageArray;
                            binReader.Close();
                        }
                        dr_NewRow["FileName"] = varFileNameWithoutExtension.ToUpper();
                        dr_NewRow["FileType"] = varFileType.ToUpper();
                        dr_NewRow["FileSize"] = varFileLength;
                        dr_NewRow["Edit"] = false;
                        dr_NewRow["Delete"] = false;
                        dr_NewRow["DocumentID"] = 0;
                        dr_NewRow["DocumentDetailID"] = 0;
                        dr_NewRow["PhysicalFilePath"] = FolderPath;
                        dr_NewRow["VirtualFilePath"] = varVirtualPath;
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(dr_NewRow);
                        ViewState["saveInfo"] = false;
                        Filecollection = Filecollection + "," + varFileName;


                    }
                }

                if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                {
                    for (int p = 0; p < args.Length; p++)
                    {
                        args[p].Delete();
                    }
                }
                else
                {
                    Session["Repository_Path_D"] = varFilePath;
                    Session["Repository_Files_D"] = Filecollection.Substring(1);
                }
                ViewState["SetReadOnlyColumn_Attachment"] = true;
                Session["DM_MDocumnet_Upload"] = SQL_MyDataSet_Detail_Information;
                grdAttachments.DataSource = SQL_MyDataSet_Detail_Information;
                grdAttachments.Rebind();
            }
        }



        protected void btnAdd_Click(object sender, EventArgs e)
        {
            pnlAddAttachement.Visible = !pnlAddAttachement.Visible;
        }

        protected void lnkbtnview_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            string varFileType = "", strLength, strName;

            if (Session["DM_MDocumnet_Upload"] != null)
            {
                byte[] varImage = null;
                //fn
                varImage = new BL_Common.AzureStorage().GetBytesFromFilePath((Session["DM_MDocumnet_Upload"] as DataSet).Tables[0].Rows[item.ItemIndex]["ImageFile"].ToString());
                varFileType = (Session["DM_MDocumnet_Upload"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileType"].ToString();
                strLength = (Session["DM_MDocumnet_Upload"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileSize"].ToString();
                strName = (Session["DM_MDocumnet_Upload"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileName"].ToString();

                string varImageFile = (Session["DM_MDocumnet_Upload"] as DataSet).Tables[0].Rows[item.ItemIndex]["ImageFile"].ToString();
                if (varImage != null)
                {
                    string filepath = (Session["DM_MDocumnet_Upload"] as DataSet).Tables[0].Rows[item.ItemIndex]["PhysicalFilePath"].ToString();
                    string filename = (Session["DM_MDocumnet_Upload"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileName"].ToString() + "." + (Session["DM_MDocumnet_Upload"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileType"].ToString();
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
            //else  if (new BL_Common.AzureStorage().URLExists(FilePath))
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

        private void SaveFilesToServer(DataSet AttachmentsDataSet)
        {
            //Get the Folder path
            string FolderPath, varVirtualPath;
            DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.DM_Document_Category);
            if (dsServerPath != null)
            {
                FolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["PhysicalFilePath"]);
                varVirtualPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["VirtualPath"]);

                FolderPath = FolderPath + ViewState["DocumnetCategory"] + "/" + ViewState["DocumnetSubCategory"] + "/";

                int DocumentslocationID = Convert.ToInt32(dsServerPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : dsServerPath.Tables[0].Rows[0]["Documents_location"]);
                string ContainerName = Convert.ToString(dsServerPath.Tables[0].Rows[0]["ContainerName"]);
                string AzureFolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["FolderPath"]);
                AzureFolderPath = System.IO.Path.Combine(AzureFolderPath, Convert.ToString(ViewState["DocumnetCategory"]), Convert.ToString(ViewState["DocumnetSubCategory"]));

                string StorageConnectionString = Convert.ToString(dsServerPath.Tables[0].Rows[0]["StorageConnectionString"]);

                AttachmentsDataSet.Tables[0].Rows.Cast<DataRow>().ToList().ForEach(r => r.SetField("PhysicalFilePath", FolderPath));
                Session["DM_MDocumnet_Upload"] = AttachmentsDataSet;
                //Save files to server
                varVirtualPath = varVirtualPath + ViewState["DocumnetCategory"] + "/" + ViewState["DocumnetSubCategory"];
                foreach (DataRow drow in AttachmentsDataSet.Tables[0].Rows)
                {
                    if (Convert.ToBoolean(drow["delete"]) == false)
                    {

                        string FileType = Convert.ToString(drow["FileType"]).ToUpper();
                        string FileName = Convert.ToString(drow["FileName"]).ToUpper();
                        if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                        {
                            if (!System.IO.Directory.Exists(FolderPath))
                            {
                                System.IO.Directory.CreateDirectory(FolderPath);
                            }

                            byte[] imageBytes = (byte[])drow["FileContent"];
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
                                        else if (FileType.ToUpper().Equals("MP3") || FileType.ToUpper().Equals("WAV") || FileType.ToUpper().Equals("OGG") || FileType.ToUpper().Equals("3GPP") || FileType.ToUpper().Equals("3GP"))
                                        {
                                            if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                                File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                        }
                                        else if (FileType.ToUpper().Equals("RAR") || FileType.ToUpper().Equals("RAR"))
                                        {
                                            if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                                File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                        }
                                        else if (FileType.ToUpper().Equals("ZIP") || FileType.ToUpper().Equals("ZIP"))
                                        {
                                            if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                                File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                        }
                                        else
                                        {
                                            if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                                File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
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

                                string fullpath = Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/DM/" + FileName + "." + FileType);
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
                }
            }
        }

        protected void lnkbtnStatus_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton imgbtnverify = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnverify.NamingContainer;
                int varDocumentDetailID, varStatusID = 0;
                string varPhysicalFilePath, varFileName, varFileType, varStatus;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                varDocumentDetailID = Convert.ToInt32((item["DocumentDetailID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["DocumentDetailID"].Controls[0] as RadNumericTextBox).Text);//Convert.ToInt32(item["DocumentDetailID"].Text == "" ? "0" : item["DocumentDetailID"].Text);
                if (varDocumentDetailID != 0)
                {
                    DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.DM_Document_Category);
                    int DocumentslocationID = Convert.ToInt32(dsServerPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : dsServerPath.Tables[0].Rows[0]["Documents_location"]);
                    string ContainerName = Convert.ToString(dsServerPath.Tables[0].Rows[0]["ContainerName"]);
                    string AzureFolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["FolderPath"]);
                    AzureFolderPath = System.IO.Path.Combine(AzureFolderPath, Convert.ToString(ViewState["DocumnetCategory"]), Convert.ToString(ViewState["DocumnetSubCategory"]));

                    string StorageConnectionString = Convert.ToString(dsServerPath.Tables[0].Rows[0]["StorageConnectionString"]);
                    varPhysicalFilePath = Convert.ToString((item["PhysicalFilePath"].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["PhysicalFilePath"].Controls[0] as TextBox).Text);
                    //varPhysicalFilePath = item["PhysicalFilePath"].Text;
                    varFileName = Convert.ToString((item["FileName"].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["FileName"].Controls[0] as TextBox).Text);
                    varFileType = Convert.ToString((item["FileType"].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["FileType"].Controls[0] as TextBox).Text);
                    varStatus = Convert.ToString((item["StatusID"].Controls[0] as RadComboBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["StatusID"].Controls[0] as RadComboBox).Text);
                    varStatusID = Convert.ToInt32((item["StatusID"].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["StatusID"].Controls[0] as RadComboBox).SelectedValue);
                    varStatus = "_" + varStatus;

                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                    int varError_Number = 0;
                    varError_Number = objWS_Admin.Update(varDocumentDetailID, varStatusID, varStatus, objLogin_Information.LoginUserID);
                    string varOldFullPath = varPhysicalFilePath + varFileName + "." + varFileType;
                    string varNewFilename = varPhysicalFilePath + varFileName + varStatus + "." + varFileType;
                    if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                    {
                        System.IO.File.Move(varOldFullPath, varNewFilename);
                    }
                    else
                    {
                        #region Cloud storage Rename code...
                        CloudStorageAccount storageAccount = CloudStorageAccount.Parse(StorageConnectionString);
                        CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
                        CloudBlobContainer container = bc.GetContainerReference(System.IO.Path.Combine(ContainerName, AzureFolderPath));

                        new BL_Common.AzureStorage().Rename(container, varFileName + "." + varFileType, varFileName + varStatus + "." + varFileType);

                        #endregion
                    }
                    Set_Grid_Value_From_DataSet(false, Convert.ToInt32(BL_Common.Common.Enum_SituationID.None));
                    item.Enabled = false;
                }
                else
                {
                    ajxmngr.Alert("save the Record first");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }



        protected void grdAttachments_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAttachments, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item["StatusID"].Controls[0] as RadComboBox).Height = 60;
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/DM"));
            FileInfo[] args = dinfo.GetFiles();
            for (int j = 0; j < args.Length; j++)
            {
                args[j].Delete();
            }
            grdAttachments.Rebind();
        }

        protected void dsStatus_Init(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_DM_Status);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (Session["DM_MDocumnet_Upload"] as DataSet);
                for (int i = 0; i < grdAttachments.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StatusID"] = (grdAttachments.Items[i]["StatusID"].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdAttachments.Items[i]["StatusID"].Controls[0] as RadComboBox).SelectedValue;
                }
                Session["DM_MDocumnet_Upload"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void cmbStatus_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            Set_Grid_Value_From_DataSet(false, Convert.ToInt32(BL_Common.Common.Enum_SituationID.None));
        }
    }
}

