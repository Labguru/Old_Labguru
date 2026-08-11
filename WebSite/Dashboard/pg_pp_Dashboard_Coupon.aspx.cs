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
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.Reports
{
    public partial class pg_pp_Dashboard_Coupon : System.Web.UI.Page
    {

        #region Varible_Declaration

        const byte pconstDataSet_Table_Customer = 0;
        const byte pconstDataSet_Table_Customer_Detail = 0;


        const string pconst_grdDashboardCoupon_Delete = "Delete";
        const string pconst_grdDashboardCoupon_Edit = "Edit";
        const string pconst_grdDashboardCoupon_Select = "Select";

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        const int pconst_grdDashboardCoupon_ColIndex_Delete = 0;
        const int pconst_grdDashboardCoupon_ColIndex_Edit = 1;
        const int pconst_grdDashboardCoupon_ColIndex_Select = 2;

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["pp_Dashboard_Coupon_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["pp_Dashboard_Coupon_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], true, false, pnlOperationButton1,false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            chkShowAvaliableCoupon.Checked = false;
            hdfCustomerID.Value = "";
            txtCustomerCode.Text = "";
            txtCustomerDescription.Text = "";
            try
            {
                if (Session["PP_TJobsEntry_Detail_DataSet"] != null)
                {
                    (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    grdDashboardCoupon.DataSource = (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0];
                    grdDashboardCoupon.DataBind();

                    //grdDashboardCoupon.DataSource = "";
                    //grdDashboardCoupon.DataBind();
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    dtpStartingDate.SelectedDate = DateTime.Now.AddDays(-30).Date;
                    dtpEndingDate.SelectedDate = DateTime.Now.Date;

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Dashboard_Coupon, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["pp_Dashboard_Coupon_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    ViewState["Set_Edit_Delete_Column"] = true;
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Operation_Button();
                    btnGetDetails_Click(null, null);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    ViewState["Product_Edit_Row"] = true;
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }
        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnit.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnit);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnit);
            }
        }
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Default_Value_In_Controls();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                if (dtpStartingDate.SelectedDate == null || dtpEndingDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Provide Date Range");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                    return;
                }
                //if (e != null)
                //{
                //    if (hdfOrganizationUnit.Value == "" || hdfOrganizationUnit.Value == "0")
                //    {
                //        ajxmngr.Alert("Please Provide Organization Unit");
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                //        return;
                //    }
                    
                //}
                
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();

                ds = objWS_ProductionPlanning.Show_PP_Dashboard_Coupon(Session, this.Page, Convert.ToDateTime(dtpStartingDate.SelectedDate), 
                    Convert.ToDateTime(dtpEndingDate.SelectedDate), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    0, 0, chkShowAvaliableCoupon.Checked,
                    Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value)
                    , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                Session["PP_TJobsEntry_Detail_DataSet"] = ds;
                grdDashboardCoupon.DataSource = Session["PP_TJobsEntry_Detail_DataSet"];
                grdDashboardCoupon.VirtualItemCount = (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
                grdDashboardCoupon.DataBind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }
        /// <summary>
        /// AdDeD bY vIvEk
        /// </summary>
        /// <param name="source"></param>
        /// <param name="e"></param>
        protected void grdDashboardCoupon_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDashboardCoupon.DataSource = (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet);
            }
        }
        protected void grdDashboardCoupon_ItemCommand(object source, GridCommandEventArgs e)
         {
            if (
                  (e.CommandName == RadGrid.PerformInsertCommandName)
                  || (e.CommandName == RadGrid.UpdateCommandName)
                  || (e.CommandName == RadGrid.DeleteCommandName)
                 )
            {
                Update_Single_Row_In_Dataset(e);

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["PP_TJobsEntry_Detail_DataSet"] = null;
                Session["PP_TJobsEntry_Detail_DataSet"] = (Session["Admin_TProductCorrection_Detail_DataSet_Original"] as DataSet).Copy();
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
                ViewState["Set_Edit_Delete_Column"] = true;
                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdDashboardCoupon.EditItems.Count != 0) || (grdDashboardCoupon.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
        }
        protected void grdDashboardCoupon_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdDashboardCoupon.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdDashboardCoupon, (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0], pconst_grdDashboardCoupon_Edit, pconst_grdDashboardCoupon_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TJobsEntry_Detail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);
                    if (e.Canceled == false)
                    {
                        if (e.Item.OwnerTableView.IsItemInserted)
                        {
                            DataSet_Row[pconst_grdDashboardCoupon_Delete] = false;
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                            Session["PP_TJobsEntry_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                        }
                        else
                        {
                            DataSet_Row[pconst_grdDashboardCoupon_Edit] = true;
                            Session["PP_TJobsEntry_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                        }
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdDashboardCoupon.Items.Count + " );", true);
                        ViewState["Detail_Info_Changed"] = true;
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TJobsEntry_Detail_DataSet"];
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdDashboardCoupon_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdDashboardCoupon_Delete]);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdDashboardCoupon.PageSize * grdDashboardCoupon.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdDashboardCoupon_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdDashboardCoupon.PageSize * grdDashboardCoupon.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdDashboardCoupon_Delete]);
                    Session["PP_TJobsEntry_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet Sql_MyDataSet;
                bool varIsExist = false;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                Sql_MyDataSet = (DataSet)Session["PP_TJobsEntry_Detail_DataSet"];
                int varError_Number;
                for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i]["Delete"]) == true)
                    {
                        int varDeletedCustomerID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["CustomerID"]);
                        int varDeletedCouponID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["CouponID"]);

                        varIsExist = objWS_ProductionPlanning.fn_check_couponexist(varDeletedCouponID, varDeletedCustomerID);
                        if (varIsExist)
                        {
                            ajxmngr.Alert("Can Not Delete !");
                            return;
                        }
                        {
                            varError_Number = objWS_ProductionPlanning.Delete_PP_Dashboard_Coupon(varDeletedCustomerID, varDeletedCouponID);
                        }
                        btnGetDetails_Click(null, null);
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDashboardCoupon);
            }
            finally
            {
                objWS_ProductionPlanning = null;
            }
        }

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[0].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            return varReturnVal;
        }

        protected void lnkbtnRePrint_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varCustomer = 0;
            int varCouponID = 0;
            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Rpts/Customer_Coupons.rpt"));

            varCustomer = Convert.ToInt32(item["CustomerID"].Text);
            varCouponID = Convert.ToInt32(item["CouponID"].Text);

            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            if (objWS_ProductionPlanning.Show_RPT_PP_GenerateCoupon(Session, this, myReportDocument,
                                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_InvoiceAnalysis,
                                objLogin_Information.OrganizationLanguageID,
                                objLogin_Information.LoginLanguageID,
                                objLogin_Information.LoginRoleTypeID,
                                objLogin_Information.LoginCompanyID,
                                objLogin_Information.LoginOrganizationUnitID,
                                objLogin_Information.LoginUserID,
                                objLogin_Information.LoginReferenceID,
                                varCustomer, varCouponID,
                                objLogin_Information.LoginOrganizationUnit) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDashboardCoupon);
                return;
            }
        }




        protected void lnkbtnViewCoupon_Click(object sender, EventArgs e)
        {
            LinkButton lnkbtnViewedit = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)lnkbtnViewedit.NamingContainer;
            int varCouponID = 0;
            varCouponID = Convert.ToInt32(item["CouponID"].Text);

            int varCustomerID = 0;
            varCustomerID = Convert.ToInt32(item["CustomerID"].Text);
            Session["CustomerName"] = item["Customer"].Text;
            //int varCouponDetailID = 0;
            //varCouponDetailID = Convert.ToInt32(item["CouponDetailID"].Text);

            Page page = HttpContext.Current.CurrentHandler as Page;
            //ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_ViewCoupon_DetailWindow('" + varCouponID + "','" + varCustomerID + "','" + varCouponDetailID + "')", true);
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_ViewCoupon_DetailWindow('" + varCouponID + "','" + varCustomerID + "')", true);

        }





        protected void lnkbtnTotalCoupon_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet ds = new DataSet();
            if ((sender as LinkButton).Text == "0")
            {
                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDashboardCoupon);
                return;
            }
            int varCustomer = 0;
            int varCouponID = 0;
            varCustomer = Convert.ToInt32(item["CustomerID"].Text);
            varCouponID = Convert.ToInt32(item["CouponID"].Text);
            ds = objWS_ProductionPlanning.Show_PP_Dashboard_Coupon(Session, this.Page, Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate), varCustomer, varCouponID, 1,false, Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
            //Added by sudhir 
            grdDashboardCouponDetail.MasterTableView.Columns[1].Visible = false;
            grdDashboardCouponDetail.MasterTableView.Columns[2].Visible = false;
            grdDashboardCouponDetail.MasterTableView.Columns[3].Visible = false;
            grdDashboardCouponDetail.MasterTableView.Columns[4].Visible = false;
            grdDashboardCouponDetail.MasterTableView.Columns[5].Visible = false;
            tltpQueryDetails.Height = 400;
            tltpQueryDetails.Width = 400;
            //end
            grdDashboardCouponDetail.DataSource = ds;
            //grdDashboardCoupon.VirtualItemCount = (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
            grdDashboardCouponDetail.DataBind();
            tltpQueryDetails.Show();
        }
        protected void lnkbtnAppliedCoupon_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            //GridHeaderItem itemH = null;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet ds = new DataSet();
            if ((sender as LinkButton).Text == "0")
            {
                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDashboardCoupon);
                return;
            }
            int varCustomer = 0;
            int varCouponID = 0;
            varCustomer = Convert.ToInt32(item["CustomerID"].Text);
            varCouponID = Convert.ToInt32(item["CouponID"].Text);
            ds = objWS_ProductionPlanning.Show_PP_Dashboard_Coupon(Session, this.Page, Convert.ToDateTime(dtpStartingDate.SelectedDate), 
                Convert.ToDateTime(dtpEndingDate.SelectedDate), varCustomer, varCouponID, 2,false, Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
            //Added by sudhir 
            grdDashboardCouponDetail.MasterTableView.Columns[1].Visible = true;
            grdDashboardCouponDetail.MasterTableView.Columns[2].Visible = true;
            grdDashboardCouponDetail.MasterTableView.Columns[3].Visible = true;
            grdDashboardCouponDetail.MasterTableView.Columns[4].Visible = true;
            grdDashboardCouponDetail.MasterTableView.Columns[5].Visible = true;
            tltpQueryDetails.Height = 400;
            tltpQueryDetails.Width = 900;
            //end
            grdDashboardCouponDetail.DataSource = ds;
            //grdDashboardCoupon.VirtualItemCount = (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
            grdDashboardCouponDetail.DataBind();
            tltpQueryDetails.Show();
        }
        protected void lnkbtnCouponAvailable_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet ds = new DataSet();
            if ((sender as LinkButton).Text == "0")
            {
                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDashboardCoupon);
                return;
            }

            int varCustomer = 0;
            int varCouponID = 0;
            varCustomer = Convert.ToInt32(item["CustomerID"].Text);
            varCouponID = Convert.ToInt32(item["CouponID"].Text);

            ds = objWS_ProductionPlanning.Show_PP_Dashboard_Coupon(Session, this.Page, Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate), varCustomer, varCouponID, 3,false, Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
            //Added by sudhir 
            grdDashboardCouponDetail.MasterTableView.Columns[1].Visible = false;
            grdDashboardCouponDetail.MasterTableView.Columns[2].Visible = false;
            grdDashboardCouponDetail.MasterTableView.Columns[3].Visible = false;
            grdDashboardCouponDetail.MasterTableView.Columns[4].Visible = false;
            grdDashboardCouponDetail.MasterTableView.Columns[5].Visible = false;
            tltpQueryDetails.Height = 400;
            tltpQueryDetails.Width = 400;
            //end
            grdDashboardCouponDetail.DataSource = ds;
            grdDashboardCoupon.VirtualItemCount = (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
            grdDashboardCouponDetail.DataBind();
            tltpQueryDetails.Show();
        }

        protected void lnkbtnViewedit_Click(object sender, EventArgs e)
        {
            LinkButton lnkbtnViewedit = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)lnkbtnViewedit.NamingContainer;
            int varCouponID = 0;
            varCouponID = Convert.ToInt32(item["CouponID"].Text);

          

            int varCustomerID = 0;
            varCustomerID = Convert.ToInt32(item["CustomerID"].Text);

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobEntry_DetailWindow('" + varCouponID + "','" + varCustomerID + "')", true);
        }
        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
        }
        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }


        protected void grdDashboardCoupon_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {

            grdDashboardCoupon.Rebind();
            ViewState["Set_Edit_Delete_Column"] = true;
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            //(Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].C
           // (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            //(Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            //(Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            //(Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
           
            dt = (Session["PP_TJobsEntry_Detail_DataSet"] as DataSet).Tables[0].Copy();
            dt.Columns.RemoveAt(0);
            dt.Columns.RemoveAt(0);
            dt.Columns.RemoveAt(0);
            dt.Columns.RemoveAt(0);
            string FileName = "CouponDashboard";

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

        protected void grdDashboardCoupon_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["pp_Dashboard_Coupon_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDashboardCoupon);
                   
                }
                
            }
            //End
        }

        protected void grdDashboardCouponDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by rupesh on 06-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((Session["pp_Dashboard_Coupon_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDashboardCoupon);

                }

            }
            //End

        }

        protected void imgbtnCustomerCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnit.Value == "" ? "0" : hdfOrganizationUnit.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);
                ViewState["ImageButtonClicked"] = false;
                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomerDescription.Text = My_DataRow["Description"].ToString();

                if (hdfCustomerID.Value == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_InvoiceAnalysis);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent_Grid.Length == 1)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                        }

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {

                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnit);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOrganizationUnit.Value != "")
                                            {
                                            }
                                            else
                                            {
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_20, varSearchComponent.Length);

                                            ViewState["CustomerID"] = hdfCustomerID.Value;
                                            ViewState["CustomerCode"] = txtCustomerCode.Text;
                                            ViewState["Customer"] = txtCustomerDescription.Text;
                                            if (hdfCustomerID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {
                                               
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                                            }
                                        }
                                    }
                                    break;
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }

        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfOrganizationUnit.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Description"].ToString() != "")
            {

            }
            else
            {
            }
        }

        protected void imgbtnOrganizationUnit_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        
    }
}
