using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;


namespace CommunicationServiceScheduler
{
    public partial class Florida : Form
    {
        string BaseSiteURL = "";
        NetworkCredential InterfaceNetworkCredential;
        public Florida()
        {
            InitializeComponent();
        }

        private void Florida_Load(object sender, EventArgs e)
        {
            BaseSiteURL = "https://westindiawebservices.azurewebsites.net";
            try
            {
               // btnProcess_Click(null, null);
            }
            catch (Exception)
            {

            }

            try
            {
               // btnProcessFile_Click(null, null);
            }
            catch (Exception)
            {

            }

            try
            {
              //  btnExit_Click(null, null);

            }
            catch (Exception)
            {

                throw;
            }

        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            progressBar1.Refresh();
            DataTable CaseListing_Data = new BL_Common.Florida().GetDataTable("Select  CaseID from [dbo].[CaseListing] where ManifestDataSynced is null");
            int xt = 1;
            progressBar1.Maximum = CaseListing_Data.Rows.Count;
            for (int i = 0; i < CaseListing_Data.Rows.Count; i++)
            {
                try
                {
                    progressBar1.Value = xt;
                    CaseEntry_Digital(Convert.ToInt32(CaseListing_Data.Rows[i]["CaseID"].ToString()));
                    JobEntry_Digital(Convert.ToInt32(CaseListing_Data.Rows[i]["CaseID"].ToString()));

                    new BL_Common.Florida().UpdateDataTable("update [dbo].[CaseListing] set ManifestDataSynced = 1,ManifestDataSyncDateTime = getdate() where CaseID =" + Convert.ToInt32(CaseListing_Data.Rows[i]["CaseID"].ToString()));
                }
                catch (Exception)
                {
                    new BL_Common.Florida().UpdateDataTable("update [dbo].[CaseListing] set ManifestDataSynced = null,ManifestDataSyncDateTime = null where CaseID =" + Convert.ToInt32(CaseListing_Data.Rows[i]["CaseID"].ToString()));
                }
                xt++;
            }
            RollBack();
            //  MessageBox.Show("Sync Success");
        }

        private void btnProcessFile_Click(object sender, EventArgs e)
        {
            progressBar1.Refresh();
            int xt = 1;

            string CurrentMonth, CurrentYear;
            var serverFolderPath1 = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerDesignDocuments);
            string serverFolderPath = serverFolderPath1.Tables[0].Rows[0]["PhysicalFilePath"].ToString(); ;
            CurrentMonth = DateTime.Now.ToString("MMMM");
            CurrentYear = DateTime.Now.ToString("yyyy");
            serverFolderPath = serverFolderPath + CurrentYear + "/" + CurrentMonth + "/";
            if (!System.IO.Directory.Exists(serverFolderPath))
                System.IO.Directory.CreateDirectory(serverFolderPath);

            DataTable CaseListing_Data = new BL_Common.Florida().GetDataTable("Select CaseID from [dbo].[CaseListing] where DigitalFilesSynced is null");
            progressBar1.Maximum = CaseListing_Data.Rows.Count;
            if (CaseListing_Data != null && CaseListing_Data.Rows.Count != 0)
            {
                for (int i = 0; i < CaseListing_Data.Rows.Count; i++)
                {
                    progressBar1.Value = xt;
                    DataTable DigitalFileRecords_Data = new BL_Common.Florida().GetDataTable("Select FileID,CaseID,FileSize from [dbo].[DigitalFileRecords] where CaseID =" + CaseListing_Data.Rows[i]["CaseID"].ToString());
                    if (DigitalFileRecords_Data != null && DigitalFileRecords_Data.Rows.Count != 0)
                    {
                        try
                        {
                            SynchDataFromDDS(serverFolderPath, DigitalFileRecords_Data);
                            new BL_Common.Florida().UpdateDataTable("update [dbo].[CaseListing] set DigitalFilesSynced = 1,DigitalFilesSyncDateTime = getdate() where CaseID =" + Convert.ToInt32(CaseListing_Data.Rows[i]["CaseID"].ToString()));
                        }
                        catch (Exception)
                        {
                            new BL_Common.Florida().UpdateDataTable("update [dbo].[CaseListing] set DigitalFilesSynced = null,DigitalFilesSyncDateTime = null where CaseID =" + Convert.ToInt32(CaseListing_Data.Rows[i]["CaseID"].ToString()));
                        }
                        xt++;
                    }
                }
            }


            progressBar1.Refresh();
            xt = 1;
            var ServerFolderPath10 = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.Job_Entry_Images);
            string folderPath = ServerFolderPath10.Tables[0].Rows[0]["PhysicalFilePath"].ToString();
            CurrentMonth = DateTime.Now.ToString("MMMM");
            CurrentYear = DateTime.Now.ToString("yyyy");
            folderPath = folderPath + CurrentYear + "/" + CurrentMonth + "/";
            if (!System.IO.Directory.Exists(folderPath))
            {
                System.IO.Directory.CreateDirectory(folderPath);
            }

