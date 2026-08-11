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
using System.IO;
using Ionic.Zip;

namespace DentaSoft.HR
{
    public partial class pg_hr_TEmployeeAdvance : System.Web.UI.Page
    {

        #region Varible_Declaration

        const string pconst_grdEmployeeAdvance_Edit = "Edit";
        const string pconst_grdEmployeeAdvance_Delete = "Delete";
        const string pconst_grdEmployeeAdvance_AdvanceID = "AdvanceID";
        const string pconst_grdEmployeeAdvance_EmployeeID = "EmployeeID";
        const string pconst_grdEmployeeAdvance_EmployeeCode = "EmployeeCode#";
        const string pconst_grdEmployeeAdvance_Employee = "Employee";
        const string pconst_grdEmployeeAdvance_IssueDate = "IssueDate#";
        const string pconst_grdEmployeeAdvance_AdvanceAmount = "AdvanceAmount#";
        const string pconst_grdEmployeeAdvance_PaymentTypeID = "PaymentTypeID#";
        const string pconst_grdEmployeeAdvance_AuthorizeByID = "AuthorizeByID";
        const string pconst_grdEmployeeAdvance_AuthorizeByCode = "AuthorizeByCode#";
        const string pconst_grdEmployeeAdvance_AuthorizeBy = "AuthorizeBy";
        const string pconst_grdEmployeeAdvance_Reason = "Reason#";
        const string pconst_grdCommentsDetail_Createdby = "Createdby";
        const string pconst_grdCommentsDetail_CreationDate = "CreationDate";
        const string pconst_grdCommentsDetail_ModifyBy = "ModifyBy";
        const string pconst_grdCommentsDetail_ModificationDate = "ModificationDate";

        //start...srinivas
        const string pconst_grdEmployeeAdvance_RequestDate = "RequestDate#";
        const string pconst_grdEmployeeAdvance_DeductingAmt = "DeductingAmt#";
        const string pconst_grdEmployeeAdvance_PaymentRouteID = "PaymentRoute#";
        //Added by sudhir
        const string pconst_grdEmployeeAdvance_BankID = "BankID";
        const string pconst_grdEmployeeAdvance_CashID = "CashID";
        const string pconst_grdEmployeeAdvance_BankCashCode = "BankCashCode#";
        const string pconst_grdEmployeeAdvance_BankCash = "BankCash";
        //End sudhir
        const string pconst_grdEmployeeAdvance_InstrumentNumber = "InstrumentNumber";
        const string pconst_grdEmployeeAdvance_InstrumentNumber_Comp = "InstrumentNumber#";
        const string pconst_grdEmployeeAdvance_InstrumentDate = "InstrumentDate";
        const string pconst_grdEmployeeAdvance_InstrumentDate_Comp = "InstrumentDate#";

        const string pconst_grdEmployeeAdvance_SalaryHeadID = "SalaryHeadId";
        const string pconst_grdEmployeeAdvance_SalaryHeadCode = "SalaryHeadCode#";
        const string pconst_grdEmployeeAdvance_Document = "Document";
        const string pconst_grdEmployeeAdvance_IsAdvanceProcessed = "IsAdvanceProcessed";
        //End...srinivas

        const byte pconstDataSet_Table_hr_TEmployeeAdvance = 0;

        const int pconst_grdEmployeeAdvance_ColIndex_Update = 0;
        const int pconst_grdEmployeeAdvance_ColIndex_Delete = 1;
        const int pconst_grdReceivingRowJob_ColIndex_AdvanceID = 2;
        const int pconst_grdEmployeeAdvance_ColIndex_RequestDate = 3;
        const int pconst_grdEmployeeAdvance_ColIndex_IssueDate = 4;
        const int pconst_grdReceivingRowJob_ColIndex_EmployeeID = 5;
        const int pconst_grdReceivingRowJob_ColIndex_EmployeeCode = 6;
        const int pconst_grdEmployeeAdvance_ColIndex_Employee = 7;
        const int pconst_grdEmployeeAdvance_ColIndex_AdvanceAmount = 8;
        const int pconst_grdEmployeeAdvance_ColIndex_DeductingAmt = 9;
        const int pconst_grdEmployeeAdvance_ColIndex_PaymentRoute = 10;
        const int pconst_grdEmployeeAdvance_ColIndex_BankID = 11;
        const int pconst_grdEmployeeAdvance_ColIndex_CashID = 12;
        const int pconst_grdEmployeeAdvance_ColIndex_BankCashCode = 13;
        const int pconst_grdEmployeeAdvance_ColIndex_BankCash = 14;
        const int pconst_grdEmployeeAdvance_ColIndex_PaymentTypeID = 15;
        const int pconst_grdEmployeeAdvance_ColIndex_InstrumentNumber = 16;

