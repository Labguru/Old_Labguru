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

namespace DentaSoft.Dashboard
{
    public partial class pg_pp_JobDeliveryDashboard : System.Web.UI.Page
    {
        #region Varibles_Declaration

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_JobDeliveryDashboard, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Dashboard_duedate_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    int varSelectedOUCount = 0;
                    string varSelectedOU = "";
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, true, false);
                    cmbOU.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        cmbOU.Enabled = false;
                        (cmbOU.Items[cmbOU.SelectedIndex].FindControl("chkOU") as CheckBox).Checked = true;
                    }
                    else
                    {
                        if (cmbOU.Items.Count > 1)
                        {
                            for (int i = 0; i < cmbOU.Items.Count; i++)
                            {
                                (cmbOU.Items[i].FindControl("chkOU") as CheckBox).Checked = true;
                                varSelectedOU = varSelectedOU + "," + (cmbOU.Items[i].FindControl("lblCode") as Label).Text;
                                varSelectedOUCount++;
                            }
                        }
                    }

                    if (cmbOU.Items.Count == 2)
                    {
                        //cmbOU.Enabled = false;
                        (cmbOU.Items[1].FindControl("chkOU") as CheckBox).Checked = true;
                    }

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomer, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginOrganizationUnitID, (varSelectedOU == "" ? "" : varSelectedOU.Substring(1)), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, objLogin_Information.LoginUserID, 0, 0, 5);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefCustomer, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Bothcode, objLogin_Information.LoginOrganizationUnitID, "", 0, objLogin_Information.LoginUserID, 0, 0, 4);
                    Set_Operation_Button();
                    dtpStartingDate.SelectedDate = objLogin_Information.ServerDate.AddDays(-60);
                    dtpEndingDate.SelectedDate = objLogin_Information.ServerDate;
                    RefreshGrid();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                    
                       if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmRescheduledCasesDashboard);

                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmRescheduledCasesDashboard, 3156, 4, "", "labguru", "Common_I18N_New", 0);

                }
                catch
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }

            }

        }
        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Dashboard_duedate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Dashboard_duedate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion


        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        private void Clear_Page_Control()
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                cmbCustomer.SelectedValue = "0";
                cmbCustomer.Text = "";
                cmbRefCustomer.SelectedValue = "0";
                cmbRefCustomer.Text = "";
                cmbOffice.SelectedValue = "0";
                cmbOffice.Text = "";
                CmbDoctor.SelectedValue = "0";
                CmbDoctor.Text = "";
                txtImpNo.Text = "";
                dtpStartingDate.SelectedDate = null;
                dtpEndingDate.SelectedDate = null;
                dtpStartingDate.SelectedDate = objLogin_Information.ServerDate.AddDays(-60);
                dtpEndingDate.SelectedDate = objLogin_Information.ServerDate;
                lblRecordCount.Text = "No of Record(s) : " + 0;
                if (ViewState["JDCasesDetails"] != null)
                {
                    (ViewState["JDCasesDetails"] as DataTable).Rows.Clear();
                    grdJDCasesDetails.DataSource = (ViewState["JDCasesDetails"] as DataTable).Rows;
                    grdJDCasesDetails.DataBind();
                }

                ViewState["Set_Edit_Delete_Column"] = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomer);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        private void RefreshGrid()
        {

            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataTable MyDataset = new DataTable();

            string varSelectedOU = "";
            int varSelectedOUCount = 0;

            for (int i = 0; i < cmbOU.Items.Count; i++)
            {
                if ((cmbOU.Items[i].FindControl("chkOU") as CheckBox).Checked == true)
                {
                    varSelectedOU = varSelectedOU + "," + (cmbOU.Items[i].FindControl("lblCode") as Label).Text;
                    varSelectedOUCount++;
                }
            }

            if (varSelectedOU == "")
            {
                ajxmngr.Alert("Please Select OU");
                return;
            }

            MyDataset = objWS_ProductionPlanning.PP_JobDelivery_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RescheduledCases_Dashboard, objLogin_Information.NatureOfBusinessID,
            Convert.ToInt32(cmbCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomer.SelectedValue),
            Convert.ToInt32(cmbOffice.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOffice.SelectedValue), 0, 0, 0,
            objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, true,
            Convert.ToInt32(cmbRefCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefCustomer.SelectedValue),
            txtImpNo.Text.Trim(),
            Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
            Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
            Convert.ToInt32(CmbDoctor.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : CmbDoctor.SelectedValue),
            objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, varSelectedOU,
            Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));
            ViewState["JDCasesDetails"] = MyDataset;
            ViewState["DueDate_Edit_Row_Warehouse"] = true;
            lblRecordCount.Visible = true;
            lblRecordCount.Text = "No of Record(s) : " + MyDataset.Rows.Count;
            grdJDCasesDetails.DataSource = MyDataset;
            grdJDCasesDetails.DataBind();

            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void cmbOffice_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            CmbDoctor.SelectedValue = "0";
            CmbDoctor.Text = "";
            CmbDoctor.Items.Clear();
            if (ViewState["JDCasesDetails"] != null && (ViewState["JDCasesDetails"] as DataTable).Rows.Count != 0)
            {
                (ViewState["JDCasesDetails"] as DataTable).Rows.Clear();
                grdJDCasesDetails.DataSource = (ViewState["JDCasesDetails"] as DataTable).Rows;
                grdJDCasesDetails.DataBind();
            }

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            if (cmbCustomer.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, CmbDoctor, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, objLogin_Information.LoginOrganizationUnitID, "", 0,objLogin_Information.LoginUserID, cmbCustomer.SelectedValue, cmbOffice.SelectedValue, 3);
            }
            else
            {
                ajxmngr.Alert("Please Select Customer.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomer);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshGrid();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
            }
        }

        protected void grdJDCasesDetails_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["DueDate_Edit_Row_Warehouse"] == true)
            {
                for (int i = 0; i < grdJDCasesDetails.Items.Count; i++)
                {
                    grdJDCasesDetails.Items[i].Edit = true;
                }
                grdJDCasesDetails.Rebind();
            }
            ViewState["DueDate_Edit_Row_Warehouse"] = false;
        }
        protected void grdJDCasesDetails_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdJDCasesDetails.DataSource = (ViewState["JDCasesDetails"] as DataTable);
            }
        }

        protected void grdJDCasesDetails_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdJDCasesDetails.Rebind();
        }

        protected void grdJDCasesDetails_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdJDCasesDetails, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

            }

        }

        protected void JDCasesDetails_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
            }
        }
        protected void JDCasesDetails_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DueDate_Edit_Row_Warehouse"]) == true)
            {
                RadGrid JDCasesDetails = (RadGrid)grdJDCasesDetails.Items[0].FindControl("JDCasesDetails");
                for (int i = 0; i < JDCasesDetails.Items.Count; i++)
                {
                    if (i < JDCasesDetails.Items.Count)
                    {
                        JDCasesDetails.Items[i].Edit = true;
                    }
                }
                JDCasesDetails.Rebind();
                ViewState["DueDate_Edit_Row_Warehouse"] = false;
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            dt = (ViewState["JDCasesDetails"] as DataTable).Copy();
            string FileName = "Due Date Analysis Dashboard";

            dt.Columns.Remove("CustomerID");
            //dt.Columns.Remove("ReferenceID");
            //dt.Columns.Remove("OldExpectedDeliveryDate");
            //dt.Columns.Remove("NewExpectedDeliveryDate");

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

            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void cmbCustomer_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            cmbOffice.SelectedValue = "0";
            cmbOffice.Text = "";
            cmbOffice.Items.Clear();

            //if (ViewState["JDCasesDetails"] != null && (ViewState["JDCasesDetails"] as DataTable).Rows.Count != 0)
            //{
            //    (ViewState["JDCasesDetails"] as DataTable).Rows.Clear();
            //    grdJDCasesDetails.DataSource = (ViewState["JDCasesDetails"] as DataTable).Rows;
            //    grdJDCasesDetails.DataBind();
            //}

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOffice, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Boundcode, objLogin_Information.LoginOrganizationUnitID, "", 0, objLogin_Information.LoginUserID, cmbCustomer.SelectedValue, 0, 2);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            RefreshGrid();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void lnkbtnDay1_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataTable MyDataset = new DataTable();
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            if ((sender as LinkButton).Text == "0")
            {
                ajxmngr.Alert("Nothing to display");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCaseDetails);
                return;

            }

            int varCustomerID = 0;
            string Days = string.Empty;
            byte NoofDueDays = 0;
            Days = Convert.ToString((sender as LinkButton).Text);
            NoofDueDays = Convert.ToByte((sender as LinkButton).ID.Substring(4));
            varCustomerID = Convert.ToInt32((ViewState["JDCasesDetails"] as DataTable).Rows[item.ItemIndex]["CustomerID"]);

            string varSelectedOU = "";
            int varSelectedOUCount = 0;

            for (int i = 0; i < cmbOU.Items.Count; i++)
            {
                if ((cmbOU.Items[i].FindControl("chkOU") as CheckBox).Checked == true)
                {
                    varSelectedOU = varSelectedOU + "," + (cmbOU.Items[i].FindControl("lblCode") as Label).Text;
                    varSelectedOUCount++;
                }

            }
            MyDataset = objWS_ProductionPlanning.PP_JobDelivery_Dashboard((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RescheduledCases_Dashboard, objLogin_Information.NatureOfBusinessID,
                varCustomerID,
                Convert.ToInt32(cmbOffice.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOffice.SelectedValue), 0,
                NoofDueDays, 1,
                objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, true,
                Convert.ToInt32(cmbRefCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefCustomer.SelectedValue),
                txtImpNo.Text.Trim(),
                Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
                Convert.ToInt32(CmbDoctor.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : CmbDoctor.SelectedValue),
                objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false, varSelectedOU,
                Convert.ToInt32(cmbDigitalOrImportant.SelectedValue == "" ? "0" : cmbDigitalOrImportant.SelectedValue));

            int ResultCount = MyDataset.DefaultView.ToTable(true, "Case No").Rows.Count;

            grdCaseDetails.DataSource = MyDataset;
            grdCaseDetails.DataBind();
            lblCount.Text = ResultCount.ToString();
            tltpCaseDetails.Show();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }
        protected void cmbOU_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbOffice.SelectedValue = "";
            cmbCustomer.SelectedValue = "";
            cmbCustomer.Text = "";

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomer, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(cmbOU.SelectedValue == "" ? "" : cmbOU.SelectedValue), "", 0, objLogin_Information.LoginUserID, 0, 0, 1);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Radiocheck", "Radiocheck();", true);
        }
        protected void cmbDigitalOrImportant_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            RefreshGrid();
        }
    }
}
