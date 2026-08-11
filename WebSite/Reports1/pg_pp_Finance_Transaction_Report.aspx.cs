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
using ClosedXML.Excel;

namespace DentaSoft.Reports
{
    public partial class pg_pp_Finance_Transaction_Report : System.Web.UI.Page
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
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Fill_Combo();
                    Set_Duration_Information(true);
                    cmbType_SelectedIndexChanged(null, null);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                   
                    ViewState["TypeID"] = Convert.ToInt16(Request.QueryString["ReportTypeID"]);
                    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                    //   (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                    //   0, objLogin_Information.LoginUserID, false, true);
                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                        0, objLogin_Information.LoginUserID, false, true);
                    }
                    else
                    {
                        cmbOrganizationUnit.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                        cmbOrganizationUnit.Visible = false;
                    }
                    if (Convert.ToInt32(ViewState["TypeID"]) == 1)
                    {
                        lblScreenInformation.Text = "REGISTER - " + "PURCHASE";
                    }
                    else if (Convert.ToInt32(ViewState["TypeID"]) == 2)
                    {
                        lblScreenInformation.Text = "REGISTER - " + "SALES";
                    }
                    else if (Convert.ToInt32(ViewState["TypeID"]) == 3)
                    {
                        lblScreenInformation.Text = "REGISTER - " + "DEBIT NOTE";
                    }
                    else if (Convert.ToInt32(ViewState["TypeID"]) == 4)
                    {
                        lblScreenInformation.Text = "REGISTER - " + "CREDIT NOTE";
                    }
                    else if (Convert.ToInt32(ViewState["TypeID"]) == 5)
                    {
                        lblScreenInformation.Text = "REGISTER - " + "VOUCHER";
                    }
                    else if (Convert.ToInt32(ViewState["TypeID"]) == 6)
                    {
                        lblScreenInformation.Text = "HSN - " + "PURCHASE";
                    }
                    else if (Convert.ToInt32(ViewState["TypeID"]) == 7)
                    {
                        lblScreenInformation.Text = "HSN - " + "SALES";
                    }
                    else if (Convert.ToInt32(ViewState["TypeID"]) == 8)
                    {
                        lblScreenInformation.Text = "HSN - " + "DEBIT NOTE";
                    }
                    else if (Convert.ToInt32(ViewState["TypeID"]) == 9)
                    {
                        lblScreenInformation.Text = "HSN - " + "CREDIT NOTE";
                    }
                    else if (Convert.ToInt32(ViewState["TypeID"]) == 10)
                    {
                        lblScreenInformation.Text = "HSN - " + "VOUCHER";
                    }
                    else if (Convert.ToInt32(ViewState["TypeID"]) == 13)
                    {
                        lblScreenInformation.Text = "REGISTER - " + "OTHER";
                    }
                    else if (Convert.ToInt32(ViewState["TypeID"]) == 12)
                    {
                        lblScreenInformation.Text = "HSN - " + "OTHER";
                    }
                    //Below code has been added by rupesh on 09-07-2019 to restrict Export to Excel based on User access..
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    if (Convert.ToInt32(ViewState["TypeID"]) == 1 || Convert.ToInt32(ViewState["TypeID"]) == 6)
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Register_Purchase, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                        ViewState["pg_pp_Finance_Transaction_Report_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    }
                    else if (Convert.ToInt32(ViewState["TypeID"]) == 2 || Convert.ToInt32(ViewState["TypeID"]) == 7)
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Register_Sales, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                        ViewState["pg_pp_Finance_Transaction_Report_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    }
                    else if (Convert.ToInt32(ViewState["TypeID"]) == 3 || Convert.ToInt32(ViewState["TypeID"]) == 8)
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Register_DebitNote, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                        ViewState["pg_pp_Finance_Transaction_Report_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    }
                    else if (Convert.ToInt32(ViewState["TypeID"]) == 4 || Convert.ToInt32(ViewState["TypeID"]) == 9)
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Register_CreditNote, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                        ViewState["pg_pp_Finance_Transaction_Report_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    }
                    else if (Convert.ToInt32(ViewState["TypeID"]) == 5 || Convert.ToInt32(ViewState["TypeID"]) == 10)
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Register_Voucher, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                        ViewState["pg_pp_Finance_Transaction_Report_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    }
                    else if (Convert.ToInt32(ViewState["TypeID"]) == 13 || Convert.ToInt32(ViewState["TypeID"]) == 12 )
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Register_Other, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                        ViewState["pg_pp_Finance_Transaction_Report_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    }
                    if (Convert.ToBoolean((ViewState["pg_pp_Finance_Transaction_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        chkExport.Visible = false;
                    }
                    else
                    {
                        chkExport.Visible = true;
                    }
                    //end
                    setBankCashSearch();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceiptMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
                    if (Convert.ToInt32(ViewState["TypeID"]) != 0)
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTransactionType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Finance_Report, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(Request.QueryString["ReportTypeID"]), true);
                        a.Style.Add("display", "none");
                        b.Style.Add("display", "none");
                        if (cmbTransactionType.Items.Count == 2)
                        {
                            cmbTransactionType.SelectedIndex = 1;
                        }
                    }
                    else
                    {
                        cmbType_SelectedIndexChanged(null, null);
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTransactionType);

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
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment), objLogin_Information.LoginLanguageID, true);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceiptRoute, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
        }

        #endregion
        private void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnDeliveryBoyEMP.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgSupplierCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, hlnkHelp);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmplyeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployee);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfEmplyeeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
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

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);

                                            if (hdfCustomerID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSupplierCode.ID)
                                        {
                                            varControlArrayList.Add(hdfsupplierID);
                                            varControlArrayList.Add(txtSupplierCode);
                                            varControlArrayList.Add(txtSupplierDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                            if (hdfsupplierID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDuration);
                                            }
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails:
                                    {
                                        if (varSearchComponent[2].ToString() == txtBankCashCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfBankID);
                                            varControlArrayList.Add(txtBankCashCode);
                                            varControlArrayList.Add(txtBankCashDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfBankID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail:
                                    {
                                        if (varSearchComponent[2].ToString() == txtBankCashCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCashID);
                                            varControlArrayList.Add(txtBankCashCode);
                                            varControlArrayList.Add(txtBankCashDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCashID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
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

        protected void btnPdf_Click(object sender, EventArgs e)
        {
            grdFinanceReport.ExportSettings.ExportOnlyData = true;
            grdFinanceReport.ExportSettings.IgnorePaging = true;
            grdFinanceReport.ExportSettings.OpenInNewWindow = true;
            grdFinanceReport.DataSource = (Session["FinanceTransactionReport"] as DataTable);
            grdFinanceReport.DataBind();
            grdFinanceReport.MasterTableView.ExportToPdf();
        }

        protected void grdFinanceReport_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdFinanceReport.DataSource = (Session["FinanceTransactionReport"] as DataSet).Tables[0];
            }
        }

        protected void btnPdf1_Click(object sender, EventArgs e)
        {
            grdFinanceReport.ExportSettings.ExportOnlyData = true;
            grdFinanceReport.ExportSettings.IgnorePaging = true;
            grdFinanceReport.ExportSettings.OpenInNewWindow = true;
            grdFinanceReport.DataSource = (Session["FinanceTransactionReport"] as DataTable);
            grdFinanceReport.DataBind();
            grdFinanceReport.MasterTableView.ExportToPdf();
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

            if (cmbTransactionType.SelectedValue == "0")
            {
                ajxmngr.Alert("Please select Report Type.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTransactionType);
                return;
            }

            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                ds = objWS_ProductionPlanning.PP_Finance_Transaction_Report(objLogin_Information.LoginCompanyID, Convert.ToInt32(cmbOrganizationUnit.SelectedValue),
                        objLogin_Information.LoginReferenceID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, Convert.ToInt32(ViewState["TypeID"]), Convert.ToInt32(cmbTransactionType.SelectedValue),
                        Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate), Convert.ToInt32(hdfEmplyeeID.Value == "" ? "0" : hdfEmplyeeID.Value),
                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                        Convert.ToInt32(hdfsupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfsupplierID.Value),
                        Convert.ToInt32(cmbStatus.SelectedValue == "0" ? "0" : cmbStatus.SelectedValue),
                        Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue),
                        Convert.ToByte(cmbReceiptMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptMode.SelectedValue),
                        Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                        Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value), 0, 0, chkIncludeShippingGST.Checked);
                //if (ds == null || ds.Tables.Count == 0)
                //{
                //    ajxmngr.Alert("No Record Found !!!");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                //    return;
                //}
                Session["FinanceTransactionReport"] = ds;
                if (chkExport.Checked == true || ds.Tables[0].Rows.Count >= new BL_Common.Form_Common_Method().MaxRowCount(0))
                {
                    export();
                }
                if (ds.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Record Found !!!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    //return;
                }
                grdFinanceReport.DataSource = ds;
                grdFinanceReport.VirtualItemCount = ds.Tables[0].Rows.Count;
                grdFinanceReport.CurrentPageIndex = 0;
                grdFinanceReport.Rebind();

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

        private void Clear_Page_Control()
        {
            try
            {
                cmbTransactionType.SelectedValue = "2";
                hdfEmplyeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                hdfsupplierID.Value = "";
                txtSupplierCode.Text = "";
                txtSupplierDescription.Text = "";
                grdFinanceReport.DataSource = null;
                grdFinanceReport.DataBind();
                cmbReceiptRoute.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbReceiptMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtBankCashCode.Text = "";
                hdfCashID.Value = "";
                hdfBankID.Value = "";
                txtBankCashDescription.Text = "";
                chkExport.Checked = false;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                    0, objLogin_Information.LoginUserID, false, true);
                }
                else
                {
                    cmbOrganizationUnit.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();
                    cmbOrganizationUnit.Visible = false;
                }

                Set_Duration_Information(true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTransactionType);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;
            hdfEmplyeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();

            if (hdfEmplyeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }
        protected void imgbtnDeliveryBoyEMP_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }

        protected void grdFinanceReport_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {
            if (
            e.Column.UniqueName == "Rate" ||
            e.Column.UniqueName == "Amount" ||
            e.Column.UniqueName == "Consumable Unit Rate" ||
            e.Column.UniqueName == "Consumable Unit Amount" ||
            e.Column.UniqueName == "Amount INR" ||
            e.Column.UniqueName == "Exchange Rate" ||
            e.Column.UniqueName == "TCDAmount" ||
            e.Column.UniqueName == "Invoice TCD Amount" ||
            e.Column.UniqueName == "External TCD Amount" ||
            e.Column.UniqueName == "Consumable Unit Rate" ||
            e.Column.UniqueName == "Consumable Unit Invoice TCD Amount" ||
            e.Column.UniqueName == "Consumable Unit External TCD Amount" ||
            e.Column.UniqueName == "Consumable Unit Amount (INR)" ||
            e.Column.UniqueName == "TCD" ||
            e.Column.UniqueName == "Amount (INR)" ||
            e.Column.UniqueName == "T % C Amount" ||
            e.Column.UniqueName == "Amount Consumed" ||
            e.Column.UniqueName == "Discount" ||
            e.Column.UniqueName == "Transfer Rate" ||
            e.Column.UniqueName == "Transfer Amount"
                )
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.DataFormatString = "{0:f2}";
            }
            if (e.Column.UniqueName == "Transaction Date" || e.Column.UniqueName == "PO Date" || e.Column.UniqueName == "Transaction date")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.DataFormatString = "{0:d}";
            }
        }

        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtSupplierCode.Text.Trim(), false, true, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            hdfsupplierID.Value = My_DataRow["ID"].ToString();
            txtSupplierCode.Text = My_DataRow["Code"].ToString();
            txtSupplierDescription.Text = My_DataRow["Description"].ToString();
        }

        protected void imgSupplierCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0);

            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDescription.Text = My_DataRow["Description"].ToString();
        }

        protected void imgCustomerCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void cmbTransactionType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (Session["FinanceTransactionReport"] != null)
            {
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                hdfsupplierID.Value = "";
                txtSupplierCode.Text = "";
                txtSupplierDescription.Text = "";
                Set_Duration_Information(true);
                (Session["FinanceTransactionReport"] as DataSet).Tables[0].Rows.Clear();
                grdFinanceReport.DataSource = null;
                //grdFinanceReport.DataSource = (Session["FinanceTransactionReport"] as DataSet).Tables[0];
                grdFinanceReport.VirtualItemCount = (Session["FinanceTransactionReport"] as DataSet).Tables[0].Rows.Count;
                grdFinanceReport.CurrentPageIndex = 0;
                grdFinanceReport.Rebind();

            }
            if (cmbType.SelectedValue == "3")
            {
                if (cmbTransactionType.SelectedValue == "10281")
                {
                    ViewState["TypeID"] = 10;
                }
                else
                {
                    ViewState["TypeID"] = 0;
                }
            }
        }

        protected void grdFinanceReport_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdFinanceReport.Rebind();
        }

        protected void cmbType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (Convert.ToByte(cmbType.SelectedValue) == 1)
            {
                foreach (RadComboBoxItem BoxItem in cmbTransactionType.Items)
                {
                    if (BoxItem.Value == "12023" || BoxItem.Value == "12025" || BoxItem.Value == "12173" || BoxItem.Value == "12022" ||                       
                        BoxItem.Value == "12031" || BoxItem.Value == "12136" || BoxItem.Value == "12079" || BoxItem.Value == "1028" ||
                        BoxItem.Value == "12114" || BoxItem.Value == "5172" || BoxItem.Value == "51721" || BoxItem.Value == "12013" ||
                        BoxItem.Value == "12014" || BoxItem.Value == "121731" || BoxItem.Value == "10281" || BoxItem.Value == "1"||
                        BoxItem.Value == "12228" || BoxItem.Value == "122281" )
                    {
                        cmbTransactionType.SelectedValue = "0";
                        BoxItem.Visible = false;
                    }
                    else

                        BoxItem.Visible = true;
                }
            }
            else if (Convert.ToByte(cmbType.SelectedValue) == 2)
            {
                foreach (RadComboBoxItem BoxItem in cmbTransactionType.Items)
                {
                    if (BoxItem.Value == "12018" || BoxItem.Value == "12002" || BoxItem.Value == "12175" || BoxItem.Value == "12015" ||
                        BoxItem.Value == "12084" || BoxItem.Value == "12003" || BoxItem.Value == "12103" || BoxItem.Value == "12102" ||
                        BoxItem.Value == "12079" || BoxItem.Value == "1028" || BoxItem.Value == "12114" || BoxItem.Value == "12009"  ||
                        BoxItem.Value == "10281" || BoxItem.Value == "1" || BoxItem.Value == "121021" || BoxItem.Value == "121031" || BoxItem.Value == "121751" || BoxItem.Value == "120091" || BoxItem.Value == "12228" || BoxItem.Value == "122281")
                    {
                        cmbTransactionType.SelectedValue = "0";
                        BoxItem.Visible = false;
                    }
                    else
                        BoxItem.Visible = true;
                }
            }
            else
            {
                foreach (RadComboBoxItem BoxItem in cmbTransactionType.Items)
                {
                    if (BoxItem.Value == "12023" || BoxItem.Value == "12025" || BoxItem.Value == "12173" ||                         
                        BoxItem.Value == "12022" || BoxItem.Value == "12031" || BoxItem.Value == "12136" ||
                        BoxItem.Value == "12018" || BoxItem.Value == "12002" || BoxItem.Value == "12175" ||
                        BoxItem.Value == "12015" || BoxItem.Value == "12084" || BoxItem.Value == "12003" ||
                        BoxItem.Value == "12103" || BoxItem.Value == "12102" || BoxItem.Value == "12009" ||
                        BoxItem.Value == "5172" || BoxItem.Value == "51721" || BoxItem.Value == "12013" ||
                        BoxItem.Value == "12014" || BoxItem.Value == "121731" || BoxItem.Value == "121021" || 
                        BoxItem.Value == "121031" || BoxItem.Value == "121751" || BoxItem.Value == "120091" || BoxItem.Value == "12228" || BoxItem.Value == "122281" )
                    {
                        cmbTransactionType.SelectedValue = "0";
                        BoxItem.Visible = false;
                    }
                    else
                        BoxItem.Visible = true;
                }
            }
        }

        protected void cmbReceiptRoute_SelectedIndexChanged(object sender, EventArgs e)
        {
            paymentMode();
            txtBankCashCode.Text = "";
            txtBankCashDescription.Text = "";
            hdfCashID.Value = "";
            hdfBankID.Value = "";
            setBankCashSearch();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptMode);
        }
        private void paymentMode()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (cmbReceiptRoute.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceiptMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbReceiptRoute.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptRoute.SelectedValue), objLogin_Information.LoginLanguageID, true);
            }
            if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                cmbReceiptMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque));
            }
            else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                cmbReceiptMode.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash));
            }
            else
            {
                //cmbPaymentMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }
        //private void setEnableReceiptRoute()
        //{
        //    if (cmbReceiptRoute.SelectedValue == "" || cmbReceiptRoute.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    {
        //        txtBankCashCode.ReadOnly = true;
        //        imgbtnBankCashCode.Enabled = false;
        //        lblBankCash.Font.Bold = false;
        //    }
        //    else
        //    {
        //        txtBankCashCode.ReadOnly = false;
        //        imgbtnBankCashCode.Enabled = true;
        //        lblBankCash.Font.Bold = true;
        //    }
        //}

        private void setBankCashSearch()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            }
            else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");

            }
            else
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode, txtBankCashCode.ID, imgbtnBankCashCode.ID, "", 0, "");
            }
        }

        protected void imgbtnBankCashCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBankCashCode_TextChanged(sender, e);
        }
        protected void txtBankCashCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (cmbReceiptRoute.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, 0, 0, txtBankCashCode.Text, false, false, Convert.ToByte(objLogin_Information.LocalCurrencyID), BL_Common.Common.Enum_SituationID.None);
                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, 0, 0, txtBankCashCode.Text, false, false, Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue), BL_Common.Common.Enum_SituationID.None);

                    hdfBankID.Value = My_DataRow["ID"].ToString();
                    txtBankCashCode.Text = My_DataRow["Code"].ToString();
                    txtBankCashDescription.Text = My_DataRow["Description"].ToString();
                    if (hdfBankID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                    }
                }
                else if (Convert.ToByte(cmbReceiptRoute.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
                {
                    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, 0, txtBankCashCode.Text.Trim(), Convert.ToByte(cmbPayCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPayCurrency.SelectedValue), BL_Common.Common.Enum_SituationID.None);
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankCashCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankCashCode.ID, out My_DataRow, 0, txtBankCashCode.Text.Trim(), Convert.ToByte(objLogin_Information.LocalCurrencyID), BL_Common.Common.Enum_SituationID.None);

                    hdfCashID.Value = My_DataRow["ID"].ToString();
                    txtBankCashCode.Text = My_DataRow["Code"].ToString();
                    txtBankCashDescription.Text = My_DataRow["Description"].ToString();
                    if (hdfCashID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankCashCode);
                    }
                }

            }
            else
            {
                ajxmngr.Alert("Please Select Receipt Route.");
                txtBankCashCode.Text = "";
                hdfCashID.Value = "";
                hdfBankID.Value = "";
                txtBankCashDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptRoute);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void grdFinanceReport_ItemCommand(object sender, GridCommandEventArgs e)
        {   //cmbTransactionType --Report Type is blank den file name will be page name
            if (cmbTransactionType.SelectedValue != "0")
            {
                grdFinanceReport.ExportSettings.FileName = cmbTransactionType.SelectedItem.Text;
            }
            else
            {
                if (Convert.ToInt32(ViewState["TypeID"]) == 0)
                {
                    grdFinanceReport.ExportSettings.FileName = "REGISTER";
                }
                else if (Convert.ToInt32(ViewState["TypeID"]) == 1)
                {
                    grdFinanceReport.ExportSettings.FileName = "REGISTER - " + "PURCHASE";
                }
                else if (Convert.ToInt32(ViewState["TypeID"]) == 2)
                {
                    grdFinanceReport.ExportSettings.FileName = "REGISTER - " + "SALES";
                }
                else if (Convert.ToInt32(ViewState["TypeID"]) == 3)
                {
                    grdFinanceReport.ExportSettings.FileName = "REGISTER - " + "DEBIT NOTE";
                }
                else if (Convert.ToInt32(ViewState["TypeID"]) == 4)
                {
                    grdFinanceReport.ExportSettings.FileName = "REGISTER - " + "CREDIT NOTE";
                }
                else if (Convert.ToInt32(ViewState["TypeID"]) == 5)
                {
                    grdFinanceReport.ExportSettings.FileName = "REGISTER - " + "VOUCHER";
                }
                else if (Convert.ToInt32(ViewState["TypeID"]) == 6)
                {
                    grdFinanceReport.ExportSettings.FileName = "HSN - " + "PURCHASE";
                }
                else if (Convert.ToInt32(ViewState["TypeID"]) == 7)
                {
                    grdFinanceReport.ExportSettings.FileName = "HSN - " + "SALES";
                }
                else if (Convert.ToInt32(ViewState["TypeID"]) == 8)
                {
                    grdFinanceReport.ExportSettings.FileName = "HSN - " + "DEBIT NOTE";
                }
                else if (Convert.ToInt32(ViewState["TypeID"]) == 9)
                {
                    grdFinanceReport.ExportSettings.FileName = "HSN - " + "CREDIT NOTE";
                }
                else if (Convert.ToInt32(ViewState["TypeID"]) == 10)
                {
                    grdFinanceReport.ExportSettings.FileName = "HSN - " + "VOUCHER";
                }
                else if (Convert.ToInt32(ViewState["TypeID"]) == 13)
                {
                    lblScreenInformation.Text = "REGISTER - " + "OTHER";
                }
                else if (Convert.ToInt32(ViewState["TypeID"]) == 12)
                {
                    lblScreenInformation.Text = "HSN - " + "OTHER";
                }
            }
        }



        //private void export()
        //{

        //    DataTable dt = new DataTable();
        //    dt = (Session["FinanceTransactionReport"] as DataSet).Tables[0].Copy();

             
        //    grdFinanceReport_ItemCommand(null, null);
        //    string FileName = grdFinanceReport.ExportSettings.FileName;

        //    //string attachment = "attachment; filename=" + FileName + ".xls";
        //    string attachment = "attachment; filename=" + FileName + ".xlsx";
        //    HttpContext.Current.Response.Clear();
        //    HttpContext.Current.Response.AddHeader("content-disposition", attachment);
        //    HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
        //    string sTab = "";
        //    foreach (DataColumn dc in dt.Columns)
        //    {
        //        HttpContext.Current.Response.Write(sTab + dc.ColumnName);
        //        sTab = "\t";
        //    }
        //    HttpContext.Current.Response.Write("\n");
        //    int i;
        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        sTab = "";
        //        for (i = 0; i < dt.Columns.Count; i++)
        //        {
        //            HttpContext.Current.Response.Write(sTab + dr[i].ToString());
        //            sTab = "\t";
        //        }
        //        HttpContext.Current.Response.Write("\n");
        //    }
        //    HttpContext.Current.Response.End();

        //}


        private void export()
        {
            DataTable dt = new DataTable();
            dt = (Session["FinanceTransactionReport"] as DataSet).Tables[0].Copy();
           
            grdFinanceReport_ItemCommand(null, null);
            string FileName = grdFinanceReport.ExportSettings.FileName + ".xlsx"; 
            

            using (XLWorkbook wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add(dt);
                //ws.Name = FileName;
                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                //Response.AddHeader("content-disposition", "attachment;filename=UpdatePriceList.xlsx");
                Response.AddHeader("content-disposition", "attachment;filename=" + FileName + "");
                
                using (MemoryStream MyMemoryStream = new MemoryStream())
                {
                    wb.SaveAs(MyMemoryStream);
                    MyMemoryStream.WriteTo(Response.OutputStream);
                    // Response.Flush();
                    //HttpContext.Current.Response.End();
                    //Response.End();
                    HttpContext.Current.Response.Flush(); // Sends all currently buffered output to the client.
                    HttpContext.Current.Response.SuppressContent = true;  // Gets or sets a value indicating whether to send HTTP content to the client.
                    HttpContext.Current.ApplicationInstance.CompleteRequest(); // Causes ASP.NET to bypass all events and filtering in the HTTP pipeline chain of execution and directly execute the EndRequest event.
                }
            }
        }

        protected void grdFinanceReport_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["pg_pp_Finance_Transaction_Report_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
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
