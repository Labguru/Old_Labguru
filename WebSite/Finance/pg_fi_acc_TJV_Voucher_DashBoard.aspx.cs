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

namespace DentaSoft.Finance
{
    public partial class pg_fi_acc_TJV_Voucher_DashBoard : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_Finance objWS_Finance;
        #endregion       
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                try
                {

                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJV_Voucher_DashBoard, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PENDING_CREDIT_NOTE_FOR_APPROVAL"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["DepartmentDetail_Edit_Row"] = true;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                        txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                        hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                        txtOrganizationUnitCode.ReadOnly = true;
                        imgbtnOrganizationUnit.Enabled = false;
                    }
                    else
                    {
                        txtOrganizationUnitCode.ReadOnly = false;
                        imgbtnOrganizationUnit.Enabled = true;
                    }
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SituationID.Two);
                    cmbMonth.SelectedValue = System.DateTime.Now.Month.ToString();
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");



                    //SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdFinanceReport);
                    //ViewState["FinanceTransactionReport"] = SQL_MyDataSet_Detail_Information;
                    //grdFinanceReport.DataSource = SQL_MyDataSet_Detail_Information.Copy();
                    //grdFinanceReport.DataBind();
                    btnGetDetail_Click(null, null);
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



        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }
        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            ViewState["ImageButtonClicked"] = false;
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }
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
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            //varControlArrayList.Add(hdfOUCalendarStartingDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;
                            }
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

        #region Get Detail
        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                if (hdfOrganizationUnitID.Value != "")
                {
                    objWS_Finance = new WS_DentaSoft.WS_Finance();
                    DataSet ds = new DataSet();
                    int varMonth = Convert.ToInt32(cmbMonth.SelectedItem.Value);
                    int varSelectedYear = Convert.ToInt32((cmbMonth.Items[varMonth].FindControl("lblYear") as Label).Text);
                    ds = objWS_Finance.JV_Voucher_DashBoard(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            Convert.ToInt32(varMonth), Convert.ToInt32(varSelectedYear));
                    ViewState["DepartmentDetail_Edit_Row"] = true;
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert("No Record Found !!!");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                    grdFinanceReport.DataSource = ds;
                    grdFinanceReport.VirtualItemCount = ds.Tables[0].Rows.Count;
                    grdFinanceReport.CurrentPageIndex = 0;
                    ViewState["FinanceTransactionReport"] = ds;
                    grdFinanceReport.Rebind();
                }
                else
                {
                    ajxmngr.Alert("Please Provide Organization Unit");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
        private void Clear_Page_Control()
        {
            try
            {
                grdFinanceReport.DataSource = null;
                grdFinanceReport.DataBind();
                cmbMonth.SelectedValue = "0";
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdFinanceReport);
                ViewState["FinanceTransactionReport"] = SQL_MyDataSet_Detail_Information;
                grdFinanceReport.DataSource = SQL_MyDataSet_Detail_Information.Copy();
                grdFinanceReport.DataBind();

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
            if (Convert.ToBoolean(ViewState["DepartmentDetail_Edit_Row"]) == true)
            {

                for (int i = 0; i < grdFinanceReport.Items.Count; i++)
                {
                    grdFinanceReport.Items[i].Edit = true;
                }
                grdFinanceReport.Rebind();

                ViewState["DepartmentDetail_Edit_Row"] = false;
            }
        }

        protected void grdFinanceReport_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdFinanceReport.Rebind();
        }

        protected void grdFinanceReport_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdFinanceReport, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdFinanceReport, e, BL_Common.Common.Enum_SoftwareComponent.Finance);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                if ((item["IsReverse"].Controls[0] as RadNumericTextBox).Text == "0")
                {
                    (item["Reverse"].FindControl("lnkbtnReverce") as LinkButton).Enabled = false;
                    (item["ReverseAmount"].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item["Reverse"].FindControl("lnkbtnReverce") as LinkButton).Attributes.Remove("OnClick");
                }
                else
                {
                    (item["Reverse"].FindControl("lnkbtnReverce") as LinkButton).Enabled = true;
                    (item["ReverseAmount"].Controls[0] as RadNumericTextBox).ReadOnly = false;
                }
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if ((ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Contains("edit"))
            {
                (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Remove("edit");
                (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Remove("delete");
                (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Remove("NumberingsystemDetailID");
                (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Remove("PayableledgerID");
                (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Remove("CurrencyID");
                (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Remove("AccrualAmount");
                (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Remove("BalanceAmount");
                (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Columns.Remove("IsReverse");
            }
            dt = (ViewState["FinanceTransactionReport"] as DataSet).Tables[0].Copy();

            string FileName = "DashBoard";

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

        protected void lnkbtnReverce_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            LinkButton imgbtnApproved = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnApproved.NamingContainer;

            int varReferenceID, varOrganizationUnitID, varNumberingsystemDetailID;
            varReferenceID = objLogin_Information.LoginReferenceID;
            varOrganizationUnitID = objLogin_Information.LoginOrganizationUnitID;
            varNumberingsystemDetailID = Convert.ToInt32((item["NumberingsystemDetailID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["NumberingsystemDetailID"].Controls[0] as RadNumericTextBox).Text);
            decimal varReverseAmount = Convert.ToInt32((item["ReverseAmount"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["ReverseAmount"].Controls[0] as RadNumericTextBox).Text);
            int varCurrencyID = Convert.ToInt32((item["CurrencyID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["CurrencyID"].Controls[0] as RadNumericTextBox).Text);
            int varPayableledgerID = Convert.ToInt32((item["PayableledgerID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["PayableledgerID"].Controls[0] as RadNumericTextBox).Text);
            int varExpenseledgerID = Convert.ToInt32((item["ExpenseledgerID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["ExpenseledgerID"].Controls[0] as RadNumericTextBox).Text);
            decimal varExchangeRate = Convert.ToInt32((item["ExchangeRate"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["ExchangeRate"].Controls[0] as RadNumericTextBox).Text);
            decimal varAmount = Convert.ToInt32((item["Amount"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["Amount"].Controls[0] as RadNumericTextBox).Text);
            DateTime varReverseDate = Convert.ToDateTime((item["ReverseDate"].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : (item["ReverseDate"].Controls[0] as RadDatePicker).SelectedDate);

            //int varCreditDebitID = Convert.ToInt32((item["CreditDebitID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["CreditDebitID"].Controls[0] as RadNumericTextBox).Text);
            if (varReverseAmount <= 0)
            {
                ajxmngr.Alert("Please Provide Reverse Amount");               
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdFinanceReport, item.ItemIndex, "ReverseAmount", true);
                return;
            }
            if (varReverseDate == objLogin_Information.NullDate)
            {
                ajxmngr.Alert("Please Provide Reverse Date");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdFinanceReport, item.ItemIndex, "ReverseDate", true);
                return;
            }
            if (varReverseAmount > varAmount)
            {
                ajxmngr.Alert("Reverse Amount can not be grater then Amount");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdFinanceReport);
                return;
            }
            try
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = objWS_Finance.FI_ACC_TJvprovision_Search_Detail_Information(Session, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, 0, 0, 0, false,0);
                //int aa, cc;
                //if (varCreditDebitID == 1)
                //{
                //    aa = 2;
                //}
                //else
                //{
                //    aa = 1;
                //}
                ViewState["DepartmentDetail_Edit_Row"] = true;
                for (int i = 0; i < 2; i++)
                {
                    DataRow dr = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    dr["Edit"] = false;
                    dr["Delete"] = false;
                    dr["JVProvisionDetailID"] = 0;
                    dr["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    if (i == 0)
                    {
                        dr["GeneralLedgerAccountID"] = varPayableledgerID;
                        dr["DebitCreditID"] = Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Debit);
                    }
                    else
                    {
                        dr["GeneralLedgerAccountID"] = varExpenseledgerID;
                        dr["DebitCreditID"] = Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit);
                    }
                    dr["Amount"] = varReverseAmount;
                    dr["CurrencyID"] = varCurrencyID;
                    dr["ExchangeRate"] = varExchangeRate;
                    dr["Remark"] = "";
                    dr["ReferenceNo"] = "";
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(dr);
                }
                ViewState["FI_ACC_TVoucher_Dashboard_Detail"] = SQL_MyDataSet_Detail_Information;

                string varJournalVoucherNo;
                int varJVProvisionIDOut;
                int varJournalvoucherReferenceID;
                int varError_Number = 0;
                DateTime vardateforpassing=objLogin_Information.NullDate;
                varError_Number = objWS_Finance.FI_ACC_TJvprovision_Insert(Session, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision, Convert.ToByte(objLogin_Information.LoginRoleTypeID), varOrganizationUnitID, varReferenceID, Convert.ToByte(objLogin_Information.LoginLanguageID), Convert.ToInt16((BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)), varNumberingsystemDetailID,
                                  "", Convert.ToDateTime(varReverseDate), "", Convert.ToDateTime(objLogin_Information.ServerDate), "",
                                  objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)true, (ViewState["FI_ACC_TVoucher_Dashboard_Detail"] as DataSet), objLogin_Information.NullDate, false,"", false,out varJournalVoucherNo, out varJVProvisionIDOut, out varJournalvoucherReferenceID,
                                            ((Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision)] as DataSet).Copy())
                                               );
                if (varError_Number == 0)
                {
                    ajxmngr.Alert("Record Reverse Successfully.");
                    btnGetDetail_Click(null, null);
                    (item["Reverse"].FindControl("lnkbtnReverce") as LinkButton).Enabled = false;
                }

            }
            catch (Exception es)
            {
                ajxmngr.Alert(es.Message);
            }

        }

        protected void grdFinanceReport_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["PENDING_CREDIT_NOTE_FOR_APPROVAL"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdFinanceReport);

                }

            }
        }
    }
}