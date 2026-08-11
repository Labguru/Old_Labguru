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
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using Microsoft.WindowsAzure.Storage.File;  
using static EAGetMail.ComTypes;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MUploadScanDocument : System.Web.UI.Page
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
                throw ex;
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

                    //SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MUploadScanDocument_Search_Detail_Information(objLogin_Information.OrganizationLanguageID,
                    //    objLogin_Information.LoginLanguageID,
                    //    objLogin_Information.LoginRoleTypeID,
                    //    objLogin_Information.LoginReferenceID,
                    //    varScanDocumentSettingID,
                    //    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    //    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    //    Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate),
                    //    Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate),
                    //    varGetDetailInfo,
                    //    "".ToString(),
                    //    "".ToString()
                    //    );

                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MUploadScanDocument_Search_Detail_Information(

                      Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                      Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                      Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate),
                      Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate),
                    "".ToString(),
                      (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("lblDescription") as Label).Text
                      );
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

        //private static string driveLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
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
                    // string varDBCode = BL_Common.Form_Common_Method.Get_FinYearCode(0, 0, 1, objLogin_Information.LoginFinancialYearID);
                    //  ViewState["DBCode"] = varDBCode;
                    cmbDocument.Focus();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["Set_Edit_Delete_Column"] = true;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    Session["PageNameForUploadFiles"] = "";
                    Session["PageID"] = "";
                }
                catch
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString();
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }

            // allows the javascript function to do a postback and call the onClick method 
            // associated with the linkButton LinkButton1. 
            string jscript = "function UploadComplete(){" + ClientScript.GetPostBackEventReference(LinkButton1, "") + "};";
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "FileCompleteUpload", jscript, true);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation);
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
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
                    varFileName = args[j].FileName;
                    varFileLength = args[j].FileSize;
                    varFileNameWithoutExtension = varFileName.Substring(0, varFileName.LastIndexOf('.'));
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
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
                        string varError = "";
                        varError_Number = objWS_ProductionPlanning.PP_MUploadScanDocument_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.LoginLanguageID,
                            Convert.ToInt32(cmbDocument.SelectedValue),
                            objLogin_Information.LoginUserID, "".ToString(),
                            Session["PP_MUploadScanDocumentDetail_DataSet"] as DataSet, out varError, 8);
                        if (varError_Number == 0)
                        {
                            Clear_Page_Control();
                            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ScanDocumentSettingID"]), true, false);
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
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

        #region Update_Into_Detail_DataSet

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MUploadScanDocumentDetail_DataSet"];
                DataRow[] dr;
                dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ImageAvailableNew =" + true + " OR ImageAvailable =" + true);
                if (dr.Length > 0)
                {
                    for (int i = 0; i < grdScanDocumentInformation.Items.Count; i++)
                    {
                        //SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdScanDocumentInformation_Select] = (grdScanDocumentInformation.Items[i][pconst_grdScanDocumentInformation_Select].Controls[0] as CheckBox).Checked;
                        dr[(grdScanDocumentInformation.PageSize * grdScanDocumentInformation.CurrentPageIndex) + i][pconst_grdScanDocumentInformation_Select] = (grdScanDocumentInformation.Items[i][pconst_grdScanDocumentInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked;

                    }
                }
                Session["PP_MUploadScanDocumentDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

        protected void rdtabDocumentInfo_TabClick(object sender, EventArgs e)
        {
            if (rdtabDocumentInfo.SelectedIndex == 0)
            {
                grdScanDocumentInformation.MasterTableView.Columns[0].Visible = true;
            }
            else
            {
                grdScanDocumentInformation.MasterTableView.Columns[0].Visible = false;
            }
            grdScanDocumentInformation.Rebind();
            ViewState["Set_Edit_Delete_Column"] = true;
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

        protected void grdScanDocumentInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                if (rdtabDocumentInfo.SelectedIndex == 0)
                {
                    grdScanDocumentInformation.DataSource = (Session["PP_MUploadScanDocumentDetail_DataSet"] as DataSet).Tables[0].Select("ImageAvailableNew =" + true + " OR ImageAvailable =" + true);
                    grdScanDocumentInformation.VirtualItemCount = (Session["PP_MUploadScanDocumentDetail_DataSet"] as DataSet).Tables[0].Select("ImageAvailableNew =" + true + " OR ImageAvailable =" + true).Length;
                }
                else
                {
                    grdScanDocumentInformation.DataSource = (Session["PP_MUploadScanDocumentDetail_DataSet"] as DataSet).Tables[0].Select("ImageAvailableNew =" + false + " and ImageAvailable =" + false);
                    grdScanDocumentInformation.VirtualItemCount = (Session["PP_MUploadScanDocumentDetail_DataSet"] as DataSet).Tables[0].Select("ImageAvailableNew =" + false + " and ImageAvailable =" + false).Length;
                }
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
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdScanDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdScanDocumentInformation, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                Button btnOld = (Button)item[pconst_grdScanDocumentInformation_View].FindControl("btnViewOld");
                Button btnNew = (Button)item[pconst_grdScanDocumentInformation_View].FindControl("btnViewNew");

                if ((item[pconst_grdScanDocumentInformation_ImageAvailable].Controls[0] as CheckBox).Checked == true)
                {

                    btnOld.Attributes.Add("onclick", "Open_ImageDetailWindow(" + e.Item.ItemIndex + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MRxUploader) + ",'" + pconst_grdScanDocumentInformation_ScanImage + "')");
                    btnOld.Enabled = true;
                }
                else
                {
                    btnOld.Enabled = false;
                }
                if ((item[pconst_grdScanDocumentInformation_ImageAvailableNew].Controls[0] as CheckBox).Checked == true)
                {
                    btnNew.Attributes.Add("onclick", "Open_ImageDetailWindow(" + e.Item.ItemIndex + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MRxUploader) + ",'" + pconst_grdScanDocumentInformation_ScanImageNew + "')");
                }
                else
                {
                    btnNew.Enabled = false;
                }


            }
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
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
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
        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            SetImageAvailableNew();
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
            DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository"));
            FileInfo[] args = dinfo.GetFiles();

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
                long varFileLength;
                for (int j = 0; j < args.Length; j++)
                {
                    varFileName = args[j].Name;
                    varFileLength = args[j].Length;
                    varFileNameWithoutExtension = varFileName.Substring(0, varFileName.LastIndexOf('.'));
                    dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ImageName='" + varFileName + "'");
                    if (dr.Length > 0)
                    {
                        for (int i = 0; i < dr.Length; i++)
                        {
                            string varFilePath = Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository");
                            //  string varFilePath = args[j].GetTempFilePath();

                            //  BinaryReader binReader = new BinaryReader(File.Open(varFilePath, FileMode.Open,FileAccess.Read));
                            BinaryReader binReader = new BinaryReader(args[j].Open(FileMode.Open));
                            byte[] varImageArray = new byte[varFileLength];
                            int varResult = binReader.Read(varImageArray, 0, (int)varFileLength);

                            dr[i][pconst_grdScanDocumentInformation_ScanImageNew] = varImageArray;
                            dr[i][pconst_grdScanDocumentInformation_ImageAvailableNew] = true;
                            dr[i][pconst_grdScanDocumentInformation_ImageNameNew] = varFileName;
                            binReader.Close();
                        }


                    }
                    #region Not Worked code

                    #endregion
                }
                for (int j = 0; j < args.Length; j++)
                {
                    args[j].Delete();
                }
                rdtabDocumentInfo.SelectedIndex = 0;
                //if (varImageAvailable == false)
                //{
                //     dr[0][pconst_grdScanDocumentInformation_ImageAvailableNew] = false;
                //}
            }

            Session["PP_MUploadScanDocumentDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
        }



    }


}
