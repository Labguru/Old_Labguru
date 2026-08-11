using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;
using System.Configuration;
using System.IO;

namespace BL_Common
{
    public static class AzureHelper
    {
        //GET BYTE ARRAY 
        public static byte[] AzureCloudFileinBytesArray(string container, string fileName)
        {
            try
            {
                ////Azure Storage Download
                // Retrieve storage account from connection string.
                CloudStorageAccount storageAccount = CloudStorageAccount.Parse(
                    ConfigurationManager.AppSettings["StorageConnectionString"]);
               
                // Create the blob client.
                CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();

                // Retrieve reference to a previously created container.
                CloudBlobContainer blobcontainer = blobClient.GetContainerReference(container);

                // Retrieve reference to a blob named "myblob.txt"
                CloudBlockBlob blockBlob2 = blobcontainer.GetBlockBlobReference(fileName);

                //string text;
                byte[] resultArray = null;
                using (var memoryStream = new MemoryStream())
                {
                    blockBlob2.DownloadToStream(memoryStream);
                    //text = System.Text.Encoding.UTF8.GetString(memoryStream.ToArray());
                    resultArray = memoryStream.ToArray();
                }
                return resultArray;
            }
            catch (Exception ex) { return null; }
        }
        //Get downloadable File Path from Azure
        public static string AzureCloudFileUristring(string container, string fileName,string StorageConnectionString)
        {
            try
            {
                ////Azure Storage Download
                // Retrieve storage account from connection string.
                CloudStorageAccount storageAccount = CloudStorageAccount.Parse(StorageConnectionString);
                
                // Create the blob client.
                CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();

                // Retrieve reference to a previously created container.
                CloudBlobContainer blobcontainer = blobClient.GetContainerReference(container);

                // Retrieve reference to a blob named "myblob.txt"
                CloudBlockBlob blockBlob2 = blobcontainer.GetBlockBlobReference(fileName);

                return blockBlob2.Uri.AbsoluteUri;

            }
            catch (Exception ex) { return string.Empty; }
        }

        //public static async Task<string> AzureMakeDuplicateCopy(string oldFileName, string newFileName, string container)
        public static string AzureMakeDuplicateCopy(string oldFileName, string newFileName, string container)
        {
            try
            {
                ////Azure Storage Download
                // Retrieve storage account from connection string.
                CloudStorageAccount storageAccount = CloudStorageAccount.Parse(
                    ConfigurationManager.AppSettings["StorageConnectionString"]);
                
                // Create the blob client.
                CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();

                // Retrieve a reference to a container.
                CloudBlobContainer blobcontainer = blobClient.GetContainerReference(container);

                /// <summary>  
                /// 1. Copy the file and name it with a new name  
                /// </summary> 

                CloudBlockBlob blobCopy = blobcontainer.GetBlockBlobReference(newFileName);
                if (!blobCopy.Exists())
                {
                    CloudBlockBlob blob = blobcontainer.GetBlockBlobReference(oldFileName);
                    if (blob.Exists())
                    {
                        blobCopy.StartCopy(blob);
                    }
                }
                return blobCopy.CopyState.Status.ToString();
                //if (!await blobCopy.ExistsAsync())
                //{
                //    CloudBlockBlob blob = blobcontainer.GetBlockBlobReference(oldFileName);

                //    if (await blob.ExistsAsync())
                //    {
                //        await blobCopy.StartCopyAsync(blob);
                //        await blob.DeleteIfExistsAsync();
                //    }
                //}
                //while (blobCopy.CopyState.Status == CopyStatus.Pending)
                //{
                //    Thread.Sleep(500);
                //}
                //return blobCopy.CopyState.Status.ToString();

            }
            catch (Exception ex) { return "Failed"; }
        }
        // Get list of files from Azure having Blob Name
        public static List<string> AzureGetAllFilesList(string container, string blobName)
        {
            List<string> filesList = new List<string>();
            try
            {
                ////Azure Storage Download
                // Retrieve storage account from connection string.
                CloudStorageAccount storageAccount = CloudStorageAccount.Parse(
                    ConfigurationManager.AppSettings["StorageConnectionString"]);
                
                // Create the blob client.
                CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();

                // Retrieve a reference to a container.
                CloudBlobContainer blobcontainer = blobClient.GetContainerReference(container);

                // var items = blobcontainer.ListBlobs();
                var blobs = blobcontainer.ListBlobs(prefix: blobName, useFlatBlobListing: true);
                foreach (var blob in blobs)
                {
                    if (blob is CloudBlockBlob)
                    {
                        var blobFileName = blob.Uri.Segments.Last().Replace("%20", " ");
                        filesList.Add(blobFileName);
                    }

                }
                return filesList;
            }
            catch (Exception ex) { return null; }
        }
        // to upload new file on Azure having Input Stream
        public static bool AzureFileUploadToBlob(Stream inputStream, string FileName, string container)
        {
            try
            {
                ////Azure Storage Download
                // Retrieve storage account from connection string.
                CloudStorageAccount storageAccount = CloudStorageAccount.Parse(
                    ConfigurationManager.AppSettings["StorageConnectionString"]);
                
                // Create the blob client.
                CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();

                // Retrieve a reference to a container.
                CloudBlobContainer blobcontainer = blobClient.GetContainerReference(container);

                // Create the container if it doesn't already exist.
                blobcontainer.CreateIfNotExists();

                blobcontainer.SetPermissions(
                        new BlobContainerPermissions { PublicAccess = BlobContainerPublicAccessType.Blob });

                // Retrieve reference to a blob named "myblob".
                CloudBlockBlob blockBlob = blobcontainer.GetBlockBlobReference(FileName);

                // Create or overwrite the "myblob" blob with contents from a local file.

                blockBlob.UploadFromStream(inputStream);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}