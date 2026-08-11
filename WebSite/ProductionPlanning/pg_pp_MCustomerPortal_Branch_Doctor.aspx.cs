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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MCustomerPortal_Branch_Doctor : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const string pconst_grdCustomerBranchDoctor_Select = "Select";
        const string pconst_grdCustomerBranchDoctor_CustomerPortalID = "CustomerPortalID";
        const string pconst_grdCustomerBranchDoctor_CustomerBranchID = "CustomerBranchID";
        const string pconst_grdCustomerBranchDoctor_DoctorID = "DoctorID";
        const string pconst_grdCustomerBranchDoctor_DoctorCode = "DoctorCode";
        const string pconst_grdCustomerBranchDoctor_Doctor = "Doctor";
        const string pconst_grdCustomerBranchDoctor_CreatedBy = "CreatedBy";
        const string pconst_grdCustomerBranchDoctor_CreationDate = "CreationDate";
        
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                try
                {

                        
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                    ViewState["BranchIndex"] = Request["BranchIndex"].ToString();
                    ViewState["CustomerPortalID"] = Request["CustomerPortalID"];
                    ViewState["CustomerID"] = Request["CustomerID"];
                    ViewState["CustomerBranchID"] = Request["CustomerBranchID"];
                   
                    txtCustomerBranchCode.Text = Server.UrlDecode(Request["CustomerBranchCode"]);
                    txtCustomerBranch.Text = Server.UrlDecode(Request["CustomerBranch"]);
                 
                    if (Session[BL_Common.Common.Const_CustomerPortal_Branch_Doctor] == null)
                    {
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MCustomerPortal_Branch_Doctor(Convert.ToInt32(ViewState["CustomerID"]),Convert.ToInt32(ViewState["CustomerPortalID"]),Convert.ToInt32(ViewState["CustomerBranchID"]));
                        SQL_MyDataSet_Detail_Information.Tables[0].TableName = ViewState["BranchIndex"].ToString();
                        Session[BL_Common.Common.Const_CustomerPortal_Branch_Doctor] = SQL_MyDataSet_Detail_Information;
                    }
                    else if ((Session[BL_Common.Common.Const_CustomerPortal_Branch_Doctor] as DataSet).Tables.Contains(ViewState["BranchIndex"].ToString()) == false)
                    {
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MCustomerPortal_Branch_Doctor(Convert.ToInt32(ViewState["CustomerID"]), Convert.ToInt32(ViewState["CustomerPortalID"]), Convert.ToInt32(ViewState["CustomerBranchID"]));
                        SQL_MyDataSet_Detail_Information.Tables[0].TableName = ViewState["BranchIndex"].ToString();
                        (Session[BL_Common.Common.Const_CustomerPortal_Branch_Doctor] as DataSet).Tables.Add(SQL_MyDataSet_Detail_Information.Tables[ViewState["BranchIndex"].ToString()].Copy());
                    }

                    ViewState["Set_Edit_Delete_Column"] = true;     
                    grdCustomerBranchDoctor.DataSource = null;
                    grdCustomerBranchDoctor.DataSource = (Session[BL_Common.Common.Const_CustomerPortal_Branch_Doctor] as DataSet).Tables[ViewState["BranchIndex"].ToString()];
                    grdCustomerBranchDoctor.DataBind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                               
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch  (Exception ex)
                  

                {
                    ajxmngr.Alert(ex.Message);

                }
            }
        }

        protected void grdCustomerBranchDoctor_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCustomerBranchDoctor.DataSource = (Session[BL_Common.Common.Const_CustomerPortal_Branch_Doctor] as DataSet).Tables[ViewState["BranchIndex"].ToString()];
            }
        }

        protected void grdCustomerBranchDoctor_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCustomerBranchDoctor, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCustomerBranchDoctor, e);

                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    GridEditableItem item = (GridEditableItem)e.Item;

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void grdCustomerBranchDoctor_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;            
        }

        protected void grdCustomerBranchDoctor_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdCustomerBranchDoctor.MasterTableView.Items)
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
                foreach (GridDataItem dataItem in grdCustomerBranchDoctor.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;                      
                    }
                }
            }
        }

        protected void grdCustomerBranchDoctor_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdCustomerBranchDoctor.Items.Count; i++)
                {
                    if (i < grdCustomerBranchDoctor.Items.Count)
                    {
                        grdCustomerBranchDoctor.Items[i].Edit = true;
                    }
                }
                grdCustomerBranchDoctor.Rebind();
                ViewState["Set_Edit_Delete_Column"] = false;
            }           
        }

        protected void grdCustomerBranchDoctor_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet();
            ViewState["Set_Edit_Delete_Column"] = true;
            grdCustomerBranchDoctor.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerBranchDoctor);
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
               // ScriptManager.RegisterStartupScript(page, page.GetType(), "SendAndClose", "SendAndClose();", true);
            }
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                //$$ Check Grid For Sufficient Row
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session[BL_Common.Common.Const_CustomerPortal_Branch_Doctor] as DataSet).Tables[ViewState["BranchIndex"].ToString()], pconst_grdCustomerBranchDoctor_Select) == false)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerBranchDoctor);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                for (int i = 0; i < grdCustomerBranchDoctor.Items.Count; i++)
                {
                    (Session[BL_Common.Common.Const_CustomerPortal_Branch_Doctor] as DataSet).Tables[ViewState["BranchIndex"].ToString()].Rows[(grdCustomerBranchDoctor.PageSize * grdCustomerBranchDoctor.CurrentPageIndex) + i][pconst_grdCustomerBranchDoctor_Select] = (grdCustomerBranchDoctor.Items[i][pconst_grdCustomerBranchDoctor_Select].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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