
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CommunicationServiceScheduler  
{
    public partial class Blob : Form
    {
        public Blob()
        {
            InitializeComponent();
        }

        private void Blob_Load(object sender, EventArgs e)
        {
            this.Hide();
            Moveblob();
            Application.Exit();
        }

        public void Moveblob()
        {
            try
            {
                DataSet ds_ListofData = new DataSet();
                ds_ListofData = new BL_Common.Form_Common_Method().GetListofData(0, "", "", 0);

                for (int i = 0; i < ds_ListofData.Tables[0].Rows.Count; i++)
                {
                    var SourceConnectionString = Convert.ToString(ds_ListofData.Tables[0].Rows[i]["LaxmiConnectionString"]);
                    var DestinationConnectionString = Convert.ToString(ds_ListofData.Tables[0].Rows[i]["ConnectionString"]);
                    var SourceContainerName = Convert.ToString(ds_ListofData.Tables[0].Rows[i]["LaxmiContainerName"]);
                    var DestinationContainerName = Convert.ToString(ds_ListofData.Tables[0].Rows[i]["ContainerName"]);
                    var DestinationAzurepath = Convert.ToString(ds_ListofData.Tables[0].Rows[i]["AzurePath"]);
                    var SourceFileName = Convert.ToString(ds_ListofData.Tables[0].Rows[i]["FileName"]);
                    var DestinationFileName = Convert.ToString(ds_ListofData.Tables[0].Rows[i]["FileName"]);
                    var UpdatedFileURL = DestinationAzurepath + DestinationContainerName + '/' + DestinationFileName;

                    var TableName = Convert.ToString(ds_ListofData.Tables[0].Rows[i]["TableName"]);
                    var ModuleID = Convert.ToInt32(ds_ListofData.Tables[0].Rows[i]["ModuleID"]);



                    try
                    {
                        
                        CopyBlob(SourceConnectionString, DestinationConnectionString, SourceContainerName, DestinationContainerName, SourceFileName, DestinationFileName);
                       
                        ds_ListofData = new BL_Common.Form_Common_Method().GetListofData(1, TableName, UpdatedFileURL, ModuleID);


                    }
                    catch (Exception )
                    {
                       // MessageBox.Show(ex.Message);
                    }
                }

            }
            catch (Exception ex)
            {

            }
        }

        public static void CopyBlob(string SourceConnectionString, string DestinationConnectionString,
           string SourceContainerName, string DestinationContainerName, string SourceFileName, string DestinationFileName)
        {

            var blobServiceClient_Source = new BlobServiceClient(SourceConnectionString);
            var blobServiceClient_Destination = new BlobServiceClient(DestinationConnectionString);

            // Instantiate BlobClient for the source blob and destination blob
            BlobClient sourceBlob = blobServiceClient_Source
                .GetBlobContainerClient(SourceContainerName)
                .GetBlobClient(SourceFileName);
            BlobClient destinationBlob = blobServiceClient_Destination
                .GetBlobContainerClient(DestinationContainerName)
                .GetBlobClient(DestinationFileName);

            // Start the copy operation and wait for it to complete
            CopyFromUriOperation copyOperation = destinationBlob.StartCopyFromUri(sourceBlob.Uri);
            copyOperation.WaitForCompletion();
        }
    }
}
