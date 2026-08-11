using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.USA
{
    public partial class pg_pp_TJobInquiry_USA : System.Web.UI.Page
    {

        const byte pconstDataSet_Table_PP_TComments = 0;

        bool FrombtnDiscard_Click = false;
        const string pconst_grdCommentsDetail_Edit = "Edit";
        const string pconst_grdCommentsDetail_Delete = "Delete";
        const string pconst_grdCommentsDetail_CommentID = "CommentID";
        const string pconst_grdCommentsDetail_ModuleReferenceID = "ModuleReferenceID";
        const string pconst_grdCommentsDetail_ModuleID = "ModuleID";
        const string pconst_grdCommentsDetail_ModuleSoftwareSubComponentID = "ModuleSoftwareSubComponentID";
        const string pconst_grdCommentsDetail_JobEntryID = "JobEntryID";
        const string pconst_grdCommentsDetail_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdCommentsDetail_JobEntryNo = "JobEntryNo";
        const string pconst_grdCommentsDetail_ProductID = "ProductID";
        const string pconst_grdCommentsDetail_ProductCode = "ProductCode";
        const string pconst_grdCommentsDetail_Product = "Product";
        const string pconst_grdCommentsDetail_JobDesignID = "JobDesignID";
        const string pconst_grdCommentsDetail_JobDesignCode = "JobDesignCode@";
        const string pconst_grdCommentsDetail_JobDesign = "JobDesign";
        const string pconst_grdCommentsDetail_Comment = "Comment#";
        const string pconst_grdCommentsDetail_AttemptID = "AttemptID#";
        const string pconst_grdCommentsDetail_Comment1 = "Comment1";
        const string pconst_grdCommentsDetail_CommentDate = "CommentDate#";
        const string pconst_grdCommentsDetail_Createdby = "Createdby";
        const string pconst_grdCommentsDetail_CreationDate = "CreationDate";
        const string pconst_grdCommentsDetail_ModifyBy = "ModifyBy";
        const string pconst_grdCommentsDetail_ModificationDate = "ModificationDate";
        const string pconst_grdCommentsDetail_Comm = "Comment";
        const string pconst_grdCommentsDetail_Comm1 = "Comment1";
        const string pconst_grdCommentsDetail_JobDesignCd = "JobDesignCode";
        const string pconst_grdCommentsDetail_ProductCd = "ProductCode";
        const string pconst_grdBlankSpace = "&nbsp;";

        const int pconst_grdCommentsDetail_ColIndex_Edit = 0;
        const int pconst_grdCommentsDetail_ColIndex_Delete = 1;
        const int pconst_grdCommentsDetail_ColIndex_CommentID = 2;
        const int pconst_grdCommentsDetail_ColIndex_ModuleReferenceID = 3;
        const int pconst_grdCommentsDetail_ColIndex_ModuleID = 4;
        const int pconst_grdCommentsDetail_ColIndex_ModuleSoftwareSubComponentID = 5;
        const int pconst_grdCommentsDetail_ColIndex_JobEntryID = 6;
        const int pconst_grdCommentsDetail_ColIndex_JobEntryReferenceID = 7;
        const int pconst_grdCommentsDetail_ColIndex_JobEntryNo = 8;
        const int pconst_grdCommentsDetail_ColIndex_CommentDate = 9;
        const int pconst_grdCommentsDetail_ColIndex_Comment = 10;
        const int pconst_grdCommentsDetail_ColIndex_AttemptID = 11;
        const int pconst_grdCommentsDetail_ColIndex_Comment1 = 12;
        const int pconst_grdCommentsDetail_ColIndex_ProductID = 13;
        const int pconst_grdCommentsDetail_ColIndex_ProductCode = 14;
        const int pconst_grdCommentsDetail_ColIndex_Product = 15;
        const int pconst_grdCommentsDetail_ColIndex_JobDesignID = 16;
        const int pconst_grdCommentsDetail_ColIndex_JobDesignCode = 17;
        const int pconst_grdCommentsDetail_ColIndex_JobDesign = 18;

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_Aligners objWS_Aligners;
        WS_DentaSoft.WS_USA objWS_USA;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Aligners = new WS_DentaSoft.WS_Aligners();
                objWS_USA = new WS_DentaSoft.WS_USA();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                try
                {

                    SQL_MyScreenInitialInformation_DataSet = objWS_USA.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry_USA, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);

                    ViewState["PP_TJobInquiry_USA_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;


                    ViewState["Set_Edit_Delete_Column"] = false;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdGLDetail);
                    ViewState["PP_TJobInquiry_USA_DataSet"] = SQL_MyDataSet_Detail_Information;
                    grdGLDetail.DataSource = SQL_MyDataSet_Detail_Information;
                    grdGLDetail.DataBind();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["JobInquiry_EntryID"] = 0;
                    ViewState["JobInquiry_EntryReferenceID"] = 0;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobInquiry_EntryID"]), Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]), true);

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCommentDetailInfo, null);
                    Fill_Combo();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                }
                finally
                {
                    objWS_Aligners = null;
                    objWS_USA = null;
                }
            }
        }

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbThirdPartylab, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MThirdPartyLab, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginOrganizationUnitID);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Case_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            dtpStartingDate.SelectedDate = objLogin_Information.ServerDate.AddDays(-6);
            dtpEndingDate.SelectedDate = objLogin_Information.ServerDate;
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry_USA));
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                        {

                                            if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                            {

                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(txtCustomerCode);
                                                varControlArrayList.Add(txtCustomer);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null); // PRODUCT
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);

                                                if (hdfCustomerID.Value != "")
                                                {

                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatient);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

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
                grdGLDetail.DataSource = (ViewState["PP_TJobInquiry_USA_DataSet"] as DataSet).Tables[0];
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdCommentDetailInfo);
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
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                FrombtnDiscard_Click = false;
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                hdfCustomerID.Value = "";
                txtPatient.Text = "";
                txtPhoneNo.Text = "";
                txtImpressionNo.Text = "";
                cmbStatus.SelectedValue = "0";
                ViewState["JobInquiry_EntryID"] = 0;
                ViewState["JobInquiry_EntryReferenceID"] = 0;
                ViewState["CaseNo"] = "";
                ViewState["ScreenInEditMode"] = false;
                dtpStartingDate.SelectedDate = objLogin_Information.ServerDate.AddDays(-6);
                dtpEndingDate.SelectedDate = objLogin_Information.ServerDate;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                cmbThirdPartylab.SelectedValue = "";
                btnSave.Visible = false;
                grdCommentDetailInfo.Visible = false;
                lblCommentsDetail.Visible = false;
                MyDiv.Visible = false;
                lblDueDate.Visible = false;
                dtpDueDate.Visible = false;
                RescheduleReason.Visible = false;
                lblRescheduleReason.Visible = false;
                RescheduleReason.ClearSelection();
                //lblRecordCount.Text = "No of Record(s) : " + 0;
                btnDiscard.ForeColor = System.Drawing.Color.Green;
                btnDiscard.Text = "Discard";
                btnDiscard.Visible = false;
                lblRecordCount.Visible = false;
                (ViewState["PP_TJobInquiry_USA_DataSet"] as DataSet).Tables[0].Rows.Clear();
                grdGLDetail.DataSource = (ViewState["PP_TJobInquiry_USA_DataSet"] as DataSet);
                //grdGLDetail.MasterTableView.GetColumnSafe("PateintName").CurrentFilterFunction = GridKnownFunction.NoFilter;
                //grdGLDetail.MasterTableView.GetColumnSafe("CaseNo").CurrentFilterValue = String.Empty;



                grdGLDetail.DataBind();

                foreach (GridColumn column in grdGLDetail.MasterTableView.OwnerGrid.Columns)
                {
                    column.CurrentFilterFunction = GridKnownFunction.NoFilter;
                    column.CurrentFilterValue = string.Empty;
                }
                grdGLDetail.MasterTableView.FilterExpression = string.Empty;
                grdGLDetail.Rebind();
                dtpDueDate.SelectedDate = null;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobInquiry_EntryID"]), Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]), true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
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



        protected void txtImpressionNo_TextChanged(object sender, EventArgs e)
        {
            // DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //if (txtImpressionNo.Text != "")
            if (BL_Common.Form_Common_Method.Check_JobEntryNoExist(txtImpressionNo.Text.Trim(), Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID), objLogin_Information.LoginCompanyID) == true && txtImpressionNo.Text != "")
            {
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(null, null);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
            else
            {
                Clear_Page_Control();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                ajxmngr.Alert("Job Entry not found in Labguru");
            }
            ViewState["ImageButtonClicked"] = false;
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {

            objWS_USA = new WS_DentaSoft.WS_USA();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                if (dtpStartingDate.SelectedDate > dtpEndingDate.SelectedDate)
                {
                    ajxmngr.Alert("Start date can not be grater then End Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                    return;
                }

                if ((dtpStartingDate.SelectedDate > objLogin_Information.ServerDate.Date))
                {
                    ajxmngr.Alert("Start date can not be Greater than server date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                    return;
                }
                if (dtpStartingDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Provide Start date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                    return;
                }
                if (dtpEndingDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Provide End date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEndingDate);
                    return;
                }
                if (txtImpressionNo.Text == "" && txtPatient.Text.Trim() == "" && txtCustomerCode.Text == "" && txtPhoneNo.Text.Trim() == "")
                {
                    ajxmngr.Alert("Please Provide Either Impression No, Customer, Patient or Phone No.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                    return;
                }

                SearchResult = objWS_USA.PP_TJobInquiry_Search(
                    Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value), txtPatient.Text,
                     txtPhoneNo.Text.Trim(),
                     Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate),
                     txtImpressionNo.Text.Trim(),
                     Convert.ToInt32(cmbThirdPartylab.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbThirdPartylab.SelectedValue),
                     Convert.ToInt32(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                     out Sql_MyDataSet, out SQL_MyDataAdapter);

                if (Sql_MyDataSet.Tables[0].Rows.Count > 0)
                {
                    lblRecordCount.Visible = true;
                    lblRecordCount.Text = "No of Record(s) : " + Sql_MyDataSet.Tables[0].Rows.Count;
                }
                ViewState["Search_From_TextChange"] = false;


                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PP_TJobInquiry_USA_DataSet"] = Sql_MyDataSet;
                    Session["PP_TJobInquiry_USA_DataAdapter"] = SQL_MyDataAdapter;
                    ViewState["ScreenInEditMode"] = true;
                    grdGLDetail.DataSource = ViewState["PP_TJobInquiry_USA_DataSet"];
                    grdGLDetail.VirtualItemCount = Sql_MyDataSet.Tables[0].Rows.Count;
                    grdGLDetail.CurrentPageIndex = 0;
                    //grdGLDetail.DataBind();
                    grdGLDetail.Rebind();
                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;


                }
                //$$$ If in search system not found record
                else
                {
                    Clear_Page_Control();
                    // btnShowHide.Visible = false;
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_USA.Dispose();
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }


        protected void imgbtnCustomerCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            //if (hdfOrganizationUnitID.Value != "")
            //{

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0);

            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomer.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            //}
            //else
            //{
            // txtCustomerCode.Text = "";
            //   ajxmngr.Alert((ViewState["PP_TJobInquiry_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
            //   BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            //}
        }
        protected void lnkbtnview_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            int varJobEntryID, varJobEntryReferenceID;
            string varImpressionNo = "";

            varJobEntryID = Convert.ToInt32(item["JobEntryID"].Text);
            varJobEntryReferenceID = Convert.ToInt32(item["ReferenceID"].Text);
            varImpressionNo = Convert.ToString(item["CaseNo"].Text);
            imgbtnview.ForeColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Enum_Hyperlink_Visited);
            string varSource = item["EntrySource"].Text;
            int varStepID = Convert.ToInt32(item["StepID"].Text);
            if (varImpressionNo != "")
            {
                Page page = HttpContext.Current.CurrentHandler as Page;
                ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobCardPrint( '" + varJobEntryID + "','" + varJobEntryReferenceID + "','" + varImpressionNo + "','" + varSource + "','" + varStepID + "')", true);
            }
        }

        protected void lnkbtnProgress_Click(object sender, EventArgs e)
        {

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            int JobEntryID, ReferenceID;
            string lnkbtnImpNo = "";
            JobEntryID = Convert.ToInt32(item["JobEntryID"].Text);
            ReferenceID = Convert.ToInt32(item["ReferenceID"].Text);
            lnkbtnImpNo = Convert.ToString(item["CaseNo"].Text);
            imgbtnview.ForeColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Enum_Hyperlink_Visited);
            try
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1_pro", "Open_JobProgressDetail(" + JobEntryID + ", " + ReferenceID + ",3036 ,'" + lnkbtnImpNo.Replace("*", "") + "');", true);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }



        protected void grdCommentDetailInfo_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdCommentDetailInfo.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCommentDetailInfo, (ViewState["Comments_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TComments], pconst_grdCommentsDetail_Edit, pconst_grdCommentsDetail_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }


        protected void grdCommentDetailInfo_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCommentDetailInfo.DataSource = (ViewState["Comments_Detail"] as DataSet);
            }
        }
        protected void grdCommentDetailInfo_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                ViewState["Set_Edit_Delete_Column"] = true;
            }
            else if (
                      (e.CommandName == RadGrid.EditCommandName)
                   || (e.CommandName == RadGrid.UpdateCommandName)
                   || (e.CommandName == RadGrid.DeleteCommandName)
                    )
            {
                if ((grdCommentDetailInfo.Items[e.Item.ItemIndex][pconst_grdCommentsDetail_CommentID].Text == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (grdCommentDetailInfo.Items[e.Item.ItemIndex][pconst_grdCommentsDetail_CommentID].Text == pconst_grdBlankSpace)
                   && (e.CommandName != RadGrid.EditCommandName))
                {
                    Update_Single_Row_In_Dataset(e);
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
                else
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Updation or Deletion Is Not Allowed At This Stage");
                }
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["Comments_Detail"] = null;
                ViewState["Comments_Detail"] = (ViewState["Comments_Detail_Original"] as DataSet).Copy();
                ViewState["TJournalVoucher_Detail_SerialNo"] = 0;
            }
            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["SetReadOnlyColumn_JobInquiry"] = true;
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (ViewState["JobInquiry_EntryID"].ToString() == "")
                    {
                        e.Canceled = true;
                        ajxmngr.Alert("Please Provide Impression Number");

                    }
                }
                if (e.CommandName == RadGrid.EditCommandName)
                {
                    ViewState["ReferenceJobEntryReferenceID"] = grdCommentDetailInfo.Items[e.Item.ItemIndex][pconst_grdCommentsDetail_JobEntryReferenceID].Text;
                    ViewState["RefJobEntryID"] = grdCommentDetailInfo.Items[e.Item.ItemIndex][pconst_grdCommentsDetail_JobEntryID].Text;

                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn_JobInquiry"] = true;
                        grdCommentDetailInfo.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdCommentDetailInfo.EditItems.Count != 0) || (grdCommentDetailInfo.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdCommentDetailInfo.Rebind();
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Comments_Detail"];
                ViewState["Comments_Detail"] = SQL_MyDataSet_Detail_Information;
            }
        }


        protected void grdCommentDetailInfo_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdCommentsDetail_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    //((e.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                    //((e.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProduct_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCommentsDetail_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCommentDetailInfo.ID);

                    //((e.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).AutoPostBack = true;
                    // ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobdesign_TextChanged);
                    // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCommentsDetail_JobDesignCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCommentDetailInfo.ID);
                }
                else
                {
                    //((e.Item as GridEditableItem)[pconst_grdCommentsDetail_Product].Controls[0] as TextBox).AutoPostBack = true;
                    // ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_Product].Controls[0] as TextBox).TextChanged += new EventHandler(txtProduct_TextChanged);
                    // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_Product].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCommentsDetail_Product.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCommentDetailInfo.ID);
                    //((e.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).AutoPostBack = true;
                    // ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobdesign_TextChanged);
                    // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCommentsDetail_JobDesign.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCommentDetailInfo.ID);
                }
            }
        }


        protected void grdCommentDetailInfo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCommentDetailInfo, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCommentDetailInfo, e, BL_Common.Common.Enum_SoftwareComponent.Finance);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //multilanguage                
                if ((item[pconst_grdCommentsDetail_CommentDate].Controls[0] as RadDatePicker).SelectedDate == null)
                {
                    if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Company))
                    {
                        (item[pconst_grdCommentsDetail_CommentDate].Controls[0] as RadDatePicker).SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                    }
                    else
                    {
                        (item[pconst_grdCommentsDetail_CommentDate].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate.Date;
                    }
                }
                (item[pconst_grdCommentsDetail_Comment].Controls[0] as TextBox).TextMode = TextBoxMode.MultiLine;
                (item[pconst_grdCommentsDetail_Comment].Controls[0] as TextBox).Rows = 3;
                if ((item[pconst_grdCommentsDetail_CommentID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    (item[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdCommentsDetail_Product].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdCommentsDetail_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (item[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                else
                {
                    (item[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.NotSet;
                    (item[pconst_grdCommentsDetail_Product].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdCommentsDetail_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.NotSet;

                    (item[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).BorderStyle = BorderStyle.NotSet;
                    (item[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.NotSet;
                }

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                {
                    grdCommentDetailInfo.Columns[pconst_grdCommentsDetail_ColIndex_Comment].UniqueName = pconst_grdCommentsDetail_Comment;
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCommentDetailInfo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdCommentsDetail_CommentDate].Controls[0] as RadDatePicker), (item[pconst_grdCommentsDetail_AttemptID].Controls[0] as RadComboBox));
                }
                else
                {
                    grdCommentDetailInfo.Columns[pconst_grdCommentsDetail_ColIndex_Comment1].UniqueName = pconst_grdCommentsDetail_Comment1;
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCommentDetailInfo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdCommentsDetail_CommentDate].Controls[0] as RadDatePicker), (item[pconst_grdCommentsDetail_AttemptID].Controls[0] as RadComboBox));
                }

                if (dtpDueDate.SelectedDate != null)
                    (item[pconst_grdCommentsDetail_AttemptID].Controls[0] as RadComboBox).SelectedValue = "5";
                else
                    (item[pconst_grdCommentsDetail_AttemptID].Controls[0] as RadComboBox).SelectedValue = "3";


                for (int i = 0; i < (item[grdCommentDetailInfo.Columns[pconst_grdCommentsDetail_ColIndex_AttemptID].UniqueName].Controls[0] as RadComboBox).Items.Count; i++)
                {
                    if (i == 1 || i == 4)
                    {
                        (item[grdCommentDetailInfo.Columns[pconst_grdCommentsDetail_ColIndex_AttemptID].UniqueName].Controls[0] as RadComboBox).Items[i].Visible = false;
                    }
                    else
                    {
                        (item[grdCommentDetailInfo.Columns[pconst_grdCommentsDetail_ColIndex_AttemptID].UniqueName].Controls[0] as RadComboBox).Items[i].Visible = true;
                    }

                }
            }
            if (e.Item is GridCommandItem)
            {
                hdfItemCommandLabelName.Value = pconst_grdCommentsDetail_CommentDate + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        private void Display_Message_For_Compulsary_Column(int varItemIndex, string varColumnUniqueName)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (varColumnUniqueName == pconst_grdCommentsDetail_Comment1)
                    {
                        ajxmngr.Alert("Please Specify Proper Comment");
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCommentDetailInfo, varItemIndex, pconst_grdCommentsDetail_Comment);
                    }
                }
                else
                {
                    if (varColumnUniqueName == pconst_grdCommentsDetail_Comment)
                    {
                        ajxmngr.Alert("Please Specify Proper Comment");
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCommentDetailInfo, varItemIndex, pconst_grdCommentsDetail_Comment);
                    }
                }


                if (varColumnUniqueName == pconst_grdCommentsDetail_CommentDate)
                {
                    ajxmngr.Alert("Please Specify Proper Date");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCommentDetailInfo, varItemIndex, pconst_grdCommentsDetail_CommentDate);
                }

                if (varColumnUniqueName == pconst_grdCommentsDetail_AttemptID)
                {
                    ajxmngr.Alert("Please Select Communication Type");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCommentDetailInfo, varItemIndex, pconst_grdCommentsDetail_AttemptID);
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                ajxmngr.Alert(ex.Message);
            }
        }


        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Comments_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(e.Item.ItemIndex, varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdCommentsDetail_Delete] = false;
                                DataSet_Row[pconst_grdCommentsDetail_CommentID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows.Add(DataSet_Row);

                                ViewState["Comments_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdCommentDetailInfo.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdCommentsDetail_Edit] = true;
                                ViewState["Comments_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdCommentDetailInfo.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Comments_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows[(grdCommentDetailInfo.CurrentPageIndex * grdCommentDetailInfo.PageSize) + e.Item.ItemIndex][pconst_grdCommentsDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows[(grdCommentDetailInfo.CurrentPageIndex * grdCommentDetailInfo.PageSize) + e.Item.ItemIndex][pconst_grdCommentsDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows[(grdCommentDetailInfo.CurrentPageIndex * grdCommentDetailInfo.PageSize) + e.Item.ItemIndex][pconst_grdCommentsDetail_Delete].ToString()));
                    ViewState["Comments_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        protected void dsAttempt_Init(object sender, EventArgs e)
        {

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsAttempt, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_TM_Attempt, 1, true);
        }


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)(ViewState["Comments_Detail"]);

            try
            {
                if ((grdCommentDetailInfo.EditItems.Count != 0) || (grdCommentDetailInfo.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCommentDetailInfo);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["Comments_Detail"] as DataSet).Tables[0], pconst_grdCommentsDetail_CommentID, pconst_grdCommentsDetail_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCommentDetailInfo);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (FrombtnDiscard_Click == true && (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["Comments_Detail"] as DataSet).Tables[0], pconst_grdCommentsDetail_CommentID, pconst_grdCommentsDetail_Delete, false) == true))
                {
                    DataRow[] foundRows;
                    foundRows = (ViewState["Comments_Detail"] as DataSet).Tables[0].Select("AttemptID= 7");

                    if (foundRows.Length == 0)
                    {
                        ajxmngr.Alert("If you want to disacrd this case, atleast one discard type of comment should be there.");
                        FrombtnDiscard_Click = false;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCommentDetailInfo);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }




                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdCommentDetailInfo, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["Comments_Detail"] as DataSet).Tables[0], pconst_grdCommentsDetail_ColIndex_ModuleReferenceID, pconst_grdCommentsDetail_ColIndex_Delete, false, pconst_grdCommentsDetail_ColIndex_Comment, pconst_grdCommentsDetail_ColIndex_ProductID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCommentDetailInfo);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }



                if (dtpDueDate.SelectedDate != null && RescheduleReason.SelectedValue == "")
                {
                    ajxmngr.Alert("Please Select Reason For Reschedule.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, RescheduleReason);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varJobInquiryID, int varReferenceID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varJobInquiryID, varReferenceID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdCommentDetailInfo.DataSource = (DataSet)ViewState["Comments_Detail"];
                    grdCommentDetailInfo.VirtualItemCount = (ViewState["Comments_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdCommentDetailInfo.CurrentPageIndex = 0;
                    grdCommentDetailInfo.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #endregion 

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varJobInquiryID, int varReferenceID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varJobInquiryID == 0 && varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCommentDetailInfo);
                    // SQL_MyDataSet_Detail_Information.Tables.Add(SQL_MyDataSet_Detail_Information_TCDDetail.Tables[0].Copy());

                    ViewState["Comments_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Comments_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varJobInquiryID == 0 && varFromClearScreen == false)
                {
                    (ViewState["Comments_Detail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["Comments_Detail_Original"] = (ViewState["PP_TJobInquiry_USA_DataSet"] as DataSet).Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TComments_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry_USA, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, 0, varJobInquiryID, varReferenceID, 0, 0, "", out SQL_MyDataAdapter);
                    Session["Comments_DataAdapter"] = SQL_MyDataAdapter;
                    ViewState["Comments_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Comments_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        protected void grdGLDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (grdCommentDetailInfo.EditItems.Count != 0)
            {
                e.Canceled = true;
                return;
            }
            if (e.CommandName == "RowClick")
            {

                btnSave.Visible = true;
                grdCommentDetailInfo.Visible = true;
                lblCommentsDetail.Visible = true;
                lblDueDate.Visible = true;
                dtpDueDate.Visible = true;
                lblRescheduleReason.Visible = true;
                RescheduleReason.Visible = true;
                //MyDiv.Visible = true;
                ViewState["IsDiscard"] = false;
                ViewState["JobInquiry_EntryID"] = 0;
                ViewState["JobInquiry_EntryReferenceID"] = 0;
                ViewState["CaseNo"] = "";
                ViewState["Status_Discard"] = "";
                ViewState["DueDate"] = null;
                ViewState["CaseNo"] = grdGLDetail.Items[e.Item.ItemIndex]["CaseNo"].Text;
                ViewState["JobInquiry_EntryID"] = grdGLDetail.Items[e.Item.ItemIndex]["JobEntryID"].Text;
                ViewState["JobInquiry_EntryReferenceID"] = grdGLDetail.Items[e.Item.ItemIndex]["ReferenceID"].Text;
                ViewState["Status_Discard"] = grdGLDetail.Items[e.Item.ItemIndex]["Status_Discard"].Text;
                ViewState["IsDiscard"] = grdGLDetail.Items[e.Item.ItemIndex]["IsDiscard"].Text;
                ViewState["DueDate"] = grdGLDetail.Items[e.Item.ItemIndex]["DueDate"].Text;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobInquiry_EntryID"]), Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]), true);


                if (Convert.ToString(ViewState["Status_Discard"]) == "Case hold in Call Center" || Convert.ToString(ViewState["Status_Discard"]) == "Job Delivered")
                {
                    btnDiscard.Visible = false;
                }
                else
                {
                    btnDiscard.Visible = true;
                }
                byte varJobEntryCheckFirstProcess = BL_Common.Form_Common_Method.CheckJobEntry_First_Process(Convert.ToInt32(ViewState["JobInquiry_EntryID"]), Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]));

                if (Convert.ToBoolean(varJobEntryCheckFirstProcess) == true && Convert.ToBoolean(ViewState["CanCaseDiscard"]) == false)
                {
                    btnDiscard.Enabled = false;
                }
                else
                {
                    btnDiscard.Enabled = true;
                }


                if (Convert.ToBoolean(ViewState["IsDiscard"]) == true)
                {
                    btnDiscard.ForeColor = System.Drawing.Color.Red;
                    btnDiscard.Text = "Keep";
                }
                else
                {
                    btnDiscard.ForeColor = System.Drawing.Color.Green;
                    btnDiscard.Text = "Discard";
                }

                if (lnkbtnScanDocument.Enabled == true)
                {
                    lnkbtnScanDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToString(ViewState["CaseNo"]).Trim() + "','" + true + "');");
                }

            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    int varError_Number = 0;
                    int varCommentID;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        //$$$ If Screen is in edit mode then update record   

                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = (DataSet)ViewState["Comments_Detail"];


                        try
                        {

                            if (dtpDueDate.SelectedDate != null && dtpDueDate.SelectedDate <= Convert.ToDateTime(ViewState["DueDate"]))
                            {
                                ajxmngr.Alert("New Due Date Should be Greater than Imression Date");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDueDate);
                                return;
                            }
                            varError_Number = objWS_ProductionPlanning.PP_TComments_Save_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments,
                            Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]),
                            Convert.ToInt32(ViewState["JobInquiry_EntryID"]),
                            Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry_USA),
                            Convert.ToInt32(ViewState["JobInquiry_EntryID"]),
                            Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]),
                            objLogin_Information.LoginUserID,
                            objLogin_Information.LoginUserID,
                            objLogin_Information.LoginRoleTypeID,
                            out varCommentID, (ViewState["Comments_Detail"] as DataSet), (ViewState["Comments_Detail"] as DataSet));
                            Sql_MyDataSet = null;

                            if (dtpDueDate.SelectedDate != null)
                            {
                                objWS_ProductionPlanning.Update_DueDate(Convert.ToString(ViewState["CaseNo"]).Trim(),
                                Convert.ToDateTime(dtpDueDate.SelectedDate), "".Trim(), objLogin_Information.LoginUserID,
                                Convert.ToInt32(RescheduleReason.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : RescheduleReason.SelectedValue));

                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDueDate);
                            }

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                if ((bool)(ViewState["ScreenInEditMode"]) == true)
                                {
                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobInquiry_EntryID"]), Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]), false);
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                                }
                                else
                                {
                                    Clear_Page_Control();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
                                }
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                            }
                        }
                        catch (Exception ex)
                        {
                            ajxmngr.Alert(ex.Message);
                        }


                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                    }

                    finally
                    {
                        objWS_ProductionPlanning.Dispose();
                    }
                }
            }
        }

        protected void grdGLDetail_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdGLDetail.Rebind();
        }


        protected void btnDiscard_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                FrombtnDiscard_Click = true;
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    int varError_Number = 0;
                    int varCommentID;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        //$$$ If Screen is in edit mode then update record   

                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = (DataSet)ViewState["Comments_Detail"];

                        varError_Number = objWS_ProductionPlanning.PP_TComments_Save_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments,
                        Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]),
                        Convert.ToInt32(ViewState["JobInquiry_EntryID"]),
                        Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry_USA),
                        Convert.ToInt32(ViewState["JobInquiry_EntryID"]),
                        Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]),
                        objLogin_Information.LoginUserID,
                        objLogin_Information.LoginUserID,
                        objLogin_Information.LoginRoleTypeID,
                        out varCommentID, (ViewState["Comments_Detail"] as DataSet), (ViewState["Comments_Detail"] as DataSet));
                        Sql_MyDataSet = null;

                        //$$$ If update into database is sucessful
                        if (varError_Number == 0)
                        {
                            varError_Number = objWS_ProductionPlanning.DiscardCase(
                        Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry),
                        Convert.ToInt32(ViewState["JobInquiry_EntryID"]),
                        Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]),
                        objLogin_Information.LoginUserID,
                        objLogin_Information.LoginRoleTypeID,
                        btnDiscard.ForeColor == System.Drawing.Color.Green ? true : false);
                            if (btnDiscard.ForeColor == System.Drawing.Color.Green)
                            {
                                btnDiscard.ForeColor = System.Drawing.Color.Red;
                                btnDiscard.Text = "Keep";
                                //chkDiscard.Checked = true;
                            }
                            else
                            {
                                btnDiscard.ForeColor = System.Drawing.Color.Green;
                                btnDiscard.Text = "Discard";
                                //chkDiscard.Checked = false;
                            }
                            Sql_MyDataSet = null;
                            if ((bool)(ViewState["ScreenInEditMode"]) == true)
                            {
                                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["JobInquiry_EntryID"]), Convert.ToInt32(ViewState["JobInquiry_EntryReferenceID"]), false);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                            }
                            else
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
                            }
                        }
                        else
                        {
                            FrombtnDiscard_Click = false;
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        FrombtnDiscard_Click = false;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                    }

                    finally
                    {
                        objWS_ProductionPlanning.Dispose();
                    }
                }
            }
        }

    }
}