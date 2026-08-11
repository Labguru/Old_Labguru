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
using System.Globalization;

namespace DentaSoft.HR
{
    public partial class pg_hr_MLoanSetUpNew : System.Web.UI.Page
    {

        #region Varible_Declaration

        const string pconst_grdLoanSetupNew_Edit = "Edit";
        const string pconst_grdLoanSetupNew_Delete = "Delete";
        const string pconst_grdLoanSetupNew_LoanID = "LoanID";
        const string pconst_grdLoanSetupNew_ReferenceID = "ReferenceID";
        const string pconst_grdLoanSetupNew_EmployeeID = "EmployeeID";
        const string pconst_grdLoanSetupNew_EmployeeCode = "EmployeeCode#";
        const string pconst_grdLoanSetupNew_Employee = "Employee";
        const string pconst_grdLoanSetupNew_IssueDate = "IssueDate#";
        const string pconst_grdLoanSetupNew_LoanAmount = "LoanAmount#";
        const string pconst_grdLoanSetupNew_PaymentTypeID = "PaymentTypeID";
        const string pconst_grdLoanSetupNew_AuthorizeByID = "AuthorizeByID";
        const string pconst_grdLoanSetupNew_AuthorizeByCode = "AuthorizeByCode#";
        const string pconst_grdLoanSetupNew_AuthorizeBy = "AuthorizeBy";
        const string pconst_grdLoanSetupNew_Reason = "Reason#";
        const string pconst_grdCommentsDetail_Createdby = "Createdby";
        const string pconst_grdCommentsDetail_CreationDate = "CreationDate";
        const string pconst_grdCommentsDetail_ModifyBy = "ModifyBy";
        const string pconst_grdCommentsDetail_ModificationDate = "ModificationDate";

        const string pconst_grdLoanSetupNew_LoanDate = "LoanDate#";
        const string pconst_grdLoanSetupNew_RequestDate = "RequestDate#";
        const string pconst_grdLoanSetupNew_DeductingAmt = "DeductingAmt";
        const string pconst_grdLoanSetupNew_PaymentRouteID = "PaymentRoute";
        const string pconst_grdLoanSetupNew_InstrumentNumber = "InstrumentNumber";
        const string pconst_grdLoanSetupNew_InstrumentNumber_Comp = "InstrumentNumber#";
        const string pconst_grdLoanSetupNew_InstrumentDate = "InstrumentDate";
        const string pconst_grdLoanSetupNew_InstrumentDate_Comp = "InstrumentDate#";



        const string pconst_grdLoanSetupNew_SalaryHeadID = "SalaryHeadId";
        const string pconst_grdLoanSetupNew_SalaryHeadCode = "SalaryHeadCode#";
        const string pconst_grdLoanSetupNew_Document = "Document";
        const string pconst_grdLoanSetupNew_IsLoanProcessed = "IsLoanProcessed";
        const string pconst_grdLoanSetupNew_InterestInPercent = "InterestInPercent#";

        const string pconst_grdLoanSetupNew_BankID = "BankID";
        const string pconst_grdLoanSetupNew_CashID = "CashID";
        const string pconst_grdLoanSetupNew_BankCashCode = "BankCashCode";
        const string pconst_grdLoanSetupNew_BankCash = "BankCash";
        const string pconst_grdLoanSetupNew_BalanceAmt = "BalanceAmt#";

        const string pconst_grdLoanSetupNew_StatusID = "StatusID";
        const string pconst_grdLoanSetupNew_AccountEffect = "TransactionNo";
        const byte pconstDataSet_Table_hr_LoanSetupNew = 0;
        const int pconst_grdLoanSetupNew_ColIndex_BankID = 16;
        const int pconst_grdLoanSetupNew_ColIndex_CashID = 17;
        const int pconst_grdLoanSetupNew_ColIndex_BankCashCode = 18;
        const int pconst_grdLoanSetupNew_ColIndex_BankCash = 19;

        const int pconst_grdLoanSetupNew_ColIndex_InstrumentNumber = 21;
        const int pconst_grdLoanSetupNew_ColIndex_InstrumentDate = 22;


