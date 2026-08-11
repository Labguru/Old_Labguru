using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Telerik.Web.UI;
using System.Collections;
using System.IO;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;

namespace DentaSoft.General
{
    public partial class pg_General_TUploadScannedFiles : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    //if (Convert.ToString(Request["FileName"]) !="...")
                    //{
                    //    if (Session["FilePath"] != null)
                    //    {
                    //        System.Diagnostics.Process.Start(@"" + Session["FilePath"] + "");
                    //    }

                    //}
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {

                }
            }
        }

        private void SaveFilesToServer(FileUpload fuBtnpath)
        {
            //Get the Folder path
            string FolderPath;

            int varfolderID = (int)BL_Common.Common.Enum_FolderID.MM_Module;
            if (Convert.ToString(Request["Flag"]) == "2")
            {
                varfolderID = (int)BL_Common.Common.Enum_FolderID.InboundShippingDocument;
            }
            DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath(varfolderID);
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

                int DocumentslocationID = Convert.ToInt32(dsServerPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : dsServerPath.Tables[0].Rows[0]["Documents_location"]);
                string ContainerName = Convert.ToString(dsServerPath.Tables[0].Rows[0]["ContainerName"]);
                string AzureFolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["FolderPath"]);
                AzureFolderPath = System.IO.Path.Combine(AzureFolderPath, CurrentYear, CurrentMonth);
                string StorageConnectionString = Convert.ToString(dsServerPath.Tables[0].Rows[0]["StorageConnectionString"]);



                byte[] imageBytes = (byte[])fuBtnpath.FileBytes;
                string FileType = fuBtnpath.FileName.Substring(fuBtnpath.FileName.LastIndexOf('.') + 1); ;
                string FileName = Convert.ToString(fuBtnpath.FileName);

                Session["FileName"] = fuBtnpath.FileName.ToUpper();
                Session["FilePath"] = FolderPath;
                Session["FileType"] = FileType.ToUpper();

                {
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
                                //if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                //img.Save(FolderPath + FileName + "." + FileType, format);
                                if (!System.IO.File.Exists(FolderPath + FileName))
                                    img.Save(FolderPath + FileName, format);
                            }
                            else
                            {
                                if (FileType.ToUpper().Equals("PDF"))
                                {
                                    //if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                    //    File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                    if (!System.IO.File.Exists(FolderPath + FileName))
                                        File.WriteAllBytes(FolderPath + FileName, imageBytes);
                                }
                                if (FileType.ToUpper().Equals("DOC") || FileType.ToUpper().Equals("DOCX"))
                                {
                                    //if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                    if (!System.IO.File.Exists(FolderPath + FileName))
                                    {
                                        byte[] wordContent = imageBytes;

                                        //var tmpFile = FolderPath + FileName + "." + FileType;
                                        var tmpFile = FolderPath + FileName;
                                        var tmpFileStream = File.OpenWrite(tmpFile);
                                        tmpFileStream.Write(wordContent, 0, wordContent.Length);
                                        tmpFileStream.Close();
                                    }
                                }
                                if (FileType.ToUpper().Equals("XLS") || FileType.ToUpper().Equals("XLSX"))
                                {
                                    //if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                    //    File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                    if (!System.IO.File.Exists(FolderPath + FileName))
                                        File.WriteAllBytes(FolderPath + FileName, imageBytes);
                                }
                                if (FileType.ToUpper().Equals("TXT"))
                                {
                                    //if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                    if (!System.IO.File.Exists(FolderPath + FileName))
                                    {
                                        byte[] wordContent = imageBytes;

                                        //var tmpFile = FolderPath + FileName + "." + FileType;
                                        var tmpFile = FolderPath + FileName;
                                        var tmpFileStream = File.OpenWrite(tmpFile);
                                        tmpFileStream.Write(wordContent, 0, wordContent.Length);
                                        tmpFileStream.Close();
                                    }
                                }
                                if (FileType.ToUpper().Equals("RAR") || FileType.ToUpper().Equals("RAR"))
                                {
                                    if (!System.IO.File.Exists(FolderPath + FileName))
                                        File.WriteAllBytes(FolderPath + FileName, imageBytes);
                                }
                                if (FileType.ToUpper().Equals("ZIP") || FileType.ToUpper().Equals("ZIP"))
                                {
                                    if (!System.IO.File.Exists(FolderPath + FileName))
                                        File.WriteAllBytes(FolderPath + FileName, imageBytes);
                                }
                            }
                        }

                    }
                }

                if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Azure_Location)
                {
                    try
                    {
                        #region Cloud storage code...
                        CloudStorageAccount storageAccount = CloudStorageAccount.Parse(StorageConnectionString);
                        CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
                        CloudBlobContainer container = bc.GetContainerReference(System.IO.Path.Combine(ContainerName, AzureFolderPath));
                        //container.CreateIfNotExists();

                        string fullpath = FolderPath + FileName;
                        string key = Path.GetFileName(fullpath);
                        new BL_Common.AzureStorage().UploadBlob(container, key, fullpath);

                        System.IO.File.Delete(fullpath);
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



        protected void btnAttach_Click(object sender, EventArgs e)
        {
            if (fuBtnpath.HasFile == true)
            {
                //string CurrentMonth = DateTime.Now.ToString("MMMM");
                //string CurrentYear = DateTime.Now.ToString("yyyy");
                //string varCompletePath = "";
                //string varFileType = "", fileName = "";

                //varFileType = fuBtnpath.PostedFile.FileName.Substring(fuBtnpath.PostedFile.FileName.LastIndexOf('.') + 1);
                //fileName = Convert.ToString(Request["TransNo"]) + "_" + Path.GetFileName(fuBtnpath.PostedFile.FileName);
                //bool exists = false;
                //if (varFileType.ToUpper() == "JPG" || varFileType.ToUpper() == "GIF" || varFileType.ToUpper() == "JPEG")
                //{
                //    varCompletePath = Context.Server.MapPath(Context.Request.ApplicationPath + "/Attachements/ImageFiles/" + CurrentYear + "/" + CurrentMonth + "");
                //    exists = System.IO.Directory.Exists(varCompletePath);
                //    if (!exists)
                //    {
                //        System.IO.Directory.CreateDirectory(varCompletePath);
                //    }
                //    fuBtnpath.PostedFile.SaveAs(Server.MapPath("~/Attachements/ImageFiles//" + CurrentYear + "/" + CurrentMonth + "/") + fileName);
                //    Session["FilePath"] = Server.MapPath("~/Attachements/ImageFiles//" + CurrentYear + "/" + CurrentMonth + "/") + fileName;
                //}
                //else
                //{
                //    varCompletePath = Context.Server.MapPath(Context.Request.ApplicationPath + "/Attachements/Documents//" + CurrentYear + "/" + CurrentMonth + "");
                //    exists = System.IO.Directory.Exists(varCompletePath);
                //    if (!exists)
                //    {
                //        System.IO.Directory.CreateDirectory(varCompletePath);
                //    }
                //    fuBtnpath.PostedFile.SaveAs(Server.MapPath("~/Attachements/Documents//" + CurrentYear + "/" + CurrentMonth + "/") + fileName);
                //    Session["FilePath"] = Server.MapPath("~/Attachements/Documents//" + CurrentYear + "/" + CurrentMonth + "/") + fileName;
                //}

                SaveFilesToServer(fuBtnpath);
                hdfSoftwareSubComponentID.Value = "5," + Convert.ToString(Request["Index"]);
                ScriptManager.RegisterStartupScript(this, GetType(), "CloseWindow", "javascript:SendAndClose();", true);

            }
        }
    }
}
