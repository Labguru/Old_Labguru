using Ionic.Zip;
using Microsoft.Azure;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.Aligners
{
    public partial class pg_SA_TCaseHistory : System.Web.UI.Page
    {
        WS_DentaSoft.WS_Aligners objWS_Aligners;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                objWS_Aligners = new WS_DentaSoft.WS_Aligners();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_Aligners.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SA_TCaseHistory, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);


                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    ViewState["Doctor"] = "";
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdGLDetail);
                    ViewState["CaseHistory"] = SQL_MyDataSet_Detail_Information;
                    grdGLDetail.DataSource = SQL_MyDataSet_Detail_Information;
                    grdGLDetail.DataBind();

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCaseAction, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Tjobentry_Casestatus, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Aligners, BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry, txtPatientEntryCode, txtPatientEntryCode.ID, imgPatientEntry.ID, "", 0, "");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);

                    if (Convert.ToBoolean(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Authorize]["Hasprivilege"]) == false)
                    {
                        Contact.Attributes.Add("style", "display:none");
                        Contact1.Attributes.Add("style", "display:none");
                        //Contact2.Attributes.Add("style", "display:none");
                        Contact3.Attributes.Add("style", "display:none");
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                }
                finally
                {
                    objWS_Aligners = null;
                }
            }
        }

        protected void SearchDetails()
        {
            if (txtPatientEntryCode.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                return;
            }
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            objWS_Aligners = new WS_DentaSoft.WS_Aligners();
            SQL_MyDataSet_Detail_Information = objWS_Aligners.Get_Patient_CaseHistory(txtPatientEntryCode.Text.Trim());
            ViewState["CaseHistory"] = SQL_MyDataSet_Detail_Information;

            if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
            {
                ajxmngr.Alert("No Record(s) Found !!!");
            }
            if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
            {
                ViewState["Doctor"] = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Doctor"].ToString();
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StepID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StepID"].ToString()) == 2)
                    {
                        txtUpperBalanceUnits.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UpperBalUnit"].ToString();
                        txtLowerBalanceUnits.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LowerBalUnit"].ToString();
                    }
                }
            }
            grdGLDetail.DataSource = SQL_MyDataSet_Detail_Information;
            grdGLDetail.DataBind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SA_TCaseHistory));
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry:
                                        {
                                            if (varSearchComponent[2].ToString() == txtPatientEntryCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPatientEntryID);
                                                varControlArrayList.Add(hdfPatientReferenceID);
                                                varControlArrayList.Add(txtPatientEntryCode);
                                                varControlArrayList.Add(txtPatient);
                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(hdfBranchID);
                                                varControlArrayList.Add(hdfDoctorID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(cmbCaseAction);


                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                if (hdfPatientEntryID.Value != "")
                                                {
                                                    hdfReferenceCustomerID.Value = hdfCustomerID.Value;

                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdGLDetail);
                                                    SearchDetails();
                                                    lnkbtnScanDocument.Enabled = true;
                                                    img1.Enabled = true;

                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbVirtualStep, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SA_VirtualStep, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(hdfPatientEntryID.Value == "" ? "0" : hdfPatientEntryID.Value),
                                                        Convert.ToInt32(hdfPatientReferenceID.Value == "" ? "0" : hdfPatientReferenceID.Value), 3);

                                                    if (cmbVirtualStep.Items.Count != 0)
                                                    {
                                                        int Count = cmbVirtualStep.Items.Count;
                                                        cmbVirtualStep.SelectedValue = cmbVirtualStep.Items[Count - 1].Value;
                                                        cmbVirtualStep_SelectedIndexChanged(null, null);
                                                    }
                                                }
                                                else
                                                {
                                                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                                                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdGLDetail);
                                                    ViewState["CaseHistory"] = SQL_MyDataSet_Detail_Information;
                                                    grdGLDetail.DataSource = SQL_MyDataSet_Detail_Information;
                                                    grdGLDetail.DataBind();
                                                    lnkbtnScanDocument.Enabled = false;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                                                }
                                            }
                                        }
                                        break;
                                }
                            }
                        }
                    }
                    break;
            }
        }

        protected void grdGLDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdGLDetail.DataSource = (ViewState["CaseHistory"] as DataSet).Tables[0];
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        private void Clear_Page_Control()
        {
            try
            {

                txtPatientEntryCode.Text = "";
                hdfPatientEntryID.Value = "";
                hdfPatientReferenceID.Value = "";
                txtPatientEntryCode.Text = "";
                txtPatient.Text = "";
                cmbCaseAction.SelectedValue = "0";
                hdfCustomerID.Value = "";
                hdfReferenceCustomerID.Value = "";
                hdfDoctorID.Value = "";
                hdfBranchID.Value = "";
                txtUpperBalanceUnits.Text = "";
                txtLowerBalanceUnits.Text = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                (ViewState["CaseHistory"] as DataSet).Tables[0].Rows.Clear();
                grdGLDetail.DataSource = (ViewState["CaseHistory"] as DataSet);
                grdGLDetail.DataBind();
                cmbVirtualStep.Items.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
            }
            catch (Exception ex)
            {

                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {

            }
        }

        protected void imgPatientEntry_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPatientEntryCode_TextChanged(sender, e);
        }

        protected void txtPatientEntryCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr,
                (short)BL_Common.Common.Enum_SoftwareComponent.Aligners, (short)BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry, txtPatientEntryCode.Text.Trim(),
                false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPatientEntryCode.ID, out My_DataRow, 0, objLogin_Information.LoginReferenceID, txtPatientEntryCode.Text.Trim(),
                objLogin_Information.NullDate, 1, objLogin_Information.LoginOrganizationUnitID);


            hdfPatientEntryID.Value = My_DataRow["ID"].ToString();
            hdfPatientReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            txtPatientEntryCode.Text = My_DataRow["TransactionNumber"].ToString();
            txtPatient.Text = My_DataRow["Patient"].ToString();
            hdfCustomerID.Value = My_DataRow["CustomerID"].ToString();
            hdfReferenceCustomerID.Value = My_DataRow["CustomerID"].ToString();

            hdfDoctorID.Value = My_DataRow["DoctorID"].ToString();
            hdfBranchID.Value = My_DataRow["BranchID"].ToString();

            cmbCaseAction.SelectedValue = My_DataRow["CaseAction"].ToString();
            hdfReferenceCustomerID.Value = hdfCustomerID.Value;

            ViewState["ImageButtonClicked"] = false;


            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdGLDetail);
                SearchDetails();
                lnkbtnScanDocument.Enabled = true;
                img1.Enabled = true;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbVirtualStep, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SA_VirtualStep, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(hdfPatientEntryID.Value == "" ? "0" : hdfPatientEntryID.Value),
                        Convert.ToInt32(hdfPatientReferenceID.Value == "" ? "0" : hdfPatientReferenceID.Value), 3);

                if (cmbVirtualStep.Items.Count != 0)
                {
                    int Count = cmbVirtualStep.Items.Count;
                    cmbVirtualStep.SelectedValue = cmbVirtualStep.Items[Count - 1].Value;
                    cmbVirtualStep_SelectedIndexChanged(null, null);
                }
            }
            else
            {
                (ViewState["CaseHistory"] as DataSet).Tables[0].Rows.Clear();
                grdGLDetail.DataSource = (ViewState["CaseHistory"] as DataSet);
                grdGLDetail.DataBind();
                lnkbtnScanDocument.Enabled = false;
                cmbVirtualStep.Items.Clear();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
            }
        }

        protected void lnkbtnScanDocument_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //lnkbtnCustomerTransfer.Enabled = BL_Common.Form_Common_Method.Check_For_Security((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_CustomerTransfer, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted);
            string downloadImagepath = @"C:\MyImages";
            DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.Patient_Entry_Images);
            if (dsServerPath != null)
            {

                try
                {
                    SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().SearchDocumentFiles(txtPatientEntryCode.Text, (int)BL_Common.Common.Enum_FolderID.Patient_Entry_Images);
                    ViewState["Patient_Entry_Files_DataSet"] = SQL_MyDataSet_Detail_Information;
                    if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                    {
                        string AzurePath = "";
                        DataSet dsServerPath1 = new BL_Common.Form_Common_Method().SelectServerFolderPath();

                        if (dsServerPath1 != null)
                        {
                            AzurePath = dsServerPath1.Tables[0].Rows[0]["AzurePath"].ToString();
                        }
                        using (ZipFile zip = new ZipFile())
                        {
                            zip.AlternateEncodingUsage = ZipOption.AsNecessary;
                            //zip.AddDirectoryByName("Files");
                            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                            {
                                //string filePath = (row.FindControl("lblFilePath") as Label).Text;
                                string CompleteFilePath = (ViewState["Patient_Entry_Files_DataSet"] as DataSet).Tables[0].Rows[i]["CompleteFilePath"].ToString();
                                if (!CompleteFilePath.Contains(AzurePath))
                                {

                                    FileInfo myfile = new FileInfo(CompleteFilePath);
                                    if (myfile.Exists)
                                    {
                                        zip.AddFile(CompleteFilePath, "Files").FileName = txtPatientEntryCode.Text + "_" + (i + 1).ToString() + "." + (ViewState["Patient_Entry_Files_DataSet"] as DataSet).Tables[0].Rows[i]["FileType"].ToString();
                                    }
                                }
                                else if (new BL_Common.AzureStorage().downloadFile_New(CompleteFilePath))
                                {
                                    
                                        string file = System.IO.Path.GetFileName(CompleteFilePath);
                                        string finalFileName = string.Empty;
                                        finalFileName = System.IO.Path.Combine(downloadImagepath, file);
                                        zip.AddFile(finalFileName, "Files").FileName = txtPatientEntryCode.Text + "_" + (i + 1).ToString() + "." + (ViewState["Patient_Entry_Files_DataSet"] as DataSet).Tables[0].Rows[i]["FileType"].ToString();
                                     
                                }
                            }
                            //DownloadFileFromAzure(ContainerName,PhysicalPath);
                            if (zip.Count > 0)
                            {
                                Response.Clear();
                                Response.BufferOutput = false;
                                string zipName = txtPatientEntryCode.Text.Trim() + ".zip";
                                Response.ContentType = "application/zip";
                                Response.AddHeader("content-disposition", "attachment; filename=" + zipName);
                                zip.Save(Response.OutputStream);

                                DirectoryInfo dinfo = new DirectoryInfo(downloadImagepath);
                                FileInfo[] args = dinfo.GetFiles();

                                for (int j = 0; j < args.Length; j++)
                                {
                                    args[j].Delete();
                                }
                                Response.End();

                                ajxmngr.Alert("Files Downloaded Successfully");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                            }
                        }
                    }
                    else
                    {
                        ajxmngr.Alert("Files not Found .. !");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdGLDetail);
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
            }
        }

        //private bool downloadFile(string url)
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

        public void DownloadFileFromAzure(string containerName, string PhysicalPath)
        {
            string storageConnection = CloudConfigurationManager.GetSetting("StorageConnectionString");
            CloudStorageAccount cloudStorageAccount = CloudStorageAccount.Parse(storageConnection);
            CloudBlobClient blobClient = cloudStorageAccount.CreateCloudBlobClient();
            CloudBlobContainer cloudBlobContainer = blobClient.GetContainerReference(containerName);
            CloudBlockBlob blockBlob = cloudBlobContainer.GetBlockBlobReference(PhysicalPath);
            MemoryStream memStream = new MemoryStream();
            blockBlob.DownloadToStream(memStream);
            HttpContext.Current.Response.ContentType = blockBlob.Properties.ContentType.ToString();
            HttpContext.Current.Response.AddHeader("Content-Disposition", "Attachment; filename=" + blockBlob.ToString());
            HttpContext.Current.Response.AddHeader("Content-Length", blockBlob.Properties.Length.ToString());
            HttpContext.Current.Response.BinaryWrite(memStream.ToArray());
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.Close();
        }

        protected void lnkbtnProgress_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField JobEntryID = (HiddenField)item.FindControl("JobEntryID");
            HiddenField ReferenceID = (HiddenField)item.FindControl("ReferenceID");
            HiddenField lnkbtnImpNo = (HiddenField)item.FindControl("JobEntryNumber");

            try
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1_pro", "Open_JobProgressDetail(" + JobEntryID.Value + ", " + ReferenceID.Value + ",3036 ,'" + lnkbtnImpNo.Value.Replace("*", "") + "');", true);

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
            }
        }

        protected void lnkbtnCode_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            
            try
            {
                bool status = BL_Common.Form_Common_Method.Check_For_Security((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_View_Screen);
                if (status)
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_UpdateDueDate('" + imgbtnview.Text.Replace("*", "") + "');", true);
                    imgbtnview.ForeColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Enum_Hyperlink_Visited);
                }
                else
                {
                    ajxmngr.Alert("No Rights to access the Page.");
                }
                
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
            }
        }

        protected void img1_Click(object sender, EventArgs e)
        {
            if (txtPatientEntryCode.Text == "")
            {
                ajxmngr.Alert("Please provide Patient ID .");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                return;
            }

            lblDoctorOffice.Text = "Doctor : " + ViewState["Doctor"].ToString();

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator,
                   BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                   BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info,
                   1, Convert.ToInt32(hdfBranchID.Value), 0, false, true, false, true);
            ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator,
                   BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                   BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info,
                   1, Convert.ToInt32(hdfBranchID.Value), 0, false, true, false, true);
            ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
            Search_Detail_Information_For_ClassInformation();
            tltpDataOffice.Show();
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_For_ClassInformation()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Info_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataSet_Info_Information = BL_Common.Common_Admin_ClassDetailInformation.Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0,
                Convert.ToInt32(hdfBranchID.Value), 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info));
                grdContactInformation.DataSource = SQL_MyDataSet_Info_Information.Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                grdContactInformation.DataBind();

                grdAddressInformation.DataSource = SQL_MyDataSet_Info_Information.Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                grdAddressInformation.DataBind();

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "display", "DisplayPrintButtons();", true);

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Info_Information = null;
            }
            return returnVal;
        }

        protected void lnkbtnUpdate_Click(object sender, EventArgs e)
        {
            int varError_Number = 0;
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                int varPatientEntryID = Convert.ToInt32(hdfPatientEntryID.Value == "" ? "0" : hdfPatientEntryID.Value);
                int varPatientReferenceID = Convert.ToInt32(hdfPatientReferenceID.Value == "" ? "0" : hdfPatientReferenceID.Value);


                objWS_Aligners = new WS_DentaSoft.WS_Aligners();
                varError_Number = objWS_Aligners.Update_Case_Review(varPatientEntryID, varPatientReferenceID, Convert.ToInt32(cmbCaseAction.SelectedValue == "" ? "0" : cmbCaseAction.SelectedValue), 1);
                if (varError_Number == 0)
                {
                    ajxmngr.Alert("Record Updated Successfully...");
                }
            }
            catch (Exception aa)
            {
                ajxmngr.Alert(aa.Message);
            }
        }

        protected void cmbVirtualStep_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            DataSet varDataSet = new DataSet();
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            if (Convert.ToInt32(cmbVirtualStep.SelectedValue == "" ? "0" : cmbVirtualStep.SelectedValue) != 0)
            {
                varDataSet = objWS_ProductionPlanning.Search_Other_Information_VirtualSetup(Convert.ToInt32(cmbVirtualStep.SelectedValue == "" ? "0" : cmbVirtualStep.SelectedValue), cmbVirtualStep.Text, Convert.ToInt32(hdfPatientEntryID.Value == "" ? "0" : hdfPatientEntryID.Value), Convert.ToInt32(hdfPatientReferenceID.Value == "" ? "0" : hdfPatientReferenceID.Value));
                ViewState["VirtualSetup"] = varDataSet;

                if (varDataSet != null && varDataSet.Tables[0].Rows.Count != 0)
                {
                    txtUpperBalanceUnits.Text = varDataSet.Tables[0].Rows[0]["BalUpperAligner"].ToString();
                    txtLowerBalanceUnits.Text = varDataSet.Tables[0].Rows[0]["BalLowerAligner"].ToString();
                }
            }
        }
    }
}