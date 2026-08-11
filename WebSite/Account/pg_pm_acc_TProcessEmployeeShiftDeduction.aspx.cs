using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Collections;

namespace DentaSoft.Account
{
    public partial class pg_pm_acc_TProcessEmployeeShiftDeduction : System.Web.UI.Page
    {
        #region Variable Declaration

        const byte pconstDataSet_Table_PM_ACC_TSupplierAdjustmentVoucher = 0;

        const byte pconstDataSet_Table_PM_ACC_TEmployeeShiftOTDetail_Debit = 0;
        const byte pconstDataSet_Table_PM_ACC_TEmployeeShiftOTDetail = 1;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        //WS_DentaSoft.WS_Common objWS_Common;
        //WS_DentaSoft.WS_Admin objWS_Admin;
        //WS_MetaCube.WS_Logistic objWS_Logistic;
        //WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        //int pvarDataSet_RowCounter;

        const string pconst_grdShiftDeductionInformation_Select = "Select";
        const string pconst_grdShiftDeductionInformation_EmployeeDeductionDetailID = "EmployeeDeductionDetailID";
        const string pconst_grdShiftDeductionInformation_ReferenceID = "ReferenceID";
        const string pconst_grdShiftDeductionInformation_EmployeeID = "EmployeeID";
        const string pconst_grdShiftDeductionInformation_Date = "Date";
        const string pconst_grdShiftDeductionInformation_Shift = "Shift";
        const string pconst_grdShiftDeductionInformation_ActualTimeIn = "ActualTimeIn";
        const string pconst_grdShiftDeductionInformation_ActualTimeOut = "ActualTimeOut";
        const string pconst_grdShiftDeductionInformation_ShiftDeduction = "ShiftDeduction";
        const string pconst_grdShiftDeductionInformation_DeductionRate = "DeductionRate";
        const string pconst_grdShiftDeductionInformation_DeductionAmount = "DeductionAmount";
        const string pconst_grdShiftDeductionInformation_TimeIn = "TimeIn";
        const string pconst_grdShiftDeductionInformation_TimeOut = "TimeOut";
        const string pconst_grdShiftDeductionInformation_Createdby = "Createdby";
        const string pconst_grdShiftDeductionInformation_CreationDate = "CreationDate";
        const string pconst_grdShiftDeductionInformation_ModifyBy = "ModifyBy";
        const string pconst_grdShiftDeductionInformation_ModificationDate = "ModificationDate";

