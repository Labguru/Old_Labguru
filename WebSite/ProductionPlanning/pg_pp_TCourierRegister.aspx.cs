using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;
using System.Collections;
using System.IO;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TCourierRegister : System.Web.UI.Page
    {
        #region Varibles_Declaration
        const byte pconstDataSet_Table_PP_TCourierRegister = 0;
        WS_DentaSoft.WS_ProductionPlanning objWSProductionPlanning;

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWSProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_CourierRegister, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    ViewState["SetReadOnlyColumn_Attachment"] = true;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                    ViewCourierRegister_Report();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                catch (Exception ex)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWSProductionPlanning = null;
                }
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            (ViewState["PP_CourierRegister_DataSet"] as DataSet).Tables[0].Columns.Remove("Edit");
            (ViewState["PP_CourierRegister_DataSet"] as DataSet).Tables[0].Columns.Remove("Delete");
            (ViewState["PP_CourierRegister_DataSet"] as DataSet).Tables[0].Columns.Remove("CourierRegisterID");
            (ViewState["PP_CourierRegister_DataSet"] as DataSet).Tables[0].Columns.Remove("JobDeliveryID");
            (ViewState["PP_CourierRegister_DataSet"] as DataSet).Tables[0].Columns.Remove("ReferenceID");
            (ViewState["PP_CourierRegister_DataSet"] as DataSet).Tables[0].Columns.Remove("ThirdPartyCustomerCode");
            dt = (ViewState["PP_CourierRegister_DataSet"] as DataSet).Tables[0].Copy();

            string FileName = "CourierRegister";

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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Page.IsValid)
                {

                    if ((grdCourierRegister.EditItems.Count != 0) || (grdCourierRegister.MasterTableView.IsItemInserted == true))
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCourierRegister);
                        return;
                    }

                    objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataSet ds_result = new DataSet();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    int varReturn = 0;
                    ds_result = (ViewState["PP_CourierRegister_DataSet"] as DataSet);

                    for (int i = 0; i < ds_result.Tables[0].Rows.Count; i++)
                    {
                        objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        if (ds_result.Tables[0].Rows[i]["StatusID"].ToString().Equals("3") && ds_result.Tables[0].Rows[i]["DeliveryDate"].ToString().Equals(""))
                        {
                            ajxmngr.Alert("Please provide Delivery Date.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdCourierRegister, i, "StatusID", true);
                            return;
                        }
                    }

                    varReturn = objWSProductionPlanning.Save_Detail_Information(objLogin_Information.LoginUserID, (ViewState["PP_CourierRegister_DataSet"] as DataSet));

                    if (varReturn == 0)
                    {
                        ajxmngr.Alert("Record(s) saved successfully.");
                        DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                        SQL_MyDataSet_Detail_Information = objWSProductionPlanning.Search_Detail_Information(objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, Convert.ToInt32(cmbDuration.SelectedValue), Convert.ToByte(cmbStatus.SelectedValue));

                        ViewState["PP_CourierRegister_DataSet"] = SQL_MyDataSet_Detail_Information;
                        ViewState["PP_CourierRegister_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();


                        grdCourierRegister.DataSource = SQL_MyDataSet_Detail_Information;
                        grdCourierRegister.VirtualItemCount = (ViewState["PP_CourierRegister_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCourierRegister].Rows.Count;
                        grdCourierRegister.Rebind();
                        //grdCourierRegister.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }


        protected void ViewCourierRegister_Report()
        {
            objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            SQL_MyDataSet_Detail_Information = objWSProductionPlanning.View_CourierRegister_Report(objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, Convert.ToInt32(cmbDuration.SelectedValue), Convert.ToByte(cmbStatus.SelectedValue));

            ViewState["PP_CourierRegister_DataSet"] = SQL_MyDataSet_Detail_Information;
            ViewState["PP_CourierRegister_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

            lblRecordCount.Visible = true;
            lblRecordCount.Text = "No of Record(s) : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;

            grdCourierRegister.DataSource = SQL_MyDataSet_Detail_Information;
            grdCourierRegister.VirtualItemCount = (ViewState["PP_CourierRegister_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCourierRegister].Rows.Count;
            grdCourierRegister.Rebind();
        }

        protected void cmbDuration_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            ViewCourierRegister_Report();
        }

        protected void cmbStatus_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            ViewCourierRegister_Report();
        }

        protected void grdCourierRegister_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCourierRegister.DataSource = (ViewState["PP_CourierRegister_DataSet"] as DataSet);
            }
        }

        protected void grdCourierRegister_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_Attachment"] == true)
            {
                for (int i = 0; i < grdCourierRegister.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCourierRegister, (ViewState["PP_CourierRegister_DataSet"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["SetReadOnlyColumn_Attachment"] = false;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {


            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCourierRegister);
            }
        }

        protected void grdCourierRegister_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCourierRegister, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCourierRegister, e);


            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCourierRegister, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item["StatusID"].Controls[0] as RadComboBox), (item["Weight"].Controls[0] as RadNumericTextBox));
                (item["TransactionDate"].Controls[0] as RadDatePicker).Enabled = false;
                (item["TransactionDate"].Controls[0] as RadDatePicker).BorderStyle = BorderStyle.None;
            }
        }

        protected void grdCourierRegister_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdCourierRegister_Row"] = e;
            }
        }

        protected void grdCourierRegister_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdCourierRegister.Rebind();
            ViewState["CourierRegister_Edit_Row"] = true;
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_CourierRegister_DataSet"];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {

                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdCourierRegister.ID)
                        {
                            //Paging
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdCourierRegister.PageSize * grdCourierRegister.CurrentPageIndex) + e.Item.ItemIndex];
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
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdCourierRegister.ID)
                                {
                                    DataSet_Row["Edit"] = true;
                                }
                                ViewState["PP_CourierRegister_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void grdCourierRegister_ItemCommand(object source, GridCommandEventArgs e)
        {
            //pnlAttempt.Visible = false;

            if ((grdCourierRegister.EditItems.Count != 0) && (e.CommandName == RadGrid.EditCommandName))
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
                        grdCourierRegister.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdCourierRegister.EditItems.Count != 0 || grdCourierRegister.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }

        }

        protected void dsShipmentType_Init(object sender, EventArgs e)
        {

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsShipmentType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_pp_CourierRegisterStatus, 2);
        }

        protected void dsStatus_Init(object sender, EventArgs e)
        {

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_pp_CourierRegisterStatus, 1);
        }
    }
}
