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

namespace DentaSoft.Reports
{
    public partial class pg_mm_mItemReport_Link : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
     
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
               
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                try
                {
                    //*** Screen wise changes for softwaresubcomponent       
                   
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MitemReport, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["pg_mm_mItemReport_Initial_Link_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;


                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInwardOutward);

                    

                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataSet ds = new DataSet();

                    string varSituationID = Convert.ToString(Request["Flag"]);

                    if (varSituationID == "7")
                    {
                        lblScreenInformation.Text = "ITEM OPENING BALANCE";
                    }
                   else if (varSituationID == "2")
                    {
                        lblScreenInformation.Text = "ITEM INWARDS";
                    }
                    else if (varSituationID == "3")
                    {
                        lblScreenInformation.Text = "ITEM OUTWARDS";
                    }
                    else if (varSituationID == "4")
                    {
                        lblScreenInformation.Text = "ITEM CLOSING BALANCE";
                        btnExpandAll.Visible = false;
                    }

                    if (varSituationID != "4")
                    {
                        ds = objWS_ProductionPlanning.RPT_PP_Item_Details(objLogin_Information.LoginCompanyID,
                        Convert.ToInt32(Request["OUID"]),
                        objLogin_Information.LoginReferenceID, objLogin_Information.LoginRoleTypeID,
                        Convert.ToDateTime(Request["From"]), Convert.ToDateTime(Request["To"]),
                        Convert.ToInt32(Request["ItemID"]),
                        0,
                        0,
                        0,
                        Convert.ToInt32(Request["Flag"]), 0, false, 0,1,false,"",false, objLogin_Information.LoginUserID);
                        if (ds != null)
                        {
                            grdInwardOutward.DataSource = ds;
                            grdInwardOutward.DataBind();
                            lblitemCode.Text = Convert.ToString(Request["Item"]);
                        }
                        grdClosingStock.Visible = false;
                        ViewState["ItemStockLive"] = ds;
                    }
                    else
                    {
                        ds = objWS_ProductionPlanning.RPT_PP_Item_Details(objLogin_Information.LoginCompanyID,
                        Convert.ToInt32(Request["OUID"]),
                        objLogin_Information.LoginReferenceID, objLogin_Information.LoginRoleTypeID,
                        Convert.ToDateTime(Request["From"]), Convert.ToDateTime(Request["To"]),
                        Convert.ToInt32(Request["ItemID"]),
                        0,
                        0,
                        0,
                        Convert.ToInt32(Request["Flag"]), 0, false, 0,1,false,"", false, objLogin_Information.LoginUserID);
                        if (ds != null)
                        {
                            grdClosingStock.DataSource = ds;
                            grdClosingStock.DataBind();
                            lblitemCode.Text = Convert.ToString(Request["Item"]);
                        }
                        grdInwardOutward.Visible = false;
                        ViewState["ItemStockLive"] = ds;
                    }
                } 
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_ProductionPlanning.Dispose();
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {

                        }
                    }
                    break;
            }
        }

        protected void grdInwardOutward_PreRender(object source, EventArgs e)
        {
            string varSituationID = Convert.ToString(Request["Flag"]);
            if (varSituationID == "4" || varSituationID == "7")
            {
                grdInwardOutward.MasterTableView.GetColumn("LotNo").Visible = true;
            }
            else
            {
                grdInwardOutward.MasterTableView.GetColumn("LotNo").Visible = false;
            }
            grdInwardOutward.Rebind();

        }

        protected void grdInwardOutward_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInwardOutward.DataSource = (ViewState["ItemStockLive"] as DataSet).Tables[0];
            }
        }


        protected void btnPdf_Click(object sender, EventArgs e)
        {
            grdInwardOutward.ExportSettings.ExportOnlyData = true;
            grdInwardOutward.ExportSettings.IgnorePaging = true;
            grdInwardOutward.ExportSettings.OpenInNewWindow = true;
            grdInwardOutward.DataSource = (ViewState["ItemStockLive"] as DataTable);
            grdInwardOutward.DataBind();
            grdInwardOutward.MasterTableView.ExportToPdf();
        }
        protected void grdStockSummary_PreRender(object source, EventArgs e)
        {
        }

        #region Clear_Page_Control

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

        protected void btnExpandAll_Click(object sender, EventArgs e)
        {
            if ((sender as Button).Text == "Expand All")
            {
                (sender as Button).Text = "Collapse All";
                grdInwardOutward.MasterTableView.GroupsDefaultExpanded = true;
                grdInwardOutward.MasterTableView.HierarchyDefaultExpanded = true;
                foreach (GridDataItem item in grdInwardOutward.MasterTableView.Items)
                {
                    item.Expanded = true;
                }

            }
            else if ((sender as Button).Text == "Collapse All")
            {
                (sender as Button).Text = "Expand All";
                grdInwardOutward.MasterTableView.GroupsDefaultExpanded = false;
                grdInwardOutward.MasterTableView.HierarchyDefaultExpanded = false;
                foreach (GridDataItem item in grdInwardOutward.MasterTableView.Items)
                {
                    item.Expanded = false;
                }

            }
            if (Session["ItemStockLive"] != null)
                grdInwardOutward.Rebind();
        }
        private void Clear_Page_Control()
        {
            try
            {


            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        protected void lnkbtnOutward_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_UpdateDueDate('" + imgbtnview.Text.Replace("*", "") + "');", true);
        }

        protected void grdInwardOutward_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 16-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["pg_mm_mItemReport_Initial_Link_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInwardOutward);

                }

            }
            //End

        }

        protected void grdClosingStock_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 16-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["pg_mm_mItemReport_Initial_Link_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdClosingStock);

                }

            }
            //End
        }

        protected void grdClosingStock_PreRender(object sender, EventArgs e)
        {
            string varSituationID = Convert.ToString(Request["Flag"]);
            if (varSituationID == "4" || varSituationID == "7")
            {
                grdClosingStock.MasterTableView.GetColumn("LotNo").Visible = true;
            }
            else
            {
                grdClosingStock.MasterTableView.GetColumn("LotNo").Visible = false;
            }
            grdClosingStock.Rebind();
        }
    }
}
