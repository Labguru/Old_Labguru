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
using System.Net;

namespace DentaSoft.General
{
    public partial class pg_General_TUploadScannedImage : System.Web.UI.Page
    {
        WS_DentaSoft.WS_General objWS_General;
        const byte pconstDataSet_Table_General_TUploadScannedImage = 0;
        const string pconst_grdScanDocumentInformation_ScanImage = "ScanImage";
        const string pconst_grdScanDocumentInformation_ScanImageNew = "ScanImageNew";
        const string pconst_grdScanDocumentInformation_ImageName = "ImageName";
        const string pconst_grdScanDocumentInformation_ImageFile = "ImageFile";
        const string pconst_grdScanDocumentInformation_FileName = "FileName";
        const string pconst_grdScanDocumentInformation_ImageAvailable = "ImageAvailable";

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
            try
            {
                SQL_MyScreenInitialInformation_DataSet = (DataSet)Session["General_TUploadScannedImage_Screen_Initial_Information_Session"];

                //*** Screen wise changes
                rqfvScanDocument.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();

                //$$$ If code generation setting is automatic.

            }
            catch
            {
                DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
                Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

                lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString();
                Sql_MyCommonErrorMessage_DataSet = null;
            }
            finally
            {
                SQL_MyScreenInitialInformation_DataSet = null;
            }
        }

        #endregion

        //#region Update_Into_DataSet

        //protected bool Update_Into_Detail_DataSet()
        //{
        //    bool varReturnVal = true;
        //    int varRowIndex;
        //    DataSet Sql_MyDataSet = new DataSet();
        //    try
        //    {
        //        Sql_MyDataSet = (DataSet)Session["General_MScanClassDetailInformation"];

        //        if (Convert.ToInt32(Request.QueryString["RowIndex"]) == -1)
        //        {
        //            varRowIndex = Sql_MyDataSet.Tables[0].Rows.Count - 1;
        //        }
        //        else
        //        {
        //            varRowIndex = Convert.ToInt32(Request.QueryString["RowIndex"]);
        //        }

        //            Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][pconst_grdScanDocumentInformation_ScanImage] = Session["ScanImage"];
        //            if (Session["ScanImage"] != null)
        //            {
        //                Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][pconst_grdScanDocumentInformation_ImageAvailable] = true;
        //                Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][pconst_grdScanDocumentInformation_ImageName] = rbiScanDocument.SavedImageName;

        //            }
        //            else
        //            {
        //                Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][pconst_grdScanDocumentInformation_ImageAvailable] = false;
        //                Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][pconst_grdScanDocumentInformation_ImageName] = "";
        //            }

        //        Session["General_MScanClassDetailInformation"] = Sql_MyDataSet;
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
        //        varReturnVal = false;
        //    }
        //    finally
        //    {
        //        Sql_MyDataSet = null;
        //    }

        //    return varReturnVal;
        //}