        const int pconst_grdEmployeeAdvance_ColIndex_InstrumentDate = 17;
        const int pconst_grdEmployeeAdvance_ColIndex_SalaryHeadId = 18;
        const int pconst_grdEmployeeAdvance_ColIndex_SalaryHeadCode = 19;
        //const int pconst_grdEmployeeAdvance_ColIndex_IssueDate = 6;
        //const int pconst_grdEmployeeAdvance_ColIndex_AdvanceAmount = 7;
        //const int pconst_grdEmployeeAdvance_ColIndex_PaymentTypeID = 8;


        const int pconst_grdEmployeeAdvance_ColIndex_AuthorizeByID = 20;
        const int pconst_grdEmployeeAdvance_ColIndex_AuthorizeByCode = 21;
        const int pconst_grdEmployeeAdvance_ColIndex_AuthorizeBy = 22;
        const int pconst_grdEmployeeAdvance_ColIndex_BankDate = 23;
        const int pconst_grdEmployeeAdvance_ColIndex_BalanceAmt = 24;
        const int pconst_grdEmployeeAdvance_ColIndex_Document = 25;
        const int pconst_grdEmployeeAdvance_ColIndex_lbl_ViewDocument = 26;
        const int pconst_grdEmployeeAdvance_ColIndex_Reason = 27;

        const int pconst_grdEmployeeAdvance_ColIndex_CreatedByID = 28;
        const int pconst_grdEmployeeAdvance_ColIndex_CreationDate = 29;
        const int pconst_grdEmployeeAdvance_ColIndex_ModifyByID = 30;
        const int pconst_grdEmployeeAdvance_ColIndex_ModificationDate = 31;
        const int pconst_grdEmployeeAdvance_ColIndex_IsAdvanceProcessed = 32;
        //const int pconst_grdEmployeeAdvance_ColIndex_InstrumentNumber = 12;
        //const int pconst_grdEmployeeAdvance_ColIndex_InstrumentDate = 13;


        #endregion