            DataTable CaseListing_Data_JobEntry = new BL_Common.Florida().GetDataTable("Select  CaseID from [dbo].[CaseListing] where WorkticketSynced is null ");
            if (CaseListing_Data_JobEntry != null && CaseListing_Data_JobEntry.Rows.Count != 0)
            {
                for (int i = 0; i < CaseListing_Data_JobEntry.Rows.Count; i++)
                {
                    progressBar1.Value = xt;
                    DataTable ImageFileRecords_Data = new BL_Common.Florida().GetDataTable("Select FileID,CaseID,FileType,FileSize from [dbo].[ImageFileRecords] where CaseID =" + CaseListing_Data_JobEntry.Rows[i]["CaseID"].ToString());
                    if (ImageFileRecords_Data != null && ImageFileRecords_Data.Rows.Count != 0)
                    {
                        try
                        {
                            SynchDataFromDDS_Image(folderPath, ImageFileRecords_Data);
                            new BL_Common.Florida().UpdateDataTable("update [dbo].[CaseListing] set WorkticketSynced = 1,WorkticketSyncDateTime = getdate() where CaseID =" + Convert.ToInt32(CaseListing_Data_JobEntry.Rows[i]["CaseID"].ToString()));
                        }
                        catch (Exception)
                        {
                            new BL_Common.Florida().UpdateDataTable("update [dbo].[CaseListing] set WorkticketSynced = null,WorkticketSyncDateTime = null where CaseID =" + Convert.ToInt32(CaseListing_Data_JobEntry.Rows[i]["CaseID"].ToString()));
                        }
                        xt++;
                    }
                }
            }
            // MessageBox.Show("Sync File Success");
        }

        private void SynchDataFromDDS(string Path, DataTable dtImageDownloadSet)
        {
            // tmrMain.Stop();

            string DataURLString1 = "/api/FileDownloadWestIndia/GetDigitalFileDataAsDataSet?SharedSecret=LaxMi32INdia454$$$!";
            string DataLocation = Path; //"C:\\Temp\\";
            string DataURLString = "";

            //InterfaceNetworkCredential.Domain = "DDS";
            //InterfaceNetworkCredential.UserName = "WestIndiaWebServices";
            //InterfaceNetworkCredential.Password = "WI3rv1s!!CWI";

            //DataTable dtImageDownloadSet = new DataTable();

            //dtImageDownloadSet.Columns.Add("DigitalFileID");
            //dtImageDownloadSet.Rows.Add("26832");            

            foreach (DataRow dtDigitalImageToDownload in dtImageDownloadSet.Rows)
            {
                //string DigitalFileID = dtDigitalImageToDownload["DigitalFileID"].ToString();
                string DigitalFileID = dtDigitalImageToDownload["FileID"].ToString();
                string CaseID = dtDigitalImageToDownload["CaseID"].ToString();
                DataURLString = "";

                DataURLString = BaseSiteURL + DataURLString1 + "&DigitalFileID=" + DigitalFileID;

                DataSet dsImageData = null;
                dsImageData = RetrieveWebServiceDataSet(DataURLString, InterfaceNetworkCredential);

                if (dsImageData.Tables.Count > 0)
                {
                    DataTable dtImageData = null;
                    dtImageData = dsImageData.Tables["DigitalFileData"];

                    foreach (DataRow dr in dtImageData.Rows)
                    {
                        //String FileName = dr["Name"].ToString();                        
                        byte[] btFileData = (byte[])dr["Data"];
                        String FileName = CaseID.ToString() + "." + "zip";

                        try
                        {
                            File.WriteAllBytes(DataLocation + FileName, btFileData);
                        }
                        catch (Exception ex)
                        {
                            //throw;
                        }
                    }
                }
                else
                {
                    //error
                }
            }


        }

        public DataSet RetrieveWebServiceDataSet(string URLString, System.Net.NetworkCredential InterfaceNetworkCredential)
        {
            DataSet ds = new DataSet();
            System.Net.WebClient myWebClient = new System.Net.WebClient();
            System.IO.Stream myStream;
            string myResponseString;

            try
            {
                //myWebClient.Headers.Add("Content-Type", "application/x-www-form-urlencoded");
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                myStream = myWebClient.OpenRead(URLString);
                System.IO.StreamReader myStreamReader = new System.IO.StreamReader(myStream);
                myResponseString = myStreamReader.ReadToEnd();
                ds = ConvertXMLToDataSet(myResponseString);
            }
            catch (Exception ex)
            {
                label1.Text = ex.Message;
            }
            finally
            {
                // nothing to do
            }

            return ds;
        }

        public DataSet ConvertXMLToDataSet(string xmlData)
        {
            StringReader stream = null;
            XmlTextReader reader = null;
            try
            {
                DataSet xmlDS = new DataSet();
                stream = new StringReader(xmlData);
                reader = new XmlTextReader(stream);
                xmlDS.ReadXml(reader);
                return xmlDS;
            }
            catch (Exception ex)
            {
                //error

                //MessageBox.Show("ConvertXMLToDataSet Error: " + ex.Message);
                return null;
            }
            finally
            {
                //do nothing

            }

        }

        public string CaseEntry_Digital(int CaseID)
        {
            string Retrun = "";
            DataSet DS_Login_Configuration = new BL_Common.Florida().DDS_Login_Configuration(0, 0, "", "Case Entry", "", "", 0);
            if (CaseID != 0)
            {
                Guid AttachmentID = Guid.Empty;
                int CaseEntryID;
                string CaseEntryTransactionNumber;
                string BranchAddress;

                {
                    try
                    {

                        //<<< CASE ENTRY START //>>>>>>>>>>>>>>
                        DataSet Checkvalidate = new BL_Common.Florida().DDS_Login_Configuration(1, CaseID, "", "Case Entry", "", "", 0);
                        if (Checkvalidate != null && Checkvalidate.Tables[0].Rows.Count == 0)
                        {
                            int returnval = 1;
                            DataTable ManifestData_Data = new BL_Common.Florida().GetDataTable("Select distinct DoctorName,PatientName,DueDate,Teeth,Quantity,Shade from [dbo].[ManifestData] where teeth != '' and CaseID =" + CaseID.ToString());
                            DataTable DigitalFileRecords_Data = new BL_Common.Florida().GetDataTable("Select FileSize from [dbo].[DigitalFileRecords] where CaseID =" + CaseID.ToString());

                            if (DigitalFileRecords_Data != null && DigitalFileRecords_Data.Rows.Count != 0)
                            {
                                AttachmentID = Guid.NewGuid();
                            }

                            BL_Common.PP_TCaseEntryUSADTO caseEntryUSADTO = new BL_Common.PP_TCaseEntryUSADTO();
                            caseEntryUSADTO.CaseEntryID = 0;
                            caseEntryUSADTO.CustomerPortalID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["CustomerPortalID"].ToString());
                            caseEntryUSADTO.StatusID = 1000;
                            caseEntryUSADTO.CaseTypeID = 1;
                            caseEntryUSADTO.TransactionNumber = "";
                            caseEntryUSADTO.TransactionDate = System.DateTime.Now;
                            caseEntryUSADTO.AlternateNumber = CaseID.ToString();
                            caseEntryUSADTO.CustomerID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["CustomerID"].ToString());
                            caseEntryUSADTO.Doctor = ManifestData_Data.Rows[0]["DoctorName"].ToString();
                            caseEntryUSADTO.PatientFName = ManifestData_Data.Rows[0]["PatientName"].ToString();
                            caseEntryUSADTO.PatientLName = "";
                            caseEntryUSADTO.Gender = "";//Male
                            caseEntryUSADTO.DueDate = Convert.ToDateTime(ManifestData_Data.Rows[0]["DueDate"]);
                            caseEntryUSADTO.DueDateString = ManifestData_Data.Rows[0]["DueDate"].ToString();
                            caseEntryUSADTO.Instructions = "";
                            caseEntryUSADTO.CreatedbyID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["CustomerPortalID"].ToString());
                            caseEntryUSADTO.CreationDate = System.DateTime.Now;
                            caseEntryUSADTO.ModifyByID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["CustomerPortalID"].ToString());
                            caseEntryUSADTO.ModificationDate = System.DateTime.Now;
                            caseEntryUSADTO.AttachmentID = AttachmentID;
                            caseEntryUSADTO.BranchID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["BranchID"].ToString());
                            caseEntryUSADTO.DownloadDateTime = System.DateTime.Now;
                            caseEntryUSADTO.UploadDateTime = System.DateTime.Now;
                            caseEntryUSADTO.DownloadedByID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["CustomerPortalID"].ToString());
                            caseEntryUSADTO.UploadedByID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["CustomerPortalID"].ToString());
                            caseEntryUSADTO.BranchCode = "";
                            caseEntryUSADTO.Status = "";
                            caseEntryUSADTO.UploadedFiles = 0;
                            caseEntryUSADTO.CompletedFiles = 0;
                            caseEntryUSADTO.products = DS_Login_Configuration.Tables[0].Rows[0]["Product"].ToString();
                            caseEntryUSADTO.files = "";
                            caseEntryUSADTO.TryinFinish = "0";

                            caseEntryUSADTO.detailedList = new List<BL_Common.PP_TCaseEntryDetailDTO>();


                            List<BL_Common.PP_TCaseEntryDetailDTO> caseEntryDetailDTO = new List<BL_Common.PP_TCaseEntryDetailDTO>();
                            for (int j = 0; j < ManifestData_Data.Rows.Count; j++)
                            {
                                BL_Common.PP_TCaseEntryDetailDTO caseEntryDetailDTO1 = new BL_Common.PP_TCaseEntryDetailDTO();
                                caseEntryDetailDTO1.CaseEntryDetailID = 0;
                                caseEntryDetailDTO1.CaseEntryID = 0;
                                caseEntryDetailDTO1.ProductID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["ProductID"].ToString()); ;
                                caseEntryDetailDTO1.DesignID = 1; //Crown
                                caseEntryDetailDTO1.ToothNo = ManifestData_Data.Rows[j]["Teeth"].ToString();
                                caseEntryDetailDTO1.Units = Convert.ToDecimal(ManifestData_Data.Rows[j]["Quantity"].ToString());
                                caseEntryDetailDTO1.CreatedbyID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["CustomerPortalID"].ToString());
                                caseEntryDetailDTO1.CreationDate = System.DateTime.Now;
                                caseEntryDetailDTO1.ModifyByID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["CustomerPortalID"].ToString());
                                caseEntryDetailDTO1.ModificationDate = System.DateTime.Now;
                                caseEntryDetailDTO1.ProductString = DS_Login_Configuration.Tables[0].Rows[0]["Product"].ToString();
                                caseEntryDetailDTO1.DesignString = "";
                                caseEntryDetailDTO1.IsDeleted = false;
                                caseEntryDetailDTO1.PriceRate = 0;
                                caseEntryDetailDTO1.Amount = 0;
                                caseEntryDetailDTO1.ProductCategoryID = 3; //Design and Milling
                                caseEntryDetailDTO1.IsGlazeApplicable = false;
                                caseEntryDetailDTO1.IsRushApplicable = false;
                                caseEntryDetailDTO1.Shade = ManifestData_Data.Rows[j]["Shade"].ToString();

                                caseEntryDetailDTO.Add(caseEntryDetailDTO1);
                            }
                            caseEntryUSADTO.detailedList = caseEntryDetailDTO;
                            var serverFolderPath1 = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerDesignDocuments);

                            string serverFolderPath = serverFolderPath1.Tables[0].Rows[0]["PhysicalFilePath"].ToString(); ;

                            string CurrentMonth = DateTime.Now.ToString("MMMM");
                            string CurrentYear = DateTime.Now.ToString("yyyy");
                            serverFolderPath = serverFolderPath + CurrentYear + "/" + CurrentMonth + "/";
                            if (!System.IO.Directory.Exists(serverFolderPath))
                                System.IO.Directory.CreateDirectory(serverFolderPath);

                            if (DigitalFileRecords_Data != null && DigitalFileRecords_Data.Rows.Count != 0)
                            {
                                List<BL_Common.Document_FilesDTO> document_FilesDTO = new List<BL_Common.Document_FilesDTO>();
                                for (int j = 0; j < DigitalFileRecords_Data.Rows.Count; j++)
                                {
                                    BL_Common.Document_FilesDTO document_FilesDTO1 = new BL_Common.Document_FilesDTO();

                                    document_FilesDTO1.DocumentID = 0;
                                    document_FilesDTO1.VersionNumber = 1;
                                    document_FilesDTO1.RelatedVersionID = 1;
                                    document_FilesDTO1.RelatedVersionNumber = 1;
                                    document_FilesDTO1.FolderId = (int)BL_Common.Common.Enum_FolderID.CustomerDesignDocuments;
                                    document_FilesDTO1.StatusID = 1; // 1 for files uploaded by the customer
                                    document_FilesDTO1.Description = null;
                                    document_FilesDTO1.FileName = CaseID.ToString();
                                    document_FilesDTO1.VirtualFilePath = null;
                                    document_FilesDTO1.PhysicalFilePath = serverFolderPath;
                                    document_FilesDTO1.CreatedBy = "ADMIN";
                                    document_FilesDTO1.CreatedOn = DateTime.Now;
                                    document_FilesDTO1.LastUpdatedBy = "ADMIN";
                                    document_FilesDTO1.LastUpdatedOn = DateTime.Now;
                                    document_FilesDTO1.IsDeleted = false;
                                    document_FilesDTO1.PublishOn = DateTime.Now;
                                    document_FilesDTO1.ExpirationOn = DateTime.Now;
                                    document_FilesDTO1.FileSize = DigitalFileRecords_Data.Rows[j]["FileSize"].ToString(); ;
                                    document_FilesDTO1.FileType = "zip";
                                    document_FilesDTO1.UploadedFileName = CaseID.ToString();
                                    document_FilesDTO1.TransactionNumber = "";
                                    document_FilesDTO1.EmailAttachmentsID = AttachmentID;

                                    document_FilesDTO.Add(document_FilesDTO1);
                                }
                                caseEntryUSADTO.AttachedFiles = document_FilesDTO;
                            }

                            returnval = new BL_Common.Florida().Insert_PP_TCaseEntry(caseEntryUSADTO, out CaseEntryID, out CaseEntryTransactionNumber, out BranchAddress);


                            //if (DigitalFileRecords_Data != null && DigitalFileRecords_Data.Rows.Count != 0)
                            //{

                            //    SynchDataFromDDS(serverFolderPath, DigitalFileRecords_Data);
                            //}
                        }
                        //<<< CASE ENTRY END //>>>>>>>>>>>>>>
                        new BL_Common.Florida().DDS_Login_Configuration(2, CaseID, "", "Case Entry", "", "", 0);
                    }
                    catch (Exception ex)
                    {
                        new BL_Common.Florida().DDS_Login_Configuration(2, CaseID, ex.Message, "Case Entry", "", "", 0);
                    }
                }

            }

            return Retrun;
        }

        public string JobEntry_Digital(int CaseID)
        {

            string Retrun = "";
            DataSet DS_Login_Configuration = new BL_Common.Florida().DDS_Login_Configuration(3, 0, "", "Job Entry", "", "", 0);
            //int xt = 1;
            //progressBar1.Maximum = CaseListing_Data.Table.Rows.Count;
            if (CaseID != 0)
            {
                {
                    try
                    {
                        //progressBar1.Value = xt;
                        //<<< JOB ENTRY START //>>>>>>>>>>>>>>,
                        DataSet Checkvalidate = new BL_Common.Florida().DDS_Login_Configuration(1, CaseID, "", "Job Entry", "", "", 0);
                        if (Checkvalidate != null && Checkvalidate.Tables[0].Rows.Count == 0)
                        {
                            int returnval = 1;
                            DataTable ManifestData_Data = new BL_Common.Florida().GetDataTable("Select distinct DoctorName,PatientName,DueDate,Teeth,Quantity,Shade from [dbo].[ManifestData] where teeth != '' and CaseID =" + CaseID.ToString());
                            DataTable ImageFileRecords_Data = new BL_Common.Florida().GetDataTable("Select FileID,CaseID,FileType,FileSize from [dbo].[ImageFileRecords] where CaseID =" + CaseID.ToString());
                            BL_Common.Florida.PP_TJobEntry pP_TJobEntry = new BL_Common.Florida.PP_TJobEntry();

                            pP_TJobEntry.SoftwareSubComponentID = 3036;
                            pP_TJobEntry.LoginRoleTypeID = 2;
                            pP_TJobEntry.LoginOrganizationUnitID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["OrganizationUnitID"].ToString());
                            pP_TJobEntry.LoginReferenceID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["ReferenceID"].ToString());
                            pP_TJobEntry.LoginLanguageID = 1;
                            pP_TJobEntry.JobTypeSoftwareSubComponentID = 3037;
                            pP_TJobEntry.NumberingsystemDetailID = -1;
                            pP_TJobEntry.Transactionnumber = CaseID.ToString();
                            pP_TJobEntry.Transactiondate = System.DateTime.Now.Date;
                            pP_TJobEntry.ReferenceEntryNo = CaseID.ToString();
                            pP_TJobEntry.EntryDate = System.DateTime.Now.Date;
                            pP_TJobEntry.ReferenceJobEntryID = 0;
                            pP_TJobEntry.ReferenceJobEntryReferenceID = 0;
                            pP_TJobEntry.Patient = ManifestData_Data.Rows[0]["PatientName"].ToString();
                            pP_TJobEntry.ExpectedDeliveryDate = Convert.ToDateTime(ManifestData_Data.Rows[0]["DueDate"]);
                            pP_TJobEntry.CustomerID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["CustomerID"].ToString());
                            pP_TJobEntry.ReferenceCustomerID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["ReferenceCustomerID"].ToString());
                            pP_TJobEntry.Branch = "";
                            pP_TJobEntry.BranchID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["BranchID"].ToString());
                            pP_TJobEntry.DoctorID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["DoctorID"].ToString());
                            pP_TJobEntry.ShadeGuideID = 1;
                            pP_TJobEntry.IncomingAWBNo = "";
                            pP_TJobEntry.Courier = "";
                            pP_TJobEntry.CourierID = 0;
                            pP_TJobEntry.Remark = "";
                            pP_TJobEntry.InvoiceGenerated = false;
                            pP_TJobEntry.RepeatJob = false;
                            pP_TJobEntry.OneDyRus = false;
                            pP_TJobEntry.TwoDyRus = false;
                            pP_TJobEntry.BadJobEntry = false;
                            pP_TJobEntry.FullAndFinal = true;
                            pP_TJobEntry.BadReasionID = 0;
                            pP_TJobEntry.RedoReasionID = 0;
                            pP_TJobEntry.CorrectionReasionID = 0;
                            pP_TJobEntry.CreatedbyID = 1; //Admin
                            pP_TJobEntry.ModifyByID = 1; //Admin    
                            pP_TJobEntry.AutomaticNumberingSystem = false;
                            pP_TJobEntry.Gender = "";
                            pP_TJobEntry.ThirdPartylab = 0;
                            pP_TJobEntry.ApprovedBy = 0;
                            pP_TJobEntry.IsDigitalCase = true;
                            pP_TJobEntry.JobEntryLocationID = 1;
                            pP_TJobEntry.OUName = "";
                            pP_TJobEntry.LabRedo = false;
                            pP_TJobEntry.LabRedoReasonID = 0;
                            pP_TJobEntry.DoctorRedo = false;
                            pP_TJobEntry.DoctorRedoReasonID = 0;
                            pP_TJobEntry.RedoAttempID = 1;
                            pP_TJobEntry.OneDayExtra = false;
                            pP_TJobEntry.JobEntryTransactionNumber = "";
                            pP_TJobEntry.JobEntryID = 0;
                            pP_TJobEntry.JobEntryReferenceID = 0;

                            returnval = new BL_Common.Florida().InsertPP_TJobEntry(pP_TJobEntry);

                            if (returnval == -1)
                            {
                                List<BL_Common.Florida.PP_TJobEntryDetail> pP_TJobEntryDetail = new List<BL_Common.Florida.PP_TJobEntryDetail>();
                                List<BL_Common.Florida.PP_TJobEntry_DesignDetail> pP_TJobEntry_DesignDetail = new List<BL_Common.Florida.PP_TJobEntry_DesignDetail>();
                                List<BL_Common.Florida.PP_TJobEntry_ToothDetail> pP_TJobEntry_ToothDetail = new List<BL_Common.Florida.PP_TJobEntry_ToothDetail>();
                                List<BL_Common.Florida.PP_TJobEntry_OtherInfoDTO> pP_TJobEntry_OtherInfoDTO = new List<BL_Common.Florida.PP_TJobEntry_OtherInfoDTO>();

                                for (int j = 0; j < ManifestData_Data.Rows.Count; j++)
                                {

                                    DataSet DS_Login = new BL_Common.Florida().DDS_Login_Configuration(4, 0, "", "Job Entry",
                                        ManifestData_Data.Rows[j]["Teeth"].ToString(),
                                        ManifestData_Data.Rows[j]["Shade"].ToString(), pP_TJobEntry.ReferenceCustomerID);

                                    if (DS_Login != null && DS_Login.Tables[0].Rows.Count != 0)
                                    {
                                        for (int k = 0; k < DS_Login.Tables[0].Rows.Count; k++)
                                        {
                                            BL_Common.Florida.PP_TJobEntryDetail pP_TJobEntryDetail1 = new BL_Common.Florida.PP_TJobEntryDetail();

                                            var item = pP_TJobEntryDetail.SingleOrDefault(x => x.ProductID == Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ProductID"].ToString()) && x.ProcessPlanID == Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ProcessPlanID"].ToString()));
                                            if (item == null)
                                            {
                                                pP_TJobEntryDetail1.ModuleSSCID = 3036;
                                                pP_TJobEntryDetail1.ModuleReferenceID = pP_TJobEntry.JobEntryReferenceID;
                                                pP_TJobEntryDetail1.JobEntryID = pP_TJobEntry.JobEntryID;
                                                pP_TJobEntryDetail1.JobEntryReferenceID = pP_TJobEntry.JobEntryReferenceID;
                                                pP_TJobEntryDetail1.ModuleID = pP_TJobEntry.JobEntryID;
                                                pP_TJobEntryDetail1.ProductID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ProductID"].ToString());
                                                pP_TJobEntryDetail1.ProcessPlanID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ProcessPlanID"].ToString());
                                                pP_TJobEntryDetail1.Latest = true;
                                                pP_TJobEntryDetail1.RequiredDesignWise = false;
                                                pP_TJobEntryDetail1.AlloyID = 0;
                                                pP_TJobEntryDetail1.Weight = 0;
                                                pP_TJobEntryDetail1.Price = Convert.ToDecimal(DS_Login.Tables[0].Rows[k]["Price"].ToString());
                                                pP_TJobEntryDetail1.PriceListPrice = Convert.ToDecimal(DS_Login.Tables[0].Rows[k]["Price"].ToString());
                                                pP_TJobEntryDetail1.CreatedbyID = pP_TJobEntry.CreatedbyID;
                                                pP_TJobEntryDetail1.ModifybyID = pP_TJobEntry.ModifyByID;
                                                pP_TJobEntryDetail1.RefPrice = Convert.ToDecimal(DS_Login.Tables[0].Rows[k]["RefPrice"].ToString());
                                                pP_TJobEntryDetail1.RefPriceListPrice = Convert.ToDecimal(DS_Login.Tables[0].Rows[k]["RefPrice"].ToString());
                                                pP_TJobEntryDetail1.CouponCode = "";
                                                pP_TJobEntryDetail1.JobEntryDetailID = 0;

                                                pP_TJobEntryDetail.Add(pP_TJobEntryDetail1);
                                            }

                                            // Design Entry start
                                            var item1 = pP_TJobEntry_DesignDetail.SingleOrDefault(x => x.JobDesignID == Convert.ToInt32(DS_Login.Tables[0].Rows[k]["JobDesignID"].ToString()));
                                            if (item1 == null)
                                            {
                                                BL_Common.Florida.PP_TJobEntry_DesignDetail pP_TJobEntry_DesignDetail1 = new BL_Common.Florida.PP_TJobEntry_DesignDetail();

                                                pP_TJobEntry_DesignDetail1.SoftwareSubComponentID = 3036;
                                                pP_TJobEntry_DesignDetail1.ModuleReferenceID = pP_TJobEntry.JobEntryReferenceID;
                                                pP_TJobEntry_DesignDetail1.JobEntryDetailID = 0;
                                                pP_TJobEntry_DesignDetail1.JobDesignID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["JobDesignID"].ToString());
                                                pP_TJobEntry_DesignDetail1.ProductID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ProductID"].ToString());
                                                pP_TJobEntry_DesignDetail1.NoOfUnit = Convert.ToInt32(ManifestData_Data.Rows[0]["Quantity"]);  //from database
                                                pP_TJobEntry_DesignDetail1.Remark = "";
                                                pP_TJobEntry_DesignDetail1.CreatedbyID = pP_TJobEntry.CreatedbyID;
                                                pP_TJobEntry_DesignDetail1.ModifyByID = pP_TJobEntry.ModifyByID;
                                                pP_TJobEntry_DesignDetail1.Weight = "";
                                                pP_TJobEntry_DesignDetail1.JobEntryDesignDetailID = 0;



                                                pP_TJobEntry_DesignDetail.Add(pP_TJobEntry_DesignDetail1);
                                            }
                                            // Design Entry Stop    



                                            // Tooth Detail start

                                            BL_Common.Florida.PP_TJobEntry_ToothDetail pP_TJobEntry_ToothDetail1 = new BL_Common.Florida.PP_TJobEntry_ToothDetail();

                                            pP_TJobEntry_ToothDetail1.SoftwareSubComponentID = 3036;
                                            pP_TJobEntry_ToothDetail1.ModuleReferenceID = pP_TJobEntry.JobEntryReferenceID;
                                            pP_TJobEntry_ToothDetail1.JobEntryDesignDetailID = 0;
                                            pP_TJobEntry_ToothDetail1.JobEntryDesignDetailReferenceID = pP_TJobEntry.JobEntryReferenceID;
                                            pP_TJobEntry_ToothDetail1.ModuleSSCID = 3036;
                                            pP_TJobEntry_ToothDetail1.ModuleID = pP_TJobEntry.JobEntryID;
                                            pP_TJobEntry_ToothDetail1.ToothNumberSequenceID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ToothNo"].ToString());
                                            pP_TJobEntry_ToothDetail1.ShortClose = false;
                                            pP_TJobEntry_ToothDetail1.ShadeID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ShadeID"].ToString());
                                            pP_TJobEntry_ToothDetail1.JobPreferenceID = 0;
                                            pP_TJobEntry_ToothDetail1.HasMultipalShade = false;
                                            pP_TJobEntry_ToothDetail1.Latest = true;
                                            pP_TJobEntry_ToothDetail1.PrevModuleSSCID = 0;
                                            pP_TJobEntry_ToothDetail1.PrevModuleID = 0;
                                            pP_TJobEntry_ToothDetail1.PrevModuleReferenceID = 0;
                                            pP_TJobEntry_ToothDetail1.CreatedbyID = pP_TJobEntry.CreatedbyID;
                                            pP_TJobEntry_ToothDetail1.ModifyByID = pP_TJobEntry.ModifyByID;
                                            pP_TJobEntry_ToothDetail1.ToothDetailID = 0;
                                            pP_TJobEntry_ToothDetail1.JobDesignID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["JobDesignID"].ToString());
                                            pP_TJobEntry_ToothDetail1.ProductID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ProductID"].ToString());

                                            pP_TJobEntry_ToothDetail.Add(pP_TJobEntry_ToothDetail1);
                                            // Tooth Detail Stop      


                                            List<BL_Common.PP_TJobEntry_Preference1> ViewStateOtherInfo1 = new List<BL_Common.PP_TJobEntry_Preference1>();
                                            ViewStateOtherInfo1 = new BL_Common.Florida().Search_Detail_Information(Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["ReferenceCustomerID"].ToString()),
                                                 Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["BranchID"].ToString()),
                                                Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["DoctorID"].ToString()));

                                            var item2 = pP_TJobEntry_OtherInfoDTO.SingleOrDefault(x => x.ProductID == Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ProductID"].ToString()));
                                            if (item2 == null)
                                            {
                                                // Other info insert
                                                if (ViewStateOtherInfo1 != null && ViewStateOtherInfo1.Count != 0)
                                                {
                                                    BL_Common.Florida.PP_TJobEntry_OtherInfoDTO pP_TJobEntry_OtherInfoDTO1 = new BL_Common.Florida.PP_TJobEntry_OtherInfoDTO();
                                                    pP_TJobEntry_OtherInfoDTO1.JobEntryID = pP_TJobEntry.JobEntryID;
                                                    pP_TJobEntry_OtherInfoDTO1.JobEntryReferenceID = pP_TJobEntry.JobEntryReferenceID;
                                                    pP_TJobEntry_OtherInfoDTO1.ReferenceID = pP_TJobEntry.JobEntryReferenceID;
                                                    pP_TJobEntry_OtherInfoDTO1.JobEntryNo = pP_TJobEntry.Transactionnumber;
                                                    pP_TJobEntry_OtherInfoDTO1.ProductID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ProductID"].ToString());
                                                    pP_TJobEntry_OtherInfoDTO1.JobDesignID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["JobDesignID"].ToString());


                                                    pP_TJobEntry_OtherInfoDTO1.Shoulder = ViewStateOtherInfo1[0].Shoulder;
                                                    pP_TJobEntry_OtherInfoDTO1.DeepChamper = ViewStateOtherInfo1[0].DeepChamper;
                                                    pP_TJobEntry_OtherInfoDTO1.LightChamfer = ViewStateOtherInfo1[0].LightChamfer;
                                                    pP_TJobEntry_OtherInfoDTO1.Chamfer = ViewStateOtherInfo1[0].Chamfer;
                                                    pP_TJobEntry_OtherInfoDTO1.ShoulderWithBevel = ViewStateOtherInfo1[0].ShoulderWithBevel;
                                                    pP_TJobEntry_OtherInfoDTO1.FeatherEdge = ViewStateOtherInfo1[0].FeatherEdge;
                                                    pP_TJobEntry_OtherInfoDTO1.TrayIn = ViewStateOtherInfo1[0].TrayIn;
                                                    pP_TJobEntry_OtherInfoDTO1.BisqueBake = ViewStateOtherInfo1[0].BisqueBake;
                                                    pP_TJobEntry_OtherInfoDTO1.CopingTryIn = ViewStateOtherInfo1[0].CopingTryIn;
                                                    pP_TJobEntry_OtherInfoDTO1.PMMATryIn = ViewStateOtherInfo1[0].PMMATryIn;
                                                    pP_TJobEntry_OtherInfoDTO1.Final = ViewStateOtherInfo1[0].Final;
                                                    pP_TJobEntry_OtherInfoDTO1.TrayIn_Other = ViewStateOtherInfo1[0].TrayIn_Other;
                                                    pP_TJobEntry_OtherInfoDTO1.TrayIn_Remarks = ViewStateOtherInfo1[0].TrayIn_Remarks;
                                                    pP_TJobEntry_OtherInfoDTO1.ImpressionUL = ViewStateOtherInfo1[0].ImpressionUL;

                                                    pP_TJobEntry_OtherInfoDTO1.SettingTry = ViewStateOtherInfo1[0].SettingTry;
                                                    pP_TJobEntry_OtherInfoDTO1.DesignCPD = ViewStateOtherInfo1[0].DesignCPD;
                                                    pP_TJobEntry_OtherInfoDTO1.JIGGtry = ViewStateOtherInfo1[0].JIGGtry;

                                                    pP_TJobEntry_OtherInfoDTO1.FullArch = ViewStateOtherInfo1[0].FullArch;
                                                    pP_TJobEntry_OtherInfoDTO1.HalfArch = ViewStateOtherInfo1[0].HalfArch;
                                                    pP_TJobEntry_OtherInfoDTO1.Articulator = ViewStateOtherInfo1[0].Articulator;

                                                    pP_TJobEntry_OtherInfoDTO1.Bite = ViewStateOtherInfo1[0].Bite;
                                                    pP_TJobEntry_OtherInfoDTO1.ModuleUL = ViewStateOtherInfo1[0].ModuleUL;
                                                    pP_TJobEntry_OtherInfoDTO1.Photos = ViewStateOtherInfo1[0].Photos;
                                                    pP_TJobEntry_OtherInfoDTO1.Enclosed_Other = ViewStateOtherInfo1[0].Enclosed_Other;
                                                    pP_TJobEntry_OtherInfoDTO1.Enclosed_Remarks = ViewStateOtherInfo1[0].Enclosed_Remarks;
                                                    pP_TJobEntry_OtherInfoDTO1.Light = ViewStateOtherInfo1[0].Light;
                                                    pP_TJobEntry_OtherInfoDTO1.Medium = ViewStateOtherInfo1[0].Medium;
                                                    pP_TJobEntry_OtherInfoDTO1.Heavy = ViewStateOtherInfo1[0].Heavy;
                                                    pP_TJobEntry_OtherInfoDTO1.FollRelief = ViewStateOtherInfo1[0].FollRelief;
                                                    pP_TJobEntry_OtherInfoDTO1.PositiveContact = ViewStateOtherInfo1[0].PositiveContact;
                                                    pP_TJobEntry_OtherInfoDTO1.MetalOcculusal = ViewStateOtherInfo1[0].MetalOcculusal;
                                                    pP_TJobEntry_OtherInfoDTO1.ReductionCoping = ViewStateOtherInfo1[0].ReductionCoping;
                                                    pP_TJobEntry_OtherInfoDTO1.AdjustOpposite = ViewStateOtherInfo1[0].AdjustOpposite;
                                                    pP_TJobEntry_OtherInfoDTO1.Broad_CE = ViewStateOtherInfo1[0].Broad_CE;
                                                    pP_TJobEntry_OtherInfoDTO1.Light_CE = ViewStateOtherInfo1[0].Light_CE;
                                                    pP_TJobEntry_OtherInfoDTO1.Tight_CE = ViewStateOtherInfo1[0].Tight_CE;
                                                    pP_TJobEntry_OtherInfoDTO1.Facial180 = ViewStateOtherInfo1[0].Facial180;
                                                    pP_TJobEntry_OtherInfoDTO1.AllAround360 = ViewStateOtherInfo1[0].AllAround360;
                                                    pP_TJobEntry_OtherInfoDTO1.ModifiedRidge = ViewStateOtherInfo1[0].ModifiedRidge;
                                                    pP_TJobEntry_OtherInfoDTO1.FullRidge = ViewStateOtherInfo1[0].FullRidge;
                                                    pP_TJobEntry_OtherInfoDTO1.Sanitary = ViewStateOtherInfo1[0].Sanitary;
                                                    pP_TJobEntry_OtherInfoDTO1.Ovate = ViewStateOtherInfo1[0].Ovate;
                                                    pP_TJobEntry_OtherInfoDTO1.NoMetalCollar = ViewStateOtherInfo1[0].NoMetalCollar;
                                                    pP_TJobEntry_OtherInfoDTO1.MetalLingualCollar = ViewStateOtherInfo1[0].MetalLingualCollar;
                                                    pP_TJobEntry_OtherInfoDTO1.MetalCollar360 = ViewStateOtherInfo1[0].MetalCollar360;
                                                    pP_TJobEntry_OtherInfoDTO1.MetalOccusal_Lingual = ViewStateOtherInfo1[0].MetalOccusal_Lingual;
                                                    pP_TJobEntry_OtherInfoDTO1.MetalIsland = ViewStateOtherInfo1[0].MetalIsland;
                                                    pP_TJobEntry_OtherInfoDTO1.OtherInstructions = ViewStateOtherInfo1[0].OtherInstructions;
                                                    pP_TJobEntry_OtherInfoDTO1.ImpressionLower = ViewStateOtherInfo1[0].ImpressionLower;
                                                    pP_TJobEntry_OtherInfoDTO1.ModelsLower = ViewStateOtherInfo1[0].ModelsLower;

                                                    //Vikash - New Options added - May 4, 2015
                                                    pP_TJobEntry_OtherInfoDTO1.Photos_Email = ViewStateOtherInfo1[0].Photos_Email;
                                                    pP_TJobEntry_OtherInfoDTO1.Photos_Case = ViewStateOtherInfo1[0].Photos_Case;
                                                    pP_TJobEntry_OtherInfoDTO1.Photos_Rx = ViewStateOtherInfo1[0].Photos_Rx;
                                                    pP_TJobEntry_OtherInfoDTO1.Dark = ViewStateOtherInfo1[0].Dark;
                                                    pP_TJobEntry_OtherInfoDTO1.Staining_Pan = ViewStateOtherInfo1[0].Staining_Pan;
                                                    pP_TJobEntry_OtherInfoDTO1.Tobacco = ViewStateOtherInfo1[0].Tobacco;
                                                    pP_TJobEntry_OtherInfoDTO1.Florocis = ViewStateOtherInfo1[0].Florocis;
                                                    pP_TJobEntry_OtherInfoDTO1.Occlusal_Others = ViewStateOtherInfo1[0].Occlusal_Others;
                                                    pP_TJobEntry_OtherInfoDTO1.Occlusal_Remarks = ViewStateOtherInfo1[0].Occlusal_Remarks;
                                                    pP_TJobEntry_OtherInfoDTO1.CloseEmbrasures = ViewStateOtherInfo1[0].CloseEmbrasures;
                                                    pP_TJobEntry_OtherInfoDTO1.DiastemaCloseMesial = ViewStateOtherInfo1[0].DiastemaCloseMesial;
                                                    pP_TJobEntry_OtherInfoDTO1.CloseDistal = ViewStateOtherInfo1[0].CloseDistal;
                                                    pP_TJobEntry_OtherInfoDTO1.Bullet = ViewStateOtherInfo1[0].Bullet;
                                                    pP_TJobEntry_OtherInfoDTO1.MetalCollar180 = ViewStateOtherInfo1[0].MetalCollar180;
                                                    pP_TJobEntry_OtherInfoDTO1.pointMetalColor = ViewStateOtherInfo1[0].pointMetalColor;
                                                    pP_TJobEntry_OtherInfoDTO1.GumsMargin = ViewStateOtherInfo1[0].GumsMargin;
                                                    pP_TJobEntry_OtherInfoDTO1.DeepMargin = ViewStateOtherInfo1[0].DeepMargin;
                                                    pP_TJobEntry_OtherInfoDTO1.StudyModel = ViewStateOtherInfo1[0].StudyModel;
                                                    pP_TJobEntry_OtherInfoDTO1.PD = ViewStateOtherInfo1[0].PD;
                                                    pP_TJobEntry_OtherInfoDTO1.ShoulderPorcelain = ViewStateOtherInfo1[0].ShoulderPorcelain;
                                                    pP_TJobEntry_OtherInfoDTO1.PinkPorcelain = ViewStateOtherInfo1[0].PinkPorcelain;
                                                    pP_TJobEntry_OtherInfoDTO1.BiteRaise5mm = ViewStateOtherInfo1[0].BiteRaise5mm;
                                                    pP_TJobEntry_OtherInfoDTO1.BiteRaise6mm = ViewStateOtherInfo1[0].BiteRaise6mm;
                                                    pP_TJobEntry_OtherInfoDTO1.BiteRaise7mm = ViewStateOtherInfo1[0].BiteRaise7mm;
                                                    pP_TJobEntry_OtherInfoDTO1.Jig = ViewStateOtherInfo1[0].Jig;
                                                    pP_TJobEntry_OtherInfoDTO1.BallTop = ViewStateOtherInfo1[0].BallTop;
                                                    pP_TJobEntry_OtherInfoDTO1.ImpressionPostScrew = ViewStateOtherInfo1[0].ImpressionPostScrew;
                                                    pP_TJobEntry_OtherInfoDTO1.Analog = ViewStateOtherInfo1[0].Analog;
                                                    pP_TJobEntry_OtherInfoDTO1.GingivalMask = ViewStateOtherInfo1[0].GingivalMask;
                                                    pP_TJobEntry_OtherInfoDTO1.Abutment = ViewStateOtherInfo1[0].Abutment;
                                                    pP_TJobEntry_OtherInfoDTO1.CementRetained = ViewStateOtherInfo1[0].CementRetained;
                                                    pP_TJobEntry_OtherInfoDTO1.ScrewRetained = ViewStateOtherInfo1[0].ScrewRetained;
                                                    pP_TJobEntry_OtherInfoDTO1.CRWithScrewAccessHole = ViewStateOtherInfo1[0].CRWithScrewAccessHole;
                                                    pP_TJobEntry_OtherInfoDTO1.AbutmentFinishLine = ViewStateOtherInfo1[0].AbutmentFinishLine;
                                                    pP_TJobEntry_OtherInfoDTO1.Supragingival = ViewStateOtherInfo1[0].GingivalFinishLine;
                                                    pP_TJobEntry_OtherInfoDTO1.Supragingival = ViewStateOtherInfo1[0].Supragingival;
                                                    pP_TJobEntry_OtherInfoDTO1.Dot5mm_Subgingival = ViewStateOtherInfo1[0].Dot5mm_Subgingival;
                                                    pP_TJobEntry_OtherInfoDTO1.Equigingival = ViewStateOtherInfo1[0].Equigingival;
                                                    pP_TJobEntry_OtherInfoDTO1.OnemmSubgingival = ViewStateOtherInfo1[0].OnemmSubgingival;


                                                    pP_TJobEntry_OtherInfoDTO1.NoHighPoint = ViewStateOtherInfo1[0].NoHighPoint;
                                                    pP_TJobEntry_OtherInfoDTO1.SmallScrew = ViewStateOtherInfo1[0].SmallScrew;
                                                    pP_TJobEntry_OtherInfoDTO1.TTFullArch = ViewStateOtherInfo1[0].TTFullArch;
                                                    pP_TJobEntry_OtherInfoDTO1.TTHalfArch = ViewStateOtherInfo1[0].TTHalfArch;

                                                    pP_TJobEntry_OtherInfoDTO1.SmallScrew_Qty = ViewStateOtherInfo1[0].SmallScrew_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.Abutment_Qty = ViewStateOtherInfo1[0].Abutment_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.GingivalMask_Qty = ViewStateOtherInfo1[0].GingivalMask_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.Analog_Qty = ViewStateOtherInfo1[0].Analog_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.ImpPostScrew_Qty = ViewStateOtherInfo1[0].ImpPostScrew_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.BallTop_Qty = ViewStateOtherInfo1[0].BallTop_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.Jig_Qty = ViewStateOtherInfo1[0].Jig_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.FullArch_Qty = ViewStateOtherInfo1[0].FullArch_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.HalfArch_Qty = ViewStateOtherInfo1[0].HalfArch_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.TTFullArch_Qty = ViewStateOtherInfo1[0].TTFullArch_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.TTHalfArch_Qty = ViewStateOtherInfo1[0].TTHalfArch_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.Articulator_Qty = ViewStateOtherInfo1[0].Articulator_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.ModuleUL = Convert.ToBoolean(DS_Login.Tables[0].Rows[k]["ModuleU"].ToString());
                                                    pP_TJobEntry_OtherInfoDTO1.ModelsLower = Convert.ToBoolean(DS_Login.Tables[0].Rows[k]["ModuleL"].ToString());

                                                    pP_TJobEntry_OtherInfoDTO.Add(pP_TJobEntry_OtherInfoDTO1);
                                                }
                                                else
                                                {
                                                    BL_Common.Florida.PP_TJobEntry_OtherInfoDTO pP_TJobEntry_OtherInfoDTO1 = new BL_Common.Florida.PP_TJobEntry_OtherInfoDTO();
                                                    pP_TJobEntry_OtherInfoDTO1.JobEntryID = pP_TJobEntry.JobEntryID;
                                                    pP_TJobEntry_OtherInfoDTO1.JobEntryReferenceID = pP_TJobEntry.JobEntryReferenceID;
                                                    pP_TJobEntry_OtherInfoDTO1.ReferenceID = pP_TJobEntry.JobEntryReferenceID;
                                                    pP_TJobEntry_OtherInfoDTO1.JobEntryNo = pP_TJobEntry.Transactionnumber;
                                                    pP_TJobEntry_OtherInfoDTO1.ProductID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ProductID"].ToString());
                                                    pP_TJobEntry_OtherInfoDTO1.JobDesignID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["JobDesignID"].ToString());
                                                    pP_TJobEntry_OtherInfoDTO1.ModuleUL = Convert.ToBoolean(DS_Login.Tables[0].Rows[k]["ModuleU"].ToString());
                                                    pP_TJobEntry_OtherInfoDTO1.ModelsLower = Convert.ToBoolean(DS_Login.Tables[0].Rows[k]["ModuleL"].ToString());

                                                    pP_TJobEntry_OtherInfoDTO.Add(pP_TJobEntry_OtherInfoDTO1);
                                                }
                                            }
                                            // Other info insert Stop
                                        }
                                    }
                                }

                                var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.Job_Entry_Images);
                                string folderPath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();
                                string CurrentMonth = DateTime.Now.ToString("MMMM");
                                string CurrentYear = DateTime.Now.ToString("yyyy");
                                folderPath = folderPath + CurrentYear + "/" + CurrentMonth + "/";
                                if (!System.IO.Directory.Exists(folderPath))
                                {
                                    System.IO.Directory.CreateDirectory(folderPath);
                                }

                                List<BL_Common.Document_FilesDTO> document_FilesDTO = new List<BL_Common.Document_FilesDTO>();

                                returnval = new BL_Common.Florida().InsertPP_TJobEntryDetail(pP_TJobEntryDetail, pP_TJobEntry_DesignDetail, pP_TJobEntry_ToothDetail, pP_TJobEntry_OtherInfoDTO);
                                if (returnval == -1)
                                {
                                    returnval = new BL_Common.Florida().Update_pp_tjobentry_Units(pP_TJobEntry.Transactionnumber);

                                    if (ImageFileRecords_Data != null && ImageFileRecords_Data.Rows.Count != 0)
                                    {
                                        for (int j = 0; j < ImageFileRecords_Data.Rows.Count; j++)
                                        {
                                            BL_Common.Document_FilesDTO document_FilesDTO1 = new BL_Common.Document_FilesDTO();

                                            document_FilesDTO1.DocumentID = 0;
                                            document_FilesDTO1.VersionNumber = 1;
                                            document_FilesDTO1.RelatedVersionID = 1;
                                            document_FilesDTO1.RelatedVersionNumber = 1;
                                            document_FilesDTO1.FolderId = (int)BL_Common.Common.Enum_FolderID.Job_Entry_Images;
                                            document_FilesDTO1.StatusID = 1; // 1 for files uploaded by the customer
                                            document_FilesDTO1.Description = null;
                                            document_FilesDTO1.FileName = CaseID.ToString();
                                            document_FilesDTO1.VirtualFilePath = null;
                                            document_FilesDTO1.PhysicalFilePath = folderPath;
                                            document_FilesDTO1.CreatedBy = "ADMIN";
                                            document_FilesDTO1.CreatedOn = DateTime.Now;
                                            document_FilesDTO1.LastUpdatedBy = "ADMIN";
                                            document_FilesDTO1.LastUpdatedOn = DateTime.Now;
                                            document_FilesDTO1.IsDeleted = false;
                                            document_FilesDTO1.PublishOn = DateTime.Now;
                                            document_FilesDTO1.ExpirationOn = DateTime.Now;
                                            document_FilesDTO1.FileSize = ImageFileRecords_Data.Rows[j]["FileSize"].ToString();
                                            document_FilesDTO1.FileType = ImageFileRecords_Data.Rows[j]["FileType"].ToString();
                                            document_FilesDTO1.UploadedFileName = CaseID.ToString();
                                            document_FilesDTO1.TransactionNumber = pP_TJobEntry.Transactionnumber;
                                            Guid emailAttachmentID = Guid.Empty;
                                            document_FilesDTO1.EmailAttachmentsID = emailAttachmentID;

                                            document_FilesDTO.Add(document_FilesDTO1);

                                            new BL_Common.Form_Common_Method().SaveDocumentFiles(document_FilesDTO1);
                                        }
                                        //SynchDataFromDDS_Image(folderPath, ImageFileRecords_Data);
                                    }
                                }
                            }
                        }
                        //<<< JOB ENTRY END //>>>>>>>>>>>>>>
                        new BL_Common.Florida().DDS_Login_Configuration(2, CaseID, "", "Job Entry", "", "", 0);
                    }
                    catch (Exception ex)
                    {
                        new BL_Common.Florida().DDS_Login_Configuration(2, CaseID, ex.Message, "Job Entry", "", "", 0);
                    }
                    //xt++;
                }
            }
            return Retrun;
        }

        public string JobEntry_Physical(int CaseID)
        {

            string Retrun = "";
            DataSet DS_Login_Configuration = new BL_Common.Florida().DDS_Login_Configuration(3, 0, "", "Job Entry", "", "", 0);
            //int xt = 1;
            //progressBar1.Maximum = CaseListing_Data.Table.Rows.Count;
            if (CaseID != 0)
            {
                {
                    try
                    {
                        //progressBar1.Value = xt;
                        //<<< JOB ENTRY START //>>>>>>>>>>>>>>,
                        DataSet Checkvalidate = new BL_Common.Florida().DDS_Login_Configuration(1, CaseID, "", "Job Entry", "", "", 0);
                        if (Checkvalidate != null && Checkvalidate.Tables[0].Rows.Count == 0)
                        {
                            int returnval = 1;
                            DataTable ManifestData_Data = new BL_Common.Florida().GetDataTable("Select distinct DoctorName,PatientName,DueDate,Teeth,Quantity,Shade from [dbo].[ManifestData] where teeth != '' and CaseID =" + CaseID.ToString());
                            DataTable ImageFileRecords_Data = new BL_Common.Florida().GetDataTable("Select FileID,CaseID,FileType,FileSize from [dbo].[ImageFileRecords] where CaseID =" + CaseID.ToString());
                            BL_Common.Florida.PP_TJobEntry pP_TJobEntry = new BL_Common.Florida.PP_TJobEntry();

                            pP_TJobEntry.SoftwareSubComponentID = 3036;
                            pP_TJobEntry.LoginRoleTypeID = 2;
                            pP_TJobEntry.LoginOrganizationUnitID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["OrganizationUnitID"].ToString());
                            pP_TJobEntry.LoginReferenceID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["ReferenceID"].ToString());
                            pP_TJobEntry.LoginLanguageID = 1;
                            pP_TJobEntry.JobTypeSoftwareSubComponentID = 3037;
                            pP_TJobEntry.NumberingsystemDetailID = -1;
                            pP_TJobEntry.Transactionnumber = CaseID.ToString();
                            pP_TJobEntry.Transactiondate = System.DateTime.Now.Date;
                            pP_TJobEntry.ReferenceEntryNo = CaseID.ToString();
                            pP_TJobEntry.EntryDate = System.DateTime.Now.Date;
                            pP_TJobEntry.ReferenceJobEntryID = 0;
                            pP_TJobEntry.ReferenceJobEntryReferenceID = 0;
                            pP_TJobEntry.Patient = ManifestData_Data.Rows[0]["PatientName"].ToString();
                            pP_TJobEntry.ExpectedDeliveryDate = Convert.ToDateTime(ManifestData_Data.Rows[0]["DueDate"]);
                            pP_TJobEntry.CustomerID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["CustomerID"].ToString());
                            pP_TJobEntry.ReferenceCustomerID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["ReferenceCustomerID"].ToString());
                            pP_TJobEntry.Branch = "";
                            pP_TJobEntry.BranchID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["BranchID"].ToString());
                            pP_TJobEntry.DoctorID = Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["DoctorID"].ToString());
                            pP_TJobEntry.ShadeGuideID = 1;
                            pP_TJobEntry.IncomingAWBNo = "";
                            pP_TJobEntry.Courier = "";
                            pP_TJobEntry.CourierID = 0;
                            pP_TJobEntry.Remark = "";
                            pP_TJobEntry.InvoiceGenerated = false;
                            pP_TJobEntry.RepeatJob = false;
                            pP_TJobEntry.OneDyRus = false;
                            pP_TJobEntry.TwoDyRus = false;
                            pP_TJobEntry.BadJobEntry = false;
                            pP_TJobEntry.FullAndFinal = true;
                            pP_TJobEntry.BadReasionID = 0;
                            pP_TJobEntry.RedoReasionID = 0;
                            pP_TJobEntry.CorrectionReasionID = 0;
                            pP_TJobEntry.CreatedbyID = 1; //Admin
                            pP_TJobEntry.ModifyByID = 1; //Admin    
                            pP_TJobEntry.AutomaticNumberingSystem = false;
                            pP_TJobEntry.Gender = "";
                            pP_TJobEntry.ThirdPartylab = 0;
                            pP_TJobEntry.ApprovedBy = 0;
                            pP_TJobEntry.IsDigitalCase = true;
                            pP_TJobEntry.JobEntryLocationID = 1;
                            pP_TJobEntry.OUName = "";
                            pP_TJobEntry.LabRedo = false;
                            pP_TJobEntry.LabRedoReasonID = 0;
                            pP_TJobEntry.DoctorRedo = false;
                            pP_TJobEntry.DoctorRedoReasonID = 0;
                            pP_TJobEntry.RedoAttempID = 1;
                            pP_TJobEntry.OneDayExtra = false;
                            pP_TJobEntry.JobEntryTransactionNumber = "";
                            pP_TJobEntry.JobEntryID = 0;
                            pP_TJobEntry.JobEntryReferenceID = 0;

                            returnval = new BL_Common.Florida().InsertPP_TJobEntry(pP_TJobEntry);

                            if (returnval == -1)
                            {
                                List<BL_Common.Florida.PP_TJobEntryDetail> pP_TJobEntryDetail = new List<BL_Common.Florida.PP_TJobEntryDetail>();
                                List<BL_Common.Florida.PP_TJobEntry_DesignDetail> pP_TJobEntry_DesignDetail = new List<BL_Common.Florida.PP_TJobEntry_DesignDetail>();
                                List<BL_Common.Florida.PP_TJobEntry_ToothDetail> pP_TJobEntry_ToothDetail = new List<BL_Common.Florida.PP_TJobEntry_ToothDetail>();
                                List<BL_Common.Florida.PP_TJobEntry_OtherInfoDTO> pP_TJobEntry_OtherInfoDTO = new List<BL_Common.Florida.PP_TJobEntry_OtherInfoDTO>();

                                for (int j = 0; j < ManifestData_Data.Rows.Count; j++)
                                {

                                    DataSet DS_Login = new BL_Common.Florida().DDS_Login_Configuration(4, 0, "", "Job Entry",
                                        ManifestData_Data.Rows[j]["Teeth"].ToString(),
                                        ManifestData_Data.Rows[j]["Shade"].ToString(), pP_TJobEntry.ReferenceCustomerID);

                                    if (DS_Login != null && DS_Login.Tables[0].Rows.Count != 0)
                                    {
                                        for (int k = 0; k < DS_Login.Tables[0].Rows.Count; k++)
                                        {
                                            BL_Common.Florida.PP_TJobEntryDetail pP_TJobEntryDetail1 = new BL_Common.Florida.PP_TJobEntryDetail();

                                            var item = pP_TJobEntryDetail.SingleOrDefault(x => x.ProductID == Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ProductID"].ToString()) && x.ProcessPlanID == Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ProcessPlanID"].ToString()));
                                            if (item == null)
                                            {
                                                pP_TJobEntryDetail1.ModuleSSCID = 3036;
                                                pP_TJobEntryDetail1.ModuleReferenceID = pP_TJobEntry.JobEntryReferenceID;
                                                pP_TJobEntryDetail1.JobEntryID = pP_TJobEntry.JobEntryID;
                                                pP_TJobEntryDetail1.JobEntryReferenceID = pP_TJobEntry.JobEntryReferenceID;
                                                pP_TJobEntryDetail1.ModuleID = pP_TJobEntry.JobEntryID;
                                                pP_TJobEntryDetail1.ProductID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ProductID"].ToString());
                                                pP_TJobEntryDetail1.ProcessPlanID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ProcessPlanID"].ToString());
                                                pP_TJobEntryDetail1.Latest = true;
                                                pP_TJobEntryDetail1.RequiredDesignWise = false;
                                                pP_TJobEntryDetail1.AlloyID = 0;
                                                pP_TJobEntryDetail1.Weight = 0;
                                                pP_TJobEntryDetail1.Price = Convert.ToDecimal(DS_Login.Tables[0].Rows[k]["Price"].ToString());
                                                pP_TJobEntryDetail1.PriceListPrice = Convert.ToDecimal(DS_Login.Tables[0].Rows[k]["Price"].ToString());
                                                pP_TJobEntryDetail1.CreatedbyID = pP_TJobEntry.CreatedbyID;
                                                pP_TJobEntryDetail1.ModifybyID = pP_TJobEntry.ModifyByID;
                                                pP_TJobEntryDetail1.RefPrice = Convert.ToDecimal(DS_Login.Tables[0].Rows[k]["RefPrice"].ToString());
                                                pP_TJobEntryDetail1.RefPriceListPrice = Convert.ToDecimal(DS_Login.Tables[0].Rows[k]["RefPrice"].ToString());
                                                pP_TJobEntryDetail1.CouponCode = "";
                                                pP_TJobEntryDetail1.JobEntryDetailID = 0;

                                                pP_TJobEntryDetail.Add(pP_TJobEntryDetail1);
                                            }

                                            // Design Entry start
                                            var item1 = pP_TJobEntry_DesignDetail.SingleOrDefault(x => x.JobDesignID == Convert.ToInt32(DS_Login.Tables[0].Rows[k]["JobDesignID"].ToString()));
                                            if (item1 == null)
                                            {
                                                BL_Common.Florida.PP_TJobEntry_DesignDetail pP_TJobEntry_DesignDetail1 = new BL_Common.Florida.PP_TJobEntry_DesignDetail();

                                                pP_TJobEntry_DesignDetail1.SoftwareSubComponentID = 3036;
                                                pP_TJobEntry_DesignDetail1.ModuleReferenceID = pP_TJobEntry.JobEntryReferenceID;
                                                pP_TJobEntry_DesignDetail1.JobEntryDetailID = 0;
                                                pP_TJobEntry_DesignDetail1.JobDesignID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["JobDesignID"].ToString());
                                                pP_TJobEntry_DesignDetail1.ProductID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ProductID"].ToString());
                                                pP_TJobEntry_DesignDetail1.NoOfUnit = Convert.ToInt32(ManifestData_Data.Rows[0]["Quantity"]);  //from database
                                                pP_TJobEntry_DesignDetail1.Remark = "";
                                                pP_TJobEntry_DesignDetail1.CreatedbyID = pP_TJobEntry.CreatedbyID;
                                                pP_TJobEntry_DesignDetail1.ModifyByID = pP_TJobEntry.ModifyByID;
                                                pP_TJobEntry_DesignDetail1.Weight = "";
                                                pP_TJobEntry_DesignDetail1.JobEntryDesignDetailID = 0;



                                                pP_TJobEntry_DesignDetail.Add(pP_TJobEntry_DesignDetail1);
                                            }
                                            // Design Entry Stop    



                                            // Tooth Detail start

                                            BL_Common.Florida.PP_TJobEntry_ToothDetail pP_TJobEntry_ToothDetail1 = new BL_Common.Florida.PP_TJobEntry_ToothDetail();

                                            pP_TJobEntry_ToothDetail1.SoftwareSubComponentID = 3036;
                                            pP_TJobEntry_ToothDetail1.ModuleReferenceID = pP_TJobEntry.JobEntryReferenceID;
                                            pP_TJobEntry_ToothDetail1.JobEntryDesignDetailID = 0;
                                            pP_TJobEntry_ToothDetail1.JobEntryDesignDetailReferenceID = pP_TJobEntry.JobEntryReferenceID;
                                            pP_TJobEntry_ToothDetail1.ModuleSSCID = 3036;
                                            pP_TJobEntry_ToothDetail1.ModuleID = pP_TJobEntry.JobEntryID;
                                            pP_TJobEntry_ToothDetail1.ToothNumberSequenceID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ToothNo"].ToString());
                                            pP_TJobEntry_ToothDetail1.ShortClose = false;
                                            pP_TJobEntry_ToothDetail1.ShadeID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ShadeID"].ToString());
                                            pP_TJobEntry_ToothDetail1.JobPreferenceID = 0;
                                            pP_TJobEntry_ToothDetail1.HasMultipalShade = false;
                                            pP_TJobEntry_ToothDetail1.Latest = true;
                                            pP_TJobEntry_ToothDetail1.PrevModuleSSCID = 0;
                                            pP_TJobEntry_ToothDetail1.PrevModuleID = 0;
                                            pP_TJobEntry_ToothDetail1.PrevModuleReferenceID = 0;
                                            pP_TJobEntry_ToothDetail1.CreatedbyID = pP_TJobEntry.CreatedbyID;
                                            pP_TJobEntry_ToothDetail1.ModifyByID = pP_TJobEntry.ModifyByID;
                                            pP_TJobEntry_ToothDetail1.ToothDetailID = 0;
                                            pP_TJobEntry_ToothDetail1.JobDesignID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["JobDesignID"].ToString());
                                            pP_TJobEntry_ToothDetail1.ProductID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ProductID"].ToString());

                                            pP_TJobEntry_ToothDetail.Add(pP_TJobEntry_ToothDetail1);
                                            // Tooth Detail Stop      


                                            List<BL_Common.PP_TJobEntry_Preference1> ViewStateOtherInfo1 = new List<BL_Common.PP_TJobEntry_Preference1>();
                                            ViewStateOtherInfo1 = new BL_Common.Florida().Search_Detail_Information(Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["ReferenceCustomerID"].ToString()),
                                                 Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["BranchID"].ToString()),
                                                Convert.ToInt32(DS_Login_Configuration.Tables[0].Rows[0]["DoctorID"].ToString()));

                                            var item2 = pP_TJobEntry_OtherInfoDTO.SingleOrDefault(x => x.ProductID == Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ProductID"].ToString()));
                                            if (item2 == null)
                                            {
                                                // Other info insert
                                                if (ViewStateOtherInfo1 != null && ViewStateOtherInfo1.Count != 0)
                                                {
                                                    BL_Common.Florida.PP_TJobEntry_OtherInfoDTO pP_TJobEntry_OtherInfoDTO1 = new BL_Common.Florida.PP_TJobEntry_OtherInfoDTO();
                                                    pP_TJobEntry_OtherInfoDTO1.JobEntryID = pP_TJobEntry.JobEntryID;
                                                    pP_TJobEntry_OtherInfoDTO1.JobEntryReferenceID = pP_TJobEntry.JobEntryReferenceID;
                                                    pP_TJobEntry_OtherInfoDTO1.ReferenceID = pP_TJobEntry.JobEntryReferenceID;
                                                    pP_TJobEntry_OtherInfoDTO1.JobEntryNo = pP_TJobEntry.Transactionnumber;
                                                    pP_TJobEntry_OtherInfoDTO1.ProductID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ProductID"].ToString());
                                                    pP_TJobEntry_OtherInfoDTO1.JobDesignID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["JobDesignID"].ToString());


                                                    pP_TJobEntry_OtherInfoDTO1.Shoulder = ViewStateOtherInfo1[0].Shoulder;
                                                    pP_TJobEntry_OtherInfoDTO1.DeepChamper = ViewStateOtherInfo1[0].DeepChamper;
                                                    pP_TJobEntry_OtherInfoDTO1.LightChamfer = ViewStateOtherInfo1[0].LightChamfer;
                                                    pP_TJobEntry_OtherInfoDTO1.Chamfer = ViewStateOtherInfo1[0].Chamfer;
                                                    pP_TJobEntry_OtherInfoDTO1.ShoulderWithBevel = ViewStateOtherInfo1[0].ShoulderWithBevel;
                                                    pP_TJobEntry_OtherInfoDTO1.FeatherEdge = ViewStateOtherInfo1[0].FeatherEdge;
                                                    pP_TJobEntry_OtherInfoDTO1.TrayIn = ViewStateOtherInfo1[0].TrayIn;
                                                    pP_TJobEntry_OtherInfoDTO1.BisqueBake = ViewStateOtherInfo1[0].BisqueBake;
                                                    pP_TJobEntry_OtherInfoDTO1.CopingTryIn = ViewStateOtherInfo1[0].CopingTryIn;
                                                    pP_TJobEntry_OtherInfoDTO1.PMMATryIn = ViewStateOtherInfo1[0].PMMATryIn;
                                                    pP_TJobEntry_OtherInfoDTO1.Final = ViewStateOtherInfo1[0].Final;
                                                    pP_TJobEntry_OtherInfoDTO1.TrayIn_Other = ViewStateOtherInfo1[0].TrayIn_Other;
                                                    pP_TJobEntry_OtherInfoDTO1.TrayIn_Remarks = ViewStateOtherInfo1[0].TrayIn_Remarks;
                                                    pP_TJobEntry_OtherInfoDTO1.ImpressionUL = ViewStateOtherInfo1[0].ImpressionUL;

                                                    pP_TJobEntry_OtherInfoDTO1.SettingTry = ViewStateOtherInfo1[0].SettingTry;
                                                    pP_TJobEntry_OtherInfoDTO1.DesignCPD = ViewStateOtherInfo1[0].DesignCPD;
                                                    pP_TJobEntry_OtherInfoDTO1.JIGGtry = ViewStateOtherInfo1[0].JIGGtry;

                                                    pP_TJobEntry_OtherInfoDTO1.FullArch = ViewStateOtherInfo1[0].FullArch;
                                                    pP_TJobEntry_OtherInfoDTO1.HalfArch = ViewStateOtherInfo1[0].HalfArch;
                                                    pP_TJobEntry_OtherInfoDTO1.Articulator = ViewStateOtherInfo1[0].Articulator;

                                                    pP_TJobEntry_OtherInfoDTO1.Bite = ViewStateOtherInfo1[0].Bite;
                                                    pP_TJobEntry_OtherInfoDTO1.ModuleUL = ViewStateOtherInfo1[0].ModuleUL;
                                                    pP_TJobEntry_OtherInfoDTO1.Photos = ViewStateOtherInfo1[0].Photos;
                                                    pP_TJobEntry_OtherInfoDTO1.Enclosed_Other = ViewStateOtherInfo1[0].Enclosed_Other;
                                                    pP_TJobEntry_OtherInfoDTO1.Enclosed_Remarks = ViewStateOtherInfo1[0].Enclosed_Remarks;
                                                    pP_TJobEntry_OtherInfoDTO1.Light = ViewStateOtherInfo1[0].Light;
                                                    pP_TJobEntry_OtherInfoDTO1.Medium = ViewStateOtherInfo1[0].Medium;
                                                    pP_TJobEntry_OtherInfoDTO1.Heavy = ViewStateOtherInfo1[0].Heavy;
                                                    pP_TJobEntry_OtherInfoDTO1.FollRelief = ViewStateOtherInfo1[0].FollRelief;
                                                    pP_TJobEntry_OtherInfoDTO1.PositiveContact = ViewStateOtherInfo1[0].PositiveContact;
                                                    pP_TJobEntry_OtherInfoDTO1.MetalOcculusal = ViewStateOtherInfo1[0].MetalOcculusal;
                                                    pP_TJobEntry_OtherInfoDTO1.ReductionCoping = ViewStateOtherInfo1[0].ReductionCoping;
                                                    pP_TJobEntry_OtherInfoDTO1.AdjustOpposite = ViewStateOtherInfo1[0].AdjustOpposite;
                                                    pP_TJobEntry_OtherInfoDTO1.Broad_CE = ViewStateOtherInfo1[0].Broad_CE;
                                                    pP_TJobEntry_OtherInfoDTO1.Light_CE = ViewStateOtherInfo1[0].Light_CE;
                                                    pP_TJobEntry_OtherInfoDTO1.Tight_CE = ViewStateOtherInfo1[0].Tight_CE;
                                                    pP_TJobEntry_OtherInfoDTO1.Facial180 = ViewStateOtherInfo1[0].Facial180;
                                                    pP_TJobEntry_OtherInfoDTO1.AllAround360 = ViewStateOtherInfo1[0].AllAround360;
                                                    pP_TJobEntry_OtherInfoDTO1.ModifiedRidge = ViewStateOtherInfo1[0].ModifiedRidge;
                                                    pP_TJobEntry_OtherInfoDTO1.FullRidge = ViewStateOtherInfo1[0].FullRidge;
                                                    pP_TJobEntry_OtherInfoDTO1.Sanitary = ViewStateOtherInfo1[0].Sanitary;
                                                    pP_TJobEntry_OtherInfoDTO1.Ovate = ViewStateOtherInfo1[0].Ovate;
                                                    pP_TJobEntry_OtherInfoDTO1.NoMetalCollar = ViewStateOtherInfo1[0].NoMetalCollar;
                                                    pP_TJobEntry_OtherInfoDTO1.MetalLingualCollar = ViewStateOtherInfo1[0].MetalLingualCollar;
                                                    pP_TJobEntry_OtherInfoDTO1.MetalCollar360 = ViewStateOtherInfo1[0].MetalCollar360;
                                                    pP_TJobEntry_OtherInfoDTO1.MetalOccusal_Lingual = ViewStateOtherInfo1[0].MetalOccusal_Lingual;
                                                    pP_TJobEntry_OtherInfoDTO1.MetalIsland = ViewStateOtherInfo1[0].MetalIsland;
                                                    pP_TJobEntry_OtherInfoDTO1.OtherInstructions = ViewStateOtherInfo1[0].OtherInstructions;
                                                    pP_TJobEntry_OtherInfoDTO1.ImpressionLower = ViewStateOtherInfo1[0].ImpressionLower;
                                                    pP_TJobEntry_OtherInfoDTO1.ModelsLower = ViewStateOtherInfo1[0].ModelsLower;

                                                    //Vikash - New Options added - May 4, 2015
                                                    pP_TJobEntry_OtherInfoDTO1.Photos_Email = ViewStateOtherInfo1[0].Photos_Email;
                                                    pP_TJobEntry_OtherInfoDTO1.Photos_Case = ViewStateOtherInfo1[0].Photos_Case;
                                                    pP_TJobEntry_OtherInfoDTO1.Photos_Rx = ViewStateOtherInfo1[0].Photos_Rx;
                                                    pP_TJobEntry_OtherInfoDTO1.Dark = ViewStateOtherInfo1[0].Dark;
                                                    pP_TJobEntry_OtherInfoDTO1.Staining_Pan = ViewStateOtherInfo1[0].Staining_Pan;
                                                    pP_TJobEntry_OtherInfoDTO1.Tobacco = ViewStateOtherInfo1[0].Tobacco;
                                                    pP_TJobEntry_OtherInfoDTO1.Florocis = ViewStateOtherInfo1[0].Florocis;
                                                    pP_TJobEntry_OtherInfoDTO1.Occlusal_Others = ViewStateOtherInfo1[0].Occlusal_Others;
                                                    pP_TJobEntry_OtherInfoDTO1.Occlusal_Remarks = ViewStateOtherInfo1[0].Occlusal_Remarks;
                                                    pP_TJobEntry_OtherInfoDTO1.CloseEmbrasures = ViewStateOtherInfo1[0].CloseEmbrasures;
                                                    pP_TJobEntry_OtherInfoDTO1.DiastemaCloseMesial = ViewStateOtherInfo1[0].DiastemaCloseMesial;
                                                    pP_TJobEntry_OtherInfoDTO1.CloseDistal = ViewStateOtherInfo1[0].CloseDistal;
                                                    pP_TJobEntry_OtherInfoDTO1.Bullet = ViewStateOtherInfo1[0].Bullet;
                                                    pP_TJobEntry_OtherInfoDTO1.MetalCollar180 = ViewStateOtherInfo1[0].MetalCollar180;
                                                    pP_TJobEntry_OtherInfoDTO1.pointMetalColor = ViewStateOtherInfo1[0].pointMetalColor;
                                                    pP_TJobEntry_OtherInfoDTO1.GumsMargin = ViewStateOtherInfo1[0].GumsMargin;
                                                    pP_TJobEntry_OtherInfoDTO1.DeepMargin = ViewStateOtherInfo1[0].DeepMargin;
                                                    pP_TJobEntry_OtherInfoDTO1.StudyModel = ViewStateOtherInfo1[0].StudyModel;
                                                    pP_TJobEntry_OtherInfoDTO1.PD = ViewStateOtherInfo1[0].PD;
                                                    pP_TJobEntry_OtherInfoDTO1.ShoulderPorcelain = ViewStateOtherInfo1[0].ShoulderPorcelain;
                                                    pP_TJobEntry_OtherInfoDTO1.PinkPorcelain = ViewStateOtherInfo1[0].PinkPorcelain;
                                                    pP_TJobEntry_OtherInfoDTO1.BiteRaise5mm = ViewStateOtherInfo1[0].BiteRaise5mm;
                                                    pP_TJobEntry_OtherInfoDTO1.BiteRaise6mm = ViewStateOtherInfo1[0].BiteRaise6mm;
                                                    pP_TJobEntry_OtherInfoDTO1.BiteRaise7mm = ViewStateOtherInfo1[0].BiteRaise7mm;
                                                    pP_TJobEntry_OtherInfoDTO1.Jig = ViewStateOtherInfo1[0].Jig;
                                                    pP_TJobEntry_OtherInfoDTO1.BallTop = ViewStateOtherInfo1[0].BallTop;
                                                    pP_TJobEntry_OtherInfoDTO1.ImpressionPostScrew = ViewStateOtherInfo1[0].ImpressionPostScrew;
                                                    pP_TJobEntry_OtherInfoDTO1.Analog = ViewStateOtherInfo1[0].Analog;
                                                    pP_TJobEntry_OtherInfoDTO1.GingivalMask = ViewStateOtherInfo1[0].GingivalMask;
                                                    pP_TJobEntry_OtherInfoDTO1.Abutment = ViewStateOtherInfo1[0].Abutment;
                                                    pP_TJobEntry_OtherInfoDTO1.CementRetained = ViewStateOtherInfo1[0].CementRetained;
                                                    pP_TJobEntry_OtherInfoDTO1.ScrewRetained = ViewStateOtherInfo1[0].ScrewRetained;
                                                    pP_TJobEntry_OtherInfoDTO1.CRWithScrewAccessHole = ViewStateOtherInfo1[0].CRWithScrewAccessHole;
                                                    pP_TJobEntry_OtherInfoDTO1.AbutmentFinishLine = ViewStateOtherInfo1[0].AbutmentFinishLine;
                                                    pP_TJobEntry_OtherInfoDTO1.Supragingival = ViewStateOtherInfo1[0].GingivalFinishLine;
                                                    pP_TJobEntry_OtherInfoDTO1.Supragingival = ViewStateOtherInfo1[0].Supragingival;
                                                    pP_TJobEntry_OtherInfoDTO1.Dot5mm_Subgingival = ViewStateOtherInfo1[0].Dot5mm_Subgingival;
                                                    pP_TJobEntry_OtherInfoDTO1.Equigingival = ViewStateOtherInfo1[0].Equigingival;
                                                    pP_TJobEntry_OtherInfoDTO1.OnemmSubgingival = ViewStateOtherInfo1[0].OnemmSubgingival;


                                                    pP_TJobEntry_OtherInfoDTO1.NoHighPoint = ViewStateOtherInfo1[0].NoHighPoint;
                                                    pP_TJobEntry_OtherInfoDTO1.SmallScrew = ViewStateOtherInfo1[0].SmallScrew;
                                                    pP_TJobEntry_OtherInfoDTO1.TTFullArch = ViewStateOtherInfo1[0].TTFullArch;
                                                    pP_TJobEntry_OtherInfoDTO1.TTHalfArch = ViewStateOtherInfo1[0].TTHalfArch;

                                                    pP_TJobEntry_OtherInfoDTO1.SmallScrew_Qty = ViewStateOtherInfo1[0].SmallScrew_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.Abutment_Qty = ViewStateOtherInfo1[0].Abutment_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.GingivalMask_Qty = ViewStateOtherInfo1[0].GingivalMask_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.Analog_Qty = ViewStateOtherInfo1[0].Analog_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.ImpPostScrew_Qty = ViewStateOtherInfo1[0].ImpPostScrew_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.BallTop_Qty = ViewStateOtherInfo1[0].BallTop_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.Jig_Qty = ViewStateOtherInfo1[0].Jig_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.FullArch_Qty = ViewStateOtherInfo1[0].FullArch_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.HalfArch_Qty = ViewStateOtherInfo1[0].HalfArch_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.TTFullArch_Qty = ViewStateOtherInfo1[0].TTFullArch_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.TTHalfArch_Qty = ViewStateOtherInfo1[0].TTHalfArch_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.Articulator_Qty = ViewStateOtherInfo1[0].Articulator_Qty;
                                                    pP_TJobEntry_OtherInfoDTO1.ModuleUL = Convert.ToBoolean(DS_Login.Tables[0].Rows[k]["ModuleU"].ToString());
                                                    pP_TJobEntry_OtherInfoDTO1.ModelsLower = Convert.ToBoolean(DS_Login.Tables[0].Rows[k]["ModuleL"].ToString());

                                                    pP_TJobEntry_OtherInfoDTO.Add(pP_TJobEntry_OtherInfoDTO1);
                                                }
                                                else
                                                {
                                                    BL_Common.Florida.PP_TJobEntry_OtherInfoDTO pP_TJobEntry_OtherInfoDTO1 = new BL_Common.Florida.PP_TJobEntry_OtherInfoDTO();
                                                    pP_TJobEntry_OtherInfoDTO1.JobEntryID = pP_TJobEntry.JobEntryID;
                                                    pP_TJobEntry_OtherInfoDTO1.JobEntryReferenceID = pP_TJobEntry.JobEntryReferenceID;
                                                    pP_TJobEntry_OtherInfoDTO1.ReferenceID = pP_TJobEntry.JobEntryReferenceID;
                                                    pP_TJobEntry_OtherInfoDTO1.JobEntryNo = pP_TJobEntry.Transactionnumber;
                                                    pP_TJobEntry_OtherInfoDTO1.ProductID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["ProductID"].ToString());
                                                    pP_TJobEntry_OtherInfoDTO1.JobDesignID = Convert.ToInt32(DS_Login.Tables[0].Rows[k]["JobDesignID"].ToString());
                                                    pP_TJobEntry_OtherInfoDTO1.ModuleUL = Convert.ToBoolean(DS_Login.Tables[0].Rows[k]["ModuleU"].ToString());
                                                    pP_TJobEntry_OtherInfoDTO1.ModelsLower = Convert.ToBoolean(DS_Login.Tables[0].Rows[k]["ModuleL"].ToString());

                                                    pP_TJobEntry_OtherInfoDTO.Add(pP_TJobEntry_OtherInfoDTO1);
                                                }
                                            }
                                            // Other info insert Stop
                                        }
                                    }
                                }

                                var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.Job_Entry_Images);
                                string folderPath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();
                                string CurrentMonth = DateTime.Now.ToString("MMMM");
                                string CurrentYear = DateTime.Now.ToString("yyyy");
                                folderPath = folderPath + CurrentYear + "/" + CurrentMonth + "/";
                                if (!System.IO.Directory.Exists(folderPath))
                                {
                                    System.IO.Directory.CreateDirectory(folderPath);
                                }

                                List<BL_Common.Document_FilesDTO> document_FilesDTO = new List<BL_Common.Document_FilesDTO>();

                                returnval = new BL_Common.Florida().InsertPP_TJobEntryDetail(pP_TJobEntryDetail, pP_TJobEntry_DesignDetail, pP_TJobEntry_ToothDetail, pP_TJobEntry_OtherInfoDTO);
                                if (returnval == -1)
                                {
                                    returnval = new BL_Common.Florida().Update_pp_tjobentry_Units(pP_TJobEntry.Transactionnumber);

                                    if (ImageFileRecords_Data != null && ImageFileRecords_Data.Rows.Count != 0)
                                    {
                                        for (int j = 0; j < ImageFileRecords_Data.Rows.Count; j++)
                                        {
                                            BL_Common.Document_FilesDTO document_FilesDTO1 = new BL_Common.Document_FilesDTO();

                                            document_FilesDTO1.DocumentID = 0;
                                            document_FilesDTO1.VersionNumber = 1;
                                            document_FilesDTO1.RelatedVersionID = 1;
                                            document_FilesDTO1.RelatedVersionNumber = 1;
                                            document_FilesDTO1.FolderId = (int)BL_Common.Common.Enum_FolderID.Job_Entry_Images;
                                            document_FilesDTO1.StatusID = 1; // 1 for files uploaded by the customer
                                            document_FilesDTO1.Description = null;
                                            document_FilesDTO1.FileName = CaseID.ToString();
                                            document_FilesDTO1.VirtualFilePath = null;
                                            document_FilesDTO1.PhysicalFilePath = folderPath;
                                            document_FilesDTO1.CreatedBy = "ADMIN";
                                            document_FilesDTO1.CreatedOn = DateTime.Now;
                                            document_FilesDTO1.LastUpdatedBy = "ADMIN";
                                            document_FilesDTO1.LastUpdatedOn = DateTime.Now;
                                            document_FilesDTO1.IsDeleted = false;
                                            document_FilesDTO1.PublishOn = DateTime.Now;
                                            document_FilesDTO1.ExpirationOn = DateTime.Now;
                                            document_FilesDTO1.FileSize = ImageFileRecords_Data.Rows[j]["FileSize"].ToString();
                                            document_FilesDTO1.FileType = ImageFileRecords_Data.Rows[j]["FileType"].ToString();
                                            document_FilesDTO1.UploadedFileName = CaseID.ToString();
                                            document_FilesDTO1.TransactionNumber = pP_TJobEntry.Transactionnumber;
                                            Guid emailAttachmentID = Guid.Empty;
                                            document_FilesDTO1.EmailAttachmentsID = emailAttachmentID;

                                            document_FilesDTO.Add(document_FilesDTO1);

                                            new BL_Common.Form_Common_Method().SaveDocumentFiles(document_FilesDTO1);
                                        }
                                        //SynchDataFromDDS_Image(folderPath, ImageFileRecords_Data);
                                    }
                                }
                            }
                        }
                        //<<< JOB ENTRY END //>>>>>>>>>>>>>>
                        new BL_Common.Florida().DDS_Login_Configuration(2, CaseID, "", "Job Entry", "", "", 0);
                    }
                    catch (Exception ex)
                    {
                        new BL_Common.Florida().DDS_Login_Configuration(2, CaseID, ex.Message, "Job Entry", "", "", 0);
                    }
                    //xt++;
                }
            }
            return Retrun;
        }

        public void RollBack()
        {
            new BL_Common.Florida().Insert_RollBack();
        }


        private void SynchDataFromDDS_Image(string Path, DataTable dtImageDownloadSet)
        {
            string DataURLString1 = "/api/FileDownloadWestIndia/GetWorkTicketFileDataAsDataSet?SharedSecret=LaxMi32INdia454$$$!";
            string DataLocation = Path;
            string DataURLString = "";

            foreach (DataRow dtDigitalImageToDownload in dtImageDownloadSet.Rows)
            {
                string DigitalFileID = dtDigitalImageToDownload["FileID"].ToString();
                string CaseID = dtDigitalImageToDownload["CaseID"].ToString();
                string FileType = dtDigitalImageToDownload["FileType"].ToString();
                DataURLString = "";

                DataURLString = BaseSiteURL + DataURLString1 + "&CaseID=" + CaseID;

                DataSet dsImageData = null;
                dsImageData = RetrieveWebServiceDataSet(DataURLString, InterfaceNetworkCredential);

                if (dsImageData.Tables.Count > 0)
                {
                    DataTable dtImageData = null;
                    dtImageData = dsImageData.Tables["WorkTicketData"];

                    foreach (DataRow dr in dtImageData.Rows)
                    {
                        //String FileName = dr["Name"].ToString();                        
                        byte[] btFileData = (byte[])dr["Data"];
                        String FileName = CaseID.ToString() + "." + FileType;
                        try
                        {
                            File.WriteAllBytes(DataLocation + FileName, btFileData);
                        }
                        catch (Exception ex)
                        {
                            throw;
                        }
                    }
                }
                else
                {
                }
            }
        }

        private void TestConnection_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable CaseListing_Data = new BL_Common.Florida().GetDataTable("Select  CaseID from [dbo].[CaseListing]");
                if (CaseListing_Data != null && CaseListing_Data.Rows.Count != 0)
                {
                    MessageBox.Show("Done");
                }
                else
                {
                    MessageBox.Show("Fail");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSyncPhysicalData_Click(object sender, EventArgs e)
        {
            progressBar1.Refresh();
            DataTable CaseListing_Data = new BL_Common.Florida().GetDataTable("Select  top 1 CaseID from [dbo].[CaseListing_NonDigital] where ManifestDataSynced is null");
            int xt = 1;
            progressBar1.Maximum = CaseListing_Data.Rows.Count;
            for (int i = 0; i < CaseListing_Data.Rows.Count; i++)
            {
                try
                {
                    progressBar1.Value = xt;
                    JobEntry_Physical(Convert.ToInt32(CaseListing_Data.Rows[i]["CaseID"].ToString()));

                    new BL_Common.Florida().UpdateDataTable("update [dbo].[CaseListing] set ManifestDataSynced = 1,ManifestDataSyncDateTime = getdate() where CaseID =" + Convert.ToInt32(CaseListing_Data.Rows[i]["CaseID"].ToString()));
                }
                catch (Exception)
                {
                    new BL_Common.Florida().UpdateDataTable("update [dbo].[CaseListing] set ManifestDataSynced = null,ManifestDataSyncDateTime = null where CaseID =" + Convert.ToInt32(CaseListing_Data.Rows[i]["CaseID"].ToString()));
                }
                xt++;
            }
            RollBack();

        }

        private void btnSynchPhysicalFile_Click(object sender, EventArgs e)
        {
            progressBar1.Refresh();
            int xt = 1;

            string CurrentMonth, CurrentYear;
            var serverFolderPath1 = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerDesignDocuments);
            string serverFolderPath = serverFolderPath1.Tables[0].Rows[0]["PhysicalFilePath"].ToString(); ;
            CurrentMonth = DateTime.Now.ToString("MMMM");
            CurrentYear = DateTime.Now.ToString("yyyy");
            serverFolderPath = serverFolderPath + CurrentYear + "/" + CurrentMonth + "/";
            if (!System.IO.Directory.Exists(serverFolderPath))
                System.IO.Directory.CreateDirectory(serverFolderPath);

            DataTable CaseListing_Data = new BL_Common.Florida().GetDataTable("Select CaseID from [dbo].[CaseListing] where DigitalFilesSynced is null");
            progressBar1.Maximum = CaseListing_Data.Rows.Count;
            if (CaseListing_Data != null && CaseListing_Data.Rows.Count != 0)
            {
                for (int i = 0; i < CaseListing_Data.Rows.Count; i++)
                {
                    progressBar1.Value = xt;
                    DataTable DigitalFileRecords_Data = new BL_Common.Florida().GetDataTable("Select FileID,CaseID,FileSize from [dbo].[DigitalFileRecords] where CaseID =" + CaseListing_Data.Rows[i]["CaseID"].ToString());
                    if (DigitalFileRecords_Data != null && DigitalFileRecords_Data.Rows.Count != 0)
                    {
                        try
                        {
                            SynchDataFromDDS(serverFolderPath, DigitalFileRecords_Data);
                            new BL_Common.Florida().UpdateDataTable("update [dbo].[CaseListing] set DigitalFilesSynced = 1,DigitalFilesSyncDateTime = getdate() where CaseID =" + Convert.ToInt32(CaseListing_Data.Rows[i]["CaseID"].ToString()));
                        }
                        catch (Exception)
                        {
                            new BL_Common.Florida().UpdateDataTable("update [dbo].[CaseListing] set DigitalFilesSynced = null,DigitalFilesSyncDateTime = null where CaseID =" + Convert.ToInt32(CaseListing_Data.Rows[i]["CaseID"].ToString()));
                        }
                        xt++;
                    }
                }
            }


            progressBar1.Refresh();
            xt = 1;
            var ServerFolderPath10 = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.Job_Entry_Images);
            string folderPath = ServerFolderPath10.Tables[0].Rows[0]["PhysicalFilePath"].ToString();
            CurrentMonth = DateTime.Now.ToString("MMMM");
            CurrentYear = DateTime.Now.ToString("yyyy");
            folderPath = folderPath + CurrentYear + "/" + CurrentMonth + "/";
            if (!System.IO.Directory.Exists(folderPath))
            {
                System.IO.Directory.CreateDirectory(folderPath);
            }

            DataTable CaseListing_Data_JobEntry = new BL_Common.Florida().GetDataTable("Select  CaseID from [dbo].[CaseListing] where WorkticketSynced is null ");
            if (CaseListing_Data_JobEntry != null && CaseListing_Data_JobEntry.Rows.Count != 0)
            {
                for (int i = 0; i < CaseListing_Data_JobEntry.Rows.Count; i++)
                {
                    progressBar1.Value = xt;
                    DataTable ImageFileRecords_Data = new BL_Common.Florida().GetDataTable("Select FileID,CaseID,FileType,FileSize from [dbo].[ImageFileRecords] where CaseID =" + CaseListing_Data_JobEntry.Rows[i]["CaseID"].ToString());
                    if (ImageFileRecords_Data != null && ImageFileRecords_Data.Rows.Count != 0)
                    {
                        try
                        {
                            SynchDataFromDDS_Image(folderPath, ImageFileRecords_Data);
                            new BL_Common.Florida().UpdateDataTable("update [dbo].[CaseListing] set WorkticketSynced = 1,WorkticketSyncDateTime = getdate() where CaseID =" + Convert.ToInt32(CaseListing_Data_JobEntry.Rows[i]["CaseID"].ToString()));
                        }
                        catch (Exception)
                        {
                            new BL_Common.Florida().UpdateDataTable("update [dbo].[CaseListing] set WorkticketSynced = null,WorkticketSyncDateTime = null where CaseID =" + Convert.ToInt32(CaseListing_Data_JobEntry.Rows[i]["CaseID"].ToString()));
                        }
                        xt++;
                    }
                }
            }

        }
    }
}
