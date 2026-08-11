using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using System.Collections;
using System.Net;
using System.IO;

namespace DentaSoft.Reports1
{
    public partial class pg_mm_TBarcodeWise_ClosingStock : System.Web.UI.Page
    {
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        //******        

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                DataSet ds = new DataSet();
                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TBarcodeWise_ClosingStock, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["BarcodeWise_ClosingStockdashboard"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                    0, objLogin_Information.LoginUserID, false, true);

                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                    {
                        cmbOrganizationUnit.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                        cmbOrganizationUnit.Enabled = true;
                    }
                    else
                    {
                        cmbOrganizationUnit.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                        cmbOrganizationUnit.Enabled = false;
                    }

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode, txtItemCode.ID, imgbtnItem.ID, "", 0, "");
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert("Error on Page Load");
                    throw ex;
                }
            }
        }

        #region Get Detail
        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                if (Convert.ToInt32(cmbOrganizationUnit.SelectedValue) == 0)
                {
                    ajxmngr.Alert("Please select OU !!!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrganizationUnit);
                    return;
                }

                if (Convert.ToInt32(cmbOrganizationUnit.SelectedValue) != 0)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataSet ds = new DataSet();

                    ds = objWS_ProductionPlanning.BarcodeWise_ClosingStock(Convert.ToInt32(cmbOrganizationUnit.SelectedValue), Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(cmbType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbType.SelectedValue));
                    grdPendingGoodsReceipt.DataSource = ds;
                    grdPendingGoodsReceipt.VirtualItemCount = ds.Tables[0].Rows.Count;
                    grdPendingGoodsReceipt.Rebind();
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Session["BarcodeWise_ClosingStock"] = ds;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPendingGoodsReceipt);
                    //if (ds == null || ds.Tables.Count == 0)
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert("No Record Found !!!");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPendingGoodsReceipt);
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPendingGoodsReceipt);
            }
        }
        #endregion
        protected void grdPendingGoodsReceipt_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (Convert.ToInt32(cmbOrganizationUnit.SelectedValue) != 0 && Session["BarcodeWise_ClosingStock"] != null)
            {
                if (e.RebindReason == GridRebindReason.ExplicitRebind)
                {
                    grdPendingGoodsReceipt.DataSource = (Session["BarcodeWise_ClosingStock"] as DataSet).Tables[0];
                }
            }

        }
        protected void grdPendingGoodsReceipt_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdPendingGoodsReceipt.Items.Count; i++)
                {
                    grdPendingGoodsReceipt.Items[i].Edit = true;
                }
                grdPendingGoodsReceipt.Rebind();
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            //if ((Convert.ToInt32(cmbType.SelectedValue) == 0) || (Convert.ToInt32(cmbType.SelectedValue) == 1))
            //{
            //    grdPendingGoodsReceipt.MasterTableView.GetColumn("Supplier").Display = false;
            //}
            //else
            //{
            //    grdPendingGoodsReceipt.MasterTableView.GetColumn("Supplier").Display = true;
            //}

            //if (Convert.ToInt32(cmbType.SelectedValue) == 2)
            //{
            //    grdPendingGoodsReceipt.MasterTableView.GetColumn("GoodsReceiptDate").Display = true;
            //}
            //else
            //{
            //    grdPendingGoodsReceipt.MasterTableView.GetColumn("GoodsReceiptDate").Display = false;
            //}
            
        }

        protected void imgbtnItem_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCode_TextChanged(sender, e);
        }
        protected void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seventeen, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCode.ID, out My_DataRow,
            //    objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, txtItemCode.Text.Trim(), false, true, Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), BL_Common.Common.Enum_SituationID.Seventeen);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seventeen, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCode.ID, out My_DataRow,
                objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, txtItemCode.Text.Trim(), false, true, 0, 0, 0, BL_Common.Common.Enum_SituationID.Seventeen);


            ViewState["ImageButtonClicked"] = false;
            hdfItemID.Value = My_DataRow["ID"].ToString();
            txtItemCode.Text = My_DataRow["Code"].ToString();
            txtItem.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);

            }
            else
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (varSearchComponent[1] == "5")
            {
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdTCDDetail_Row"];
                if (e1 != null)
                {
                    //((e1.Item as GridEditableItem)["FileName"].Controls[0] as TextBox).Text = Convert.ToString(Session["FileName"]);
                    //((e1.Item as GridEditableItem)["FilePath"].Controls[0] as TextBox).Text = Convert.ToString(Session["FilePath"]);
                    //((e1.Item as GridEditableItem)["FileNames"].FindControl("btnViewFile") as LinkButton).Text = Convert.ToString(Session["FileName"]);

                    hdfSoftwareSubComponentID.Value = "";
                    //BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdGoodsReceipt_TCD.ID.ToString(), false);
                }
            }


            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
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
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                        }
                                        else
                                        {

                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                        }
                                    }
                                }
                                break;

                        }

                        if (varSearchComponent_Grid.Length == 1)
                        {
                            if (varSearchComponent.Length > 2)
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                        hdfSearchComponent.Value = "";
                    }
                    break;
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void grdPendingGoodsReceipt_ItemCommand(object source, GridCommandEventArgs e)
        {


        }
        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["BarcodeWise_ClosingStockdashboard"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_TGOODSRECEIPT_TCDDASHBOARD"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, true, pnlOperationButton, false);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        //protected void cmbOrganizationUnit_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    // btnGetDetail_Click(null, null);
        //}

        protected void grdPendingGoodsReceipt_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            ViewState["Set_Edit_Delete_Column"] = true;
            grdPendingGoodsReceipt.Rebind();
        }

        protected void grdPendingGoodsReceipt_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 16-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["BarcodeWise_ClosingStockdashboard"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPendingGoodsReceipt);

                }

            }
            //End
        }

    }
}
