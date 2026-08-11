using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Collections;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.IO;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;
using Ionic.Zip;

namespace DentaSoft.LinkForms
{
    public partial class pg_mm_TGoodsReceipt_Inspection : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TComments = 0;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;

        // int pvarDataSet_RowCounter;
        const byte pconstDataSet_Table_PP_TJobEntry_AppliedCoupons = 0;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {

                    

                    //*** Screen wise changes for softwaresubcomponent
                    ViewState["SoftwareSubcomponentID"] = Request.QueryString["SoftwareSubcomponentID"];
                    ViewState["GoodsReceiptID"] = Request.QueryString["GoodsReceiptID"];
                    ViewState["ReferenceID"] = Request.QueryString["ReferenceID"];
                    ViewState["ItemID"] = Request.QueryString["ItemID"];
                    ViewState["GoodsReceiptDatailID"] = Request.QueryString["GoodsReceiptDatailID"];
                    ViewState["Item"] = Request.QueryString["Item"];
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Set_Edit_grdInspectionDetails"] = false;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdInspectionDetails);

                    lblScreenInformation.Text = "SPECIFIC REQUIREMENT : " + ViewState["Item"].ToString();

                    ViewState["Inspection_Dataset_MySQLDataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Inspection_Dataset_MySQLDataSet_org"] = (ViewState["Inspection_Dataset_MySQLDataSet"] as DataSet).Copy();
                    grdInspectionDetails.DataSource = ViewState["Inspection_Dataset_MySQLDataSet"];
                    grdInspectionDetails.DataBind();
                    btnUpdatelotnumber_Click(null, null);
                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments, hlnkHelp);
                    // Set_Operation_Button();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {

                }
            }
        }

        //Search_Component
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        #region Update Lot Number...
        protected void grdInspectionDetails_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_grdInspectionDetails"]) == true)
            {
                for (int i = 0; i < grdInspectionDetails.Items.Count; i++)
                {
                    grdInspectionDetails.Items[i].Edit = true;
                }
                ViewState["Set_Edit_grdInspectionDetails"] = false;
                grdInspectionDetails.Rebind();
            }
        }

        protected void grdInspectionDetails_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInspectionDetails, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);
        }

        protected void grdInspectionDetails_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInspectionDetails.DataSource = (ViewState["Inspection_Dataset_MySQLDataSet"] as DataSet).Tables[0];
            }
        }

        protected void btnUpdatelotnumber_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["Set_Edit_grdInspectionDetails"] = true;
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet Dataset_MySQL_DataSet = new DataSet();
                Dataset_MySQL_DataSet = objWS_MaterialManagement.Get_InspectionDeatil(Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToInt32(ViewState["GoodsReceiptDatailID"]));

                if (Dataset_MySQL_DataSet != null && Dataset_MySQL_DataSet.Tables[0].Rows.Count != 0)
                {
                    for (int i = 0; i < Dataset_MySQL_DataSet.Tables[0].Rows.Count; i++)
                    {
                        if (Dataset_MySQL_DataSet.Tables[0].Rows[i]["Comment"].ToString() != "")
                        {
                            txtRemark.Text = Dataset_MySQL_DataSet.Tables[0].Rows[i]["Comment"].ToString();
                        }
                    }
                }
                grdInspectionDetails.DataSource = Dataset_MySQL_DataSet;
                grdInspectionDetails.DataBind();
                ViewState["Inspection_Dataset_MySQLDataSet"] = Dataset_MySQL_DataSet;
                if (Dataset_MySQL_DataSet.Tables[0].Rows.Count > 0)
                {

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInspectionDetails);
                }
                else
                {
                    ajxmngr.Alert("Nothing to display.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnUpdatelotNumberdetail);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
            }
        }

        protected void btnUpdatelotNumberdetail_Click(object sender, EventArgs e)
        {
            try
            {
                int varReturn = 0;
                if ((Update_Into_Detail_DataSet_LotNumber() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    varReturn = objWS_MaterialManagement.Save_InspectionDeatil_Information(Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToInt32(ViewState["GoodsReceiptDatailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["GoodsReceiptDatailID"]), txtRemark.Text, (ViewState["Inspection_Dataset_MySQLDataSet"] as DataSet));
                    if (varReturn == 0)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnUpdatelotNumberdetail);
                        ajxmngr.Alert("Information update successfuly.");
                        btnUpdatelotnumber_Click(null, null);
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_LotNumber()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (ViewState["Inspection_Dataset_MySQLDataSet"] as DataSet);
                for (int i = 0; i < grdInspectionDetails.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["YesNo"] = (grdInspectionDetails.Items[i]["YesNo"].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"] = (grdInspectionDetails.Items[i]["Remark"].Controls[0] as TextBox).Text;
                }
                ViewState["Inspection_Dataset_MySQLDataSet"] = SQL_MyDataSet_Detail_Information;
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
        #endregion

        protected void lnkbtnView_Click(object sender, EventArgs e)
        {
            //ScriptManager scriptManager = ScriptManager.GetCurrent(this.Page);
            //scriptManager.RegisterPostBackControl(this.lnkbtnView_Click);
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            string varFileType = "", strLength, strName;

            byte[] varImage = null;
            varImage = ((ViewState["Inspection_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileContent"] as byte[]);
            string varFilePath = ((ViewState["Inspection_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["CompleteFilePath"].ToString());
            varFileType = (ViewState["Inspection_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileType"].ToString().ToUpper();
            strLength = (ViewState["Inspection_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileSize"].ToString();
            strName = (ViewState["Inspection_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileName"].ToString().ToUpper();
            //(varFilePath != null) || (varFilePath != "")
            if (!string.IsNullOrEmpty(varFilePath))
            {
                string filepath = (ViewState["Inspection_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["PhysicalFilePath"].ToString();
                string filename = (ViewState["Inspection_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileName"].ToString() + "." + (ViewState["Inspection_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows[item.ItemIndex]["FileType"].ToString();
                string ImageFile = filepath + filename;


                varFileType = filename.Substring(filename.LastIndexOf('.') + 1);
                viewPage(ImageFile, varFileType, filename);
                //Response.Flush();
                //HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            else
            {
                ajxmngr.Alert("File not be Uploaded.");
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

                    Response.Flush();
                    HttpContext.Current.ApplicationInstance.CompleteRequest();

                    //Response.ContentType = "application/pdf";
                    //Response.AppendHeader("Content-Disposition", "attachment; filename=" + filename + "");
                    //Response.TransmitFile(FilePath);
                    //Response.End();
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

    }
}