        //#endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["General_TUploadScannedImage_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["General_TUploadScannedImage_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], true, false, pnlOperationButton, false);

            }
            catch
            {
                DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
                Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

                lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString();

                Sql_MyCommonErrorMessage_DataSet = null;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            Session["ScanImage"] = null;
            // NOT GETTING REFRESHED IN AJAX SO BETTER WAY TO HIDE IT..
            //rbiScanDocument.DataValue = byteArr;
            //rbiScanDocument.DataBind();

            rbiScanDocument.Visible = false;
            Session["ImageName"] = null;


        }
        #endregion

        //protected void btnPrint_Click(object sender, EventArgs e)
        //{
        //    Session["ctrl"] = rbiScanDocument;
        //    ClientScript.RegisterStartupScript(this.GetType(), "onclick", "<script language=javascript>window.open('/General/Print.aspx','PrintMe','height=500px,width=400px,scrollbars=1');</script>");
        //}

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_General = new WS_DentaSoft.WS_General();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                DataSet Sql_MyDataSet = new DataSet();
                DataTable Sql_MyDataTable = new DataTable();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_General.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Admin_TUploadScannedImage, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["General_TUploadScannedImage_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.Admin_TUploadScannedImage, hlnkHelp);
                    Set_Operation_Button();
                    Set_Validator_Error_Message();

                    int varRowIndex;
                    short varModuleSoftwareSubComponent;

                    varRowIndex = Convert.ToInt32(Request.QueryString["RowIndex"]);
                    varModuleSoftwareSubComponent = Convert.ToInt16(Request.QueryString["ModuleSoftwareSubComponent"]);

                    if (varModuleSoftwareSubComponent == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MScanClassDetailInformation))
                    {
                        Sql_MyDataSet = (DataSet)Session["General_MScanClassDetailInformation"];
                    }                    

                    // commented as download template will contain other files as well so we r showing it on that page itself ....
                    //if(varModuleSoftwareSubComponent == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation))
                    //{
                    //    Sql_MyDataSet = (DataSet)Session["PP_MDownloadInformation_Detail"];
                    //}

                    if (varRowIndex == -1) // when we add new record row index will be -1
                    {
                        //WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                        //objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        //byte[] imgSearch;

                        if (varModuleSoftwareSubComponent == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation))
                        {
                            rbiScanDocument.Visible = false;
                        }
                        else if (varModuleSoftwareSubComponent == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing))
                        {
                            //imgSearch = objWS_ProductionPlanning.GetImage(Convert.ToInt16(Request.QueryString["ModuleSoftwareSubComponent"]), Convert.ToInt32(Request.QueryString["ModuleID"]), Convert.ToInt32(Request.QueryString["ModuleReferenceID"]));
                            //rbiScanDocument.DataValue = imgSearch;
                            rbiScanDocument.DataValue = Session["ScanImage"] as byte[];
                            fuBtnpath.Visible = false;
                            lblPath.Visible = false;
                            btnClear.Visible = false;
                            btnSave.Visible = false;
                            btnViewImage.Visible = false;
                            lblSectionHeaderMessage.Visible = false;
                        }
                        else
                        {
                            rbiScanDocument.DataValue = Session["ScanImage"] as byte[];
                        }

                        btnSave.Enabled = false;
                        btnClear.Enabled = false;
                    }
                    else
                    {
                        if (varModuleSoftwareSubComponent == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing))
                        {
                            Sql_MyDataSet = (DataSet)Session["PP_TReceiveJobForProcessing_Detail_DataSet"];
                            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                            //byte[] imgSearch;

                            //int varModuleID;
                            //short varSoftwaresubcomponentID;
                            //int varModuleReferenceID;


                            //varModuleID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[varRowIndex]["JobReceivedForProcessingDetailID"]);
                            //varSoftwaresubcomponentID = Convert.ToInt16(Sql_MyDataSet.Tables[0].Rows[varRowIndex]["RefDocSoftwareSubComponentID"]);
                            //varModuleReferenceID = Convert.ToInt16(Sql_MyDataSet.Tables[0].Rows[varRowIndex]["RefDocReferenceID"]);

                            //imgSearch = objWS_ProductionPlanning.GetImage(Convert.ToInt16(Request.QueryString["ModuleSoftwareSubComponent"]), Convert.ToInt32(Request.QueryString["ModuleID"]), Convert.ToInt32(Request.QueryString["ModuleReferenceID"]));



                            if (Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][pconst_grdScanDocumentInformation_ImageFile] != DBNull.Value)
                            {
                                rbiScanDocument.DataValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][pconst_grdScanDocumentInformation_ImageFile]) as byte[];
                                Session["ScanImage"] = rbiScanDocument.DataValue;
                                Session["ImageName"] = (Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][pconst_grdScanDocumentInformation_FileName]);
                            }
                            else
                            {
                                rbiScanDocument.DataValue = Session["ScanImage"] as byte[];
                            }

                            fuBtnpath.Visible = false;
                            lblPath.Visible = false;
                            btnClear.Visible = false;
                            btnSave.Visible = false;
                            btnViewImage.Visible = false;
                            lblSectionHeaderMessage.Visible = false;
                        }
                        else if (varModuleSoftwareSubComponent == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MRxUploader))
                        {
                            Sql_MyDataSet = (DataSet)Session["PP_MUploadScanDocumentDetail_DataSet"];
                            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                            string varScanImage = Request.QueryString["Image"].ToString();
                            if (Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][varScanImage] != DBNull.Value)
                            {

                                rbiScanDocument.DataValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][varScanImage]) as byte[];
                                Session["ScanImage"] = rbiScanDocument.DataValue;
                                Session["ImageName"] = (Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][pconst_grdScanDocumentInformation_ImageName]);
                            }
                            else
                            {
                                rbiScanDocument.DataValue = Session["ScanImage"] as byte[];
                            }

                            fuBtnpath.Visible = false;
                            lblPath.Visible = false;
                            btnClear.Visible = false;
                            btnSave.Visible = false;
                            btnViewImage.Visible = false;
                            lblSectionHeaderMessage.Visible = false;

                        }
                        else if (varModuleSoftwareSubComponent == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing))
                        {
                            Sql_MyDataSet = (DataSet)Session["PP_TJobIssueForProcessing_Detail"];
                            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                            //byte[] imgSearch;

                            //int varModuleID;
                            //short varSoftwaresubcomponentID;
                            //int varModuleReferenceID;

                            //varModuleID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[varRowIndex]["JobIssueForProcessingDetailID"]);
                            //varSoftwaresubcomponentID = varModuleSoftwareSubComponent;
                            //varModuleReferenceID = Convert.ToInt16(Sql_MyDataSet.Tables[0].Rows[varRowIndex]["ReferenceID"]);

                            //imgSearch = objWS_ProductionPlanning.GetImage(varSoftwaresubcomponentID, varModuleID, varModuleReferenceID);

                            //if (imgSearch is byte[])
                            //{
                            //    rbiScanDocument.DataValue = imgSearch;
                            //    rbiScanDocument.DataBind();
                            //}
                            //else
                            //{
                            //    rbiScanDocument.DataValue = null;
                            //    rbiScanDocument.DataBind();
                            //}
                            ////fuBtnpath.Visible = false;
                            ////lblPath.Visible = false;
                            //btnClear.Visible = false;
                            ////btnSave.Visible = false;
                            ////btnViewImage.Visible = false;
                            ////lblSectionHeaderMessage.Visible = false;

                            if (Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][pconst_grdScanDocumentInformation_ImageFile] != DBNull.Value)
                            {
                                rbiScanDocument.DataValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][pconst_grdScanDocumentInformation_ImageFile]) as byte[];
                                Session["ScanImage"] = rbiScanDocument.DataValue;
                                Session["ImageName"] = (Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][pconst_grdScanDocumentInformation_FileName]);
                                btnClear.Enabled = true;
                            }
                            else
                            {
                                rbiScanDocument.DataValue = Session["ScanImage"] as byte[];
                                btnClear.Enabled = false;
                            }

                        }
                        else if (varModuleSoftwareSubComponent == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation))
                        {
                            rbiScanDocument.Visible = false;
                            btnSave.Enabled = false;
                            btnClear.Enabled = false;
                            fuBtnpath.Focus();
                        }

                        else if (varModuleSoftwareSubComponent == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                        {
                            rbiScanDocument.DataValue = Session["ScanImage"] as byte[];
                            fuBtnpath.Focus();
                            btnClear.Visible = false;
                        }

                        else if (varModuleSoftwareSubComponent == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                        {
                            rbiScanDocument.DataValue = Session["ScanImage"] as byte[];
                            //rbiScanDocument.Visible = false;
                            //btnSave.Enabled = false;
                            //btnClear.Enabled = false;
                            fuBtnpath.Focus();
                            btnClear.Visible = false;
                        }
                        else if (varModuleSoftwareSubComponent == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                        {
                            rbiScanDocument.DataValue = Session["ScanImage"] as byte[];
                            fuBtnpath.Focus();
                            btnClear.Visible = false;
                        }
                        else if (varModuleSoftwareSubComponent == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                        {
                            rbiScanDocument.DataValue = Session["ScanImage"] as byte[];
                            fuBtnpath.Focus();
                            btnClear.Visible = false;
                        }
                        else if (varModuleSoftwareSubComponent == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry))
                        {
                            //Sql_MyDataSet = (DataSet)Session["PP_TReceiveJobForProcessing_Detail_DataSet"];
                            // WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                            //objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                            WS_DentaSoft.WS_TicketManagement objWS_TicketManagement;
                            objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                            byte[] imgSearch;
                            DataSet SQL_ReportDataSet = new DataSet();
                            //imgSearch = objWS_ProductionPlanning.PP_MSearchScanDocumentDetail_Get_Image(Convert.ToInt32(Request.QueryString["RowIndex"].ToString()), Convert.ToInt16(Request.QueryString["ModuleSoftwareSubComponent"].ToString()),Request.QueryString["DBCode"].ToString());
                            if (Request.QueryString["Path"] == null || Convert.ToString(Request.QueryString["Path"]) == "")
                            {
                                SQL_ReportDataSet = objWS_TicketManagement.Show_PP_JobEntry_RX(Session, Page, Request.QueryString["DBCode"].ToString(), objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginOrganizationUnitID, "");
                                if (SQL_ReportDataSet != null && SQL_ReportDataSet.Tables.Count > 0 && SQL_ReportDataSet.Tables[0].Rows.Count > 0)
                                {
                                    imgRx.Src = SQL_ReportDataSet.Tables[0].Rows[0]["ImageFilePath"].ToString();
                                    imgSearch = new BL_Common.AzureStorage().GetBytesFromFilePath(SQL_ReportDataSet.Tables[0].Rows[0]["ImageFilePath"].ToString());
                                }
                                else
                                {
                                    imgSearch = null;
                                }

                            }
                            else
                            {
                                imgSearch = new BL_Common.AzureStorage().GetBytesFromFilePath(Request.QueryString["Path"].ToString());
                                imgRx.Src = Request.QueryString["Path"].ToString();
                            }
                            if (imgSearch is byte[])
                            {
                                rbiScanDocument.DataValue = imgSearch;
                                rbiScanDocument.DataBind();
                            }
                            else
                            {
                                rbiScanDocument.DataValue = null;
                                rbiScanDocument.DataBind();
                            }
                            lblScreenInformation.Focus();
                            //if (Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][pconst_grdScanDocumentInformation_ImageFile] != DBNull.Value)
                            //{
                            //    rbiScanDocument.DataValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][pconst_grdScanDocumentInformation_ImageFile]) as byte[];
                            //    Session["ScanImage"] = rbiScanDocument.DataValue;
                            //    Session["ImageName"] = (Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][pconst_grdScanDocumentInformation_FileName]);
                            //}
                            //else
                            //{
                            //    rbiScanDocument.DataValue = Session["ScanImage"] as byte[];
                            //}

                            fuBtnpath.Visible = false;
                            lblPath.Visible = false;
                            btnClear.Visible = false;
                            btnSave.Visible = false;
                            btnViewImage.Visible = false;
                            lblSectionHeaderMessage.Visible = false;

                            if (imgSearch == null)
                            {
                                ajxmngr.Alert((Session["General_TUploadScannedImage_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                            }
                        }
                        else if (varModuleSoftwareSubComponent == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TExploreJobs))
                        {
                            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                            byte[] imgSearch;

                            string varDBCode = BL_Common.Form_Common_Method.Get_FinYearCode(Convert.ToInt32(Request.QueryString["RowIndex"].ToString()), Convert.ToInt32(Request.QueryString["ModuleReferenceID"].ToString()), 0, objLogin_Information.LoginFinancialYearID);

                            imgSearch = objWS_ProductionPlanning.PP_TexploreJobs_Get_RX_Image(Convert.ToInt32(Request.QueryString["RowIndex"].ToString()), Convert.ToInt32(Request.QueryString["ModuleReferenceID"].ToString()), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), varDBCode);
                            if (imgSearch is byte[])
                            {
                                rbiScanDocument.DataValue = imgSearch;
                                rbiScanDocument.DataBind();
                            }
                            else
                            {
                                rbiScanDocument.DataValue = null;
                                rbiScanDocument.DataBind();
                            }
                            lblScreenInformation.Focus();
                            fuBtnpath.Visible = false;
                            lblPath.Visible = false;
                            btnClear.Visible = false;
                            btnSave.Visible = false;
                            btnViewImage.Visible = false;
                            lblSectionHeaderMessage.Visible = false;

                            if (imgSearch == null)
                            {
                                ajxmngr.Alert((Session["General_TUploadScannedImage_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                            }
                        }
                        else if (varModuleSoftwareSubComponent == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketAnalyzer))
                        {

                            WS_DentaSoft.WS_TicketManagement objWS_TicketManagement;
                            objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                            byte[] imgSearch;
                            DataSet SQL_ReportDataSet = new DataSet();
                            if (Request.QueryString["Path"] == null)
                            {
                                SQL_ReportDataSet = objWS_TicketManagement.Show_PP_JobEntry_RX(Session, Page, Request.QueryString["ImpNo"].ToString(), objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginOrganizationUnitID, "");
                                if (SQL_ReportDataSet != null && SQL_ReportDataSet.Tables.Count > 0 && SQL_ReportDataSet.Tables[0].Rows.Count > 0)
                                {
                                    imgRx.Src = SQL_ReportDataSet.Tables[0].Rows[0]["ImageFilePath"].ToString();
                                    imgSearch = new BL_Common.AzureStorage().GetBytesFromFilePath(SQL_ReportDataSet.Tables[0].Rows[0]["ImageFilePath"].ToString());
                                }
                                else
                                    imgSearch = null;
                            }
                            else
                            {
                                imgRx.Src = Request.QueryString["Path"].ToString();
                                imgSearch = new BL_Common.AzureStorage().GetBytesFromFilePath(Request.QueryString["Path"].ToString());
                            }
                            if (imgSearch is byte[])
                            {
                                rbiScanDocument.DataValue = imgSearch;
                                rbiScanDocument.DataBind();
                            }
                            else
                            {
                                rbiScanDocument.DataValue = null;
                                rbiScanDocument.DataBind();
                            }
                            lblScreenInformation.Focus();
                            lblScreenInformation.Focus();
                            fuBtnpath.Visible = false;
                            lblPath.Visible = false;
                            btnClear.Visible = false;
                            btnSave.Visible = false;
                            btnViewImage.Visible = false;
                            lblSectionHeaderMessage.Visible = false;
                        }
                        else
                        {
                            if (Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][pconst_grdScanDocumentInformation_ImageAvailable]) == true)
                            {
                                rbiScanDocument.DataValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][pconst_grdScanDocumentInformation_ScanImage]) as byte[];
                                Session["ScanImage"] = rbiScanDocument.DataValue;
                                if (varModuleSoftwareSubComponent == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation))
                                {
                                    Session["ImageName"] = (Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][pconst_grdScanDocumentInformation_FileName]);
                                }
                                else
                                {
                                    Session["ImageName"] = (Sql_MyDataSet.Tables[pconstDataSet_Table_General_TUploadScannedImage].Rows[varRowIndex][pconst_grdScanDocumentInformation_ImageName]);
                                }
                                btnClear.Enabled = true;
                            }
                            else
                            {
                                rbiScanDocument.DataValue = Session["ScanImage"] as byte[];
                                btnClear.Enabled = false;
                            }
                        }
                    }
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClose);

                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_General = null;
                }
            }
        }

        //private byte[] GetBytesFromImage(string Path)
        //{
        //    byte[] photo = null;
        //    //string path = HttpContext.Current.Server.MapPath("~/image/noimage.jpg");
        //    try
        //    {
        //        FileInfo myfile = new FileInfo(Path);
        //        if (myfile.Exists)
        //        {
        //            photo = File.ReadAllBytes(Path);
        //        }
        //        else
        //        {
        //            string ActualPath = ViewState["ActualPath"].ToString();
        //            string AzurePath = ViewState["AzurePath"].ToString();
        //            string ContainerName = ViewState["ContainerName"].ToString();

        //            string PhysicalPath = Path.Replace(ActualPath, AzurePath + ContainerName + "/");

        //            using (var webClient = new WebClient())
        //            {
        //                photo = webClient.DownloadData(PhysicalPath);
        //            }

        //        }
        //    }
        //    catch (Exception)
        //    {
        //    }
        //    return photo;
        //}


        protected void fuBtnpath_DataBinding(object sender, EventArgs e)
        {
            if (fuBtnpath.HasFile == true)
            {
                if (Convert.ToInt16(Request.QueryString["ModuleSoftwareSubComponent"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation))
                {
                    Session["ImageName"] = fuBtnpath.FileName;
                    Session["ScanImage"] = fuBtnpath.FileBytes;
                }
                else
                {

                    rbiScanDocument.DataValue = fuBtnpath.FileBytes;
                    rbiScanDocument.SavedImageName = fuBtnpath.FileName;
                    rbiScanDocument.AlternateText = fuBtnpath.FileName;

                    // two separate sessions are created coz when putting these two in the same session was not working due to the data type of scan image....

                    Session["ImageName"] = fuBtnpath.FileName;
                    Session["ScanImage"] = rbiScanDocument.DataValue;
                    rbiScanDocument.DataBind();
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "CloseWindow", "javascript:SendAndClose();", true);

                btnSave.Enabled = true;
                btnClear.Enabled = true;
                //ajxmngr.Alert((Session["General_TUploadScannedImage_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());

            }
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();

            if (Page.IsValid)
            {
                if (rbiScanDocument.SavedImageName != "")
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                }
                else
                {
                    ajxmngr.Alert((Session["General_TUploadScannedImage_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt16(Request.QueryString["ModuleSoftwareSubComponent"]) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation))
            {
                Clear_Page_Control();
                Set_Operation_Button();
                //btnSave.Enabled = false;
            }
            else
            {
                ajxmngr.Alert((Session["General_TUploadScannedImage_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
            }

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_TUploadScannedImage);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
            }
        }
    }
}
