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
using Ionic.Zip;
using System.Drawing;
using BL_Common;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;

namespace DentaSoft.Dashboard
{
    public partial class pg_PP_TUploadDesign : System.Web.UI.Page
    {
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        protected void grdPerRxformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPerRxformation.DataSource = (ViewState["UpLoad_Detail_DataSet"] as DataSet);
            }
        }

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                dtpStartingDate.SelectedDate = System.DateTime.Now;
                dtpEndingDate.SelectedDate = System.DateTime.Now;
                if (ViewState["UpLoad_Detail_DataSet"] != null)
                {
                    (ViewState["UpLoad_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    //lblRecordCount.Text = "No of Record(s) : " + 0;
                    grdPerRxformation.Rebind();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TUploadDesigns, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TUPLOADDESIGNS_MyScreenInitialInformation_DataSet"] = SQL_MyScreenInitialInformation_DataSet;

                    dtpStartingDate.SelectedDate = DateTime.Now.Date.AddDays(-30);
                    dtpEndingDate.SelectedDate = DateTime.Now.Date;

                    Session["UserID"] = objLogin_Information.LoginUserID;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_PortalStatusParent, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbUploadStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_PortalStatusParent, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    RefreshGrid(0);
                    ViewState["Authorize"] = 0;
                    bool Authorize = BL_Common.Form_Common_Method.Check_For_Security((int)BL_Common.Common.Enum_SoftwareSubComponent.PP_TUploadDesigns, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_Authorize);
                    ViewState["Authorize"] = Authorize;

                    DataTable workTable = new DataTable("Files");

                    DataColumn workCol = workTable.Columns.Add("FileContent", typeof(byte[]));
                    workTable.Columns.Add("FileName", typeof(String));
                    workTable.Columns.Add("FileType", typeof(String));
                    workTable.Columns.Add("FileSize", typeof(String));
                    workTable.Columns.Add("Edit", typeof(bool));
                    workTable.Columns.Add("Delete", typeof(bool));
                    workTable.Columns.Add("DocumentID", typeof(Int32));
                    workTable.Columns.Add("DocumentDetailID", typeof(Int32));
                    workTable.Columns.Add("PhysicalFilePath", typeof(String));
                    workTable.Columns.Add("VirtualFilePath", typeof(String));

                    DataSet aa = new DataSet();
                    aa.Tables.Add(workTable);

                    ViewState["DM_MDocumnet_Upload"] = aa;

                    cmbUploadStatus.Items[0].Text = "";

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                }
                finally
                {
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet dt = new DataSet();

                dt = new BL_Common.Form_Common_Method().GetUPLOADDESIGNS(Convert.ToDateTime(dtpStartingDate.SelectedDate),
                    Convert.ToDateTime(dtpEndingDate.SelectedDate), Convert.ToInt32(cmbStatus.SelectedValue == "" ? "0" : cmbStatus.SelectedValue), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, 2);

                LinkUpdate(Convert.ToInt32(cmbStatus.SelectedValue == "" ? "0" : cmbStatus.SelectedValue));
                ViewState["CustomerInformation_Edit_Row"] = true;
                ViewState["PP_TJobsEntry_Detail_DataSet"] = dt;
                ViewState["UpLoad_Detail_DataSet"] = dt;
                //int ResultCount = dt.Tables[0].DefaultView.ToTable(true, "TransactionNumber").Rows.Count;                

                grdPerRxformation.DataSource = (ViewState["UpLoad_Detail_DataSet"]);
                grdPerRxformation.DataBind();

                if (dt.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Records Found .!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
        }
        //New Added Code
        protected void grdPerRxformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["CustomerInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdPerRxformation.Items.Count; i++)
                {
                    grdPerRxformation.Items[i].Edit = true;

                }
                ViewState["CustomerInformation_Edit_Row"] = false;
                grdPerRxformation.Rebind();

            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobEntryRegister);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                //break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent.Length > 2)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                            {

                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                }
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

        protected void grdPerRxformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //int i = item.ItemIndex;
                //HyperLink hyli = (HyperLink)item.FindControl("HPview");
                //if ((item["StatusID"].Controls[0] as RadNumericTextBox).Text == "1" || (item["StatusID"].Controls[0] as RadNumericTextBox).Text == "2")
                //{
                //    hyli.Enabled = true;
                //}
                //else
                //{
                //    hyli.Enabled = false;
                //}
                //LinkButton lnbtnJV = (LinkButton)item.FindControl("lnkbtnJVNo");

                //if ((item["StatusID"].Controls[0] as RadNumericTextBox).Text == "3" ||
                //    (item["StatusID"].Controls[0] as RadNumericTextBox).Text == "1")
                //{
                //    lnbtnJV.Enabled = false;
                //}
                //else
                //{
                //    lnbtnJV.Enabled = true;
                //}
                //if ((item["StatusID"].Controls[0] as RadNumericTextBox).Text == "1")
                //{
                //    item.Style["background-color"] = "lightgreen";
                //}
                //else if ((item["StatusID"].Controls[0] as RadNumericTextBox).Text == "2")
                //{
                //    item.Style["background-color"] = "lightblue";
                //}
                //else if ((item["StatusID"].Controls[0] as RadNumericTextBox).Text == "3")
                //{
                //    item.Style["background-color"] = "lightgray";
                //}
                //else if ((item["StatusID"].Controls[0] as RadNumericTextBox).Text == "4")
                //{
                //    item.Style["background-color"] = "lightyellow";
                //}

                //LinkButton lnbtn = (LinkButton)item.FindControl("lnkbtnSkipEntry");
                //if (!Convert.ToBoolean(ViewState["Authorize"]))
                //{
                //    lnbtn.Visible = false;
                //}
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string TransactionNumber = lblRemarks.Text;
            if (txtRemarks.Text == "")
            {
                ajxmngr.Alert("Please Provide Remark ..!");
                return;
            }
            int varError_Number = 0;
            varError_Number = new BL_Common.Form_Common_Method().DocumentCollectionUpdateStatus(TransactionNumber, 0, 1, txtRemarks.Text);
            RefreshGrid(2);
        }

        void RefreshGrid(int StatusID)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet dt = new DataSet();


                {
                    dt = new BL_Common.Form_Common_Method().GetUPLOADDESIGNS(Convert.ToDateTime(dtpStartingDate.SelectedDate),
                                Convert.ToDateTime(dtpEndingDate.SelectedDate), StatusID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, 2);
                }

                LinkUpdate(StatusID);

                ViewState["CustomerInformation_Edit_Row"] = true;
                ViewState["PP_TJobsEntry_Detail_DataSet"] = dt;
                ViewState["UpLoad_Detail_DataSet"] = dt;
                //int ResultCount = dt.Tables[0].DefaultView.ToTable(true, "TransactionNumber").Rows.Count;                

                grdPerRxformation.DataSource = (ViewState["UpLoad_Detail_DataSet"]);
                grdPerRxformation.DataBind();

                if (dt.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Records Found .!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
        }

        void LinkUpdate(int StatusID)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet dt = new DataSet();

                {
                    dt = new BL_Common.Form_Common_Method().GetUPLOADDESIGNS(Convert.ToDateTime(dtpStartingDate.SelectedDate),
                                Convert.ToDateTime(dtpEndingDate.SelectedDate), StatusID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, 1);
                }

                lnkPendingApproval.Text = (dt.Tables[0].Rows[1]["NoofCase"]).ToString();
                lnkApproveDesign.Text = (dt.Tables[0].Rows[2]["NoofCase"]).ToString();
                lnkRejectDesign.Text = (dt.Tables[0].Rows[3]["NoofCase"]).ToString();
                lnkCompletedFile.Text = (dt.Tables[0].Rows[0]["NoofCase"]).ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
        }

        protected void lnkPendingApproval_Click(object sender, EventArgs e)
        {
            RefreshGrid(16);
        }

        protected void lnkApproveDesign_Click(object sender, EventArgs e)
        {
            RefreshGrid(17);
        }

        protected void lnkRejectDesign_Click(object sender, EventArgs e)
        {
            RefreshGrid(18);
        }

        protected void lnkCompletedFile_Click(object sender, EventArgs e)
        {
            RefreshGrid(19);
        }

        protected void btnUploadFiles_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (txtImpressionNo.Text == "")
            {
                ajxmngr.Alert("Please Provide Impression No .!");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                return;
            }
            //if (Convert.ToInt32(cmbUploadStatus.SelectedValue == "" ? "0" : cmbUploadStatus.SelectedValue) == 0)
            //{
            //    ajxmngr.Alert("Please select Upload Status .!");
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbUploadStatus);
            //    return;
            //}

            int DocumentslocationID = 0;
            var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerDesignDocuments_Upload);
            if (true)
            {
                DocumentslocationID = Convert.ToInt32(serverFolderPath.Tables[0].Rows[0]["Documents_location"].ToString());
            }

            string PhysicalFilePath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();
            PhysicalFilePath = PhysicalFilePath + System.DateTime.Now.ToString("yyyy") + "/" + System.DateTime.Now.ToString("MMM");

            Document_FilesDTO documentFilesDTO = new Document_FilesDTO();

            string folderPath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();
            string CurrentMonth = DateTime.Now.ToString("MMMM");
            string CurrentYear = DateTime.Now.ToString("yyyy");

            string ContainerName = Convert.ToString(serverFolderPath.Tables[0].Rows[0]["ContainerName"]);
            string AzureFolderPath = Convert.ToString(serverFolderPath.Tables[0].Rows[0]["FolderPath"]);
            AzureFolderPath = System.IO.Path.Combine(AzureFolderPath, CurrentYear, CurrentMonth, txtImpressionNo.Text.Trim());

            string StorageConnectionString = Convert.ToString(serverFolderPath.Tables[0].Rows[0]["StorageConnectionString"]);

            folderPath = folderPath + CurrentYear + "/" + CurrentMonth + "/" + txtImpressionNo.Text.Trim() + "/";

            string varResult = new BL_Common.Form_Common_Method().Save_Files_Repository(fluploadRx, Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/UploadDesing"), "", "", 0, "");
            string FileName = "";
            if (varResult == "")
            {
                SetImageAvailableNew();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["DM_MDocumnet_Upload"];

                foreach (DataRow row in SQL_MyDataSet_Detail_Information.Tables[0].Rows)
                {
                    if (Convert.ToInt32(row["DocumentID"]) == 0)
                    {
                        if (Convert.ToBoolean(row["delete"]) == false)
                        {
                            byte[] imageBytes = null;
                            string FileType = Convert.ToString(row["FileType"]).ToUpper();
                            FileName = Convert.ToString(row["FileName"]).ToUpper();
                            if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                            {
                                imageBytes = (byte[])row["FileContent"];
                                if (!System.IO.Directory.Exists(folderPath))
                                {
                                    System.IO.Directory.CreateDirectory(folderPath);
                                }
                                if (imageBytes != null)
                                {
                                    using (System.IO.MemoryStream ms = new System.IO.MemoryStream(imageBytes))
                                    {
                                        if (!System.IO.File.Exists(folderPath + FileName + "." + FileType))
                                            File.WriteAllBytes(folderPath + FileName + "." + FileType, imageBytes);
                                    }

                                }
                            }
                            else
                            {
                                #region Cloud storage code...
                                CloudStorageAccount storageAccount = CloudStorageAccount.Parse(StorageConnectionString);
                                CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
                                CloudBlobContainer container = bc.GetContainerReference(System.IO.Path.Combine(ContainerName, AzureFolderPath));
                                //container.CreateIfNotExists();

                                string fullpath = Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/UploadDesing/" + FileName + "." + FileType);
                                string key = Path.GetFileName(fullpath);
                                new BL_Common.AzureStorage().UploadBlob(container, key, fullpath);

                                //Delte temp file 
                                if (File.Exists(fullpath))
                                    File.Delete(fullpath);

                                #endregion
                            }
                        }
                    }

                    documentFilesDTO.DocumentID = 0;
                    documentFilesDTO.VersionNumber = 1;
                    documentFilesDTO.RelatedVersionID = 1;
                    documentFilesDTO.RelatedVersionNumber = 1;
                    documentFilesDTO.FolderId = (int)BL_Common.Common.Enum_FolderID.CustomerDesignDocuments_Upload;
                    documentFilesDTO.StatusID = 1;
                    documentFilesDTO.Description = null;
                    documentFilesDTO.FileName = FileName.ToUpper();
                    documentFilesDTO.VirtualFilePath = null;
                    documentFilesDTO.PhysicalFilePath = folderPath;
                    documentFilesDTO.CreatedBy = objLogin_Information.LoginUser;
                    documentFilesDTO.CreatedOn = objLogin_Information.ServerDate;
                    documentFilesDTO.LastUpdatedBy = objLogin_Information.LoginUser;
                    documentFilesDTO.LastUpdatedOn = DateTime.Now;
                    documentFilesDTO.IsDeleted = false;
                    documentFilesDTO.PublishOn = DateTime.Now;
                    documentFilesDTO.ExpirationOn = DateTime.Now;
                    documentFilesDTO.FileSize = "";
                    documentFilesDTO.FileType = row["FileType"].ToString().ToUpper();
                    documentFilesDTO.UploadedFileName = FileName.ToUpper();
                    documentFilesDTO.TransactionNumber = txtImpressionNo.Text;
                    Guid emailAttachmentID = Guid.Empty;
                    documentFilesDTO.EmailAttachmentsID = emailAttachmentID;

                    new BL_Common.Form_Common_Method().SaveDocumentFiles(documentFilesDTO);
                }
                DesignUplaodDTO designUplaodDTO = new DesignUplaodDTO();

                designUplaodDTO.CaseEntryID = Convert.ToInt32(hdfCaseEntryID.Value == "" ? "0" : hdfCaseEntryID.Value);
                designUplaodDTO.JobEntryID = Convert.ToInt32(hdfImpressionNo.Value == "" ? "0" : hdfImpressionNo.Value);
                designUplaodDTO.JobEntryReferenceID = Convert.ToInt32(hdfImpressinReferenceID.Value == "" ? "0" : hdfImpressinReferenceID.Value);
                designUplaodDTO.ModuleSSCID = (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_TUploadDesigns;
                designUplaodDTO.ModuleID = Convert.ToInt32(hdfImpressionNo.Value == "" ? "0" : hdfImpressionNo.Value);
                designUplaodDTO.ModuleReferenceID = Convert.ToInt32(hdfImpressinReferenceID.Value == "" ? "0" : hdfImpressinReferenceID.Value);
                designUplaodDTO.TransactionNumber = hdfCaseEntryNo.Value;
                designUplaodDTO.TransactionDate = Convert.ToDateTime(hdfCaseEntryDate.Value == "" ? null : hdfCaseEntryDate.Value);
                designUplaodDTO.PortalStatusID = 16;
                designUplaodDTO.Remarks = "Design File uploaded for approval";
                designUplaodDTO.IsActive = true;
                designUplaodDTO.LastActionByID = objLogin_Information.LoginUserID;
                DateTime dt = DateTime.Now;
                designUplaodDTO.LastActionDate = dt.Date.ToString("yyyy-MM-dd");
                new BL_Common.Form_Common_Method().UpdateUPLOADDESIGNS(designUplaodDTO);

                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Clear();
                ViewState["DM_MDocumnet_Upload"] = SQL_MyDataSet_Detail_Information;

                txtImpressionNo.Text = "";
                hdfImpressionNo.Value = "";
                hdfImpressinReferenceID.Value = "";
                hdfCaseEntryID.Value = "0";
                hdfCaseEntryNo.Value = "0";
                hdfCaseEntryDate.Value = "";
                cmbUploadStatus.SelectedValue = "0";

                ajxmngr.Alert("File Saved Successfully .. !");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                RefreshGrid(0);
            }
            else
            {
                ajxmngr.Alert(varResult);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnUploadFiles);
                return;
            }
        }

        private void SetImageAvailableNew()
        {
            DataSet SQL_MyDataSet_Detail_Information = (DataSet)ViewState["DM_MDocumnet_Upload"];

            DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/UploadDesing"));
            FileInfo[] args = dinfo.GetFiles();
            string FolderPath, varVirtualPath;
            DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerDesignDocuments_Upload);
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
                string varFilePath = Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/UploadDesing");

                for (int j = 0; j < args.Length; j++)
                {
                    varFileName = args[j].Name;
                    varFileLength = args[j].Length;
                    varFileNameWithoutExtension = varFileName.Substring(0, varFileName.LastIndexOf('.'));
                    varFileType = varFileName.Substring(varFileName.LastIndexOf('.') + 1);

                    DataRow dr_NewRow = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    byte[] varImageArray = new byte[varFileLength];

                    string vardatasetFileName1 = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].AsEnumerable().Where(r => r.Field<string>("FileName").ToUpper() == varFileName.ToString().ToUpper() && r.Field<string>("FileType").ToUpper() == varFileType.ToString().ToUpper()));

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
                ViewState["DM_MDocumnet_Upload"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void txtImpressionNo_TextChanged(object sender, EventArgs e)
        {
            //DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataSet Ds = new BL_Common.Form_Common_Method().Get_PP_TJobEntry_TM(Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID),
                objLogin_Information.LoginUserID, txtImpressionNo.Text.Trim(), 3);

            if (Ds != null && Ds.Tables[0].Rows.Count != 0)
            {
                if (Ds.Tables[0].Rows[0]["Error"].ToString() != "")
                {
                    ajxmngr.Alert(Ds.Tables[0].Rows[0]["Error"].ToString());
                    txtImpressionNo.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                    return;
                }

                txtImpressionNo.Text = Ds.Tables[0].Rows[0]["TransactionNumber"].ToString();
                hdfImpressionNo.Value = Ds.Tables[0].Rows[0]["ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Ds.Tables[0].Rows[0]["ID"].ToString();
                hdfImpressinReferenceID.Value = Ds.Tables[0].Rows[0]["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Ds.Tables[0].Rows[0]["ReferenceID"].ToString();
                hdfCaseEntryID.Value = Ds.Tables[0].Rows[0]["CaseEntryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Ds.Tables[0].Rows[0]["CaseEntryID"].ToString();
                hdfCaseEntryNo.Value = Ds.Tables[0].Rows[0]["CaseEntryNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Ds.Tables[0].Rows[0]["CaseEntryNo"].ToString();
                hdfCaseEntryDate.Value = Ds.Tables[0].Rows[0]["CaseEntryDate"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Ds.Tables[0].Rows[0]["CaseEntryDate"].ToString();
            }

            if (hdfImpressionNo.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnUploadFiles);
            }
            else
            {
                txtImpressionNo.Text = "";
                hdfImpressionNo.Value = "";
                hdfImpressinReferenceID.Value = "";
                hdfCaseEntryID.Value = "0";
                hdfCaseEntryNo.Value = "0";
                hdfCaseEntryDate.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnImpressionNo_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtImpressionNo_TextChanged(sender, e);
        }
    }
}