        protected void grdEmployeeAdvance_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                //grdEmployeeAdvance.DataSource = (ViewState["hr_TEmployeeAdvance_Dataset"] as DataSet);
                grdEmployeeAdvance.DataSource = (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet);
            }
        }

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (ViewState["hr_TEmployeeAdvance_DataSet"] != null)
                {
                    txtEmployeeCode.Text = "";
                    txtEmployeeDescription.Text = "";
                    hdfEmployeeID.Value = "";
                    txtAuthorizeByCode.Text = "";
                    txtAuthorizeBy.Text = "";
                    hdfAuthorizeByID.Value = "";
                    dtpFromDate.SelectedDate = null;
                    dtpToDate.SelectedDate = null;
                    txtMaxAmount.Text = "";
                    txtMinAmount.Text = "";
                    (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    lblRecordCount.Text = "No of Record(s) : " + 0;
                    grdEmployeeAdvance.Rebind();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Page_hr_TEmployeeAdvance_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    //btnGetDetails_Click(null, null);
                    ViewState["Edit_Delete_Column"] = true;
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdEmployeeAdvance);
                    ViewState["hr_TEmployeeAdvance_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdEmployeeAdvance.DataSource = SQL_MyDataSet_Detail_Information;
                    grdEmployeeAdvance.DataBind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }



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

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Set_Grid_Value_From_DataSet_EmployeeAdvance(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate), Convert.ToInt32(hdfAuthorizeByID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizeByID.Value), Convert.ToDecimal(txtMaxAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxAmount.Text), Convert.ToDecimal(txtMinAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinAmount.Text), false, true);

            if ((ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_hr_TEmployeeAdvance].Rows.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            }

        }



        //===============================================================

        private void Set_Grid_Value_From_DataSet_EmployeeAdvance(int varEmployeeID, DateTime varFromdate, DateTime varToDate, int varAuthorize, decimal varMaxAmount, decimal varMinAmount, bool varFromPageLoad, bool varGetDetail)
        {
            try
            {

                if (Search_Detail_Information_EmployeeDetail(varEmployeeID, varFromdate, varToDate, varAuthorize, varMaxAmount, varMinAmount, varFromPageLoad, varGetDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdEmployeeAdvance.DataSource = (DataSet)ViewState["hr_TEmployeeAdvance_DataSet"];
                    grdEmployeeAdvance.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_EmployeeDetail(int varEmployeeID, DateTime varFromDate, DateTime varToDate, int varAuthorize, decimal varMaxAmount, decimal varMinAmount, bool varFromPageLoad, bool varGetDetail)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdEmployeeAdvance);
                if (varFromPageLoad == false && varGetDetail == true)
                {
                    objWS_HR = new WS_MetaCube.WS_HR();


                    SQL_MyDataSet_Detail_Information = objWS_HR.Search_Detail_Information_EmployeeDetail(varEmployeeID, varFromDate, varToDate, varAuthorize, varMaxAmount, varMinAmount);

                    ViewState["hr_TEmployeeAdvance_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["hr_TEmployeeAdvance_DataSet_new"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }


        protected void btnExport_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(1);
            (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(6);

            dt = (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[0].Copy();

            string FileName = "EmployeeAdvance";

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

        protected void lnkbtnviewDetail_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varJobEntryID, varJobEntryReferenceID;
            string varImpressionNo = "";
            varJobEntryID = Convert.ToInt32(item["JobEntryID"].Text);
            varImpressionNo = item["ImpressionNo"].Text;
            varJobEntryReferenceID = Convert.ToInt32(item["ReferenceID"].Text);

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobEntry_RX(" + varJobEntryID + ",'" + varJobEntryReferenceID + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketAnalyzer) + ",'" + varImpressionNo + "')", true);

        }

        protected void lnkbtnviewJobDetail_Click(object sender, EventArgs e)
        {
            LinkButton lnkbtnviewJobDetail = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)lnkbtnviewJobDetail.NamingContainer;
            string varImpressionNo = "";
            varImpressionNo = item["ImpressionNo"].Text;

            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_JobEntry_DetailWindow('" + varImpressionNo + "')", true);

        }

        protected void grdEmployeeAdvance_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdEmployeeAdvance_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdEmployeeCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeAdvance_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeAdvance.ID);// ""

                ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_AuthorizeByCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_AuthorizeByCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtAuthorizeBy_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_AuthorizeByCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeAdvance_AuthorizeByCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeAdvance.ID);// ""

                //Start...Srinivas
                ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_PaymentRouteID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_PaymentRouteID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbPaymentRoute_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_PaymentTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_PaymentTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbPaymentType_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdSalaryHeadCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeAdvance_SalaryHeadCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeAdvance.ID);// ""

                ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtBankCashCode_TextChanged);

                if (((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_PaymentRouteID].Controls[0] as RadComboBox).Text == Convert.ToString(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeAdvance_BankCashCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeAdvance.ID);
                }
                else if (((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_PaymentRouteID].Controls[0] as RadComboBox).Text == Convert.ToString(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, ((e.Item as GridEditableItem)[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeAdvance_BankCashCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmployeeAdvance.ID);
                }
            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_TEmployeeAdvance_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdEmployeeAdvance.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_TEmployeeAdvance].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdEmployeeAdvance.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_TEmployeeAdvance].Rows[e.Item.ItemIndex];
                        }
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);
                    //Start...Srinivas
                    if (DataSet_Row[pconst_grdEmployeeAdvance_AdvanceID].ToString() == "0")
                    {
                        DataSet_Row[pconst_grdEmployeeAdvance_IsAdvanceProcessed] = "False";
                    }
                    //End...Srinivas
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
                                if (e.Item.OwnerGridID == grdEmployeeAdvance.ID)
                                {
                                    DataSet_Row[pconst_grdEmployeeAdvance_Delete] = false;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_TEmployeeAdvance].Rows.Add(DataSet_Row);
                                }

                                ViewState["hr_TEmployeeAdvance_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdEmployeeAdvance.ID)
                                {
                                    DataSet_Row[pconst_grdEmployeeAdvance_Edit] = true;
                                }
                                ViewState["hr_TEmployeeAdvance_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdEmployeeAdvance.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_TEmployeeAdvance_DataSet"];
                    if (e.Item.OwnerGridID == grdEmployeeAdvance.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_TEmployeeAdvance].Rows[e.Item.ItemIndex][pconst_grdEmployeeAdvance_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_TEmployeeAdvance].Rows[e.Item.ItemIndex][pconst_grdEmployeeAdvance_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_TEmployeeAdvance].Rows[e.Item.ItemIndex][pconst_grdEmployeeAdvance_Delete].ToString()));
                        ViewState["hr_TEmployeeAdvance_DataSet"] = SQL_MyDataSet_Detail_Information;
                    }
                }

            }
            catch
            {
                e.Canceled = true;
                //lblMessage.Text = ex.Message;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdEmployeeAdvance_RequestDate)
                {
                    ajxmngr.Alert("Please provide Request Date");//Srinivas
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, varItemIndex, pconst_grdEmployeeAdvance_RequestDate);
                }

                if (varColumnUniqueName == pconst_grdEmployeeAdvance_EmployeeCode)
                {
                    ajxmngr.Alert("Please provide Employee Code.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, varItemIndex, pconst_grdEmployeeAdvance_EmployeeCode);
                }

                if (varColumnUniqueName == pconst_grdEmployeeAdvance_IssueDate)
                {
                    ajxmngr.Alert("Please provide Issue Date.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, varItemIndex, pconst_grdEmployeeAdvance_IssueDate);
                }

                if (varColumnUniqueName == pconst_grdEmployeeAdvance_AdvanceAmount)
                {
                    ajxmngr.Alert("Please provide Advance Amount.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, varItemIndex, pconst_grdEmployeeAdvance_AdvanceAmount);
                }

                if (varColumnUniqueName == pconst_grdEmployeeAdvance_DeductingAmt)
                {
                    ajxmngr.Alert("Please provide Deducting Amount");//Srinivas
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, varItemIndex, pconst_grdEmployeeAdvance_DeductingAmt);
                }

                if (varColumnUniqueName == pconst_grdEmployeeAdvance_PaymentRouteID)
                {
                    ajxmngr.Alert("Please provide Payment Route.");//Srinivas
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, varItemIndex, pconst_grdEmployeeAdvance_PaymentRouteID);
                }
                if (varColumnUniqueName == pconst_grdEmployeeAdvance_BankCashCode)
                {
                    ajxmngr.Alert("Please provide Bank/Cash Code.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, varItemIndex, pconst_grdEmployeeAdvance_BankCashCode);
                }
                if (varColumnUniqueName == pconst_grdEmployeeAdvance_PaymentTypeID)
                {
                    ajxmngr.Alert("Please provide Payment Type.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, varItemIndex, pconst_grdEmployeeAdvance_PaymentTypeID);
                }
                if (varColumnUniqueName == pconst_grdEmployeeAdvance_SalaryHeadCode) //Srinivas
                {
                    ajxmngr.Alert("Please provide Salary Head.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, varItemIndex, pconst_grdEmployeeAdvance_SalaryHeadCode);
                }
                if (varColumnUniqueName == pconst_grdEmployeeAdvance_AuthorizeByCode)
                {
                    ajxmngr.Alert("Please provide Authorize By Code.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, varItemIndex, pconst_grdEmployeeAdvance_AuthorizeByCode);
                }
                if (varColumnUniqueName == pconst_grdEmployeeAdvance_Reason)
                {
                    ajxmngr.Alert("Please provide Reason.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmployeeAdvance, varItemIndex, pconst_grdEmployeeAdvance_Reason);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(" Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

            }
        }

        protected void grdEmployeeAdvance_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdEmployeeAdvance, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdEmployeeAdvance);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdEmployeeAdvance_AuthorizeBy].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdEmployeeAdvance_AuthorizeBy].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdEmployeeAdvance_BankCash].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdEmployeeAdvance_BankCash].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //srinivas//BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdEmployeeAdvance, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox), (item[pconst_grdEmployeeAdvance_Reason].Controls[0] as TextBox));
                /*srinivas*/
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdEmployeeAdvance, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdEmployeeAdvance_RequestDate].Controls[0] as RadDatePicker), (item[pconst_grdEmployeeAdvance_Reason].Controls[0] as TextBox));
                if ((item[pconst_grdEmployeeAdvance_IssueDate].Controls[0] as RadDatePicker).SelectedDate == null)
                {
                    if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Company))
                    {
                        (item[pconst_grdEmployeeAdvance_IssueDate].Controls[0] as RadDatePicker).SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                    }
                    else
                    {
                        (item[pconst_grdEmployeeAdvance_IssueDate].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate.Date;
                    }
                }

                BL_Common.Grid_Common_Function.Set_ReceiptMode(item, Convert.ToByte((item[pconst_grdEmployeeAdvance_PaymentRouteID].Controls[0] as RadComboBox).SelectedValue), pconst_grdEmployeeAdvance_PaymentTypeID);
                Receipt_Grid_ColomnChange(item, Convert.ToByte((item[pconst_grdEmployeeAdvance_PaymentRouteID].Controls[0] as RadComboBox).SelectedValue), Convert.ToByte((item[pconst_grdEmployeeAdvance_PaymentTypeID].Controls[0] as RadComboBox).SelectedValue));

                if (Convert.ToBoolean((item[pconst_grdEmployeeAdvance_IsAdvanceProcessed].Controls[0] as TextBox).Text.ToString()) == true)
                {
                    (item[pconst_grdEmployeeAdvance_RequestDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdEmployeeAdvance_IssueDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdEmployeeAdvance_AdvanceAmount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdEmployeeAdvance_DeductingAmt].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdEmployeeAdvance_PaymentRouteID].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdEmployeeAdvance_PaymentTypeID].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdEmployeeAdvance_InstrumentNumber].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdEmployeeAdvance_InstrumentDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdEmployeeAdvance_AuthorizeByCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdEmployeeAdvance_Reason].Controls[0] as TextBox).ReadOnly = true;
                }
            }

        }


        protected void grdEmployeeAdvance_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSoftwareSubComponentID.Value = "";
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
                ViewState["Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["Edit_Delete_Column"] = true;
                        grdEmployeeAdvance.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_TEmployeeAdvance_DataSet"];

                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdEmployeeAdvance.EditItems.Count != 0) || (grdEmployeeAdvance.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdEmployeeAdvance.Rebind();
                    }
                }
            }
        }

        protected void grdEmployeeAdvance_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdEmployeeAdvance.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdEmployeeAdvance, (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_hr_TEmployeeAdvance], pconst_grdEmployeeAdvance_Edit, pconst_grdEmployeeAdvance_Delete, i);

                }
                ViewState["Edit_Delete_Column"] = false;

            }
        }

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployeeDescription.Text = My_DataRow["Description"].ToString();
            if (hdfEmployeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }


        }

        protected void txtAuthorizeByCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtAuthorizeByCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAuthorizeByCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfAuthorizeByID.Value = My_DataRow["ID"].ToString();
            txtAuthorizeByCode.Text = My_DataRow["Code"].ToString();
            txtAuthorizeBy.Text = My_DataRow["Description"].ToString();
            if (hdfAuthorizeByID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorizeByCode);
            }


        }

        protected void txtgrdEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdEmployeeAdvance_EmployeeCode.ToString()), out My_DataRow);


            (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox));
            }
            else
            {
                //Start...Srinivas              
                int varEmpID = Convert.ToInt32((varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text);
                DateTime varIssueDate = Convert.ToDateTime((varGridEditableItem[pconst_grdEmployeeAdvance_IssueDate].Controls[0] as RadDatePicker).SelectedDate);
                bool varIsExist;
                WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();

                if ((varGridEditableItem[pconst_grdEmployeeAdvance_IssueDate].Controls[0] as RadDatePicker).SelectedDate == null)
                {
                    (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).Text = "";
                    ajxmngr.Alert("Pleas provide IssueDate");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_IssueDate].Controls[0] as RadDatePicker));
                }
                else
                {
                    objWS_HR.IsCodeExist(varEmpID, varIssueDate, out varIsExist);
                    if (varIsExist == true)
                    {
                        string varEmpCode = (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).Text;
                        (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).Text = "";
                        ajxmngr.Alert("Cannot be issued advance amount more than once in a monthly for '" + varEmpCode + "'");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        int varSalaryHeadId;
                        string varSalaryHeadCode;
                        bool varIsTransactionExist;

                        BL_Common.Form_Common_Method.IsTrasactionIn_SalaryHeadSetup(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup), out varSalaryHeadId, out varSalaryHeadCode, out varIsTransactionExist);
                        if (varIsTransactionExist == false)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox));
                            ajxmngr.Alert("Please add Salary Head Code in Salary Head Setup form for 'Employee Advance' form.");
                        }
                        else
                        {
                            (varGridEditableItem[pconst_grdEmployeeAdvance_SalaryHeadID].Controls[0] as RadNumericTextBox).Text = Convert.ToString(varSalaryHeadId);
                            (varGridEditableItem[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox).Text = varSalaryHeadCode;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_AdvanceAmount].Controls[0] as RadNumericTextBox)); ;
                        }
                    }
                }
                //End...Srinivas
            }

        }

        protected void dsPaymentTypeID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPaymentTypeID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode);
        }




        protected void txtAuthorizeBy_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdEmployeeAdvance_AuthorizeByCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdEmployeeAdvance_AuthorizeByID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdEmployeeAdvance_AuthorizeByCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdEmployeeAdvance_AuthorizeBy].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdEmployeeAdvance_AuthorizeByID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_AuthorizeByCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_Reason].Controls[0] as TextBox));
            }

        }


        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }
        protected void imgbtnAuthorizeBy_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAuthorizeByCode_TextChanged(sender, e);
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup);
                        hdfSoftwareSubComponentID.Value = "";
                        //return;
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent.Length > 2)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdEmployeeAdvance.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdEmployeeAdvance_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdEmployeeAdvance_EmployeeCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_AdvanceAmount].Controls[0] as RadNumericTextBox));
                                                        }
                                                    }
                                                    else if (varSearchComponent[2].ToString() == pconst_grdEmployeeAdvance_AuthorizeByCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_AuthorizeByID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_AuthorizeByCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_AuthorizeBy].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_AuthorizeByID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_AuthorizeByCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_Reason].Controls[0] as TextBox));
                                                        }
                                                    }

                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeID);
                                                varControlArrayList.Add(txtEmployeeCode);
                                                varControlArrayList.Add(txtEmployeeDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtAuthorizeByCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfAuthorizeByID);
                                                varControlArrayList.Add(txtAuthorizeByCode);
                                                varControlArrayList.Add(txtAuthorizeBy);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorizeByCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdEmployeeAdvance.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdEmployeeAdvance_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdEmployeeAdvance_BankCashCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_BankID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_BankCash].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_BankID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_PaymentTypeID].Controls[0] as RadComboBox));
                                                        }
                                                    }

                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdEmployeeAdvance.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdEmployeeAdvance_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdEmployeeAdvance_BankCashCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_CashID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_BankCash].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_CashID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_AuthorizeByCode].Controls[0] as TextBox));
                                                        }
                                                    }

                                                }
                                            }
                                        }
                                        break;
                                    //Start...Srinivas
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead:
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdEmployeeAdvance_Row"];
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent[2].ToString() == pconst_grdEmployeeAdvance_SalaryHeadCode.Replace("#", ""))
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_SalaryHeadID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    hdfSoftwareSubComponentID.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_SalaryHeadID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_AuthorizeByCode].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                        }
                                        //End...Srinivas
                                        Session["grdEmployeeAdvance_Row"] = null;
                                        break;
                                }
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdEmployeeAdvance_Row"];
            ViewState["ImageButtonClicked"] = true;

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (varGridSearchComponent[3].Remove(varGridSearchComponent[3].IndexOf("%23")) == pconst_grdEmployeeAdvance_EmployeeCode.Remove(pconst_grdEmployeeAdvance_EmployeeCode.IndexOf("#")) && Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    txtgrdEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox), e);
                }
                if (varGridSearchComponent[3].Remove(varGridSearchComponent[3].IndexOf("%23")) == pconst_grdEmployeeAdvance_AuthorizeByCode.Remove(pconst_grdEmployeeAdvance_AuthorizeByCode.IndexOf("#")) && Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    txtAuthorizeBy_TextChanged(((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_AuthorizeByCode].Controls[0] as TextBox), e);
                }
                if (varGridSearchComponent[3].Remove(varGridSearchComponent[3].IndexOf("%23")) == pconst_grdEmployeeAdvance_SalaryHeadCode.Remove(pconst_grdEmployeeAdvance_SalaryHeadCode.IndexOf("#")) && Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead))
                {
                    txtgrdSalaryHeadCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox), e);
                }
                if (varGridSearchComponent[3].Remove(varGridSearchComponent[3].IndexOf("%23")) == pconst_grdEmployeeAdvance_BankCashCode.Remove(pconst_grdEmployeeAdvance_BankCashCode.IndexOf("#")) && Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails))
                {
                    txtBankCashCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox), e);
                }
                if (varGridSearchComponent[3].Remove(varGridSearchComponent[3].IndexOf("%23")) == pconst_grdEmployeeAdvance_BankCashCode.Remove(pconst_grdEmployeeAdvance_BankCashCode.IndexOf("#")) && Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail))
                {
                    txtBankCashCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox), e);
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                int varID = 0;
                WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                try
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {

                        varID = objWS_HR.Hr_TEmployeeAdvance_Save_Information(Session, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet));

                        if (varID == 0)
                        {

                            //string Employee = (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[0].Rows[0]["EmployeeID"].ToString();
                            //Set_Grid_Value_From_DataSet_EmployeeAdvance(Convert.ToInt32(Employee == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Employee),
                            //Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate), Convert.ToInt32(hdfAuthorizeByID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizeByID.Value), Convert.ToDecimal(txtMaxAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxAmount.Text), Convert.ToDecimal(txtMinAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinAmount.Text), false, true);

                            Set_Grid_Value_From_DataSet_EmployeeAdvance(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                            Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate), Convert.ToInt32(hdfAuthorizeByID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizeByID.Value), Convert.ToDecimal(txtMaxAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxAmount.Text), Convert.ToDecimal(txtMinAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinAmount.Text), false, true);

                            ajxmngr.Alert("Record Saved Successfully");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
                        }
                        else
                        {
                            ajxmngr.Alert("Failed !");
                        }
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_TEmployeeAdvance_DataSet"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {


                if ((grdEmployeeAdvance.EditItems.Count != 0) || (grdEmployeeAdvance.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeAdvance);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[pconstDataSet_Table_hr_TEmployeeAdvance], pconst_grdEmployeeAdvance_AdvanceID, pconst_grdEmployeeAdvance_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeAdvance);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdEmployeeAdvance, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["hr_TEmployeeAdvance_DataSet"] as DataSet).Tables[0], 0, 1, false, 4, 6) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeAdvance);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEmployeeAdvance_Delete]) == false)
                    {

                        if ((Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequestDate"])) > (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssueDate"])))
                        {
                            ajxmngr.Alert("Request Date cannot be greater than Issue Date.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_RequestDate, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if ((Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeductingAmt"])) > (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdvanceAmount"])))
                        {
                            ajxmngr.Alert("Deducting Amount cannot be greater than Advance Amount.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_DeductingAmt, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        //if (((Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AdvanceAmount"]))- (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeductingAmt"]))) > (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BalanceAmt"])))
                        //{
                        //    ajxmngr.Alert("Deducting Amount cannot be greater than Balance Amount.");
                        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_DeductingAmt, true);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentTypeID"]) != Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit) && (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentTypeID"]) != Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash)))
                        {

                            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEmployeeAdvance_InstrumentNumber].ToString() == "")
                            {
                                ajxmngr.Alert("Please Provide Instrument Number.");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_InstrumentNumber, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }


                            if (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEmployeeAdvance_InstrumentDate].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdEmployeeAdvance_InstrumentDate])) == objLogin_Information.NullDate)
                            {
                                ajxmngr.Alert("Please provide Instrument Date.");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_InstrumentDate, true);
                                // BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_InstrumentDate, "InstrumentDate", true);                                
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        }





                    }

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeAdvance);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        //Start...Srinivas
        protected void dsPaymentRouteID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsReceiptRouteID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, objLogin_Information.LoginLanguageID, true);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPaymentRouteID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute);
        }

        protected void cmbPaymentRoute_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Grid_Common_Function.Set_ReceiptType(item, Convert.ToByte((item[pconst_grdEmployeeAdvance_PaymentRouteID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdEmployeeAdvance_PaymentRouteID].Controls[0] as RadComboBox).SelectedValue), pconst_grdEmployeeAdvance_PaymentTypeID);

            Receipt_Grid_ColomnChange(item, Convert.ToByte((sender as RadComboBox).SelectedValue), Convert.ToByte((item[pconst_grdEmployeeAdvance_PaymentTypeID].Controls[0] as RadComboBox).SelectedValue));

            (item[pconst_grdEmployeeAdvance_InstrumentNumber].Controls[0] as TextBox).Text = "";
            (item[pconst_grdEmployeeAdvance_InstrumentDate].Controls[0] as RadDatePicker).SelectedDate = null;

            if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, (item[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeAdvance_BankCashCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdEmployeeAdvance.ID);

                (item[pconst_grdEmployeeAdvance_PaymentTypeID].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque).ToString();

            }
            else if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, (item[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeAdvance_BankCashCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdEmployeeAdvance.ID);
                (item[pconst_grdEmployeeAdvance_PaymentTypeID].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash).ToString();

            }
            else
            {
                (item[pconst_grdEmployeeAdvance_PaymentTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

            }
            if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox));
            }
            (item[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox).Text = "";
            (item[pconst_grdEmployeeAdvance_BankCash].Controls[0] as TextBox).Text = "";
            (item[pconst_grdEmployeeAdvance_BankID].Controls[0] as RadNumericTextBox).Text = "0";
            (item[pconst_grdEmployeeAdvance_CashID].Controls[0] as RadNumericTextBox).Text = "0";
        }

        private void Receipt_Grid_ColomnChange(GridEditableItem item, byte varReceiptRouteID, byte varReceiptModeID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varReceiptRouteID == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, ((item)[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeAdvance_BankCashCode.ToString()), hdfSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdEmployeeAdvance.ID);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, ((item as GridEditableItem)[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeAdvance_BankCashCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdEmployeeAdvance.ID);
                if (varReceiptModeID == 0)
                {
                    (item[pconst_grdEmployeeAdvance_PaymentTypeID].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque).ToString();
                }
                if (varReceiptModeID != Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                {
                    (item[grdEmployeeAdvance.Columns[pconst_grdEmployeeAdvance_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).ReadOnly = false;
                    //if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    //{
                    //    (item[grdEmployeeAdvance.Columns[pconst_grdEmployeeAdvance_ColIndex_InstrumentNumber1].UniqueName].Controls[0] as TextBox).ReadOnly = false;
                    //}
                    (item[grdEmployeeAdvance.Columns[pconst_grdEmployeeAdvance_ColIndex_InstrumentDate].UniqueName].Controls[0] as RadDatePicker).Enabled = true;

                }
                else
                {
                    (item[grdEmployeeAdvance.Columns[pconst_grdEmployeeAdvance_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    //if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    //{
                    //    (item[grdEmployeeAdvance.Columns[pconst_grdEmployeeAdvance_ColIndex_InstrumentNumber1].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                    //    (item[grdEmployeeAdvance.Columns[pconst_grdEmployeeAdvance_ColIndex_InstrumentNumber1].UniqueName].Controls[0] as TextBox).Text = "";
                    //}

                    (item[grdEmployeeAdvance.Columns[pconst_grdEmployeeAdvance_ColIndex_InstrumentDate].UniqueName].Controls[0] as RadDatePicker).Enabled = false;
                    (item[grdEmployeeAdvance.Columns[pconst_grdEmployeeAdvance_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).Text = "";
                    (item[grdEmployeeAdvance.Columns[pconst_grdEmployeeAdvance_ColIndex_InstrumentDate].UniqueName].Controls[0] as RadDatePicker).SelectedDate = null;

                }
                (item[grdEmployeeAdvance.Columns[pconst_grdEmployeeAdvance_ColIndex_CashID].UniqueName].Controls[0] as RadNumericTextBox).Text = "0";
            }
            else if (varReceiptRouteID == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, (item[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeAdvance_BankCashCode.ToString()), hdfSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdEmployeeAdvance.ID);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, ((item as GridEditableItem)[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmployeeAdvance_BankCashCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdEmployeeAdvance.ID);
                if (varReceiptModeID == 0)
                {
                    (item[pconst_grdEmployeeAdvance_PaymentTypeID].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash).ToString();
                }


                (item[grdEmployeeAdvance.Columns[pconst_grdEmployeeAdvance_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                //if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                //{
                //    (item[grdEmployeeAdvance.Columns[pconst_grdEmployeeAdvance_ColIndex_InstrumentNumber1].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                //    (item[grdEmployeeAdvance.Columns[pconst_grdEmployeeAdvance_ColIndex_InstrumentNumber1].UniqueName].Controls[0] as TextBox).Text = "";
                //}
                (item[grdEmployeeAdvance.Columns[pconst_grdEmployeeAdvance_ColIndex_InstrumentDate].UniqueName].Controls[0] as RadDatePicker).Enabled = false;
                (item[grdEmployeeAdvance.Columns[pconst_grdEmployeeAdvance_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).Text = "";
                (item[grdEmployeeAdvance.Columns[pconst_grdEmployeeAdvance_ColIndex_InstrumentDate].UniqueName].Controls[0] as RadDatePicker).SelectedDate = null;

                (item[grdEmployeeAdvance.Columns[pconst_grdEmployeeAdvance_ColIndex_BankID].UniqueName].Controls[0] as RadNumericTextBox).Text = "0";
            }

        }


        protected void cmbPaymentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;
            if (Convert.ToByte((sender as RadComboBox).SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
            {
                (item[pconst_grdEmployeeAdvance_InstrumentNumber].Controls[0] as TextBox).ReadOnly = false;

                (item[pconst_grdEmployeeAdvance_InstrumentDate].Controls[0] as RadDatePicker).Enabled = true;
            }
            else
            {
                (item[pconst_grdEmployeeAdvance_InstrumentNumber].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdEmployeeAdvance_InstrumentDate].Controls[0] as RadDatePicker).Enabled = false;

                (item[pconst_grdEmployeeAdvance_InstrumentNumber].Controls[0] as TextBox).Text = "";

                (item[pconst_grdEmployeeAdvance_InstrumentDate].Controls[0] as RadDatePicker).SelectedDate = null;
            }
            if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdEmployeeAdvance_InstrumentNumber].Controls[0] as TextBox));
            }
        }

        protected void txtgrdSalaryHeadCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdEmployeeAdvance_SalaryHeadCode.ToString()), out My_DataRow);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, (sender as TextBox).Text.ToString(), true, true, pconst_grdEmployeeAdvance_SalaryHeadCode, out My_DataRow);

            (varGridEditableItem[pconst_grdEmployeeAdvance_SalaryHeadID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdEmployeeAdvance_SalaryHeadID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_SalaryHeadCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_AuthorizeByCode].Controls[0] as TextBox));
            }

        }

        protected void lbl_ViewDocument_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varAdvanceID;
            string varEmpCode, varEmpDesc;
            varAdvanceID = Convert.ToInt32((item[pconst_grdEmployeeAdvance_AdvanceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdEmployeeAdvance_AdvanceID].Controls[0] as RadNumericTextBox).Text);
            if (varAdvanceID == 0)
            {
                ajxmngr.Alert("Please save record first.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdEmployeeAdvance_Reason].Controls[0] as TextBox));
                return;
            }
            varEmpCode = Convert.ToString((item[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdEmployeeAdvance_EmployeeCode].Controls[0] as TextBox).Text);
            varEmpDesc = Convert.ToString((item[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdEmployeeAdvance_Employee].Controls[0] as TextBox).Text);

            int varModuleSoftwareSubComponentID = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_MAdvanceSetup);

            Page page = HttpContext.Current.CurrentHandler as Page;
            //"Open_PP_TDocuments(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "')"
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_PP_TDocuments(" + Convert.ToInt32(varAdvanceID) + " ,'" + varEmpCode.Trim().Replace("'", "\\'") + "','" + varEmpDesc.Replace("'", "\\'") + "','" + varModuleSoftwareSubComponentID + "','" + Convert.ToString("pg_hr_TEmployeeAdvance") + "','" + Convert.ToString(Guid.NewGuid()) + "')", true);

        }
        //End...Srinivas

        protected void txtBankCashCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;

            if (Convert.ToByte((varGridEditableItem[pconst_grdEmployeeAdvance_PaymentRouteID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdEmployeeAdvance_BankCashCode.ToString()), out My_DataRow, 0, 0, (sender as TextBox).Text.ToString(), false, true, 0, BL_Common.Common.Enum_SituationID.None);

                (varGridEditableItem[pconst_grdEmployeeAdvance_BankID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdEmployeeAdvance_BankCash].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            }
            else if (Convert.ToByte((varGridEditableItem[pconst_grdEmployeeAdvance_PaymentRouteID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdEmployeeAdvance_BankCashCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.ToString(), false, true, 0, BL_Common.Common.Enum_SituationID.None);

                (varGridEditableItem[pconst_grdEmployeeAdvance_CashID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdEmployeeAdvance_BankCash].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            }
            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdEmployeeAdvance_BankID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_BankCashCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmployeeAdvance_PaymentTypeID].Controls[0] as RadComboBox));
            }

        }
    }
}
