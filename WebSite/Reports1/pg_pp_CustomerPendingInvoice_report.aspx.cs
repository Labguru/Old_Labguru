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

namespace DentaSoft.Reports
{
    public partial class pg_pp_CustomerPendingInvoice_report : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        #endregion       
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                try
                {
                    Fill_Combo();
                    Set_Duration_Information(true);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                    0, objLogin_Information.LoginUserID, false, true);

                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                    {
                        cmbOrganizationUnit.Enabled = true;
                    }
                    else
                    {
                        cmbOrganizationUnit.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                        cmbOrganizationUnit.Enabled = false;
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdFinanceReport);
                    ViewState["FinanceTransactionReport"] = SQL_MyDataSet_Detail_Information;
                    grdFinanceReport.DataSource = SQL_MyDataSet_Detail_Information.Copy();
                    grdFinanceReport.DataBind();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }

            }
        }

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerStatement, objLogin_Information.LoginLanguageID, true);

        }
        #endregion         

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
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

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {

                        }
                    }
                    break;
            }
        }

        protected void grdFinanceReport_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdFinanceReport.DataSource = (ViewState["FinanceTransactionReport"] as DataSet).Tables[0];
            }
        }

        protected void optDurationOption_CheckedChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }
        protected void optCustomRange_CheckedChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }
        protected void cmbDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }

        #region Set_Duration_Information

        public void Set_Duration_Information(bool varSetOptionButtonValue)
        {
            if (varSetOptionButtonValue == true)
            {
                optDuration.Checked = true;
                cmbDuration.Enabled = true;
                cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));

                optCustomRange.Checked = false;
                dtpStartingDate.SelectedDate = null;
                dtpEndingDate.SelectedDate = null;
                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;
            }
            if (optDuration.Checked == true)
            {
                cmbDuration.Enabled = true;

                if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));
                }

                DateTime varStartDate, varEndDate;
                BL_Common.Form_Common_Method.Get_StartAndEndDate(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
                dtpStartingDate.SelectedDate = varStartDate;
                dtpEndingDate.SelectedDate = varEndDate;
                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;
                if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    dtpStartingDate.SelectedDate = null;
                    dtpEndingDate.SelectedDate = null;
                }
            }
            if (optCustomRange.Checked == true)
            {
                dtpStartingDate.Enabled = true;
                dtpEndingDate.Enabled = true;
                cmbDuration.Enabled = false;
                cmbDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }

        #endregion

        #region Get Detail
        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                ds = objWS_ProductionPlanning.PM_RM_Pending_Invoice(Convert.ToInt32(cmbOrganizationUnit.SelectedValue),
                        Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate), 1);

                if (ds.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Record Found !!!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
                grdFinanceReport.DataSource = ds;
                grdFinanceReport.VirtualItemCount = ds.Tables[0].Rows.Count;
                grdFinanceReport.CurrentPageIndex = 0;
                grdFinanceReport.Rebind();
                ViewState["FinanceTransactionReport"] = ds;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }
        #endregion

        #region Clear_Page_Control
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDuration);
            }
        }

       

         
        private void Clear_Page_Control()
        {
            try
            {
                grdFinanceReport.DataSource = null;
                grdFinanceReport.DataBind();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdFinanceReport);
                ViewState["FinanceTransactionReport"] = SQL_MyDataSet_Detail_Information;
                grdFinanceReport.DataSource = SQL_MyDataSet_Detail_Information.Copy();
                grdFinanceReport.DataBind();
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    cmbOrganizationUnit.Enabled = true;
                }
                else
                {
                    cmbOrganizationUnit.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                    cmbOrganizationUnit.Enabled = false;
                }

                Set_Duration_Information(true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion         

        protected void grdFinanceReport_PreRender(object source, EventArgs e)
        {

        }

        protected void grdFinanceReport_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdFinanceReport.Rebind();
        }
         

        protected void lnkbtnBalanceAmount_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet ds = new DataSet();         

            int varSSCID = 0;
            string varInvoiceNo = "";
            varSSCID = Convert.ToInt32(item["RefDocSSCID"].Text);
            varInvoiceNo = Convert.ToString(item["InvoiceNo"].Text);


            ds = objWS_ProductionPlanning.PP_Check_Invoice_Reference(0, varSSCID, varInvoiceNo);

            grdBalanceAmount.DataSource = ds;
            grdBalanceAmount.DataBind();
            tltpBalanceAmount.Show();
        }


    }
}