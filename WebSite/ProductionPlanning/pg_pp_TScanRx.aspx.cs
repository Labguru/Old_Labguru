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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TScanRx : System.Web.UI.Page
    {
        #region Varibles_Declaration
        ///WS_DentaSoft.WS_ProductionPlanning objWSProductionPlanning;
        const byte pconstDataSet_Table_Common_TScanRx = 0;
        const byte pconstDataSet_Table_PP_TScanRx = 0;
        #endregion
        //WS_DentaSoft.WS_Admin objWS_Admin;
        const string pconst_grdScanRx_Edit = "Edit";
        const string pconst_grdScanRx_Delete = "Delete";
        const string pconst_grdScanRx_BarcodeNo = "BarcodeNo";

        const string pconst_grdScanRx_Remark = "Remark";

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
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    DataSet SearchResult = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TScanRx, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TScanRx_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["SetReadOnlyColumn_Attachment"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    //  btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["RowIndex"] = Request["GridIndex"].ToString();
                    ViewState["CustomerID"] = Request["CustomerID"];
                    ViewState["OfficeID"] = Request["OfficeID"];
                    ViewState["ReceiveRowJobID"] = Request["ReceiveRowJobID"];
                    ViewState["ReferenceID"] = Request["ReferenceID"];
                    ViewState["ReceivingJobDetailID"] = Request["ReceivingJobDetailID"];
                    string varBarcodeNo = "";


                    if (Session[BL_Common.Common.Const_ScanRx] == null)
                    {
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TScanRx(Convert.ToInt32(ViewState["ReceiveRowJobID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ReceivingJobDetailID"]), Convert.ToInt32(ViewState["CustomerID"]), Convert.ToInt32(ViewState["OfficeID"]), varBarcodeNo, 1);
                        SQL_MyDataSet_Detail_Information.Tables[0].TableName = ViewState["RowIndex"].ToString();
                        Session[BL_Common.Common.Const_ScanRx] = SQL_MyDataSet_Detail_Information;

                    }
                    else if ((Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables.Contains(ViewState["RowIndex"].ToString()) == false)
                    {
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TScanRx(Convert.ToInt32(ViewState["ReceiveRowJobID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ReceivingJobDetailID"]), Convert.ToInt32(ViewState["CustomerID"]), Convert.ToInt32(ViewState["OfficeID"]), varBarcodeNo, 1);
                        SQL_MyDataSet_Detail_Information.Tables[0].TableName = ViewState["RowIndex"].ToString();
                        (Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables.Add(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Copy());
                    }

                    ViewState["Set_Edit_Delete_Column"] = true;
                    //grdScanRx.DataSource = null;
                    grdScanRx.DataSource = (Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables[ViewState["RowIndex"].ToString()];
                    grdScanRx.DataBind();


                    //Set_Grid_Value_From_DataSet(true);

                    //grdScanRx.DataSource = SQL_MyDataSet_Detail_Information;
                    //grdScanRx.DataBind();

                    ViewState["SaveIt"] = false;

                    if ((Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables[ViewState["RowIndex"].ToString()].Rows.Count > 0)
                    {
                        ViewState["SaveIt"] = true;
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRXNo);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objLogin_Information = null;
                }
            }
        }



        protected void ajxmngr_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            {
                ArrayList varControlArrayList = new ArrayList();
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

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
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TScanRx:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {

                                                if (varSearchComponent_Grid[2] == grdScanRx.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdScanRx_Row"];

                                                    Session["grdScanRx_Row"] = null;
                                                    hdfSearchComponent.Value = "";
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
        }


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

        protected void btnExport_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = (Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables[0].Copy();

            //dt.Columns.Remove(pconst_grdCreditCasesInformation_Edit);
            //dt.Columns.Remove(pconst_grdCreditCasesInformation_Delete);
            //dt.Columns.Remove(pconst_grdScanRx_ScanRxID);
            //dt.Columns.Remove(pconst_grdScanRx_JobEntryID);
            //dt.Columns.Remove(pconst_grdScanRx_JobEntryReferenceID);
            //dt.Columns.Remove(pconst_grdScanRx_ProductID);

            if ((Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables[0].Rows.Count > 0)
            {
                string FileName = "ScanRx";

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
        }

        private void Clear_Page_Control()
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


                lblMessage.Text = "";

                ViewState["Set_Edit_Delete_Column"] = true;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #region Saving_Validation
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if ((grdScanRx.EditItems.Count != 0) || (grdScanRx.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdScanRx);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables[0], pconst_grdScanRx_BarcodeNo, "Delete", false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdScanRx);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdJobDelivery, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_TJobDelivery_Detail"] as DataSet).Tables[0], pconst_grdJobDelivery_ColIndex_JobDeliveryDetailID, pconst_grdJobDelivery_ColIndex_Delete, false, pconst_grdJobDelivery_ColIndex_JobEntryID, pconst_grdJobDelivery_ColIndex_JobEntryReferenceID, pconst_grdJobDelivery_ColIndex_ProductID, pconst_grdJobDelivery_ColIndex_JobDesignID) == false)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobDelivery);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion


        protected void btnClose_Click(object sender, EventArgs e)
        {
            if ((grdScanRx.EditItems.Count != 0) || (grdScanRx.MasterTableView.IsItemInserted == true))
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdScanRx);
                return;
            }
            if (Convert.ToBoolean(ViewState["SaveIt"]) == false)
            {
                if ((Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables.Contains(ViewState["RowIndex"].ToString()) == true)
                {
                    (Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables.Remove(ViewState["RowIndex"].ToString());

                }
            }
            ViewState["SaveIt"] = false;

            Page page = HttpContext.Current.CurrentHandler as Page;
            hdfSoftwareSubComponentID.Value = "6"; // to check Scan RX Page Close.
            ScriptManager.RegisterStartupScript(page, page.GetType(), "SendAndClose", "SendAndClose();", true);
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if ((grdScanRx.EditItems.Count != 0) || (grdScanRx.MasterTableView.IsItemInserted == true))
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdScanRx);
                return;
            }
            if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdScanRx,
               (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                (Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables[ViewState["RowIndex"].ToString()],
                2, 1, false, 3) == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdScanRx);
                return;
            }

            ViewState["SaveIt"] = true;

            if (grdScanRx.MasterTableView.Items.Count > 0)
                ajxmngr.Alert("Success! , Please note that Final Changes will Reflect when You save the Record on Parent Page.");

            //Page page = HttpContext.Current.CurrentHandler as Page;
            //hdfSoftwareSubComponentID.Value = "6"; // to check Scan RX Page Close.
            //ScriptManager.RegisterStartupScript(page, page.GetType(), "SendAndClose", "SendAndClose();", true);

        }

        protected void grdScanRx_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_Attachment"] == true)
            {
                for (int i = 0; i < grdScanRx.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdScanRx, (Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables[ViewState["RowIndex"].ToString()], "Edit", "Delete", i);
                }
                ViewState["SetReadOnlyColumn_Attachment"] = false;
            }
        }

        protected void grdScanRx_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdScanRx.DataSource = (Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables[ViewState["RowIndex"].ToString()];
            }
        }

        protected void grdScanRx_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdScanRx, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdScanRx, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdScanRx, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdScanRx_BarcodeNo].Controls[0] as TextBox), (item[pconst_grdScanRx_Remark].Controls[0] as TextBox));

                //   BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdScanRx_BarcodeNo].Controls[0] as TextBox));

            }
        }

        protected void grdScanRx_ItemCreated(object sender, GridItemEventArgs e)
        {
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    Session["grdScanRx_Row"] = e;

                    ((e.Item as GridEditableItem)[pconst_grdScanRx_BarcodeNo].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdScanRx_BarcodeNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtBarcodeNo_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, ((e.Item as GridEditableItem)[pconst_grdScanRx_JobEntryNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdScanRx_JobEntryNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdScanRx.ID);

                }
            }
        }


        protected void txtBarcodeNo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                WS_DentaSoft.WS_ProductionPlanning objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                TextBox imgbtnview = sender as TextBox;
                GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
                SQL_MyDataSet_Detail_Information = objWSProductionPlanning.PP_TScanRx(Convert.ToInt32(Request.QueryString["ReceiveRowJobID"]), Convert.ToInt32(Request.QueryString["ReferenceID"]), Convert.ToInt32(Request.QueryString["ReceivingJobDetailID"]), Convert.ToInt32(Request.QueryString["CustomerID"]), Convert.ToInt32(Request.QueryString["OfficeID"]), (sender as TextBox).Text, 0);

                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
                {
                    (sender as TextBox).Text = "";
                    ajxmngr.Alert("No Records Found.");
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdScanRx_Remark].Controls[0] as TextBox));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void txtRXNo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                ViewState["SetReadOnlyColumn_Attachment"] = true;
                DataSet SearchResult = new DataSet();

                if ((Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables[ViewState["RowIndex"].ToString()] != null)
                {
                    WS_DentaSoft.WS_ProductionPlanning objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataRow dr = (Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables[ViewState["RowIndex"].ToString()].NewRow();

                    SearchResult = objWSProductionPlanning.PP_TScanRx(Convert.ToInt32(Request.QueryString["ReceiveRowJobID"]), Convert.ToInt32(Request.QueryString["ReferenceID"]), Convert.ToInt32(Request.QueryString["ReceivingJobDetailID"]), Convert.ToInt32(Request.QueryString["CustomerID"]), Convert.ToInt32(Request.QueryString["OfficeID"]), txtRXNo.Text, 0);

                    if (SearchResult != null && SearchResult.Tables[0].Rows.Count > 0 && SearchResult.Tables[0].Rows[0]["BarcodeNo"].ToString() != "")
                    {
                        if ((Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables[ViewState["RowIndex"].ToString()].Select("BarcodeNo='" + txtRXNo.Text.Trim() + "'").Length == 0)
                        {
                            dr["Edit"] = false;
                            dr["Delete"] = false;
                            dr["SupplyID"] = 0;
                            dr[pconst_grdScanRx_BarcodeNo] = SearchResult.Tables[0].Rows[0]["BarcodeNo"].ToString();
                            dr["Remark"] = "";
                            (Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables[ViewState["RowIndex"].ToString()].Rows.Add(dr);
                        }
                        grdScanRx.DataSource = (Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables[ViewState["RowIndex"].ToString()];
                        grdScanRx.DataBind();

                        txtRXNo.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRXNo);
                    }
                    else
                    {
                        ajxmngr.Alert("No Record Found.");
                        txtRXNo.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRXNo);
                    }
                }
                else
                {
                    txtRXNo.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRXNo);
                }
            }
            catch (Exception ex)
            {
                txtRXNo.Text = "";
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRXNo);
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdScanRx_Row"];
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["ImageButtonClicked"] = true;
                e1 = (GridItemEventArgs)Session["grdScanRx_Row"];

                //if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry))
                //{
                //txtImpressionNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdScanRx_JobEntryNo].Controls[0] as TextBox), e);

                //}
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdScanRx_BarcodeNo)
                {
                    ajxmngr.Alert("Please provide Barcode No.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdScanRx, varItemIndex, pconst_grdScanRx_BarcodeNo);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdScanRx);
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session[BL_Common.Common.Const_ScanRx];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdScanRx.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdScanRx.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[e.Item.ItemIndex];
                        }
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdScanRx.ID)
                                {
                                    DataSet_Row["Delete"] = false;
                                    DataSet_Row["Edit"] = false;
                                    // DataSet_Row["ScanRxID"] = 0;
                                    SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows.Add(DataSet_Row);
                                }
                                Session[BL_Common.Common.Const_ScanRx] = SQL_MyDataSet_Detail_Information;
                                grdScanRx.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdScanRx.ID)
                                {
                                    DataSet_Row["Edit"] = true;
                                }
                                Session[BL_Common.Common.Const_ScanRx] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdScanRx.Items.Count + " );", true);

                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session[BL_Common.Common.Const_ScanRx];
                    if (e.Item.OwnerGridID == grdScanRx.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                    Session[BL_Common.Common.Const_ScanRx] = SQL_MyDataSet_Detail_Information;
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

        protected void grdScanRx_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
        {
            if ((grdScanRx.EditItems.Count != 0) && (e.CommandName == RadGrid.EditCommandName))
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
                        grdScanRx.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdScanRx.EditItems.Count != 0 || grdScanRx.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }


                }
            }

        }

    }
}