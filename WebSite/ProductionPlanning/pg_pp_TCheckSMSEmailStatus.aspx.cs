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
    public partial class pg_pp_TCheckSMSEmailStatus : System.Web.UI.Page
    {
        #region Varibles_Declaration
        const byte pconstDataSet_Table_pp_TCheckSMSEmailStatus = 0;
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
                    //SQL_MyScreenInitialInformation_DataSet = objWSProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCheckSMSEmailStatus, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    
                    //btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    ViewState["SetReadOnlyColumn_Attachment"] = true;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                    //ViewChechSMSEmail_Report();
                
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,btnGetDetails);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,btnGetDetails);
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
            //(ViewState["PP_ChckSMSEmailStatus_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            //(ViewState["PP_ChckSMSEmailStatus_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            //(ViewState["PP_ChckSMSEmailStatus_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            //(ViewState["PP_ChckSMSEmailStatus_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            //(ViewState["PP_ChckSMSEmailStatus_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            //(ViewState["PP_ChckSMSEmailStatus_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(8);
            //(ViewState["PP_ChckSMSEmailStatus_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(18);
            dt = (ViewState["PP_ChckSMSEmailStatus_DataSet"] as DataSet).Tables[0].Copy();

            string FileName = "CheckSMSEmailStatus";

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

        //protected void btnSave_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        if (Page.IsValid)
        //        {

        //            if ((grdChckSMSEmailStatus.EditItems.Count != 0) || (grdChckSMSEmailStatus.MasterTableView.IsItemInserted == true))
        //            {
        //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdChckSMSEmailStatus);
        //                return;
        //            }

        //            objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
        //            DataSet ds_result = new DataSet();
        //            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
        //            int varReturn = 0;
        //            ds_result = (ViewState["PP_ChckSMSEmailStatus_DataSet"] as DataSet);

        //            for (int i = 0; i < ds_result.Tables[0].Rows.Count; i++)
        //            {
        //                objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
        //                if (ds_result.Tables[0].Rows[i]["StatusID"].ToString().Equals("3") && ds_result.Tables[0].Rows[i]["DeliveryDate"].ToString().Equals(""))
        //                {
        //                    ajxmngr.Alert("Please provide Delivery Date.");
        //                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdChckSMSEmailStatus, i, "StatusID", true);                        
        //                    return;
        //                }
        //            }

        //            varReturn = objWSProductionPlanning.Save_Detail_Information(objLogin_Information.LoginUserID, (ViewState["PP_ChckSMSEmailStatus_DataSet"] as DataSet));

        //            if (varReturn == 0)
        //            {
        //                ajxmngr.Alert("Record(s) saved successfully.");
        //                DataSet SQL_MyDataSet_Detail_Information = new DataSet();

        //                SQL_MyDataSet_Detail_Information = objWSProductionPlanning.Search_Detail_Information(objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, Convert.ToInt32(cmbType.SelectedValue), Convert.ToByte(cmbStatus.SelectedValue));

        //                ViewState["PP_ChckSMSEmailStatus_DataSet"] = SQL_MyDataSet_Detail_Information;
        //                ViewState["PP_ChckSMSEmailStatus_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();


        //                grdChckSMSEmailStatus.DataSource = SQL_MyDataSet_Detail_Information;
        //                grdChckSMSEmailStatus.VirtualItemCount = (ViewState["PP_ChckSMSEmailStatus_DataSet"] as DataSet).Tables[pconstDataSet_Table_pp_TCheckSMSEmailStatus].Rows.Count;
        //                grdChckSMSEmailStatus.Rebind();
        //                //grdChckSMSEmailStatus.DataBind();
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert(ex.Message);
        //    }
        //}

        //protected void btnrdwinClose_Click(object sender, EventArgs e)
        //{
        //    ArrayList varControlArrayList = new ArrayList();
        //    string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

        //}

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }


        protected void ViewChechSMSEmail_Report()
        {
            objWSProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            SQL_MyDataSet_Detail_Information = objWSProductionPlanning.ViewChechSMSEmail_Report(Convert.ToInt32(cmbType.SelectedValue), Convert.ToInt32(cmbStatus.SelectedValue));

            ViewState["PP_ChckSMSEmailStatus_DataSet"] = SQL_MyDataSet_Detail_Information;
            ViewState["PP_ChckSMSEmailStatus_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

            //lblRecordCount.Visible = true;
            //lblRecordCount.Text = "No of Record(s) : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;

            grdChckSMSEmailStatus.DataSource = SQL_MyDataSet_Detail_Information;
            //grdChckSMSEmailStatus.VirtualItemCount = (ViewState["PP_ChckSMSEmailStatus_DataSet"] as DataSet).Tables[pconstDataSet_Table_pp_TCheckSMSEmailStatus].Rows.Count;
            grdChckSMSEmailStatus.DataBind();
        }

        protected void grdChckSMSEmailStatus_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdChckSMSEmailStatus.DataSource = (ViewState["PP_ChckSMSEmailStatus_DataSet"] as DataSet);
            }
        }

        protected void grdChckSMSEmailStatus_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_Attachment"] == true)
            {
                for (int i = 0; i < grdChckSMSEmailStatus.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdChckSMSEmailStatus, (ViewState["PP_ChckSMSEmailStatus_DataSet"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["SetReadOnlyColumn_Attachment"] = false;
            }
        }

        //private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        //{
        //    try
        //    {


        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdChckSMSEmailStatus);
        //    }
        //}

        protected void grdChckSMSEmailStatus_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdChckSMSEmailStatus, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            //BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdChckSMSEmailStatus, e);


            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdChckSMSEmailStatus, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item["StatusID"].Controls[0] as RadComboBox), (item["Weight"].Controls[0] as RadNumericTextBox));
            }
        }

        protected void grdChckSMSEmailStatus_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdChckSMSEmailStatus_Row"] = e;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                cmbStatus.SelectedValue = "0";
                cmbType.SelectedValue = "0";
                (ViewState["PP_ChckSMSEmailStatus_DataSet"] as DataSet).Tables[0].Rows.Clear();
                grdChckSMSEmailStatus.Rebind();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            if (cmbType.SelectedValue != "0")
            {
                if (cmbStatus.SelectedValue != "0")
                {
                    ViewChechSMSEmail_Report();
                }
                else 
                {
                    ajxmngr.Alert("Please Select Status.");
                }
            }
            else
            {
                ajxmngr.Alert("Please Select Type.");
            }
        }
    }
}
