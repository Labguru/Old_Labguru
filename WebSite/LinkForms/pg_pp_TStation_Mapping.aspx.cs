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
    public partial class pg_pp_TStation_Mapping : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const string pconst_grdStationMapping_Select = "Select";
        const string pconst_grdStationMapping_CustomerPortalID = "StationMappingID";
        const string pconst_grdStationMapping_CustomerBranchID = "CityID";
        const string pconst_grdStationMapping_DoctorID = "StationID";
        const string pconst_grdStationMapping_DoctorCode = "Code";
        const string pconst_grdStationMapping_Doctor = "Station_Name";
        const string pconst_grdStationMapping_CreatedBy = "CreatedBy";
        const string pconst_grdStationMapping_CreationDate = "CreationDate";
        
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

                    ViewState["BranchIndex"] = Request["BranchIndex"].ToString();
                    ViewState["TerritoryID"] = Request["TerritoryID"];
                    ViewState["UserID"] = Request["UserID"];
                    ViewState["CityID"] = Request["CityID"];

                    txtCustomerBranchCode.Text = Server.UrlDecode(Request["CityCode"]);
                    txtCustomerBranch.Text = Server.UrlDecode(Request["City"]);
                 
                    if (Session[BL_Common.Common.Const_Admin_Station_Mapping] == null)
                    {
                        SQL_MyDataSet_Detail_Information = objWS_Admin.Select_Station_Mapping(Convert.ToInt32(ViewState["UserID"]), Convert.ToInt32(ViewState["TerritoryID"]), Convert.ToInt32(ViewState["CityID"]));
                        SQL_MyDataSet_Detail_Information.Tables[0].TableName = ViewState["BranchIndex"].ToString();
                        Session[BL_Common.Common.Const_Admin_Station_Mapping] = SQL_MyDataSet_Detail_Information;
                    }
                    else if ((Session[BL_Common.Common.Const_Admin_Station_Mapping] as DataSet).Tables.Contains(ViewState["BranchIndex"].ToString()) == false)
                    {
                        SQL_MyDataSet_Detail_Information = objWS_Admin.Select_Station_Mapping(Convert.ToInt32(ViewState["UserID"]), Convert.ToInt32(ViewState["TerritoryID"]), Convert.ToInt32(ViewState["CityID"]));
                        SQL_MyDataSet_Detail_Information.Tables[0].TableName = ViewState["BranchIndex"].ToString();
                        (Session[BL_Common.Common.Const_Admin_Station_Mapping] as DataSet).Tables.Add(SQL_MyDataSet_Detail_Information.Tables[ViewState["BranchIndex"].ToString()].Copy());
                    }

                    ViewState["Set_Edit_Delete_Column"] = true;     
                    grdStationMapping.DataSource = null;
                    grdStationMapping.DataSource = (Session[BL_Common.Common.Const_Admin_Station_Mapping] as DataSet).Tables[ViewState["BranchIndex"].ToString()];
                    grdStationMapping.DataBind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                               
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch
                {

                }
            }
        }

        protected void grdStationMapping_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdStationMapping.DataSource = (Session[BL_Common.Common.Const_Admin_Station_Mapping] as DataSet).Tables[ViewState["BranchIndex"].ToString()];
            }
        }

        protected void grdStationMapping_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdStationMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdStationMapping, e);

                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    GridEditableItem item = (GridEditableItem)e.Item;

                }
            }
            catch 
            {

            }
        }

        protected void grdStationMapping_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;            
        }

        protected void grdStationMapping_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdStationMapping.MasterTableView.Items)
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
                foreach (GridDataItem dataItem in grdStationMapping.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;                      
                    }
                }
            }
        }

        protected void grdStationMapping_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdStationMapping.Items.Count; i++)
                {
                    if (i < grdStationMapping.Items.Count)
                    {
                        grdStationMapping.Items[i].Edit = true;
                    }
                }
                grdStationMapping.Rebind();
                ViewState["Set_Edit_Delete_Column"] = false;
            }           
        }

        protected void grdStationMapping_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet();
            ViewState["Set_Edit_Delete_Column"] = true;
            grdStationMapping.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdStationMapping);
        }
        
        protected void btnClose_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "SendAndClose1", "SendAndClose1();", true);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            Update_Into_Detail_DataSet();
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString());
                //Page page = HttpContext.Current.CurrentHandler as Page;
               // ScriptManager.RegisterStartupScript(page, page.GetType(), "SendAndClose", "SendAndClose();", true);
            }
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                //$$ Check Grid For Sufficient Row
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session[BL_Common.Common.Const_Admin_Station_Mapping] as DataSet).Tables[ViewState["BranchIndex"].ToString()], pconst_grdStationMapping_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdStationMapping);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                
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
                for (int i = 0; i < grdStationMapping.Items.Count; i++)
                {
                    (Session[BL_Common.Common.Const_Admin_Station_Mapping] as DataSet).Tables[ViewState["BranchIndex"].ToString()].Rows[(grdStationMapping.PageSize * grdStationMapping.CurrentPageIndex) + i][pconst_grdStationMapping_Select] = (grdStationMapping.Items[i][pconst_grdStationMapping_Select].FindControl("chkSelectAll") as CheckBox).Checked;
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
    }
}