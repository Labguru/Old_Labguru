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
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.Reports1
{
    public partial class pg_rpt_pp_CustomerOutstandingLocal : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["RPT_PP_CutomerOutstanding_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["RPT_PP_CutomerOutstanding_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                cmbCity.SelectedIndex = 0;
                cmbStation.SelectedIndex = 0;
                cmbState.SelectedIndex = 0;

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
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerOutStandingLocal, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["RPT_PP_CutomerOutstanding_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbState, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 5,objLogin_Information.LoginUserID);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");

                    DataSet ds = new DataSet();
                    ds = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCutomerOutstandinglocal);
                    ViewState["PP_MCustomerOutStandinglocal_DataSet"] = ds;
                    ViewState["PP_MCustomerOutStandinglocal_DataSet_Org"] = (ViewState["PP_MCustomerOutStandinglocal_DataSet"] as DataSet).Copy();
                    grdCutomerOutstandinglocal.DataSource = ViewState["PP_MCustomerOutStandinglocal_DataSet"];
                    grdCutomerOutstandinglocal.DataBind();
                    ViewState["Set_Edit_Delete_Column"] = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                //break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {

                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                            if (hdfCustomerID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbState);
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
                    break;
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
            }
        }
        protected void grdCutomerOutstandinglocal_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdCutomerOutstandinglocal.Items.Count; i++)
                {
                    grdCutomerOutstandinglocal.Items[i].Edit = true;
                }
                grdCutomerOutstandinglocal.Rebind();
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdCutomerOutstandinglocal_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCutomerOutstandinglocal.DataSource = (ViewState["PP_MCustomerOutStandinglocal_DataSet"] as DataSet).Tables[0];
            }
        }

        protected void grdCutomerOutstandinglocal_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdCutomerOutstandinglocal.Rebind();
            ViewState["Set_Edit_Delete_Column"] = true;
            
        }

        protected void grdCutomerOutstandinglocal_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
            }
        }

        protected void imgCallHistory_Click(object sender, EventArgs e)
        {
            Label1.Text = "";
            ImageButton imgbtnview = sender as ImageButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            try
            {
                int varCustomerID = 0;
                string varCustomerCode = "";
                string varCustomer = "";

                varCustomerID = Convert.ToInt32(item["CustomerID"].Text == "&nbsp;" ? (item["CustomerID"].Controls[0] as RadNumericTextBox).Text : item["CustomerID"].Text);
                varCustomer = (item["Customer"].Text == "&nbsp;" ? (item["Customer"].Controls[0] as TextBox).Text : item["Customer"].Text);
                varCustomerCode = (item["Code"].Text == "&nbsp;" ? (item["Code"].Controls[0] as TextBox).Text : item["Code"].Text);

                if (varCustomerID != 0)
                {
                    lblContact.Text = "CONTACT DETAILS FOR CUSTOMER : " + (item["Code"].FindControl("lnkbtnCode") as LinkButton).Text; ;
                    ViewState["CustomerID"] = varCustomerID;
                    Search_Detail_Information_For_ClassInformation();
                    Set_Grid_Value_From_DataSet();
                    tltpCallHistory.Show();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_ProductionPlanning = null;
            }
        }

        protected void gridBtnExcel_Click(object sender, EventArgs e)
        {

            if ((ViewState["PP_MCustomerOutStandinglocal_DataSet"] as DataSet).Tables[0].Columns["CustomerID"] != null)
            {
                (ViewState["PP_MCustomerOutStandinglocal_DataSet"] as DataSet).Tables[0].Columns.Remove("CustomerID");
                (ViewState["PP_MCustomerOutStandinglocal_DataSet"] as DataSet).Tables[0].Columns.Remove("GeneralLedgerAccountID");
            }
            DataTable dt = new DataTable();
            dt = (ViewState["PP_MCustomerOutStandinglocal_DataSet"] as DataSet).Tables[0].Copy();
            foreach (DataColumn dc in dt.Columns)
            {
                if (dc.ColumnName == "Code")
                    dc.ColumnName = "Code";
                if (dc.ColumnName == "LastFollowUpDate")
                    dc.ColumnName = "Last FollowUp Date";
            }
            string FileName = "Customer Outstanding Local";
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

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet()
        {
            try
            {
                if (Search_Detail_Information() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdCallHistory.DataSource = (ViewState["PP_TPaymentCallHistory_DataSet"] as DataSet).Tables[0];
                    grdCallHistory.VirtualItemCount = (ViewState["PP_TPaymentCallHistory_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdCallHistory.DataBind();
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                throw ex;
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information()
        {
            DataSet PP_TPaymentCallHistory_DataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                PP_TPaymentCallHistory_DataSet = objWS_ProductionPlanning.Search_CallHistoryForPayment(0, Convert.ToInt32(ViewState["CustomerID"]), Convert.ToString(ViewState["InvoiceNo"]));
                ViewState["PP_TPaymentCallHistory_DataSet"] = PP_TPaymentCallHistory_DataSet;
                Session["PP_TPaymentCallHistory_DataSet_Original"] = PP_TPaymentCallHistory_DataSet.Copy();

                ViewState["Set_Edit_Delete_Column"] = true;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                PP_TPaymentCallHistory_DataSet = null;
            }

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            Label1.Text = "";

            try
            {
                if ((grdCallHistory.EditItems.Count != 0) || (grdCallHistory.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCallHistory);
                    return;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_TPaymentCallHistory_DataSet"] as DataSet).Tables[0], "Date", "Delete", false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCallHistory);
                    return;
                }
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                objWS_ProductionPlanning.Save_CallHistoryForPayment(Convert.ToInt32(ViewState["CustomerID"]), Convert.ToString(ViewState["InvoiceNo"]), objLogin_Information.LoginUserID, (ViewState["PP_TPaymentCallHistory_DataSet"] as DataSet));
                Label1.Text = "Record Save Successfully";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCallHistory);
                tltpCallHistory.Show();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_ProductionPlanning = null;
            }
        }


        #endregion

        #region Grid AttemptsDetailInfo

        protected void grdCallHistory_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdCallHistory.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCallHistory, (ViewState["PP_TPaymentCallHistory_DataSet"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdCallHistory_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCallHistory.DataSource = (ViewState["PP_TPaymentCallHistory_DataSet"] as DataSet);
            }
        }

        protected void grdCallHistory_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }

            if (
                      (e.CommandName == RadGrid.EditCommandName)
                   || (e.CommandName == RadGrid.UpdateCommandName)
                   || (e.CommandName == RadGrid.DeleteCommandName)
                    )
            {
                if ((grdCallHistory.Items[e.Item.ItemIndex]["CallID"].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                   && (e.CommandName == RadGrid.EditCommandName || e.CommandName == RadGrid.DeleteCommandName))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("You can not Edit or Delete Information once saved.");
                }
                else
                {
                    Update_Single_Row_In_Dataset(e);
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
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
                    else
                    {
                        ViewState["Set_Edit_Delete_Column"] = true;
                        grdCallHistory.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdCallHistory.EditItems.Count != 0 || grdCallHistory.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    DataSet PP_TPaymentCallHistory_DataSet = new DataSet();
                    PP_TPaymentCallHistory_DataSet = (DataSet)ViewState["PP_TPaymentCallHistory_DataSet"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet PP_TPaymentCallHistory_DataSet = new DataSet();
                PP_TPaymentCallHistory_DataSet = (DataSet)ViewState["PP_TPaymentCallHistory_DataSet"];
                ViewState["PP_TPaymentCallHistory_DataSet"] = PP_TPaymentCallHistory_DataSet;
            }

        }

        protected void grdCallHistory_ItemCreated(object sender, GridItemEventArgs e)
        {

        }

        protected void grdCallHistory_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCallHistory, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item["Comments#"].Controls[0] as TextBox).TextMode = TextBoxMode.MultiLine;
                (item["Comments#"].Controls[0] as TextBox).Rows = 3;
                if ((item["Date#"].Controls[0] as RadDatePicker).SelectedDate == null)
                {
                    (item["Date#"].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate.Date;
                }
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCallHistory, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item["Date#"].Controls[0] as RadDatePicker), (item["Comments#"].Controls[0] as TextBox));
            }
        }

        private void Display_Message_For_Compulsary_Column(int varItemIndex, string varColumnUniqueName)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == "Date#")
                {
                    ajxmngr.Alert("Please Provide Date");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCallHistory, varItemIndex, "Date#");
                }
                if (varColumnUniqueName == "Comments#")
                {
                    ajxmngr.Alert("Please Provide Comments");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCallHistory, varItemIndex, "Comments#");
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCallHistory);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet PP_TPaymentCallHistory_DataSet = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    PP_TPaymentCallHistory_DataSet = (DataSet)ViewState["PP_TPaymentCallHistory_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = PP_TPaymentCallHistory_DataSet.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = PP_TPaymentCallHistory_DataSet.Tables[0].Rows[e.Item.ItemIndex];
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
                                DataSet_Row["Delete"] = false;
                                DataSet_Row["CallID"] = 0;
                                DataSet_Row["Edit"] = false;

                                PP_TPaymentCallHistory_DataSet.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["PP_TPaymentCallHistory_DataSet"] = PP_TPaymentCallHistory_DataSet;
                                grdCallHistory.VirtualItemCount = PP_TPaymentCallHistory_DataSet.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row["Edit"] = true;
                                ViewState["PP_TPaymentCallHistory_DataSet"] = PP_TPaymentCallHistory_DataSet;
                            }
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    PP_TPaymentCallHistory_DataSet = (DataSet)ViewState["PP_TPaymentCallHistory_DataSet"];
                    PP_TPaymentCallHistory_DataSet.Tables[0].Rows[(grdCallHistory.CurrentPageIndex * grdCallHistory.PageSize) + e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((PP_TPaymentCallHistory_DataSet.Tables[0].Rows[(grdCallHistory.CurrentPageIndex * grdCallHistory.PageSize) + e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(PP_TPaymentCallHistory_DataSet.Tables[0].Rows[(grdCallHistory.CurrentPageIndex * grdCallHistory.PageSize) + e.Item.ItemIndex]["Delete"].ToString()));
                    ViewState["PP_TPaymentCallHistory_DataSet"] = PP_TPaymentCallHistory_DataSet;
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCallHistory);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                PP_TPaymentCallHistory_DataSet = null;
            }
        }

        #endregion

        #region Search_Detail_Information_For_ClassInformation //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_For_ClassInformation()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Info_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator,
                      BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                      BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info,
                      objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["CustomerBranchID"]), 0, false, true, false, true);

                SQL_MyDataSet_Info_Information = BL_Common.Common_Admin_ClassDetailInformation.Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0,
                Convert.ToInt32(ViewState["CustomerBranchID"]), 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info));
                grdContactInformation.DataSource = SQL_MyDataSet_Info_Information.Tables[0].Select("ClassManagementID = " + Convert.ToInt32(cmbContact.SelectedValue));
                grdContactInformation.DataBind();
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

        #endregion

        protected void cmbState_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbCity.SelectedValue = "0";
            cmbCity.Text = "";
            cmbCity.Items.Clear();
            cmbStation.Items.Clear();
            if (cmbState.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCity, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbState.SelectedValue, 1,0);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCity);
            }
            else
            {
                cmbState.SelectedValue = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbState);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }
        protected void cmbCity_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbStation.SelectedValue = "0";
            cmbStation.Text = "";
            cmbStation.Items.Clear();
            if (cmbCity.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStation, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbCity.SelectedValue, 2,0);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStation);
            }
            else
            {
                cmbCity.SelectedValue = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCity);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }
        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                  (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0);
            ViewState["ImageButtonClicked"] = false;
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDescription.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbState);
            }
        }
        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void lnkbtnCode_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                WS_DentaSoft.WS_Reports objWS_Report;
                objWS_Report = new WS_DentaSoft.WS_Reports();
                short varSoftwareSubComponent = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement);
                short varReportTypeID = 1;
                bool varShowPhaseWise = true;
                bool varIsConsolidated = false;
                bool varIsLedgerStatement = true;
                byte varNatureOfBusinessID = 0;
                string varNatureOfBusiness = "";
                int varChartofaccountID = 0;
                string varChartofaccountCode = "";
                string varChartofaccount = "";
                int varCompanyID = 0;
                string varCompanyCode = "";
                string varCompany = "";
                byte varCurrencyID = 0;
                int varGLAccountGroupID = 0;
                string varGLAccountGroupCode = "";
                string varGLAccountGroup = "";
                int varGLAccountID = 0;
                string varGLAccountCode = "";
                string varGLAccount = "";
                byte varSelectionType = 1;
                string varSelection = "Select Single";
                DateTime varFromDate;
                DateTime varToDate;
                bool varIsAccountGroup = false;
                bool varIsLedgerGroup = false;
                bool varIncludeZeroBalance = true;
                bool varIndividualPages = false;
                bool varDisplayInformationInLocalCurrency = false;
                string varLedger_Stmt_Acct_ActyDataSetName = "NewDataSet";
                string varLedger_Stmt_Acct_ActyTableName = "Table1";
                int varOrderBy = 1;
                bool varShowRemarksParticular = false;
                int varOrganizationunitID = 0;

                DataSet varLedger_Stmt_Acct_ActyxmlText = null;
                varFromDate = DateTime.Now.AddDays(-365);
                varToDate = DateTime.Now;

                varCurrencyID = Convert.ToByte(objLogin_Information.LocalCurrencyID);
                varChartofaccountID = Convert.ToInt32(objLogin_Information.LoginCompanyChartOfAccountID.ToString());
                varCompanyID = Convert.ToInt32(objLogin_Information.LoginCompanyID.ToString());

                varOrganizationunitID = Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID);
                // varGLAccountID = Convert.ToInt32((item["GeneralLedgerAccountID"].Controls[0] as TextBox).Text);
                // varGLAccountID = Convert.ToInt32((item["GeneralLedgerAccountID"]).Text);

                varGLAccountID = Convert.ToInt32((grdCutomerOutstandinglocal.Items[item.ItemIndex]["GeneralLedgerAccountID"].Controls[0] as TextBox).Text);

                ReportDocument myReportDocument = new ReportDocument();
                myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_acc_LedgerStatement.rpt"));

                if (objWS_Report.Ledger_Statement_Detail_Account_Activity_New(Session, this, myReportDocument,
                varSoftwareSubComponent, varReportTypeID, varShowPhaseWise, varIsConsolidated, varIsLedgerStatement, varNatureOfBusinessID, varNatureOfBusiness,
                varChartofaccountID, varChartofaccountCode, varChartofaccount, varCompanyID, varCompanyCode, varCompany, varCurrencyID, varGLAccountGroupID,
                varGLAccountGroupCode, varGLAccountGroup, varGLAccountID, varGLAccountCode, varGLAccount, varSelectionType, varSelection, varFromDate, varToDate,
                varIsAccountGroup, varIsLedgerGroup, varIncludeZeroBalance, varIndividualPages, varDisplayInformationInLocalCurrency, varLedger_Stmt_Acct_ActyDataSetName,
                varLedger_Stmt_Acct_ActyTableName, varLedger_Stmt_Acct_ActyxmlText, varOrderBy, varShowRemarksParticular, varOrganizationunitID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                    return;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCutomerOutstandinglocal);
            }
        }
        protected void btnGetDetails_Click(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //if (!string.IsNullOrEmpty(hdfCustomerID.Value))
                //{
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                ds = objWS_ProductionPlanning.Show_PP_CustomerOutstandingLocal(Session, this.Page,
                 objLogin_Information.LoginRoleTypeID,
                 objLogin_Information.LoginUserID,
                 objLogin_Information.LoginOrganizationUnitID,
                 objLogin_Information.LoginReferenceID,
                 objLogin_Information.LoginCompanyID,
                 Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                 Convert.ToInt32(cmbState.SelectedValue == "0" ? "0" : cmbState.SelectedValue),
                 Convert.ToInt32(cmbCity.SelectedValue == "" ? "0" : cmbCity.SelectedValue),
                 Convert.ToInt32(cmbStation.SelectedValue == "" ? "0" : cmbStation.SelectedValue));
                ViewState["PP_MCustomerOutStandinglocal_DataSet"] = ds;
                grdCutomerOutstandinglocal.DataSource = ViewState["PP_MCustomerOutStandinglocal_DataSet"];
                grdCutomerOutstandinglocal.VirtualItemCount = ds.Tables[0].Rows.Count;
                grdCutomerOutstandinglocal.Rebind();
                ViewState["Set_Edit_Delete_Column"] = true;
                if (ds != null)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        txtCustomerCode.Text = "";
                        txtCustomerDescription.Text = "";
                        hdfCustomerID.Value = "";
                        ajxmngr.Alert("No Record Found");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                }
                //}
                //else
                //{
                //    ajxmngr.Alert("Please Provide Customer");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                //}

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void grdCutomerOutstandinglocal_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by amit on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                if (Convert.ToBoolean((Session["RPT_PP_CutomerOutstanding_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                {
                    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                    BtnExceltoExcel.Visible = false;
                }
            }
            //End
        }
    }
}
