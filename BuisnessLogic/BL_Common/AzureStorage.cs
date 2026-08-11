using Azure.Storage.Blobs;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace BL_Common
{
    public class AzureStorage
    {
        public void UploadBlob(CloudBlobContainer container, string keys, string fileName)
        {
            keys = keys.ToUpper();
            CloudBlockBlob b = container.GetBlockBlobReference(keys);
            using (var fs = System.IO.File.Open(fileName, FileMode.Open, FileAccess.Read, FileShare.None))
            {
                b.UploadFromStream(fs);
            }
        }
        public void UploadBlob_HTML(CloudBlobContainer container, string keys, string fileName)
        {
            keys = keys.ToUpper();
            CloudBlockBlob b = container.GetBlockBlobReference(keys);
            using (var fs = System.IO.File.Open(fileName, FileMode.Open, FileAccess.Read, FileShare.None))
            {
                b.Properties.ContentType = "text/html";
                b.UploadFromStream(fs);
            }
        }

        public void UploadBlob_PDF(CloudBlobContainer container, string keys, string fileName)
        {
            keys = keys.ToUpper();
            CloudBlockBlob b = container.GetBlockBlobReference(keys);
            using (var fs = System.IO.File.Open(fileName, FileMode.Open, FileAccess.Read, FileShare.None))
            {
                b.Properties.ContentType = "application/pdf";
                b.UploadFromStream(fs);
            }
        }

        static void writeAzureDirectoriesToConsole(IEnumerable<CloudBlobContainer> containers)
        {
            foreach (var container in containers)
            {
                string indent = "";
                Console.WriteLine("Container: " + container.Name);

                // Pass Ienumerable to recursive function to get "subdirectories":
                Console.WriteLine(getContainerDirectories(container.ListBlobs(), indent));
            }
        }

        static string getContainerDirectories(IEnumerable<IListBlobItem> blobList, string indent)
        {
            // Indent each item in the output for the current subdirectory:
            indent = indent + "  ";
            StringBuilder sb = new StringBuilder("");

            // First list all the actual FILES within 
            // the current blob list. No recursion needed:
            foreach (var item in blobList.Where
            ((blobItem, type) => blobItem is CloudBlockBlob))
            {
                var blobFile = item as CloudBlockBlob;
                sb.AppendLine(indent + blobFile.Name);
            }

            // List all additional subdirectories 
            // in the current directory, and call recursively:
            foreach (var item in blobList.Where
            ((blobItem, type) => blobItem is CloudBlobDirectory))
            {
                var directory = item as CloudBlobDirectory;
                sb.AppendLine(indent + directory.Prefix.ToUpper());

                // Call this method recursively to retrieve subdirectories within the current:
                sb.AppendLine(getContainerDirectories(directory.ListBlobs(), indent));
            }
            return sb.ToString();
        }

        public byte[] GetBytesFromFilePath(string Path)
        {
            string AzurePath = "", ContainerName = "", StorageConnectionString = "", AzureAbsolutePath = "";
            bool replacepath = false;
            DataSet dsServerPath = new BL_Common.Form_Common_Method().SelectServerFolderPath();

            if (dsServerPath != null)
            {
                AzurePath = dsServerPath.Tables[0].Rows[0]["AzurePath"].ToString();
                ContainerName = dsServerPath.Tables[0].Rows[0]["ContainerName"].ToString();
                StorageConnectionString = Convert.ToString(dsServerPath.Tables[0].Rows[0]["StorageConnectionString"]);
                AzureAbsolutePath = dsServerPath.Tables[0].Rows[0]["AzureAbsolutePath"].ToString();
                replacepath = Convert.ToBoolean(dsServerPath.Tables[0].Rows[0]["replacepath"].ToString());
            }

            byte[] photo = { 1, 2, 3 }; ;

            try
            {


                if (!Path.Contains(AzurePath))
                {
                    FileInfo myfile = new FileInfo(Path);
                    if (myfile.Exists)
                    {
                        photo = File.ReadAllBytes(Path);
                        return photo;
                    }
                }
                //else if (URLExists(Path))
                //{
                //    if (replacepath)
                //    {
                //        Path = Path.Replace(AzurePath, AzureAbsolutePath);
                //    }
                //    using (var webClient = new WebClient())
                //    {
                //        photo = webClient.DownloadData(Path);
                //    }
                //}
                else
                {
                    DataSet AzureFileDetail = new BL_Common.Form_Common_Method().Get_AzureFiles(Path);

                    if (AzureFileDetail != null)
                    {
                        string AzureFolderPath = "";// "PerRX/2020/September";
                        string BlobName = "";//"PRERX_09022020171403.JPEG";
                        AzureFolderPath = AzureFileDetail.Tables[0].Rows[0]["path"].ToString();
                        BlobName = AzureFileDetail.Tables[0].Rows[0]["FileName"].ToString();
                        CloudStorageAccount storageAccount = CloudStorageAccount.Parse(StorageConnectionString);
                        CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
                        CloudBlobContainer container = bc.GetContainerReference(System.IO.Path.Combine(ContainerName, AzureFolderPath));

                        CloudBlockBlob blockBlob = container.GetBlockBlobReference(BlobName);
                        blockBlob.FetchAttributes();
                        photo = new byte[blockBlob.Properties.Length];
                        blockBlob.DownloadToByteArray(photo, 0);
                    }
                }
            }
            catch (Exception)
            {

                return photo;
            }

            return photo;
        }




        public bool URLExists(string url)
        {
            string AzurePath = "", AzureAbsolutePath = "";
            bool replacepath = false;
            DataSet dsServerPath1 = new BL_Common.Form_Common_Method().SelectServerFolderPath();

            if (dsServerPath1 != null)
            {
                AzurePath = dsServerPath1.Tables[0].Rows[0]["AzurePath"].ToString();
                AzureAbsolutePath = dsServerPath1.Tables[0].Rows[0]["AzureAbsolutePath"].ToString();
                replacepath = Convert.ToBoolean(dsServerPath1.Tables[0].Rows[0]["replacepath"].ToString());
            }

            if (replacepath)
            {
                url = url.Replace(AzurePath, AzureAbsolutePath);
            }
            HttpWebResponse response = null;
            // System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(url);
            request.Method = "HEAD";

            bool exists;
            //try
            //{
            System.Net.ServicePointManager.Expect100Continue = false;
            response = (HttpWebResponse)request.GetResponse();
            exists = true;
            //}
            //catch (Exception ex)
            //{
            //    exists = false;
            //}
            //finally
            //{
            //    if (response != null)
            //    {
            //        response.Close();
            //    }
            //}
            return exists;
        }


        public void UploadFileOnAzure(int FolderID, string filName, string FileSavePath, string Directory)
        {
            DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath(FolderID);
            if (dsServerPath != null)
            {
                int DocumentslocationID = Convert.ToInt32(dsServerPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : dsServerPath.Tables[0].Rows[0]["Documents_location"]);
                if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Azure_Location)
                {
                    string StorageConnectionString = Convert.ToString(dsServerPath.Tables[0].Rows[0]["StorageConnectionString"]);
                    string ContainerName = Convert.ToString(dsServerPath.Tables[0].Rows[0]["ContainerName"]);
                    string AzureFolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["FolderPath"]);

                    if (FileSavePath.Contains(AzureFolderPath))
                    {
                        AzureFolderPath = FileSavePath;
                    }
                    else
                    {
                        AzureFolderPath = System.IO.Path.Combine(AzureFolderPath, FileSavePath);
                    }

                    CloudStorageAccount storageAccount = CloudStorageAccount.Parse(StorageConnectionString);
                    CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
                    CloudBlobContainer container = bc.GetContainerReference(System.IO.Path.Combine(ContainerName, AzureFolderPath));
                    //container.CreateIfNotExists();

                    string key = Path.GetFileName(filName);
                    UploadBlob(container, key, filName);

                    System.IO.File.Delete(filName);
                }
            }
        }

        public void UploadFileOnAzure_2020(string filPath, string StorageConnectionString, string AzureFolderPath)
        {

            CloudStorageAccount storageAccount = CloudStorageAccount.Parse(StorageConnectionString);
            CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
            CloudBlobContainer container = bc.GetContainerReference(AzureFolderPath);
            //container.CreateIfNotExists();

            string key = Path.GetFileName(filPath);
            UploadBlob_PDF(container, key, filPath);

            System.IO.File.Delete(filPath);
        }

        //public bool downloadFile(string url)
        //{
        //    bool downloadresult = false;
        //    try
        //    {
        //        string file = System.IO.Path.GetFileName(url);

        //        var webClient = new WebClient();
        //        byte[] imageBytes = webClient.DownloadData(url);

        //        string downloadImagepath = @"C:\MyImages";
        //        string finalFileName = string.Empty;
        //        string directoryTomake;
        //        finalFileName = System.IO.Path.Combine(downloadImagepath, file);
        //        directoryTomake = downloadImagepath;

        //        if (!(Directory.Exists(directoryTomake)))
        //            Directory.CreateDirectory(directoryTomake);

        //        if (file != null)
        //        {
        //            try
        //            {
        //                using (var fileStream = System.IO.File.Create(finalFileName))
        //                {
        //                    using (BinaryWriter bw = new BinaryWriter(fileStream))
        //                    {
        //                        bw.Write(imageBytes); bw.Close();
        //                        downloadresult = true;
        //                    }
        //                }
        //            }
        //            catch (Exception)
        //            {

        //                downloadresult = false;
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        downloadresult = false;
        //    }
        //    return downloadresult;
        //}


        public bool downloadFile_New(string url)
        {
            bool downloadresult = false;
            try
            {
                string file = System.IO.Path.GetFileName(url);

                //var webClient = new WebClient();
                //byte[] imageBytes = webClient.DownloadData(url);
                byte[] imageBytes = { 1, 2, 3 };
                DataSet AzureFileDetail = new BL_Common.Form_Common_Method().Get_AzureFiles(url);

                if (AzureFileDetail != null)
                {
                    string AzurePath = "", ContainerName = "", StorageConnectionString = "", AzureAbsolutePath = "";
                    bool replacepath = false;
                    DataSet dsServerPath = new BL_Common.Form_Common_Method().SelectServerFolderPath();

                    if (dsServerPath != null)
                    {
                        AzurePath = dsServerPath.Tables[0].Rows[0]["AzurePath"].ToString();
                        ContainerName = dsServerPath.Tables[0].Rows[0]["ContainerName"].ToString();
                        StorageConnectionString = Convert.ToString(dsServerPath.Tables[0].Rows[0]["StorageConnectionString"]);
                        AzureAbsolutePath = dsServerPath.Tables[0].Rows[0]["AzureAbsolutePath"].ToString();
                        replacepath = Convert.ToBoolean(dsServerPath.Tables[0].Rows[0]["replacepath"].ToString());
                    }
                    string AzureFolderPath = "";// "PerRX/2020/September";
                    string BlobName = "";//"PRERX_09022020171403.JPEG";
                    AzureFolderPath = AzureFileDetail.Tables[0].Rows[0]["path"].ToString();
                    BlobName = AzureFileDetail.Tables[0].Rows[0]["FileName"].ToString();
                    CloudStorageAccount storageAccount = CloudStorageAccount.Parse(StorageConnectionString);
                    CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
                    CloudBlobContainer container = bc.GetContainerReference(System.IO.Path.Combine(ContainerName, AzureFolderPath));

                    CloudBlockBlob blockBlob = container.GetBlockBlobReference(BlobName);
                    blockBlob.FetchAttributes();
                    imageBytes = new byte[blockBlob.Properties.Length];
                    blockBlob.DownloadToByteArray(imageBytes, 0);
                }

                string downloadImagepath = @"C:\MyImages";
                string finalFileName = string.Empty;
                string directoryTomake;
                finalFileName = System.IO.Path.Combine(downloadImagepath, file);
                directoryTomake = downloadImagepath;

                if (!(Directory.Exists(directoryTomake)))
                    Directory.CreateDirectory(directoryTomake);

                if (file != null)
                {
                    try
                    {
                        using (var fileStream = System.IO.File.Create(finalFileName))
                        {
                            using (BinaryWriter bw = new BinaryWriter(fileStream))
                            {
                                bw.Write(imageBytes); bw.Close();
                                downloadresult = true;
                            }
                        }
                    }
                    catch (Exception)
                    {

                        downloadresult = false;
                    }
                }
            }
            catch (Exception)
            {
                downloadresult = false;
            }
            return downloadresult;
        }

        public void Rename(CloudBlobContainer container, string oldName, string newName)
        {
            //Warning: this Wait() is bad practice and can cause deadlock issues when used from ASP.NET applications
            RenameAsync(container, oldName, newName).Wait();
        }

        public async Task RenameAsync(CloudBlobContainer container, string oldName, string newName)
        {
            try
            {
                CloudBlockBlob source = (CloudBlockBlob)await container.GetBlobReferenceFromServerAsync(oldName);
                CloudBlockBlob target = container.GetBlockBlobReference(newName);
                CloudBlockBlob sourceBlob = container.GetBlockBlobReference(oldName);
                target.StartCopy(sourceBlob.Uri);


                while (target.CopyState.Status == CopyStatus.Pending)
                    await Task.Delay(100);

                if (target.CopyState.Status != CopyStatus.Success)
                    throw new Exception("Rename failed: " + target.CopyState.Status);

                await sourceBlob.DeleteAsync();
            }
            catch (Exception ex)
            {

            }
        }



        //public byte[] Get_AzureByteArray(int FolderID, string filName, string FileSavePath, string Directory)
        //{
        //    DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath(FolderID);
        //    if (dsServerPath != null)
        //    {
        //        int DocumentslocationID = Convert.ToInt32(dsServerPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : dsServerPath.Tables[0].Rows[0]["Documents_location"]);
        //        if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Azure_Location)
        //        {
        //            string StorageConnectionString = Convert.ToString(dsServerPath.Tables[0].Rows[0]["StorageConnectionString"]);
        //            string ContainerName = Convert.ToString(dsServerPath.Tables[0].Rows[0]["ContainerName"]);
        //            string AzureFolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["FolderPath"]);


        //            GetContainer(ContainerName);
        //            CloudBlockBlob blockBlob = BlobContainer.GetBlockBlobReference(BlobName);
        //            blockBlob.FetchAttributes();
        //            byte[] byteArray = new byte[blockBlob.Properties.Length];
        //            blockBlob.DownloadToByteArray(byteArray, 0);
        //            return byteArray;
        //        }
        //    }
        //}
    }
}
