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
    public partial class pg_mm_mItemReport : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        //*** Changes required if module is different


        ///int pvarDataSet_RowCounter;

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

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MitemReport, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["pg_mm_mItemReport_Initial_Link_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Fill_Combo();
                    Set_Duration_Information(true);

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    cmbReportType.Items.Add(new RadComboBoxItem("", "0"));
                    cmbReportType.Items.Add(new RadComboBoxItem("Item Report", "1"));
                    cmbReportType.Items.Add(new RadComboBoxItem("Stock Summary", "2"));
                    cmbReportType.SelectedValue = "2";
                    if (Convert.ToBoolean((Session["pg_mm_mItemReport_Initial_Link_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        chkExport.Enabled = false;
                    }
                    else
                    {
                        chkExport.Enabled = true;
                    }

                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                        0, objLogin_Information.LoginUserID, false, true);
                    }
                    else
                    {
                        cmbOrganizationUnit.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                        cmbOrganizationUnit.Visible = false;
                    }
                    //cmbShowColumns_SelectedIndexChanged(null,null);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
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
        }

        #endregion
        private void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode, txtItemCode.ID, imgbtnItem.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode, txtItemCategoryCode.ID, imgbtnItemCategory.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCode, txtItemGroupCode.ID, imgbtnItemGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode, txtItemTypeCode.ID, imgbtnItemType.ID, "", 0, "");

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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemID);
                                            varControlArrayList.Add(txtItemCode);
                                            varControlArrayList.Add(txtItem);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfItemID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemTypeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemTypeID);
                                            varControlArrayList.Add(txtItemTypeCode);
                                            varControlArrayList.Add(txtItemType);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfItemTypeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                            }
                                            else
                                            {
                                                hdfItemID.Value = "";
                                                txtItemCode.Text = "";
                                                txtItem.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
                                            }
                                        }
                                    }

                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory:
                                    {

                                        if (varSearchComponent[2].ToString() == txtItemCategoryCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemCategoryID);
                                            varControlArrayList.Add(txtItemCategoryCode);
                                            varControlArrayList.Add(txtItemCategory);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfItemCategoryID.Value != "")
                                            {
                                                hdfItemID.Value = "";
                                                txtItemCode.Text = "";
                                                txtItem.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                            }
                                        }
                                    }

                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup:
                                    {

                                        if (varSearchComponent[2].ToString() == txtItemGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemGroupID);
                                            varControlArrayList.Add(txtItemGroupCode);
                                            varControlArrayList.Add(txtItemGroup);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfItemGroupID.Value != "")
                                            {
                                                hdfItemID.Value = "";
                                                txtItemCode.Text = "";
                                                txtItem.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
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
            if (e.Item is GridGroupHeaderItem && chkShowGroupTotal.Checked == true)
            {
                GridHead(e.Item as GridGroupHeaderItem);
            }

            if (e.Item is GridFooterItem)
            {
                GridFooterItem item = (GridFooterItem)e.Item;

                (item["OB"].FindControl("lblOBTValue") as Label).Text =
                Math.Round(
                Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(OpeningValue)", "").ToString())
                                           ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(OpeningValue)", "").ToString()), 2).ToString();

                (item["Inwards"].FindControl("lblINTOPENINGVALUE") as Label).Text =
                Math.Round(
                Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InwardOpeningValue)", "").ToString())
                                            ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InwardOpeningValue)", "").ToString()), 2).ToString();//Srinivas

                (item["Inwards"].FindControl("lblINTValue") as Label).Text =
                 Math.Round(
                 Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InvardValue)", "").ToString())
                                             ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InvardValue)", "").ToString()), 2).ToString();

                (item["Inwards"].FindControl("lblINTSRValue") as Label).Text =
                 Math.Round(
                 Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InwardSaleReturnValue)", "").ToString())
                                             ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InwardSaleReturnValue)", "").ToString()), 2).ToString();//Srinivas

                (item["Inwards"].FindControl("lblINTTRValue") as Label).Text =
                 Math.Round(
                 Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InwardTransferReceiptValue)", "").ToString())
                                             ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InwardTransferReceiptValue)", "").ToString()), 2).ToString();//Srinivas


                (item["Inwards"].FindControl("lblINTTRITValue") as Label).Text =
                 Math.Round(
                 Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InwardTransferReceiptIntransitValue)", "").ToString())
                                             ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InwardTransferReceiptIntransitValue)", "").ToString()), 2).ToString();//Srinivas



                (item["Inwards"].FindControl("lblINTNewKitValue") as Label).Text =
                Math.Round(
                Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InwardNewKitValue)", "").ToString())
                                            ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InwardNewKitValue)", "").ToString()), 2).ToString();//Srinivas


                (item["Inwards"].FindControl("lblINTConsumReturnValue") as Label).Text =
                Math.Round(
                Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InwardConsumReturnValue)", "").ToString())
                                            ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InwardConsumReturnValue)", "").ToString()), 2).ToString();



                (item["Inwards"].FindControl("lblINTOpenKitItemValue") as Label).Text =
                Math.Round(
                Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InwardOpenKitItemValue)", "").ToString())
                                            ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InwardOpenKitItemValue)", "").ToString()), 2).ToString();



                (item["Inwards"].FindControl("lblAssetMovementValueInward") as Label).Text =
                Math.Round(
                Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(AssetMovementValueInward)", "").ToString())
                                            ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(AssetMovementValueInward)", "").ToString()), 2).ToString();



                (item["Outwards"].FindControl("lblOUTValue") as Label).Text =
                Math.Round(
                Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(OutwardValue)", "").ToString())
                                            ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(OutwardValue)", "").ToString()), 2).ToString();

                (item["Outwards"].FindControl("lblOUTValueDirSale") as Label).Text =
                Math.Round(
                Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(DSValue)", "").ToString())
                                            ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(DSValue)", "").ToString()), 2).ToString();//Neha

                (item["Outwards"].FindControl("lblOUTValueGenerateItemKit") as Label).Text =
               Math.Round(
               Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(GIKValue)", "").ToString())
                                           ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(GIKValue)", "").ToString()), 2).ToString();

                (item["Outwards"].FindControl("lblOUTValueTr") as Label).Text =
                Math.Round(
                Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(TRValue)", "").ToString())
                                            ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(TRValue)", "").ToString()), 2).ToString();//Neha

                (item["Outwards"].FindControl("lblOUTValueTrInTransit") as Label).Text =
                Math.Round(
                Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(TRIntransitValue)", "").ToString())
                                            ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(TRIntransitValue)", "").ToString()), 2).ToString();//Neha

                (item["Outwards"].FindControl("lblOUTValuePr") as Label).Text =
                 Math.Round(
                 Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(OutwardPurchaseReturnValue)", "").ToString())
                                             ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(OutwardPurchaseReturnValue)", "").ToString()), 2).ToString();//Srinivas


                (item["Outwards"].FindControl("lblMiscellaneousOutward") as Label).Text =
                 Math.Round(
                 Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(MiscOutwardValue)", "").ToString())
                                             ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(MiscOutwardValue)", "").ToString()), 2).ToString();//Vivek


                (item["Outwards"].FindControl("lblOutwardOpenKitItem") as Label).Text =
                Math.Round(
                Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(OutwardOpenKitItemValue)", "").ToString())
                ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(OutwardOpenKitItemValue)", "").ToString()), 2).ToString();


                (item["Inwards"].FindControl("lblINTProduceItemValue") as Label).Text =
              Math.Round(
              Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InwardProduceItemValue)", "").ToString())
                                          ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InwardProduceItemValue)", "").ToString()), 2).ToString();


                (item["Outwards"].FindControl("lblOutwardProduceItem") as Label).Text =
                Math.Round(
                Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(OutwardProduceItemValue)", "").ToString())
                ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(OutwardProduceItemValue)", "").ToString()), 2).ToString();

                (item["Inwards"].FindControl("lblINTItemKitReturnValue") as Label).Text =
            Math.Round(
            Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InwardItemKitReturnValue)", "").ToString())
                                        ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InwardItemKitReturnValue)", "").ToString()), 2).ToString();



                (item["Outwards"].FindControl("lblOUTValueST") as Label).Text =
                 Math.Round(
                 Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(AssetMovementValue)", "").ToString())
                                             ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(AssetMovementValue)", "").ToString()), 2).ToString();//Sudhir

                (item["CB"].FindControl("lblCBTValue") as Label).Text =
                 Math.Round(
                 Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(ClosingValue)", "").ToString())
                                             ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(ClosingValue)", "").ToString()), 2).ToString();

                //(item["Inwards"].FindControl("lblINTTRValue") as Label).Text =
                // Math.Round(
                // Convert.ToDecimal(string.IsNullOrEmpty((Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InwardTransferReceiptInTransitValue)", "").ToString())
                //                             ? "0.00" : (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(InwardTransferReceiptInTransitValue)", "").ToString()), 2).ToString();//Srinivas


            }
            //if (e.Item is GridDataItem)
            //{
            //    GridDataItem item = (GridDataItem)e.Item;
            //    HyperLink link = (HyperLink)item.FindControl("HyperLink1");

            //    link.NavigateUrl = "~/CarrierLaunchStatusForm.aspx?addRecord=0&ID=";
            //}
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
                    varTotal = (Session["ItemStockLive"] as DataSet).Tables[0].Compute("Sum(OpeningValue)", "ItemGroup = '" + varItemGroup + "'").ToString();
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


        protected void imgbtnItemGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemGroupCode_TextChanged(sender, e);
        }
        protected void imgbtnItemCategory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCategoryCode_TextChanged(sender, e);
        }

        protected void imgbtnItemType_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemTypeCode_TextChanged(sender, e);
        }

        protected void imgbtnItem_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCode_TextChanged(sender, e);
        }

        protected void txtItemGroupCode_TextChanged(object sender, EventArgs e)
        {
            hdfItemID.Value = "";
            txtItemCode.Text = "";
            txtItem.Text = "";

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemGroupCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemGroupID.Value = My_DataRow["ID"].ToString();
            txtItemGroupCode.Text = My_DataRow["Code"].ToString();
            txtItemGroup.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
            }
        }

        protected void txtItemCategoryCode_TextChanged(object sender, EventArgs e)
        {
            hdfItemID.Value = "";
            txtItemCode.Text = "";
            txtItem.Text = "";

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCategoryCode.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;
            hdfItemCategoryID.Value = My_DataRow["ID"].ToString();
            txtItemCategoryCode.Text = My_DataRow["Code"].ToString();
            txtItemCategory.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
            }
        }

        protected void txtItemTypeCode_TextChanged(object sender, EventArgs e)
        {
            hdfItemID.Value = "";
            txtItemCode.Text = "";
            txtItem.Text = "";

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemTypeCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemTypeID.Value = My_DataRow["ID"].ToString();
            txtItemTypeCode.Text = My_DataRow["Code"].ToString();
            txtItemType.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            }
        }

        protected void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seventeen, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCode.ID, out My_DataRow,
                objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, txtItemCode.Text.Trim(), false, true, Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), BL_Common.Common.Enum_SituationID.Seventeen);

            ViewState["ImageButtonClicked"] = false;
            hdfItemID.Value = My_DataRow["ID"].ToString();
            txtItemCode.Text = My_DataRow["Code"].ToString();
            txtItem.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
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

                if (cmbReportType.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please select report type");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
                    return;
                }
                int varItemID = Convert.ToInt32(hdfItemID.Value == "" ? "0" : hdfItemID.Value);
                int varItemCategoryID = Convert.ToInt32(hdfItemCategoryID.Value == "" ? "0" : hdfItemCategoryID.Value);
                int varItemGroupID = Convert.ToInt32(hdfItemGroupID.Value == "" ? "0" : hdfItemGroupID.Value);
                int varItemTypeID = Convert.ToInt32(hdfItemTypeID.Value == "" ? "0" : hdfItemTypeID.Value);

                if (varItemID == 0 && varItemCategoryID == 0 && varItemGroupID == 0 && varItemTypeID == 0)
                {
                    ajxmngr.Alert("Please Provide either of Item , Item Type, Item Category, Item Group to Search Stock Report");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                    return;
                }

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


                DataSet ds = new DataSet();


                if (cmbReportType.SelectedValue == "1")
                {

                }
                else
                {
                    pnlStockSummary.Visible = true;
                    ds = objWS_ProductionPlanning.RPT_PP_Item_Details(objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbOrganizationUnit.SelectedValue), objLogin_Information.LoginReferenceID, objLogin_Information.LoginRoleTypeID,
                   Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate),
                   Convert.ToInt32(hdfItemID.Value == "" ? "0" : hdfItemID.Value),
                   Convert.ToInt32(hdfItemGroupID.Value == "" ? "0" : hdfItemGroupID.Value),
                   Convert.ToInt32(hdfItemTypeID.Value == "" ? "0" : hdfItemTypeID.Value),
                   Convert.ToInt32(hdfItemCategoryID.Value == "" ? "0" : hdfItemCategoryID.Value),
                   1, 0, chkIncludeZero.Checked, 0,
                   Convert.ToInt32(cmbItemstype.SelectedValue), false, txtOwnName.Text.Trim(), chkShowDeactiveItem.Checked,objLogin_Information.LoginUserID);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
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
            dt.Columns["OpeningValue"].ColumnName = "Opening Balance Value";

            //Start...Changes done by srinivas
            dt.Columns["InwardOpeningUnits"].ColumnName = "Inward Opening Units";
            dt.Columns["InwardOpeningRate"].ColumnName = "Inward Opening Rate";
            dt.Columns["InwardOpeningValue"].ColumnName = "Inward Opening Value";

            //dt.Columns["InvardUnits"].ColumnName = "Inwards Units";
            //dt.Columns["InvardRate"].ColumnName = "Inwards Rate";
            //dt.Columns["InvardValue"].ColumnName = "Inwards Value";

            dt.Columns["InvardUnits"].ColumnName = "Inwards Purchase Units";
            dt.Columns["InvardRate"].ColumnName = "Inwards Purchase Rate";
            dt.Columns["InvardValue"].ColumnName = "Inwards Purchase Value";
            //End...Changes done by srinivas

            //Start...Added by srinivas
            dt.Columns["InwardSaleReturnUnits"].ColumnName = "Inward Sale Return Units";
            dt.Columns["InwardSaleReturnRate"].ColumnName = "Inward Sale Return Rate";
            dt.Columns["InwardSaleReturnValue"].ColumnName = "Inward Sale Return Value";

            dt.Columns["InwardTransferReceiptUnits"].ColumnName = "Inward Stock Receipt Units";
            dt.Columns["InwardTransferReceiptRate"].ColumnName = "Inward Stock Receipt Rate";
            dt.Columns["InwardTransferReceiptValue"].ColumnName = "Inward Stock Receipt Value";
            //End...Added by srinivas
            dt.Columns["OutwardUnits"].ColumnName = "Outwards Units";
            dt.Columns["OutwardRate"].ColumnName = "Outwards Rate";
            dt.Columns["OutwardValue"].ColumnName = "Outwards Value";

            dt.Columns["DSUnits"].ColumnName = "Sale Units";
            dt.Columns["DSRate"].ColumnName = "Sale Rate";
            dt.Columns["DSValue"].ColumnName = "Sale Value";

            dt.Columns["TRUnits"].ColumnName = "Transfer Units";
            dt.Columns["TRRate"].ColumnName = "Transfer Rate";
            dt.Columns["TRValue"].ColumnName = "Transfer Value";

            //Start...Added by srinivas
            dt.Columns["OutwardPurchaseReturnUnits"].ColumnName = "Outward Purchase Return Units";
            dt.Columns["OutwardPurchaseReturnRate"].ColumnName = "Outward Purchase Return Rate";
            dt.Columns["OutwardPurchaseReturnValue"].ColumnName = "Outward Purchase Return Value";
            //End...Added by srinivas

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
        }

        private void Clear_Page_Control()
        {
            try
            {
                cmbItemstype.SelectedValue = "1";
                chkExport.Checked = false;
                cmbReportType.SelectedValue = "2";
                hdfItemCategoryID.Value = "";
                hdfItemGroupID.Value = "";
                hdfItemID.Value = "";
                hdfItemTypeID.Value = "";

                txtItemCategoryCode.Text = "";
                txtItemCategory.Text = "";
                txtOwnName.Text = "";
                txtItemCode.Text = "";
                txtItem.Text = "";

                txtItemGroup.Text = "";
                txtItemGroupCode.Text = "";

                txtItemType.Text = "";
                txtItemTypeCode.Text = "";
                chkIncludeZero.Checked = false;
                chkShowDeactiveItem.Checked = false;

                chkShowGroupTotal.Checked = false;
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
                    cmbOrganizationUnit.Visible = false;
                }

                Set_Duration_Information(true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion
        //Start...Added by Srinivas
        private string GetItemFullName(string ItemType, string Item)
        {
            string varFullName = "";
            if (Item == "" || Item == null)
            {
                varFullName = "Item:";
            }
            else
            {
                varFullName = ItemType + " for " + "Item: " + Item;
            }
            return varFullName;
        }
        //End...Added by Srinivas
        protected void lnkbtnOpening_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Opening Balance Detail", varItem.Text);//Srinivas
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",7);", true);
        }
        protected void lnkbtnInward_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");

            string varItemFullName = GetItemFullName("Purchase Detail", varItem.Text);//Srinivas
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",2);", true);
        }

        protected void lnkbtnOutward_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Consumption Detail", varItem.Text);//Srinivas
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",3);", true);
        }

        //Neha
        protected void lnkbtnOutwardDirectSale_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Sale Detail", varItem.Text);//Srinivas
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",9);", true);
        }

        protected void lnkbtnTransfer_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Transfer Detail", varItem.Text);//Srinivas
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",10);", true);
        }

        protected void lnkbtnTransferIntransit_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Transfer Intransit Detail", varItem.Text);//Srinivas
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",21);", true);
        }


        //Neha

        protected void lnkbtnClosing_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Closing Balance Detail", varItem.Text);//Srinivas
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",4);", true);
        }
        //Start...Added by srinivas
        protected void lnkbtnIOpening_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Opening Detail", varItem.Text);//Srinivas
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",14);", true);
        }

        protected void lnkbtnSaleReturn_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Sale Return Detail", varItem.Text);//Srinivas
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",11);", true);
        }
        protected void lnkbtnTransferReceipt_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Stock Receipt Detail", varItem.Text);//Srinivas
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",12);", true);
        }

        protected void lnkbtnTransferIntransitReceipt_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Stock Receipt Intransit Detail", varItem.Text);//Srinivas
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",20);", true);
        }

        protected void lnkbtnPuchaseReturn_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Purchase Return Detail", varItem.Text);//Srinivas
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",13);", true);
        }

        protected void lnkbtnAssetMovementUnits_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Asset Detail", varItem.Text);//Sudhir
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",15);", true);
        }

        //End...Added by srinivas
        protected void grdStockSummary_ExcelExportCellFormatting(object source, ExcelExportCellFormattingEventArgs e)
        {
            GridDataItem item = e.Cell.Parent as GridDataItem;
            if (e.FormattedColumn.UniqueName == "OB")
            {
                item.FindControl("lnkbtnOpening").Visible = false;
                item.FindControl("lblOpening").Visible = true;
            }
            else if (e.FormattedColumn.UniqueName == "Inwards")
            {
                //Start...Added by Srinivas
                item.FindControl("lnkbtnIOpening").Visible = false;
                item.FindControl("lblInwardOpeningUnits").Visible = true;
                //End...Added by Srinivas
                item.FindControl("lnkbtnInward").Visible = false;
                item.FindControl("lblInward").Visible = true;
                //Start...Added by Srinivas
                item.FindControl("lnkbtnSaleReturn").Visible = false;
                item.FindControl("lblInwardSaleReturnUnits").Visible = true;

                item.FindControl("lnkbtnTransferReceipt").Visible = false;
                item.FindControl("lnkbtnTransferReceiptInTransit").Visible = false;
 
                item.FindControl("lblInwardTransferReceiptUnits").Visible = true;

                item.FindControl("lnkInwardProduceItemUnits").Visible = false;
                item.FindControl("lblInwardProduceItemUnits").Visible = true;
                item.FindControl("lnkInwardItemKitReturnUnits").Visible = false;
                item.FindControl("lblInwardItemKitReturnUnits").Visible = true;
              

                //End...Added by Srinivas
            }
            else if (e.FormattedColumn.UniqueName == "Outwards")
            {
                item.FindControl("lnkbtnOutward").Visible = false;
                item.FindControl("lblOutward").Visible = true;

                item.FindControl("lnkbtnOutwardDirectSale").Visible = false;
                item.FindControl("lblOutwardDirectSale").Visible = true;

                item.FindControl("lnkbtnTransfer").Visible = false;
                item.FindControl("lnkbtnTransferInTransit").Visible = false;
                item.FindControl("lblOutwardTr").Visible = true;
                //Start...Added by Srinivas
                item.FindControl("lnkbtnPuchaseReturn").Visible = false;
                item.FindControl("lblOutwardPurchaseReturnUnits").Visible = true;

                item.FindControl("lnkbtnAssetMovementUnits").Visible = false;
                item.FindControl("lblAssetMovementUnits").Visible = true;

                item.FindControl("lnkOutwardProduceItemUnits").Visible = false;
                item.FindControl("lblOutwardProduceItemUnits").Visible = true;
                //End...Added by Srinivas
            }
            //else if (e.FormattedColumn.UniqueName == "OutwardsDirSale")
            //{
            //    item.FindControl("lnkbtnOutwardDirectSale").Visible = false;
            //    item.FindControl("lblOutwardDirectSale").Visible = true;
            //}
            else if (e.FormattedColumn.UniqueName == "CB")
            {
                item.FindControl("lnkbtnClosing").Visible = false;
                item.FindControl("lblClosing").Visible = true;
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

        protected void lnkbtnOutwardGenerateItemKit_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Generate Item Kit Detail", varItem.Text);//Srinivas
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",16);", true);
        }

        protected void lnkbtnNewKit_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("New Kit Detail", varItem.Text);//Srinivas
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",17);", true);
        }

        protected void lnkbtnConsumReturn_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Consumption Return Detail", varItem.Text);//Srinivas
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",19);", true);
        }

        protected void lnkbtnOpenKitItem_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Open Kit Item Detail", varItem.Text);//Srinivas
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",24);", true);
        }


        protected void lnkbtnMiscOutwardStock_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Miscellaneous/Item Scrap Outward Detail", varItem.Text);
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",18);", true);
        }

        protected void lnkbtnOutwardOpenKitItemStock_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Miscellaneous/Item Scrap Outward Detail", varItem.Text);
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",25);", true);
        }

        protected void lnkAssetMovementStockInward_Click(object sender, EventArgs e)
        {

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Asset Movement Detail", varItem.Text);//Srinivas
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",22);", true);
        }
        protected void cmbShowColumns_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbShowColumns.SelectedValue == "1")
            {
                grdStockSummary.Columns[4].Visible = true;
                grdStockSummary.Columns[5].Visible = false;
                grdStockSummary.Columns[6].Visible = false;
                grdStockSummary.Columns[7].Visible = false;
            }
            else if (cmbShowColumns.SelectedValue == "2")
            {
                grdStockSummary.Columns[4].Visible = false;
                grdStockSummary.Columns[5].Visible = true;
                grdStockSummary.Columns[6].Visible = false;
                grdStockSummary.Columns[7].Visible = false;
            }
            else if (cmbShowColumns.SelectedValue == "3")
            {
                grdStockSummary.Columns[4].Visible = false;
                grdStockSummary.Columns[5].Visible = false;
                grdStockSummary.Columns[6].Visible = true;
                grdStockSummary.Columns[7].Visible = false;
            }
            else if (cmbShowColumns.SelectedValue == "4")
            {
                grdStockSummary.Columns[4].Visible = false;
                grdStockSummary.Columns[5].Visible = false;
                grdStockSummary.Columns[6].Visible = false;
                grdStockSummary.Columns[7].Visible = true;
            }
            else if (cmbShowColumns.SelectedValue == "5")
            {
                grdStockSummary.Columns[5].Visible = false;
                grdStockSummary.Columns[6].Visible = false;
                grdStockSummary.Columns[4].Visible = true;
                grdStockSummary.Columns[7].Visible = true;
            }
            else if (cmbShowColumns.SelectedValue == "6")
            {
                grdStockSummary.Columns[0].Visible = true;
                grdStockSummary.Columns[1].Visible = true;
                grdStockSummary.Columns[2].Visible = true;
                grdStockSummary.Columns[3].Visible = true;
                grdStockSummary.Columns[4].Visible = true;
                grdStockSummary.Columns[5].Visible = true;
                grdStockSummary.Columns[6].Visible = true;
                grdStockSummary.Columns[7].Visible = true;
            }
            grdStockSummary.Rebind();
        }

        protected void lnkInwardProduceItemUnits_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Produce Item Detail", varItem.Text);//Srinivas
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",26);", true);

        }

        protected void lnkOutwardProduceItemUnits_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Produce Item Detail", varItem.Text);
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",27);", true);

        }
      
        protected void lnkInwardItemKitReturnUnits_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            HiddenField varItemID = (HiddenField)item.FindControl("hdfGridItemID");
            HiddenField varOUID = (HiddenField)item.FindControl("hdfOUID");
            Label varItem = (Label)item.FindControl("lblDescription");
            string varItemFullName = GetItemFullName("Item Kit Return Detail", varItem.Text);
            //For Below line change string 'varItem.Text' to 'varItemFullName'
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LinkReport('" + HttpUtility.UrlEncode(varItemFullName) + "'," + varItemID.Value + ",'" + dtpStartingDate.SelectedDate + "','" + dtpEndingDate.SelectedDate + "'," + varOUID.Value + ",28);", true);

        }

        protected void grdStockSummary_ItemCreated(object sender, GridItemEventArgs e)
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdStockSummary);

                }

            }
            //End
        }
    }
}
