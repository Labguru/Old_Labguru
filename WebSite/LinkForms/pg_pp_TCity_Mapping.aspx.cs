using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Web.UI.HtmlControls;
using System.Configuration;
using System.Collections;

namespace DentaSoft.LinkForm
{
    public partial class pg_pp_TCity_Mapping : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const string pconst_grdCityMapping_Select = "Select";
        const string pconst_grdCityMapping_CityMappingID = "CityMappingID";
        const string pconst_grdCityMapping_CityID = "CityID";
        const string pconst_grdCityMapping_Code = "Code";
        const string pconst_grdCityMapping_City_Name = "City_Name";
        const string pconst_grdCityMapping_StationMap = "StationMap";
        const string pconst_grdCityMapping_CreatedBy = "Createdby";
        const string pconst_grdCityMapping_CreationDate = "CreationDate";
        
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_Admin objWS_Admin;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                try
                {

                        
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                    ViewState["RowIndex"] = Request["RowIndex"].ToString();
                    ViewState["TerritoryID"] = Request["TerritoryID"];
                    ViewState["UserID"] = Request["UserID"];
                    ViewState["CustomerBranchID"] = 0;

                    txtCityCode.Text = Server.UrlDecode(Request["TerritoryCode"]);
                    txtCity.Text = Server.UrlDecode(Request["Territory"]);
                 
                    if (Session[BL_Common.Common.Const_Admin_City_Mapping] == null)
                    {
                        SQL_MyDataSet_Detail_Information = objWS_Admin.Select_City_Mapping(Convert.ToInt32(ViewState["TerritoryID"]), Convert.ToInt32(ViewState["UserID"]));
                        SQL_MyDataSet_Detail_Information.Tables[0].TableName = ViewState["RowIndex"].ToString();
                        Session[BL_Common.Common.Const_Admin_City_Mapping] = SQL_MyDataSet_Detail_Information;
                    }
                    else if ((Session[BL_Common.Common.Const_Admin_City_Mapping] as DataSet).Tables.Contains(ViewState["RowIndex"].ToString()) == false)
                    {
                        SQL_MyDataSet_Detail_Information = objWS_Admin.Select_City_Mapping(Convert.ToInt32(ViewState["TerritoryID"]), Convert.ToInt32(ViewState["UserID"]));
                        SQL_MyDataSet_Detail_Information.Tables[0].TableName = ViewState["RowIndex"].ToString();
                        (Session[BL_Common.Common.Const_Admin_City_Mapping] as DataSet).Tables.Add(SQL_MyDataSet_Detail_Information.Tables[ViewState["RowIndex"].ToString()].Copy());
                    }

                    ViewState["Set_Edit_Delete_Column"] = true;     
                    grdCityMapping.DataSource = null;
                    grdCityMapping.DataSource = (Session[BL_Common.Common.Const_Admin_City_Mapping] as DataSet).Tables[ViewState["RowIndex"].ToString()];
                    grdCityMapping.DataBind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                               
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch
                {

                }
            }
        }

        protected void grdCityMapping_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCityMapping.DataSource = (Session[BL_Common.Common.Const_Admin_City_Mapping] as DataSet).Tables[ViewState["RowIndex"].ToString()];
            }
        }

        protected void grdCityMapping_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCityMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCityMapping, e);

                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    GridEditableItem item = (GridEditableItem)e.Item;

                }
            }
            catch  
            {

            }
        }

        protected void grdCityMapping_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;            
        }

        protected void grdCityMapping_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdCityMapping.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;                       
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdCityMapping.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;                      
                    }
                }
            }
        }

        protected void grdCityMapping_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdCityMapping.Items.Count; i++)
                {
                    if (i < grdCityMapping.Items.Count)
                    {
                        grdCityMapping.Items[i].Edit = true;
                    }
                }
                grdCityMapping.Rebind();
                ViewState["Set_Edit_Delete_Column"] = false;
            }           
        }

        protected void grdCityMapping_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet();
            ViewState["Set_Edit_Delete_Column"] = true;
            grdCityMapping.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCityMapping);
        }
        
        protected void btnClose_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "SendAndClose", "SendAndClose();", true);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            Update_Into_Detail_DataSet();
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString());
                //Page page = HttpContext.Current.CurrentHandler as Page;
                //ScriptManager.RegisterStartupScript(page, page.GetType(), "SendAndClose", "SendAndClose();", true);
            }
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                //$$ Check Grid For Sufficient Row
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session[BL_Common.Common.Const_Admin_City_Mapping] as DataSet).Tables[ViewState["RowIndex"].ToString()], pconst_grdCityMapping_Select) == false)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCityMapping);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion     

        #region Update_Into_Detail_DataSet

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            try
            {
                for (int i = 0; i < grdCityMapping.Items.Count; i++)
                {
                    (Session[BL_Common.Common.Const_Admin_City_Mapping] as DataSet).Tables[ViewState["RowIndex"].ToString()].Rows[(grdCityMapping.PageSize * grdCityMapping.CurrentPageIndex) + i][pconst_grdCityMapping_Select] = (grdCityMapping.Items[i][pconst_grdCityMapping_Select].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
            }
        }

        #endregion
     
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {

            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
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
            }           
        }
        protected void lnkbtnStationMap_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varUserID, varTerritoryID, varCityID;
            string varCityCode, varCity;
            varUserID = Convert.ToInt32(ViewState["UserID"]);
            varCityCode = (item[pconst_grdCityMapping_Code].Controls[0] as TextBox).Text;
            varCity = (item[pconst_grdCityMapping_City_Name].Controls[0] as TextBox).Text;
            varTerritoryID = Convert.ToInt32(ViewState["TerritoryID"]);
            varCityID = Convert.ToInt32((item[pconst_grdCityMapping_CityID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdCityMapping_CityID].Controls[0] as RadNumericTextBox).Text);
            string varRowIndex = ViewState["RowIndex"].ToString() + item.ItemIndex.ToString();
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_StationMapping_Window('" + varRowIndex + "'," + varUserID + "," + varTerritoryID + "," + varCityID + ",'" + Server.UrlEncode(varCityCode).Replace("'", "\\'") + "','" + Server.UrlEncode(varCity).Replace("'", "\\'") + "')", true);
        }
    }
}