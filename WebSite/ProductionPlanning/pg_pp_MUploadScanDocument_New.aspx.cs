using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;
using System.Collections;
using System.IO;
using System.Threading;
using Microsoft.WindowsAzure.Storage.Blob;
using Microsoft.WindowsAzure.Storage;
//using Microsoft.WindowsAzure.Storage;
//using Microsoft.WindowsAzure.Storage.Blob;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MUploadScanDocument_New : System.Web.UI.Page
    {
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        const string pconst_grdScanDocumentInformation_Select = "Select";
        const string pconst_grdScanDocumentInformation_ScanImage = "ScanImage";
        const string pconst_grdScanDocumentInformation_ScanImageNew = "ScanImageNew";
        const string pconst_grdScanDocumentInformation_ImageAvailable = "ImageAvailable";
        const string pconst_grdScanDocumentInformation_ImageAvailableNew = "ImageAvailableNew";
        const string pconst_grdScanDocumentInformation_ImageNameNew = "ImageNameNew";
        const string pconst_grdScanDocumentInformation_View = "View";
        const string pconst_grdScanDocumentInformation_FileTypeID = "FileTypeID";

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator,
                BL_Common.Common.Enum_SoftwareSubComponent.PP_MScanDocumentSetting,
                BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                BL_Common.Common.Enum_Auto_admin_infotype.Document,
                objLogin_Information.LoginLanguageID,
                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                false, true, false, true);
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["PP_MUploadScanDocument_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege],
                    (Session["PP_MUploadScanDocument_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem],
                    (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                    (bool)ViewState["ScreenInEditMode"],
                    false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString();

            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varScanDocumentSettingID, bool varGetDetailInfo, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true && Convert.ToInt32(ViewState["ScanDocumentSettingID"]) == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdScanDocumentInformation);
                    Session["PP_MUploadScanDocumentDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_MUploadScanDocumentDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MUploadScanDocument_Search_Detail_Information(

                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                        Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate),
                        Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate),


                        txtImpressionNo.Text,
                        (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("lblDescription") as Label).Text
                        );

                    foreach (DataRow drow in SQL_MyDataSet_Detail_Information.Tables[0].Rows)
                    {
                        if (drow["ImageFile"].ToString() != "")
                        {
                            string path = Convert.ToString(drow["ImageFile"]);
                            byte[] byteImage = new BL_Common.AzureStorage().GetBytesFromFilePath(path);
                            drow["ScanImage"] = byteImage;
                            drow["ScanImageNew"] = byteImage;
                        }
                    }

                    Session["PP_MUploadScanDocumentDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_MUploadScanDocumentDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                    ViewState["Set_Edit_Delete_Column"] = true;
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

        //private byte[] GetBytesFromImage(string Path)
        //{
        //    byte[] photo = { 1, 2, 3 }; ;
        //    //string path = HttpContext.Current.Server.MapPath("~/image/noimage.jpg");
        //    FileInfo myfile = new FileInfo(Path);
        //    if (myfile.Exists)
        //    {
        //        photo = File.ReadAllBytes(Path);
        //        return photo;
        //    }
        //    return photo;
        //}

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varScanDocumentSettingID, bool varGetDetailInfo, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varScanDocumentSettingID, varGetDetailInfo, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdScanDocumentInformation.Rebind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());

            }
        }

        #endregion

        //Search_Component
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgOU.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MRxUploader, hlnkHelp);

        }

        protected void cmbDocument_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (grdScanDocumentInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session["PP_MUploadScanDocument_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_DocumentType"] = true;
                return;
            }

            if (cmbDocument.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                hdfDocumentClassID.Value = cmbDocument.SelectedValue;
                txtDocumentClass.Text = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("lblDescription") as Label).Text;
                // cmbFolderSelection.SelectedItem.Text = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("lblPath") as Label).Text;
                ViewState["ScanDocumentSettingID"] = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("lblScanDocumentSettingID") as Label).Text;
            }
            else
            {
                hdfDocumentClassID.Value = "";
                txtDocumentClass.Text = "";
                //  cmbFolderSelection.SelectedItem.Text = "";
                ViewState["ScanDocumentSettingID"] = 0;
            }

            ViewState["DocumentType"] = cmbDocument.SelectedValue;

        }

        #region FOlder_Browser_RelatedCode

        // private static string driveLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        //private DirectoryInfo folder;

        private string fixPath(RadTreeNode node)
        {
            string sRet = "";
            try
            {
                sRet = node.FullPath;
                int index = sRet.IndexOf("\\");

                if (index >= 0)
                {
                    sRet = node.FullPath.Remove(index, 1);
                }

            }
            catch
            {

            }
            return sRet;
        }

        private void getSubDirs(RadTreeNode parent)
        {
            DirectoryInfo directory;
            try
            {
                // if we have not scanned this folder before
                if (parent.Nodes.Count == 0)
                {
                    directory = new DirectoryInfo(parent.FullPath);
                    foreach (DirectoryInfo dir in directory.GetDirectories())
                    {
                        RadTreeNode newNode = new RadTreeNode(dir.Name);
                        parent.Nodes.Add(newNode);
                    }
                }

                foreach (RadTreeNode node in parent.Nodes)
                {
                    // if we have not scanned this node before.
                    if (node.Nodes.Count == 0)
                    {
                        // get the folder information for the specified path.
                        directory = new DirectoryInfo(node.FullPath);
                        // check this folder for any possible sub-folders
                        string[] varAttribute = directory.Attributes.ToString().Split(',');
                        if (varAttribute[0] == FileAttributes.Directory.ToString())
                        {
                            foreach (DirectoryInfo dir in directory.GetDirectories())
                            {
                                // make a new TreeNode and add it to the treeView.
                                RadTreeNode newNode = new RadTreeNode(dir.Name);
                                node.Nodes.Add(newNode);
                            }
                        }
                    }
                }
            }
            catch
            {

            }
        }


        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //for Page Load Warning Message
                    //string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();
                    //if (LiveUrl != "")
                    //{
                    //    HyperLiveUrl.Text = LiveUrl;
                    //    HyperLiveUrl.NavigateUrl = LiveUrl;
                    //    tltpPageLoadMessage.Show();
                    //}

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MRxUploader, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["PP_MUploadScanDocument_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    Set_Validator_Error_Message();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ScanDocumentSettingID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ConfirmationPostBack_DocumentType"] = false;
                    Set_Operation_Button();
                    SetLoginOrganizationUnitDetail();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ScanDocumentSettingID"]), false, true);
                    string varDBCode = BL_Common.Form_Common_Method.Get_FinYearCode(0, 0, 1, objLogin_Information.LoginFinancialYearID);
                    ViewState["DBCode"] = varDBCode;
                    cmbDocument.Focus();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["Set_Edit_Delete_Column"] = true;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    //   FlashUpload1.Visible = true;


                    Session["PageNameForUploadFiles"] = "pg_pp_MUploadScanDocument_New";
                    Session["PageID"] = (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MRxUploader;

                    //string jscript = "function UploadComplete(){" + ClientScript.GetPostBackEventReference(LinkButton1, "") + "};";
                    //Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "FileCompleteUpload", jscript, true);
                }
                catch (Exception ex)
                {
                    lblMessage.Text = ex.Message;
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }

            // allows the javascript function to do a postback and call the onClick method 
            // associated with the linkButton LinkButton1. 
            // string jscript = "function UploadComplete(){" + ClientScript.GetPostBackEventReference(LinkButton1, "") + "};";
            //   Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "FileCompleteUpload", jscript, true);
        }

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvOrganizationUnit.ErrorMessage = (Session["PP_MUploadScanDocument_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDocumentClass.ErrorMessage = (Session["PP_MUploadScanDocument_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvFolderSelection.ErrorMessage = (Session["PP_MUploadScanDocument_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvFromDate.ErrorMessage = (Session["PP_MUploadScanDocument_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvToDate.ErrorMessage = (Session["PP_MUploadScanDocument_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblFromDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpFromDate.SelectedDate), objLogin_Information.NullDate, -1, objLogin_Information.NullDate, objLogin_Information.NullDate) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                return;
            }
            if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblToDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpToDate.SelectedDate), objLogin_Information.NullDate, -1, objLogin_Information.NullDate, objLogin_Information.NullDate) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpToDate);
                return;
            }
            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ScanDocumentSettingID"]), true, false);
        }

        private void SetLoginOrganizationUnitDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgOU.Enabled = false;
                if (hdfOrganizationUnitID.Value != "")
                {
                    ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                    Fill_Combo();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDocument);
                }
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgOU.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow);//, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, "", txtCustomerCode.Text.Trim());
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomer.Text = My_DataRow["Description"].ToString();
            ViewState["CustomerID"] = My_DataRow["ID"].ToString();
            if (hdfCustomerID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            ViewState["ImageButtonClicked"] = false;


        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            if (grdScanDocumentInformation.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session["PP_MUploadScanDocument_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OrganizationUnit"] = true;
                return;
            }

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationUnitID.Value != "")
            {
                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                Fill_Combo();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDocument);
            }
            else
            {
                cmbDocument.Items.Clear();
                hdfDocumentClassID.Value = "";
                txtDocumentClass.Text = "";
                //cmbFolderSelection.SelectedItem.Text = "";
                ViewState["ScanDocumentSettingID"] = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void imgCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnOrgUnit_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MRxUploader);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OrganizationUnit"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                (Session["PP_MUploadScanDocumentDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                                grdScanDocumentInformation.DataSource = (Session["PP_MUploadScanDocumentDetail_DataSet"] as DataSet);
                                grdScanDocumentInformation.DataBind();
                                txtOrganizationUnitCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtOrganizationUnitCode.Text = ViewState["OrganizationUnitCode"].ToString();
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbDocument.ID.ToString(), false);
                            ViewState["ConfirmationPostBack_OrganizationUnit"] = false;
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_DocumentType"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                (Session["PP_MUploadScanDocumentDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                                grdScanDocumentInformation.DataSource = (Session["PP_MUploadScanDocumentDetail_DataSet"] as DataSet);
                                grdScanDocumentInformation.DataBind();
                                cmbDocument_SelectedIndexChanged(sender, e);
                            }
                            else
                            {
                                cmbDocument.SelectedValue = ViewState["DocumentType"].ToString();
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbDocument.ID.ToString(), false);
                            ViewState["ConfirmationPostBack_DocumentType"] = false;
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent.Length > 2)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        }
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomer);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfCustomerID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }

                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                                Fill_Combo();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDocument);
                                            }
                                            else
                                            {
                                                cmbDocument.Items.Clear();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;

                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }
        }

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                ViewState["ScanDocumentSettingID"] = 0;
                txtDocumentClass.Text = "";
                cmbDocument.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                dtpFromDate.SelectedDate = null;
                dtpToDate.SelectedDate = null;
                //cmbFolderSelection.SelectedItem.Text = "";
                //*** Screen wise changes
                ViewState["Set_Edit_Delete_Column"] = true;

                SetLoginOrganizationUnitDetail();

                (Session["PP_MUploadScanDocumentDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                grdScanDocumentInformation.DataSource = (Session["PP_MUploadScanDocumentDetail_DataSet"] as DataSet);
                grdScanDocumentInformation.DataBind();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_MScanDocumentSetting_DataAdapter"] = null;
                Session["PP_MScanDocumentSetting_DataSet"] = null;

                Set_Operation_Button();



                txtCustomer.Text = "";
                txtCustomerCode.Text = "";
                hdfCustomerID.Value = "";
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        //private void SetImageAvailable()
        // {
        //     DataSet SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MUploadScanDocumentDetail_DataSet"];

        //     DirectoryInfo varDirectoryInfo = new DirectoryInfo(cmbFolderSelection.SelectedItem.Text.Trim());
        //     bool varDirectoryExists = varDirectoryInfo.Exists;

        //     if (varDirectoryExists)
        //     {
        //         string varDirectoryFileName;
        //         string varDatasetFileName;
        //         int COunt = 0;
        //         bool varImageAvailable = false;
        //         int varDirectoryFilesCount = varDirectoryInfo.GetFiles().Count();

        //         if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
        //         {
        //             for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
        //             {
        //                 varDatasetFileName = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ImageName"].ToString();
        //                 for (int j = 0; j < varDirectoryFilesCount; j++)
        //                 {
        //                     varDirectoryFileName = varDirectoryInfo.GetFiles().ElementAt(j).Name;

        //                     if (varDatasetFileName == varDirectoryFileName)
        //                     {
        //                         COunt++;
        //                         BinaryReader binReader = new BinaryReader(File.Open(varDirectoryInfo.GetFiles().ElementAt(j).FullName, FileMode.Open));
        //                         FileInfo varFileInfo = new FileInfo(varDirectoryInfo.GetFiles().ElementAt(j).FullName);

        //                         int varLength = Convert.ToInt32(varFileInfo.Length);
        //                         byte[] varImageArray = new byte[varLength];
        //                         int varResult = binReader.Read(varImageArray, 0, varLength);

        //                         //rbi1.DataValue = varImageArray;
        //                         //rbi1.DataBind();

        //                         SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdScanDocumentInformation_ScanImageNew] = varImageArray;
        //                         SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdScanDocumentInformation_ImageAvailableNew] = true;
        //                         SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdScanDocumentInformation_ImageNameNew] = varDirectoryFileName;

        //                         binReader.Close();
        //                         varImageAvailable = true;

        //                     }
        //                     #region Not Worked code
        //                     //            //Session["Image"] = varDirectoryInfo.GetFiles().ElementAt(j);
        //                     //            //fuFileLocation.FileName = varDirectoryInfo.GetFiles().ElementAt(j).Name;

        //                     //System.Web.UI.HtmlControls.HtmlInputFile FindFile;
        //                     //  string strFileUrl = fuFileLocation.ResolveClientUrl(fuFileLocation.FileName);
        //                     //string strFileUrl = filetest1.Configuration.ViewPaths[0].ToString();

        //                     //            //byte[] Image = varDirectoryInfo.GetFiles().GetValue(j) as byte[];
        //                     //            //rbi1.DataValue = Image;
        //                     //            //Image = null;
        //                     //            //RadEditor1.ImageManager.UploadPaths = varDirectoryInfo.GetFiles().ElementAt(j).;

        //                     //            // fuFileLocation.FileBytes = Image;

        //                     //            //ArrayList hif = new ArrayList();
        //                     //            //hif.Add(varDirectoryFileName);
        //                     //            //FindFile.PostedFile.SaveAs(
        //                     #endregion
        //                 }
        //                 if (varImageAvailable == false)
        //                 {
        //                     SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdScanDocumentInformation_ImageAvailableNew] = false;
        //                 }
        //             }

        //             Session["PP_MUploadScanDocumentDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
        //             //DataRow[] SqlMyDataRow_Available_Images;
        //             //SqlMyDataRow_Available_Images = SQL_MyDataSet_Detail_Information.Tables[0].Select("ImageAvailable =" + true);
        //             //Session["PP_MUploadScanDocument_Available_Images"] = SqlMyDataRow_Available_Images;

        //             //DataRow[] SqlMyDataRow_Not_Available_Images;
        //             //SqlMyDataRow_Not_Available_Images = SQL_MyDataSet_Detail_Information.Tables[0].Select("ImageAvailable =" + false);
        //             //Session["PP_MUploadScanDocument_Not_Available_Images"] = SqlMyDataRow_Not_Available_Images;
        //         }
        //     }
        // }

        private void SetImageAvailable(CuteWebUI.UploaderEventArgs[] args)
        {
            DataSet SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MUploadScanDocumentDetail_DataSet"];
            if (grdScanDocumentInformation.Items.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                return;
            }
            if (args.Length == 0)
            {
                ajxmngr.Alert((Session["PP_MUploadScanDocument_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                return;
            }

            DataRow[] dr;
            if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
            {
                string varFileName;
                string varFileNameWithoutExtension;
                int varFileLength;
                for (int j = 0; j < args.Length; j++)
                {
                    varFileName = args[j].FileName.ToUpper();
                    varFileLength = args[j].FileSize;
                    varFileNameWithoutExtension = varFileName.Substring(0, varFileName.LastIndexOf('.')).ToUpper();
                    dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ImageName='" + varFileName + "'");
                    if (dr.Length > 0)
                    {
                        for (int i = 0; i < dr.Length; i++)
                        {
                            string varFilePath = args[j].GetTempFilePath();
                            BinaryReader binReader = new BinaryReader(File.Open(varFilePath, FileMode.Open));

                            byte[] varImageArray = new byte[varFileLength];
                            int varResult = binReader.Read(varImageArray, 0, varFileLength);

                            dr[i][pconst_grdScanDocumentInformation_ScanImageNew] = varImageArray;
                            dr[i][pconst_grdScanDocumentInformation_ImageAvailableNew] = true;
                            dr[i][pconst_grdScanDocumentInformation_ImageNameNew] = varFileName;
                            binReader.Close();
                        }


                    }
                    #region Not Worked code

                    #endregion
                }
                //if (varImageAvailable == false)
                //{
                //     dr[0][pconst_grdScanDocumentInformation_ImageAvailableNew] = false;
                //}
            }

            Session["PP_MUploadScanDocumentDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MUploadScanDocumentDetail_DataSet"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //$$ Check Grid For Sufficient Row
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(SQL_MyDataSet_Detail_Information.Tables[0], pconst_grdScanDocumentInformation_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdScanDocumentInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            objWS_General = new WS_DentaSoft.WS_General();
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    //if (objWS_General.Has_Available_Class_Attribute(Convert.ToInt32(cmbDocument.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocument.SelectedValue), Convert.ToInt32(ViewState["OrganizationUnitID"])) == true)
                    //{
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        string varInvalidFiles = "";
                        //int varFolderID = (int)BL_Common.Common.Enum_FolderID.RX;
                        int varFolderID = 0;
                        if (cmbDocument.SelectedValue == "4")
                        {
                            varFolderID = (int)BL_Common.Common.Enum_FolderID.RX;
                        }
                        else if (cmbDocument.SelectedValue == "7")
                        {
                            varFolderID = (int)BL_Common.Common.Enum_FolderID.Warranty_Card;
                        }
                        else if (cmbDocument.SelectedValue == "66")
                        {
                            varFolderID = (int)BL_Common.Common.Enum_FolderID.LABRX;
                        }
                        if (cmbDocument.Text != "")
                        {
                            string value = cmbDocument.Text.ToUpper();
                            BL_Common.Common.Enum_FolderID FolderID = (BL_Common.Common.Enum_FolderID)Enum.Parse(typeof(BL_Common.Common.Enum_FolderID), value);
                            varFolderID = (int)FolderID;
                        }
                        SaveFilesToServer(Session["PP_MUploadScanDocumentDetail_DataSet"] as DataSet, out varInvalidFiles, varFolderID);
                        string varError = "";
                        varError_Number = objWS_ProductionPlanning.PP_MUploadScanDocument_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.LoginLanguageID,
                            Convert.ToInt32(cmbDocument.SelectedValue),
                            objLogin_Information.LoginUserID, ViewState["DBCode"].ToString(),
                            Session["PP_MUploadScanDocumentDetail_DataSet"] as DataSet, out varError, varFolderID);
                        if (varError_Number == 0)
                        {
                            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ScanDocumentSettingID"]), true, false);
                            Clear_Page_Control();
                            lblMessage.Text = "Record Saved Successfully " + varInvalidFiles;
                        }
                        else
                        {
                            ajxmngr.Alert(varError);
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_General = null;
            }
        }

        private void SaveFilesToServer(DataSet AttachmentsDataSet, out string varInvalidFiles, int varFolderID)
        {
            //Get the Folder path
            varInvalidFiles = "";
            string FileName = "", FolderPath = "", FileType = "";
            try
            {
                DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath(varFolderID);
                if (dsServerPath != null)
                {
                    FolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["PhysicalFilePath"]);
                    string CurrentMonth = DateTime.Now.ToString("MMMM");
                    string CurrentYear = DateTime.Now.ToString("yyyy");

                    int DocumentslocationID = Convert.ToInt32(dsServerPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : dsServerPath.Tables[0].Rows[0]["Documents_location"]);

                    string ContainerName = Convert.ToString(dsServerPath.Tables[0].Rows[0]["ContainerName"]);
                    string AzureFolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["FolderPath"]);
                    AzureFolderPath = System.IO.Path.Combine(AzureFolderPath, CurrentYear, CurrentMonth);

                    string StorageConnectionString = Convert.ToString(dsServerPath.Tables[0].Rows[0]["StorageConnectionString"]);

                    FolderPath = FolderPath + CurrentYear + "/" + CurrentMonth + "/";

                    AttachmentsDataSet.Tables[0].Rows.Cast<DataRow>().ToList().ForEach(r => r.SetField("PhysicalFilePath", FolderPath));
                    Session["PP_MUploadScanDocumentDetail_DataSet"] = AttachmentsDataSet;
                    //Save files to server
                    foreach (DataRow drow in AttachmentsDataSet.Tables[0].Rows)
                    {
                        if (Convert.ToBoolean(drow["Select"]) == true)
                        {
                            try
                            {
                                FileType = Convert.ToString(drow["FileType"]).ToUpper();
                                FileName = Convert.ToString(drow[pconst_grdScanDocumentInformation_ImageNameNew]).Substring(0, drow[pconst_grdScanDocumentInformation_ImageNameNew].ToString().LastIndexOf('.')).ToUpper();
                                if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                                {
                                    if (!System.IO.Directory.Exists(FolderPath))
                                    {
                                        System.IO.Directory.CreateDirectory(FolderPath);
                                    }

                                    byte[] imageBytes = (byte[])drow[pconst_grdScanDocumentInformation_ScanImageNew];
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
                                                if (System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                                    System.IO.File.Delete(FolderPath + FileName + "." + FileType);
                                                img.Save(FolderPath + FileName + "." + FileType, format);
                                            }
                                            else
                                            {
                                                if (FileType.ToUpper().Equals("PDF"))
                                                {
                                                    if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                                        File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                                }
                                                if (FileType.ToUpper().Equals("DOC") || FileType.ToUpper().Equals("DOCX"))
                                                {
                                                    if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                                    {
                                                        byte[] wordContent = imageBytes;

                                                        var tmpFile = FolderPath + FileName + "." + FileType;
                                                        var tmpFileStream = File.OpenWrite(tmpFile);
                                                        tmpFileStream.Write(wordContent, 0, wordContent.Length);
                                                        tmpFileStream.Close();
                                                    }
                                                }
                                                if (FileType.ToUpper().Equals("XLS") || FileType.ToUpper().Equals("XLSX"))
                                                {
                                                    if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                                        File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                                }
                                            }
                                        }

                                    }
                                }
                                else
                                {
                                    try
                                    {
                                        #region Cloud storage code...
                                        CloudStorageAccount storageAccount = CloudStorageAccount.Parse(StorageConnectionString);
                                        CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
                                        CloudBlobContainer container = bc.GetContainerReference(System.IO.Path.Combine(ContainerName, AzureFolderPath));
                                        //container.CreateIfNotExists();

                                        string fullpath = Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/Rx/" + FileName + "." + FileType);
                                        string key = Path.GetFileName(fullpath);
                                        new BL_Common.AzureStorage().UploadBlob(container, key, fullpath);

                                        //Delte temp file 
                                        if (File.Exists(fullpath))
                                            File.Delete(fullpath);
                                        #endregion
                                    }
                                    catch (Exception ex)
                                    {
                                        ajxmngr.Alert(ex.Message);
                                        lblMessage.Text = ex.Message;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                drow["Select"] = false;
                                lblMessage.Text = ex.Message;
                                varInvalidFiles = varInvalidFiles + "," + ex.Message + "(" + FileName + ")";
                            }
                        }
                    }

                    DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/Rx"));
                    FileInfo[] args = dinfo.GetFiles();

                    for (int j = 0; j < args.Length; j++)
                    {
                        args[j].Delete();
                    }

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #region Update_Into_Detail_DataSet

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MUploadScanDocumentDetail_DataSet"];
                //  DataRow[] dr;
                //  dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ImageAvailableNew =" + true + " OR ImageAvailable =" + true);
                //  if (dr.Length > 0)
                // {
                for (int i = 0; i < grdScanDocumentInformation.Items.Count; i++)
                {
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdScanDocumentInformation_Select] = (grdScanDocumentInformation.Items[i][pconst_grdScanDocumentInformation_Select].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdScanDocumentInformation.PageSize * grdScanDocumentInformation.CurrentPageIndex) + i][pconst_grdScanDocumentInformation_Select] = (grdScanDocumentInformation.Items[i][pconst_grdScanDocumentInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked;

                    //   }
                }
                Session["PP_MUploadScanDocumentDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        protected void grdScanDocumentInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdScanDocumentInformation.DataSource = (Session["PP_MUploadScanDocumentDetail_DataSet"] as DataSet);
                grdScanDocumentInformation.VirtualItemCount = (Session["PP_MUploadScanDocumentDetail_DataSet"] as DataSet).Tables[0].Rows.Count;

            }
        }

        protected void grdScanDocumentInformation_PreRender(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                foreach (GridDataItem item in grdScanDocumentInformation.Items)
                    for (int i = 0; i <= 0; i++)
                    {
                        item.Edit = true;
                    }
                grdScanDocumentInformation.Rebind();
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdScanDocumentInformation_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            ViewState["Set_Edit_Delete_Column"] = true;
            Update_Into_Detail_DataSet();
            grdScanDocumentInformation.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdScanDocumentInformation);
        }

        protected void grdScanDocumentInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdScanDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            //BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdScanDocumentInformation, e);

            //if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            //{
            //GridEditableItem item = (GridEditableItem)e.Item;
            //Button btnOld = (Button)item[pconst_grdScanDocumentInformation_View].FindControl("btnViewOld");
            //Button btnNew = (Button)item[pconst_grdScanDocumentInformation_View].FindControl("btnViewNew");


            //if ((item[pconst_grdScanDocumentInformation_ImageAvailable].Controls[0] as CheckBox).Checked == true)
            //{
            //    (item["Select"].FindControl("chkSelectAll") as CheckBox).Enabled = true;
            //    btnOld.Attributes.Add("onclick", "Open_ImageDetailWindow(" + e.Item.ItemIndex + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MRxUploader) + ",'" + pconst_grdScanDocumentInformation_ScanImage + "')");
            //    btnOld.Enabled = true;
            //}
            //else
            //{
            //    btnOld.Enabled = false;
            //    (item["Select"].FindControl("chkSelectAll") as CheckBox).Enabled = false;
            //}
            //if ((item[pconst_grdScanDocumentInformation_ImageAvailableNew].Controls[0] as CheckBox).Checked == true)
            //{
            //    (item["Select"].FindControl("chkSelectAll") as CheckBox).Enabled = true;
            //    btnNew.Attributes.Add("onclick", "Open_ImageDetailWindow(" + e.Item.ItemIndex + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MRxUploader) + ",'" + pconst_grdScanDocumentInformation_ScanImageNew + "')");
            //}
            //else
            //{
            //    btnNew.Enabled = false;
            //    (item["Select"].FindControl("chkSelectAll") as CheckBox).Enabled = false;
            //}


            // }
        }

        #region Select All // Deselect All
        protected void grdScanDocumentInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }
        protected void grdScanDocumentInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                if (Session["PP_MUploadScanDocumentDetail_DataSet"] != null)
                {
                    foreach (DataRow row in (Session["PP_MUploadScanDocumentDetail_DataSet"] as DataSet).Tables[0].Select("ImageAvailableNew =" + true + " OR ImageAvailable =" + true))
                    {
                        row[pconst_grdScanDocumentInformation_Select] = true;
                    }

                }
                foreach (GridDataItem dataItem in grdScanDocumentInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
            }
            else
            {
                if (Session["PP_MUploadScanDocumentDetail_DataSet"] != null)
                {
                    foreach (DataRow row in (Session["PP_MUploadScanDocumentDetail_DataSet"] as DataSet).Tables[0].Select("ImageAvailableNew =" + true + " OR ImageAvailable =" + true))
                    {
                        row[pconst_grdScanDocumentInformation_Select] = false;
                    }
                }

                foreach (GridDataItem dataItem in grdScanDocumentInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }

        }
        #endregion

        protected void upAttachment_UploadCompleted(object sender, CuteWebUI.UploaderEventArgs[] args)
        {
            SetImageAvailable(args);
        }
        protected void upAttachment_AttachmentActionClicked(object sender, CuteWebUI.AttachmentItemEventArgs args)
        {
            if (grdScanDocumentInformation.Items.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
        }

        //protected void LinkButton1_Click(object sender, EventArgs e)
        //{
        //    SetImageAvailableNew();
        //    grdScanDocumentInformation.Rebind();
        //    FlashUpload1.Visible = false;
        //}

        protected void btnUploadFiles_Click(object sender, EventArgs e)
        {
            string varResult = new BL_Common.Form_Common_Method().Save_Files_Repository(fluploadRx, Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/Rx"), "", "", 0, "");
            if (varResult == "")
            {
                SetImageAvailableNew();
                grdScanDocumentInformation.Rebind();
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnUploadFiles);
                ajxmngr.Alert(varResult);
            }

        }
        private void SetImageAvailableNew()
        {
            DataSet SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MUploadScanDocumentDetail_DataSet"];
            if (grdScanDocumentInformation.Items.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                return;
            }
            DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/Rx"));
            FileInfo[] args = dinfo.GetFiles();

            if (args.Length == 0)
            {
                ajxmngr.Alert((Session["PP_MUploadScanDocument_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                return;
            }
            int varFolderID = 0;
            if (cmbDocument.SelectedValue == "4" || cmbDocument.SelectedValue == "3")
            {
                varFolderID = (int)BL_Common.Common.Enum_FolderID.RX;
            }
            else if (cmbDocument.SelectedValue == "7")
            {
                varFolderID = (int)BL_Common.Common.Enum_FolderID.Warranty_Card;
            }
            else if (cmbDocument.SelectedValue == "66")
            {
                varFolderID = (int)BL_Common.Common.Enum_FolderID.LABRX;
            }
            DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath(varFolderID);

            DataRow[] dr;
            if (dsServerPath != null)
            {
                int DocumentslocationID = Convert.ToInt32(dsServerPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : dsServerPath.Tables[0].Rows[0]["Documents_location"]);

                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    try
                    {
                        string varFileName;
                        string varFileNameWithoutExtension;
                        long varFileLength;
                        for (int j = 0; j < args.Length; j++)
                        {
                            varFileName = args[j].Name;
                            varFileLength = args[j].Length;
                            varFileNameWithoutExtension = varFileName.Substring(0, varFileName.LastIndexOf('.'));
                            dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ImageName='" + varFileName + "'");
                            DataTable dt = new DataTable();
                            DataView dv = new DataView(SQL_MyDataSet_Detail_Information.Tables[0], "ImageName='" + varFileName + "'", "", DataViewRowState.Unchanged);
                            dt = dv.ToTable();
                            if (dr.Length > 0)
                            {
                                for (int i = 0; i < dr.Length; i++)
                                {
                                    byte[] varImageArray = new byte[varFileLength];
                                    if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                                    {
                                        string varFilePath = Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/Rx");
                                        BinaryReader binReader = new BinaryReader(args[j].Open(FileMode.Open));
                                        int varResult = binReader.Read(varImageArray, 0, (int)varFileLength);
                                        dr[i][pconst_grdScanDocumentInformation_ScanImageNew] = varImageArray;
                                        binReader.Close();
                                    }

                                    dr[i]["Select"] = true;
                                    dr[i][pconst_grdScanDocumentInformation_ImageAvailableNew] = true;
                                    dr[i][pconst_grdScanDocumentInformation_ImageNameNew] = varFileName;
                                    dr[i]["FileType"] = varFileName.Substring(varFileName.IndexOf(".") + 1);
                                    dr[i]["FileSize"] = varFileLength;

                                }
                            }
                        }
                        if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                        {
                            for (int j = 0; j < args.Length; j++)
                            {
                                args[j].Delete();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                }
            }

            Session["PP_MUploadScanDocumentDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
        }
        protected void gridBtnExcel_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();

            dt = (Session["PP_MUploadScanDocumentDetail_DataSet"] as DataSet).Tables[0].Copy();

            dt.Columns.Remove("Select");
            //dt.Columns.Remove("JobEntryID");
            //dt.Columns.Remove("ReferenceID");
            //dt.Columns.Remove("TransactionDate");
            ////dt.Columns.Remove("OldImage");
            ////dt.Columns.Remove("NewImage");
            //dt.Columns.Remove("ScanImage");
            //dt.Columns.Remove("ImageName1");
            //dt.Columns.Remove("ScanImageNew");
            //dt.Columns.Remove("ImageNameNew");
            //dt.Columns.Remove("CommonModuleSoftwareSubComponentID");
            //dt.Columns.Remove("CommonModuleID");
            //dt.Columns.Remove("CommonModuleReferenceID");
            //dt.Columns.Remove("Remark");
            //dt.Columns.Remove("PhysicalFilePath");
            //dt.Columns.Remove("FileSize");
            //dt.Columns.Remove("ConsiderFieldValueID");
            //dt.Columns.Remove("FileTypeID");
            //dt.Columns.Remove("ClassAttributeID");
            //dt.Columns.Remove("AttributeCode");
            //dt.Columns.Remove("ImageName");
            //dt.Columns.Remove("PageSideID");
            //dt.Columns.Remove("PageNumberID");
            //dt.Columns.Remove("ClassManagementID");
            //dt.Columns.Remove("ScanClassDetailInformationID");
            //dt.Columns.Remove("EmailAttachmentsID");
            //dt.Columns.Remove("FileType");
            //dt.Columns.Remove("ImageFile");

            foreach (DataColumn dc in dt.Columns)
            {
                if (dc.ColumnName == "ImpressionNo")
                    dc.ColumnName = "Impression_No";
                if (dc.ColumnName == "ReferenceEntryNo")
                    dc.ColumnName = "Reference_Entry_No";
                if (dc.ColumnName == "Attribute")
                    dc.ColumnName = "Attribute";
                if (dc.ColumnName == "ImageAvailable")
                    dc.ColumnName = "Old_Image";
                if (dc.ColumnName == "ImageAvailableNew")
                    dc.ColumnName = "New_Image";
                if (dc.ColumnName == "View")
                    dc.ColumnName = "View";
            }

            string FileName = "Upload Scan Document";

            string attachment = "attachment; filename=" + FileName + ".xls";
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("content-disposition", attachment);
            HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
            string sTab = "";
            foreach (DataColumn dc in dt.Columns)
            {
                HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                sTab = "\t";
            }
            HttpContext.Current.Response.Write("\n");
            int i;
            foreach (DataRow dr in dt.Rows)
            {
                sTab = "";
                for (i = 0; i < dt.Columns.Count; i++)
                {
                    HttpContext.Current.Response.Write(sTab + dr[i].ToString());
                    sTab = "\t";
                }
                HttpContext.Current.Response.Write("\n");
            }
            HttpContext.Current.Response.End();
        }

        protected void grdScanDocumentInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by amit on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["PP_MUploadScanDocument_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdScanDocumentInformation);

                }

            }
            //End
        }
    }
}