        const int pconst_grdShiftDeductionInformation_ColIndex_Select = 0;
        const int pconst_grdShiftDeductionInformation_ColIndex_EmployeeDeductionDetailID = 1;
        const int pconst_grdShiftDeductionInformation_ColIndex_ReferenceID = 2;
        const int pconst_grdShiftDeductionInformation_ColIndex_EmployeeID = 3;
        const int pconst_grdShiftDeductionInformation_ColIndex_Date = 4;
        const int pconst_grdShiftDeductionInformation_ColIndex_Shift = 5;
        const int pconst_grdShiftDeductionInformation_ColIndex_ActualTimeIn = 6;
        const int pconst_grdShiftDeductionInformation_ColIndex_ActualTimeOut = 7;
        const int pconst_grdShiftDeductionInformation_ColIndex_ShiftDeduction = 8;
        const int pconst_grdShiftDeductionInformation_ColIndex_DeductionRate = 9;
        const int pconst_grdShiftDeductionInformation_ColIndex_DeductionAmount = 10;
        const int pconst_grdShiftDeductionInformation_ColIndex_TimeIn = 11;
        const int pconst_grdShiftDeductionInformation_ColIndex_TimeOut = 12;
        const int pconst_grdShiftDeductionInformation_ColIndex_Createdby = 13;
        const int pconst_grdShiftDeductionInformation_ColIndex_CreationDate = 14;
        const int pconst_grdShiftDeductionInformation_ColIndex_ModifyBy = 15;
        const int pconst_grdShiftDeductionInformation_ColIndex_ModificationDate = 16;


        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["PM_ACC_TEmployeeShiftOT_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["PM_ACC_TEmployeeShiftOT_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], true, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            WS_DentaSoft.WS_General objWS_General = new WS_DentaSoft.WS_General();
            objWS_Account = new WS_DentaSoft.WS_Account();

            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
            SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
            Session["PM_ACC_TEmployeeShiftOT_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

            //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, hlnkHelp);

            ViewState["EmployeeID"] = Request["EmployeeID"];
            ViewState["YearID"] = Request["YearID"];
            ViewState["PeriodID"] = Request["PeriodID"];
            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), Convert.ToInt32(ViewState["YearID"]), Convert.ToInt32(ViewState["PeriodID"]), true);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdShiftDeductionInformation, null);
            Set_Operation_Button();
            btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varEmployeeID, int varYearID, int varPeriodID, bool varForClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_Account = new WS_DentaSoft.WS_Account();
            returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdShiftDeductionInformation);
                if (varForClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdShiftDeductionInformation);
                    Session["PM_ACC_TEmployeeShiftOTDetail"] = SQL_MyDataSet_Detail_Information;
                    Session["PM_ACC_TEmployeeShiftOTDetail_Original"] = (Session["PM_ACC_TEmployeeShiftOTDetail"] as DataSet).Copy();

                }
                else
                {


                    //returnVal = objWS_Account.PM_ACC_TSupplierAdjustmentVoucher_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TSupplierAdjustmentVoucher, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.RoleTypeID, 0, objLogin_Information.LoginUserID, 0, varReferenceID, varSupplierAdjustmentVoucherID, varGetDetail, varCreditCredit, Convert.ToInt16(cmbCreditDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCreditDocumentType.SelectedValue), 0, txtDocumentNumberFrom.Text, txtDocumentNumberTo.Text, Convert.ToDateTime(dtpDocumentDateFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpDocumentDateFrom.SelectedDate), Convert.ToDateTime(dtpDocumentDateTo.SelectedDate == null ? objLogin_Information.NullDate : dtpDocumentDateTo.SelectedDate), Convert.ToByte(cmbSupplierType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSupplierType.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierName.Text, varCurrencyID,
                    //    Session["PM_ACC_TEmployeeShiftOTDetail"] == null ? null : (Session["PM_ACC_TEmployeeShiftOTDetail"] as DataSet), out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);

                    //  Session["PM_ACC_TEmployeeShiftOTDetail"] = SQL_MyDataSet_Detail_Information;

                    if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Session["PM_ACC_TEmployeeShiftOTDetail"] = SQL_MyDataSet_Detail_Information;
                    }

                }

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_Credit
        //Grid New Code

        private void Set_Grid_Value_From_DataSet(int varEmployeeID, int varYearID, int varPeriodID, bool varForClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varEmployeeID, varYearID, varPeriodID, varForClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    grdShiftDeductionInformation.DataSource = (DataSet)Session["PM_ACC_TEmployeeShiftOTDetail"];
                    grdShiftDeductionInformation.DataBind();
                    ViewState["Set_Edit_Row_Credit"] = true;

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void grdShiftDeductionInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {

                grdShiftDeductionInformation.DataSource = (DataSet)Session["PM_ACC_TEmployeeShiftOTDetail_Debit"];
            }
        }

        protected void grdShiftDeductionInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Row_Debit"]) == true)
            {
                for (int i = 0; i < grdShiftDeductionInformation.Items.Count; i++)
                {
                    grdShiftDeductionInformation.Items[i].Edit = true;
                }
                
                grdShiftDeductionInformation.Rebind();
                //SetSelectColumnForAttributes_Debit();
                //txtCalculateDebitAmount(source, e);
                ViewState["Set_Edit_Row_Debit"] = false;
            }
        }

        protected void grdShiftDeductionInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdShiftDeductionInformation_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;
                //((e.Item as GridEditableItem)[pconst_grdShiftDeductionInformation_Amount].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdShiftDeductionInformation_Amount].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtDebitAmount_TextChanged);
                //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculation(BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, BL_Common.Common.Enum_Operators.Multiply, (item[pconst_grdShiftDeductionInformation_Amount].Controls[0] as RadNumericTextBox), (item[pconst_grdShiftDeductionInformation_ExchangeRate].Controls[0] as RadNumericTextBox), (item[pconst_grdShiftDeductionInformation_BaseAmount].Controls[0] as TextBox));

            }
        }

        protected void grdShiftDeductionInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdShiftDeductionInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdShiftDeductionInformation, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //((e.Item as GridEditableItem)[pconst_grdShiftDeductionInformation_BaseAmount].Controls[0] as TextBox).ReadOnly = true;
                //((e.Item as GridEditableItem)[pconst_grdShiftDeductionInformation_BaseAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                // BL_Common.Grid_Common_Function.SetNumberFormat(item, true, pconst_grdShiftDeductionInformation_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                // txtCalculateDebitAmount(sender, e);
            }
        }

        protected void grdShiftDeductionInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (grdShiftDeductionInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex].Edit == true)
            {
                //ViewState["SupplierAdjustmentVoucherDetailID"] = (grdShiftDeductionInformation.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdShiftDeductionInformation_SupplierAdjustmentVoucherDetailID].Controls[0] as RadNumericTextBox).Text;
            }
            else
            {
                //ViewState["SupplierAdjustmentVoucherDetailID"] = grdShiftDeductionInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdShiftDeductionInformation_SupplierAdjustmentVoucherDetailID].Text;
            }

            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            //ViewState["AdjustmentSelected"] = (sender as CheckBox).Checked;
        }

        protected void grdShiftDeductionInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdShiftDeductionInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        if ((dataItem.FindControl("chkSelectAll") as CheckBox).Checked != true)
                        {
                            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                            //ViewState["AdjustmentSelected"] = true;
                        }
                        //dataItem.Selected = true;
                    }
                }

            }
            else
            {
                foreach (GridDataItem dataItem in grdShiftDeductionInformation.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        //ViewState["AdjustmentSelected"] = false ;
                    }
                }

            }

        }
    }
}
