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
    public partial class pg_PP_TAlloyReport : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        ///int pvarDataSet_RowCounter;

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    //*** Screen wise changes for softwaresubcomponent

                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Fill_Combo();
                    Set_Duration_Information(true);

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                        0, objLogin_Information.LoginUserID, false, true);
                    }
                    else
                    {
                        cmbOrganizationUnit.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                        cmbOrganizationUnit.Enabled = false;
                    }

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAlloyCode);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {

                }

            }
        }
        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerStatement, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                            (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                            0, objLogin_Information.LoginUserID, false, true);
        }

        #endregion
        private void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy, txtAlloyCode, txtAlloyCode.ID, imgbtnAlloy.ID, "", 0, "");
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
                        Session["ItemStockLive"] = null;
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy:
                                    {
                                        if (varSearchComponent[2].ToString() == txtAlloyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAlloyID);
                                            varControlArrayList.Add(txtAlloyCode);
                                            varControlArrayList.Add(txtAlloy);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfAlloyID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAlloyCode);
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
        protected void grdStockSummary_PreRender(object source, EventArgs e)
        {

        }

        protected void grdStockSummary_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdStockSummary.DataSource = (Session["ItemStockLive"] as DataSet).Tables[0];
            }
        }
        protected void grdStockSummary_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridGroupHeaderItem)
            {
                GridHead(e.Item as GridGroupHeaderItem);
            }

            if (e.Item is GridFooterItem)
            {
                GridFooterItem item = (GridFooterItem)e.Item;

                (item["OS"].FindControl("lblOBTValue") as Label).Text =
                Math.Round(
                Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(OpeningStockUnits)", "").ToString())
                                           ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(OpeningStockUnits)", "").ToString()), 2).ToString();


                (item["Inwards"].FindControl("lblINTOPENINGVALUE") as Label).Text =
                 Math.Round(
                 Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(StockInUnits)", "").ToString())
                                             ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(StockInUnits)", "").ToString()), 2).ToString();

                (item["Inwards"].FindControl("lblINTValue") as Label).Text =
                 Math.Round(
                 Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(RepeatCaseUnits)", "").ToString())
                                             ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(RepeatCaseUnits)", "").ToString()), 2).ToString();

                (item["Inwards"].FindControl("lblINTSRValue") as Label).Text =
                Math.Round(
                Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(StockReturnUnits)", "").ToString())
                                            ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(StockReturnUnits)", "").ToString()), 2).ToString();


                (item["Outwards"].FindControl("lblUseValue") as Label).Text =
                Math.Round(
                Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(UseUnits)", "").ToString())
                                            ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(UseUnits)", "").ToString()), 2).ToString();

                (item["Outwards"].FindControl("lblOUTValueWaste") as Label).Text =
                Math.Round(
                Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(WasteUnits)", "").ToString())
                                            ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(WasteUnits)", "").ToString()), 2).ToString();

                (item["ST"].FindControl("lblAvailableTValue") as Label).Text =
               Math.Round(
               Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(AvailableUnits)", "").ToString())
                                           ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(AvailableUnits)", "").ToString()), 2).ToString();
            }
        }
        private Hashtable GroupHeadersText
        {
            get
            {
                if (ViewState["groups"] == null)
                {
                    ViewState["groups"] = new Hashtable();
                }
                return (Hashtable)ViewState["groups"];
            }
            set
            {
                ViewState["groups"] = value;
            }
        }
        private void GridHead(GridGroupHeaderItem item)
        {
            string varHeaderText = "";

            if (GroupHeadersText.ContainsKey(item.GroupIndex))
            {
                varHeaderText = GroupHeadersText[item.GroupIndex].ToString();
            }
            else
            {
                varHeaderText = item.DataCell.Text;
            }
            string varTotal = "";
            if (varHeaderText != "&nbsp;")
            {
                if (Session["ItemStockLive"] != null)
                {
                    string varItemGroup = varHeaderText.Substring(varHeaderText.IndexOf(">") + 1, varHeaderText.Substring(varHeaderText.IndexOf(">") + 1).Length - "</strong>".Length);
                    varTotal = (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(OpeningStockUnits)", "ItemGroup = '" + varItemGroup + "'").ToString();
                }

                item.DataCell.Text = item.DataCell.Text + " (<strong>Group Total : " + varTotal + "</strong> )";
            }
        }



        protected void btnPdf1_Click(object sender, EventArgs e)
        {
            grdStockSummary.ExportSettings.ExportOnlyData = true;
            grdStockSummary.ExportSettings.IgnorePaging = true;
            grdStockSummary.ExportSettings.OpenInNewWindow = true;
            grdStockSummary.DataSource = (Session["ItemStockLive"] as DataTable);
            grdStockSummary.DataBind();
            grdStockSummary.MasterTableView.ExportToPdf();
        }
        protected void imgbtnAlloy_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAlloyCode_TextChanged(sender, e);
        }

        protected void txtAlloyCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy, txtAlloyCode.Text.Trim(), false,
                Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAlloyCode.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;
            hdfAlloyID.Value = My_DataRow["ID"].ToString();
            txtAlloyCode.Text = My_DataRow["Code"].ToString();
            txtAlloy.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAlloyCode);
            }
        }

        protected void optDurationOption_CheckedChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }
        protected void optCustomRange_CheckedChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }
        protected void cmbDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }

        #region Set_Duration_Information

        public void Set_Duration_Information(bool varSetOptionButtonValue)
        {
            if (varSetOptionButtonValue == true)
            {
                optDuration.Checked = true;
                cmbDuration.Enabled = true;
                cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));

                optCustomRange.Checked = false;
                dtpStartingDate.SelectedDate = null;
                dtpEndingDate.SelectedDate = null;
                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;
            }
            if (optDuration.Checked == true)
            {
                cmbDuration.Enabled = true;

                if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));
                }

                DateTime varStartDate, varEndDate;
                BL_Common.Form_Common_Method.Get_StartAndEndDate(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
                dtpStartingDate.SelectedDate = varStartDate;
                dtpEndingDate.SelectedDate = varEndDate;

                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;

                if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    dtpStartingDate.SelectedDate = null;
                    dtpEndingDate.SelectedDate = null;
                }
            }
            if (optCustomRange.Checked == true)
            {
                dtpStartingDate.Enabled = true;
                dtpEndingDate.Enabled = true;
                cmbDuration.Enabled = false;
                cmbDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }

        #endregion

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                if (Convert.ToInt32(cmbOrganizationUnit.SelectedValue == "" ? "0" : cmbOrganizationUnit.SelectedValue) == 0)
                {
                    ajxmngr.Alert("Please select organization unit ..!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrganizationUnit);
                    return;
                }

                if (dtpStartingDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please select From Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                    return;
                }

                if (dtpEndingDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please select To Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEndingDate);
                    return;
                }

                int varAlloyID = Convert.ToInt32(hdfAlloyID.Value == "" ? "0" : hdfAlloyID.Value);


                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


                DataSet ds = new DataSet();
                {
                    pnlStockSummary.Visible = true;
                    ds = objWS_ProductionPlanning.RPT_PP_TAlloy_Details(objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbOrganizationUnit.SelectedValue), objLogin_Information.LoginReferenceID, objLogin_Information.LoginRoleTypeID,
                   Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate),
                   Convert.ToInt32(hdfAlloyID.Value == "" ? "0" : hdfAlloyID.Value), 0, 0);
                    Session["ItemStockLive"] = ds;

                    if (chkExport.Checked == true || ds.Tables[0].Rows.Count >= new BL_Common.Form_Common_Method().MaxRowCount(0))
                    {
                        export();
                    }
                    else
                    {
                        grdStockSummary.DataSource = ds;
                        grdStockSummary.VirtualItemCount = ds.Tables[0].Rows.Count;
                        grdStockSummary.CurrentPageIndex = 0;
                        grdStockSummary.Rebind();
                    }
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAlloyCode);
            }
            finally
            {
                objWS_ProductionPlanning.Dispose();
            }

        }

        private void export()
        {

            DataTable dt = new DataTable();
            dt = (Session["ItemStockLive"] as DataSet).Tables[0].Copy();

            dt.Columns.Remove("ItemID");
            dt.Columns.Remove("OrganizationUnitID");

            dt.Columns["OpeningUnits"].ColumnName = "Opening Balance Units";
            dt.Columns["ItemCost"].ColumnName = "Opening Balance Rate";
            dt.Columns["OpeningStockUnits"].ColumnName = "Opening Balance Value";

            //Start...Changes done by Sudhir
            dt.Columns["InwardOpeningUnits"].ColumnName = "Inward Opening Units";
            dt.Columns["InwardOpeningRate"].ColumnName = "Inward Opening Rate";
            dt.Columns["InwardOpeningStockUnits"].ColumnName = "Inward Opening Value";

            dt.Columns["InvardUnits"].ColumnName = "Inwards Purchase Units";
            dt.Columns["InvardRate"].ColumnName = "Inwards Purchase Rate";
            dt.Columns["InvardValue"].ColumnName = "Inwards Purchase Value";
            //End...Changes done by Sudhir

            //Start...Added by Sudhir
            dt.Columns["InwardSaleReturnUnits"].ColumnName = "Inward Sale Return Units";
            dt.Columns["InwardSaleReturnRate"].ColumnName = "Inward Sale Return Rate";
            dt.Columns["InwardSaleReturnValue"].ColumnName = "Inward Sale Return Value";

            dt.Columns["InwardTransferReceiptUnits"].ColumnName = "Inward Stock Receipt Units";
            dt.Columns["InwardTransferReceiptRate"].ColumnName = "Inward Stock Receipt Rate";
            dt.Columns["InwardTransferReceiptValue"].ColumnName = "Inward Stock Receipt Value";
            //End...Added by Sudhir
            dt.Columns["OutwardUnits"].ColumnName = "Outwards Units";
            dt.Columns["OutwardRate"].ColumnName = "Outwards Rate";
            dt.Columns["OutwardValue"].ColumnName = "Outwards Value";

            dt.Columns["DSUnits"].ColumnName = "Sale Units";
            dt.Columns["DSRate"].ColumnName = "Sale Rate";
            dt.Columns["DSValue"].ColumnName = "Sale Value";

            dt.Columns["TRUnits"].ColumnName = "Transfer Units";
            dt.Columns["TRRate"].ColumnName = "Transfer Rate";
            dt.Columns["TRValue"].ColumnName = "Transfer Value";

            //Start...Added by Sudhir
            dt.Columns["OutwardPurchaseReturnUnits"].ColumnName = "Outward Purchase Return Units";
            dt.Columns["OutwardPurchaseReturnRate"].ColumnName = "Outward Purchase Return Rate";
            dt.Columns["OutwardPurchaseReturnValue"].ColumnName = "Outward Purchase Return Value";
            //End...Added by Sudhir

            dt.Columns["AssetMovementUnits"].ColumnName = "Asset Movement Units";
            dt.Columns["AssetMovementRate"].ColumnName = "Asset Movement Rate";
            dt.Columns["AssetMovementValue"].ColumnName = "Asset Movement Value";


            dt.Columns["ClosingUnits"].ColumnName = "Closing Balance Units";
            dt.Columns["ClosingRate"].ColumnName = "Closing Balance  Rate";
            dt.Columns["ClosingValue"].ColumnName = "Closing Balance  Value";

            string FileName = "ItemStockLive";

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAlloyCode);
            }
        }

        private void Clear_Page_Control()
        {
            try
            {
                chkExport.Checked = false;
                hdfAlloyID.Value = "";
                txtAlloyCode.Text = "";
                txtAlloy.Text = "";
                pnlStockSummary.Visible = false;
                grdStockSummary.DataSource = null;
                grdStockSummary.DataBind();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                    0, objLogin_Information.LoginUserID, false, true);
                }
                else
                {
                    cmbOrganizationUnit.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                    cmbOrganizationUnit.Enabled = false;
                }
                Set_Duration_Information(true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAlloyCode);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion
        //Start...Added by Sudhir
        private string GetItemFullName(string ItemType, string Item)
        {
            string varFullName = "";
            if (Item == "" || Item == null)
            {
                varFullName = "Alloy:";
            }
            else
            {
                varFullName = ItemType + " for " + "Alloy: " + Item;
            }
            return varFullName;
        }
        //End...Added by Sudhir
        protected void lnkbtnOpening_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varAlloyID = (HiddenField)item.FindControl("hdfGridAlloyID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Opening Stock", varItem.Text);
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varAlloyID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",6);", true);
        }

        protected void lnkbtnRepeatCaseUnits_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varAlloyID = (HiddenField)item.FindControl("hdfGridAlloyID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Repeat Case", varItem.Text);
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varAlloyID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",3);", true);
        }

        protected void lnkbtnOutward_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varAlloyID = (HiddenField)item.FindControl("hdfGridAlloyID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Use Detail", varItem.Text);
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varAlloyID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",4);", true);
        }

        protected void lnkbtnOutwardDirectSale_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varAlloyID = (HiddenField)item.FindControl("hdfGridAlloyID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Waste Detail", varItem.Text);
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varAlloyID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",5);", true);
        }

        protected void lnkbtnSaleReturn_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varAlloyID = (HiddenField)item.FindControl("hdfGridAlloyID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Stock Return", varItem.Text);
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varAlloyID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",2);", true);
        }


        protected void lnkbtnAvailableUnits_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varAlloyID = (HiddenField)item.FindControl("hdfGridAlloyID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Available Detail", varItem.Text);
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varAlloyID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",7);", true);
        }
        protected void lnkbtnStockInUnits_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varAlloyID = (HiddenField)item.FindControl("hdfGridAlloyID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Stock In", varItem.Text);
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varAlloyID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",1);", true);
        }

        protected void grdStockSummary_ExcelExportCellFormatting(object source, ExcelExportCellFormattingEventArgs e)
        {
            GridDataItem item = e.Cell.Parent as GridDataItem;

            if (e.FormattedColumn.UniqueName == "AlloyDetails")
            {
                //Label lblHeaderID = (Label)item.FindControl("lblHeaderID");
                //lblHeaderID.ForeColor = System.Drawing.Color.Black;

                //Label lblCCode = (Label)item.FindControl("lblCCode");
                //lblCCode.ForeColor = System.Drawing.Color.Black;
                //Label lblCDescription = (Label)item.FindControl("lblCDescription");
                //lblCDescription.ForeColor = System.Drawing.Color.Black;
            }

            if (e.FormattedColumn.UniqueName == "OS")
            {
                item.FindControl("lnkbtnOpening").Visible = false;
                item.FindControl("lblOpening").Visible = true;

                //Label lblHeaderOB = (Label)item.FindControl("lblHeaderOB");
                //lblHeaderOB.ForeColor = System.Drawing.Color.Black;

                //Label lblCOBQuantity = (Label)item.FindControl("lblCOBQuantity");
                //lblCOBQuantity.ForeColor = System.Drawing.Color.Black;
            }
            else if (e.FormattedColumn.UniqueName == "Inwards")
            {
                item.FindControl("lnkbtnStockInUnits").Visible = false;
                item.FindControl("lblInwardOpeningStockUnits").Visible = true;

                item.FindControl("lnkbtnRepeatCaseUnits").Visible = false;
                item.FindControl("lblInward").Visible = true;

                item.FindControl("lnkbtnSaleReturn").Visible = false;
                item.FindControl("lblInwardSaleReturnUnits").Visible = false;

                //Label lblHeaderI = (Label)item.FindControl("lblHeaderI");
                //lblHeaderI.ForeColor = System.Drawing.Color.Black;
                //Label Label7 = (Label)item.FindControl("Label7");
                //Label7.ForeColor = System.Drawing.Color.Black;
                //Label lblIPurchase = (Label)item.FindControl("lblIPurchase");
                //lblIPurchase.ForeColor = System.Drawing.Color.Black;
                //Label lblISaleReturn = (Label)item.FindControl("lblISaleReturn");
                //lblISaleReturn.ForeColor = System.Drawing.Color.Black;
                //Label lblIStockInQuantity = (Label)item.FindControl("lblIStockInQuantity");
                //lblIStockInQuantity.ForeColor = System.Drawing.Color.Black;
                //Label lblRepeatCaseQuantity = (Label)item.FindControl("lblRepeatCaseQuantity");
                //lblRepeatCaseQuantity.ForeColor = System.Drawing.Color.Black;
                //Label lblIStockReturnQuantity = (Label)item.FindControl("lblIStockReturnQuantity");
                //lblIStockReturnQuantity.ForeColor = System.Drawing.Color.Black;
            }
            else if (e.FormattedColumn.UniqueName == "Outwards")
            {
                item.FindControl("lnkbtnOutward").Visible = false;
                item.FindControl("lblOutward").Visible = true;

                item.FindControl("lnkbtnOutwardWaste").Visible = false;
                item.FindControl("lblOutwardDirectSale").Visible = true;

                //Label lblHeaderO = (Label)item.FindControl("lblHeaderO");
                //lblHeaderO.ForeColor = System.Drawing.Color.Black;
                //Label Label2 = (Label)item.FindControl("Label2");
                //Label2.ForeColor = System.Drawing.Color.Black;
                //Label Label3 = (Label)item.FindControl("Label3");
                //Label3.ForeColor = System.Drawing.Color.Black;
                //Label lblUseQuantity = (Label)item.FindControl("lblUseQuantity");
                //lblUseQuantity.ForeColor = System.Drawing.Color.Black;
                //Label lblWasteQuantity = (Label)item.FindControl("lblWasteQuantity");
                //lblWasteQuantity.ForeColor = System.Drawing.Color.Black;
            }
            else if (e.FormattedColumn.UniqueName == "CB")
            {
                item.FindControl("lnkbtnAvailableUnits").Visible = false;
                item.FindControl("lblClosing").Visible = true;

                //Label lblHeaderCB = (Label)item.FindControl("lblHeaderCB");
                //lblHeaderCB.ForeColor = System.Drawing.Color.Black;
                //Label lblCCBQuantity = (Label)item.FindControl("lblCCBQuantity");
                //lblCCBQuantity.ForeColor = System.Drawing.Color.Black;
            }
            e.Cell.BorderStyle = BorderStyle.Solid;

            GridCommandItem cmdItem = (GridCommandItem)grdStockSummary.MasterTableView.GetItems(GridItemType.CommandItem)[0];
            Button linkBtn1 = (Button)cmdItem.FindControl("gridBtnExcel");
            linkBtn1.Visible = false;
        }

        protected void btnExpandAll_Click(object sender, EventArgs e)
        {
            if ((sender as Button).Text == "Expand All")
            {
                (sender as Button).Text = "Collapse All";
                grdStockSummary.MasterTableView.GroupsDefaultExpanded = true;
                grdStockSummary.MasterTableView.HierarchyDefaultExpanded = true;
                foreach (GridDataItem item in grdStockSummary.MasterTableView.Items)
                {
                    item.Expanded = true;
                }

            }
            else if ((sender as Button).Text == "Collapse All")
            {
                (sender as Button).Text = "Expand All";
                grdStockSummary.MasterTableView.GroupsDefaultExpanded = false;
                grdStockSummary.MasterTableView.HierarchyDefaultExpanded = false;
                foreach (GridDataItem item in grdStockSummary.MasterTableView.Items)
                {
                    item.Expanded = false;
                }

            }
            if (Session["ItemStockLive"] != null)
                grdStockSummary.Rebind();
        }

        protected void grdStockSummary_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdStockSummary.Rebind();
        }
    }
}