        #endregion
        WS_DentaSoft.WS_Account objWS_Account;
        protected void grdLoanSetupNew_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                //grdLoanSetupNew.DataSource = (ViewState["hr_LoanSetupNew_Dataset"] as DataSet);
                grdLoanSetupNew.DataSource = (ViewState["hr_LoanSetupNew_DataSet"] as DataSet);
            }
        }

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdLoanSetupNew);
                if (ViewState["hr_LoanSetupNew_DataSet"] != null)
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
                    txtTransactionNo.Text = "";
                    hdfLoanID.Value = "";
                    lnkbtnViewErrorDetails.Visible = false;
                    (ViewState["hr_LoanSetupNew_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    lblRecordCount.Text = "No of Record(s) : " + 0;
                    grdLoanSetupNew.Rebind();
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
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetupNew, txtTransactionNo, txtTransactionNo.ID, imgbtnTransactionNo.ID, "", 0, "");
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetupNew, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Page_hr_LoanSetupNew_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    //btnGetDetails_Click(null, null);
                    ViewState["Edit_Delete_Column"] = true;
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdLoanSetupNew);
                    ViewState["hr_LoanSetupNew_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdLoanSetupNew.DataSource = SQL_MyDataSet_Detail_Information;
                    grdLoanSetupNew.DataBind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    lnkbtnViewErrorDetails.Visible = false;
                    //Page_Locking_Setup();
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

            Set_Grid_Value_From_DataSet_LoanSetupNew(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate),
                Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate),
                Convert.ToInt32(hdfAuthorizeByID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizeByID.Value),
                Convert.ToDecimal(txtMaxAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxAmount.Text),
                Convert.ToDecimal(txtMinAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinAmount.Text), false, true,
                txtTransactionNo.Text);

            if ((ViewState["hr_LoanSetupNew_DataSet"] as DataSet).Tables[pconstDataSet_Table_hr_LoanSetupNew].Rows.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            }

        }

        //===============================================================

        private void Set_Grid_Value_From_DataSet_LoanSetupNew(int varEmployeeID, DateTime varFromdate, DateTime varToDate, int varAuthorize, decimal varMaxAmount, decimal varMinAmount, bool varFromPageLoad, bool varGetDetail, string varTransactionNo)
        {
            try
            {

                if (Search_Detail_Information_EmployeeDetail(varEmployeeID, varFromdate, varToDate, varAuthorize, varMaxAmount, varMinAmount, varFromPageLoad, varGetDetail, varTransactionNo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdLoanSetupNew.DataSource = (DataSet)ViewState["hr_LoanSetupNew_DataSet"];
                    grdLoanSetupNew.DataBind();
                }
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
            }
        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_EmployeeDetail(int varEmployeeID, DateTime varFromDate, DateTime varToDate, int varAuthorize, decimal varMaxAmount, decimal varMinAmount, bool varFromPageLoad, bool varGetDetail, string varTransactionNo)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdLoanSetupNew);
                if (varFromPageLoad == false && varGetDetail == true)
                {
                    objWS_HR = new WS_MetaCube.WS_HR();

                    SQL_MyDataSet_Detail_Information = objWS_HR.Search_Detail_Information_LoanSetupNew(varEmployeeID, varFromDate, 
                        varToDate, varAuthorize, varMaxAmount, varMinAmount, varTransactionNo, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);


                    ViewState["hr_LoanSetupNew_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["hr_LoanSetupNew_DataSet_new"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception)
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
            (ViewState["hr_LoanSetupNew_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            (ViewState["hr_LoanSetupNew_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            (ViewState["hr_LoanSetupNew_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(1);
            (ViewState["hr_LoanSetupNew_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(6);

            dt = (ViewState["hr_LoanSetupNew_DataSet"] as DataSet).Tables[0].Copy();

            string FileName = "LoanSetupNew";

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

        protected void grdLoanSetupNew_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdLoanSetupNew_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdEmployeeCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdLoanSetupNew_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdLoanSetupNew.ID);// ""


                ((e.Item as GridEditableItem)[pconst_grdLoanSetupNew_AuthorizeByCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdLoanSetupNew_AuthorizeByCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtAuthorizeBy_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdLoanSetupNew_AuthorizeByCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdLoanSetupNew_AuthorizeByCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdLoanSetupNew.ID);// ""


                ((e.Item as GridEditableItem)[pconst_grdLoanSetupNew_PaymentRouteID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdLoanSetupNew_PaymentRouteID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbPaymentRoute_SelectedIndexChanged);

                ((e.Item as GridEditableItem)[pconst_grdLoanSetupNew_PaymentTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdLoanSetupNew_PaymentTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbPaymentType_SelectedIndexChanged);

                //((e.Item as GridEditableItem)[pconst_grdLoanSetupNew_SalaryHeadCode].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdLoanSetupNew_SalaryHeadCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdSalaryHeadCode_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, ((e.Item as GridEditableItem)[pconst_grdLoanSetupNew_SalaryHeadCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdLoanSetupNew_SalaryHeadCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdLoanSetupNew.ID);// ""

                ((e.Item as GridEditableItem)[pconst_grdLoanSetupNew_BankCashCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdLoanSetupNew_BankCashCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtBankCashCode_TextChanged);

            
                RadDatePicker dtpkr = ((e.Item as GridEditableItem)[pconst_grdLoanSetupNew_LoanDate].Controls[0] as RadDatePicker);
                dtpkr.AutoPostBack = true;
                dtpkr.SelectedDateChanged += new Telerik.Web.UI.Calendar.SelectedDateChangedEventHandler(dtpLoanDate_SelectedDateChanged);


                if (((e.Item as GridEditableItem)[pconst_grdLoanSetupNew_PaymentRouteID].Controls[0] as RadComboBox).Text == Convert.ToString(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, ((e.Item as GridEditableItem)[pconst_grdLoanSetupNew_BankCashCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdLoanSetupNew_BankCashCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdLoanSetupNew.ID);
                }
                else if (((e.Item as GridEditableItem)[pconst_grdLoanSetupNew_PaymentRouteID].Controls[0] as RadComboBox).Text == Convert.ToString(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, ((e.Item as GridEditableItem)[pconst_grdLoanSetupNew_BankCashCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdLoanSetupNew_BankCashCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdLoanSetupNew.ID);
                }
            }
            //Below code has been added by Amit on 29-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if (Convert.ToBoolean((ViewState["Page_hr_LoanSetupNew_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }

                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);

                    throw;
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_LoanSetupNew_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdLoanSetupNew.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_LoanSetupNew].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdLoanSetupNew.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_LoanSetupNew].Rows[e.Item.ItemIndex];
                        }
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);
                    if (DataSet_Row[pconst_grdLoanSetupNew_LoanID].ToString() == "0")
                    {
                        DataSet_Row[pconst_grdLoanSetupNew_IsLoanProcessed] = "False";
                        DataSet_Row[pconst_grdLoanSetupNew_StatusID] = "0";
                    }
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
                                if (e.Item.OwnerGridID == grdLoanSetupNew.ID)
                                {
                                    DataSet_Row[pconst_grdLoanSetupNew_Delete] = false;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_LoanSetupNew].Rows.Add(DataSet_Row);
                                }

                                ViewState["hr_LoanSetupNew_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdLoanSetupNew.ID)
                                {
                                    DataSet_Row[pconst_grdLoanSetupNew_Edit] = true;
                                }
                                ViewState["hr_LoanSetupNew_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdLoanSetupNew.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_LoanSetupNew_DataSet"];
                    if (e.Item.OwnerGridID == grdLoanSetupNew.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_LoanSetupNew].Rows[e.Item.ItemIndex][pconst_grdLoanSetupNew_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_LoanSetupNew].Rows[e.Item.ItemIndex][pconst_grdLoanSetupNew_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_hr_LoanSetupNew].Rows[e.Item.ItemIndex][pconst_grdLoanSetupNew_Delete].ToString()));
                        ViewState["hr_LoanSetupNew_DataSet"] = SQL_MyDataSet_Detail_Information;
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
                if (varColumnUniqueName == pconst_grdLoanSetupNew_RequestDate)
                {
                    ajxmngr.Alert("Please provide Request Date");//Srinivas
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLoanSetupNew, varItemIndex, pconst_grdLoanSetupNew_RequestDate);
                }

                if (varColumnUniqueName == pconst_grdLoanSetupNew_LoanDate)
                {
                    ajxmngr.Alert("Please provide TransactionDate ");//rupesh
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLoanSetupNew, varItemIndex, pconst_grdLoanSetupNew_LoanDate);
                }

                if (varColumnUniqueName == pconst_grdLoanSetupNew_EmployeeCode)
                {
                    ajxmngr.Alert("Please provide Employee Code.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLoanSetupNew, varItemIndex, pconst_grdLoanSetupNew_EmployeeCode);
                }

                if (varColumnUniqueName == pconst_grdLoanSetupNew_IssueDate)
                {
                    ajxmngr.Alert("Please provide Issue Date.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLoanSetupNew, varItemIndex, pconst_grdLoanSetupNew_IssueDate);
                }

                if (varColumnUniqueName == pconst_grdLoanSetupNew_LoanAmount)
                {
                    ajxmngr.Alert("Please provide Loan Amount.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLoanSetupNew, varItemIndex, pconst_grdLoanSetupNew_LoanAmount);
                }
                if (varColumnUniqueName == pconst_grdLoanSetupNew_InterestInPercent)
                {
                    ajxmngr.Alert("Please provide Interest %.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLoanSetupNew, varItemIndex, pconst_grdLoanSetupNew_InterestInPercent);
                }

                if (varColumnUniqueName == pconst_grdLoanSetupNew_DeductingAmt)
                {
                    ajxmngr.Alert("Please provide Deducting Amount");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLoanSetupNew, varItemIndex, pconst_grdLoanSetupNew_DeductingAmt);
                }

                if (varColumnUniqueName == pconst_grdLoanSetupNew_PaymentRouteID)
                {
                    ajxmngr.Alert("Please provide Payment Route.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLoanSetupNew, varItemIndex, pconst_grdLoanSetupNew_PaymentRouteID);
                }
                if (varColumnUniqueName == pconst_grdLoanSetupNew_BankCashCode)
                {
                    ajxmngr.Alert("Please provide Bank/Cash Code.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLoanSetupNew, varItemIndex, pconst_grdLoanSetupNew_BankCashCode);
                }
                if (varColumnUniqueName == pconst_grdLoanSetupNew_PaymentTypeID)
                {
                    ajxmngr.Alert("Please provide Payment Type.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLoanSetupNew, varItemIndex, pconst_grdLoanSetupNew_PaymentTypeID);
                }
                if (varColumnUniqueName == pconst_grdLoanSetupNew_SalaryHeadCode)
                {
                    ajxmngr.Alert("Please provide Salary Head.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLoanSetupNew, varItemIndex, pconst_grdLoanSetupNew_SalaryHeadCode);
                }
                if (varColumnUniqueName == pconst_grdLoanSetupNew_AuthorizeByCode)
                {
                    ajxmngr.Alert("Please provide Authorize By Code.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLoanSetupNew, varItemIndex, pconst_grdLoanSetupNew_AuthorizeByCode);
                }
                if (varColumnUniqueName == pconst_grdLoanSetupNew_Reason)
                {
                    ajxmngr.Alert("Please provide Reason.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLoanSetupNew, varItemIndex, pconst_grdLoanSetupNew_Reason);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(" Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

            }
        }

        protected void grdLoanSetupNew_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdLoanSetupNew, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdLoanSetupNew);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdLoanSetupNew_Employee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdLoanSetupNew_AuthorizeBy].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdLoanSetupNew_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdLoanSetupNew_AuthorizeBy].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdLoanSetupNew_BankCash].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdLoanSetupNew_BankCash].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdLoanSetupNew_SalaryHeadCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdLoanSetupNew_SalaryHeadCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item["Status"].Controls[0] as TextBox).ReadOnly = true;
                (item["Status"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if ((item[pconst_grdLoanSetupNew_SalaryHeadCode].Controls[0] as TextBox).Text != "")
                {
                    if (Convert.ToInt32((item[pconst_grdLoanSetupNew_StatusID].Controls[0] as RadNumericTextBox).Text.ToString() == "" ? "0" : (item[pconst_grdLoanSetupNew_StatusID].Controls[0] as RadNumericTextBox).Text.ToString()) == 2)
                    {
                        (item[pconst_grdLoanSetupNew_AccountEffect].FindControl("TransactionNo") as LinkButton).Enabled = true;
                        //grdLoanSetupNew.Columns[4].Visible = true;
                        //grdLoanSetupNew.Columns[4].UniqueName = pconst_grdLoanSetupNew_AccountEffect.Remove(pconst_grdLoanSetupNew_AccountEffect.Length - 1);
                    }
                    else
                    {
                        (item[pconst_grdLoanSetupNew_AccountEffect].FindControl("TransactionNo") as LinkButton).Enabled = false;
                        //grdLoanSetupNew.Columns[4].Visible = false;
                    }
                }
                //srinivas//BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdLoanSetupNew, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox), (item[pconst_grdLoanSetupNew_Reason].Controls[0] as TextBox));
                /*srinivas*/
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdLoanSetupNew, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdLoanSetupNew_LoanDate].Controls[0] as RadDatePicker), (item[pconst_grdLoanSetupNew_Reason].Controls[0] as TextBox));


                if ((item[pconst_grdLoanSetupNew_IssueDate].Controls[0] as RadDatePicker).SelectedDate == null)
                {
                    if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Company))
                    {
                        (item[pconst_grdLoanSetupNew_IssueDate].Controls[0] as RadDatePicker).SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                    }
                    else
                    {
                        (item[pconst_grdLoanSetupNew_IssueDate].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate.Date;
                    }
                }

                if ((item[pconst_grdLoanSetupNew_LoanDate].Controls[0] as RadDatePicker).SelectedDate == null)
                {
                    (item[pconst_grdLoanSetupNew_LoanDate].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate.Date;

                }


                BL_Common.Grid_Common_Function.Set_ReceiptMode(item, Convert.ToByte((item[pconst_grdLoanSetupNew_PaymentRouteID].Controls[0] as RadComboBox).SelectedValue), pconst_grdLoanSetupNew_PaymentTypeID);
                Receipt_Grid_ColomnChange(item, Convert.ToByte((item[pconst_grdLoanSetupNew_PaymentRouteID].Controls[0] as RadComboBox).SelectedValue), Convert.ToByte((item[pconst_grdLoanSetupNew_PaymentTypeID].Controls[0] as RadComboBox).SelectedValue));

                if (Convert.ToInt32((item[pconst_grdLoanSetupNew_LoanID].Controls[0] as RadNumericTextBox).Text.ToString() == "" ? "0" : (item[pconst_grdLoanSetupNew_LoanID].Controls[0] as RadNumericTextBox).Text.ToString()) == 0)
                {
                    (item[pconst_grdLoanSetupNew_InterestInPercent].Controls[0] as RadNumericTextBox).Text = "1.75";
                }

                if (Convert.ToBoolean((item[pconst_grdLoanSetupNew_IsLoanProcessed].Controls[0] as TextBox).Text.ToString()) == true ||
                    Convert.ToInt32((item[pconst_grdLoanSetupNew_StatusID].Controls[0] as RadNumericTextBox).Text.ToString() == "" ? "0" : (item[pconst_grdLoanSetupNew_StatusID].Controls[0] as RadNumericTextBox).Text.ToString()) == 2)
                {
                    (item[pconst_grdLoanSetupNew_LoanDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdLoanSetupNew_RequestDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdLoanSetupNew_IssueDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdLoanSetupNew_LoanAmount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdLoanSetupNew_DeductingAmt].Controls[0] as RadNumericTextBox).ReadOnly = false;
                    (item[pconst_grdLoanSetupNew_PaymentRouteID].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdLoanSetupNew_PaymentTypeID].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdLoanSetupNew_InstrumentNumber].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdLoanSetupNew_InstrumentDate].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdLoanSetupNew_SalaryHeadCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdLoanSetupNew_AuthorizeByCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdLoanSetupNew_Reason].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdLoanSetupNew_BankCashCode].Controls[0] as TextBox).ReadOnly = true;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdLoanSetupNew_DeductingAmt].Controls[0] as RadNumericTextBox));
                }
                if (Convert.ToBoolean((item[pconst_grdLoanSetupNew_IsLoanProcessed].Controls[0] as TextBox).Text.ToString()) == true ||
                    Convert.ToInt32((item[pconst_grdLoanSetupNew_StatusID].Controls[0] as RadNumericTextBox).Text.ToString() == "" ? "0" : (item[pconst_grdLoanSetupNew_StatusID].Controls[0] as RadNumericTextBox).Text.ToString()) == 2
                    && Convert.ToDecimal((item[pconst_grdLoanSetupNew_BalanceAmt].Controls[0] as RadNumericTextBox).Text) == 0)
                {
                    (item[pconst_grdLoanSetupNew_DeductingAmt].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdLoanSetupNew_InterestInPercent].Controls[0] as RadNumericTextBox).ReadOnly = true;
                }

                if ((item["BankDate"].Controls[0] as RadDatePicker).SelectedDate != null)
                {
                    (item[pconst_grdLoanSetupNew_LoanDate].Controls[0] as RadDatePicker).Enabled = false;
                }
                else
                {
                    (item[pconst_grdLoanSetupNew_LoanDate].Controls[0] as RadDatePicker).Enabled = true;
                }
            }
        }

        protected void grdLoanSetupNew_ItemCommand(object source, GridCommandEventArgs e)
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
                        grdLoanSetupNew.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_LoanSetupNew_DataSet"];

                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdLoanSetupNew.EditItems.Count != 0) || (grdLoanSetupNew.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdLoanSetupNew.Rebind();
                    }
                }
            }
        }

        protected void grdLoanSetupNew_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdLoanSetupNew.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdLoanSetupNew, (ViewState["hr_LoanSetupNew_DataSet"] as DataSet).Tables[pconstDataSet_Table_hr_LoanSetupNew], pconst_grdLoanSetupNew_Edit, pconst_grdLoanSetupNew_Delete, i);

                }
                ViewState["Edit_Delete_Column"] = false;
            }
        }

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            // Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
            (byte)BL_Common.Common.Enum_SituationID.One, 0, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
            );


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

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdLoanSetupNew_EmployeeCode.ToString()), out My_DataRow);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdLoanSetupNew_EmployeeCode.ToString()), out My_DataRow,
           (byte)BL_Common.Common.Enum_SituationID.One, 0, 0
           , objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
           );

            (varGridEditableItem[pconst_grdLoanSetupNew_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdLoanSetupNew_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdLoanSetupNew_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox));
            }
            else
            {

                int varEmpID = Convert.ToInt32((varGridEditableItem[pconst_grdLoanSetupNew_EmployeeID].Controls[0] as RadNumericTextBox).Text);
                DateTime varIssueDate = Convert.ToDateTime((varGridEditableItem[pconst_grdLoanSetupNew_IssueDate].Controls[0] as RadDatePicker).SelectedDate);
                bool varIsExist;
                WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();

                if ((varGridEditableItem[pconst_grdLoanSetupNew_IssueDate].Controls[0] as RadDatePicker).SelectedDate == null)
                {
                    (varGridEditableItem[pconst_grdLoanSetupNew_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdLoanSetupNew_Employee].Controls[0] as TextBox).Text = "";
                    ajxmngr.Alert("Pleas provide IssueDate");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdLoanSetupNew_IssueDate].Controls[0] as RadDatePicker));
                }
                else
                {
                    string ErrorMsg = "";
                    varIsExist = new BL_Common.Form_Common_Method().IsBalanceAmountExist(varEmpID, varIssueDate, 0, out ErrorMsg);
                    if (ErrorMsg == "")
                    {


                        if (varIsExist == true)
                        {
                            string varEmpCode = (varGridEditableItem[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox).Text;
                            (varGridEditableItem[pconst_grdLoanSetupNew_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                            (varGridEditableItem[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox).Text = "";
                            (varGridEditableItem[pconst_grdLoanSetupNew_Employee].Controls[0] as TextBox).Text = "";
                            ajxmngr.Alert("Cannot be issued Loan amount until previous loan amount get cleared for '" + varEmpCode + "'");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox));
                        }
                        else
                        {
                            int varSalaryHeadId;
                            string varSalaryHeadCode;
                            bool varIsTransactionExist;

                            BL_Common.Form_Common_Method.IsTrasactionIn_SalaryHeadSetup(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetupNew), out varSalaryHeadId, out varSalaryHeadCode, out varIsTransactionExist);
                            if (varIsTransactionExist == false)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox));
                                ajxmngr.Alert("Please add Salary Head Code in Salary Head Setup form for 'Employee Loan' form.");
                            }
                            else
                            {
                                (varGridEditableItem[pconst_grdLoanSetupNew_SalaryHeadID].Controls[0] as RadNumericTextBox).Text = Convert.ToString(varSalaryHeadId);
                                (varGridEditableItem[pconst_grdLoanSetupNew_SalaryHeadCode].Controls[0] as TextBox).Text = varSalaryHeadCode;
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdLoanSetupNew_LoanAmount].Controls[0] as RadNumericTextBox));
                            }
                        }
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdLoanSetupNew_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                        (varGridEditableItem[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox).Text = "";
                        (varGridEditableItem[pconst_grdLoanSetupNew_Employee].Controls[0] as TextBox).Text = "";
                        ajxmngr.Alert(ErrorMsg);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox));
                    }
                }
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
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdLoanSetupNew_AuthorizeByCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdLoanSetupNew_AuthorizeByID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdLoanSetupNew_AuthorizeByCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdLoanSetupNew_AuthorizeBy].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdLoanSetupNew_AuthorizeByID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdLoanSetupNew_AuthorizeByCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdLoanSetupNew_Reason].Controls[0] as TextBox));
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetupNew);
                        hdfSoftwareSubComponentID.Value = "";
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


                                    //


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdLoanSetupNew.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdLoanSetupNew_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdLoanSetupNew_EmployeeCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_EmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_Employee].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            int varSalaryHeadId;
                                                            string varSalaryHeadCode;
                                                            bool varIsTransactionExist;
                                                            BL_Common.Form_Common_Method.IsTrasactionIn_SalaryHeadSetup(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetupNew), out varSalaryHeadId, out varSalaryHeadCode, out varIsTransactionExist);

                                                            if (varIsTransactionExist == false)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox));
                                                                ajxmngr.Alert("Please add Salary Head Code in Salary Head Setup form for 'Employee Loan' form.");
                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_SalaryHeadID].Controls[0] as RadNumericTextBox).Text = Convert.ToString(varSalaryHeadId);
                                                                ((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_SalaryHeadCode].Controls[0] as TextBox).Text = varSalaryHeadCode;
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_LoanAmount].Controls[0] as RadNumericTextBox));
                                                            }

                                                        }
                                                    }
                                                    else if (varSearchComponent[2].ToString() == pconst_grdLoanSetupNew_AuthorizeByCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_AuthorizeByID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_AuthorizeByCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_AuthorizeBy].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_AuthorizeByID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_AuthorizeByCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_Reason].Controls[0] as TextBox));
                                                        }
                                                    }

                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeID);
                                                varControlArrayList.Add(txtEmployeeCode);
                                                varControlArrayList.Add(txtEmployeeDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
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


                                    //



                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetupNew:
                                        if (varSearchComponent[2].ToString() == txtTransactionNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfLoanID);
                                            varControlArrayList.Add(txtTransactionNo);
                                            varControlArrayList.Add(null);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfLoanID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNo);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdLoanSetupNew.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdLoanSetupNew_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdLoanSetupNew_EmployeeCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_EmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_Employee].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            int varSalaryHeadId;
                                                            string varSalaryHeadCode;
                                                            bool varIsTransactionExist;
                                                            BL_Common.Form_Common_Method.IsTrasactionIn_SalaryHeadSetup(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetupNew), out varSalaryHeadId, out varSalaryHeadCode, out varIsTransactionExist);

                                                            if (varIsTransactionExist == false)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox));
                                                                ajxmngr.Alert("Please add Salary Head Code in Salary Head Setup form for 'Employee Loan' form.");
                                                            }
                                                            else
                                                            {
                                                                ((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_SalaryHeadID].Controls[0] as RadNumericTextBox).Text = Convert.ToString(varSalaryHeadId);
                                                                ((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_SalaryHeadCode].Controls[0] as TextBox).Text = varSalaryHeadCode;
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_LoanAmount].Controls[0] as RadNumericTextBox));
                                                            }

                                                        }
                                                    }
                                                    else if (varSearchComponent[2].ToString() == pconst_grdLoanSetupNew_AuthorizeByCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_AuthorizeByID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_AuthorizeByCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_AuthorizeBy].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_AuthorizeByID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_AuthorizeByCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_Reason].Controls[0] as TextBox));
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
                                                if (varSearchComponent_Grid[2] == grdLoanSetupNew.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdLoanSetupNew_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdLoanSetupNew_BankCashCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_BankID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_BankCashCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_BankCash].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_BankID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_BankCashCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_PaymentTypeID].Controls[0] as RadComboBox));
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
                                                if (varSearchComponent_Grid[2] == grdLoanSetupNew.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdLoanSetupNew_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdLoanSetupNew_BankCashCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_CashID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_BankCashCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_BankCash].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_CashID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_BankCashCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_AuthorizeByCode].Controls[0] as TextBox));
                                                        }
                                                    }

                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead:
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdLoanSetupNew_Row"];
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent[2].ToString() == pconst_grdLoanSetupNew_SalaryHeadCode.Replace("#", ""))
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_SalaryHeadID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_SalaryHeadCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    hdfSoftwareSubComponentID.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_SalaryHeadID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_SalaryHeadCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_AuthorizeByCode].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                        }

                                        Session["grdLoanSetupNew_Row"] = null;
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
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdLoanSetupNew_Row"];
            ViewState["ImageButtonClicked"] = true;
          

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (varGridSearchComponent[3].IndexOf("%23") != -1)
                {
                    if (varGridSearchComponent[3].Remove(varGridSearchComponent[3].IndexOf("%23")) == pconst_grdLoanSetupNew_EmployeeCode.Remove(pconst_grdLoanSetupNew_EmployeeCode.IndexOf("#"))
                    && Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                    {
                        txtgrdEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox), e);
                    }

                    if (varGridSearchComponent[3].IndexOf("%23") != -1 &&
                        varGridSearchComponent[3].Remove(varGridSearchComponent[3].IndexOf("%23")) == pconst_grdLoanSetupNew_AuthorizeByCode.Remove(pconst_grdLoanSetupNew_AuthorizeByCode.IndexOf("#")) && Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                    {
                        txtAuthorizeBy_TextChanged(((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_AuthorizeByCode].Controls[0] as TextBox), e);
                    }
                    if (varGridSearchComponent[3].Remove(varGridSearchComponent[3].IndexOf("%23")) == pconst_grdLoanSetupNew_SalaryHeadCode.Remove(pconst_grdLoanSetupNew_SalaryHeadCode.IndexOf("#")) && Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead))
                    {
                        txtgrdSalaryHeadCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_SalaryHeadCode].Controls[0] as TextBox), e);
                    }

                }
                else
                {
                    if ((varGridSearchComponent[3] == pconst_grdLoanSetupNew_BankCashCode) && Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails))
                    {
                        txtBankCashCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_BankCashCode].Controls[0] as TextBox), e);
                    }
                    if ((varGridSearchComponent[3] == pconst_grdLoanSetupNew_BankCashCode) && Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail))
                    {
                        txtBankCashCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdLoanSetupNew_BankCashCode].Controls[0] as TextBox), e);
                    }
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
                        varID = objWS_HR.Hr_MLoanSetupNew_Save_Information(Session, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (ViewState["hr_LoanSetupNew_DataSet"] as DataSet), false);
                        if (varID == 0)
                        {
                            //string Employee = (ViewState["hr_LoanSetupNew_DataSet"] as DataSet).Tables[0].Rows[0]["EmployeeID"].ToString();
                            //Set_Grid_Value_From_DataSet_LoanSetupNew(Convert.ToInt32(Employee == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Employee),
                            //Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate), Convert.ToInt32(hdfAuthorizeByID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizeByID.Value), Convert.ToDecimal(txtMaxAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxAmount.Text), Convert.ToDecimal(txtMinAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinAmount.Text), false, true);

                            Set_Grid_Value_From_DataSet_LoanSetupNew(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                            Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate), Convert.ToInt32(hdfAuthorizeByID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizeByID.Value), Convert.ToDecimal(txtMaxAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxAmount.Text), Convert.ToDecimal(txtMinAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinAmount.Text), false, true
                            , txtTransactionNo.Text);

                            ajxmngr.Alert("Record Saved Successfully");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
                        }
                        else
                        {
                            ajxmngr.Alert("Failed !");
                        }
                        lnkbtnViewErrorDetails.Visible = false;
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
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_LoanSetupNew_DataSet"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if ((grdLoanSetupNew.EditItems.Count != 0) || (grdLoanSetupNew.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLoanSetupNew);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["hr_LoanSetupNew_DataSet"] as DataSet).Tables[pconstDataSet_Table_hr_LoanSetupNew], pconst_grdLoanSetupNew_LoanID, pconst_grdLoanSetupNew_Delete, false) == false)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLoanSetupNew);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdLoanSetupNew, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["hr_LoanSetupNew_DataSet"] as DataSet).Tables[0], 0, 1, false, 9) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLoanSetupNew);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                decimal varAllColGrdAmount = 0;
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdLoanSetupNew_Delete]) == false)
                    {
                        varAllColGrdAmount = varAllColGrdAmount + Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanAmount"]);
                    }
                }
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdLoanSetupNew_Delete]) == false)
                    {
                        DateTime varIssueDate = (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssueDate"]));
                        int varEmpID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString()));

                        if ((Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RequestDate"])) > varIssueDate)
                        {
                            ajxmngr.Alert("Request Date cannot be greater than Issue Date.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdLoanSetupNew, i, pconst_grdLoanSetupNew_RequestDate, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsLoanProcessed"]) == true && Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BalanceAmt"]) != 0)
                        {
                            if ((Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeductingAmt"])) > (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BalanceAmt"])))
                            {
                                ajxmngr.Alert("Deducting Amount cannot be greater than Balance Amount.");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdLoanSetupNew, i, pconst_grdLoanSetupNew_DeductingAmt, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        else
                        {
                            if ((Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeductingAmt"])) > (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanAmount"])))
                            {
                                ajxmngr.Alert("Deducting Amount cannot be greater than Loan Amount.");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdLoanSetupNew, i, pconst_grdLoanSetupNew_DeductingAmt, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                        if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee),
                               varEmpID, objLogin_Information.LoginReferenceID, 0, 0, 0, 0, objLogin_Information.LocalCurrencyID, 0,
                               Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssueDate"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssueDate"].ToString())),
                               Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Loan), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                             0
) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                        {
                            ajxmngr.Alert("General Ledger Account is not available for : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeCode"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLoanSetupNew, i, pconst_grdLoanSetupNew_EmployeeCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }


                        DateTime varLastProcessedDate;
                        string varErrorMsg = "";

                        varLastProcessedDate = new BL_Common.Form_Common_Method().Get_EmployeeLastSalaryProcessedDate(varEmpID, out varErrorMsg);

                        if (varErrorMsg == "")
                        {
                            if ((Convert.ToInt32(varIssueDate.Month) < Convert.ToInt32(varLastProcessedDate.Month)) && (Convert.ToInt32(varIssueDate.Year) < Convert.ToInt32(varLastProcessedDate.Year)))
                            {
                                ajxmngr.Alert("Issue Date Cannot be less than Last Salary Processed Date:" + CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(varLastProcessedDate.Month) + " " + Convert.ToString(varLastProcessedDate.Year));
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLoanSetupNew, i, pconst_grdLoanSetupNew_IssueDate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        else
                        {
                            ajxmngr.Alert(varErrorMsg);
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLoanSetupNew, i, pconst_grdLoanSetupNew_IssueDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }


                        objWS_Account = new WS_DentaSoft.WS_Account();
                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentRoute"].ToString()) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                        {
                            //varTotalBankCashClosingAmount = objWS_Account.Acc_MGeneralLedgerAccount_Get_Ledger_Opening_Closing(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition),
                            //    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankID"].ToString()), objLogin_Information.LoginCompanyID, objLogin_Information.LoginCompanyChartOfAccountID,
                            //    Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssueDate"].ToString())), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One));

                            //varBankCreditLimit = objWS_Account.FI_ACC_MBankDetails_CreditLimit(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankID"].ToString()));

                            //decimal varBankBalance = varTotalBankCashClosingAmount + varBankCreditLimit;
                            //if (Convert.ToDecimal(Convert.ToString(varAllColGrdAmount) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, Convert.ToString(varAllColGrdAmount))) > (varTotalBankCashClosingAmount + varBankCreditLimit))
                            //{
                            //    ajxmngr.Alert("System Will Not Allow To Save Record As Selected Bank/Cash Account Does Not have Sufficient Balance For Payment Total Amount is " + Math.Round(varBankBalance, 2));
                            //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdLoanSetupNew, i, pconst_grdLoanSetupNew_LoanAmount, true);
                            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //}
                        }
                        else
                        {
                            //varTotalBankCashClosingAmount = objWS_Account.Acc_MGeneralLedgerAccount_Get_Ledger_Opening_Closing(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition),
                            //    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CashID"]), objLogin_Information.LoginCompanyID, objLogin_Information.LoginCompanyChartOfAccountID,
                            //    Convert.ToByte(objLogin_Information.LocalCurrencyID), 0, Convert.ToByte(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Cash), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssueDate"].ToString())), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));

                            ////decimal varBankBalance = varTotalBankCashClosingAmount + varBankCreditLimit;
                            //if (Convert.ToDecimal(Convert.ToString(varAllColGrdAmount) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, Convert.ToString(varAllColGrdAmount))) > (varTotalBankCashClosingAmount + varBankCreditLimit))
                            //{
                            //    ajxmngr.Alert(("System Will Not Allow To Save Record As Selected Bank/Cash Account Does Not have Sufficient Balance For Payment Total Amount is" + Math.Round(varTotalBankCashClosingAmount, 2)));
                            //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdLoanSetupNew, i, pconst_grdLoanSetupNew_LoanAmount, true);
                            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //}
                        }


                        if (Convert.ToBoolean(ViewState["btnProcessClicked"]) == true || Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StatusID"]) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Authorize))
                        {
                            if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit) ||
                                (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Demand_Draft)) ||
                                (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentTypeID"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque)))
                            {

                                if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdLoanSetupNew_PaymentRouteID]) == 0)
                                {
                                    ajxmngr.Alert("Please Provide Payment Route.");
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdLoanSetupNew, i, pconst_grdLoanSetupNew_PaymentRouteID, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }


                                if (Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdLoanSetupNew_BankCashCode]) == "")
                                {
                                    ajxmngr.Alert("Please Provide Bank/Cash Code.");
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdLoanSetupNew, i, pconst_grdLoanSetupNew_BankCashCode, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                                if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdLoanSetupNew_PaymentTypeID]) == 0)
                                {
                                    ajxmngr.Alert("Please Provide Payment Type.");
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdLoanSetupNew, i, pconst_grdLoanSetupNew_PaymentTypeID, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdLoanSetupNew_InstrumentNumber].ToString() == "")
                                {
                                    ajxmngr.Alert("Please Provide Instrument Number.");
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdLoanSetupNew, i, pconst_grdLoanSetupNew_InstrumentNumber, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                if (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdLoanSetupNew_InstrumentDate].ToString() == "" ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdLoanSetupNew_InstrumentDate])) == objLogin_Information.NullDate)
                                {
                                    ajxmngr.Alert("Please provide Instrument Date.");
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdLoanSetupNew, i, pconst_grdLoanSetupNew_InstrumentDate, true);
                                    // BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdLoanSetupNew, i, pconst_grdLoanSetupNew_InstrumentDate, "InstrumentDate", true);                                
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }

                            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdLoanSetupNew_PaymentRouteID]) == 0)
                            {
                                ajxmngr.Alert("Please Provide Payment Route.");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdLoanSetupNew, i, pconst_grdLoanSetupNew_PaymentRouteID, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            int varReturnValue = 0;
                            varReturnValue = objWS_Account.hr_TEmployeeAdvance_Loan_SavingValidations(
                           Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentRoute"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentRoute"].ToString()),
                           Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CashID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CashID"]),
                           objLogin_Information.LoginOrganizationUnitID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString()),
                           objLogin_Information.LoginCompanyID,
                           Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"].ToString()),
                           Convert.ToByte(objLogin_Information.LocalCurrencyID),
                           Convert.ToByte(BL_Common.Common.Enum_Auto_common_onetimeregular.Regular),
                           Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssueDate"].ToString() == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IssueDate"].ToString()))),
                          0
);

                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive:
                                    {

                                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentRoute"].ToString()) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                                        {
                                            ajxmngr.Alert("System Will Not Allow To Save As Bank/Cash Account Is Not Defined Or It Is Not Available In Login Company");
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdLoanSetupNew, i, pconst_grdLoanSetupNew_BankCashCode, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                        }
                                        else
                                        {
                                            ajxmngr.Alert("System Will Not Allow To Save As Bank/Cash Account Is Not Defined Or It Is Not Available In Login Company");
                                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdLoanSetupNew, i, pconst_grdLoanSetupNew_BankCashCode, true);
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                        }

                                    }
                            }
                        }

                    }
                    else
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdLoanSetupNew_Delete]) == true &&
                            Convert.ToBoolean(ViewState["btnProcessClicked"]) == true)
                        {
                            ajxmngr.Alert("To delete record click on Save button.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdLoanSetupNew, i, pconst_grdLoanSetupNew_RequestDate, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdLoanSetupNew_Delete]) == true &&
                        //    Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StatusID"]) == Convert.ToInt32(BL_Common.Common.Enum_Common_Status.Authorize))

                        //{
                        //    ajxmngr.Alert("Authorize record cannot be delete.");
                        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdLoanSetupNew, i, pconst_grdLoanSetupNew_RequestDate, true);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                        //added by rupesh
                       if (BL_Common.Form_Common_Method.fn_check_LoanProcess_HR_TLoanSetupNew(
                       Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString()),
                       Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LoanID"].ToString())))
                        {
                            ajxmngr.Alert("Salary Process Done For This Transaction So Cannot Be Delete.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdLoanSetupNew, i, pconst_grdLoanSetupNew_RequestDate, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                   

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLoanSetupNew);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void dsPaymentRouteID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsReceiptRouteID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, objLogin_Information.LoginLanguageID, true);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPaymentRouteID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, objLogin_Information.LoginLanguageID, true, 1);

        }

        protected void cmbPaymentRoute_SelectedIndexChanged(object sender, EventArgs e)
        {

            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;
            BL_Common.Grid_Common_Function.Set_ReceiptType(item, Convert.ToByte((item[pconst_grdLoanSetupNew_PaymentRouteID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdLoanSetupNew_PaymentRouteID].Controls[0] as RadComboBox).SelectedValue), pconst_grdLoanSetupNew_PaymentTypeID);

            Receipt_Grid_ColomnChange(item, Convert.ToByte((sender as RadComboBox).SelectedValue), Convert.ToByte((item[pconst_grdLoanSetupNew_PaymentTypeID].Controls[0] as RadComboBox).SelectedValue));

            (item[pconst_grdLoanSetupNew_InstrumentNumber].Controls[0] as TextBox).Text = "";
            (item[pconst_grdLoanSetupNew_InstrumentDate].Controls[0] as RadDatePicker).SelectedDate = null;

            if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                (item[pconst_grdLoanSetupNew_PaymentTypeID].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque).ToString();
                (item[pconst_grdLoanSetupNew_InstrumentNumber].Controls[0] as TextBox).Enabled = true;
                (item[pconst_grdLoanSetupNew_InstrumentNumber].Controls[0] as TextBox).ReadOnly = false;
                (item[pconst_grdLoanSetupNew_InstrumentDate].Controls[0] as RadDatePicker).Enabled = true;
            }
            else if (Convert.ToByte((sender as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                (item[pconst_grdLoanSetupNew_PaymentTypeID].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash).ToString();
            }
            else
            {
                (item[pconst_grdLoanSetupNew_PaymentTypeID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

            }
            if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdLoanSetupNew_BankCashCode].Controls[0] as TextBox));
            }
            (item[pconst_grdLoanSetupNew_BankCashCode].Controls[0] as TextBox).Text = "";
            (item[pconst_grdLoanSetupNew_BankCash].Controls[0] as TextBox).Text = "";
            (item[pconst_grdLoanSetupNew_BankID].Controls[0] as RadNumericTextBox).Text = "0";
            (item[pconst_grdLoanSetupNew_CashID].Controls[0] as RadNumericTextBox).Text = "0";
        }

        private void Receipt_Grid_ColomnChange(GridEditableItem item, byte varReceiptRouteID, byte varReceiptModeID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varReceiptRouteID == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, (item[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdLoanSetupNew_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdLoanSetupNew.ID);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, ((item as GridEditableItem)[pconst_grdLoanSetupNew_BankCashCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdLoanSetupNew_BankCashCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdLoanSetupNew.ID);
                if (varReceiptModeID == 0)
                {
                    (item[pconst_grdLoanSetupNew_PaymentTypeID].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque).ToString();
                }
                //if (varReceiptModeID != Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
                //{
                //    (item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).ReadOnly = false;

                //    (item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_InstrumentDate].UniqueName].Controls[0] as RadDatePicker).Enabled = true;

                //    //(item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_BankCashCode].UniqueName].Controls[0] as TextBox).ReadOnly = false;
                //    //(item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_BankCash].UniqueName].Controls[0] as TextBox).ReadOnly = false;
                //}
                //else
                //{
                //    (item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                //    (item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_InstrumentDate].UniqueName].Controls[0] as RadDatePicker).Enabled = false;
                //    (item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).Text = "";
                //    (item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_InstrumentDate].UniqueName].Controls[0] as RadDatePicker).SelectedDate = null;

                //    //(item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_BankCashCode].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                //    //(item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_BankCash].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                //    //(item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_BankID].UniqueName].Controls[0] as RadNumericTextBox).Text = "0";
                //    //(item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_CashID].UniqueName].Controls[0] as RadNumericTextBox).Text = "0";
                //    //(item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_BankCashCode].UniqueName].Controls[0] as TextBox).Text = "";
                //    //(item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_BankCash].UniqueName].Controls[0] as TextBox).Text = "";
                //}

            }
            else if (varReceiptRouteID == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, (item[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdLoanSetupNew_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdLoanSetupNew.ID);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, ((item as GridEditableItem)[pconst_grdLoanSetupNew_BankCashCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdLoanSetupNew_BankCashCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, item.ItemIndex, grdLoanSetupNew.ID);
                if (varReceiptModeID == 0)
                {
                    (item[pconst_grdLoanSetupNew_PaymentTypeID].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash).ToString();
                }


                (item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).ReadOnly = true;

                (item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_InstrumentDate].UniqueName].Controls[0] as RadDatePicker).Enabled = false;
                (item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_InstrumentNumber].UniqueName].Controls[0] as TextBox).Text = "";
                (item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_InstrumentDate].UniqueName].Controls[0] as RadDatePicker).SelectedDate = null;


                //(item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_BankCashCode].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                //(item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_BankCash].UniqueName].Controls[0] as TextBox).ReadOnly = true;
                //(item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_BankID].UniqueName].Controls[0] as RadNumericTextBox).Text = "0";
                //(item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_CashID].UniqueName].Controls[0] as RadNumericTextBox).Text = "0";
                //(item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_BankCashCode].UniqueName].Controls[0] as TextBox).Text = "";
                //(item[grdLoanSetupNew.Columns[pconst_grdLoanSetupNew_ColIndex_BankCash].UniqueName].Controls[0] as TextBox).Text = "";
            }
        }

        protected void cmbPaymentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;
            //if (Convert.ToByte((sender as RadComboBox).SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit))
            //{
            //    (item[pconst_grdLoanSetupNew_InstrumentNumber].Controls[0] as TextBox).ReadOnly = false;

            //    (item[pconst_grdLoanSetupNew_InstrumentDate].Controls[0] as RadDatePicker).Enabled = true;
            //}
            //else
            //{
            //    (item[pconst_grdLoanSetupNew_InstrumentNumber].Controls[0] as TextBox).ReadOnly = true;

            //    (item[pconst_grdLoanSetupNew_InstrumentDate].Controls[0] as RadDatePicker).Enabled = false;

            //    (item[pconst_grdLoanSetupNew_InstrumentNumber].Controls[0] as TextBox).Text = "";

            //    (item[pconst_grdLoanSetupNew_InstrumentDate].Controls[0] as RadDatePicker).SelectedDate = null;
            //}
            if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }
            else if ((sender as RadComboBox).Text != Convert.ToString(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdLoanSetupNew_InstrumentNumber].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdLoanSetupNew_SalaryHeadCode].Controls[0] as TextBox));
            }
        }

        protected void txtgrdSalaryHeadCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdLoanSetupNew_SalaryHeadCode.ToString()), out My_DataRow);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, (sender as TextBox).Text.ToString(), true, true, pconst_grdLoanSetupNew_SalaryHeadCode, out My_DataRow);

            (varGridEditableItem[pconst_grdLoanSetupNew_SalaryHeadID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdLoanSetupNew_SalaryHeadCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdLoanSetupNew_SalaryHeadID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdLoanSetupNew_SalaryHeadCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdLoanSetupNew_AuthorizeByCode].Controls[0] as TextBox));
            }
        }

        protected void lbl_ViewDocument_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varLoanID;
            string varEmpCode, varEmpDesc;
            varLoanID = Convert.ToInt32((item[pconst_grdLoanSetupNew_LoanID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdLoanSetupNew_LoanID].Controls[0] as RadNumericTextBox).Text);
            if (varLoanID == 0)
            {
                ajxmngr.Alert("Please save record first.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdLoanSetupNew_Reason].Controls[0] as TextBox));
                return;
            }
            varEmpCode = Convert.ToString((item[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox).Text);
            varEmpDesc = Convert.ToString((item[pconst_grdLoanSetupNew_Employee].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdLoanSetupNew_Employee].Controls[0] as TextBox).Text);

            int varModuleSoftwareSubComponentID = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetupNew);

            Page page = HttpContext.Current.CurrentHandler as Page;
            //"Open_PP_TDocuments(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "')"
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_PP_TDocuments(" + Convert.ToInt32(varLoanID) + " ,'" + varEmpCode.Trim().Replace("'", "\\'") + "','" + varEmpDesc.Replace("'", "\\'") + "','" + varModuleSoftwareSubComponentID + "','" + Convert.ToString("pg_hr_MLoanSetUpNew") + "','" + Convert.ToString(Guid.NewGuid()) + "')", true);

        }
        protected void txtBankCashCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;

            if (Convert.ToByte((varGridEditableItem[pconst_grdLoanSetupNew_PaymentRouteID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdLoanSetupNew_BankCashCode.ToString()), out My_DataRow, 0, 0, (sender as TextBox).Text.ToString(), false, true, 0, BL_Common.Common.Enum_SituationID.None);

                (varGridEditableItem[pconst_grdLoanSetupNew_BankID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdLoanSetupNew_BankCashCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdLoanSetupNew_BankCash].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            }
            else if (Convert.ToByte((varGridEditableItem[pconst_grdLoanSetupNew_PaymentRouteID].Controls[0] as RadComboBox).SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdLoanSetupNew_BankCashCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.ToString(), false, true, 0, BL_Common.Common.Enum_SituationID.None);

                (varGridEditableItem[pconst_grdLoanSetupNew_CashID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdLoanSetupNew_BankCashCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdLoanSetupNew_BankCash].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            }
            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdLoanSetupNew_BankID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdLoanSetupNew_BankCashCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdLoanSetupNew_PaymentTypeID].Controls[0] as RadComboBox));
            }
        }

        protected void lbl_LoanGuarantorDetail_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varLoanID, varEmpID;
            string varEmpCode, varEmpDesc;
            varLoanID = Convert.ToInt32((item[pconst_grdLoanSetupNew_LoanID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdLoanSetupNew_LoanID].Controls[0] as RadNumericTextBox).Text);
            if (varLoanID == 0)
            {
                ajxmngr.Alert("Please save record first.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdLoanSetupNew_Reason].Controls[0] as TextBox));
                return;
            }
            varEmpID = Convert.ToInt32((item[pconst_grdLoanSetupNew_EmployeeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdLoanSetupNew_EmployeeID].Controls[0] as RadNumericTextBox).Text);
            varEmpCode = Convert.ToString((item[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdLoanSetupNew_EmployeeCode].Controls[0] as TextBox).Text);
            varEmpDesc = Convert.ToString((item[pconst_grdLoanSetupNew_Employee].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdLoanSetupNew_Employee].Controls[0] as TextBox).Text);

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_LoanSetUp_Guarantor(" + varEmpID + "," + varLoanID + ",'" + varEmpCode + "','" + varEmpDesc + "');", true);
        }

        protected void lnkbtnDeductionDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();

            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int employeeID = 0;

            employeeID = Convert.ToInt32((item[pconst_grdLoanSetupNew_EmployeeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdLoanSetupNew_EmployeeID].Controls[0] as RadNumericTextBox).Text);
            DateTime dtIssueDate = new DateTime();
            dtIssueDate = Convert.ToDateTime((item[pconst_grdLoanSetupNew_IssueDate].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : (item[pconst_grdLoanSetupNew_IssueDate].Controls[0] as RadDatePicker).SelectedDate);


            DataSet SearchResult = new DataSet();
            lblDetails.Text = "Deduction Details  From " + dtIssueDate.ToString("MMM") + "," + dtIssueDate.Year + " for " + (item[pconst_grdLoanSetupNew_Employee].Controls[0] as TextBox).Text + " - Loan Amount: " + Convert.ToString(Math.Round(Convert.ToDecimal((item[pconst_grdLoanSetupNew_LoanAmount].Controls[0] as RadNumericTextBox).Text), 2));
            objWS_HR.View_MLoanSetupNew_DeductionDetails(
                    employeeID,
                    dtIssueDate,
                    out SearchResult);

            grdDeductionDetails.DataSource = SearchResult.Tables[0];
            grdDeductionDetails.DataBind();
            tltDeductionDetails.Show();
        }

        protected void btnProcess_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                ViewState["btnProcessClicked"] = true;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                int varID = 0;
                WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                try
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        varID = objWS_HR.Hr_MLoanSetupNew_Save_Information(Session, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (ViewState["hr_LoanSetupNew_DataSet"] as DataSet), true);
                        if (varID == 0)
                        {
                            Set_Grid_Value_From_DataSet_LoanSetupNew(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                               Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate), Convert.ToInt32(hdfAuthorizeByID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizeByID.Value), Convert.ToDecimal(txtMaxAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxAmount.Text), Convert.ToDecimal(txtMinAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinAmount.Text), false, true
                               , txtTransactionNo.Text);
                            ajxmngr.Alert("Record Saved Successfully");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
                        }
                        else
                        {
                            ajxmngr.Alert("Failed !");
                        }
                        lnkbtnViewErrorDetails.Visible = false;
                    }
                    ViewState["btnProcessClicked"] = false;
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    ViewState["btnProcessClicked"] = false;
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }

        //Start...Srinivas
        protected void btnAttached_Click(object sender, EventArgs e)
        {
            WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();


            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet ds_result = new DataSet();
            ViewState["Grid_Result"] = null;
            if ((ViewState["hr_LoanSetupNew_DataSet"] as DataSet) != null && (ViewState["hr_LoanSetupNew_DataSet"] as DataSet).Tables[0].Rows.Count > 0)
            {
                ajxmngr.Alert("Cannot be upload file in screen edit mode");
                return;
            }

            if (fuBtnUpload.HasFile == true)
            {
                string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                if (varFileExt.ToLower() == ".xls" || varFileExt.ToLower() == ".xlsx")
                {
                    string strFileName = fuBtnUpload.FileName;
                    string strFileType = varFileExt;
                    string strNewPath = string.Empty;

                    if (varFileExt.ToLower() == ".xls")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 4) != "EmployeeLoanDetails")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xlsx")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "EmployeeLoanDetails")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xls")
                    {
                        strFileType = ".xls";//".xlsx";
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xls";// ".xlsx";
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    else if (varFileExt.ToLower() == ".xlsx")
                    {
                        strFileType = ".xlsx";//".xlsx";
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xlsx";// ".xlsx";
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    else
                    {
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }



                    ViewState["strFileType"] = strFileType;
                    ViewState["strNewPath"] = strNewPath;

                    ds_result = objWS_HR.HR_TEmployeeLoan_Import_Information(
                                (ViewState["strFileType"].ToString()), ViewState["strNewPath"].ToString(),
                                 Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee),
                                  Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition),
                                  Convert.ToInt32(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Advance),
                                   Convert.ToInt32(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Bank),
                                  Convert.ToInt32(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Cash),
                                  objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginCompanyID,
                                  objLogin_Information.LoginUserID
                               );


                    if (ds_result != null && ds_result.Tables[0].Rows.Count > 0)
                    {
                        if (ds_result == null || ds_result.Tables[1].Rows.Count == 0)
                        {
                            ViewState["hr_LoanSetupNew_DataSet"] = ds_result;
                            ViewState["hr_LoanSetupNew_DataSet_Original"] = ds_result.Copy();
                            BL_Common.Grid_Common_Function.Clear_Grid(grdLoanSetupNew);
                            //BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["hr_LoanSetupNew_DataSet"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                            grdLoanSetupNew.DataSource = (DataSet)ViewState["hr_LoanSetupNew_DataSet"];
                            grdLoanSetupNew.DataBind();

                            ViewState["HR_TEmployeeLoan_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                            //grdLoanSetupNew.MasterTableView.GetColumn("Edit").Display = false;
                            //GridItem cmdItem = grdLoanSetupNew.MasterTableView.GetItems(GridItemType.CommandItem)[0];
                            //cmdItem.Visible = false;
                        }
                        else
                        {
                            ds_result.Tables[0].Rows.Clear();
                            ViewState["hr_LoanSetupNew_DataSet"] = ds_result;
                            ViewState["hr_LoanSetupNew_DataSet_Original"] = ds_result.Copy();
                            BL_Common.Grid_Common_Function.Clear_Grid(grdLoanSetupNew);
                            // BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["hr_LoanSetupNew_DataSet"] as DataSet).Tables[0], pconst_grdEmployeeAdvance_Edit, pconst_grdEmployeeAdvance_Delete, pconst_grdEmployeeAdvance_SerialNo);
                            grdLoanSetupNew.DataSource = (DataSet)ViewState["hr_LoanSetupNew_DataSet"];
                            grdLoanSetupNew.DataBind();

                            ViewState["HR_TEmployeeLoan_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                    }
                    else
                    {
                        ds_result.Tables[0].Rows.Clear();
                        ViewState["hr_LoanSetupNew_DataSet"] = ds_result;
                        ViewState["hr_LoanSetupNew_DataSet_Original"] = ds_result.Copy();
                        BL_Common.Grid_Common_Function.Clear_Grid(grdLoanSetupNew);
                        // BL_Common.Grid_Common_Function.Set_Serial_Number((ViewState["hr_LoanSetupNew_DataSet"] as DataSet).Tables[0], pconst_grdEmployeeAdvance_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                        grdLoanSetupNew.DataSource = (DataSet)ViewState["hr_LoanSetupNew_DataSet"];
                        grdLoanSetupNew.DataBind();

                        if (ds_result == null || ds_result.Tables[1].Rows.Count > 0)
                        {
                            ViewState["HR_TEmployeeLoan_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                        else
                        {
                            ds_result.Tables[1].Rows.Clear();
                            ViewState["HR_TEmployeeLoan_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                            ajxmngr.Alert("No Records Found.");
                        }


                    }

                }
                else
                {
                    ajxmngr.Alert("File type should be .xls or .xslx");
                }
            }
            else
            {
                ajxmngr.Alert("File not found");
            }
            //  objWS_MaterialManagement.Dispose();
            //objWS_Admin.Dispose();
        }

        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataTable)ViewState["HR_TEmployeeLoan_UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }

        protected void txtTransactionNo_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            //objWS_HR.Search_Detail_Information_LoanSetupNew(varEmployeeID, varFromDate, varToDate, varAuthorize, varMaxAmount, varMinAmount, varTransactionNo);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetupNew, txtTransactionNo.Text.ToString(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTransactionNo.ID, out My_DataRow, 1);
            ViewState["ImageButtonClicked"] = false;
            hdfLoanID.Value = My_DataRow["ID"].ToString();
            txtTransactionNo.Text = My_DataRow["Code"].ToString();

            if (txtTransactionNo.Text != "")
            {

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                Set_Grid_Value_From_DataSet_LoanSetupNew(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                    Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate),
                    Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate),
                    Convert.ToInt32(hdfAuthorizeByID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizeByID.Value),
                    Convert.ToDecimal(txtMaxAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaxAmount.Text),
                    Convert.ToDecimal(txtMinAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinAmount.Text), false, true
                    , txtTransactionNo.Text);

                if ((ViewState["hr_LoanSetupNew_DataSet"] as DataSet).Tables[pconstDataSet_Table_hr_LoanSetupNew].Rows.Count == 0)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }


            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNo);
            }
        }

        protected void imgbtnTransactionNo_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTransactionNo_TextChanged(sender, e);
        }


        protected void AccountEffect_Click(object sender, EventArgs e)//07-05-2018 Vivek
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                LinkButton AccountEffect = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)AccountEffect.NamingContainer;

                AccountEffect.ForeColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Enum_Hyperlink_Visited);
                string varTransactionNo = (sender as LinkButton).Text;// Convert.ToString((item["TransactionNo"].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item["TransactionNo"].Controls[0] as TextBox).Text);


                // string varImpressionNo = "";
                // varImpressionNo = item["TransactionNo"].Text;

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MLoanSetupNew, varTransactionNo, 0);
                grdAccountEffect.DataSource = SQL_MyDataSet_Detail_Information.Tables[0];
                DataTable table, table1;

                table = SQL_MyDataSet_Detail_Information.Tables[0];
                table1 = SQL_MyDataSet_Detail_Information.Tables[1];
                object sumObject, sumObject1;

                sumObject = table.Compute("Sum(LocalAmount)", "LocalAmount<0");
                sumObject1 = table.Compute("Sum(LocalAmount)", "LocalAmount>0");
                txtgrdTotalCreditAmount.Text = (Math.Round(Convert.ToDecimal(sumObject.ToString() == "" ? "0" : sumObject), 0)).ToString();
                txtgrdTotalDebitAmount.Text = (Math.Round(Convert.ToDecimal(sumObject1.ToString() == "" ? "0" : sumObject1), 0)).ToString();
                //if (table1.Rows.Count != 0)
                //{
                //    costCenterCredit = table1.Compute("Sum(LocalAmount)", "LocalAmount<0");
                //    costCenterDebit = table1.Compute("Sum(LocalAmount)", "LocalAmount>0");
                //    txtgrdCostCenterCreditAmount.Text = Math.Round(Convert.ToDecimal(costCenterCredit.ToString() == "" ? "0" : costCenterCredit), 2).ToString();
                //    txtgrdCostCenterDebitAmount.Text = Math.Round(Convert.ToDecimal(costCenterDebit.ToString() == "" ? "0" : costCenterDebit), 2).ToString();
                //}
                grdAccountEffect.DataBind();
                //grdCostCenterEffect.DataBind();
                tltpAccountEffect.Visible = true;
                tltpAccountEffect.Show();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }


        }

        protected void dtpLoanDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)  //rupesh
        {
            //Check for Lock setup
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as RadDatePicker ).NamingContainer as GridEditableItem;
            DateTime LoanDate= Convert.ToDateTime((varGridEditableItem[pconst_grdLoanSetupNew_LoanDate].Controls[0] as RadDatePicker).SelectedDate);
            if (LoanDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TContra), Convert.ToInt32(objLogin_Information.LoginUserID), LoanDate, objLogin_Information.FinancialYearClose) == true)
            {
                btnSave.Enabled = false;
                (varGridEditableItem[pconst_grdLoanSetupNew_LoanDate].Controls[0] as RadDatePicker).SelectedDate  = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdLoanSetupNew_LoanDate].Controls[0] as RadDatePicker));
                return;

            }
            else 
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnSave.Enabled = Convert.ToBoolean((ViewState["Page_hr_LoanSetupNew_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["Page_hr_LoanSetupNew_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdLoanSetupNew_RequestDate].Controls[0] as RadDatePicker));
                }
            }

           
        }


      
    }
}
