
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
    public partial class pg_MM_ItemClosingStock_Supplierwise : System.Web.UI.Page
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_ItemClosingStock_Supplierwise, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["SupplierWise_ClosingStock"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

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
                    btnGetDetail_Click(null, null);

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
                //if (Convert.ToInt32(cmbOrganizationUnit.SelectedValue) == 0)
                //{
                //    ajxmngr.Alert("Please select OU !!!");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrganizationUnit);
                //    return;
                //}

                //if (Convert.ToInt32(cmbOrganizationUnit.SelectedValue) != 0)
                {

                    DataSet ds = new DataSet();
                    ds = new BL_Common.Form_Common_Method().Get_mm_ItemClosingStock_Supplierwise_Details(
                    Convert.ToInt32(cmbOrganizationUnit.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOrganizationUnit.SelectedValue),
                    objLogin_Information.LoginCompanyID);
                    grdSupplierWiseStock.DataSource = ds;
                    grdSupplierWiseStock.VirtualItemCount = ds.Tables[0].Rows.Count;
                    grdSupplierWiseStock.DataBind();

                    Session["SupplierWise_ClosingStock"] = ds;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSupplierWiseStock);
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert("No Record Found !!!");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSupplierWiseStock);
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSupplierWiseStock);
            }
        }
        #endregion

        protected void grdSupplierWiseStock_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {

            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSupplierWiseStock.DataSource = (Session["SupplierWise_ClosingStock"] as DataSet).Tables[0];
            }

        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void grdSupplierWiseStock_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdSupplierWiseStock.Rebind();
        }

        protected void grdSupplierWiseStock_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 14-11-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["SupplierWise_ClosingStock"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSupplierWiseStock);

                }

            }
            //End
        }
    }
}
