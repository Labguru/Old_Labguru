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

namespace DentaSoft.Admin
{
    public partial class pg_Admin_MCheckUserAccess : System.Web.UI.Page
    {
        WS_DentaSoft.WS_Admin objWS_Admin;

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {

                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    SQL_MyScreenInitialInformation_DataSet = objWS_Admin.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.pg_Admin_MCheckUserAccess, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["pg_Admin_MCheckUserAccess_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAccessList, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.pg_Admin_MCheckUserAccess, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbAccessType.SelectedValue);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAccessType);
                    ajxmngr.Alert(ex.Message);
                }
            }

        }

        protected void cmbAccessType_SelectedIndexChanged1(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbAccessList.SelectedIndex = 0;
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAccessList, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.pg_Admin_MCheckUserAccess, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbAccessType.SelectedValue);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAccessList);
        }


        protected void btnGetDetails_Click(object sender, EventArgs e)
        {

            if(cmbAccessList.SelectedIndex == 0 )
            {
                ajxmngr.Alert("Please Select Access Type List"); 
                grdCheckUserAccess.DataSource = "";
                grdCheckUserAccess.DataBind();
                return;

            }
            else
            {
                try
                {
                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataSet ds = new DataSet();
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                    DataSet Sql_MyDataSet = new DataSet();
                    ds = objWS_Admin.GetUserAccessDetail(Convert.ToInt32(cmbAccessType.SelectedValue), Convert.ToInt32(cmbAccessList.SelectedValue));
                    ViewState["CheckUserAccess_DataSet"] = ds;
                    grdCheckUserAccess.DataSource = ViewState["CheckUserAccess_DataSet"];
                    grdCheckUserAccess.DataBind();
                    grdCheckUserAccess.Rebind();
                    ViewState["Set_Edit_Delete_Column"] = true;
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert("No Record Found");
                        if (ViewState["CheckUserAccess_DataSet"] != null)
                        { 
                            grdCheckUserAccess.DataSource = "";
                            grdCheckUserAccess.DataBind();
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAccessType);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAccessList);
                    }
                }
                catch (Exception ex)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAccessType);
                    ajxmngr.Alert(ex.Message);
                }

            }

        }


       

      
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
        }

        protected void cmbAccessList_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            //btnGetDetails_Click(null, null);
            if (cmbAccessList.SelectedIndex == 0)
            {              
                grdCheckUserAccess.DataSource = "";
                grdCheckUserAccess.DataBind();
               
            }
            
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
        }

        protected void grdCheckUserAccess_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 08-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["pg_Admin_MCheckUserAccess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCheckUserAccess);

                }

            }
            //End
        }
    }
}