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

namespace DentaSoft.Reports1
{
    public partial class pg_pp_VerifyChallanNo_RX : System.Web.UI.Page
    {

        #region Varible_Declaration

        const byte pconstDataSet_Table_Customer = 0;
        const byte pconstDataSet_Table_Customer_Detail = 0;


        const string pconst_grdChallannorx_Delete = "Delete";
        const string pconst_grdChallannorx_Edit = "Edit";
        const string pconst_grdChallannorx_Select = "Select";

        //WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        const int pconst_grdChallannorx_ColIndex_Delete = 0;
        const int pconst_grdChallannorx_ColIndex_Edit = 1;
        const int pconst_grdChallannorx_ColIndex_Select = 2;

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["Page_PP_VerifyJobCart_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["Page_PP_VerifyJobCart_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_ChallanNo, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Page_PP_VerifyJobCart_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //for Page Load Warning Message
                    //string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();
                    //if (LiveUrl != "")
                    //{
                    //    HyperLiveUrl.Text = LiveUrl;
                    //    HyperLiveUrl.NavigateUrl = LiveUrl;
                    //    tltpPageLoadMessage.Show();
                    //}


                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Operation_Button();
                    //btnGetDetails_Click(null, null);
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["Product_Edit_Row"] = true;
                    ViewState["RefDocReferenceID"] = 0;
                    ViewState["Search_From_TextChange"] = false;
                    if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    {
                        txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                        txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                        hdfOrganizationUnit.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                        txtOrganizationUnitCode.ReadOnly = true;

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }
        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                if (txtOrganizationUnitCode.Text == "" && txtTrackingno.Text == "" && txtRefDocNo.Text == "" && dtpRefDocDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Provide Any One Filter Criteria.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                    return;
                }
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();

                ds = objWS_ProductionPlanning.RPT_Challan_No_Report(txtTrackingno.Text, txtRefDocNo.Text, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnit.Value == "" ? "0" : hdfOrganizationUnit.Value), Convert.ToDateTime(dtpRefDocDate.SelectedDate == null ? objLogin_Information.NullDate : dtpRefDocDate.SelectedDate), Convert.ToInt16(cmbVerifyStatus.SelectedValue),
                    Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate), txtImpressionNo.Text);

                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                Session["PP_TJobsEntry_Detail_DataSet"] = ds;
                grdChallannorx.DataSource = Session["PP_TJobsEntry_Detail_DataSet"];
                grdChallannorx.DataBind();
                if (ds != null)
                {
                    grdChallannorx.DataSource = ds;
                    grdChallannorx.VirtualItemCount = (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdChallannorx.Rebind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
            }
        }


        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, txtRefDocNo, txtRefDocNo.ID, lmgbtnRefDocNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
        }
        #endregion

        protected void imgbtnRefDocNo_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNo_TextChange(sender, e);
        }

        protected void txtRefDocNo_TextChange(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtRefDocNo.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(txtRefDocNo.ID.ToString()), out My_DataRow,
            BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtRefDocNo.Text.ToString(), txtTrackingno.Text, 0, 0, 0, 1);

            ViewState["ImageButtonClicked"] = false;
            hdfRefDocID.Value = My_DataRow["ID"].ToString();
            hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            hdfRefDocSoftwaresubComponentID.Value = BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery.ToString();
            txtRefDocNo.Text = My_DataRow["TransactionNumber"].ToString();
            if (hdfRefDocID.Value != "")
            {
                dtpRefDocDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString() == "" ? objLogin_Information.NullDate.ToString() : My_DataRow["TransactionDate"].ToString());
            }
            if (txtRefDocNo.Text == "")
            {
                dtpRefDocDate.SelectedDate = null;
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });


            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent_Grid.Length == 1)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                        }

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerPortal_Branch:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtTrackingno.ID.ToString())
                                        {
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            //varControlArrayList.Add(dtpTransactionDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                        }
                                        if (varSearchComponent[2].ToString() == txtRefDocNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocID);
                                            varControlArrayList.Add(hdfRefDocReferenceID);
                                            varControlArrayList.Add(txtRefDocNo);
                                            varControlArrayList.Add(dtpRefDocDate);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);
                                            if (txtRefDocNo.Text == "")
                                            {
                                                dtpRefDocDate.SelectedDate = null;
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtTrackingno.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtTrackingno);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnit);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrganizationUnit.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                        hdfSearchComponent.Value = "";
                    }
                    break;
            }
        }

        protected void grdChallannorx_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdChallannorx.DataSource = (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet);
            }
        }

        protected void grdChallannorx_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (
                  (e.CommandName == RadGrid.PerformInsertCommandName)
                  || (e.CommandName == RadGrid.UpdateCommandName)
                  || (e.CommandName == RadGrid.DeleteCommandName)
                 )
            {
                Update_Single_Row_In_Dataset(e);

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["PP_TJobsEntry_Detail_DataSet"] = null;
                Session["PP_TJobsEntry_Detail_DataSet"] = (Session["Admin_TProductCorrection_Detail_DataSet_Original"] as DataSet).Copy();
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
                ViewState["Set_Edit_Delete_Column"] = true;
                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdChallannorx.EditItems.Count != 0) || (grdChallannorx.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        protected void grdChallannorx_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdChallannorx.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdChallannorx, (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0], pconst_grdChallannorx_Edit, pconst_grdChallannorx_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TJobsEntry_Detail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);
                    if (e.Canceled == false)
                    {
                        if (e.Item.OwnerTableView.IsItemInserted)
                        {
                            DataSet_Row[pconst_grdChallannorx_Delete] = false;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                            Session["PP_TJobsEntry_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                        }
                        else
                        {
                            DataSet_Row[pconst_grdChallannorx_Edit] = true;
                            Session["PP_TJobsEntry_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                        }
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdChallannorx.Items.Count + " );", true);
                        ViewState["Detail_Info_Changed"] = true;
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TJobsEntry_Detail_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdChallannorx_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdChallannorx_Delete]);
                    Session["PP_TJobsEntry_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void dsJobDeliveryMode_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsJobDeliveryMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReceivingMode, objLogin_Information.LoginLanguageID, true);
        }

        protected void lnkbtnview_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            int varJobEntryID, varJobEntryReferenceID;
            string varImpressionNo = "";

            varJobEntryID = Convert.ToInt32(item["JobEntryID"].Text);
            varJobEntryReferenceID = Convert.ToInt32(item["JobEntryReferenceID"].Text);
            varImpressionNo = Convert.ToString(item["Impression"].Text);
            imgbtnview.ForeColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Enum_Hyperlink_Visited);
            string varSource = item["EntrySource"].Text;
            int varStepID = Convert.ToInt32(item["StepID"].Text);
            if (varImpressionNo != "")
            {
                Page page = HttpContext.Current.CurrentHandler as Page;
                ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobCardPrint( '" + varJobEntryID + "','" + varJobEntryReferenceID + "','" + varImpressionNo + "','" + varSource + "','" + varStepID + "')", true);
            }
        }


        protected void lnkbtnviewJobDetail_Click(object sender, EventArgs e)
        {
            LinkButton lnkbtnviewJobDetail = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)lnkbtnviewJobDetail.NamingContainer;
            string varImpressionNo = "";
            varImpressionNo = item["Impression"].Text;
            lnkbtnviewJobDetail.ForeColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Enum_Hyperlink_Visited);
            Page page = HttpContext.Current.CurrentHandler as Page;
            // ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobEntry_RXImageWindow(" + varJobEntryID + ",'" + varJobEntryReferenceID + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TExploreJobs) + ")", true);
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobEntry_DetailWindow('" + varImpressionNo + "')", true);

        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        protected void imgbtnOrganizationUnitCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }
        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfOrganizationUnit.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
            }
        }

        protected void grdChallannorx_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdChallannorx.Rebind();
        }
        protected void gridBtnExcel_Click(object sender, EventArgs e)
        {
            if ((Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Columns["CustomerBranchID"] != null)
            {
                (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("CustomerBranchID");
                (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("CustomerID");
                (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("JobEntryID");
                (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("JobEntryReferenceID");
                (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Columns.Remove("JobDeliveryModeID");
            }
            ExportToExcel(Session["PP_TJobsEntry_Detail_DataSet"] as DataSet);

        }
        #region V!vEk
        protected void lnkbtnVerify_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                LinkButton imgbtnverify = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnverify.NamingContainer;
                string varImpressionNo = "";
                varImpressionNo = item["Impression"].Text;
                int varVerifyById = objLogin_Information.LoginUserID;
                int returnVal = objWS_ProductionPlanning.Insert_PP_TDelivery_Verification(varImpressionNo, varVerifyById);
                if (returnVal == 0)
                {
                    btnGetDetails_Click(null, EventArgs.Empty);
                }

            }
            catch
            {
            }
        }
        #endregion
        private void ExportToExcel(DataSet MyDataset)
        {
            DataTable dt = new DataTable();

            dt = MyDataset.Tables[0].Copy();

            string FileName = "Verify Challan No.";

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
        protected void lnkbtnViewOtherDocs_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string varImpressionNo = "";
            varImpressionNo = item["Impression"].Text;
            imgbtnview.Attributes.Add("OnClick", "Open_ScanDocument('" + varImpressionNo + "','" + false + "','')");
        }

        protected void grdChallannorx_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by amit on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                if (Convert.ToBoolean((ViewState["Page_PP_VerifyJobCart_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                {
                    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                    BtnExceltoExcel.Visible = false;
                }
            }
            //End
        }
    }
}
