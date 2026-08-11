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
using Ionic.Zip;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_CustomerFeedback_Portal : System.Web.UI.Page
    {

        #region Varibles_Declaration
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_Common objWS_Common;

        const byte pconstDataSet_Table_PP_CustomerFeedback = 0;

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    DataSet SearchResult = new DataSet();

                    ViewState["SetReadOnlyColumn_Attachment"] = true;

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_CustomerFeedback_Portal, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_CustomerFeedback_Portal_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    Set_Grid_Value_From_DataSet_FirstTime();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomer, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginOrganizationUnitID, "",0, objLogin_Information.LoginUserID, 0, 0, 1);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefCustomer, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Bothcode, objLogin_Information.LoginOrganizationUnitID, "", 0, objLogin_Information.LoginUserID, 0, 0, 4);
                    ViewCustomerFeedback_Report();
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, CmbSupplyType);

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, CmbSupplyType);
                }
                finally
                {
                    objLogin_Information = null;
                }
            }
        }

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                grdCustomerFeedback_Portal.Enabled = true;
                cmbCustomer.SelectedValue = "0";
                cmbOffice.SelectedValue = "0";
                cmbOffice.Text = ""; ;
                cmbOffice.Items.Clear();
                cmbRefCustomer.SelectedValue = "0";
                cmbRefCustomer.Text = "";
                txtPatient.Text = "";
                txtImpNo.Text = "";
                dtpStartingDate.SelectedDate = null;
                dtpEndingDate.SelectedDate = null;

                if (ViewState["PP_CustomerFeedback_Portal"] != null)
                {
                    (ViewState["PP_CustomerFeedback_Portal"] as DataSet).Tables[0].Rows.Clear();
                    grdCustomerFeedback_Portal.DataSource = (ViewState["PP_CustomerFeedback_Portal"] as DataSet).Tables[0];
                    grdCustomerFeedback_Portal.DataBind();
                }

                lblRecordCount.Text = "No of Record(s) : " + 0;
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, CmbSupplyType);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        protected void ajxmngr_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            //switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            //{
            //    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
            //        {
            //            if (varSearchComponent_Grid.Length == 1)
            //            {
            //                if (varSearchComponent.Length > 2)
            //                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
            //            }
            //            else
            //            {
            //                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
            //            }
            //            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
            //            {
            //                switch (Convert.ToInt16(varSearchComponent[1]))
            //                {
                                
            //                }
            //                Session[BL_Common.Common.Const_Search_Component_Session] = null;
            //                hdfSoftwareSubComponentID.Value = "";
            //                hdfSearchComponent.Value = "";
            //            }
            //        }
            //        break;
            //}
        }

        protected void ViewCustomerFeedback_Report()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SearchResult = new DataSet();

            if (ViewState["PP_CustomerFeedback_Portal"] != null && (ViewState["PP_CustomerFeedback_Portal"] as DataSet).Tables[0].Rows.Count != 0)
            {
                (ViewState["PP_CustomerFeedback_Portal"] as DataSet).Tables[0].Rows.Clear();
                grdCustomerFeedback_Portal.DataSource = (ViewState["PP_CustomerFeedback_Portal"] as DataSet).Tables[0];
                grdCustomerFeedback_Portal.VirtualItemCount = (ViewState["PP_CustomerFeedback_Portal"] as DataSet).Tables[pconstDataSet_Table_PP_CustomerFeedback].Rows.Count;
                grdCustomerFeedback_Portal.Rebind();
                lblRecordCount.Text = "No of Record(s) : " + 0;
            }

            objWS_ProductionPlanning.PP_CustomerFeedback_Portal_Select(
                   BL_Common.Common.Enum_SoftwareSubComponent.PP_CustomerFeedback_Portal,
                   objLogin_Information.LoginOrganizationUnitID,
                   objLogin_Information.LoginCompanyID,
                   Convert.ToInt32(cmbCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomer.SelectedValue),
                   Convert.ToInt32(cmbOffice.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOffice.SelectedValue),
                   Convert.ToInt32(cmbRefCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefCustomer.SelectedValue),
                   txtPatient.Text.Trim(),
                   txtImpNo.Text.Trim(),
                   Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                   Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate), 
                   out SearchResult);


            ViewState["PP_CustomerFeedback_Portal"] = SearchResult;

            lblRecordCount.Visible = true;
            lblRecordCount.Text = "No of Record(s) : " + SearchResult.Tables[0].Rows.Count;

            grdCustomerFeedback_Portal.DataSource = SearchResult;
            grdCustomerFeedback_Portal.VirtualItemCount = (ViewState["PP_CustomerFeedback_Portal"] as DataSet).Tables[pconstDataSet_Table_PP_CustomerFeedback].Rows.Count;
            grdCustomerFeedback_Portal.Rebind();
        }

        protected void cmbCustomer_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SearchResult = new DataSet();

            cmbOffice.SelectedValue = "0";
            cmbOffice.Text = "";
            cmbOffice.Items.Clear();
        }

        protected void cmbRefCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOffice, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Boundcode, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, cmbRefCustomer.SelectedValue, 0, 2);

            //(ViewState["PP_CustomerFeedback_Portal"] as DataSet).Tables[pconstDataSet_Table_PP_CustomerFeedback].Rows.Clear();
            //grdCustomerFeedback_Portal.DataSource = (DataSet)ViewState["PP_CustomerFeedback_Portal"];
            //grdCustomerFeedback_Portal.DataBind();
        }

        //protected void cmbOffice_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        //{

        //    ViewCustomerFeedback_Report();

        //}

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        #region grdCustomerFeedback_Portal
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Set_Grid_Value_From_DataSet_FirstTime()
        {
            DataSet SQL_My_DataSet;
            try
            {
                SQL_My_DataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCustomerFeedback_Portal);

                ViewState["PP_CustomerFeedback_Portal"] = SQL_My_DataSet;
                ViewState["PP_CustomerFeedback_Portal_Original"] = SQL_My_DataSet.Copy();
                grdCustomerFeedback_Portal.DataSource = (DataSet)ViewState["PP_CustomerFeedback_Portal"];
                grdCustomerFeedback_Portal.DataBind();
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_My_DataSet = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void grdCustomerFeedback_Portal_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_Attachment"] == true)
            {
                ViewState["SetReadOnlyColumn_Attachment"] = false;
            }
        }

        protected void grdCustomerFeedback_Portal_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCustomerFeedback_Portal.DataSource = (ViewState["PP_CustomerFeedback_Portal"] as DataSet);
            }
        }

        protected void grdCustomerFeedback_Portal_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCustomerFeedback_Portal, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            //BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCustomerFeedback_Portal, e);


            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCustomerFeedback_Portal, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item["StatusID"].Controls[0] as RadComboBox), (item["Weight"].Controls[0] as RadNumericTextBox));


            }
        }

        protected void grdCustomerFeedback_Portal_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdCustomerFeedback_Portal_Row"] = e;
            }
        }

        protected void grdCustomerFeedback_Portal_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdCustomerFeedback_Portal.Rebind();
            ViewState["CustomerFeedback_Edit_Row"] = true;
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CustomerFeedback_Portal"];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {

                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdCustomerFeedback_Portal.ID)
                        {
                            //Paging
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdCustomerFeedback_Portal.PageSize * grdCustomerFeedback_Portal.CurrentPageIndex) + e.Item.ItemIndex];
                        }
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdCustomerFeedback_Portal.ID)
                                {
                                    DataSet_Row["Edit"] = true;
                                }
                                ViewState["PP_CustomerFeedback_Portal"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void grdCustomerFeedback_Portal_ItemCommand(object source, GridCommandEventArgs e)
        {
            //pnlAttempt.Visible = false;

            if ((grdCustomerFeedback_Portal.EditItems.Count != 0) && (e.CommandName == RadGrid.EditCommandName))
            {
                e.Canceled = true;
                return;
            }

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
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
                ViewState["SetReadOnlyColumn_Attachment"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {

                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn_Attachment"] = true;
                        grdCustomerFeedback_Portal.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdCustomerFeedback_Portal.EditItems.Count != 0 || grdCustomerFeedback_Portal.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }

        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier))
                {
                    ViewState["ImageButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdScanRx_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                       // txtCourier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerFeedback_Portal_Courier].Controls[0] as TextBox), e);
                    }
                    else
                    {
                       // txtCourier_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerFeedback_Portal_Courier].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        #endregion

        protected void lnkbtnFiles_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_Common = new WS_DentaSoft.WS_Common();
                int varError_Number = 0;

                string TransactionNumber = (ViewState["PP_CustomerFeedback_Portal"] as DataSet).Tables[0].Rows[(grdCustomerFeedback_Portal.PageSize * grdCustomerFeedback_Portal.CurrentPageIndex) + item.ItemIndex]["JobEntryNo"].ToString();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().SearchDocumentFiles(TransactionNumber, (int)BL_Common.Common.Enum_FolderID.QAFiles);
                ViewState["PP_CustomerFeedback_Portal_Files_DataSet"] = SQL_MyDataSet_Detail_Information;
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    using (ZipFile zip = new ZipFile())
                    {
                        zip.AlternateEncodingUsage = ZipOption.AsNecessary;
                        zip.AddDirectoryByName("Files");
                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        {
                            //string filePath = (row.FindControl("lblFilePath") as Label).Text;
                            string filename = (ViewState["PP_CustomerFeedback_Portal_Files_DataSet"] as DataSet).Tables[0].Rows[i]["FileName"].ToString() + "." + (ViewState["PP_CustomerFeedback_Portal_Files_DataSet"] as DataSet).Tables[0].Rows[i]["FileType"].ToString();
                            string filepath = (ViewState["PP_CustomerFeedback_Portal_Files_DataSet"] as DataSet).Tables[0].Rows[i]["PhysicalFilePath"].ToString() + filename;
                            zip.AddFile(filepath, "Files");
                        }
                        Response.Clear();
                        Response.BufferOutput = false;
                        string zipName = String.Format("Zip_{0}.zip", DateTime.Now.ToString("yyyy-MMM-dd-HHmmss"));
                        Response.ContentType = "application/zip";
                        Response.AddHeader("content-disposition", "attachment; filename=" + zipName);
                        zip.Save(Response.OutputStream);
                        Response.End();

                    }

                    if (varError_Number == 0)
                    {
                        ajxmngr.Alert("Files Downloaded Successfully.");
                    }
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void gridBtnExcel_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = (ViewState["PP_CustomerFeedback_Portal"] as DataSet).Tables[0].Copy();

            string FileName = "Customer Feddback Report";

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

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            ViewCustomerFeedback_Report();
        }

    }

}

