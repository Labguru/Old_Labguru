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


namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MSearchScanDocumentDetail : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MSearchScanDocumentDetail = 0;
        const byte pconstTab_AttributeInformation = 0;
        const byte pconstTab_ScanDocumentInformation = 1;
        const string pconst_grdMSearchScanDocumentDetail = "grdMSearchScanDocumentDetail";
        const string pconst_grdMSearchImage = "grdMSearchImage";
        const string pconst_ImageName = "ImageName";


        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;
     
        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grd_Select = "Select";
        const string pconst_grd_ConsiderFieldValueID = "ConsiderFieldValueID";
        const string pconst_grd_PageSideID = "PageSideID";
        const string pconst_grd_FromPageNumberID = "FromPageNumberID";
        const string pconst_grd_ToPageNumberID = "ToPageNumberID";

        #endregion

        #region EmptyTable For a Refernce
        public DataTable GetDataTable(string query)
        {
            String ConnString = ConfigurationManager.ConnectionStrings["DENTASOFTConnectionString"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = new SqlCommand(query, conn);

            DataTable myDataTable = new DataTable();

            conn.Open();
            try
            {
                adapter.Fill(myDataTable);
            }
            finally
            {
                conn.Close();
            }

            return myDataTable;
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["PP_MSearchScanDocumentDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["PP_MSearchScanDocumentDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["PP_MSearchScanDocumentDetail_XML"] == null ? null : (Session["PP_MSearchScanDocumentDetail_XML"] as DataSet).Tables[pconstDataSet_Table_PP_MSearchScanDocumentDetail]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                Set_Control_Value_From_DataSet();
            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes

                ViewState["SearchScanDocumentDetailID"] = 0;
                ViewState["AutomaticNumberingSystem"] = false;
                ViewState["SoftwareSubComponentID"] = 0;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                RadTreeView treeViewBusinessProcess = (RadTreeView)cmbBusinessProcess.Items[0].FindControl("rdtrvwBusinessProcess");
                cmbBusinessProcess.SelectedIndex = 0;
                cmbDocumentTemplate.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtDescription.Text = "";
                dtpFromDate.Clear();
                dtpToDate.Clear();
                txtRecord.Text = "";
                txtRemark.Text = "";
                rdbiScanDocument.DataValue = null;
                rdbiScanDocument.DataBind();


                (Session["PP_MSearchScanDocumentDetail"] as DataSet).Tables[0].Rows.Clear();
                (Session["PP_MSearchScanDocumentDetail_Original"] as DataSet).Tables[0].Rows.Clear();
                grdMSearchScanDocumentDetail.DataSource = (Session["PP_MSearchScanDocumentDetail"] as DataSet);
                grdMSearchScanDocumentDetail.DataBind();

                grdMSearchImage.DataSource = GetDataTable("Select ProductName from Table_1");
                grdMSearchImage.DataBind();

                lblMessage.Text = "";//(Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();               
            }
            catch 
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
            finally
            {

            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDocumentTemplate, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Document, 0, objLogin_Information.LoginLanguageID, 0, 0, false, true, false, true);
        }

        #endregion

        #region Fill Document Template Combo

        protected void Fill_DocumentTemplateCombo(int varSoftwareSubComponent)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDocumentTemplate, BL_Common.Common.Enum_SoftwareComponent.Administrator,
                 BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement,
                 BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                 BL_Common.Common.Enum_Auto_admin_infotype.Document,
                 varSoftwareSubComponent,
                 objLogin_Information.LoginLanguageID, 0, 0,
                 false, true, false, true);
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(BL_Common.Common.Enum_SoftwareSubComponent varSearchScanDocumentSoftwareSubComponentID, bool varFromPageLoad, bool IsGetAttributeDetail)
        {
            try
            {
                if (Search_Detail_Information(varSearchScanDocumentSoftwareSubComponentID, varFromPageLoad, IsGetAttributeDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdMSearchScanDocumentDetail.DataSource = (DataSet)Session["PP_MSearchScanDocumentDetail"];
                    grdMSearchScanDocumentDetail.VirtualItemCount = (Session["PP_MSearchScanDocumentDetail"] as DataSet).Tables[0].Rows.Count;

                    grdMSearchScanDocumentDetail.CurrentPageIndex = 0;
                    grdMSearchScanDocumentDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information  //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent varSearchScanDocumentSoftwareSubComponentID, bool varFromPageLoad, bool IsGetAttributeDetail)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            //RadGrid rdGrid;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdMSearchScanDocumentDetail);
                    Session["PP_MSearchScanDocumentDetail"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_MSearchScanDocumentDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //*** Screen wise changes for parameter                
                    if (IsGetAttributeDetail)
                    {
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MSearchScanDocumentDetail_Search_Detail_Information(varSearchScanDocumentSoftwareSubComponentID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfDocumentTemplateID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDocumentTemplateID.Value), dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpFromDate.SelectedDate), dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpToDate.SelectedDate), IsGetAttributeDetail, null);
                        Session["PP_MSearchScanDocumentDetail"] = SQL_MyDataSet_Detail_Information;
                        Session["PP_MSearchScanDocumentDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
                    else
                    {
                        if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MSearchScanDocumentDetail_Search_Detail_Information(varSearchScanDocumentSoftwareSubComponentID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfDocumentTemplateID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDocumentTemplateID.Value), dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpFromDate.SelectedDate), dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpToDate.SelectedDate), IsGetAttributeDetail, (Session["PP_MSearchScanDocumentDetail"] as DataSet));
                            Session["PP_MSearchScanDocumentDetail_XML"] = SQL_MyDataSet_Detail_Information;
                            Session["PP_MSearchScanDocumentDetail_XML_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                        }
                    }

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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MSearchScanDocumentDetail"];

                for (int i = 0; i < grdMSearchScanDocumentDetail.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdMSearchScanDocumentDetail.CurrentPageIndex * grdMSearchScanDocumentDetail.PageSize) + i][pconst_grd_Select] = (grdMSearchScanDocumentDetail.Items[i][pconst_grd_Select].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdMSearchScanDocumentDetail.CurrentPageIndex * grdMSearchScanDocumentDetail.PageSize) + i][pconst_grd_ConsiderFieldValueID] = (grdMSearchScanDocumentDetail.Items[i][pconst_grd_ConsiderFieldValueID].Controls[0] as RadComboBox).SelectedValue;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdMSearchScanDocumentDetail.CurrentPageIndex * grdMSearchScanDocumentDetail.PageSize) + i][pconst_grd_PageSideID] = (grdMSearchScanDocumentDetail.Items[i][pconst_grd_PageSideID].Controls[0] as RadComboBox).SelectedValue;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdMSearchScanDocumentDetail.CurrentPageIndex * grdMSearchScanDocumentDetail.PageSize) + i][pconst_grd_FromPageNumberID] = (grdMSearchScanDocumentDetail.Items[i][pconst_grd_FromPageNumberID].Controls[0] as RadComboBox).SelectedValue;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdMSearchScanDocumentDetail.CurrentPageIndex * grdMSearchScanDocumentDetail.PageSize) + i][pconst_grd_ToPageNumberID] = (grdMSearchScanDocumentDetail.Items[i][pconst_grd_ToPageNumberID].Controls[0] as RadComboBox).SelectedValue;
                }
                Session["PP_MSearchScanDocumentDetail"] = SQL_MyDataSet_Detail_Information;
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

        //#region Set_Atribute_For_Search_Component_And_Link_Window

        //protected void Set_Atribute_For_Search_Component_And_Link_Window()
        //{
        //    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany, txtCode, txtCode.ID, imgbtnCompany.ID, "", 0, "");
        //}

        //#endregion

        #region Set_Component_Search_Attribute

        protected void Set_Component_Search_Attribute()
        {
            //imgbtnDocumentTemplate.Attributes.Add("onclick", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Production_Planning) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory) + ",'" + cmbDocumentTemplate.ID.ToString() + "')");
        }
        #endregion

        #region Get Attribute Detail Information
        private void getDetail()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            if (Search_Detail_Information((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(cmbBusinessProcess.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBusinessProcess.SelectedValue), false, true) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                SQL_MyDataSet_Detail_Information = (Session["PP_MSearchScanDocumentDetail"] as DataSet);
                grdMSearchScanDocumentDetail.DataSource = SQL_MyDataSet_Detail_Information;
                grdMSearchScanDocumentDetail.DataBind();
            }

        }

        #endregion

        #region Set_Image

        protected void Set_Image(int varRowIndex)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MSearchScanDocumentDetail_XML"];

            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            byte[] imgSearch;

            int varScanClassDetailInformationID;
            short varSoftwaresubcomponentID;

            varScanClassDetailInformationID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MSearchScanDocumentDetail].Rows[varRowIndex]["ScanClassDetailInformationID"]);
            varSoftwaresubcomponentID = Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MSearchScanDocumentDetail].Rows[varRowIndex]["SoftwaresubcomponentID"]);
            imgSearch = objWS_ProductionPlanning.PP_MSearchScanDocumentDetail_Get_Image(varScanClassDetailInformationID, varSoftwaresubcomponentID,"");

            if (imgSearch is byte[])
            {
                rdbiScanDocument.DataValue = imgSearch;
                rdbiScanDocument.DataBind();
            }
            else
            {
                rdbiScanDocument.DataValue = null;
                rdbiScanDocument.DataBind();
            }
        }
        #endregion

        #region Set_Controls_on_page

        protected void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                //ViewState["ItemCategoryID"] = (Session["MM_MItemCategory_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemCategory].Rows[pvarDataSet_RowCounter]["ItemCategoryID"].ToString(); //Grid New Code

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                if (Session["PP_MSearchScanDocumentDetail_XML"] == null)
                {
                    lblRecord.Text = "";
                }
                else
                {
                    lblRecord.Text = (Session["PP_MSearchScanDocumentDetail_XML"] as DataSet).Tables[pconstDataSet_Table_PP_MSearchScanDocumentDetail].Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString();
                throw ex;
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSearchScanDocumentDetail, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["PP_MSearchScanDocumentDetail_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSearchScanDocumentDetail, hlnkHelp);
                    ViewState["SearchScanDocumentDetailID"] = 0;
                    ViewState["AutomaticNumberingSystem"] = false;
                    ViewState["SoftwareSubComponentID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    fillTree();
                    //Grid New Code

                    Fill_Combo();
                    Set_Grid_Value_From_DataSet(0, true, true);
                    grdMSearchImage.DataSource = GetDataTable("Select ProductName from Table_1");
                    grdMSearchImage.DataBind();

                    Set_Operation_Button();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = "";//(Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString();
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }
        #region FOlder_Browser_RelatedCode

        private static string driveLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private DirectoryInfo folder;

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

        private void fillTree()
        {
            DirectoryInfo directory;
            string sCurPath = "";

            (cmbFolderSelection.Items[cmbFolderSelection.SelectedIndex].FindControl("rdtrvwFolder") as RadTreeView).Nodes.Clear();
            foreach (char c in driveLetters)
            {
                sCurPath = c + ":\\";
                try
                {
                    // get the directory informaiton for this path.
                    directory = new DirectoryInfo(sCurPath);

                    if (directory.Exists == true)
                    {
                        RadTreeNode newNode = new RadTreeNode(directory.FullName);

                        (cmbFolderSelection.Items[cmbFolderSelection.SelectedIndex].FindControl("rdtrvwFolder") as RadTreeView).Nodes.Add(newNode);
                        getSubDirs(newNode);			// scan for any sub folders on this drive.
                    }
                }
                catch 
                {

                }
            }
        }

        protected void Node1Click_Click(object sender, RadTreeNodeEventArgs e)
        {
            getSubDirs(e.Node);					// get the sub-folders for the selected node.
            cmbFolderSelection.SelectedItem.Text = fixPath(e.Node);// update the user selection text box.
            folder = new DirectoryInfo(e.Node.FullPath);	// get it's Directory info.
        }

        #endregion
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                rdbiScanDocument.DataValue = null;
                rdbiScanDocument.DataBind();
                if (Search_Detail_Information((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(ViewState["SoftwareSubComponentID"]), false, false) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Sql_MyDataSet = Session["PP_MSearchScanDocumentDetail_XML"] as DataSet;
                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSearchScanDocumentDetail].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                        ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                        ViewState["ScreenInEditMode"] = true;

                        grdMSearchImage.DataSource = (Session["PP_MSearchScanDocumentDetail_XML"] as DataSet).Tables[pconstDataSet_Table_PP_MSearchScanDocumentDetail];
                        grdMSearchImage.DataBind();

                        Set_Image(0);
                        Set_Navigate_Button();
                        //set focus to next tab
                        rdtabDetailInformation.SelectedIndex = 1;
                        rdmulpageDetailInformation.SelectedIndex = 1;
                        //rdtabDetailInformation.Tabs[pconstTab_ScanDocumentInformation].Selected = true;
                        //rdtabDetailInformation.SelectedIndex = 1;
                        //rdtabDetailInformation.Tabs[0].act

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSearchScanDocumentDetail].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found record
                    else
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    }
                }
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString();
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_XML = new DataSet();
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataSet_Detail_Information_XML = Session["PP_MSearchScanDocumentDetail_XML"] as DataSet;
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MSearchScanDocumentDetail"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((SQL_MyDataSet_Detail_Information_XML != null) && (SQL_MyDataSet_Detail_Information_XML.Tables[pconstDataSet_Table_PP_MSearchScanDocumentDetail].Rows.Count != 0) && (SQL_MyDataSet_Detail_Information_XML.IsInitialized != false))
                    {
                        Session["PP_MSearchScanDocumentDetail_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= SQL_MyDataSet_Detail_Information_XML.Tables[pconstDataSet_Table_PP_MSearchScanDocumentDetail].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }

                        //set Grid Value
                        SQL_MyDataSet_Detail_Information = (Session["PP_MSearchScanDocumentDetail"] as DataSet);
                        grdMSearchScanDocumentDetail.DataSource = SQL_MyDataSet_Detail_Information;
                        grdMSearchScanDocumentDetail.DataBind();
                        grdMSearchImage.DataSource = SQL_MyDataSet_Detail_Information_XML;
                        grdMSearchImage.DataBind();

                        //Set_Control_Value_From_DataSet();

                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSearchScanDocumentDetail].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    }

                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                }
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString();
            }
            finally
            {
                Sql_MyDataSet = null;

                SQL_MyDataAdapter = null;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Page_Control();
            Set_Operation_Button();
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                Set_Image(Convert.ToInt32(ViewState["DataSet_RowCounter"]));
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Image(Convert.ToInt32(ViewState["DataSet_RowCounter"]));
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["PP_MSearchScanDocumentDetail_XML"];
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSearchScanDocumentDetail].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Image(Convert.ToInt32(ViewState["DataSet_RowCounter"]));
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString();
                }
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            }
            finally
            {
                Sql_MyDataSet = null;

            }
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbFolderSelection.SelectedItem.Text == "")
                {
                    ajxmngr.Alert((Session["PP_MSearchScanDocumentDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFolderSelection);
                    return;
                }

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = Session["PP_MSearchScanDocumentDetail_XML"] as DataSet;

                if (SQL_MyDataSet_Detail_Information != null)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    DirectoryInfo varDirectoryInfo = new DirectoryInfo(cmbFolderSelection.SelectedItem.Text);
                    bool varDirectoryExists = varDirectoryInfo.Exists;
                    int varScanClassDetailInformationID;
                    short varSoftwaresubcomponentID;

                    if (varDirectoryExists)
                    {
                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MSearchScanDocumentDetail].Rows.Count; i++)
                        {
                            varScanClassDetailInformationID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MSearchScanDocumentDetail].Rows[i]["ScanClassDetailInformationID"]);
                            varSoftwaresubcomponentID = Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MSearchScanDocumentDetail].Rows[i]["SoftwaresubcomponentID"]);

                            byte[] ImageArray = objWS_ProductionPlanning.PP_MSearchScanDocumentDetail_Get_Image(varScanClassDetailInformationID, varSoftwaresubcomponentID,"");
                            string FileName = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MSearchScanDocumentDetail].Rows[i][pconst_ImageName].ToString();

                            string varDirectoryPath = varDirectoryInfo.FullName;
                            FileStream varFileInfo = new FileStream(varDirectoryPath + "/" + FileName, FileMode.Create);
                            BinaryWriter binWriter = new BinaryWriter(varFileInfo);

                            #region By_Kartikey
                            ////HttpContext.Current.Response.Buffer = true;
                            ////HttpContext.Current.Response.Clear();
                            //////MimeContentType varMime;
                            ////string MimeType = "jpeg";
                            ////HttpContext.Current.Response.ContentType = MimeType;
                            ////HttpContext.Current.Response.AddHeader("content-disposition", FileName);

                            ////HttpContext.Current.Response.BinaryWrite(ImageArray);
                            ////HttpContext.Current.Response.Flush();

                            ////New Code_2nd day
                            //Response.ContentType = "image/jpeg";
                            //Response.AppendHeader("content-disposition", "attachment;filename=" + FileName);
                            //Response.BinaryWrite(ImageArray);
                            //Response.End();
                            //New Code

                            #endregion
                            if (ImageArray != null)
                            {
                                binWriter.Write(ImageArray);
                                binWriter.Close();
                                varFileInfo.Close();
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session["PP_MSearchScanDocumentDetail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString() + ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDownload);
            }
        }

        protected void dsMainMenu_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsMainMenu, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_Numbering_Sytem_Menuitem);
        }

        protected void dsPageSide_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPageSide, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_PageSide);
        }

        protected void dsPageNumber_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPageNumber, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_PageNumber);
        }

        protected void dsConsiderFieldValue_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsConsiderFieldValue, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ConsiderFieldValue);
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {

            getDetail();
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            if (varSearchComponent.Length > 1)
            {
                switch (Convert.ToInt16(varSearchComponent[0]))
                {
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                        {
                            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        break;
                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement:
                        {
                            if (varSearchComponent[1].ToString() == cmbDocumentTemplate.ID.ToString())
                            {
                                varControlArrayList.Add(hdfDocumentTemplateID);
                                varControlArrayList.Add(cmbDocumentTemplate);
                                varControlArrayList.Add(txtDescription);

                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[0]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Address);
                                if (hdfDocumentTemplateID.Value == "")
                                {
                                    cmbDocumentTemplate.Focus();
                                }
                                else
                                {
                                    // Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Address);
                                    dtpFromDate.Focus();
                                }
                            }
                        }
                        break;
                }
            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
            //Search_Component
        }

        protected void cmbDocumentTemplate_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, cmbDocumentTemplate.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), cmbDocumentTemplate.ID, out My_DataRow);

            hdfDocumentTemplateID.Value = My_DataRow["ID"].ToString();
            cmbDocumentTemplate.SelectedValue = My_DataRow["ID"].ToString();
            txtDescription.Text = My_DataRow["Description"].ToString();
        }

        protected void cmbBusinessProcess_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            //if (cmbBusinessProcess.SelectedValue != "")
            {
                //Fill_DocumentTemplateCombo();                
            }
        }

        protected void NodeClick_Click(object sender, RadTreeNodeEventArgs e)
        {
            RadTreeNodeCollection nextNode = e.Node.Nodes;
            if (nextNode.Count == 0)
            {
                cmbBusinessProcess.SelectedItem.Text = e.Node.Text;
                int varSoftwareSubComponent = Convert.ToInt16(e.Node.Value);
                ViewState["SoftwareSubComponentID"] = varSoftwareSubComponent;
                Fill_DocumentTemplateCombo(varSoftwareSubComponent);

            }
            else
            {
                lblMessage.Text = "";
                cmbBusinessProcess.SelectedItem.Text = "";
            }
        }

        #region Grid MSearchScanDocumentDetail

        protected void grdMSearchScanDocumentDetail_PreRender(object sender, EventArgs e)
        {
            for (int i = 0; i < grdMSearchScanDocumentDetail.Items.Count; i++)
            {
                grdMSearchScanDocumentDetail.Items[i].Edit = true;
            }

            grdMSearchScanDocumentDetail.Rebind();
        }

        protected void grdMSearchScanDocumentDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdMSearchScanDocumentDetail.DataSource = (Session["PP_MSearchScanDocumentDetail"] as DataSet).Tables[pconstDataSet_Table_PP_MSearchScanDocumentDetail];
            }
        }


        protected void grdMSearchScanDocumentDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdMSearchScanDocumentDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdMSearchScanDocumentDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdMSearchScanDocumentDetail);
            //int varModuleDetailID;

            DataTable Sql_MYDatatable = new DataTable();
            Sql_MYDatatable = (Session["PP_MSearchScanDocumentDetail"] as DataSet).Tables[pconstDataSet_Table_PP_MSearchScanDocumentDetail];

            if (e.Item is GridEditableItem)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //Add Auto sequence number in item InitInsert Command
                for (int i = 0; i < grdMSearchScanDocumentDetail.PageSize; i++)
                {
                    if (i < grdMSearchScanDocumentDetail.Items.Count)
                    {
                        if (Convert.ToBoolean(Sql_MYDatatable.Rows[i]["MultiSite"]) == true)
                        {
                            grdMSearchScanDocumentDetail.Items[i]["PageSideID"].Enabled = true;
                        }
                        else
                        {
                            grdMSearchScanDocumentDetail.Items[i]["PageSideID"].Enabled = false;
                        }

                        if (Convert.ToBoolean(Sql_MYDatatable.Rows[i]["MultiPage"]) == true)
                        {
                            grdMSearchScanDocumentDetail.Items[i]["FromPageNumberID"].Enabled = true;
                            grdMSearchScanDocumentDetail.Items[i]["ToPageNumberID"].Enabled = true;
                        }
                        else
                        {
                            grdMSearchScanDocumentDetail.Items[i]["FromPageNumberID"].Enabled = false;
                            grdMSearchScanDocumentDetail.Items[i]["ToPageNumberID"].Enabled = false;
                        }
                    }
                }
            }
        }

        #endregion

        #region Grid MSearchImage

        protected void grdMSearchImage_PreRender(object sender, EventArgs e)
        {
            DataTable Sql_MYDatatable = new DataTable();
            if (Session["PP_MSearchScanDocumentDetail_XML"] != null)
            {
                Sql_MYDatatable = (Session["PP_MSearchScanDocumentDetail_XML"] as DataSet).Tables[pconstDataSet_Table_PP_MSearchScanDocumentDetail];
                for (int i = 0; i < grdMSearchImage.PageSize; i++)
                {
                    if (i < grdMSearchImage.Items.Count)
                    {
                        grdMSearchImage.Items[i].Edit = true;
                    }
                }
                grdMSearchImage.Rebind();
            }
        }

        protected void grdMSearchImage_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdMSearchImage.DataSource = (Session["PP_MSearchScanDocumentDetail_XML"] as DataSet).Tables[pconstDataSet_Table_PP_MSearchScanDocumentDetail];
            }
        }

        protected void grdMSearchImage_ItemCommand(object source, GridCommandEventArgs e)
        {
            ViewState["DataSet_RowCounter"] = e.Item.ItemIndex;
            Set_Image(Convert.ToInt32(ViewState["DataSet_RowCounter"]));
            Set_Navigate_Button();
        }

        protected void grdMSearchImage_ItemDataBound(object sender, GridItemEventArgs e)
        {

        }

        #endregion


    }
}
