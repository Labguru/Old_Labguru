using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Telerik.Web.UI;
using System.Collections;
using Ionic.Zip;
using System.IO;
using System.Net;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_DM_MDocument : System.Web.UI.Page
    {
        #region Varibles_Declaration


        //*** Changes required if module is different
        WS_DentaSoft.WS_Admin objWS_Admin;

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varDocumnetCategoryID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varDocumnetCategoryID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdRightsInformation.DataSource = (Session["DM_MDocumnet"] as DataSet).Copy();
                    grdRightsInformation.DataBind();
                    ViewState["Edit_GridRow"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varDocumnetCategoryID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdRightsInformation);
                    Session["DM_MDocumnet"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["DM_MDocumnet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {

                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                    SQL_MyDataSet_Detail_Information = objWS_Admin.Search_Documnet_SubCategory(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.DM_DocumentSubCategory), 0,
                        Convert.ToInt32(rdtrvwModules.SelectedValue));


                    Session["DM_MDocumnet"] = SQL_MyDataSet_Detail_Information;
                    Session["DM_MDocumnet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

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

        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet(string varSelectedInterface)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["DM_MDocumnet"];


                Session["DM_MDocumnet"] = SQL_MyDataSet_Detail_Information;
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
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
            return returnVal;
        }

        #endregion


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                try
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Admin.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.DM_Document, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Admin_MRolePrivilege_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["CurrentNode"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    //BL_Common.Form_Common_Method.Combo_Fill(Session, rdtrvwModules, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_LabTechnicianPerformance_Report, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_LabTechnicianPerformance_Report), objLogin_Information.LoginRoleID, 0);
                    BL_Common.Form_Common_Method.Fill_TreeView(Session, rdtrvwModules, BL_Common.Common.Enum_SoftwareSubComponent.DM_DocumentCategory, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.DM_Document), objLogin_Information.LoginRoleID, 0);
                    Set_Grid_Value_From_DataSet(0, true);


                    ViewState["Edit_GridRow"] = true;
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });


            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
        }

        protected void grdRightsInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdRightsInformation.DataSource = (Session["DM_MDocumnet"] as DataSet).Tables[ViewState["CurrentNode"].ToString()];
        }
        //New Added Code
        protected void grdRightsInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Edit_GridRow"] == true)
            {
                for (int i = 0; i < grdRightsInformation.Items.Count; i++)
                {
                    grdRightsInformation.Items[i].Edit = true;
                }

                grdRightsInformation.Rebind();
                Set_Module_Privilege();
                ViewState["Edit_GridRow"] = false;
            }
        }
        protected void grdRightsInformation_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {
        }

        private void Set_Module_Privilege()
        {
            try
            {
                for (int i = 0; i < grdRightsInformation.Items.Count; i++)
                {
                    foreach (GridColumn dtColumns in grdRightsInformation.Columns)
                    {
                        if (grdRightsInformation.Items[i][dtColumns.UniqueName].Controls[0] is TextBox)
                        {
                            if ((grdRightsInformation.Items[i][dtColumns.UniqueName].Controls[0] as TextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                            {
                                string str = dtColumns.UniqueName.Substring(dtColumns.UniqueName.IndexOf("_") + 1, ((dtColumns.UniqueName.Length) - (dtColumns.UniqueName.IndexOf("_") + 1)));
                                (grdRightsInformation.Items[i][str].FindControl(str) as CheckBox).Enabled = false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void grdRightsInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
            }
        }


        protected void NodeClick_Click(object sender, RadTreeNodeEventArgs e)
        {


            if ((Update_Into_Detail_DataSet(ViewState["CurrentNode"].ToString()) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
            {
                RadTreeNodeCollection nextNode = e.Node.Nodes;
                ViewState["CurrentNode"] = e.Node.Value;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(e.Node.Value), false);
            }
        }

        protected void lnkbtnUpload_Click(object sender, EventArgs e)
        {
            ViewState["DocumentSubCategory"] = "";

            LinkButton lnkbtnviewJobDetail = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)lnkbtnviewJobDetail.NamingContainer;
            GridEditableItem varGridEditableItem = (sender as LinkButton).NamingContainer as GridEditableItem;
            int varDocumnetSubCategoryID = 0;
            varDocumnetSubCategoryID = Convert.ToInt32((item["DocumnetSubCategoryID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["DocumnetSubCategoryID"].Controls[0] as RadNumericTextBox).Text);

            string varDocumentCategory = rdtrvwModules.SelectedNode.Text.Trim();
            string varDocumentSubCategory = Convert.ToString((item["Description"].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["Description"].Controls[0] as TextBox).Text);

            lnkbtnviewJobDetail.ForeColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Enum_Hyperlink_Visited);
            Page page = HttpContext.Current.CurrentHandler as Page;
            int varDocumnetCategoryID = Convert.ToInt32(rdtrvwModules.SelectedValue);
            if (varDocumnetSubCategoryID != 0)
                ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_Document_UploadPage('" + varDocumnetSubCategoryID + "','" + varDocumnetCategoryID + "','" + varDocumentCategory + "','" + varDocumentSubCategory + "')", true);
        }
        protected void lnkbtnDownload_Click(object sender, EventArgs e)
        {
            LinkButton lnkbtnviewJobDetail = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)lnkbtnviewJobDetail.NamingContainer;
            GridEditableItem varGridEditableItem = (sender as LinkButton).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            string AzurePath = "";
            DataSet dsServerPath = new BL_Common.Form_Common_Method().SelectServerFolderPath();

            if (dsServerPath != null)
            {
                AzurePath = dsServerPath.Tables[0].Rows[0]["AzurePath"].ToString();
            }

            int varDocumnetSubCategoryID = 0;
            varDocumnetSubCategoryID = Convert.ToInt32((item["DocumnetSubCategoryID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["DocumnetSubCategoryID"].Controls[0] as RadNumericTextBox).Text);

            string varDocumentSubCategory = Convert.ToString((item["Description"].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["Description"].Controls[0] as TextBox).Text);
            DataTable dt = null;
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            SQL_MyDataSet_Detail_Information = objWS_Admin.Search_Documnet_SubCategoryDetail(
              Convert.ToInt32(varDocumnetSubCategoryID),
              Convert.ToInt32(rdtrvwModules.SelectedValue), 0, 0);
            dt = SQL_MyDataSet_Detail_Information.Tables[0];
            string downloadImagepath = @"C:\MyImages";
            if (dt.Rows.Count != 0)
            {
                if (dt.Rows.Count > 1)
                {
                    using (ZipFile zip = new ZipFile())
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            string path = dt.Rows[i]["ImageFile"].ToString();
                            string FileName = dt.Rows[i]["FileName"].ToString();
                            string FileType = dt.Rows[i]["FileType"].ToString();
                            if (!path.Contains(AzurePath))
                            {

                                System.IO.FileInfo file = new System.IO.FileInfo(path);
                                if (file.Exists)
                                {
                                    zip.AddFile(path, "files");

                                }
                            }
                            else if (new BL_Common.AzureStorage().downloadFile_New(path))
                            {

                                string file = System.IO.Path.GetFileName(path);
                                string finalFileName = string.Empty;
                                finalFileName = System.IO.Path.Combine(downloadImagepath, file);
                                zip.AddFile(finalFileName, "Files").FileName = FileName + "." + FileType;

                            }
                        }
                        if (zip.Count() > 0)
                        {
                            Response.Clear();
                            Response.AddHeader("Content-Disposition", "attachment; filename=" + varDocumentSubCategory.Trim() + ".zip");
                            Response.ContentType = "application/zip";
                            zip.Save(Response.OutputStream);

                            DirectoryInfo dinfo = new DirectoryInfo(downloadImagepath);
                            FileInfo[] args = dinfo.GetFiles();

                            for (int j = 0; j < args.Length; j++)
                            {
                                args[j].Delete();
                            }
                            Response.End();
                        }
                        else
                        {
                            ajxmngr.Alert("No File Found to Download");
                        }
                    }
                }
                else
                {
                    string path = dt.Rows[0]["ImageFile"].ToString();
                    string FileName = dt.Rows[0]["FileName"].ToString();
                    string FileType = dt.Rows[0]["FileType"].ToString();

                    if (!path.Contains(AzurePath))
                    {
                        FileInfo fi = new FileInfo(path);
                        if (fi.Exists)
                        {
                            long varSize = fi.Length;

                            HttpContext.Current.Response.ClearContent();
                            HttpContext.Current.Response.ContentType = MimeType(Path.GetExtension(path));
                            HttpContext.Current.Response.AddHeader("Content-Disposition", string.Format("attachment; filename = {0}", System.IO.Path.GetFileName(path)));
                            HttpContext.Current.Response.AddHeader("Content-Length", varSize.ToString("F0"));
                            HttpContext.Current.Response.TransmitFile(path);
                            Response.End();
                        }
                        else
                        {
                            ajxmngr.Alert("No File Found to Download");
                        }
                    }
                    else if (new BL_Common.AzureStorage().downloadFile_New(path))
                    {
                        using (ZipFile zip = new ZipFile())
                        {
                            
                                string file = System.IO.Path.GetFileName(path);
                                string finalFileName = string.Empty;
                                finalFileName = System.IO.Path.Combine(downloadImagepath, file);
                                zip.AddFile(finalFileName, "Files").FileName = FileName + "." + FileType;

                                Response.ContentType = "application/zip";
                                Response.AddHeader("content-disposition", "attachment; filename=" + string.Concat(System.IO.Path.GetFileNameWithoutExtension(finalFileName) + ".zip"));
                                zip.Save(Response.OutputStream);
                                Response.End();
                            }

                        DirectoryInfo dinfo = new DirectoryInfo(downloadImagepath);
                        FileInfo[] args = dinfo.GetFiles();

                        for (int j = 0; j < args.Length; j++)
                        {
                            args[j].Delete();
                        }
                    }
                }
            }
            else
            {
                ajxmngr.Alert("No File Found to Download.");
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

        //        DirectoryInfo dinfo = new DirectoryInfo(downloadImagepath);
        //        FileInfo[] args = dinfo.GetFiles();

        //        for (int j = 0; j < args.Length; j++)
        //        {
        //            args[j].Delete();
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        downloadresult = false;
        //    }
        //    return downloadresult;
        //}

        public static string MimeType(string Extension)
        {
            string mime = "application/octetstream";
            if (string.IsNullOrEmpty(Extension))
                return mime;
            string ext = Extension.ToLower();
            Microsoft.Win32.RegistryKey rk = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey(ext);
            if (rk != null && rk.GetValue("Content Type") != null)
                mime = rk.GetValue("Content Type").ToString();
            return mime;
        }
    }
}
